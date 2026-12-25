using System.IO;
using System.Text.Json;

namespace CustomWidgets.WidgetProvider.Desktop;

/// <summary>
/// Persists the desktop host position, the selected design theme, the optional
/// board/lock-screen transfer and the visible system metrics in local app data.
/// The position values are WPF device-independent pixels, so they survive
/// restarts and DPI changes. Missing metric switches fall back to visible and a
/// missing theme falls back to Graphite, which keeps settings files from older
/// versions valid.
/// </summary>
internal sealed class DesktopHostSettings
{
    public double Left { get; set; }

    public double Top { get; set; }

    /// <summary>Show the "Jetzt läuft" card on the desktop. Defaults to on.</summary>
    public bool ShowNowPlaying { get; set; } = true;

    /// <summary>Show the "System" card on the desktop. Defaults to on.</summary>
    public bool ShowSystem { get; set; } = true;

    public bool ShowCpu { get; set; } = true;

    public bool ShowRam { get; set; } = true;

    public bool ShowGpu { get; set; } = true;

    public bool ShowBattery { get; set; } = true;

    public string Theme { get; set; } = WidgetThemes.DefaultKey;

    /// <summary>
    /// When true, the selected design is also published to the Windows-Board
    /// and lock-screen cards. False keeps their existing system-theme look.
    /// </summary>
    public bool BoardTheme { get; set; }

    private static string SettingsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CustomWidgets",
        "desktop-host.json");

    public static DesktopHostSettings? Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
            {
                return null;
            }

            DesktopHostSettings? settings = JsonSerializer.Deserialize<DesktopHostSettings>(
                File.ReadAllText(SettingsPath));

            if (settings is null ||
                !double.IsFinite(settings.Left) ||
                !double.IsFinite(settings.Top))
            {
                return null;
            }

            return settings;
        }
        catch (Exception ex)
        {
            Log.Warn($"Desktop settings could not be loaded: {ex.GetType().Name}: {ex.Message}");
            return null;
        }
    }

    public void Save()
    {
        if (!double.IsFinite(Left) || !double.IsFinite(Top))
        {
            return;
        }

        try
        {
            string? directory = Path.GetDirectoryName(SettingsPath);
            if (string.IsNullOrEmpty(directory))
            {
                return;
            }

            Directory.CreateDirectory(directory);

            // Replace through a temporary file so a failure mid-write cannot
            // leave a truncated settings file behind.
            string tempPath = SettingsPath + ".tmp";
            File.WriteAllText(
                tempPath,
                JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
            File.Move(tempPath, SettingsPath, overwrite: true);
            Log.Info(
                $"Desktop settings saved: {Left:0}, {Top:0}; " +
                $"nowPlaying={ShowNowPlaying}, system={ShowSystem}, " +
                $"cpu={ShowCpu}, ram={ShowRam}, gpu={ShowGpu}, " +
                $"battery={ShowBattery}, " +
                $"theme={Theme}, boardTheme={BoardTheme}.");
        }
        catch (Exception ex)
        {
            try
            {
                File.Delete(SettingsPath + ".tmp");
            }
            catch
            {
                // Best effort only; the original settings file is unchanged.
            }

            Log.Warn($"Desktop settings could not be saved: {ex.GetType().Name}: {ex.Message}");
        }
    }
}
