using mpv_winrt;
using mpv_winui.Modules.Keyboard;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using static mpv.Keycodes;
using static mpv.WinUser;
using static Windows.Win32.PInvoke;

namespace mpv_winui.Modules.Shortcuts
{
    internal static class ShortcutService
    {
        private static readonly int ModifierCombinationCount = GetModifierCombinationCount();

        public static async Task<IReadOnlyList<Shortcut>> GetMpvShortcutsAsync(MpvPlayer? mpvPlayer, bool includeBuiltInShortcuts, CancellationToken cancellationToken)
        {
            if (mpvPlayer is null)
            {
                return [];
            }

            return await Task.Run(() => ConvertBindings(mpvPlayer.GetInputBindings(), includeBuiltInShortcuts), cancellationToken).ConfigureAwait(false);
        }

        public static async Task<bool> GetDefaultShortcutsIncludedAsync(MpvPlayer? mpvPlayer, CancellationToken cancellationToken)
        {
            if (mpvPlayer is null)
            {
                return true;
            }

            return await Task.Run(() => mpvPlayer.InputDefaultBindings, cancellationToken).ConfigureAwait(false);
        }

        public static IReadOnlyDictionary<string, (KeyboardKey Key, KeyboardState State)> CreateKeyboardShortcutLookup(IReadOnlyList<KeyboardKey> keys)
        {
            ArgumentNullException.ThrowIfNull(keys);

            var lookup = new Dictionary<string, (KeyboardKey Key, KeyboardState State)>(StringComparer.Ordinal);

            foreach (var key in keys)
            {
                for (int modifierCombination = 0; modifierCombination < ModifierCombinationCount; modifierCombination++)
                {
                    var modifiers = (KeyboardModifiers)modifierCombination;
                    AddKeyboardShortcutNames(lookup, key, modifiers, alternateKey: false);

                    if (key.AlternateCode != 0)
                    {
                        AddKeyboardShortcutNames(lookup, key, modifiers, alternateKey: true);
                    }
                }
            }

            return lookup;
        }

        public static IReadOnlyList<Shortcut> AttachKeyboardKeysToMpvShortcuts(IReadOnlyList<Shortcut> shortcuts, IReadOnlyDictionary<string, (KeyboardKey Key, KeyboardState State)> keyboardShortcutLookup)
        {
            ArgumentNullException.ThrowIfNull(shortcuts);
            ArgumentNullException.ThrowIfNull(keyboardShortcutLookup);

            var result = new List<Shortcut>(shortcuts.Count);

            foreach (var shortcut in shortcuts)
            {
                if (keyboardShortcutLookup.TryGetValue(shortcut.MpvKey, out var mapped))
                {
                    result.Add(shortcut with { KeyboardKeyId = mapped.Key.Id, KeyboardKeyName = mapped.Key.DisplayName, Modifiers = mapped.State.Modifiers });
                }
                else
                {
                    result.Add(shortcut);
                }
            }

            result.Sort(CompareList);
            return result;
        }

        public static IReadOnlyDictionary<string, IReadOnlyList<Shortcut>> CreateMpvShortcutLookup(IReadOnlyList<Shortcut> shortcuts)
        {
            ArgumentNullException.ThrowIfNull(shortcuts);

            var lists = new Dictionary<string, List<Shortcut>>(StringComparer.Ordinal);

            foreach (var shortcut in shortcuts)
            {
                if (!lists.TryGetValue(shortcut.MpvKey, out var list))
                {
                    list = [];
                    lists[shortcut.MpvKey] = list;
                }

                list.Add(shortcut);
            }

            var lookup = new Dictionary<string, IReadOnlyList<Shortcut>>(lists.Count, StringComparer.Ordinal);

            foreach (var (mpvKey, list) in lists)
            {
                list.Sort(ComparePreference);
                lookup[mpvKey] = list;
            }

            return lookup;
        }

        public static IReadOnlyList<Shortcut> GetShortcutsForKeyboardKey(IReadOnlyDictionary<string, IReadOnlyList<Shortcut>> shortcutsByMpvKeyName, KeyboardKey key, KeyboardState state)
        {
            ArgumentNullException.ThrowIfNull(shortcutsByMpvKeyName);
            ArgumentNullException.ThrowIfNull(key);

            var result = new List<Shortcut>();
            var modifiers = GetModifiersForKeyboardKey(key, state);

            foreach (string name in GetMpvKeyNames(key, modifiers, IsAlternateKeyboardKey(key, state)))
            {
                if (shortcutsByMpvKeyName.TryGetValue(name, out var shortcuts))
                {
                    result.AddRange(shortcuts);
                }
            }

            if (result.Count > 1)
            {
                result.Sort(ComparePreference);
            }

            return result;
        }

