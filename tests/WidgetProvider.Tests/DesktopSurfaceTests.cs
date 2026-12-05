using CustomWidgets.WidgetProvider.Desktop;
using Xunit;

namespace CustomWidgets.WidgetProvider.Tests;

public sealed class DesktopSurfaceTests
{
    [Theory]
    [InlineData("Progman")]
    [InlineData("WorkerW")]
    public void DesktopRootClassesCountAsTheDesktop(string className) =>
        Assert.True(DesktopSurface.IsDesktopClass(className));

    [Theory]
    [InlineData("Shell_TrayWnd")]
    [InlineData("Shell_SecondaryTrayWnd")]
    [InlineData("SysListView32")]
    [InlineData("CabinetWClass")]
    [InlineData("Chrome_WidgetWin_1")]
    [InlineData("")]
    [InlineData(null)]
    public void TaskbarAndApplicationClassesAreNotTheDesktop(string? className) =>
        Assert.False(DesktopSurface.IsDesktopClass(className));
}
