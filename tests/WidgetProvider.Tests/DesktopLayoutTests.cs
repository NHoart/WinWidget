using System;
using System.IO;
using System.Text.Json;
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
    public void DefaultPositionCentersTheHostOnTheWorkArea()
    {
        var workArea = new Rect(0, 0, 1920, 1040);

        Point position = DesktopLayout.DefaultPosition(
            workArea,
            DesktopLayout.DefaultWidth,
            DesktopLayout.DefaultHeight);

        Assert.Equal((workArea.Width - DesktopLayout.DefaultWidth) / 2, position.X);
        Assert.Equal((workArea.Height - DesktopLayout.DefaultHeight) / 2, position.Y);
        Assert.Equal(
            workArea.Left + workArea.Width / 2,
            position.X + DesktopLayout.DefaultWidth / 2);
        Assert.Equal(
            workArea.Top + workArea.Height / 2,
            position.Y + DesktopLayout.DefaultHeight / 2);
    }

    [Fact]
    public void DefaultPositionCentersOnAnOffsetWorkArea()
    {
        // A taskbar or a second monitor moves the work area origin.
        var workArea = new Rect(100, 40, 1280, 720);

        Point position = DesktopLayout.DefaultPosition(
            workArea,
            DesktopLayout.DefaultWidth,
            DesktopLayout.DefaultHeight);

        Assert.Equal(100 + (1280 - DesktopLayout.DefaultWidth) / 2, position.X);
        Assert.Equal(40 + (720 - DesktopLayout.DefaultHeight) / 2, position.Y);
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

    [Fact]
    public void SettingsPanelOffersBothCardSwitches()
    {
        string path = Path.Combine(
            FindRepositoryRoot(),
            "src",
            "WidgetProvider",
            "Desktop",
            "DesktopHostWindow.xaml");
        string xaml = File.ReadAllText(path);

        Assert.Contains("x:Name=\"NowPlayingCard\"", xaml, StringComparison.Ordinal);
        Assert.Contains("x:Name=\"SystemCard\"", xaml, StringComparison.Ordinal);
        Assert.Contains("x:Name=\"NowPlayingCardToggle\"", xaml, StringComparison.Ordinal);
        Assert.Contains("x:Name=\"SystemCardToggle\"", xaml, StringComparison.Ordinal);
        Assert.Contains("Text=\"Jetzt läuft\"", xaml, StringComparison.Ordinal);
        Assert.Contains("Text=\"System\"", xaml, StringComparison.Ordinal);
        Assert.Contains("Checked=\"OnCardToggleChanged\"", xaml, StringComparison.Ordinal);
    }

    [Fact]
    public void MissingCardSwitchesInOldSettingsShowBothCards()
    {
        DesktopHostSettings settings = JsonSerializer.Deserialize<DesktopHostSettings>(
            "{\"Left\":100,\"Top\":50,\"ShowCpu\":false}")!;

        Assert.True(settings.ShowNowPlaying);
        Assert.True(settings.ShowSystem);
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
