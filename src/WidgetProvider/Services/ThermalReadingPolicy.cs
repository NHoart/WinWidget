using System.Globalization;

namespace CustomWidgets.WidgetProvider.Services;

/// <summary>
/// Decides whether a thermal-zone reading may be shown. Windows reads the zone
/// through ACPI, and firmware without a working sensor — or with a value cached
/// at boot — returns the same number for the whole session. Such a value is a
/// placeholder, not a measurement: the temperature stays hidden while it lasts,
/// also after a provider restart, and comes back as soon as the zone moves.
/// </summary>
internal sealed class ThermalReadingPolicy
{
    /// <summary>
    /// A real sensor moves at its 0.1 K resolution; a value that stays
    /// identical for this long is firmware without a sensor or a boot cache.
    /// The window and the sample minimum apply together, so a short burst of
    /// identical readings is never enough.
    /// </summary>
    private static readonly TimeSpan PlaceholderWindow = TimeSpan.FromMinutes(20);
    private const int PlaceholderSamples = 8;

    private readonly TemperatureStability _stability =
        new(PlaceholderWindow, PlaceholderSamples);
    private readonly ThermalZoneState _state;

    private string? _zone;
    private DateTime? _persistedSinceUtc;
    private bool _placeholderLogged;

    public ThermalReadingPolicy(ThermalZoneState? state = null) =>
        _state = state ?? new ThermalZoneState();

    /// <summary>True while the current zone is a fixed placeholder.</summary>
    public bool IsPlaceholder => _stability.IsPlaceholder;

    /// <summary>Records one reading; returns false when the temperature must stay hidden.</summary>
    public bool Accept(string zone, double celsius, DateTime utcNow)
    {
        if (_zone is not null && !string.Equals(_zone, zone, StringComparison.Ordinal))
        {
            // Another zone is another sensor; its history says nothing about
            // this one.
            _stability.Reset();
            _persistedSinceUtc = null;
            _placeholderLogged = false;
        }

        bool firstReading = _zone is null;
        _zone = zone;

        if (firstReading)
        {
            Restore(zone, celsius, utcNow);
        }

        bool placeholder = _stability.Observe(celsius, utcNow);
        Persist(zone, celsius);

        if (placeholder)
        {
            if (!_placeholderLogged)
            {
                _placeholderLogged = true;
                Log.Warn(
                    $"The ACPI thermal zone {zone} reads {Celsius(celsius)} unchanged for " +
                    $"{PlaceholderWindow.TotalMinutes.ToString("0", CultureInfo.InvariantCulture)} " +
                    "minutes; treating it as a placeholder and hiding the temperature. " +
                    "A real CPU sensor needs a kernel driver or vendor SDK.");
            }

            return false;
        }

        if (_placeholderLogged)
        {
            _placeholderLogged = false;
            Log.Info("The ACPI thermal zone is moving again; the temperature is shown.");
        }

        return true;
    }

    /// <summary>Resumes a frozen observation that the previous process stored.</summary>
    private void Restore(string zone, double celsius, DateTime utcNow)
    {
        if (!_state.TryRead(zone, celsius, out DateTime unchangedSinceUtc, out int samples) ||
            unchangedSinceUtc > utcNow)
        {
            return;
        }

        _stability.Seed(celsius, unchangedSinceUtc, samples);
        _persistedSinceUtc = unchangedSinceUtc;
    }

    /// <summary>
    /// Stores the first sighting of a value, so a restart can continue the
    /// observation instead of restarting it. Unchanged readings write nothing.
    /// </summary>
    private void Persist(string zone, double celsius)
    {
        if (_stability.UnchangedSinceUtc is not DateTime unchangedSinceUtc ||
            unchangedSinceUtc == _persistedSinceUtc)
        {
            return;
        }

        _persistedSinceUtc = unchangedSinceUtc;
        _state.Write(zone, celsius, unchangedSinceUtc, _stability.Samples);
    }

    private static string Celsius(double value) =>
        value.ToString("0.0", CultureInfo.InvariantCulture) + " °C";
}
