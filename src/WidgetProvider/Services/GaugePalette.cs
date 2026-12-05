using System.Globalization;
using Microsoft.Win32;

namespace CustomWidgets.WidgetProvider.Services;

/// <summary>
/// The two colours of a board gauge ring. The optional design supplies both;
/// without a design the rings follow the Windows accent and a soft version of
/// it. The reading itself stays a host-themed text element, so it keeps
/// following the board's light or dark appearance.
/// </summary>
internal readonly record struct GaugePalette(uint Accent, uint Track)
{
    private const uint DarkFallbackAccent = 0xFF4CC2FF;
    private const uint LightFallbackAccent = 0xFF0067C0;
    private const byte TrackAlpha = 0x24;

    internal static GaugePalette Resolve(BoardTheme? theme)
    {
        // The published design wins and needs no registry access. Older theme
        // files have no Accent/Track; they keep the Windows accent until the
        // desktop host republishes the design. A Track without an Accent is
        // kept as a manual override.
        uint? themeTrack = ParseColor(theme?.Track);
        if (ParseColor(theme?.Accent) is { } themeAccent)
        {
            return new GaugePalette(
                Opaque(themeAccent),
                themeTrack ?? WithAlpha(themeAccent, TrackAlpha));
        }

        bool light = ReadDword(
            Registry.CurrentUser,
            @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
            "AppsUseLightTheme") == 1;

        uint systemAccent = ReadAccent() ??
            (light ? LightFallbackAccent : DarkFallbackAccent);
        return new GaugePalette(
            Opaque(systemAccent),
            themeTrack ?? WithAlpha(systemAccent, TrackAlpha));
    }

    /// <summary>Reads the DWM accent, which is stored as 0xAABBGGRR.</summary>
    private static uint? ReadAccent()
    {
        uint? raw = ReadDword(
            Registry.CurrentUser,
            @"Software\Microsoft\Windows\DWM",
            "AccentColor");

        if (raw is not { } abgr || abgr == 0)
        {
            return null;
        }

        uint alpha = (abgr >> 24) & 0xFF;
        uint red = abgr & 0xFF;
        uint green = (abgr >> 8) & 0xFF;
        uint blue = (abgr >> 16) & 0xFF;
        return (alpha << 24) | (red << 16) | (green << 8) | blue;
    }

    /// <summary>Accepts #RRGGBB and #AARRGGBB; anything else falls back.</summary>
    private static uint? ParseColor(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        string text = value.Trim().TrimStart('#');
        if (text.Length == 6)
        {
            text = "FF" + text;
        }

        if (text.Length != 8 ||
            !uint.TryParse(
                text,
                NumberStyles.HexNumber,
                CultureInfo.InvariantCulture,
                out uint argb))
        {
            return null;
        }

        return argb;
    }

    private static uint? ReadDword(RegistryKey root, string path, string name)
    {
        try
        {
            using RegistryKey? key = root.OpenSubKey(path);
            return key?.GetValue(name) switch
            {
                int value => unchecked((uint)value),
                long value => unchecked((uint)value),
                _ => null
            };
        }
        catch (Exception)
        {
            // Theme colours are best effort; the fallback keeps the rings visible.
            return null;
        }
    }

    private static uint WithAlpha(uint argb, byte alpha) =>
        ((uint)alpha << 24) | (argb & 0x00FFFFFF);

    private static uint Opaque(uint argb) =>
        (argb & 0x00FFFFFF) | 0xFF000000;
}
