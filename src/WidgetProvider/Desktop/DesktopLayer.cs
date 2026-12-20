using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace CustomWidgets.WidgetProvider.Desktop;

/// <summary>
/// Hosts the desktop window as a borderless, non-activating tool window on the
/// desktop. The host hides itself when another app is foreground; this layer
/// keeps it above the desktop surface, applies the saved position, and owns
/// showing, hiding and the z-order. This works with DWM composition on current
/// Windows 11 builds, where child windows of Progman are not reliably composited
/// into the desktop surface.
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
    /// Shows or hides the host and sets the window opacity in the same step,
    /// so a caller cannot toggle one without the other: a visible but
    /// transparent host stays hit-testable, and a hidden host with opacity 1
    /// flashes on the next show. Showing happens only here, never in
    /// <see cref="Attach"/> or <see cref="Reattach"/>, so a display change or
    /// a shell restart cannot reveal the host while an app is foreground.
    /// </summary>
    /// <param name="visible">Whether the host is shown.</param>
    /// <param name="aboveApps">
    /// Shows the host for the explicit launch: only a topmost window stays
    /// above the app that has the foreground. The desktop path leaves it at
    /// the top of the normal z-order instead.
    /// </param>
    public void SetVisible(bool visible, bool aboveApps = false)
    {
        if (!visible)
        {
            // Hide even when the layer is not attached: a stale WS_VISIBLE
            // window would stay hit-testable although Opacity is zero. The
            // hidden host also drops topmost, so it never stays above the
            // taskbar or another topmost shell surface.
            if (_window != IntPtr.Zero)
            {
                ShowWindow(_window, SwHide);
                bool lowered = SetWindowPos(
                    _window,
                    HwndNotTopmost,
                    0,
                    0,
                    0,
                    0,
                    SwpNoMove | SwpNoSize | SwpNoActivate);
                if (!lowered)
                {
                    Log.Warn("Desktop host could not drop topmost while hidden.");
                }
            }

            if (_target is not null)
            {
                _target.Opacity = 0;
            }

            return;
        }

        if (!IsAttached || _target is null)
        {
            return;
        }

        _target.Opacity = 1;

        if (aboveApps)
        {
            // The explicit launch shows the host for eight seconds even while
            // another app is foreground; only topmost stays above that app.
            bool raised = SetWindowPos(
                _window,
                HwndTopmost,
                0,
                0,
                0,
                0,
                SwpNoMove | SwpNoSize | SwpNoActivate | SwpShowWindow);
            if (!raised)
            {
                Log.Warn("Desktop host could not be shown above apps.");
            }

            return;
        }

        // Showing instead of SW_RESTORE: activating the window would make it
        // the foreground instead of the desktop.
        PlaceZOrder(0, 0, 0, 0, SwpNoMove | SwpNoSize, show: true);
    }

    /// <summary>
    /// Applies position and z-order without changing visibility.
    /// </summary>
    private void Place()
    {
        if (!IsAttached || _target is null)
        {
            return;
        }

        // The scale comes from the window itself, not from VisualTreeHelper:
        // while the host is hidden its visual tree can still report the old
        // scale, for example after a Remote Desktop session changed the
        // display scaling. A stale scale makes the pixel size of the host too
        // small for its cards and squeezes them together.
        double scale;
        uint dpi = GetDpiForWindow(_window);
        if (dpi > 0)
        {
            scale = dpi / 96.0;
        }
        else
        {
            DpiScale fallback = VisualTreeHelper.GetDpi(_target);
            scale = fallback.DpiScaleX;
        }

        int width = Math.Max(1, (int)Math.Round(_widthDip * scale));
        int height = Math.Max(1, (int)Math.Round(_heightDip * scale));
        int left = (int)Math.Round(_target.Left * scale);
        int top = (int)Math.Round(_target.Top * scale);
        PlaceZOrder(left, top, width, height, SwpFrameChanged, show: false);
    }

    /// <summary>
    /// Puts the host at the top of the normal z-order: above the desktop
    /// surface and application windows, below the taskbar and other topmost
    /// shell surfaces. A direct HWND_TOP is ignored for this WPF tool window
    /// on Windows 11, so the host briefly becomes topmost and immediately
    /// non-topmost again. Both the show path and the re-place path end here;
    /// that keeps the z-order independent of the path.
    /// </summary>
    private void PlaceZOrder(int x, int y, int width, int height, uint flags, bool show)
    {
        uint raiseFlags = flags | SwpNoActivate | (show ? SwpShowWindow : 0);
        bool raised = SetWindowPos(_window, HwndTopmost, x, y, width, height, raiseFlags);
        bool lowered = SetWindowPos(_window, HwndNotTopmost, x, y, width, height, flags | SwpNoActivate);
        if (!raised || !lowered)
        {
            Log.Warn($"Desktop host z-order not applied (topmost={raised}, notTopmost={lowered}).");
        }
    }

    [DllImport("user32.dll")]
    private static extern bool IsWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(IntPtr hWnd);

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
