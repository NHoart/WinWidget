using System.Text.Json;
using CustomWidgets.WidgetProvider;
using CustomWidgets.WidgetProvider.Services;
using Microsoft.Windows.Widgets;
using Microsoft.Windows.Widgets.Providers;
using Xunit;

namespace CustomWidgets.WidgetProvider.Tests;

public sealed class SystemMetricsLayoutTests
{
    [Theory]
    [InlineData(2, false, false, false, false)]
    [InlineData(3, false, true, false, false)]
    [InlineData(4, true, true, true, false)]
    [InlineData(5, true, true, true, true)]
    public void MediumCardStepsAtThreeFourAndFiveValues(
        int visibleValues,
        bool compactValues,
        bool compactDetails,
        bool compactColumns,
        bool dense)
    {
        SystemMetricsFormat format = SystemMetricsLayout.For(small: false, visibleValues);

        Assert.Equal(compactValues, format.CompactValues);
        Assert.Equal(compactDetails, format.CompactDetails);
        Assert.Equal(compactColumns, format.CompactColumns);
        Assert.Equal(dense, format.Dense);
    }

    [Theory]
    [InlineData(2, 84, "extraLarge")]
    [InlineData(3, 72, "large")]
    [InlineData(4, 60, "medium")]
    [InlineData(5, 52, "medium")]
    public void MediumGaugeGeometryFollowsTheValueCount(
        int visibleValues,
        int gaugeHeight,
        string valueSize)
    {
        SystemMetricsFormat format = SystemMetricsLayout.For(small: false, visibleValues);

        Assert.Equal(gaugeHeight, format.GaugeHeight);
        Assert.Equal(valueSize, format.ValueSize);
    }

    [Fact]
    public void SmallCardOnlyCompactsItsFigures()
    {
        SystemMetricsFormat format = SystemMetricsLayout.For(small: true, 3);

        Assert.True(format.CompactValues);
        Assert.False(format.CompactDetails);
        Assert.False(format.CompactColumns);
        Assert.False(format.Dense);
        Assert.Equal(40, format.GaugeHeight);
        Assert.Equal("small", format.ValueSize);
    }
}

public sealed class SystemCardFormatTests
{
    private static readonly GaugePalette Palette = new(0xFF0067C0, 0x240067C0);

    [Fact]
    public void FiveValuesShowOnlyTheCpuDetailAndShortLabels()
    {
        List<string> texts = CardTexts(Snapshot(withBattery: true));

        // Only the CPU keeps a detail line at five values; the RAM, GPU,
        // thermal-zone and battery details step aside.
        Assert.Contains("12 Kerne", texts);
        Assert.DoesNotContain(texts, text => text.Contains("logische Kerne", StringComparison.Ordinal));
        Assert.DoesNotContain(texts, text => text.Contains("15,4/16 GB", StringComparison.Ordinal));
        Assert.DoesNotContain(texts, text => text.Contains("VRAM", StringComparison.Ordinal));
        Assert.DoesNotContain(texts, text => text.Contains("1,2 GB", StringComparison.Ordinal));
        Assert.DoesNotContain("Zone", texts);
        Assert.DoesNotContain("Thermalzone", texts);
        Assert.DoesNotContain("Akkubetrieb", texts);

        // The labels are the short forms, whether the host shows rings or the
        // text fallback (the ring path prefixes the unit).
        Assert.Contains(texts, text => text is "RAM" or "RAM %");
        Assert.Contains(texts, text => text is "ACPI" or "ACPI °C");
        Assert.Contains(texts, text => text is "GPU" or "GPU %");
        Assert.Contains(texts, text => text is "Akku" or "Akku %");
    }

    [Fact]
    public void FourValuesKeepTheShortGpuDetailAndZoneLabel()
    {
        List<string> texts = CardTexts(Snapshot(withBattery: false));

        // Four values use the short labels and details, but keep the zone name
        // and the GPU memory so the extra width is still readable.
        Assert.Contains("12 Kerne", texts);
        Assert.Contains(texts, text => text.Contains("15,4/16 GB", StringComparison.Ordinal));
        Assert.Contains(texts, text => text.Contains("1,2 GB", StringComparison.Ordinal));
        Assert.Contains("Zone", texts);

        Assert.DoesNotContain(texts, text => text.Contains("VRAM", StringComparison.Ordinal));
        Assert.DoesNotContain("Thermalzone", texts);
        Assert.DoesNotContain("Arbeitsspeicher", texts);
        Assert.DoesNotContain(texts, text => text is "Akku" or "Akku %");

        Assert.Contains(texts, text => text is "RAM" or "RAM %");
        Assert.Contains(texts, text => text is "GPU" or "GPU %");
        Assert.Contains(texts, text => text is "ACPI" or "ACPI °C");
    }

    [Fact]
    public void ThreeValuesKeepFullLabelsAndTheVramUnit()
    {
        var selection = new SystemMetricSelection(
            Cpu: true,
            Ram: true,
            Gpu: true,
            Temperature: false,
            Battery: false);

        List<string> texts = CardTexts(Snapshot(withBattery: false), selection);

        // At three values the details are short, but the labels and the GPU
        // unit still have room for their full forms.
        Assert.Contains("12 Kerne", texts);
        Assert.Contains(texts, text => text.Contains("15,4/16 GB", StringComparison.Ordinal));
        Assert.Contains(texts, text => text.Contains("1,2 GB VRAM", StringComparison.Ordinal));

        // The ring label always carries the unit; the text fallback uses the
        // full label that the three-value card still has room for.
        Assert.Contains(texts, text => text is "Arbeitsspeicher" or "RAM %");
        Assert.DoesNotContain("Zone", texts);
        Assert.DoesNotContain("Thermalzone", texts);
        Assert.DoesNotContain(texts, text => text is "ACPI" or "ACPI °C");
        Assert.DoesNotContain(texts, text => text is "Akku" or "Akku %");
    }

    private static SystemSnapshot Snapshot(bool withBattery) => new(
        CpuPercent: 12.5,
        MemoryPercent: 96.25,
        MemoryUsedBytes: 16_535_624_090,
        MemoryTotalBytes: 17_179_869_184,
        GpuPercent: 3,
        GpuMemoryUsedBytes: 1_288_490_189,
        HasGpu: true,
        TemperatureCelsius: 17,
        HasTemperature: true,
        BatteryPercent: withBattery ? 80 : null,
        Battery: withBattery ? BatteryState.OnBattery : BatteryState.NoBattery,
        LogicalProcessors: 12,
        UpdatedAt: new DateTimeOffset(2026, 12, 5, 12, 0, 0, TimeSpan.Zero));

    private static List<string> CardTexts(
        SystemSnapshot snapshot,
        SystemMetricSelection? selection = null)
    {
        string json = Cards.SystemWidget(
            snapshot,
            WidgetSize.Medium,
            selection ?? SystemMetricSelection.All,
            editing: false,
            Palette);

        using JsonDocument document = JsonDocument.Parse(json);
        var texts = new List<string>();
        CollectTexts(document.RootElement, texts);
        return texts;
    }

    private static void CollectTexts(JsonElement element, List<string> texts)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (JsonProperty property in element.EnumerateObject())
                {
                    if (property.NameEquals("text") && property.Value.ValueKind == JsonValueKind.String)
                    {
                        texts.Add(property.Value.GetString()!);
                    }
                    else
                    {
                        CollectTexts(property.Value, texts);
                    }
                }

                break;
            case JsonValueKind.Array:
                foreach (JsonElement item in element.EnumerateArray())
                {
                    CollectTexts(item, texts);
                }

                break;
        }
    }
}
