using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CustomWidgets.WidgetProvider.Services;

namespace CustomWidgets.WidgetProvider.Desktop;

/// <summary>
/// Turns a desktop design into the optional board payload: a small vertical
/// gradient PNG with the theme accent on top, the matching light or dark text
/// tone, and the exact accent and track colours for the gauge rings. The
/// provider applies all of them to the existing Adaptive Cards.
/// </summary>
internal static class BoardThemePublisher
{
    private const int ImageWidth = 320;
    private const int ImageHeight = 180;
    private const int AccentHeight = 6;

    public static bool Publish(WidgetTheme theme, bool enabled)
    {
        try
        {
            if (!enabled)
            {
                return BoardTheme.Clear();
            }

            return BoardTheme.Save(new BoardTheme
            {
                Enabled = true,
                Key = theme.Key,
                Name = theme.Name,
                BackgroundImage = CreateBackground(theme),
                TextColor = UsesLightText(theme.PrimaryText) ? "light" : "dark",
                Accent = ToHex(theme.Accent),
                Track = ToHex(theme.Track)
            });
        }
        catch (Exception ex)
        {
            Log.Warn(
                $"Board theme for {theme.Key} could not be published: " +
                $"{ex.GetType().Name}: {ex.Message}");
            return false;
        }
    }

    private static string CreateBackground(WidgetTheme theme)
    {
        LinearGradientBrush gradient = theme.CreateCardBrush(opaque: true);
        gradient.Freeze();

        var accent = new SolidColorBrush(Opaque(theme.Accent));
        accent.Freeze();

        var visual = new DrawingVisual();
        using (DrawingContext context = visual.RenderOpen())
        {
            context.DrawRectangle(
                gradient,
                null,
                new Rect(0, 0, ImageWidth, ImageHeight));
            context.DrawRectangle(
                accent,
                null,
                new Rect(0, 0, ImageWidth, AccentHeight));
        }

        var bitmap = new RenderTargetBitmap(
            ImageWidth,
            ImageHeight,
            96,
            96,
            PixelFormats.Pbgra32);
        bitmap.Render(visual);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));

        using var stream = new MemoryStream();
        encoder.Save(stream);
        return "data:image/png;base64," + Convert.ToBase64String(stream.ToArray());
    }

    private static string ToHex(Color color) =>
        $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}";

    private static bool UsesLightText(Color color) => Luminance(color) > 0.5;

    private static double Luminance(Color color)
    {
        static double Channel(byte value)
        {
            double channel = value / 255.0;
            return channel <= 0.04045
                ? channel / 12.92
                : Math.Pow((channel + 0.055) / 1.055, 2.4);
        }

        return 0.2126 * Channel(color.R) +
               0.7152 * Channel(color.G) +
               0.0722 * Channel(color.B);
    }

    private static Color Opaque(Color color) =>
        Color.FromArgb(0xFF, color.R, color.G, color.B);
}
