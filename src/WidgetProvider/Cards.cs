using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using CustomWidgets.WidgetProvider.Services;
using Microsoft.Windows.Widgets;
using Microsoft.Windows.Widgets.Providers;

namespace CustomWidgets.WidgetProvider;

/// <summary>
/// Builds the Adaptive Card host-theme payloads. The base cards intentionally
/// use only host-theme colors (default text, isSubtle, and the accent color for
/// the settings panel's "Fertig" link) so light and dark mode both render
/// correctly. The optional BoardTheme post-processor adds a design background
/// and explicit light/dark text when the user opts in. The System summary's
/// rings are transparent PNG container backgrounds; their readings stay host
/// text so they follow the same light or dark theme.
/// </summary>
internal static class Cards
{
    internal const string OpenSourceAppVerb = "openSourceApp";
    internal const string OpenSystemSettingsVerb = "editSystemMetrics";
    internal const string CloseSystemSettingsVerb = "closeSystemMetricsEditor";
    internal const string ToggleSystemCpuVerb = "toggleSystemCpu";
    internal const string ToggleSystemRamVerb = "toggleSystemRam";
    internal const string ToggleSystemGpuVerb = "toggleSystemGpu";
    internal const string ToggleSystemTemperatureVerb = "toggleSystemTemperature";
    internal const string ToggleSystemBatteryVerb = "toggleSystemBattery";

    private static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");

    private static readonly object OpenSourceAppAction = new
    {
        type = "Action.Execute",
        title = "App öffnen",
        verb = OpenSourceAppVerb
    };

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static string NowPlaying(MediaSnapshot media, WidgetSize size)
    {
        bool small = size == WidgetSize.Small;

        if (media.Status != MediaStatus.Available)
        {
            return BuildEmptyNowPlaying(media, small);
        }

        string title = Clip(media.Title, 120);
        string artist = Clip(media.Artist, 100);
        string album = Clip(media.Album, 100);

        var body = new List<object>();

        if (small)
        {
            var titleBlock = new
            {
                type = "TextBlock",
                text = title,
                weight = "bolder",
                size = "medium",
                wrap = true,
                maxLines = 2,
                spacing = "none"
            };

            var artistBlock = new
            {
                type = "TextBlock",
                text = artist,
                size = "small",
                isSubtle = true,
                wrap = true,
                maxLines = 1,
                spacing = "none"
            };

            if (!string.IsNullOrEmpty(media.ArtDataUri))
            {
                body.Add(new
                {
                    type = "ColumnSet",
                    columns = new object[]
                    {
                        new
                        {
                            type = "Column",
                            width = "auto",
                            verticalContentAlignment = "center",
                            items = new object[]
                            {
                                new
                                {
                                    type = "Image",
                                    url = media.ArtDataUri,
                                    altText = "Albumcover",
                                    size = "small"
                                }
                            }
                        },
                        new
                        {
                            type = "Column",
                            width = "stretch",
                            spacing = "medium",
                            verticalContentAlignment = "center",
                            items = new object[] { titleBlock, artistBlock }
                        }
                    }
                });
            }
            else
            {
                body.Add(titleBlock);
                body.Add(artistBlock);
            }
        }
        else
        {
            var textItems = new List<object>
            {
                new
                {
                    type = "TextBlock",
                    text = "JETZT LÄUFT",
                    size = "small",
                    weight = "bolder",
                    isSubtle = true,
                    spacing = "none"
                },
                new
                {
                    type = "TextBlock",
                    text = title,
                    size = "large",
                    weight = "bolder",
                    wrap = true,
                    maxLines = 2,
                    spacing = "small"
                },
                new
                {
                    type = "TextBlock",
                    text = artist,
                    wrap = true,
                    maxLines = 1,
                    spacing = "none"
                }
            };

            if (!string.IsNullOrWhiteSpace(album))
            {
                textItems.Add(new
                {
                    type = "TextBlock",
                    text = album,
                    size = "small",
                    isSubtle = true,
                    wrap = true,
                    maxLines = 1,
                    spacing = "none"
                });
            }

            if (media.IsPaused)
            {
                textItems.Add(new
                {
                    type = "TextBlock",
                    text = "Pausiert",
                    size = "small",
                    isSubtle = true,
                    spacing = "small"
                });
            }

            if (!string.IsNullOrEmpty(media.ArtDataUri))
            {
                body.Add(new
                {
                    type = "ColumnSet",
                    columns = new object[]
                    {
                        new
                        {
                            type = "Column",
                            width = "auto",
                            verticalContentAlignment = "top",
                            items = new object[]
                            {
                                new
                                {
                                    type = "Image",
                                    url = media.ArtDataUri,
                                    altText = "Albumcover",
                                    size = "medium"
                                }
                            }
                        },
                        new
                        {
                            type = "Column",
                            width = "stretch",
                            spacing = "medium",
                            verticalContentAlignment = "center",
                            items = textItems.ToArray()
                        }
                    }
                });
            }
            else
            {
                body.AddRange(textItems);
            }
        }

        object? selectAction = string.IsNullOrWhiteSpace(media.SourceAppUserModelId)
            ? null
            : OpenSourceAppAction;

        return Serialize(new CardDocument { Body = body, SelectAction = selectAction });
    }

