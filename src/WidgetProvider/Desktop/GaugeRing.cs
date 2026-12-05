using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace CustomWidgets.WidgetProvider.Desktop;

/// <summary>
/// Shared gauge drawing. The WPF control and the board's PNG renderer both call
/// this class, so the ring, its stroke and its arc cannot drift apart between
/// the desktop host and the Windows widgets.
/// </summary>
internal static class GaugeRing
{
    private static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");

    // Lazy: the board's PNG renderer only calls DrawRing and runs on its own
    // short-lived STA threads. It must not create (or touch) WPF text objects
    // that the desktop host's UI thread owns.
    private static readonly Lazy<Typeface> ValueTypeface = new(() =>
        new Typeface(
            new FontFamily("Segoe UI Variable Display, Segoe UI"),
            FontStyles.Normal,
            FontWeights.SemiBold,
            FontStretches.Normal));

    /// <summary>
    /// Draws the faint full ring and the value arc. The arc fills clockwise
    /// from twelve o'clock and is clamped to the fixed 0–100 scale.
    /// </summary>
    internal static void DrawRing(
        DrawingContext drawingContext,
        Point center,
        double diameter,
        double? value,
        Brush? track,
        Brush? progress)
    {
        if (diameter < 8)
        {
            return;
        }

        double stroke = Math.Max(2.0, diameter * 0.072);
        double radius = (diameter - stroke) / 2 - Math.Max(0.5, diameter * 0.02);

        if (track is { } trackBrush)
        {
            var trackPen = new Pen(trackBrush, stroke);
            trackPen.Freeze();
            drawingContext.DrawEllipse(null, trackPen, center, radius, radius);
        }

        double fraction = Fraction(value);
        if (fraction <= 0 || progress is not { } progressBrush)
        {
            return;
        }

        var progressPen = new Pen(progressBrush, stroke)
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round
        };
        progressPen.Freeze();

        // A full circle has no ends; drawing it as an arc would drop the last
        // half stroke width at twelve o'clock.
        if (fraction >= 1)
        {
            drawingContext.DrawEllipse(null, progressPen, center, radius, radius);
        }
        else
        {
            drawingContext.DrawGeometry(
                null,
                progressPen,
                BuildArc(center, radius, fraction));
        }
    }

    /// <summary>
    /// Draws the reading exactly on the ring's vertical axis, with the smaller
    /// unit on its own line underneath; the two lines together sit in the
    /// middle, so even "100" leaves clearance to the ring.
    /// </summary>
    internal static void DrawValue(
        DrawingContext drawingContext,
        Point center,
        double diameter,
        double? value,
        string unit,
        Brush? foreground,
        double pixelsPerDip)
    {
        if (diameter < 8)
        {
            return;
        }

        string number;
        string unitText;
        if (value is { } reading && double.IsFinite(reading))
        {
            number = reading.ToString("0", German);
            unitText = unit ?? string.Empty;
        }
        else
        {
            number = "–";
            unitText = string.Empty;
        }

        Brush brush = foreground ?? Brushes.White;
        Typeface typeface = ValueTypeface.Value;

        var numberText = new FormattedText(
            number,
            German,
            FlowDirection.LeftToRight,
            typeface,
            diameter * 0.32,
            brush,
            pixelsPerDip);

        FormattedText? unitLayout = null;
        if (!string.IsNullOrEmpty(unitText))
        {
            unitLayout = new FormattedText(
                unitText,
                German,
                FlowDirection.LeftToRight,
                typeface,
                diameter * 0.15,
                brush,
                pixelsPerDip);
        }

        double gap = unitLayout is null ? 0 : diameter * 0.03;
        double blockHeight = numberText.Height +
            gap +
            (unitLayout?.Height ?? 0);
        double top = center.Y - (blockHeight / 2);

        drawingContext.DrawText(
            numberText,
            new Point(
                center.X - (numberText.WidthIncludingTrailingWhitespace / 2),
                top));

        if (unitLayout is not null)
        {
            drawingContext.DrawText(
                unitLayout,
                new Point(
                    center.X - (unitLayout.WidthIncludingTrailingWhitespace / 2),
                    top + numberText.Height + gap));
        }
    }

    private static double Fraction(double? value)
    {
        if (value is not { } reading || !double.IsFinite(reading))
        {
            return 0;
        }

        return Math.Clamp(reading / 100.0, 0, 1);
    }

    /// <summary>Clockwise arc from twelve o'clock to the value's angle.</summary>
    private static StreamGeometry BuildArc(Point center, double radius, double fraction)
    {
        double sweep = fraction * 360;
        Point start = PointOnCircle(center, radius, -90);
        Point end = PointOnCircle(center, radius, -90 + sweep);

        var geometry = new StreamGeometry();
        using (StreamGeometryContext context = geometry.Open())
        {
            context.BeginFigure(start, isFilled: false, isClosed: false);
            context.ArcTo(
                end,
                new Size(radius, radius),
                0,
                isLargeArc: sweep > 180,
                SweepDirection.Clockwise,
                isStroked: true,
                isSmoothJoin: false);
        }

        geometry.Freeze();
        return geometry;
    }

    private static Point PointOnCircle(Point center, double radius, double degrees)
    {
        double radians = degrees * Math.PI / 180.0;
        return new Point(
            center.X + (radius * Math.Cos(radians)),
            center.Y + (radius * Math.Sin(radians)));
    }
}
