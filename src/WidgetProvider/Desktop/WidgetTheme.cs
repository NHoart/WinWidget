using System.Windows;
using System.Windows.Media;

namespace CustomWidgets.WidgetProvider.Desktop;

/// <summary>
/// One selectable look of the desktop host. Every colour corresponds to a brush
/// key in <c>DesktopHostWindow.xaml</c>. That file holds the default Graphite
/// palette, which is also what <c>scripts\GenerateAssets.ps1</c> reads for the
/// widget-picker artwork.
/// </summary>
internal sealed class WidgetTheme
{
    public required string Key { get; init; }

    public required string Name { get; init; }

    /// <summary>Short label under the design name; it must fit a gallery tile.</summary>
    public required string Note { get; init; }

    /// <summary>Full design description for the tooltip and accessible name.</summary>
    public required string Description { get; init; }

    public required Color CardTop { get; init; }

    public required Color CardBottom { get; init; }

    public required Color CardBorderTop { get; init; }

    public required Color CardBorderMiddle { get; init; }

    public required Color CardBorderBottom { get; init; }

    public required Color PrimaryText { get; init; }

    public required Color SecondaryText { get; init; }

    public required Color TertiaryText { get; init; }

    public required Color Accent { get; init; }

    public required Color AccentSoft { get; init; }

    public required Color Ink { get; init; }

    public required Color Button { get; init; }

    public required Color ButtonHover { get; init; }

    public required Color ButtonPressed { get; init; }

    public required Color Track { get; init; }

    public required Color CoverSurface { get; init; }

    public required Color CoverFrame { get; init; }

    public required Color Knob { get; init; }

    public required Color PlayDisc { get; init; }

    public required Color PlayDiscHover { get; init; }

    public required Color PlayDiscPressed { get; init; }

    /// <summary>
    /// Builds the card surface for both the window and the gallery preview, so
    /// the swatch cannot show a different gradient than the applied theme.
    /// The optional opaque variant is also used for the board background PNG.
    /// </summary>
    public LinearGradientBrush CreateCardBrush(bool opaque = false)
    {
        var brush = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(0, 1)
        };
        brush.GradientStops.Add(new GradientStop(
            opaque ? Opaque(CardTop) : CardTop, 0));
        brush.GradientStops.Add(new GradientStop(
            opaque ? Opaque(CardBottom) : CardBottom, 1));
        return brush;
    }

    private static Color Opaque(Color color) =>
        Color.FromArgb(0xFF, color.R, color.G, color.B);

    public LinearGradientBrush CreateCardBorderBrush()
    {
        var brush = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(0, 1)
        };
        brush.GradientStops.Add(new GradientStop(CardBorderTop, 0));
        brush.GradientStops.Add(new GradientStop(CardBorderMiddle, 0.45));
        brush.GradientStops.Add(new GradientStop(CardBorderBottom, 1));
        return brush;
    }

    /// <summary>
    /// Reads the default (Graphite) palette from the window resources. The XAML
    /// stays the single source for those values: the picker artwork and the
    /// gallery tile both derive from it.
    /// </summary>
    public static WidgetTheme FromWindowResources(ResourceDictionary resources)
    {
        return new WidgetTheme
        {
            Key = WidgetThemes.DefaultKey,
            Name = "Graphit",
            Note = "Graphit · Eisblau",
            Description = "Kühles Graphit mit Eisblau",
            CardTop = GradientStop(resources, "CardBrush", 0),
            CardBottom = GradientStop(resources, "CardBrush", 1),
            CardBorderTop = GradientStop(resources, "CardBorderBrush", 0),
            CardBorderMiddle = GradientStop(resources, "CardBorderBrush", 1),
            CardBorderBottom = GradientStop(resources, "CardBorderBrush", 2),
            PrimaryText = BrushColor(resources, "PrimaryTextBrush"),
            SecondaryText = BrushColor(resources, "SecondaryTextBrush"),
            TertiaryText = BrushColor(resources, "TertiaryTextBrush"),
            Accent = BrushColor(resources, "AccentBrush"),
            AccentSoft = BrushColor(resources, "AccentSoftBrush"),
            Ink = BrushColor(resources, "InkBrush"),
            Button = BrushColor(resources, "ButtonBrush"),
            ButtonHover = BrushColor(resources, "ButtonHoverBrush"),
            ButtonPressed = BrushColor(resources, "ButtonPressedBrush"),
            Track = BrushColor(resources, "TrackBrush"),
            CoverSurface = BrushColor(resources, "CoverSurfaceBrush"),
            CoverFrame = BrushColor(resources, "CoverFrameBrush"),
            Knob = BrushColor(resources, "KnobBrush"),
            PlayDisc = BrushColor(resources, "PlayDiscBrush"),
            PlayDiscHover = BrushColor(resources, "PlayDiscHoverBrush"),
            PlayDiscPressed = BrushColor(resources, "PlayDiscPressedBrush")
        };
    }

    private static Color GradientStop(
        ResourceDictionary resources,
        string key,
        int index) =>
        ((LinearGradientBrush)resources[key]).GradientStops[index].Color;

    private static Color BrushColor(ResourceDictionary resources, string key) =>
        ((SolidColorBrush)resources[key]).Color;

    /// <summary>Reads #RRGGBB or #AARRGGBB; the palette table stays readable.</summary>
    public static Color Hex(string value)
    {
        string text = value.Trim().TrimStart('#');
        uint argb = text.Length switch
        {
            6 => 0xFF000000u | Convert.ToUInt32(text, 16),
            8 => Convert.ToUInt32(text, 16),
            _ => throw new FormatException(
                $"'{value}' is not a #RRGGBB or #AARRGGBB colour.")
        };

        return Color.FromArgb(
            (byte)(argb >> 24),
            (byte)(argb >> 16),
            (byte)(argb >> 8),
            (byte)argb);
    }
}