    public static string SystemWidget(
        SystemSnapshot snapshot,
        WidgetSize size,
        SystemMetricSelection selection,
        bool editing,
        GaugePalette palette)
    {
        bool small = size == WidgetSize.Small;
        return editing
            ? SystemSettings(snapshot, small, selection)
            : SystemSummary(snapshot, small, selection, palette);
    }

    private static string SystemSummary(
        SystemSnapshot snapshot,
        bool small,
        SystemMetricSelection selection,
        GaugePalette palette)
    {
        string memoryDetail = snapshot.MemoryTotalBytes > 0
            ? $"{Gigabytes(snapshot.MemoryUsedBytes)} von {Gigabytes(snapshot.MemoryTotalBytes)} GB"
            : "Nicht verfügbar";

        bool showGpu = !small && selection.Gpu && snapshot.HasGpu;

        // The medium card always has room for the temperature. The small card is
        // sized for three values; without a battery the third slot is free, so
        // the temperature takes it there.
        bool showTemperature = selection.Temperature &&
            snapshot.HasTemperature &&
            (!small || !snapshot.HasBattery);
        bool showBattery = selection.Battery && snapshot.HasBattery;
        int valueCount = (selection.Cpu ? 1 : 0) +
            (selection.Ram ? 1 : 0) +
            (showGpu ? 1 : 0) +
            (showTemperature ? 1 : 0) +
            (showBattery ? 1 : 0);

        // The 3/4/5 thresholds live in SystemMetricsLayout; the rings scale
        // their own type with the ring height instead of the value flag.
        bool compactValues = small ? valueCount >= 3 : valueCount >= 4;
        bool dense = !small && SystemMetricsLayout.IsCompact(valueCount);
        bool compactFourColumns = !small && compactValues;
        bool compactDetails = !small && valueCount >= 3;
        int gaugeHeight = small
            ? 40
            : valueCount switch
            {
                >= 5 => 52,
                4 => 60,
                3 => 72,
                2 => 84,
                _ => 90
            };
        string valueSize = small
            ? "small"
            : valueCount switch
            {
                <= 2 => "extraLarge",
                3 => "large",
                _ => "medium"
            };

        // The unit sits in the label above the ring, so the reading itself can
        // stay a single, centered host text line at every gauge size.
        var tiles = new List<MetricTile>();
        if (selection.Cpu)
        {
            tiles.Add(MetricTile.FromPercent(
                "CPU",
                "CPU %",
                snapshot.CpuPercent,
                small
                    ? null
                    : compactDetails
                        ? $"{snapshot.LogicalProcessors} Kerne"
                        : $"{snapshot.LogicalProcessors} logische Kerne"));
        }

        if (selection.Ram)
        {
            // "RAM" keeps the small card's three value columns from wrapping,
            // and the four/five-value medium card needs the short label as well.
            string? ramDetail = small || dense
                ? null
                : compactDetails
                    ? CompactMemoryDetail(snapshot)
                    : memoryDetail;

            tiles.Add(MetricTile.FromPercent(
                small || compactFourColumns ? "RAM" : "Arbeitsspeicher",
                "RAM %",
                snapshot.MemoryPercent,
                ramDetail));
        }

        // The small card is sized for three values and a fourth column would
        // not fit; the GPU appears in the medium card and in the desktop host.
        // The tile disappears when no GPU counters exist; the preference is kept.
        if (showGpu)
        {
            string gpuDetail = string.Empty;
            if (!dense && snapshot.GpuMemoryUsedBytes is ulong gpuMemory)
            {
                string used = Gigabytes(gpuMemory);
                gpuDetail = compactFourColumns ? $"{used} GB" : $"{used} GB VRAM";
            }

            tiles.Add(MetricTile.FromPercent(
                "GPU",
                "GPU %",
                snapshot.GpuPercent,
                gpuDetail));
        }

        // The temperature comes from the ACPI thermal zones. Without a usable
        // zone Windows exposes no counter, and the tile stays hidden.
        if (showTemperature)
        {
            tiles.Add(MetricTile.FromTemperature(
                snapshot.TemperatureCelsius,
                small || dense ? null : compactFourColumns ? "Zone" : "Thermalzone"));
        }

        // A device without a battery never gets a battery column; the saved
        // preference is kept in case a battery appears later.
        if (showBattery)
        {
            string batteryDetail = snapshot.Battery switch
            {
                BatteryState.Charging => "Lädt",
                BatteryState.OnAc => "Netzbetrieb",
                BatteryState.OnBattery => "Akkubetrieb",
                _ => "Nicht verfügbar"
            };

            tiles.Add(MetricTile.FromBattery(
                snapshot.BatteryPercent,
                small || dense ? null : batteryDetail));
        }

        int columnWidth = small
            ? Math.Max(gaugeHeight, (CardContentWidth - SmallGearWidth) / Math.Max(1, tiles.Count))
            : Math.Max(gaugeHeight, CardContentWidth / Math.Max(1, tiles.Count));

        var requests = new GaugeImageRequest[tiles.Count];
        for (int i = 0; i < tiles.Count; i++)
        {
            requests[i] = new GaugeImageRequest(
                tiles[i].Reading,
                columnWidth,
                gaugeHeight,
                palette);
        }

        IReadOnlyList<string?> images = SystemGaugeImages.Render(requests);
        bool useRings = images.Count == tiles.Count &&
            images.All(image => !string.IsNullOrEmpty(image));

        var columns = new List<object>(tiles.Count);
        for (int i = 0; i < tiles.Count; i++)
        {
            columns.Add(useRings
                ? GaugeStat(tiles[i], images[i]!, gaugeHeight, valueSize, small)
                : Stat(
                    tiles[i].DisplayValue,
                    tiles[i].Label,
                    tiles[i].Detail,
                    compactValues));
        }

        if (small)
        {
            // The small card has only 82 px of content. Keeping the settings
            // gear in the value row instead of a button header leaves room for
            // all three values even when the host renders 40 px buttons.
            var smallBody = new List<object>
            {
                new
                {
                    type = "TextBlock",
                    text = "SYSTEM",
                    size = "small",
                    weight = "bolder",
                    isSubtle = true,
                    spacing = "none"
                },
                SystemSmallValueRow(columns)
            };

            return Serialize(new CardDocument { Body = smallBody });
        }

        var headerItems = new List<object>
        {
            new
            {
                type = "TextBlock",
                text = "System",
                size = "medium",
                weight = "bolder",
                spacing = "none"
            },
            new
            {
                type = "TextBlock",
                text = $"Aktualisiert um {snapshot.UpdatedAt.ToLocalTime().ToString("HH:mm", German)}",
                size = "small",
                isSubtle = true,
                spacing = "none"
            }
        };

        var body = new List<object>
        {
            SystemHeader(headerItems, SettingsAction("\u2699 Einstellungen"))
        };

        if (columns.Count > 0)
        {
            body.Add(new
            {
                type = "ColumnSet",
                spacing = "medium",
                columns = columns.ToArray()
            });
        }
        else
        {
            body.Add(new
            {
                type = "TextBlock",
                text = "Keine Werte sichtbar",
                size = "small",
                isSubtle = true,
                wrap = true,
                spacing = "medium"
            });
        }

        return Serialize(new CardDocument { Body = body });
    }

