using System.IO;
using System.Text.Json;

namespace CustomWidgets.WidgetProvider.Services;

/// <summary>
/// Remembers which thermal zone reported which value since when. The widget
/// provider is started and stopped by the Widgets Board, so a placeholder zone
/// must survive a restart as well; otherwise every restart would show its fixed
/// number again for the whole detection window. The file is small, local and
/// keyed by the zone name and its value, so a different sensor or a changed
/// reading starts a fresh observation.
/// </summary>
internal sealed class ThermalZoneState
{
    private const double Tolerance = 0.05;

    private readonly object _gate = new();
    private readonly string _path;

    public ThermalZoneState(string? path = null) => _path = path ?? DefaultPath;

    private static string DefaultPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CustomWidgets",
        "thermal-zone.json");

    /// <summary>
    /// Reads the stored observation when it belongs to this zone and value.
    /// A missing, unreadable or foreign file simply starts a new observation.
    /// </summary>
    public bool TryRead(
        string zone,
        double celsius,
        out DateTime unchangedSinceUtc,
        out int samples)
    {
        unchangedSinceUtc = default;
        samples = 0;

        try
        {
            lock (_gate)
            {
                if (!File.Exists(_path))
                {
                    return false;
                }

                StateFile? file = JsonSerializer.Deserialize<StateFile>(
                    File.ReadAllText(_path));

                if (file?.Zone is null ||
                    !string.Equals(file.Zone, zone, StringComparison.Ordinal) ||
                    Math.Abs(file.Celsius - celsius) > Tolerance)
                {
                    return false;
                }

                unchangedSinceUtc = file.UnchangedSinceUtc.Kind == DateTimeKind.Utc
                    ? file.UnchangedSinceUtc
                    : file.UnchangedSinceUtc.ToUniversalTime();
                samples = Math.Max(file.Samples, 0);
                return true;
            }
        }
        catch (Exception ex)
        {
            Log.Warn($"Thermal zone state could not be read: {ex.GetType().Name}: {ex.Message}");
            return false;
        }
    }

    /// <summary>Writes the observation atomically; a failure only costs the restart.</summary>
    public void Write(string zone, double celsius, DateTime unchangedSinceUtc, int samples)
    {
        try
        {
            lock (_gate)
            {
                string? directory = Path.GetDirectoryName(_path);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string tempPath = _path + ".tmp";
                File.WriteAllText(
                    tempPath,
                    JsonSerializer.Serialize(
                        new StateFile
                        {
                            Zone = zone,
                            Celsius = celsius,
                            UnchangedSinceUtc = unchangedSinceUtc,
                            Samples = samples
                        },
                        new JsonSerializerOptions { WriteIndented = true }));
                File.Move(tempPath, _path, overwrite: true);
            }
        }
        catch (Exception ex)
        {
            Log.Warn($"Thermal zone state could not be saved: {ex.GetType().Name}: {ex.Message}");
        }
    }

    private sealed class StateFile
    {
        public string? Zone { get; set; }

        public double Celsius { get; set; }

        public DateTime UnchangedSinceUtc { get; set; }

        public int Samples { get; set; }
    }
}
