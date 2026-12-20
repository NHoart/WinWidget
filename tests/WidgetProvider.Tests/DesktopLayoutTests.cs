using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using CustomWidgets.WidgetProvider.Desktop;
using Xunit;

namespace CustomWidgets.WidgetProvider.Tests;

/// <summary>
/// The reset button restores the default layout of the desktop host. These
/// checks keep the default position at the top right with a small margin and
/// keep the constants in line with the window XAML.
/// </summary>
public sealed class DesktopLayoutTests
{
    [Fact]
    public void DefaultPositionSitsAtTheTopRightOfTheWorkArea()
    {
        var workArea = new Rect(0, 0, 1920, 1040);

        Point position = DesktopLayout.DefaultPosition(workArea, DesktopLayout.DefaultWidth);

        Assert.Equal(workArea.Right - DesktopLayout.DefaultWidth - DesktopLayout.Margin, position.X);
        Assert.Equal(workArea.Top + DesktopLayout.Margin, position.Y);
    }

    [Fact]
    public void WindowXamlUsesTheDefaultSize()
    {
        string path = Path.Combine(
            FindRepositoryRoot(),
            "src",
            "WidgetProvider",
            "Desktop",
            "DesktopHostWindow.xaml");
        string xaml = File.ReadAllText(path);

        Assert.Matches(
            new Regex($"Width=\"{DesktopLayout.DefaultWidth}\"", RegexOptions.CultureInvariant),
            xaml);
        Assert.Matches(
            new Regex($"Height=\"{DesktopLayout.DefaultHeight}\"", RegexOptions.CultureInvariant),
            xaml);
    }

    [Fact]
    public void SettingsPanelOffersTheResetButton()
    {
        string path = Path.Combine(
            FindRepositoryRoot(),
            "src",
            "WidgetProvider",
            "Desktop",
            "DesktopHostWindow.xaml");
        string xaml = File.ReadAllText(path);

        Assert.Contains("Content=\"Format zurücksetzen\"", xaml, StringComparison.Ordinal);
        Assert.Contains("Click=\"OnResetLayoutClick\"", xaml, StringComparison.Ordinal);
    }

    private static string FindRepositoryRoot()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            string marker = Path.Combine(
                directory.FullName,
                "src",
                "WidgetProvider",
                "Desktop",
                "DesktopLayout.cs");
            if (File.Exists(marker))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException("Repository root not found.");
    }
}
