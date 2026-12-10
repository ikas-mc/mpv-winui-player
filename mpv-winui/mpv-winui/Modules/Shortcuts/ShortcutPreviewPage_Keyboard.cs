using Microsoft.UI.Xaml;
using mpv_winui.Modules.Keyboard;
using System.Collections.Generic;

namespace mpv_winui.Modules.Shortcuts
{
    public sealed partial class ShortcutPreviewPage
    {
        private IReadOnlyList<KeyboardKey> _keyboardKeys = [];
        private IReadOnlyList<KeyboardKey> _mouseKeys = [];
        private IReadOnlyDictionary<string, IReadOnlyList<Shortcut>> _shortcutsByMpvKeyName = new Dictionary<string, IReadOnlyList<Shortcut>>();
        private KeyboardState _activeState = KeyboardState.Empty;

        private void ShowNumpadCheckBox_Click(object sender, RoutedEventArgs e)
        {
            UpdateKeyboardNumpadKeys(ShowNumpadCheckBox.IsChecked == true);
        }

        private void Keyboard_ActiveStateChanged(object? sender, KeyboardState state)
        {
            if (_activeState == state)
            {
                return;
            }

            _activeState = state;
            UpdateShortcutVisuals();
        }

        private void InitializeKeyboard()
        {
            UpdateKeyboardKeys(KeyboardLayout.CreateKeyboard(ShowNumpadCheckBox.IsChecked == true));
            _mouseKeys = KeyboardLayout.CreateMouse();
            Mouse.SetKeys(_mouseKeys);
        }

        private void UpdateKeyboardKeys(IReadOnlyList<KeyboardKey> keys)
        {
            _keyboardKeys = keys;
            Keyboard.SetKeys(keys);
        }

        private void UpdateKeyboardNumpadKeys(bool showNumpad)
        {
            Keyboard.ClearSelection();
            Mouse.ClearSelection();
            _selectedKey = null;

            UpdateKeyboardKeys(KeyboardLayout.CreateKeyboard(showNumpad));
            RebuildShortcutLookup();
            UpdateShortcutVisuals();
        }

        private void UpdateShortcutDetails()
        {
            UpdateShortcutDetails(Keyboard, _keyboardKeys);
            UpdateShortcutDetails(Mouse, _mouseKeys);
        }

        private void UpdateShortcutDetails(KeyboardControl control, IReadOnlyList<KeyboardKey> keys)
        {
            foreach (var key in keys)
            {
                UpdateShortcutDetails(control, key);
            }
        }

        private void UpdateShortcutDetails(KeyboardControl control, KeyboardKey key)
        {
            if (key.IsModifier)
            {
                control.UpdateKey(key.Id, null, false, null);
                return;
            }

            var shortcut = ShortcutService.GetPrimaryShortcutForKeyboardKey(_shortcutsByMpvKeyName, key, _activeState);
            if (shortcut is null)
            {
                control.UpdateKey(key.Id, null, false, null);
                return;
            }

            control.UpdateKey(key.Id, shortcut.Command, !shortcut.IsActive, ShortcutDisplay.ToolTip(shortcut));
        }
    }
}
