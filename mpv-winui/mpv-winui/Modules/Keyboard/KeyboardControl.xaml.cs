using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;

namespace mpv_winui.Modules.Keyboard
{
    public sealed partial class KeyboardControl : UserControl
    {
        private const double KeyUnit = 56;
        private const double KeyGap = 5;

        private readonly Dictionary<string, KeyboardKeyControl> _controls = new(StringComparer.Ordinal);
        private readonly KeyboardStateMonitor _stateMonitor = new();

        private KeyboardState _physicalState = KeyboardState.Empty;
        private KeyboardModifiers _pinnedModifiers = KeyboardModifiers.None;
        private bool _pinnedCapsLock;
        private bool _pinnedNumLock;
        private string? _selectedId;
        private bool _tracksState;

        public KeyboardControl()
        {
            InitializeComponent();

            _stateMonitor.StateChanged += StateMonitor_StateChanged;

            Loaded += KeyboardControl_Loaded;
            Unloaded += KeyboardControl_Unloaded;
        }

        public KeyboardState ActiveState => new(_physicalState.Modifiers | _pinnedModifiers, _physicalState.CapsLock ^ _pinnedCapsLock, _physicalState.NumLock ^ _pinnedNumLock);

        public event EventHandler<KeyboardState>? ActiveStateChanged;

        public event EventHandler<KeyboardKeyEventArgs>? KeyClicked;

        public void SetKeys(IReadOnlyList<KeyboardKey> keys)
        {
            ArgumentNullException.ThrowIfNull(keys);

            _selectedId = null;
            _tracksState = false;
            _controls.Clear();
            KeyCanvas.Children.Clear();

            double width = 0;
            double height = 0;

            foreach (var key in keys)
            {
                var control = new KeyboardKeyControl(key) { Width = (key.Width * KeyUnit) - KeyGap, Height = (key.Height * KeyUnit) - KeyGap };

                control.Clicked += KeyControl_Clicked;

                Canvas.SetLeft(control, (key.X * KeyUnit) + (KeyGap / 2));
                Canvas.SetTop(control, (key.Y * KeyUnit) + (KeyGap / 2));

                KeyCanvas.Children.Add(control);
                _controls[key.Id] = control;

                if (key.IsModifier)
                {
                    _tracksState = true;
                }

                width = Math.Max(width, key.X + key.Width);
                height = Math.Max(height, key.Y + key.Height);
            }

            KeyCanvas.Width = width * KeyUnit;
            KeyCanvas.Height = height * KeyUnit;

            UpdateMonitor();
            UpdateActiveVisuals();
            UpdateLegends();
        }

        public void UpdateKey(string keyId, string? body, bool isInactive, string? toolTip)
        {
            if (!_controls.TryGetValue(keyId, out var control))
            {
                return;
            }

            control.SetBody(body);
            control.SetBodyInactive(isInactive);
            control.SetToolTip(toolTip);
        }

        public void Select(string? keyId)
        {
            if (_selectedId == keyId)
            {
                return;
            }

            if (_selectedId is not null && _controls.TryGetValue(_selectedId, out var previous))
            {
                previous.SetSelected(false);
            }

            _selectedId = keyId;

            if (keyId is not null && _controls.TryGetValue(keyId, out var current))
            {
                current.SetSelected(true);
            }
        }

        public void ClearSelection()
        {
            Select(null);
        }

        public void SetActiveState(KeyboardState state)
        {
            _pinnedModifiers = state.Modifiers & ~_physicalState.Modifiers;
            _pinnedCapsLock = state.CapsLock ^ _physicalState.CapsLock;
            _pinnedNumLock = state.NumLock ^ _physicalState.NumLock;
            RaiseActiveStateChanged();
        }

        private void KeyboardControl_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateMonitor();
        }

        private void KeyboardControl_Unloaded(object sender, RoutedEventArgs e)
        {
            _stateMonitor.Stop();
        }

        private void UpdateMonitor()
        {
            if (_tracksState && IsLoaded)
            {
                _stateMonitor.Start();
            }
            else
            {
                _stateMonitor.Stop();
            }
        }

        private void KeyControl_Clicked(object? sender, EventArgs e)
        {
            if (sender is not KeyboardKeyControl control)
            {
                return;
            }

            var key = control.Key;

            if (key.IsModifier)
            {
                _pinnedModifiers ^= key.Modifier;
                RaiseActiveStateChanged();
                return;
            }

            if (key.IsCapsLock)
            {
                _pinnedCapsLock = !_pinnedCapsLock;
                RaiseActiveStateChanged();
                return;
            }

            if (key.IsNumLock)
            {
                _pinnedNumLock = !_pinnedNumLock;
                RaiseActiveStateChanged();
                return;
            }

            Select(key.Id);
            KeyClicked?.Invoke(this, new KeyboardKeyEventArgs(key));
        }

        private void StateMonitor_StateChanged(object? sender, KeyboardState state)
        {
            if (_physicalState == state)
            {
                return;
            }

            _physicalState = state;
            RaiseActiveStateChanged();
        }

        private void RaiseActiveStateChanged()
        {
            UpdateActiveVisuals();
            UpdateLegends();
            ActiveStateChanged?.Invoke(this, ActiveState);
        }

        private void UpdateActiveVisuals()
        {
            var state = ActiveState;

            foreach (var control in _controls.Values)
            {
                var key = control.Key;
                bool active;
                if (key.IsModifier)
                {
                    active = (state.Modifiers & key.Modifier) != 0;
                }
                else
                {
                    if (key.IsCapsLock)
                    {
                        active = state.CapsLock;
                    }
                    else
                    {
                        active = key.IsNumLock && state.NumLock;
                    }
                }
                control.SetModifierActive(active);
            }
        }

        private void UpdateLegends()
        {
            var state = ActiveState;

            foreach (var control in _controls.Values)
            {
                control.SetAlternate(control.Key.ShowsAlternate(state));
            }
        }
    }
}
