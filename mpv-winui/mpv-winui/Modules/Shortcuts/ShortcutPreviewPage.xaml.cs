using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using mpv_winrt;
using mpv_winui.Modules.Common.Utils;
using NLog;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace mpv_winui.Modules.Shortcuts
{
    public sealed partial class ShortcutPreviewPage : Page
    {
        private static readonly Logger _logger = LogManager.GetLogger("ShortcutPreview");
        private WeakReference<MpvPlayer>? _playerReference;
        private CancellationTokenSource? _reloadCancellation;
        private int _reloadGeneration;

        public ShortcutPreviewPage()
        {
            InitializeComponent();
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is not WeakReference<MpvPlayer> playerReference)
            {
                return;
            }

            _playerReference = playerReference;
            InitializeContent();

            try
            {
                BuiltInShortcutsCheckBox.IsChecked = await ShortcutService.GetDefaultShortcutsIncludedAsync(GetPlayer(), CancellationToken.None);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Read input-default-bindings failed");
                BuiltInShortcutsCheckBox.IsChecked = true;
            }

            try
            {
                await ReloadShortcutsAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Load shortcuts failed");
            }
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);

            _reloadCancellation?.Cancel();
        }

        private void InitializeContent()
        {
            InitializeKeyboard();
            InitializeShortcutList();
        }

        private async Task ReloadShortcutsAsync()
        {
            int generation = ++_reloadGeneration;

            _reloadCancellation?.Cancel();
            _reloadCancellation?.Dispose();
            _reloadCancellation = new CancellationTokenSource();
            var cancellationToken = _reloadCancellation.Token;

            ReloadButton.IsEnabled = false;

            try
            {
                var player = GetPlayer();

                var shortcuts = await ShortcutService.GetMpvShortcutsAsync(player, BuiltInShortcutsCheckBox.IsChecked == true, cancellationToken);
                if (generation != _reloadGeneration)
                {
                    return;
                }

                _mpvShortcuts = shortcuts;
                RebuildShortcutLookup();
                UpdateShortcutVisuals();
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                if (generation == _reloadGeneration)
                {
                    ReloadButton.IsEnabled = true;
                }
            }
        }

        private void UpdateShortcutVisuals()
        {
            UpdateShortcutDetails();
            UpdateSelectedKeyPanel();
        }

        private MpvPlayer? GetPlayer()
        {
            MpvPlayer? player = null;
            _playerReference?.TryGetTarget(out player);
            return player;
        }
    }
}
