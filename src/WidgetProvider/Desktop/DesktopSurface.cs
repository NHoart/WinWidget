namespace CustomWidgets.WidgetProvider.Desktop;

/// <summary>
/// Window classes that mark the desktop as the surface the user works with.
/// The taskbar is not one of them: clicking it gives the taskbar the
/// foreground while the user switches to another app.
/// </summary>
internal static class DesktopSurface
{
    /// <summary>
    /// Pass the class of the foreground window's root window, so a child such
    /// as the desktop icon list resolves to the desktop. Win + D raises a
    /// WorkerW wallpaper layer, which holds the foreground until an app
    /// returns.
    /// </summary>
    public static bool IsDesktopClass(string? className) =>
        className is "Progman" or "WorkerW";
}
