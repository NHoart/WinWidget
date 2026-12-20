using System.Windows;

namespace CustomWidgets.WidgetProvider.Desktop;

/// <summary>
/// Default size and position of the desktop host. The size is in WPF
/// device-independent pixels and matches the window XAML; the default position
/// centers the host on the primary work area. The reset button in the settings
/// restores exactly these values.
/// </summary>
internal static class DesktopLayout
{
    public const double DefaultWidth = 900;
    public const double DefaultHeight = 340;

    public static Point DefaultPosition(Rect workArea, double width, double height) =>
        new(
            workArea.Left + (workArea.Width - width) / 2,
            workArea.Top + (workArea.Height - height) / 2);
}
