using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using System.Linq;
using Windows.Graphics;

namespace mpv_winui.Modules.Common.View
{
    public sealed class WindowsManager
    {
        private readonly Dictionary<string, WeakReference<Window>> _children = [];

        public Window GetOrCreateWindow(string key, Func<Window> creator)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(key);
            ArgumentNullException.ThrowIfNull(creator);

            if (_children.TryGetValue(key, out var weak) && weak.TryGetTarget(out var window))
            {
                return window;
            }

            window = creator();

            var windowRef = new WeakReference<Window>(window);
            _children[key] = windowRef;
            window.Closed += (_, __) =>
            {
                if (_children.TryGetValue(key, out var value) && ReferenceEquals(value, windowRef))
                {
                    _children.Remove(key);
                }
            };

            return window;
        }

        public Window Open(string key, Func<Window> creator, int minWidth, int minHeight)
        {
            var window = GetOrCreateWindow(key, creator);
            window.Activate();

            window.SetWindowMinSize(minWidth, minHeight);

            return window;
        }

        public Window Open(string key, Func<Window> creator, Window? parent, double parentSizePercent, int minWidth, int minHeight)
        {
            var window = GetOrCreateWindow(key, creator);
            window.Activate();

            window.SetWindowMinSize(minWidth, minHeight);
            if (parent != null)
            {
                var position = parent.AppWindow.Position;
                var size = parent.AppWindow.Size;

                var width = size.Width * Math.Max(parentSizePercent, 0.1);
                var height = size.Height * Math.Max(parentSizePercent, 0.1);
                var x = position.X + ((size.Width - width) * 0.5);
                var y = position.Y + ((size.Height - height) * 0.5);

                window.AppWindow.MoveAndResize(new RectInt32((int)x, (int)y, (int)width, (int)height));
            }

            return window;
        }

        public Window Open(string key, Func<Window> creator, Func<Window, (int x, int y, int w, int h)> callbackRaw, int minWidth, int minHeight)
        {
            var window = GetOrCreateWindow(key, creator);
            window.Activate();

            window.SetWindowMinSize(minWidth, minHeight);
            var (x, y, width, height) = callbackRaw(window);
            window.AppWindow.MoveAndResize(new RectInt32(x, y, width, height));
            return window;
        }

        public Window Open(string key, Func<Window> creator, Func<Window, (int x, int y, int w, int h, int minWidth, int minHeight)> callbackRaw)
        {
            var window = GetOrCreateWindow(key, creator);
            window.Activate();

            var (x, y, width, height, minWidth, minHeight) = callbackRaw(window);
            window.SetWindowMinSizeRaw(minWidth, minHeight);
            window.AppWindow.MoveAndResize(new RectInt32(x, y, width, height));
            return window;
        }


        public void Close()
        {
            foreach (var weak in _children.Values.ToArray())
            {
                if (weak.TryGetTarget(out var window))
                {
                    window.Close();
                }
            }
            _children.Clear();
        }

        public void UpdateTheme()
        {
            foreach (var weak in _children.Values)
            {
                if (weak.TryGetTarget(out var window) && window is IWindowStyleRefreshSupport s)
                {
                    s.UpdateTheme();
                }
            }
        }

        public void UpdateBackdrop()
        {
            foreach (var weak in _children.Values)
            {
                if (weak.TryGetTarget(out var window) && window is IWindowStyleRefreshSupport s)
                {
                    s.UpdateBackdrop();
                }
            }
        }
    }
}
