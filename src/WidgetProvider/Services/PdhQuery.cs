using System.Runtime.InteropServices;

namespace CustomWidgets.WidgetProvider.Services;

/// <summary>
/// One PDH query with wildcard counters, shared by the GPU and temperature
/// samplers. It owns the native handles; a sampler keeps its counter handle and
/// decides when an open attempt is retried. Counter handles belong to the
/// query, so they become invalid after <see cref="Close"/> and
/// <see cref="Dispose"/>.
/// </summary>
internal sealed class PdhQuery : IDisposable
{
    private const uint ErrorSuccess = 0;
    private const uint PdhMoreData = 0x800007D2;
    private const uint PdhInvalidHandle = 0xC0000BBC;
    private const uint PdhFormatDouble = 0x00000200;
    private const int MaxBufferAttempts = 4;

    private IntPtr _query;
    private bool _disposed;

    public bool IsOpen => _query != IntPtr.Zero;

    /// <summary>Creates the native query; an already open query is reused.</summary>
    public uint Open()
    {
        if (_disposed)
        {
            return PdhInvalidHandle;
        }

        if (_query != IntPtr.Zero)
        {
            return ErrorSuccess;
        }

        uint status = PdhOpenQuery(null, UIntPtr.Zero, out IntPtr query);
        if (status != ErrorSuccess)
        {
            return status;
        }

        if (query == IntPtr.Zero)
        {
            return PdhInvalidHandle;
        }

        _query = query;
        return ErrorSuccess;
    }

    /// <summary>
    /// Adds a counter by its English path. PdhAddEnglishCounter resolves the
    /// localized counter names itself, so the paths work on every Windows
    /// language.
    /// </summary>
    public uint AddEnglishCounter(string path, out IntPtr counter)
    {
        counter = IntPtr.Zero;
        if (_disposed || _query == IntPtr.Zero)
        {
            return PdhInvalidHandle;
        }

        uint status = PdhAddEnglishCounter(_query, path, UIntPtr.Zero, out IntPtr handle);
        if (status != ErrorSuccess)
        {
            return status;
        }

        if (handle == IntPtr.Zero)
        {
            return PdhInvalidHandle;
        }

        counter = handle;
        return ErrorSuccess;
    }

    /// <summary>Collects a new sample; rate counters need two collects for a value.</summary>
    public bool Collect() =>
        !_disposed && _query != IntPtr.Zero && PdhCollectQueryData(_query) == ErrorSuccess;

    /// <summary>
    /// Reads every instance of a wildcard counter. The first call only reports
    /// the required buffer size; instances can appear between the two calls, so
    /// the read is retried with the grown buffer.
    /// </summary>
    public List<(string Instance, double Value)> Read(IntPtr counter)
    {
        var values = new List<(string Instance, double Value)>();
        if (_disposed || counter == IntPtr.Zero)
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

    /// <summary>Closes the query but keeps the object usable for a later retry.</summary>
    public void Close()
    {
        if (_query == IntPtr.Zero)
        {
            return;
        }

        PdhCloseQuery(_query);
        _query = IntPtr.Zero;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Close();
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
