using System.Windows;
using System.Windows.Media;

namespace CustomWidgets.WidgetProvider.Desktop;

/// <summary>
/// Pushes a <see cref="WidgetTheme"/> into the window resources. The window
/// styles reference every colour with DynamicResource, so replacing the brush
/// objects restyles the live window instead of rebuilding it.
/// </summary>
internal static class ThemePalette
{
    public static void Apply(ResourceDictionary resources, WidgetTheme theme)
    {
        resources["CardBrush"] = theme.CreateCardBrush();
        resources["CardBorderBrush"] = theme.CreateCardBorderBrush();

        // The settings panel covers the cards, so it uses the same gradient
        // without the card transparency; nothing underneath may show through.
        resources["OverlayBrush"] = new LinearGradientBrush(
            Opaque(theme.CardTop),
            Opaque(theme.CardBottom),
            90);
        resources["PrimaryTextBrush"] = Solid(theme.PrimaryText);
        resources["SecondaryTextBrush"] = Solid(theme.SecondaryText);
        resources["TertiaryTextBrush"] = Solid(theme.TertiaryText);
        resources["AccentBrush"] = Solid(theme.Accent);
        resources["AccentSoftBrush"] = Solid(theme.AccentSoft);
        resources["InkBrush"] = Solid(theme.Ink);
        resources["ButtonBrush"] = Solid(theme.Button);
        resources["ButtonHoverBrush"] = Solid(theme.ButtonHover);
        resources["ButtonPressedBrush"] = Solid(theme.ButtonPressed);
        resources["TrackBrush"] = Solid(theme.Track);
        resources["CoverSurfaceBrush"] = Solid(theme.CoverSurface);
        resources["CoverFrameBrush"] = Solid(theme.CoverFrame);
        resources["KnobBrush"] = Solid(theme.Knob);
        resources["PlayDiscBrush"] = Solid(theme.PlayDisc);
        resources["PlayDiscHoverBrush"] = Solid(theme.PlayDiscHover);
        resources["PlayDiscPressedBrush"] = Solid(theme.PlayDiscPressed);
    }

    private static Color Opaque(Color color) => Color.FromArgb(0xFF, color.R, color.G, color.B);

    private static SolidColorBrush Solid(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }
}
