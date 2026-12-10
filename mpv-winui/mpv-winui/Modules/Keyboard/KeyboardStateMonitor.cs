using Microsoft.UI.Xaml;
using System;
using Windows.System;
using static Windows.Win32.PInvoke;

namespace mpv_winui.Modules.Keyboard
{
    public sealed class KeyboardStateMonitor : IDisposable
    {
        private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(50);

        private readonly DispatcherTimer _timer;
        private bool _isStarted;

        public KeyboardStateMonitor()
        {
            _timer = new DispatcherTimer
            {
                Interval = PollInterval
            };
            _timer.Tick += Timer_Tick;
        }

        public KeyboardState State { get; private set; } = KeyboardState.Empty;

        public event EventHandler<KeyboardState>? StateChanged;

        public void Start()
        {
            if (_isStarted)
            {
                return;
            }

            _isStarted = true;
            Poll();
            _timer.Start();
        }

        public void Stop()
        {
            if (!_isStarted)
            {
                return;
            }

            _isStarted = false;
            _timer.Stop();

            SetState(KeyboardState.Empty);
        }

        public void Dispose()
        {
            Stop();
            _timer.Tick -= Timer_Tick;
        }

        private void Timer_Tick(object? sender, object e)
        {
            Poll();
        }

        private void Poll()
        {
            KeyboardState state;
            try
            {
                state = ReadState();
            }
            catch (Exception)
            {
                state = KeyboardState.Empty;
            }

            SetState(state);
        }

        private void SetState(KeyboardState state)
        {
            if (State == state)
            {
                return;
            }

            State = state;
            StateChanged?.Invoke(this, state);
        }

        private static KeyboardState ReadState()
        {
            var modifiers = KeyboardModifiers.None;
            bool altGr = IsDown(VirtualKey.LeftControl) && IsDown(VirtualKey.RightMenu);

            if (IsDown(VirtualKey.Shift))
            {
                modifiers |= KeyboardModifiers.Shift;
            }

            if (IsDown(VirtualKey.RightControl) || (IsDown(VirtualKey.LeftControl) && !altGr))
            {
                modifiers |= KeyboardModifiers.Control;
            }

            if (IsDown(VirtualKey.LeftMenu) || (IsDown(VirtualKey.RightMenu) && !altGr))
            {
                modifiers |= KeyboardModifiers.Alt;
            }

            if (IsDown(VirtualKey.LeftWindows) || IsDown(VirtualKey.RightWindows))
            {
                modifiers |= KeyboardModifiers.Windows;
            }

            return new KeyboardState(
                modifiers,
                IsToggled(VirtualKey.CapitalLock),
                IsToggled(VirtualKey.NumberKeyLock));
        }

        private static bool IsDown(VirtualKey key)
        {
            return (GetAsyncKeyState((int)key) & 0x8000) != 0;
        }

        private static bool IsToggled(VirtualKey key)
        {
            return (GetKeyState((int)key) & 0x1) != 0;
        }
    }
}
