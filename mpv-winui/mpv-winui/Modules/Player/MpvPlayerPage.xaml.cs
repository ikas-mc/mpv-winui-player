using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using mpv_winrt;
using mpv_winui.Modules.Common.Utils;
using mpv_winui.Modules.Common.View;
using mpv_winui.Modules.FileSystem;
using mpv_winui.Modules.Welcome;
using NLog;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Windows.System;

namespace mpv_winui.Modules.Player
{
    public sealed partial class MpvPlayerPage : Page, IParameterRefreshSupportView, IMpvOptionApplySupport, IMpvCommandApplySupport
    {
        private static readonly Logger _logger = LogManager.GetLogger("MpvPlayer");
        private const string MpvConfigFolderName = "mpv";
        private readonly MpvPlayer _mediaPlayer = new();
        private bool _isPlayerInitialized;
        private static WeakReference<MpvPlayerPage>? _selfWeakReference;

        private readonly AppWindow _appWindow;

        private Task? _task;

        public MpvPlayerPage()
        {
            _selfWeakReference = new(this);
            _appWindow = App.Window?.AppWindow!;
            InitializeComponent();

            _task = CreateAsync();

            Loaded += MpvPlayerPage_Loaded;
            Unloaded += MpvPlayerPage_Unloaded;
        }

        private async void MpvPlayerPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (_task is { } task)
            {
                try
                {
                    await task;
                    _task = null;
                }
                catch (Exception ex)
                {
                    _logger.Error(ex);
                }
            }

            if (_isPlayerInitialized)
            {
                SetupPlayerView();
                SetupPlayControl();
                SetupFullScreen();

                _mediaPlayer.PlaylistChanged += MpvPlayerPage_PlaylistChanged;
                _mediaPlayer.VolumeChanged += MpvPlayerPage_VolumeChanged;
                _mediaPlayer.WindowChanged += MpvPlayerPage_WindowChanged;
                _mediaPlayer.MediaInfoChanged += MpvPlayerPage_MediaInfoChanged;
                _mediaPlayer.DiscMenuActiveChanged += MpvPlayerPage_DiscMenuActiveChanged;

                SetupKeepAwake();

                SetupKeyboardInput();
                SetupMouseInput();

                if (AppContext.AppSetting.EnableVideoPreview)
                {
                    SetupPreview();
                }
                if (AppContext.AppSetting.EnableVideoBuiltInPreview)
                {
                    SetupBuiltInPreview();
                }

                SetupCustomMenuBarItems();

                OpenPendingPath().FireAndForget(OnException);

                ShowFirstRunPromptIfNeeded().FireAndForget(OnException);
            }
            else
            {
                //TODO
            }
        }

        private void MpvPlayerPage_Unloaded(object sender, RoutedEventArgs e)
        {
            CleanupDisplayInfo();

            _mediaPlayer.PlaylistChanged -= MpvPlayerPage_PlaylistChanged;
            _mediaPlayer.VolumeChanged -= MpvPlayerPage_VolumeChanged;
            _mediaPlayer.WindowChanged -= MpvPlayerPage_WindowChanged;
            _mediaPlayer.MediaInfoChanged -= MpvPlayerPage_MediaInfoChanged;
            _mediaPlayer.DiscMenuActiveChanged -= MpvPlayerPage_DiscMenuActiveChanged;

            CleanupKeepAwake();

            TeardownPlayerView();
            CleanupKeyboardInput();
            CleanupMouseInput();
            CleanupPreview();
            CleanupPlayControl();
            CleanupFullScreen();
            CleanupBuiltInPreview();
            _mediaPlayer.Destroy();
        }

        private async Task CreateAsync()
        {
            InitDisplayInfo();

            var configFolder = await AppData.Current.OpenOrCreateLocalDataFolderAsync(MpvConfigFolderName);
            if (_logger.IsDebugEnabled)
            {
                _logger.Debug("mpv config folder, path={}", configFolder.Path);
            }

            _mediaPlayer.SwapChainChanged += MpvPlayer_SwapChainChanged;
            await _mediaPlayer.InitializeAsync(configFolder.Path, AppContext.AppSetting.LastVideoVolume, _lastColorKind, (int)_lastRefreshRate);

            _isPlayerInitialized = true;

            UpdateDisplayColorOptions();
        }

        private void MpvPlayerPage_VolumeChanged(VolumeChangedEventArgs args)
        {
            AppContext.AppSetting.LastVideoVolume = (int)args.Volume;
        }

        private void AppQuit()
        {
            Application.Current.Exit();
        }

        private void OnException(Exception ex)
        {
            //TODO add notify
            _logger.Error(ex);
        }

        private async Task ShowFirstRunPromptIfNeeded()
        {
            if (!AppContext.AppSetting.IsFirstRun)
            {
                return;
            }

            AppContext.AppSetting.IsFirstRun = false;

            await WelcomeWizardDialog.ShowAsync(XamlRoot);
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            _pendingPaths = null;
            if (e.NavigationMode == NavigationMode.New)
            {
                _pendingPaths = e.Parameter as IReadOnlyList<FileItem>;
            }
        }

        protected override void OnNavigatingFrom(NavigatingCancelEventArgs e)
        {
        }

        private void Page_PreviewKeyDownOrUp(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
        {
            var key = e.OriginalKey;
            e.Handled = key switch
            {
                VirtualKey.Left => true,
                VirtualKey.Right => true,
                VirtualKey.Up => true,
                VirtualKey.Down => true,
                VirtualKey.Space => true,
                _ => false
            };
        }

        void IParameterRefreshSupportView.OnRefresh(object? parameter)
        {
            var paths = parameter as IReadOnlyList<FileItem>;
            if (paths?.Count > 0)
            {
                _pendingPaths = paths;
                OpenPendingPath().FireAndForget(OnException);
            }
        }

        async Task IMpvOptionApplySupport.ApplyMpvOptionAsync(string key, string value)
        {
            if (!_isPlayerInitialized || string.IsNullOrEmpty(key))
            {
                return;
            }

            await Task.Run(() =>
            {
                _mediaPlayer.Command(["set", key, value ?? string.Empty]);
            });
        }

        async Task IMpvCommandApplySupport.ApplyMpvCommandAsync(string command)
        {
            if (!_isPlayerInitialized || string.IsNullOrEmpty(command))
            {
                return;
            }

            await _mediaPlayer.RunCommandAsync(command);
        }
    }
}
