namespace CustomWidgets.WidgetProvider.Services;

/// <summary>
/// Tells a live thermal-zone reading from a fixed placeholder. Windows reads
/// the zone through ACPI, and firmware without a working sensor — or with a
/// value cached at boot — returns the same number for the whole session. A
/// number that never moves cannot be a temperature measurement, so the tile is
/// hidden instead of showing it. The reading becomes visible again as soon as
/// the zone moves.
/// </summary>
internal sealed class TemperatureStability
{
    private readonly TimeSpan _window;
    private readonly int _minimumSamples;
    private readonly double _tolerance;

    private double? _value;
    private DateTime _unchangedSinceUtc;
    private int _samples;

    /// <param name="window">
    /// How long a reading must stay identical before it counts as a placeholder.
    /// </param>
    /// <param name="minimumSamples">
    /// How many readings are needed before the window can apply at all.
    /// </param>
    /// <param name="tolerance">
    /// Changes at or below this many degrees count as the same reading; the
    /// counters have a resolution of 0.1 K.
    /// </param>
    public TemperatureStability(TimeSpan window, int minimumSamples, double tolerance = 0.05)
    {
        if (window <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(window));
        }

        if (minimumSamples < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(minimumSamples));
        }

        if (tolerance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tolerance));
        }

        _window = window;
        _minimumSamples = minimumSamples;
        _tolerance = tolerance;
    }

    /// <summary>True while the reading has not moved for the whole window.</summary>
    public bool IsPlaceholder { get; private set; }

    /// <summary>When the current value was first seen; null before the first reading.</summary>
    public DateTime? UnchangedSinceUtc => _value is null ? null : _unchangedSinceUtc;

    /// <summary>Readings recorded since the current value was first seen.</summary>
    public int Samples => _samples;

    /// <summary>
    /// Resumes an observation that a previous process recorded, so a
    /// placeholder stays hidden across provider restarts. The next
    /// <see cref="Observe"/> decides with the restored timestamp; it counts as
    /// enough samples, because the value has already been watched that long.
    /// </summary>
    public void Seed(double celsius, DateTime unchangedSinceUtc, int samples)
    {
        _value = celsius;
        _unchangedSinceUtc = unchangedSinceUtc;
        _samples = Math.Max(samples, _minimumSamples);
        IsPlaceholder = false;
    }

    /// <summary>Forgets the current zone, for example when another zone reports.</summary>
    public void Reset()
    {
        _value = null;
        _unchangedSinceUtc = default;
        _samples = 0;
        IsPlaceholder = false;
    }

    /// <summary>Records one reading and returns true while it is a placeholder.</summary>
    public bool Observe(double celsius, DateTime utcNow)
    {
        if (_value is not double previous || Math.Abs(celsius - previous) > _tolerance)
        {
            _value = celsius;
            _unchangedSinceUtc = utcNow;
            _samples = 1;
            IsPlaceholder = false;
            return false;
        }

        _value = celsius;
        _samples++;

        if (!IsPlaceholder &&
            _samples >= _minimumSamples &&
            utcNow - _unchangedSinceUtc >= _window)
        {
            IsPlaceholder = true;
        }

        return IsPlaceholder;
    }
}
