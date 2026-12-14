using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using mpv_winui.Modules.Common.Utils;
using System;
using WinRT;

namespace mpv_winui.Modules.Common.View
{
    public static class WindowExtensions
    {
        extension(Window window)
        {
            public void ShowAndForegroundWindow()
            {
                Win32WindowHelper.ShowAndForegroundWindow(window);
            }

            public void SetWindowMinSize(int minWidth, int minHeight)
            {
                if (minWidth <= 0 || minHeight <= 0)
                {
                    return;
                }

                if (window.AppWindow.Presenter.Kind != AppWindowPresenterKind.Overlapped)
                {
                    return;
                }

                var overlappedPresenter = window.AppWindow.Presenter.As<OverlappedPresenter>();
                if (overlappedPresenter == null)
                {
                    return;
                }

                var scale = Win32WindowHelper.GetWindowScale(window);
                if (scale <= 0)
                {
                    scale = 1;
                }

                overlappedPresenter.PreferredMinimumWidth = (int)Math.Round(minWidth * scale);
                overlappedPresenter.PreferredMinimumHeight = (int)Math.Round(minHeight * scale);
            }

            public void SetWindowMinSizeRaw(int minWidth, int minHeight)
            {
                if (minWidth <= 0 || minHeight <= 0)
                {
                    return;
                }

                if (window.AppWindow.Presenter.Kind != AppWindowPresenterKind.Overlapped)
                {
                    return;
                }

                var overlappedPresenter = window.AppWindow.Presenter.As<OverlappedPresenter>();
                if (overlappedPresenter == null)
                {
                    return;
                }

                overlappedPresenter.PreferredMinimumWidth = minWidth;
                overlappedPresenter.PreferredMinimumHeight = minHeight;
            }
        }
    }
}
