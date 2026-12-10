using Microsoft.UI.Xaml.Controls;
using mpv_winui.Modules.Keyboard;
using System;
using System.Linq;

namespace mpv_winui.Modules.Shortcuts
{
    public sealed partial class ShortcutPreviewPage
    {
        private KeyboardKey? _selectedKey;

        private void Keyboard_KeyClicked(object? sender, KeyboardKeyEventArgs e)
        {
            Mouse.ClearSelection();
            OnKeyClicked(e.Key);
        }

        private void Mouse_KeyClicked(object? sender, KeyboardKeyEventArgs e)
        {
            Keyboard.ClearSelection();
            OnKeyClicked(e.Key);
        }

        private void OnKeyClicked(KeyboardKey key)
        {
            ShortcutList.SelectedItem = null;
            ShowKey(key);

            if (ExecuteOnClickCheckBox.IsChecked == true)
            {
                ExecuteShortcut(key);
            }
        }

        private void ShortcutList_ItemClick(object? sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is not Shortcut { HasKeyboardKey: true } shortcut)
            {
                return;
            }

            if (!_keyboardShortcutLookup.TryGetValue(shortcut.MpvKey, out var mapped))
            {
                return;
            }

            if (mapped.Key.MouseKey.HasValue)
            {
                Keyboard.SetActiveState(Keyboard.ActiveState with { Modifiers = mapped.State.Modifiers });
            }
            else
            {
                bool numLock = mapped.State.NumLock;
                if (mapped.Key.AlternateCode == 0)
                {
                    numLock = Keyboard.ActiveState.NumLock;
                }

                var state = new KeyboardState(mapped.State.Modifiers, mapped.State.CapsLock, numLock);
                Keyboard.SetActiveState(state);
            }

            ShowKey(mapped.Key);
        }

        private void ShowKey(KeyboardKey key)
        {
            if (key.MouseKey.HasValue)
            {
                if (!_mouseKeys.Contains(key))
                {
                    return;
                }

                Keyboard.ClearSelection();
                Mouse.Select(key.Id);
            }
            else
            {
                if (!_keyboardKeys.Contains(key))
                {
                    return;
                }

                Mouse.ClearSelection();
                Keyboard.Select(key.Id);
            }

            _activeState = Keyboard.ActiveState;
            _selectedKey = key;
            UpdateSelectedKeyPanel();
        }

        private void ExecuteShortcut(KeyboardKey key)
        {
            var shortcut = ShortcutService.GetPrimaryShortcutForKeyboardKey(_shortcutsByMpvKeyName, key, _activeState);
            if (shortcut is null || !shortcut.IsActive || string.IsNullOrWhiteSpace(shortcut.Command))
            {
                return;
            }

            try
            {
                GetPlayer()?.CommandString(shortcut.Command);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Execute shortcut failed: {Command}", shortcut.Command);
            }
        }

        private void UpdateSelectedKeyPanel()
        {
            if (_selectedKey is null)
            {
                SelectedKeyTitle.Text = AppContext.AppLang.ShortcutsSelectedKey;
                SelectedShortcutsList.ItemsSource = null;
                return;
            }

            var modifiers = ShortcutService.GetModifiersForKeyboardKey(_selectedKey, _activeState);
            SelectedKeyTitle.Text = $"{AppContext.AppLang.ShortcutsSelectedKey}: {_selectedKey.DisplayName}  ·  {AppContext.AppLang.Modifiers}: {ShortcutDisplay.FormatModifiers(modifiers)}";
            SelectedShortcutsList.ItemsSource = ShortcutService.GetShortcutsForKeyboardKey(_shortcutsByMpvKeyName, _selectedKey, _activeState);
        }
    }
}
