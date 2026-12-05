using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Xunit;

namespace CustomWidgets.WidgetProvider.Tests;

/// <summary>
/// The host's visibility has one owner: <c>DesktopLayer.SetVisible</c> sets the
/// window opacity and the native window state in the same call. These checks
/// fail as soon as a caller sets one of them on its own again, which is how the
/// host once became visible but transparent and stayed hit-testable.
/// </summary>
public sealed class VisibilityOwnershipTests
{
    private static readonly string Desktop = Path.Combine("src", "WidgetProvider", "Desktop");

    [Fact]
    public void OnlyTheDesktopLayerSetsTheHostOpacity() =>
        AssertNoMatches(
            @"(?<!ToggleValue\.)\bOpacity\s*=",
            Desktop,
            skipLayer: true,
            "The window opacity must be set in DesktopLayer.SetVisible only:");

    [Fact]
    public void NativeShowAndHideStayInTheDesktopLayer() =>
        AssertNoMatches(
            @"\bShowWindow\s*\(",
            Desktop,
            skipLayer: true,
            "Native show/hide of the host must stay in DesktopLayer.SetVisible:");

    [Fact]
    public void TheOldSplitEntryPointIsGone() =>
        AssertNoMatches(
            @"\bSetDesktopVisible\s*\(",
            Path.Combine("src", "WidgetProvider"),
            skipLayer: false,
            "SetVisible is the only entry point; SetDesktopVisible must not come back:");

    private static void AssertNoMatches(string pattern, string folder, bool skipLayer, string message)
    {
        List<string> offenders = Find(pattern, folder, skipLayer);
        Assert.True(
            offenders.Count == 0,
            message + Environment.NewLine + string.Join(Environment.NewLine, offenders));
    }

    private static List<string> Find(string pattern, string folder, bool skipLayer)
    {
        var regex = new Regex(pattern, RegexOptions.Compiled);
        var offenders = new List<string>();
        foreach (string path in SourceFiles(folder))
        {
            if (skipLayer && path.EndsWith("DesktopLayer.cs", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            string[] lines = File.ReadAllLines(path);
            for (int index = 0; index < lines.Length; index++)
            {
                if (regex.IsMatch(lines[index]))
                {
                    offenders.Add($"{path}:{index + 1}: {lines[index].Trim()}");
                }
            }
        }

        return offenders;
    }

    private static IEnumerable<string> SourceFiles(string folder)
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            string layer = Path.Combine(directory.FullName, "src", "WidgetProvider", "Desktop", "DesktopLayer.cs");
            if (File.Exists(layer))
            {
                break;
            }

            directory = directory.Parent;
        }

        if (directory is null)
        {
            throw new InvalidOperationException(
                "Repository root not found; the visibility ownership check needs the source tree.");
        }

        string source = Path.Combine(directory.FullName, folder);
        foreach (string path in Directory.EnumerateFiles(source, "*.cs", SearchOption.AllDirectories))
        {
            if (path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}") ||
                path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"))
            {
                continue;
            }

            yield return path;
        }
    }
}
