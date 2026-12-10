using mpv_winui.Modules.Keyboard;

namespace mpv_winui.Modules.Shortcuts
{
    public sealed record Shortcut
    {
        public string MpvKey { get; init; } = string.Empty;

        public string Command { get; init; } = string.Empty;

        public bool IsWeak { get; init; }

        public string Owner { get; init; } = string.Empty;

        public string Section { get; init; } = string.Empty;

        public string Comment { get; init; } = string.Empty;

        public int Priority { get; init; }

        public string? KeyboardKeyId { get; init; }

        public string KeyboardKeyName { get; init; } = string.Empty;

        public KeyboardModifiers Modifiers { get; init; }

        public bool IsActive => Priority >= 0;

        public bool HasKeyboardKey => KeyboardKeyId is not null;

        public override string ToString()
        {
            return string.IsNullOrEmpty(Command) ? MpvKey : $"{MpvKey}: {Command}";
        }
    }
}