    /// <summary>
    /// Small summary row: the visible values and the settings gear share one
    /// row, so the card keeps its header line and still fits the 82 px content
    /// height.
    /// </summary>
    private static object SystemSmallValueRow(IReadOnlyList<object> stats)
    {
        var columns = new List<object>(stats);
        if (columns.Count == 0)
        {
            columns.Add(new
            {
                type = "Column",
                width = "stretch",
                verticalContentAlignment = "center",
                items = new object[]
                {
                    new
                    {
                        type = "TextBlock",
                        text = "Keine Werte sichtbar",
                        size = "small",
                        isSubtle = true,
                        wrap = true,
                        spacing = "none"
                    }
                }
            });
        }

        // The small card has no room for a text label next to the gear; the
        // medium card names the same action "⚙ Einstellungen".
        columns.Add(new
        {
            type = "Column",
            width = "auto",
            verticalContentAlignment = "center",
            items = new object[]
            {
                new
                {
                    type = "ActionSet",
                    spacing = "none",
                    actions = new object[] { SettingsAction("\u2699") }
                }
            }
        });

        return new
        {
            type = "ColumnSet",
            spacing = "small",
            columns = columns.ToArray()
        };
    }

    private static object SettingsAction(string title)
    {
        return new
        {
            type = "Action.Execute",
            title,
            verb = OpenSystemSettingsVerb,
            associatedInputs = "none"
        };
    }

