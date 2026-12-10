using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace mpv_winui.Modules.Shortcuts
{
    public sealed partial class ShortcutItem : UserControl
    {
        public ShortcutItem()
        {
            InitializeComponent();
        }

        public Shortcut? Shortcut
        {
            get => (Shortcut?)GetValue(ShortcutProperty);
            set => SetValue(ShortcutProperty, value);
        }

        public static readonly DependencyProperty ShortcutProperty = DependencyProperty.Register(nameof(Shortcut), typeof(Shortcut), typeof(ShortcutItem), new PropertyMetadata(null));
    }
}
