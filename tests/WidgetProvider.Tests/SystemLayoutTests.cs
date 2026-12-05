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
    [InlineData(2, false, false, false)]
    [InlineData(3, false, true, false)]
    [InlineData(4, true, true, true)]
    public void MediumCardStepsAtThreeAndFourValues(
        int visibleValues,
        bool compactValues,
        bool compactDetails,
        bool compactColumns)
    {
        SystemMetricsFormat format = SystemMetricsLayout.For(small: false, visibleValues);

        Assert.Equal(compactValues, format.CompactValues);
        Assert.Equal(compactDetails, format.CompactDetails);
        Assert.Equal(compactColumns, format.CompactColumns);
    }

    [Theory]
    [InlineData(2, 84, "extraLarge")]
    [InlineData(3, 72, "large")]
    [InlineData(4, 60, "medium")]
    public void MediumGaugeGeometryFollowsTheValueCount(
        int visibleValues,
        int gaugeHeight,
        string valueSize)
    {
        SystemMetricsFormat format = SystemMetricsLayout.For(small: false, visibleValues);

        Assert.Equal(gaugeHeight, format.GaugeHeight);
        Assert.Equal(valueSize, format.ValueSize);
    }

    [Theory]
    [InlineData(2, false)]
    [InlineData(3, false)]
    [InlineData(4, true)]
    public void HostCompactDetailsFollowTheFourValueThreshold(
        int visibleValues,
        bool compact)
    {
        Assert.Equal(compact, SystemMetricsLayout.IsCompact(visibleValues));
    }

    [Fact]
    public void SmallCardOnlyCompactsItsFigures()
    {
        SystemMetricsFormat format = SystemMetricsLayout.For(small: true, 3);

        Assert.True(format.CompactValues);
        Assert.False(format.CompactDetails);
        Assert.False(format.CompactColumns);
        Assert.Equal(40, format.GaugeHeight);
        Assert.Equal("small", format.ValueSize);
    }
}

public sealed class SystemCardFormatTests
{
    private static readonly GaugePalette Palette = new(0xFF0067C0, 0x240067C0);

    [Fact]
    public void FourValuesUseShortLabelsAndKeepTheBatteryDetail()
    {
        List<string> texts = CardTexts(Snapshot(withBattery: true));

        // CPU, RAM, GPU and battery fill the medium card. The CPU detail keeps
        // its short form, RAM and GPU shorten as well, and the battery still has
        // room for its state line.
        Assert.Contains("12 Kerne", texts);
        Assert.DoesNotContain(texts, text => text.Contains("logische Kerne", StringComparison.Ordinal));
        Assert.Contains(texts, text => text.Contains("15,4/16 GB", StringComparison.Ordinal));
        Assert.Contains(texts, text => text.Contains("1,2 GB", StringComparison.Ordinal));
        Assert.Contains("Akkubetrieb", texts);

        Assert.DoesNotContain(texts, text => text.Contains("VRAM", StringComparison.Ordinal));
        Assert.DoesNotContain("Arbeitsspeicher", texts);
        Assert.DoesNotContain("Zone", texts);
        Assert.DoesNotContain("Thermalzone", texts);
        Assert.DoesNotContain("ACPI", texts);

        Assert.Contains(texts, text => text is "CPU" or "CPU %");
        Assert.Contains(texts, text => text is "RAM" or "RAM %");
        Assert.Contains(texts, text => text is "GPU" or "GPU %");
        Assert.Contains(texts, text => text is "Akku" or "Akku %");
    }

    [Fact]
    public void ThreeValuesKeepFullLabelsAndTheVramUnit()
    {
        var selection = new SystemMetricSelection(
            Cpu: true,
            Ram: true,
            Gpu: true,
            Battery: false);

        List<string> texts = CardTexts(Snapshot(withBattery: false), selection);

        // At three values the details are short, but the labels and the GPU
        // unit still have room for their full forms.
        Assert.Contains("12 Kerne", texts);
        Assert.Contains(texts, text => text.Contains("15,4/16 GB", StringComparison.Ordinal));
        Assert.Contains(texts, text => text.Contains("1,2 GB VRAM", StringComparison.Ordinal));

        // The ring label always carries the unit; the text fallback uses the
        // full label that the three-value card still has room for.
        Assert.Contains(texts, text => text is "CPU" or "CPU %");
        Assert.Contains(texts, text => text is "Arbeitsspeicher" or "RAM %");
        Assert.DoesNotContain("Zone", texts);
        Assert.DoesNotContain("Thermalzone", texts);
        Assert.DoesNotContain("ACPI", texts);
        Assert.DoesNotContain(texts, text => text is "Akku" or "Akku %");
    }