        public static Shortcut? GetPrimaryShortcutForKeyboardKey(IReadOnlyDictionary<string, IReadOnlyList<Shortcut>> shortcutsByMpvKeyName, KeyboardKey key, KeyboardState state)
        {
            ArgumentNullException.ThrowIfNull(shortcutsByMpvKeyName);
            ArgumentNullException.ThrowIfNull(key);

            Shortcut? primary = null;
            var modifiers = GetModifiersForKeyboardKey(key, state);

            foreach (string name in GetMpvKeyNames(key, modifiers, IsAlternateKeyboardKey(key, state)))
            {
                if (!shortcutsByMpvKeyName.TryGetValue(name, out var shortcuts) || shortcuts.Count == 0)
                {
                    continue;
                }

                var candidate = shortcuts[0];
                if (primary is null || ComparePreference(candidate, primary) < 0)
                {
                    primary = candidate;
                }
            }

            return primary;
        }

        public static KeyboardModifiers GetModifiersForKeyboardKey(KeyboardKey key, KeyboardState state)
        {
            ArgumentNullException.ThrowIfNull(key);

            var modifiers = state.Modifiers;
            if (key.IsLetter && state.CapsLock)
            {
                modifiers ^= KeyboardModifiers.Shift;
            }

            return modifiers;
        }

        private static List<Shortcut> ConvertBindings(IReadOnlyList<MpvInputBinding> bindings, bool includeBuiltInShortcuts)
        {
            var shortcuts = new List<Shortcut>(bindings.Count);

            foreach (var binding in bindings)
            {
                if (string.IsNullOrEmpty(binding.Key) || (!includeBuiltInShortcuts && binding.IsWeak))
                {
                    continue;
                }

                shortcuts.Add(new Shortcut { MpvKey = binding.Key, Command = binding.Command ?? string.Empty, IsWeak = binding.IsWeak, Owner = binding.Owner ?? string.Empty, Section = binding.Section ?? string.Empty, Comment = binding.Comment ?? string.Empty, Priority = binding.Priority });
            }

            return shortcuts;
        }

        private static int GetModifierCombinationCount()
        {
            uint mask = 0;

            foreach (var modifier in Enum.GetValues<KeyboardModifiers>())
            {
                mask |= (uint)modifier;
            }

            return 1 << BitOperations.PopCount(mask);
        }

        private static bool IsAlternateKeyboardKey(KeyboardKey key, KeyboardState state)
        {
            return key.AlternateCode != 0 && !state.NumLock;
        }

        private static void AddKeyboardShortcutNames(IDictionary<string, (KeyboardKey Key, KeyboardState State)> lookup, KeyboardKey key, KeyboardModifiers modifiers, bool alternateKey)
        {
            var state = new KeyboardState(modifiers, CapsLock: false, NumLock: !alternateKey);
            var candidate = (key, state);

            foreach (string name in GetMpvKeyNames(key, modifiers, alternateKey))
            {
                if (!lookup.TryGetValue(name, out var existing) || IsPreferred(candidate, existing))
                {
                    lookup[name] = candidate;
                }
            }
        }

        private static IReadOnlyList<string> GetMpvKeyNames(KeyboardKey key, KeyboardModifiers keyboardModifiers, bool alternateKey)
        {
            int mpvModifiers = GetMpvModifiers(keyboardModifiers);
            IReadOnlyList<int> codes;

            if (key.MouseKey is { } mouseKey)
            {
                codes = GetMpvMouseCodes(mouseKey);
            }
            else
            {
                int code = GetMpvCodeFromVirtualKey(alternateKey ? key.AlternateCode : key.Code, keyboardModifiers);
                codes = (int[])[code];
            }

            var names = new List<string>(codes.Count);
            foreach (int code in codes)
            {
                if (code == 0)
                {
                    continue;
                }

                string name = MpvKeyNameConverter.Convert(code | mpvModifiers);
                if (!string.IsNullOrEmpty(name) && !names.Contains(name))
                {
                    names.Add(name);
                }
            }

            return names;
        }

