using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using System;

namespace mpv_winui.Modules.Keyboard
{
    public sealed partial class KeyboardKeyControl : UserControl
    {
        private readonly string _legendName;

        private string _body = string.Empty;
        private bool _hasBody;
        private bool _isBodyInactive;
        private bool _isSelected;
        private bool _isModifierActive;
        private bool _isAlternate;
        private string? _toolTip;

        public KeyboardKeyControl(KeyboardKey key)
        {
            ArgumentNullException.ThrowIfNull(key);

            Key = key;

            InitializeComponent();

            _legendName = key.DisplayName;
            PrimaryLegend.Text = key.PrimaryLegend;
            SecondaryLegend.Text = key.SecondaryLegend ?? key.PrimaryLegend;

            AutomationProperties.SetAutomationId(Root, $"Key_{key.Id}");
            AutomationProperties.SetName(Root, _legendName);
        }

        public KeyboardKey Key { get; }

        public event EventHandler? Clicked;

        public void SetBody(string? body)
        {
            body ??= string.Empty;

            if (_body == body)
            {
                return;
            }

            _body = body;
            Body.Text = body;
            _hasBody = body.Length != 0;

            ApplyStates();

            AutomationProperties.SetName(Root, _hasBody ? $"{_legendName}: {body}" : _legendName);
        }

        public void SetBodyInactive(bool inactive)
        {
            if (_isBodyInactive == inactive)
            {
                return;
            }

            _isBodyInactive = inactive;
            ApplyStates();
        }

        public void SetSelected(bool selected)
        {
            if (_isSelected == selected)
            {
                return;
            }

            _isSelected = selected;
            ApplyStates();
        }

        public void SetModifierActive(bool active)
        {
            if (_isModifierActive == active)
            {
                return;
            }

            _isModifierActive = active;
            ApplyStates();
        }

        public void SetAlternate(bool alternate)
        {
            if (!Key.HasSecondaryLegend)
            {
                alternate = false;
            }

            if (_isAlternate == alternate)
            {
                return;
            }

            _isAlternate = alternate;
            VisualStateManager.GoToState(
                this,
                alternate ? "LegendSecondary" : "LegendPrimary",
                false);
        }

        public void SetToolTip(string? toolTip)
        {
            if (_toolTip == toolTip)
            {
                return;
            }

            _toolTip = toolTip;
            ToolTipService.SetToolTip(Root, string.IsNullOrEmpty(toolTip) ? null : toolTip);
        }

        private void ApplyStates()
        {
            var keyState = _isSelected || _isModifierActive
                ? "KeyActive"
                : _hasBody
                    ? "KeyBound"
                    : "KeyNormal";

            VisualStateManager.GoToState(this, keyState, false);

            var bodyState = !_hasBody
                ? "BodyEmpty"
                : _isBodyInactive
                    ? "BodyInactive"
                    : "BodyShown";

            VisualStateManager.GoToState(this, bodyState, false);
        }

        private void Root_Click(object sender, RoutedEventArgs e)
        {
            Clicked?.Invoke(this, EventArgs.Empty);
        }
    }
}
