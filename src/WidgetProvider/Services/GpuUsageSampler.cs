using System.Runtime.InteropServices;

namespace CustomWidgets.WidgetProvider.Services;

/// <summary>
/// One GPU reading. <see cref="Available"/> is false when the Windows GPU
/// performance counters cannot be opened or expose no GPU instance, for example
/// on a machine without a graphics adapter; the System card then hides the GPU
/// tile instead of showing a permanent dash.
/// </summary>
internal readonly record struct GpuSample(
    bool Available,
    double? UtilizationPercent,
    ulong? DedicatedMemoryUsedBytes)
{
    public static GpuSample Unavailable => new(false, null, null);
}

/// <summary>
/// Measures the GPU through the Windows performance counters ("GPU Engine" and
/// "GPU Adapter Memory"), the same source Task Manager uses for its GPU graphs.
/// Every process reports one value per engine instance, so the values are summed
/// per engine type; the busiest engine type of the busiest adapter becomes the
/// overall figure. The two collects bracket the CPU measurement in the metrics
/// service, so there is no extra delay and no background timer.
/// </summary>
internal sealed class GpuUsageSampler : IDisposable
{
    private const uint ErrorSuccess = 0;
    private const uint PdhMoreData = 0x800007D2;
    private const uint PdhFormatDouble = 0x00000200;
    private const int MaxBufferAttempts = 4;
    private const string EngineTypeMarker = "_engtype_";

    // English counter paths: PdhAddEnglishCounter maps them on localized
    // Windows versions, where the counter names themselves are translated.
    private const string EngineCounterPath = @"\GPU Engine(*)\Utilization Percentage";
    private const string AdapterMemoryCounterPath = @"\GPU Adapter Memory(*)\Dedicated Usage";

    private readonly object _gate = new();

    private IntPtr _query;
    private IntPtr _engineCounter;
    private IntPtr _memoryCounter;
    private DateTime _nextInitializationAttemptUtc = DateTime.MinValue;
    private bool _initializationFailureLogged;
    private bool _disposed;

