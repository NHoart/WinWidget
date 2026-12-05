namespace CustomWidgets.WidgetProvider.Desktop;

/// <summary>
/// Labels the board card and the desktop host share. The card passes them to its
/// ring tiles, the host binds to them from XAML with <c>x:Static</c>, so both
/// show the same text instead of two copies that can drift apart.
/// </summary>
public static class SystemMetricLabels
{
    /// <summary>
    /// The reading is the ACPI thermal zone, not the CPU die, so the tile names
    /// its source instead of calling the value a temperature.
    /// </summary>
    public const string Thermal = "ACPI";
}
