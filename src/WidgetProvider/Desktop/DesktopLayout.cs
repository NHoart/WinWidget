using System.Windows;

namespace CustomWidgets.WidgetProvider.Desktop;

/// <summary>
/// Default size and position of the desktop host. The size is in WPF
/// device-independent pixels and matches the window XAML; the default position
/// puts the host at the top right of the primary work area with a small margin.
/// The reset button in the settings restores exactly these values.
/// </summary>
internal static class DesktopLayout
{
    public const double DefaultWidth = 900;
    public const double DefaultHeight = 340;
    public const double Margin = 28;

    public static Point DefaultPosition(Rect workArea, double width) =>
        new(workArea.Right - width - Margin, workArea.Top + Margin);
}
