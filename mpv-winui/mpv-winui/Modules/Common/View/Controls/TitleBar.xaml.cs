using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace mpv_winui.Modules.Common.View.Controls
{
    public sealed partial class TitleBar : UserControl
    {
        public TitleBar()
        {
            InitializeComponent();
        }

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
            nameof(Title),
            typeof(double),
            typeof(TitleBar),
            new PropertyMetadata(string.Empty));

        public string IconUrl
        {
            get => (string)GetValue(IconUrlProperty);
            set => SetValue(IconUrlProperty, value);
        }

        public static readonly DependencyProperty IconUrlProperty = DependencyProperty.Register(
            nameof(IconUrl),
            typeof(double),
            typeof(TitleBar),
            new PropertyMetadata(string.Empty));
    }
}
