using Microsoft.UI.Xaml;
using mpv_winui.Modules.Keyboard;
using System.Collections.Generic;
using System.Text;

namespace mpv_winui.Modules.Shortcuts
{
    internal static class ShortcutDisplay
    {
        private const string Shift = "Shift";
        private const string Control = "Ctrl";
        private const string Alt = "Alt";
        private const string Windows = "Win";

        public static string FormatModifiers(KeyboardModifiers modifiers)
        {
            if (modifiers == KeyboardModifiers.None)
            {
                return AppContext.AppLang.Default;
            }

            var parts = new List<string>(4);

            if ((modifiers & KeyboardModifiers.Shift) != 0)
            {
                parts.Add(Shift);
            }

            if ((modifiers & KeyboardModifiers.Control) != 0)
            {
                parts.Add(Control);
            }

            if ((modifiers & KeyboardModifiers.Alt) != 0)
            {
                parts.Add(Alt);
            }

            if ((modifiers & KeyboardModifiers.Windows) != 0)
            {
                parts.Add(Windows);
            }

            return string.Join(" + ", parts);
        }

        public static string Location(Shortcut? shortcut)
        {
            if (shortcut is null)
            {
                return string.Empty;
            }

            if (!shortcut.HasKeyboardKey)
            {
                return shortcut.MpvKey;
            }

            return shortcut.Modifiers == KeyboardModifiers.None ? shortcut.KeyboardKeyName : $"{shortcut.KeyboardKeyName}  ·  {FormatModifiers(shortcut.Modifiers)}";
        }

        public static Visibility Visible(string? text)
        {
            return string.IsNullOrEmpty(text) ? Visibility.Collapsed : Visibility.Visible;
        }

        public static Visibility Visible(bool condition)
        {
            return condition ? Visibility.Visible : Visibility.Collapsed;
        }

        public static Visibility Hidden(bool condition)
        {
            return condition ? Visibility.Collapsed : Visibility.Visible;
        }

        public static string ToolTip(Shortcut? shortcut)
        {
            if (shortcut is null)
            {
                return string.Empty;
            }

            var builder = new StringBuilder(shortcut.Command);
            Append(builder, Location(shortcut));
            Append(builder, shortcut.Section);

            if (shortcut.IsWeak)
            {
                Append(builder, AppContext.AppLang.ShortcutsWeak);
            }

            if (!shortcut.IsActive)
            {
                Append(builder, AppContext.AppLang.ShortcutsInactive);
            }

            Append(builder, shortcut.Owner);
            Append(builder, shortcut.Comment);
            return builder.ToString();
        }

        private static void Append(StringBuilder builder, string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return;
            }

            builder.AppendLine();
            builder.Append(value);
        }
    }
}
