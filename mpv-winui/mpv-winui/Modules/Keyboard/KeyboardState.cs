namespace mpv_winui.Modules.Keyboard
{
    public readonly record struct KeyboardState(
        KeyboardModifiers Modifiers,
        bool CapsLock,
        bool NumLock)
    {
        public static KeyboardState Empty => new(KeyboardModifiers.None, false, false);

        public bool Shift => (Modifiers & KeyboardModifiers.Shift) != 0;
    }
}
