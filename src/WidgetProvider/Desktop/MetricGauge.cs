using System.Windows;
using System.Windows.Automation.Provider;
using System.Windows.Automation.Peers;
using System.Windows.Media;

namespace CustomWidgets.WidgetProvider.Desktop;

/// <summary>
/// Circular gauge for one system value: a faint full ring, a value arc that
/// fills clockwise from twelve o'clock, and the reading in the middle. Every
/// metric uses its own 0–100 scale — percent for CPU, memory, GPU and battery,
/// whole degrees Celsius for the temperature — so the arc shows the value
/// relative to its own range. The drawing itself lives in <see cref="GaugeRing"/>
/// so the board's PNG rings use exactly the same geometry; this element adds the
/// WPF size, the themed brushes and the automation peer. The host chooses the
/// element's size; arc, stroke and type scale with it.
/// </summary>
public sealed class MetricGauge : FrameworkElement
{
    /// <summary>
    /// The reading in the metric's own unit; null shows a dash and an empty
    /// ring. Readings outside 0–100 are clamped, so a ring never overfills.
    /// </summary>
    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(double?),
        typeof(MetricGauge),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Unit shown on its own line below the number, for example % or °C.</summary>
    public static readonly DependencyProperty UnitProperty = DependencyProperty.Register(
        nameof(Unit),
        typeof(string),
        typeof(MetricGauge),
        new FrameworkPropertyMetadata("%", FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty TrackProperty = DependencyProperty.Register(
        nameof(Track),
        typeof(Brush),
        typeof(MetricGauge),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty ProgressProperty = DependencyProperty.Register(
        nameof(Progress),
        typeof(Brush),
        typeof(MetricGauge),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty ValueForegroundProperty = DependencyProperty.Register(
        nameof(ValueForeground),
        typeof(Brush),
        typeof(MetricGauge),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public double? Value
    {
        get => (double?)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public string Unit
    {
        get => (string)GetValue(UnitProperty);
        set => SetValue(UnitProperty, value);
    }

    public Brush? Track
    {
        get => (Brush?)GetValue(TrackProperty);
        set => SetValue(TrackProperty, value);
    }

    public Brush? Progress
    {
        get => (Brush?)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    public Brush? ValueForeground
    {
        get => (Brush?)GetValue(ValueForegroundProperty);
        set => SetValue(ValueForegroundProperty, value);
    }

    /// <summary>
    /// Without a peer the gauge would be invisible to screen readers: the value
    /// is painted, not a child element, so the accessible name set by the host
    /// needs a control in the automation tree to carry it.
    /// </summary>
    protected override AutomationPeer OnCreateAutomationPeer() =>
        new MetricGaugeAutomationPeer(this);

    protected override void OnRender(DrawingContext drawingContext)
    {
        base.OnRender(drawingContext);

        double size = Math.Min(ActualWidth, ActualHeight);
        if (size < 8)
        {
            return;
        }

        var center = new Point(ActualWidth / 2, ActualHeight / 2);
        GaugeRing.DrawRing(drawingContext, center, size, Value, Track, Progress);
        GaugeRing.DrawValue(
            drawingContext,
            center,
            size,
            Value,
            Unit ?? string.Empty,
            ValueForeground,
            VisualTreeHelper.GetDpi(this).PixelsPerDip);
    }

    private sealed class MetricGaugeAutomationPeer :
        FrameworkElementAutomationPeer,
        IRangeValueProvider
    {
        public MetricGaugeAutomationPeer(MetricGauge owner)
            : base(owner)
        {
        }

        private MetricGauge Gauge => (MetricGauge)Owner;

        // The scale is fixed at 0–100, as the class contract states.
        public bool IsReadOnly => true;

        public double LargeChange => 10;

        public double Maximum => 100;

        public double Minimum => 0;

        public double SmallChange => 1;

        public double Value => Gauge.Value ?? 0;

        public override object? GetPattern(PatternInterface patternInterface) =>
            patternInterface == PatternInterface.RangeValue
                ? this
                : base.GetPattern(patternInterface);

        public void SetValue(double value) =>
            throw new InvalidOperationException("The gauge is read-only.");

        protected override string GetClassNameCore() => nameof(MetricGauge);

        protected override AutomationControlType GetAutomationControlTypeCore() =>
            AutomationControlType.ProgressBar;

        // A plain FrameworkElement is not a control element by default, which
        // would keep the accessible name out of the automation tree.
        protected override bool IsControlElementCore() => true;
    }
}