        private static IReadOnlyList<int> GetMpvMouseCodes(MouseKeyCode mouseKey)
        {
            return mouseKey switch
            {
                MouseKeyCode.WheelUp => [MP_WHEEL_UP_ABS],
                MouseKeyCode.WheelDown => [MP_WHEEL_DOWN_ABS],
                MouseKeyCode.WheelLeft => [MP_WHEEL_LEFT_ABS],
                MouseKeyCode.WheelRight => [MP_WHEEL_RIGHT_ABS],
                MouseKeyCode.Back => [MP_MBTN_BACK_ABS],
                MouseKeyCode.Forward => [MP_MBTN_FORWARD_ABS],
                MouseKeyCode.Left => [MP_MBTN_LEFT_ABS, MP_MBTN_LEFT_DBL],
                MouseKeyCode.Middle => [MP_MBTN_MID_ABS, MP_MBTN_MID_DBL],
                MouseKeyCode.Right => [MP_MBTN_RIGHT_ABS, MP_MBTN_RIGHT_DBL],
                _ => Array.Empty<int>(),
            };
        }

        private static int GetMpvCodeFromVirtualKey(int code, KeyboardModifiers keyboardModifiers)
        {
            if (code == 0)
            {
                return 0;
            }

            int virtualKey = code & 0xff;
            bool isExtended = (code & mpv.WinUser.KF_EXTENDED) != 0;
            int mpvCode = mpv.W32Keyboard.mp_w32_vkey_to_mpkey(virtualKey, isExtended);
            if (mpvCode != 0)
            {
                return mpvCode;
            }

            Span<byte> state = stackalloc byte[256];
            SetModifierState(state, keyboardModifiers);
            uint scanCode = MapVirtualKey((uint)virtualKey, 0);
            return mpv.W32Common.decode_key((uint)virtualKey, isExtended ? scanCode | (uint)mpv.WinUser.KF_EXTENDED : scanCode, state);
        }

        private static int GetMpvModifiers(KeyboardModifiers keyboardModifiers)
        {
            int mpvModifiers = 0;

            if ((keyboardModifiers & KeyboardModifiers.Shift) != 0)
            {
                mpvModifiers |= MP_KEY_MODIFIER_SHIFT;
            }

            if ((keyboardModifiers & KeyboardModifiers.Control) != 0)
            {
                mpvModifiers |= MP_KEY_MODIFIER_CTRL;
            }

            if ((keyboardModifiers & KeyboardModifiers.Alt) != 0)
            {
                mpvModifiers |= MP_KEY_MODIFIER_ALT;
            }

            if ((keyboardModifiers & KeyboardModifiers.Windows) != 0)
            {
                mpvModifiers |= MP_KEY_MODIFIER_META;
            }

            return mpvModifiers;
        }

        private static void SetModifierState(Span<byte> state, KeyboardModifiers keyboardModifiers)
        {
            if ((keyboardModifiers & KeyboardModifiers.Shift) != 0)
            {
                state[VK_SHIFT] = 0x80;
                state[VK_LSHIFT] = 0x80;
            }

            if ((keyboardModifiers & KeyboardModifiers.Control) != 0)
            {
                state[VK_CONTROL] = 0x80;
                state[VK_LCONTROL] = 0x80;
            }

            if ((keyboardModifiers & KeyboardModifiers.Alt) != 0)
            {
                state[VK_MENU] = 0x80;
                state[VK_LMENU] = 0x80;
            }
        }

        private static bool IsPreferred((KeyboardKey Key, KeyboardState State) candidate, (KeyboardKey Key, KeyboardState State) current)
        {
            int candidateWeight = BitOperations.PopCount((uint)candidate.State.Modifiers);
            int currentWeight = BitOperations.PopCount((uint)current.State.Modifiers);

            if (candidateWeight != currentWeight)
            {
                return candidateWeight < currentWeight;
            }

            return string.CompareOrdinal(candidate.Key.Id, current.Key.Id) < 0;
        }

        private static int CompareList(Shortcut a, Shortcut b)
        {
            int result = a.HasKeyboardKey.CompareTo(b.HasKeyboardKey);
            if (result != 0)
            {
                return -result;
            }

            result = string.CompareOrdinal(a.MpvKey, b.MpvKey);
            return result == 0 ? ComparePreference(a, b) : result;
        }

        private static int ComparePreference(Shortcut a, Shortcut b)
        {
            if (a.IsActive != b.IsActive)
            {
                return a.IsActive ? -1 : 1;
            }

            int result = a.IsWeak.CompareTo(b.IsWeak);
            if (result != 0)
            {
                return result;
            }

            result = b.Priority.CompareTo(a.Priority);
            if (result != 0)
            {
                return result;
            }

            result = string.CompareOrdinal(a.MpvKey, b.MpvKey);
            return result == 0 ? string.CompareOrdinal(a.Command, b.Command) : result;
        }
    }
}