    /// <summary>
    /// In-card settings panel. It replaces the summary while it is open, so the
    /// small card does not need room for both the settings and the values.
    /// </summary>
    private static string SystemSettings(
        SystemSnapshot snapshot,
        bool small,
        SystemMetricSelection selection)
    {
        // The small card has 268 px for three buttons. Without the space after
        // the state marker, the row stays inside that width even with the
        // host's button padding.
        var actions = new List<object>
        {
            MetricToggleAction("CPU", selection.Cpu, ToggleSystemCpuVerb, small),
            MetricToggleAction("RAM", selection.Ram, ToggleSystemRamVerb, small)
        };

        if (!small && snapshot.HasGpu)
        {
            actions.Add(MetricToggleAction("GPU", selection.Gpu, ToggleSystemGpuVerb));
        }

        // The small settings panel only offers the temperature when its third
        // value slot is free; with a battery the small card stays CPU/RAM/Akku.
        if (snapshot.HasTemperature && (!small || !snapshot.HasBattery))
        {
            // The small row has 268 px for three buttons; "Temp." keeps the
            // same margin the previous CPU/RAM/Akku row had.
            actions.Add(MetricToggleAction(
                small ? "Temp." : "Temperatur",
                selection.Temperature,
                ToggleSystemTemperatureVerb,
                small));
        }

        if (snapshot.HasBattery)
        {
            actions.Add(MetricToggleAction("Akku", selection.Battery, ToggleSystemBatteryVerb, small));
        }

        var headerItems = new List<object>
        {
            new
            {
                type = "TextBlock",
                text = "Einstellungen",
                size = small ? "small" : "medium",
                weight = "bolder",
                spacing = "none",
                wrap = false
            },
            new
            {
                type = "TextBlock",
                text = small ? "Antippen: ein/aus" : "Antippen blendet den Wert ein oder aus.",
                size = "small",
                isSubtle = true,
                wrap = true,
                spacing = "none"
            }
        };

        var body = new List<object>
        {
            SystemSettingsHeader(headerItems)
        };

        // The medium card has room for two rows; splitting every 3+ toggle
        // configuration avoids a 272 px row in 268 px. The small card's compact
        // titles keep its three toggles in one row.
        if (!small && actions.Count >= 3)
        {
            int firstRowCount = (actions.Count + 1) / 2;
            body.Add(ActionRow(actions.GetRange(0, firstRowCount), "medium"));
            body.Add(ActionRow(
                actions.GetRange(firstRowCount, actions.Count - firstRowCount),
                "small"));
        }
        else
        {
            body.Add(ActionRow(actions, small ? "none" : "medium"));
        }

        return Serialize(new CardDocument { Body = body });
    }

