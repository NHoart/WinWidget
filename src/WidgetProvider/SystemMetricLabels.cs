namespace CustomWidgets.WidgetProvider;

/// <summary>
/// Labels the board card and the desktop host share. The card uses them as its
/// tile labels, the host binds to them from XAML with <c>x:Static</c>, so both
/// show the same text instead of two copies that can drift apart.
/// </summary>
public static class SystemMetricLabels
{
    /// <summary>
    /// The reading is the ACPI thermal zone, not the CPU die, so the tile names
    /// its source instead of calling the value a temperature.
    /// </summary>
    public const string Thermal = "ACPI";

    /// <summary>The unit the thermal tile shows, shared with its ring.</summary>
    public const string ThermalUnit = "°C";

    /// <summary>The thermal tile label with its unit, derived from <see cref="Thermal"/>.</summary>
    public const string ThermalWithUnit = Thermal + " " + ThermalUnit;
}