    /// <summary>First collect: primes the rate counters before the sample window.</summary>
    public void BeginSample()
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }

            try
            {
                EnsureInitialized();
                if (_query != IntPtr.Zero)
                {
                    PdhCollectQueryData(_query);
                }
            }
            catch (Exception ex)
            {
                Log.Warn($"GPU sampling could not start: {ex.GetType().Name}: {ex.Message}");
            }
        }
    }

    /// <summary>Second collect: reads the values for the window opened by <see cref="BeginSample"/>.</summary>
    public GpuSample EndSample()
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return GpuSample.Unavailable;
            }

            try
            {
                EnsureInitialized();
                if (_query == IntPtr.Zero)
                {
                    return GpuSample.Unavailable;
                }

                if (PdhCollectQueryData(_query) != ErrorSuccess)
                {
                    // The counters exist, so the tile stays visible with a dash;
                    // the next sample usually recovers.
                    return new GpuSample(true, null, null);
                }

                Dictionary<string, Dictionary<string, double>> engines = ReadEngineUsage();
                Dictionary<string, ulong> memory = ReadAdapterMemory();

                // An idle GPU still reports engine instances with zero values;
                // only a machine without any instance hides the tile.
                bool available = engines.Count > 0 || memory.Count > 0;

                string? busiestAdapter = null;
                double? utilization = null;
                ulong busiestMemory = 0;

                foreach ((string adapter, Dictionary<string, double> byEngine) in engines)
                {
                    // Engines run in parallel: summing the engine types would
                    // exceed 100 %. The busiest engine of the adapter is the
                    // utilization Task Manager shows for it.
                    double percent = Math.Clamp(byEngine.Values.Max(), 0.0, 100.0);
                    ulong used = memory.TryGetValue(adapter, out ulong value) ? value : 0;

                    // The busiest adapter wins. Memory breaks ties so an idle
                    // laptop reports the discrete GPU, not the integrated one.
                    if (utilization is null ||
                        percent > utilization.Value + 0.01 ||
                        (Math.Abs(percent - utilization.Value) <= 0.01 && used > busiestMemory))
                    {
                        busiestAdapter = adapter;
                        utilization = percent;
                        busiestMemory = used;
                    }
                }

                ulong? dedicatedUsed =
                    busiestAdapter is not null && memory.TryGetValue(busiestAdapter, out ulong usedBytes)
                        ? usedBytes
                        : null;

                return new GpuSample(available, utilization, dedicatedUsed);
            }
            catch (Exception ex)
            {
                Log.Warn($"GPU sampling failed: {ex.GetType().Name}: {ex.Message}");
                return new GpuSample(_query != IntPtr.Zero, null, null);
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

            if (_query != IntPtr.Zero)
            {
                PdhCloseQuery(_query);
                _query = IntPtr.Zero;
                _engineCounter = IntPtr.Zero;
                _memoryCounter = IntPtr.Zero;
            }
        }
    }

    /// <summary>
    /// Opens the counters and retries a failed attempt after five minutes. The
    /// desktop host runs from sign-in to sign-out, so a driver that is not ready
    /// during login must not hide the GPU tile for the whole session.
    /// </summary>
    private void EnsureInitialized()
    {
        if (_disposed || _query != IntPtr.Zero || DateTime.UtcNow < _nextInitializationAttemptUtc)
        {
            return;
        }

        uint status = PdhOpenQuery(null, UIntPtr.Zero, out IntPtr query);
        if (status != ErrorSuccess || query == IntPtr.Zero)
        {
            LogInitializationFailure($"PdhOpenQuery 0x{status:X8}");
            return;
        }

        _query = query;

        status = PdhAddEnglishCounter(query, EngineCounterPath, UIntPtr.Zero, out IntPtr engineCounter);
        if (status != ErrorSuccess || engineCounter == IntPtr.Zero)
        {
            LogInitializationFailure($"PdhAddEnglishCounter 0x{status:X8}");
            PdhCloseQuery(query);
            _query = IntPtr.Zero;
            return;
        }

        _engineCounter = engineCounter;
        _nextInitializationAttemptUtc = DateTime.MinValue;
        _initializationFailureLogged = false;

        status = PdhAddEnglishCounter(query, AdapterMemoryCounterPath, UIntPtr.Zero, out IntPtr memoryCounter);
        if (status == ErrorSuccess && memoryCounter != IntPtr.Zero)
        {
            _memoryCounter = memoryCounter;
        }
        else
        {
            Log.Info(
                "GPU memory counter is unavailable " +
                $"(0x{status:X8}); the GPU tile shows the load without memory.");
        }
    }

    /// <summary>
    /// Keeps a failed open from flooding the log while still retrying later; the
    /// first failure is the one that explains the missing tile.
    /// </summary>
    private void LogInitializationFailure(string detail)
    {
        _nextInitializationAttemptUtc = DateTime.UtcNow.AddMinutes(5);

        if (_initializationFailureLogged)
        {
            return;
        }

        _initializationFailureLogged = true;
        Log.Warn($"GPU utilization counter is unavailable ({detail}); retrying in five minutes.");
    }

    /// <summary>
    /// Returns adapter key → (engine type → summed utilization). Instance names
    /// look like pid_4242_luid_0x00000000_0x00012691_phys_0_eng_0_engtype_3d.
    /// </summary>
    private Dictionary<string, Dictionary<string, double>> ReadEngineUsage()
    {
        var adapters = new Dictionary<string, Dictionary<string, double>>(StringComparer.OrdinalIgnoreCase);

        foreach ((string instance, double value) in ReadCounter(_engineCounter))
        {
            string? adapter = AdapterKey(instance);
            if (adapter is null)
            {
                continue;
            }

            string engine = EngineType(instance) ?? instance;
            if (!adapters.TryGetValue(adapter, out Dictionary<string, double>? engines))
            {
                engines = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
                adapters[adapter] = engines;
            }

            engines[engine] = engines.TryGetValue(engine, out double sum) ? sum + value : value;
        }

        return adapters;
    }

    /// <summary>Returns adapter key → dedicated graphics memory in use.</summary>
    private Dictionary<string, ulong> ReadAdapterMemory()
    {
        var memory = new Dictionary<string, ulong>(StringComparer.OrdinalIgnoreCase);

        foreach ((string instance, double value) in ReadCounter(_memoryCounter))
        {
            string? adapter = AdapterKey(instance);
            if (adapter is null || value <= 0)
            {
                continue;
            }

            ulong bytes = (ulong)Math.Round(value);
            memory[adapter] = memory.TryGetValue(adapter, out ulong sum) ? sum + bytes : bytes;
        }

        return memory;
    }

    /// <summary>
    /// Reads every instance of a wildcard counter. The first call only reports
    /// the required buffer size; instances can appear between the two calls, so
    /// the read is retried with the grown buffer.
    /// </summary>
    private static List<(string Instance, double Value)> ReadCounter(IntPtr counter)
    {
        var values = new List<(string Instance, double Value)>();
        if (counter == IntPtr.Zero)
        {
            return values;
        }

        uint size = 0;
        uint status = PdhGetFormattedCounterArray(
            counter,
            PdhFormatDouble,
            ref size,
            out uint count,
            IntPtr.Zero);

        if (status != PdhMoreData || size == 0)
        {
            return values;
        }

        IntPtr buffer = Marshal.AllocHGlobal((int)size);
        try
        {
            status = PdhMoreData;
            for (int attempt = 0; attempt < MaxBufferAttempts && status == PdhMoreData; attempt++)
            {
                status = PdhGetFormattedCounterArray(
                    counter,
                    PdhFormatDouble,
                    ref size,
                    out count,
                    buffer);

                if (status == PdhMoreData)
                {
                    Marshal.FreeHGlobal(buffer);
                    buffer = Marshal.AllocHGlobal((int)size);
                }
            }

            if (status != ErrorSuccess)
            {
                return values;
            }

            int itemSize = Marshal.SizeOf<PdhFormattedCounterItem>();
            for (uint index = 0; index < count; index++)
            {
                var item = Marshal.PtrToStructure<PdhFormattedCounterItem>(
                    IntPtr.Add(buffer, (int)index * itemSize));

                // CStatus 0 and 1 are valid data; everything else (for example a
                // process that just disappeared) is skipped. Zero is valid too:
                // an idle GPU reports zero for every one of its engines.
                if (item.Value.CStatus > 1 || item.Name == IntPtr.Zero)
                {
                    continue;
                }

                string? name = Marshal.PtrToStringUni(item.Name);
                if (!string.IsNullOrEmpty(name))
                {
                    values.Add((name, item.Value.DoubleValue));
                }
            }
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }

        return values;
    }

    /// <summary>
    /// "…_luid_0x00000000_0x00012691_phys_0_eng_3_engtype_3d" and
    /// "luid_0x00000000_0x00012691_phys_0" both map to the same adapter key.
    /// </summary>
    private static string? AdapterKey(string instanceName)
    {
        int luidIndex = instanceName.IndexOf("luid_", StringComparison.OrdinalIgnoreCase);
        if (luidIndex < 0)
        {
            return null;
        }

        int engineIndex = instanceName.IndexOf("_eng_", luidIndex, StringComparison.OrdinalIgnoreCase);
        return engineIndex < 0
            ? instanceName[luidIndex..]
            : instanceName[luidIndex..engineIndex];
    }

    /// <summary>
    /// Normalizes the engine type: "3d", "copy", "videodecode", but also
    /// "security_1" and "jpeg_decode_0" for the numbered variants.
    /// </summary>
    private static string? EngineType(string instanceName)
    {
        int index = instanceName.IndexOf(EngineTypeMarker, StringComparison.OrdinalIgnoreCase);
        if (index < 0)
        {
            return null;
        }

        string value = instanceName[(index + EngineTypeMarker.Length)..].ToLowerInvariant();
        int separator = value.LastIndexOf('_');
        if (separator > 0)
        {
            string suffix = value[(separator + 1)..];
            if (suffix.Length > 0 && suffix.All(char.IsAsciiDigit))
            {
                value = value[..separator];
            }
        }

        return value;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct PdhFormattedCounterValue
    {
        public uint CStatus;
        public double DoubleValue;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct PdhFormattedCounterItem
    {
        public IntPtr Name;
        public PdhFormattedCounterValue Value;
    }

    [DllImport("pdh.dll", CharSet = CharSet.Unicode)]
    private static extern uint PdhOpenQuery(string? dataSource, UIntPtr userData, out IntPtr query);

    [DllImport("pdh.dll", CharSet = CharSet.Unicode)]
    private static extern uint PdhAddEnglishCounter(
        IntPtr query,
        string fullCounterPath,
        UIntPtr userData,
        out IntPtr counter);

    [DllImport("pdh.dll")]
    private static extern uint PdhCollectQueryData(IntPtr query);

    [DllImport("pdh.dll", CharSet = CharSet.Unicode)]
    private static extern uint PdhGetFormattedCounterArray(
        IntPtr counter,
        uint format,
        ref uint bufferSize,
        out uint itemCount,
        IntPtr itemBuffer);

    [DllImport("pdh.dll")]
    private static extern uint PdhCloseQuery(IntPtr query);
}
