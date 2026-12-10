using Microsoft.UI.Xaml;
using mpv_winrt;
using mpv_winui.Modules.Common.View;
using System;

namespace mpv_winui.Modules.Shortcuts;

public sealed partial class ShortcutPreviewWindow : BaseWindow
{
    private readonly WeakReference<MpvPlayer> _playerReference;

    public ShortcutPreviewWindow(MpvPlayer player)
    {
        ArgumentNullException.ThrowIfNull(player);

        _playerReference = new WeakReference<MpvPlayer>(player);

        InitializeComponent();

        AppWindow.Title = AppContext.AppLang.Shortcuts;
        AppWindow.SetIcon("App.ico");
        AppWindow.TitleBar.ExtendsContentIntoTitleBar = true;

        SetupStyle();
    }

    private void PageFrame_Loaded(object sender, RoutedEventArgs e)
    {
        PageFrame.Navigate(typeof(ShortcutPreviewPage), _playerReference);
    }
}
