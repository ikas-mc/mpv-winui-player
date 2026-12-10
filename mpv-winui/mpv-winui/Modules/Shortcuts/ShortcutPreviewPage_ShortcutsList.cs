using Microsoft.UI.Xaml;
using mpv_winui.Modules.Common.Utils;
using mpv_winui.Modules.Keyboard;
using System;
using System.Collections.Generic;

namespace mpv_winui.Modules.Shortcuts
{
    public enum ShortcutFilter
    {
        All = 0,
        Mapped = 1,
        Unmapped = 2,
    }

    public sealed partial class ShortcutPreviewPage
    {
        private IReadOnlyList<Shortcut> _mpvShortcuts = [];
        private IReadOnlyList<Shortcut> _shortcuts = [];
        private IReadOnlyDictionary<string, (KeyboardKey Key, KeyboardState State)> _keyboardShortcutLookup = new Dictionary<string, (KeyboardKey Key, KeyboardState State)>();
        private ShortcutFilter _filter = ShortcutFilter.All;
        private bool _isInitialized;

        private void ReloadButton_Click(object sender, RoutedEventArgs e)
        {
            ReloadShortcutsAsync().FireAndForget(ex => _logger.Error(ex, "Reload shortcuts failed"));
        }

        private void BuiltInShortcutsCheckBox_Click(object sender, RoutedEventArgs e)
        {
            ReloadShortcutsAsync().FireAndForget(ex => _logger.Error(ex, "Reload shortcuts failed"));
        }

        private void FilterComboBox_SelectionChanged(object sender, Microsoft.UI.Xaml.Controls.SelectionChangedEventArgs e)
        {
            if (!_isInitialized || FilterComboBox.SelectedIndex < 0)
            {
                return;
            }

            _filter = (ShortcutFilter)FilterComboBox.SelectedIndex;
            RefreshShortcutList();
        }

        private void SearchBox_TextChanged(object sender, Microsoft.UI.Xaml.Controls.TextChangedEventArgs e)
        {
            if (!_isInitialized)
            {
                return;
            }

            RefreshShortcutList();
        }

        private void InitializeShortcutList()
        {
            FilterComboBox.SelectedIndex = (int)ShortcutFilter.All;
            _isInitialized = true;
        }

        private void RebuildShortcutLookup()
        {
            _keyboardShortcutLookup = ShortcutService.CreateKeyboardShortcutLookup((KeyboardKey[])[.. _keyboardKeys, .. _mouseKeys]);
            _shortcuts = ShortcutService.AttachKeyboardKeysToMpvShortcuts(_mpvShortcuts, _keyboardShortcutLookup);
            _shortcutsByMpvKeyName = ShortcutService.CreateMpvShortcutLookup(_shortcuts);
            RefreshShortcutList();
        }

        private void RefreshShortcutList()
        {
            string? search = SearchBox.Text;
            var shortcuts = new List<Shortcut>(_shortcuts.Count);

            foreach (var shortcut in _shortcuts)
            {
                if (_filter == ShortcutFilter.Mapped && !shortcut.HasKeyboardKey || _filter == ShortcutFilter.Unmapped && shortcut.HasKeyboardKey)
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(search)
                    && !shortcut.MpvKey.Contains(search, StringComparison.OrdinalIgnoreCase)
                    && !shortcut.Command.Contains(search, StringComparison.OrdinalIgnoreCase)
                    && !shortcut.Comment.Contains(search, StringComparison.OrdinalIgnoreCase)
                    && !shortcut.Owner.Contains(search, StringComparison.OrdinalIgnoreCase)
                    && !shortcut.Section.Contains(search, StringComparison.OrdinalIgnoreCase)
                    && !shortcut.KeyboardKeyName.Contains(search, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                shortcuts.Add(shortcut);
            }

            ShortcutList.ItemsSource = shortcuts;
            ShortcutListTitle.Text = $"{AppContext.AppLang.Shortcuts} ({shortcuts.Count}/{_shortcuts.Count})";
        }
    }
}