    [Fact]
    public void SettingsPanelOffersNoTemperatureSwitch()
    {
        string json = Cards.SystemWidget(
            Snapshot(withBattery: true),
            WidgetSize.Medium,
            SystemMetricSelection.All,
            editing: true,
            Palette);

        Assert.Contains(Cards.ToggleSystemCpuVerb, json, StringComparison.Ordinal);
        Assert.DoesNotContain("toggleSystemTemperature", json, StringComparison.Ordinal);
        Assert.DoesNotContain("Temperatur", json, StringComparison.Ordinal);
        Assert.DoesNotContain("Thermal", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("ACPI", json, StringComparison.Ordinal);
    }

    [Fact]
    public void SmallCardKeepsItsValuesAndGearInOneRow()
    {
        // CPU and RAM plus the settings gear; the battery adds a third value.
        Assert.Equal(3, SmallCardColumnCount(withBattery: false));
        Assert.Equal(4, SmallCardColumnCount(withBattery: true));
    }

    [Fact]
    public void SmallCardShowsCpuRamAndOnlyThePresentBattery()
    {
        List<string> withoutBattery = CardTexts(Snapshot(withBattery: false), small: true);
        Assert.Contains(withoutBattery, text => text is "CPU" or "CPU %");
        Assert.Contains(withoutBattery, text => text is "RAM" or "RAM %");
        Assert.DoesNotContain(withoutBattery, text => text is "Akku" or "Akku %");
        Assert.DoesNotContain(withoutBattery, text => text is "GPU" or "GPU %");

        List<string> withBattery = CardTexts(Snapshot(withBattery: true), small: true);
        Assert.Contains(withBattery, text => text is "Akku" or "Akku %");
        Assert.DoesNotContain(withBattery, text => text is "GPU" or "GPU %");
    }

    private static SystemSnapshot Snapshot(bool withBattery) => new(
        CpuPercent: 12.5,
        MemoryPercent: 96.25,
        MemoryUsedBytes: 16_535_624_090,
        MemoryTotalBytes: 17_179_869_184,
        GpuPercent: 3,
        GpuMemoryUsedBytes: 1_288_490_189,
        HasGpu: true,
        BatteryPercent: withBattery ? 80 : null,
        Battery: withBattery ? BatteryState.OnBattery : BatteryState.NoBattery,
        LogicalProcessors: 12,
        UpdatedAt: new DateTimeOffset(2026, 12, 5, 12, 0, 0, TimeSpan.Zero));

    private static List<string> CardTexts(
        SystemSnapshot snapshot,
        SystemMetricSelection? selection = null,
        bool small = false)
    {
        string json = Cards.SystemWidget(
            snapshot,
            small ? WidgetSize.Small : WidgetSize.Medium,
            selection ?? SystemMetricSelection.All,
            editing: false,
            Palette);

        using JsonDocument document = JsonDocument.Parse(json);
        var texts = new List<string>();
        CollectTexts(document.RootElement, texts);
        return texts;
    }

    private static int SmallCardColumnCount(bool withBattery)
    {
        string json = Cards.SystemWidget(
            Snapshot(withBattery),
            WidgetSize.Small,
            SystemMetricSelection.All,
            editing: false,
            Palette);

        using JsonDocument document = JsonDocument.Parse(json);
        return FindColumnSet(document.RootElement).GetProperty("columns").GetArrayLength();
    }

    private static JsonElement FindColumnSet(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            if (element.TryGetProperty("type", out JsonElement type) &&
                type.ValueKind == JsonValueKind.String &&
                type.GetString() == "ColumnSet")
            {
                return element;
            }

            foreach (JsonProperty property in element.EnumerateObject())
            {
                JsonElement found = FindColumnSet(property.Value);
                if (found.ValueKind != JsonValueKind.Undefined)
                {
                    return found;
                }
            }
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement item in element.EnumerateArray())
            {
                JsonElement found = FindColumnSet(item);
                if (found.ValueKind != JsonValueKind.Undefined)
                {
                    return found;
                }
            }
        }

        return default;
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
