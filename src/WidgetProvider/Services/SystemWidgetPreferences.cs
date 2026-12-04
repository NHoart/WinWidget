using System.IO;
using System.Text.Json;

namespace CustomWidgets.WidgetProvider.Services;

internal enum SystemMetricKind
{
    Cpu,
    Ram,
    Gpu,
    Temperature,
    Battery
}

internal readonly record struct SystemMetricSelection(
    bool Cpu,
    bool Ram,
    bool Gpu,
    bool Temperature,
    bool Battery)
{
    public static SystemMetricSelection All { get; } = new(true, true, true, true, true);
}

/// <summary>
/// Stores which values the System card in the Windows Widgets Board shows.
/// The desktop host keeps its own selection (and window position) in
/// desktop-host.json; the two surfaces can therefore be configured separately.
/// </summary>
internal static class SystemWidgetPreferences
{
    private static readonly object Gate = new();
    private static SystemMetricSelection? _selection;

    public static SystemMetricSelection Current
    {
        get
        {
            lock (Gate)
            {
                return _selection ??= Load();
            }
        }
    }

    public static void Toggle(SystemMetricKind metric)
    {
        lock (Gate)
        {
            SystemMetricSelection current = _selection ??= Load();
            SystemMetricSelection updated = metric switch
            {
                SystemMetricKind.Cpu => current with { Cpu = !current.Cpu },
                SystemMetricKind.Ram => current with { Ram = !current.Ram },
                SystemMetricKind.Gpu => current with { Gpu = !current.Gpu },
                SystemMetricKind.Temperature => current with { Temperature = !current.Temperature },
                SystemMetricKind.Battery => current with { Battery = !current.Battery },
                _ => current
            };

            _selection = updated;
            Save(updated);
        }
    }

    private static string SettingsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CustomWidgets",
        "system-widget.json");

    private static SystemMetricSelection Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
            {
                return SystemMetricSelection.All;
            }

            PreferencesFile? file = JsonSerializer.Deserialize<PreferencesFile>(
                File.ReadAllText(SettingsPath));

            return file is null
                ? SystemMetricSelection.All
                : new SystemMetricSelection(
                    file.ShowCpu,
                    file.ShowRam,
                    file.ShowGpu,
                    file.ShowTemperature,
                    file.ShowBattery);
        }
        catch (Exception ex)
        {
            Log.Warn($"System widget settings could not be loaded: {ex.GetType().Name}: {ex.Message}");
            return SystemMetricSelection.All;
        }
    }

    /// <summary>Writes the small settings file atomically beside the logs.</summary>
    private static void Save(SystemMetricSelection selection)
    {
        try
        {
            string? directory = Path.GetDirectoryName(SettingsPath);
            if (string.IsNullOrEmpty(directory))
            {
                return;
            }

            Directory.CreateDirectory(directory);
            string tempPath = SettingsPath + ".tmp";
            File.WriteAllText(
                tempPath,
                JsonSerializer.Serialize(
                    new PreferencesFile
                    {
                        ShowCpu = selection.Cpu,
                        ShowRam = selection.Ram,
                        ShowGpu = selection.Gpu,
                        ShowTemperature = selection.Temperature,
                        ShowBattery = selection.Battery
                    },
                    new JsonSerializerOptions { WriteIndented = true }));
            File.Move(tempPath, SettingsPath, overwrite: true);

            Log.Info(
                $"System widget values updated: cpu={selection.Cpu}, ram={selection.Ram}, " +
                $"gpu={selection.Gpu}, temperature={selection.Temperature}, " +
                $"battery={selection.Battery}.");
        }
        catch (Exception ex)
        {
            Log.Warn($"System widget settings could not be saved: {ex.GetType().Name}: {ex.Message}");
        }
    }

    private sealed class PreferencesFile
    {
        public bool ShowCpu { get; set; } = true;

        public bool ShowRam { get; set; } = true;

        public bool ShowGpu { get; set; } = true;

        public bool ShowTemperature { get; set; } = true;

        public bool ShowBattery { get; set; } = true;
    }
}
