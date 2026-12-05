namespace CustomWidgets.WidgetProvider;

/// <summary>
/// Labels the board card and the desktop host share. The card uses them as its
/// tile, ring and settings labels; the host binds its stat labels from XAML
/// with <c>x:Static</c>, so both show the same text instead of copies that
/// can drift apart.
/// </summary>
public static class SystemMetricLabels
{
    /// <summary>The percent sign shared by the percentage tiles and their rings.</summary>
    public const string PercentUnit = "%";

    /// <summary>The CPU tile label, shared with the desktop host.</summary>
    public const string Cpu = "CPU";

    /// <summary>The CPU ring label with its unit.</summary>
    public const string CpuWithUnit = Cpu + " " + PercentUnit;

    /// <summary>The short RAM label of the card and the desktop host.</summary>
    public const string Ram = "RAM";

    /// <summary>The short RAM ring label with its unit.</summary>
    public const string RamWithUnit = Ram + " " + PercentUnit;

    /// <summary>
    /// The full RAM label of the medium card and of the host's settings row;
    /// the short form would hide which value the host row controls.
    /// </summary>
    public const string Memory = "Arbeitsspeicher";

    /// <summary>The GPU tile label, shared with the desktop host.</summary>
    public const string Gpu = "GPU";

    /// <summary>The GPU ring label with its unit.</summary>
    public const string GpuWithUnit = Gpu + " " + PercentUnit;

    /// <summary>The battery tile label, shared with the desktop host.</summary>
    public const string Battery = "Akku";

    /// <summary>The battery ring label with its unit.</summary>
    public const string BatteryWithUnit = Battery + " " + PercentUnit;
}