/// <summary>
/// The six looks offered in the design gallery. Graphite is read from the
/// window XAML, so its palette and the widget-picker artwork cannot drift
/// apart; the remaining five are defined here.
/// </summary>
internal static class WidgetThemes
{
    public const string DefaultKey = "graphite";

    /// <summary>
    /// The five further designs. Graphite is not listed here: the host reads it
    /// from the window XAML at startup, so the default palette has exactly one
    /// source and the widget-picker artwork cannot drift from the applied design.
    /// </summary>
    private static IReadOnlyList<WidgetTheme> Additional { get; } = new[]
    {
        new WidgetTheme
        {
            Key = "midnight",
            Name = "Mitternacht",
            Note = "Marineblau · Cyan",
            Description = "Tiefes Marineblau mit Cyan",
            CardTop = Hex("#F40D1524"),
            CardBottom = Hex("#F0060B15"),
            CardBorderTop = Hex("#2B8FC4FF"),
            CardBorderMiddle = Hex("#148FC4FF"),
            CardBorderBottom = Hex("#0C8FC4FF"),
            PrimaryText = Hex("#F5F2F7FF"),
            SecondaryText = Hex("#A6C6D6EE"),
            TertiaryText = Hex("#B0A9C2DA"),
            Accent = Hex("#FF6FD3F2"),
            AccentSoft = Hex("#2A6FD3F2"),
            Ink = Hex("#FF061018"),
            Button = Hex("#12A8C6FF"),
            ButtonHover = Hex("#1FA8C6FF"),
            ButtonPressed = Hex("#2BA8C6FF"),
            Track = Hex("#1CA8C6FF"),
            CoverSurface = Hex("#14A8C6FF"),
            CoverFrame = Hex("#1FA8C6FF"),
            Knob = Hex("#F2EAF3FF"),
            PlayDisc = Hex("#FFE9F6FF"),
            PlayDiscHover = Hex("#FFD3ECFC"),
            PlayDiscPressed = Hex("#FFBCDCF2")
        },
        new WidgetTheme
        {
            Key = "lavender",
            Name = "Lavendel",
            Note = "Violett · Lila",
            Description = "Dunkles Violett mit zartem Lila",
            CardTop = Hex("#F4161424"),
            CardBottom = Hex("#F00C0A16"),
            CardBorderTop = Hex("#2BC9B9FF"),
            CardBorderMiddle = Hex("#14C9B9FF"),
            CardBorderBottom = Hex("#0CC9B9FF"),
            PrimaryText = Hex("#F5F7F4FF"),
            SecondaryText = Hex("#A6D2C9EF"),
            TertiaryText = Hex("#B0B6ABD8"),
            Accent = Hex("#FFC3B2F7"),
            AccentSoft = Hex("#2AC3B2F7"),
            Ink = Hex("#FF120D1E"),
            Button = Hex("#12D8C9FF"),
            ButtonHover = Hex("#1FD8C9FF"),
            ButtonPressed = Hex("#2BD8C9FF"),
            Track = Hex("#1CD8C9FF"),
            CoverSurface = Hex("#14D8C9FF"),
            CoverFrame = Hex("#1FD8C9FF"),
            Knob = Hex("#F2F4F0FF"),
            PlayDisc = Hex("#FFF5F2FF"),
            PlayDiscHover = Hex("#FFE8E1FF"),
            PlayDiscPressed = Hex("#FFD7CCFB")
        },
        new WidgetTheme
        {
            Key = "ocean",
            Name = "Ozean",
            Note = "Petrol · Mint",
            Description = "Tiefes Petrol mit Mint",
            CardTop = Hex("#F40B1C1D"),
            CardBottom = Hex("#F0041011"),
            CardBorderTop = Hex("#2BA0EFE0"),
            CardBorderMiddle = Hex("#14A0EFE0"),
            CardBorderBottom = Hex("#0CA0EFE0"),
            PrimaryText = Hex("#F5F0FFFC"),
            SecondaryText = Hex("#A6C2E6E0"),
            TertiaryText = Hex("#8CC2E6E0"),
            Accent = Hex("#FF7FE3C4"),
            AccentSoft = Hex("#2A7FE3C4"),
            Ink = Hex("#FF04140F"),
            Button = Hex("#12A8FFE8"),
            ButtonHover = Hex("#1FA8FFE8"),
            ButtonPressed = Hex("#2BA8FFE8"),
            Track = Hex("#1CA8FFE8"),
            CoverSurface = Hex("#14A8FFE8"),
            CoverFrame = Hex("#1FA8FFE8"),
            Knob = Hex("#F2F0FFF9"),
            PlayDisc = Hex("#FFF0FFF9"),
            PlayDiscHover = Hex("#FFDDF9ED"),
            PlayDiscPressed = Hex("#FFC5F0DF")
        },
        new WidgetTheme
        {
            Key = "sand",
            Name = "Sand",
            Note = "Creme · Terrakotta",
            Description = "Warmes Creme mit Terrakotta",
            CardTop = Hex("#FAF8F3EB"),
            CardBottom = Hex("#FAF0E9DD"),
            CardBorderTop = Hex("#26000000"),
            CardBorderMiddle = Hex("#14000000"),
            CardBorderBottom = Hex("#0C000000"),
            PrimaryText = Hex("#FF2A251F"),
            SecondaryText = Hex("#FF55493C"),
            TertiaryText = Hex("#FF72675A"),
            Accent = Hex("#FFA8492A"),
            AccentSoft = Hex("#2AA8492A"),
            Ink = Hex("#FFFFF9F2"),
            Button = Hex("#12000000"),
            ButtonHover = Hex("#1F000000"),
            ButtonPressed = Hex("#2B000000"),
            Track = Hex("#1C000000"),
            CoverSurface = Hex("#14000000"),
            CoverFrame = Hex("#1F000000"),
            Knob = Hex("#FF6B6154"),
            PlayDisc = Hex("#FF2C2620"),
            PlayDiscHover = Hex("#FF3B342C"),
            PlayDiscPressed = Hex("#FF4B4238")
        },
        new WidgetTheme
        {
            Key = "rose",
            Name = "Rosé",
            Note = "Blush · Beere",
            Description = "Zartes Blush mit Beere",
            CardTop = Hex("#FAFBF3F5"),
            CardBottom = Hex("#FAF7E6EC"),
            CardBorderTop = Hex("#26000000"),
            CardBorderMiddle = Hex("#14000000"),
            CardBorderBottom = Hex("#0C000000"),
            PrimaryText = Hex("#FF2F2226"),
            SecondaryText = Hex("#FF5A454B"),
            TertiaryText = Hex("#FF7B646B"),
            Accent = Hex("#FFB03A5B"),
            AccentSoft = Hex("#2AB03A5B"),
            Ink = Hex("#FFFFF5F7"),
            Button = Hex("#12000000"),
            ButtonHover = Hex("#1F000000"),
            ButtonPressed = Hex("#2B000000"),
            Track = Hex("#1C000000"),
            CoverSurface = Hex("#14000000"),
            CoverFrame = Hex("#1F000000"),
            Knob = Hex("#FF7C5F67"),
            PlayDisc = Hex("#FF3A262E"),
            PlayDiscHover = Hex("#FF4A333C"),
            PlayDiscPressed = Hex("#FF5B414B")
        }
    };

    /// <summary>
    /// Composes the gallery list around the default design, which the caller
    /// reads from the window XAML before any theme is applied. The first entry
    /// is always the default.
    /// </summary>
    public static IReadOnlyList<WidgetTheme> Build(WidgetTheme defaultTheme)
    {
        var themes = new List<WidgetTheme>(Additional.Count + 1)
        {
            defaultTheme
        };
        themes.AddRange(Additional);
        return themes;
    }

    /// <summary>
    /// Resolves a stored key. Unknown or missing keys fall back to the default
    /// (Graphite), which keeps settings files from older versions valid.
    /// </summary>
    public static WidgetTheme Find(IReadOnlyList<WidgetTheme> themes, string? key)
    {
        if (!string.IsNullOrWhiteSpace(key))
        {
            string candidate = key.Trim();
            foreach (WidgetTheme theme in themes)
            {
                if (string.Equals(theme.Key, candidate, StringComparison.OrdinalIgnoreCase))
                {
                    return theme;
                }
            }
        }

        return themes[0];
    }

    private static Color Hex(string value) => WidgetTheme.Hex(value);
}