    private static object SystemHeader(IReadOnlyList<object> leftItems, object action)
    {
        return new
        {
            type = "ColumnSet",
            spacing = "none",
            columns = new object[]
            {
                new
                {
                    type = "Column",
                    width = "stretch",
                    verticalContentAlignment = "center",
                    items = leftItems.ToArray()
                },
                new
                {
                    type = "Column",
                    width = "auto",
                    verticalContentAlignment = "center",
                    items = new object[]
                    {
                        new
                        {
                            type = "ActionSet",
                            spacing = "none",
                            actions = new[] { action }
                        }
                    }
                }
            }
        };
    }

    /// <summary>
    /// Settings header with a compact "Fertig" text action instead of a button.
    /// A button header plus the toggle row would take 80 of the small card's
    /// 82 px before any host margin.
    /// </summary>
    private static object SystemSettingsHeader(IReadOnlyList<object> leftItems)
    {
        object closeAction = new
        {
            type = "Action.Execute",
            title = "Fertig",
            verb = CloseSystemSettingsVerb,
            associatedInputs = "none"
        };

        return new
        {
            type = "ColumnSet",
            spacing = "none",
            columns = new object[]
            {
                // The whole header closes the settings panel, so the small card
                // gets a large target even though "Fertig" itself is only text.
                new
                {
                    type = "Column",
                    width = "stretch",
                    verticalContentAlignment = "center",
                    selectAction = closeAction,
                    items = leftItems.ToArray()
                },
                new
                {
                    type = "Column",
                    width = "auto",
                    verticalContentAlignment = "center",
                    selectAction = closeAction,
                    items = new object[]
                    {
                        new
                        {
                            type = "TextBlock",
                            text = "Fertig",
                            size = "default",
                            weight = "bolder",
                            color = "accent",
                            spacing = "none",
                            wrap = false
                        }
                    }
                }
            }
        };
    }

    private static object ActionRow(IReadOnlyList<object> actions, string spacing)
    {
        return new
        {
            type = "ActionSet",
            spacing,
            actions = actions.ToArray()
        };
    }

    private static object MetricToggleAction(
        string label,
        bool visible,
        string verb,
        bool compact = false)
    {
        return new
        {
            type = "Action.Execute",
            title = visible
                ? (compact ? $"✓{label}" : $"✓ {label}")
                : (compact ? $"+{label}" : $"+ {label}"),
            verb,
            associatedInputs = "none"
        };
    }

    private static object Stat(
        string value,
        string label,
        string? detail,
        bool compactValue = false)
    {
        var items = new List<object>
        {
            new
            {
                type = "TextBlock",
                text = value,
                size = compactValue ? "medium" : "large",
                weight = "bolder",
                wrap = false,
                spacing = "none"
            },
            new
            {
                type = "TextBlock",
                text = label,
                size = "small",
                isSubtle = true,
                wrap = true,
                spacing = "none"
            }
        };

        if (!string.IsNullOrEmpty(detail))
        {
            items.Add(new
            {
                type = "TextBlock",
                text = detail,
                size = "small",
                isSubtle = true,
                wrap = true,
                spacing = "none"
            });
        }

        return new
        {
            type = "Column",
            width = "stretch",
            spacing = "none",
            items = items.ToArray()
        };
    }

