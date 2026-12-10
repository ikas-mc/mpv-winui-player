using System.Collections.Generic;
using Windows.System;
using static mpv.WinUser;

namespace mpv_winui.Modules.Keyboard
{
    public static class KeyboardLayout
    {
        private const int ExtendedKey = 0x0100;

        public static IReadOnlyList<KeyboardKey> CreateKeyboard(bool includeNumpad = true)
        {
            var keys = new List<KeyboardKey>(110);

            AddFunctionRow(keys);
            AddMainBlock(keys);
            AddNavigationCluster(keys);

            if (includeNumpad)
            {
                AddNumpad(keys);
            }

            return keys;
        }

        public static IReadOnlyList<KeyboardKey> CreateMouse()
        {
            return
            (KeyboardKey[])[
                KeyboardKey.Create("WheelUp", "W↑", 2, 0, 1, 1, MouseKeyCode.WheelUp),

                KeyboardKey.Create("MouseBack", "Back", 0, 1, 1, 1, MouseKeyCode.Back),
                KeyboardKey.Create("MouseLeft", "Left", 1, 1, 1, 1, MouseKeyCode.Left),
                KeyboardKey.Create("MouseMiddle", "Middle", 2, 1, 1, 1, MouseKeyCode.Middle),
                KeyboardKey.Create("MouseRight", "Right", 3, 1, 1, 1, MouseKeyCode.Right),
                KeyboardKey.Create("MouseForward", "Fwd", 4, 1, 1, 1, MouseKeyCode.Forward),

                KeyboardKey.Create("WheelLeft", "W←", 1, 2, 1, 1, MouseKeyCode.WheelLeft),
                KeyboardKey.Create("WheelDown", "W↓", 2, 2, 1, 1, MouseKeyCode.WheelDown),
                KeyboardKey.Create("WheelRight", "W→", 3, 2, 1, 1, MouseKeyCode.WheelRight),
            ];
        }

        private static void AddFunctionRow(List<KeyboardKey> keys)
        {
            Add(keys, "Escape", "Esc", null, 0, 0, code: VirtualKey.Escape);

            Add(keys, "F1", "F1", null, 2, 0, code: VirtualKey.F1);
            Add(keys, "F2", "F2", null, 3, 0, code: VirtualKey.F2);
            Add(keys, "F3", "F3", null, 4, 0, code: VirtualKey.F3);
            Add(keys, "F4", "F4", null, 5, 0, code: VirtualKey.F4);

            Add(keys, "F5", "F5", null, 6.5, 0, code: VirtualKey.F5);
            Add(keys, "F6", "F6", null, 7.5, 0, code: VirtualKey.F6);
            Add(keys, "F7", "F7", null, 8.5, 0, code: VirtualKey.F7);
            Add(keys, "F8", "F8", null, 9.5, 0, code: VirtualKey.F8);

            Add(keys, "F9", "F9", null, 11, 0, code: VirtualKey.F9);
            Add(keys, "F10", "F10", null, 12, 0, code: VirtualKey.F10);
            Add(keys, "F11", "F11", null, 13, 0, code: VirtualKey.F11);
            Add(keys, "F12", "F12", null, 14, 0, code: VirtualKey.F12);
        }

