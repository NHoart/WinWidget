namespace CustomWidgets.WidgetProvider;

/// <summary>
/// The single owner of the System card's value-count layout: the 3/4/5 compact
/// steps, the ring height and the figure size. The board steps through three
/// forms as columns narrow — short detail lines from three values, short labels
/// from four, and the dense layout from five — while the desktop host shares
/// the five-value rule. Keeping the numbers here stops the renderers and their
/// flags from drifting apart.
/// </summary>
internal static class SystemMetricsLayout
{
    /// <summary>Visible values from which the detail lines take their short form.</summary>
    private const int CompactDetailsValueCount = 3;

    /// <summary>Visible values from which the labels and the GPU detail narrow.</summary>
    private const int CompactColumnsValueCount = 4;

    /// <summary>Visible values from which the small card's figures step down.</summary>
    private const int SmallCompactValuesValueCount = 3;

    /// <summary>Visible values from which the shared dense layout applies.</summary>
    private const int DenseValueCount = 5;

    /// <summary>The ring height of the small card.</summary>
    private const int SmallGaugeHeight = 40;

    /// <summary>
    /// The board layout for a card with this many visible values. The small
    /// card never shows details or the dense form.
    /// </summary>
    internal static SystemMetricsFormat For(bool small, int visibleValues) => new(
        CompactValues: small
            ? visibleValues >= SmallCompactValuesValueCount
            : visibleValues >= CompactColumnsValueCount,
        CompactDetails: !small && visibleValues >= CompactDetailsValueCount,
        CompactColumns: !small && visibleValues >= CompactColumnsValueCount,
        Dense: !small && visibleValues >= DenseValueCount,
        GaugeHeight: small ? SmallGaugeHeight : MediumGaugeHeight(visibleValues),
        ValueSize: small
            ? "small"
            : visibleValues switch
            {
                <= 2 => "extraLarge",
                3 => "large",
                _ => "medium"
            });

    /// <summary>The ring height for the number of visible values.</summary>
    private static int MediumGaugeHeight(int visibleValues) => visibleValues switch
    {
        >= 5 => 52,
        4 => 60,
        3 => 72,
        2 => 84,
        _ => 90
    };

    /// <summary>Visible values from which the desktop host switches to compact.</summary>
    internal static bool IsCompact(int visibleValues) => visibleValues >= DenseValueCount;
}

/// <summary>
/// The System card's layout for one value count. The names say what changes
/// rather than how many columns there are: the compact columns still apply at
/// five values, where the dense form hides the detail lines.
/// </summary>
internal readonly record struct SystemMetricsFormat(
    bool CompactValues,
    bool CompactDetails,
    bool CompactColumns,
    bool Dense,
    int GaugeHeight,
    string ValueSize);
