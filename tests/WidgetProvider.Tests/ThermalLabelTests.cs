using System;
using System.IO;
using Xunit;

namespace CustomWidgets.WidgetProvider.Tests;

/// <summary>
/// The desktop host and the board card name the same metric. The host's label
/// lives in XAML, the card's in Cards.cs, so a rename has to touch both; this
/// check fails when only one of them changes.
/// </summary>
public sealed class ThermalLabelTests
{
    [Fact]
    public void TheHostAndTheCardUseTheSameAcpiLabel()
    {
        string root = FindRepositoryRoot();
        string host = File.ReadAllText(
            Path.Combine(root, "src", "WidgetProvider", "Desktop", "DesktopHostWindow.xaml"));
        string cards = File.ReadAllText(Path.Combine(root, "src", "WidgetProvider", "Cards.cs"));

        Assert.Contains("Text=\"ACPI\"", host, StringComparison.Ordinal);
        Assert.DoesNotContain("Text=\"TEMP\"", host, StringComparison.Ordinal);
        Assert.Contains("\"ACPI\"", cards, StringComparison.Ordinal);
        Assert.DoesNotContain("TEMP", cards, StringComparison.Ordinal);
    }

    private static string FindRepositoryRoot()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            string layer = Path.Combine(directory.FullName, "src", "WidgetProvider", "Desktop", "DesktopLayer.cs");
            if (File.Exists(layer))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException(
            "Repository root not found; the thermal label check needs the source tree.");
    }
}