        private static void AddMainBlock(List<KeyboardKey> keys)
        {
            AddCustom(keys, "Backquote", "`", "~", 0, 1.5, code: VK_OEM_3);

            string[] digits = ["1", "2", "3", "4", "5", "6", "7", "8", "9", "0"];
            string[] shifted = ["!", "@", "#", "$", "%", "^", "&", "*", "(", ")"];
            for (int i = 0; i < digits.Length; i++)
            {
                Add(keys, $"Digit{digits[i]}", digits[i], shifted[i], 1 + i, 1.5, code: (VirtualKey)digits[i][0]);
            }

            AddCustom(keys, "Minus", "-", "_", 11, 1.5, code: VK_OEM_MINUS);
            AddCustom(keys, "Equal", "=", "+", 12, 1.5, code: VK_OEM_PLUS);
            Add(keys, "Backspace", "Backspace", null, 13, 1.5, 2, code: VirtualKey.Back);

            Add(keys, "Tab", "Tab", null, 0, 2.5, 1.5, code: VirtualKey.Tab);

            string[] topRow = ["Q", "W", "E", "R", "T", "Y", "U", "I", "O", "P"];
            for (int i = 0; i < topRow.Length; i++)
            {
                AddLetter(keys, topRow[i], 1.5 + i, 2.5);
            }

            AddCustom(keys, "BracketLeft", "[", "{", 11.5, 2.5, code: VK_OEM_4);
            AddCustom(keys, "BracketRight", "]", "}", 12.5, 2.5, code: VK_OEM_6);
            AddCustom(keys, "Backslash", "\\", "|", 13.5, 2.5, 1.5, code: VK_OEM_5);

            Add(keys, "CapsLock", "Caps", null, 0, 3.5, 1.75, code: VirtualKey.CapitalLock);

            string[] homeRow = ["A", "S", "D", "F", "G", "H", "J", "K", "L"];
            for (int i = 0; i < homeRow.Length; i++)
            {
                AddLetter(keys, homeRow[i], 1.75 + i, 3.5);
            }

            AddCustom(keys, "Semicolon", ";", ":", 10.75, 3.5, code: VK_OEM_1);
            AddCustom(keys, "Quote", "'", "\"", 11.75, 3.5, code: VK_OEM_7);
            Add(keys, "Enter", "Enter", null, 12.75, 3.5, 2.25, code: VirtualKey.Enter);

            Add(keys, "ShiftLeft", "Shift", null, 0, 4.5, 2.25, modifier: KeyboardModifiers.Shift, code: VirtualKey.LeftShift);

            string[] bottomRow = ["Z", "X", "C", "V", "B", "N", "M"];
            for (int i = 0; i < bottomRow.Length; i++)
            {
                AddLetter(keys, bottomRow[i], 2.25 + i, 4.5);
            }

            AddCustom(keys, "Comma", ",", "<", 9.25, 4.5, code: VK_OEM_COMMA);
            AddCustom(keys, "Period", ".", ">", 10.25, 4.5, code: VK_OEM_PERIOD);
            AddCustom(keys, "Slash", "/", "?", 11.25, 4.5, code: VK_OEM_2);
            Add(keys, "ShiftRight", "Shift", null, 12.25, 4.5, 2.75, modifier: KeyboardModifiers.Shift, code: VirtualKey.RightShift);

            Add(keys, "ControlLeft", "Ctrl", null, 0, 5.5, 1.25, modifier: KeyboardModifiers.Control, code: VirtualKey.LeftControl);
            Add(keys, "MetaLeft", "Win", null, 1.25, 5.5, 1.25, modifier: KeyboardModifiers.Windows, code: VirtualKey.LeftWindows);
            Add(keys, "AltLeft", "Alt", null, 2.5, 5.5, 1.25, modifier: KeyboardModifiers.Alt, code: VirtualKey.LeftMenu);
            Add(keys, "Space", "Space", null, 3.75, 5.5, 6.25, code: VirtualKey.Space);
            Add(keys, "AltRight", "Alt", null, 10, 5.5, 1.25, modifier: KeyboardModifiers.Alt, code: VirtualKey.RightMenu);
            Add(keys, "MetaRight", "Win", null, 11.25, 5.5, 1.25, modifier: KeyboardModifiers.Windows, code: VirtualKey.RightWindows);
            AddCustom(keys, "ContextMenu", "Menu", null, 12.5, 5.5, 1.25, code: ExtendedKey | (int)VirtualKey.Application);
            Add(keys, "ControlRight", "Ctrl", null, 13.75, 5.5, 1.25, modifier: KeyboardModifiers.Control, code: VirtualKey.RightControl);
        }

        private static void AddNavigationCluster(List<KeyboardKey> keys)
        {
            AddCustom(keys, "PrintScreen", "PrtSc", null, 15.5, 0, code: ExtendedKey | (int)VirtualKey.Snapshot);
            Add(keys, "ScrollLock", "ScrLk", null, 16.5, 0, code: VirtualKey.Scroll);
            Add(keys, "Pause", "Pause", null, 17.5, 0, code: VirtualKey.Pause);

            AddCustom(keys, "Insert", "Ins", null, 15.5, 1.5, code: ExtendedKey | (int)VirtualKey.Insert);
            AddCustom(keys, "Home", "Home", null, 16.5, 1.5, code: ExtendedKey | (int)VirtualKey.Home);
            AddCustom(keys, "PageUp", "PgUp", null, 17.5, 1.5, code: ExtendedKey | (int)VirtualKey.PageUp);

            AddCustom(keys, "Delete", "Del", null, 15.5, 2.5, code: ExtendedKey | (int)VirtualKey.Delete);
            AddCustom(keys, "End", "End", null, 16.5, 2.5, code: ExtendedKey | (int)VirtualKey.End);
            AddCustom(keys, "PageDown", "PgDn", null, 17.5, 2.5, code: ExtendedKey | (int)VirtualKey.PageDown);

            AddCustom(keys, "ArrowUp", "↑", null, 16.5, 4.5, code: ExtendedKey | (int)VirtualKey.Up);
            AddCustom(keys, "ArrowLeft", "←", null, 15.5, 5.5, code: ExtendedKey | (int)VirtualKey.Left);
            AddCustom(keys, "ArrowDown", "↓", null, 16.5, 5.5, code: ExtendedKey | (int)VirtualKey.Down);
            AddCustom(keys, "ArrowRight", "→", null, 17.5, 5.5, code: ExtendedKey | (int)VirtualKey.Right);
        }

