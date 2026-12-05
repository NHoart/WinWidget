using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace CustomWidgets.WidgetProvider.Desktop;

/// <summary>
/// Positions the host as a borderless, non-activating tool window on the desktop.
/// The host hides itself when another app is foreground; this layer only keeps it
/// above the desktop surface and applies the saved position. This works with DWM
/// composition on current Windows 11 builds, where child windows of Progman are
/// not reliably composited into the desktop surface.
/// </summary>
internal sealed class DesktopLayer
{
    private const int GwlExStyle = -20;
    private const int WsExNoActivate = 0x08000000;
    private const int WsExToolWindow = 0x00000080;

    private const uint SwpNoActivate = 0x0010;
    private const uint SwpFrameChanged = 0x0020;
    private const uint SwpShowWindow = 0x0040;
    private const uint SwpNoMove = 0x0002;
    private const uint SwpNoSize = 0x0001;
    private const int SwHide = 0;
    private static readonly IntPtr HwndTopmost = new(-1);
    private static readonly IntPtr HwndNotTopmost = new(-2);

    private IntPtr _window;
    private Window? _target;
    private double _widthDip;
    private double _heightDip;

    public bool IsAttached => _window != IntPtr.Zero && IsWindow(_window);

    public bool Attach(Window window, double widthDip, double heightDip)
    {
        _window = new WindowInteropHelper(window).Handle;
        if (_window == IntPtr.Zero || widthDip <= 0 || heightDip <= 0)
        {
            return false;
        }

        _target = window;
        _widthDip = widthDip;
        _heightDip = heightDip;

        int exStyle = GetWindowLong(_window, GwlExStyle);
        SetWindowLong(_window, GwlExStyle, exStyle | WsExNoActivate | WsExToolWindow);

        Place();
        Log.Info("Desktop host window positioned on the desktop.");
        return IsAttached;
    }

    public void Reattach(Window window, double widthDip, double heightDip)
    {
        if (!IsAttached)
        {
            Attach(window, widthDip, heightDip);
            return;
        }

        _target = window;
        _widthDip = widthDip;
        _heightDip = heightDip;
        Place();
    }

    /// <summary>
    /// Shows or hides the host. Showing happens only here, never in
    /// <see cref="Attach"/> or <see cref="Reattach"/>, so a display change or
    /// a shell restart cannot reveal the host while an app is foreground.
    /// </summary>
    public void SetDesktopVisible(bool visible)
    {
        if (!visible)
        {
            // Hide even when the layer is not attached: a stale WS_VISIBLE
            // window would stay hit-testable although Opacity is zero.
            if (_window != IntPtr.Zero)
            {
                ShowWindow(_window, SwHide);

                // Drop topmost while hidden, so the hidden host never stays
                // above the taskbar or another topmost shell surface.
                SetWindowPos(
                    _window,
                    HwndNotTopmost,
                    0,
                    0,
                    0,
                    0,
                    SwpNoMove | SwpNoSize | SwpNoActivate);
            }

            return;
        }

        if (!IsAttached || _target is null)
        {
            return;
        }

        // A single topmost show is the proven path on Windows 11: it keeps the
        // host above the desktop surface. SWP_SHOWWINDOW replaces SW_RESTORE,
        // which would activate the window and make it the foreground instead
        // of the desktop.
        SetWindowPos(
            _window,
            HwndTopmost,
            0,
            0,
            0,
            0,
            SwpNoMove | SwpNoSize | SwpNoActivate | SwpShowWindow);
    }

    /// <summary>
    /// Applies position and z-order without changing visibility. The topmost
    /// step only breaks this WPF tool window out of the desktop's z-order;
    /// the immediate non-topmost step leaves the host behind the taskbar and
    /// other topmost shell surfaces. Showing and hiding is up to
    /// <see cref="SetDesktopVisible"/>.
    /// </summary>
    private void Place()
    {
        if (!IsAttached || _target is null)
        {
            return;
        }

        DpiScale dpi = VisualTreeHelper.GetDpi(_target);
        int width = Math.Max(1, (int)Math.Round(_widthDip * dpi.DpiScaleX));
        int height = Math.Max(1, (int)Math.Round(_heightDip * dpi.DpiScaleY));
        int left = (int)Math.Round(_target.Left * dpi.DpiScaleX);
        int top = (int)Math.Round(_target.Top * dpi.DpiScaleY);
        // Raising directly with HWND_TOP is ignored for this WPF tool window on
        // Windows 11: it stays below Progman and is therefore invisible. Making
        // it briefly topmost and immediately non-topmost reliably places it at
        // the top of the normal z-order, above application windows but behind
        // the taskbar and other topmost shell surfaces. This path never shows
        // the window: showing is up to SetDesktopVisible.
        SetWindowPos(
            _window,
            HwndTopmost,
            left,
            top,
            width,
            height,
            SwpNoActivate | SwpFrameChanged);

        SetWindowPos(
            _window,
            HwndNotTopmost,
            left,
            top,
            width,
            height,
            SwpNoActivate | SwpFrameChanged);
    }

    [DllImport("user32.dll")]
    private static extern bool IsWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hWnd, int index);

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int index, int newStyle);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(
        IntPtr hWnd,
        IntPtr insertAfter,
        int x,
        int y,
        int width,
        int height,
        uint flags);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int command);
}
