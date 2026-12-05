namespace CustomWidgets.WidgetProvider;

/// <summary>
/// The one layout rule the board cards and the desktop host share: at five
/// visible values the columns narrow on both surfaces, so they switch to the
/// compact form (short labels, smaller figures, short detail lines). This is not
/// the cards' font-size rule for full values, which applies earlier. Keeping
/// the threshold here stops the two renderers from drifting apart.
/// </summary>
internal static class SystemMetricsLayout
{
    /// <summary>Visible values from which the compact layout applies.</summary>
    private const int CompactValueCount = 5;

    internal static bool IsCompact(int visibleValues) => visibleValues >= CompactValueCount;
}