    /// <summary>
    /// Vertical padding around the reading. It centers the number even in hosts
    /// that ignore the container's vertical content alignment; the host's own
    /// alignment stays in place as the second line of defence.
    /// </summary>
    private static (int Top, int Bottom) GaugeSpacers(int height, string valueSize)
    {
        int lineHeight = valueSize switch
        {
            "small" => 16,
            "medium" => 21,
            "large" => 26,
            _ => 31
        };
        int top = Math.Max(0, (height - lineHeight) / 2);
        return (top, Math.Max(0, height - lineHeight - top));
    }

    private static object GaugeSpacer(int height) => new
    {
        type = "Container",
        minHeight = $"{height}px",
        spacing = "none",
        items = Array.Empty<object>()
    };

    private const int CardContentWidth = 268;
    private const int SmallGearWidth = 40;

    /// <summary>
    /// One value tile. The ring label carries the unit because the ring itself
    /// only holds the reading; the other two fields keep the text fallback.
    /// </summary>
    private readonly record struct MetricTile(
        string Label,
        string RingLabel,
        string DisplayValue,
        int? Reading,
        string? Detail)
    {
        internal static MetricTile FromPercent(
            string label,
            string ringLabel,
            double? value,
            string? detail)
        {
            int? reading = Round(value);
            return new MetricTile(
                label,
                ringLabel,
                FormatReading(reading, "%"),
                reading,
                detail);
        }

        internal static MetricTile FromTemperature(double? value, string? detail)
        {
            int? reading = Round(value);
            return new MetricTile(
                "TEMP",
                "TEMP °C",
                FormatReading(reading, "°C"),
                reading,
                detail);
        }

        internal static MetricTile FromBattery(int? value, string? detail) =>
            new(
                "Akku",
                "Akku %",
                FormatReading(value, "%"),
                value,
                detail);

        private static int? Round(double? value) =>
            value is { } reading && double.IsFinite(reading)
                ? (int)Math.Round(reading, MidpointRounding.AwayFromZero)
                : null;

        private static string FormatReading(int? reading, string unit) =>
            reading is null
                ? "–"
                : reading.Value.ToString(German) + " " + unit;
    }

    /// <summary>
    /// A column with the ring as a container background and the reading as a
    /// centered host text line. The unit stays in the label above the ring, so
    /// the host can keep the number on a single line at every size.
    /// </summary>
    private static object GaugeStat(
        MetricTile tile,
        string imageUrl,
        int height,
        string valueSize,
        bool small)
    {
        (int top, int bottom) = GaugeSpacers(height, valueSize);
        var items = new List<object>
        {
            new
            {
                type = "TextBlock",
                text = tile.RingLabel,
                size = "small",
                isSubtle = true,
                horizontalAlignment = "center",
                wrap = false,
                spacing = "none"
            },
            new
            {
                type = "Container",
                minHeight = $"{height}px",
                verticalContentAlignment = "center",
                spacing = small ? "none" : "small",
                backgroundImage = new
                {
                    url = imageUrl,
                    fillMode = "cover",
                    verticalAlignment = "center",
                    horizontalAlignment = "center"
                },
                items = new object[]
                {
                    GaugeSpacer(top),
                    new
                    {
                        type = "TextBlock",
                        text = tile.Reading is { } reading
                            ? reading.ToString(German)
                            : "–",
                        size = valueSize,
                        weight = "bolder",
                        horizontalAlignment = "center",
                        wrap = false,
                        maxLines = 1,
                        spacing = "none"
                    },
                    GaugeSpacer(bottom)
                }
            }
        };

        if (!string.IsNullOrEmpty(tile.Detail))
        {
            items.Add(new
            {
                type = "TextBlock",
                text = tile.Detail,
                size = "small",
                isSubtle = true,
                horizontalAlignment = "center",
                wrap = true,
                spacing = "small"
            });
        }

        return new
        {
            type = "Column",
            width = "stretch",
            spacing = "none",
            items = items.ToArray()
        };
    }