        private static void AddNumpad(List<KeyboardKey> keys)
        {
            Add(keys, "NumLock", "Num", null, 19, 1.5, code: VirtualKey.NumberKeyLock);
            Add(keys, "NumpadDivide", "/", null, 20, 1.5, code: VirtualKey.Divide);
            Add(keys, "NumpadMultiply", "*", null, 21, 1.5, code: VirtualKey.Multiply);
            Add(keys, "NumpadSubtract", "-", null, 22, 1.5, code: VirtualKey.Subtract);

            Add(keys, "Numpad7", "7", "Home", 19, 2.5, code: VirtualKey.NumberPad7, alternateCode: VirtualKey.Home);
            Add(keys, "Numpad8", "8", "↑", 20, 2.5, code: VirtualKey.NumberPad8, alternateCode: VirtualKey.Up);
            Add(keys, "Numpad9", "9", "PgUp", 21, 2.5, code: VirtualKey.NumberPad9, alternateCode: VirtualKey.PageUp);
            Add(keys, "NumpadAdd", "+", null, 22, 2.5, 1, 2, code: VirtualKey.Add);

            Add(keys, "Numpad4", "4", "←", 19, 3.5, code: VirtualKey.NumberPad4, alternateCode: VirtualKey.Left);
            Add(keys, "Numpad5", "5", "Clear", 20, 3.5, code: VirtualKey.NumberPad5, alternateCode: VirtualKey.Clear);
            Add(keys, "Numpad6", "6", "→", 21, 3.5, code: VirtualKey.NumberPad6, alternateCode: VirtualKey.Right);

            Add(keys, "Numpad1", "1", "End", 19, 4.5, code: VirtualKey.NumberPad1, alternateCode: VirtualKey.End);
            Add(keys, "Numpad2", "2", "↓", 20, 4.5, code: VirtualKey.NumberPad2, alternateCode: VirtualKey.Down);
            Add(keys, "Numpad3", "3", "PgDn", 21, 4.5, code: VirtualKey.NumberPad3, alternateCode: VirtualKey.PageDown);
            AddCustom(keys, "NumpadEnter", "Enter", null, 22, 4.5, 1, 2, code: ExtendedKey | (int)VirtualKey.Enter);

            Add(keys, "Numpad0", "0", "Ins", 19, 5.5, 2, code: VirtualKey.NumberPad0, alternateCode: VirtualKey.Insert);
            Add(keys, "NumpadDecimal", ".", "Del", 21, 5.5, code: VirtualKey.Decimal, alternateCode: VirtualKey.Delete);
        }

        private static void AddLetter(List<KeyboardKey> keys, string letter, double x, double y)
        {
            Add(keys, $"Key{letter}", letter.ToLowerInvariant(), letter, x, y, code: (VirtualKey)letter[0]);
        }

        private static void Add(List<KeyboardKey> keys, string id, string primaryLegend, string? secondaryLegend, double x, double y, double width = 1, double height = 1, KeyboardModifiers modifier = KeyboardModifiers.None, VirtualKey code = VirtualKey.None, VirtualKey alternateCode = VirtualKey.None)
        {
            keys.Add(KeyboardKey.Create(id, primaryLegend, secondaryLegend, x, y, width, height, modifier, code, alternateCode));
        }

        private static void AddCustom(List<KeyboardKey> keys, string id, string primaryLegend, string? secondaryLegend, double x, double y, double width = 1, double height = 1, int code = 0)
        {
            keys.Add(KeyboardKey.Create(id, primaryLegend, secondaryLegend, x, y, width, height, code));
        }
    }
}
