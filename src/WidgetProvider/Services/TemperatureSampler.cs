namespace CustomWidgets.WidgetProvider.Services;

/// <summary>
/// One thermal reading. <see cref="Available"/> is false while no plausible
/// value has ever been read: no "Thermal Zone Information" counter set, no ACPI
/// zone instance, or only zones that report a sentinel for a missing sensor.
/// The System tiles then disappear instead of showing a permanent dash.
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
/// missing sensor never becomes a wrong value. A single collect is enough, so
/// the reading adds no delay to the CPU/GPU sample window.
/// </summary>
internal sealed class TemperatureSampler : IDisposable
{
    private const uint ErrorSuccess = 0;

    // English counter paths: PdhAddEnglishCounter maps them on localized
    // Windows versions, where the counter set and counter names are translated.
    private const string HighPrecisionCounterPath =
        @"\Thermal Zone Information(*)\High Precision Temperature";
    private const string CounterPath = @"\Thermal Zone Information(*)\Temperature";

    private const double KelvinOffset = 273.15;
    private const double MinPlausibleCelsius = 0.0;
    private const double MaxPlausibleCelsius = 125.0;

    private readonly object _gate = new();
    private readonly PdhQuery _pdh = new();

    private IntPtr _highPrecisionCounter;
    private IntPtr _plainCounter;
    private bool _hasReading;
    private DateTime _nextInitializationAttemptUtc = DateTime.MinValue;
    private bool _initializationFailureLogged;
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
                if (!_pdh.IsOpen)
                {
                    return new TemperatureSample(_hasReading, null);
                }

                if (!_pdh.Collect())
                {
                    // Keep a tile that has shown a value before, with a dash;
                    // the next sample usually recovers.
                    return new TemperatureSample(_hasReading, null);
                }

                List<(string Instance, double Value)> values = _pdh.Read(_highPrecisionCounter);
                if (values.Count == 0)
                {
                    // Older builds only expose the plain counter; it has the
                    // same unit and one decimal less.
                    values = _pdh.Read(_plainCounter);
                }

                if (values.Count == 0)
                {
                    return new TemperatureSample(_hasReading, null);
                }

                double? hottest = null;
                foreach ((string _, double raw) in values)
                {
                    if (ToCelsius(raw) is not double celsius)
                    {
                        continue;
                    }

                    if (hottest is null || celsius > hottest.Value)
                    {
                        hottest = celsius;
                    }
                }

                if (hottest is double reading)
                {
                    _hasReading = true;
                    return new TemperatureSample(true, reading);
                }

                // Only sentinel zones (no real sensor): keep the tile hidden
                // instead of showing a permanent dash.
                return new TemperatureSample(_hasReading, null);
            }
            catch (Exception ex)
            {
                Log.Warn($"Temperature sampling failed: {ex.GetType().Name}: {ex.Message}");
                return new TemperatureSample(_hasReading, null);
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
            _pdh.Dispose();
            _highPrecisionCounter = IntPtr.Zero;
            _plainCounter = IntPtr.Zero;
        }
    }

    /// <summary>
    /// Opens the counters and retries a failed attempt after five minutes. On a
    /// laptop the thermal zone provider can still be missing right after
    /// sign-in, and the desktop host runs for the whole session.
    /// </summary>
    private void EnsureInitialized()
    {
        if (_disposed || _pdh.IsOpen || DateTime.UtcNow < _nextInitializationAttemptUtc)
        {
            return;
        }

        uint status = _pdh.Open();
        if (status != ErrorSuccess)
        {
            LogInitializationFailure($"PdhOpenQuery 0x{status:X8}");
            return;
        }

        status = _pdh.AddEnglishCounter(HighPrecisionCounterPath, out IntPtr highPrecision);
        if (status == ErrorSuccess)
        {
            _highPrecisionCounter = highPrecision;
        }

        status = _pdh.AddEnglishCounter(CounterPath, out IntPtr plain);
        if (status == ErrorSuccess)
        {
            _plainCounter = plain;
        }

        if (_highPrecisionCounter == IntPtr.Zero && _plainCounter == IntPtr.Zero)
        {
            LogInitializationFailure($"PdhAddEnglishCounter 0x{status:X8}");
            _pdh.Close();
            return;
        }

        _nextInitializationAttemptUtc = DateTime.MinValue;
        _initializationFailureLogged = false;
        Log.Info("Thermal zone counters opened.");
    }

    /// <summary>
    /// Keeps a failed open from flooding the log while still retrying later;
    /// the first failure is the one that explains the missing tile.
    /// </summary>
    private void LogInitializationFailure(string detail)
    {
        _nextInitializationAttemptUtc = DateTime.UtcNow.AddMinutes(5);

        if (_initializationFailureLogged)
        {
            return;
        }

        _initializationFailureLogged = true;
        Log.Warn($"Thermal zone counter is unavailable ({detail}); retrying in five minutes.");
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
