using System.Globalization;

namespace CustomWidgets.WidgetProvider.Services;

/// <summary>
/// One thermal reading. <see cref="Available"/> is false while no plausible
/// value has ever been read: no "Thermal Zone Information" counter set, no ACPI
/// zone instance, only zones that report a sentinel for a missing sensor, or a
/// zone that only repeats a fixed placeholder. The System tiles then disappear
/// instead of showing a permanent dash or a number that is not a measurement.
/// </summary>
internal readonly record struct TemperatureSample(bool Available, double? Celsius)
{
    public static TemperatureSample Unavailable => new(false, null);
}

/// <summary>
/// Reads the ACPI thermal zones through the Windows performance counters
/// ("Thermal Zone Information"), the only temperature source a normal user
/// process gets without a kernel driver or a vendor SDK. The counters report
/// degrees Kelvin; the hottest plausible zone is used. Zones that report a
/// sentinel for a missing sensor (-40 °C, -18 °C or 0 K) are ignored so a
/// missing sensor never becomes a wrong value. Whether a zone may be shown as
/// a measurement is decided by <see cref="ThermalReadingPolicy"/>. A single
/// collect is enough, so the reading adds no delay to the CPU/GPU sample window.
/// </summary>
internal sealed class TemperatureSampler : IDisposable
{
    // English counter paths: PdhAddEnglishCounter maps them on localized
    // Windows versions, where the counter set and counter names are translated.
    private const string HighPrecisionCounterPath =
        @"\Thermal Zone Information(*)\High Precision Temperature";
    private const string CounterPath = @"\Thermal Zone Information(*)\Temperature";

    private const double KelvinOffset = 273.15;
    private const double MinPlausibleCelsius = 0.0;
    private const double MaxPlausibleCelsius = 125.0;

    private readonly object _gate = new();
    private readonly PdhCounterSession _session = new("Thermal zone counter");
    private readonly ThermalReadingPolicy _policy = new();

    private IntPtr _highPrecisionCounter;
    private IntPtr _plainCounter;
    private bool _hasReading;
    private bool _zonesLogged;
    private bool _disposed;

    public TemperatureSample Sample()
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return TemperatureSample.Unavailable;
            }

            try
            {
                EnsureInitialized();
                if (!_session.IsOpen)
                {
                    return Result(_hasReading, null);
                }

                if (!_session.Collect())
                {
                    // Keep a tile that has shown a value before, with a dash;
                    // the next sample usually recovers.
                    return Result(_hasReading, null);
                }

                List<(string Instance, double Value)> values = _session.Read(_highPrecisionCounter);
                if (values.Count == 0)
                {
                    // Older builds only expose the plain counter; it has the
                    // same unit and one decimal less.
                    values = _session.Read(_plainCounter);
                }

                if (values.Count == 0)
                {
                    return Result(_hasReading, null);
                }

                LogZonesOnce(values);

                double? hottest = null;
                string? hottestZone = null;
                foreach ((string instance, double raw) in values)
                {
                    if (ToCelsius(raw) is not double celsius)
                    {
                        continue;
                    }

                    if (hottest is null || celsius > hottest.Value)
                    {
                        hottest = celsius;
                        hottestZone = instance;
                    }
                }

                if (hottest is not double reading || hottestZone is null)
                {
                    // Only sentinel zones (no real sensor): keep the tile hidden
                    // instead of showing a permanent dash.
                    return Result(_hasReading, null);
                }

                _hasReading = true;
                return _policy.Accept(hottestZone, reading, DateTime.UtcNow)
                    ? new TemperatureSample(true, reading)
                    : TemperatureSample.Unavailable;
            }
            catch (Exception ex)
            {
                Log.Warn($"Temperature sampling failed: {ex.GetType().Name}: {ex.Message}");
                return Result(_hasReading, null);
            }
        }
    }

    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _session.Dispose();
            _highPrecisionCounter = IntPtr.Zero;
            _plainCounter = IntPtr.Zero;
        }
    }

    /// <summary>
    /// A hidden placeholder stays hidden while the counters are briefly
    /// unreadable; otherwise the tile would flash back with a dash.
    /// </summary>
    private TemperatureSample Result(bool available, double? celsius) =>
        _policy.IsPlaceholder
            ? TemperatureSample.Unavailable
            : new TemperatureSample(available, celsius);

    /// <summary>
    /// Names the zones once per process, so a support log shows what the
    /// temperature was actually measured from and in which unit.
    /// </summary>
    private void LogZonesOnce(List<(string Instance, double Value)> values)
    {
        if (_zonesLogged)
        {
            return;
        }

        _zonesLogged = true;

        IEnumerable<string> zones = values.Select(value => ToCelsius(value.Value) is double celsius
            ? $"{value.Instance} = {Kelvin(celsius + KelvinOffset)} ({Celsius(celsius)})"
            : $"{value.Instance} = {value.Value.ToString("0.0", CultureInfo.InvariantCulture)} (implausible)");

        Log.Info("Thermal zones: " + string.Join(", ", zones));
    }

    private static string Kelvin(double value) =>
        value.ToString("0.0", CultureInfo.InvariantCulture) + " K";

    private static string Celsius(double value) =>
        value.ToString("0.0", CultureInfo.InvariantCulture) + " °C";

    /// <summary>
    /// Opens the counters and retries a failed attempt after five minutes. On a
    /// laptop the thermal zone provider can still be missing right after
    /// sign-in, and the desktop host runs for the whole session.
    /// </summary>
    private void EnsureInitialized()
    {
        PdhInitialization result = _session.TryInitialize(
            query =>
            {
                uint status = query.AddEnglishCounter(HighPrecisionCounterPath, out IntPtr highPrecision);
                if (status == PdhQuery.Success)
                {
                    _highPrecisionCounter = highPrecision;
                }

                status = query.AddEnglishCounter(CounterPath, out IntPtr plain);
                if (status == PdhQuery.Success)
                {
                    _plainCounter = plain;
                }

                // Either counter is enough; the plain one only has one decimal
                // less. Both failing closes the query for a later retry.
                return _highPrecisionCounter == IntPtr.Zero && _plainCounter == IntPtr.Zero
                    ? status
                    : PdhQuery.Success;
            });

        if (result == PdhInitialization.Opened)
        {
            Log.Info("Thermal zone counters opened.");
        }
    }

    /// <summary>
    /// Converts a counter value to Celsius. The counters document degrees
    /// Kelvin, but some drivers report tenths of Kelvin even for the plain
    /// counter, so a value above 1000 is read as tenths. Values outside a PC's
    /// operating range are the "no sensor" sentinels and are dropped.
    /// </summary>
    private static double? ToCelsius(double raw)
    {
        if (!double.IsFinite(raw) || raw <= 0)
        {
            return null;
        }

        double kelvin = raw > 1000.0 ? raw / 10.0 : raw;
        double celsius = kelvin - KelvinOffset;
        return celsius is >= MinPlausibleCelsius and <= MaxPlausibleCelsius ? celsius : null;
    }
}
