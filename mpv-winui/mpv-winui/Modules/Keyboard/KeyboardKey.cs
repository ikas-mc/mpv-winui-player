using System;
using Windows.System;

namespace mpv_winui.Modules.Keyboard
{
    public sealed class KeyboardKey
    {
        private KeyboardKey(string id, string primaryLegend, string? secondaryLegend, double x, double y, double width, double height, KeyboardModifiers modifier, int code, int alternateCode, MouseKeyCode? mouseKey = null)
        {
            Id = id;
            PrimaryLegend = primaryLegend;
            SecondaryLegend = secondaryLegend;
            X = x;
            Y = y;
            Width = width;
            Height = height;
            Modifier = modifier;
            Code = code;
            AlternateCode = alternateCode;
            MouseKey = mouseKey;
        }

        public string Id { get; }

        public string PrimaryLegend { get; }

        public string? SecondaryLegend { get; }

        public double X { get; }

        public double Y { get; }

        public double Width { get; }

        public double Height { get; }

        public KeyboardModifiers Modifier { get; }

        public int Code { get; }

        public int AlternateCode { get; }

        public MouseKeyCode? MouseKey { get; }

        public bool IsModifier => Modifier != KeyboardModifiers.None;

        public bool IsCapsLock => (Code & 0xff) == (int)VirtualKey.CapitalLock;

        public bool IsNumLock => (Code & 0xff) == (int)VirtualKey.NumberKeyLock;

        public bool IsLetter => (Code & 0xff) is >= 'A' and <= 'Z';

        public bool HasSecondaryLegend => !string.IsNullOrEmpty(SecondaryLegend) && SecondaryLegend != PrimaryLegend;

        public string DisplayName => HasSecondaryLegend ? $"{PrimaryLegend} / {SecondaryLegend}" : PrimaryLegend;

        public bool ShowsAlternate(KeyboardState state)
        {
            if (!HasSecondaryLegend)
            {
                return false;
            }

            if (AlternateCode != 0)
            {
                return !state.NumLock;
            }

            return IsLetter ? state.Shift ^ state.CapsLock : state.Shift;
        }

        public static KeyboardKey Create(string id, string primaryLegend, string? secondaryLegend, double x, double y, double width = 1, double height = 1, KeyboardModifiers modifier = KeyboardModifiers.None, VirtualKey code = VirtualKey.None, VirtualKey alternateCode = VirtualKey.None)
        {
            return new KeyboardKey(id, primaryLegend, secondaryLegend, x, y, width, height, modifier, (int)code, (int)alternateCode);
        }

        public static KeyboardKey Create(string id, string primaryLegend, double x, double y, double width, double height, MouseKeyCode mouseKey)
        {
            return new KeyboardKey(id, primaryLegend, secondaryLegend: null, x, y, width, height, KeyboardModifiers.None, code: 0, alternateCode: 0, mouseKey: mouseKey);
        }

        public static KeyboardKey Create(string id, string primaryLegend, string? secondaryLegend, double x, double y, double width = 1, double height = 1, int code = 0, int alternateCode = 0, KeyboardModifiers modifier = KeyboardModifiers.None)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(code);
            ArgumentOutOfRangeException.ThrowIfNegative(alternateCode);

            return new KeyboardKey(id, primaryLegend, secondaryLegend, x, y, width, height, modifier, code, alternateCode);
        }
    }
}
