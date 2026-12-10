using System;

namespace mpv_winui.Modules.Keyboard
{
    public sealed class KeyboardKeyEventArgs : EventArgs
    {
        public KeyboardKeyEventArgs(KeyboardKey key)
        {
            Key = key;
        }

        public KeyboardKey Key { get; }
    }
}