    private static string BuildEmptyNowPlaying(MediaSnapshot media, bool small)
    {
        (string title, string message) = media.Status switch
        {
            MediaStatus.AccessDenied => (
                "Medienzugriff verweigert",
                "Die Berechtigung „Globale Mediensteuerung“ fehlt oder wurde entzogen."),
            MediaStatus.Error => (
                "Medien nicht verfügbar",
                media.ErrorMessage ?? "Die Wiedergabeinformationen konnten nicht gelesen werden."),
            _ => (
                "Keine Wiedergabe",
                "Starten Sie einen Player, um Titel, Interpret und Cover zu sehen.")
        };

        var body = new List<object>();

        if (small)
        {
            body.Add(new
            {
                type = "TextBlock",
                text = "♪",
                size = "extraLarge",
                isSubtle = true,
                spacing = "none"
            });
            body.Add(new
            {
                type = "TextBlock",
                text = title,
                weight = "bolder",
                wrap = true,
                maxLines = 2,
                spacing = "small"
            });
            body.Add(new
            {
                type = "TextBlock",
                text = media.Status == MediaStatus.NoSession ? "Player starten" : "Berechtigung prüfen",
                size = "small",
                isSubtle = true,
                wrap = true,
                spacing = "none"
            });
        }
        else
        {
            body.Add(new
            {
                type = "TextBlock",
                text = "JETZT LÄUFT",
                size = "small",
                weight = "bolder",
                isSubtle = true,
                spacing = "none"
            });
            body.Add(new
            {
                type = "TextBlock",
                text = title,
                size = "large",
                weight = "bolder",
                wrap = true,
                spacing = "small"
            });
            body.Add(new
            {
                type = "TextBlock",
                text = message,
                size = "small",
                isSubtle = true,
                wrap = true,
                maxLines = 2,
                spacing = "none"
            });
        }

        return Serialize(new CardDocument { Body = body });
    }

    private static string Gigabytes(ulong bytes) =>
        (bytes / (1024.0 * 1024.0 * 1024.0)).ToString("0.0", German);

    private static string WholeGigabytes(ulong bytes) =>
        (bytes / (1024.0 * 1024.0 * 1024.0)).ToString("0", German);

    /// <summary>
    /// Used and installed memory on one line. The installed total is rounded to
    /// whole GB so that "14,9/15,6 GB" (67.1 px) fits the 67 px column; a
    /// three-digit total drops the used value's decimal as well.
    /// </summary>
    private static string? CompactMemoryDetail(SystemSnapshot snapshot)
    {
        if (snapshot.MemoryTotalBytes == 0)
        {
            return null;
        }

        string total = WholeGigabytes(snapshot.MemoryTotalBytes);
        string used = total.Length >= 3
            ? WholeGigabytes(snapshot.MemoryUsedBytes)
            : Gigabytes(snapshot.MemoryUsedBytes);
        return $"{used}/{total} GB";
    }

    private static string Clip(string value, int maxLength)
    {
        string trimmed = value.Trim();
        return trimmed.Length <= maxLength ? trimmed : trimmed[..(maxLength - 1)].TrimEnd() + "…";
    }

    private static string Serialize(object card) => JsonSerializer.Serialize(card, JsonOptions);

    private sealed class CardDocument
    {
        [JsonPropertyName("type")]
        public string Type => "AdaptiveCard";

        [JsonPropertyName("$schema")]
        public string Schema => "http://adaptivecards.io/schemas/adaptive-card.json";

        [JsonPropertyName("version")]
        public string Version => "1.5";

        [JsonPropertyName("body")]
        public IReadOnlyList<object> Body { get; init; } = Array.Empty<object>();

        [JsonPropertyName("selectAction")]
        public object? SelectAction { get; init; }
    }
}
