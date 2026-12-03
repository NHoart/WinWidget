using System.IO;
using System.Text.Json;

namespace CustomWidgets.WidgetProvider.Services;

/// <summary>
/// Persists when the last update check ran. A successful check is repeated
/// after 24 hours; after a failed one the next attempt follows four hours
/// later. The timestamp survives restarts, so a restart does not check again.
/// </summary>
internal sealed class UpdateScheduleStore
{
    private static readonly TimeSpan DailyInterval = TimeSpan.FromHours(24);
    private static readonly TimeSpan RetryInterval = TimeSpan.FromHours(4);

    private readonly string _statePath;
    private DateTimeOffset? _lastCheckUtc;
    private bool _lastCheckSucceeded;

    public UpdateScheduleStore(string? statePath = null)
    {
        _statePath = statePath ?? DefaultStatePath;
        Load();
    }

    public bool IsCheckDue(DateTimeOffset now)
    {
        if (_lastCheckUtc is not DateTimeOffset lastCheck)
        {
            return true;
        }

        TimeSpan interval = _lastCheckSucceeded ? DailyInterval : RetryInterval;
        return now - lastCheck >= interval;
    }

    public void Record(DateTimeOffset now, bool succeeded)
    {
        _lastCheckUtc = now;
        _lastCheckSucceeded = succeeded;
        Save();
    }

    private static string DefaultStatePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CustomWidgets",
        "update-state.json");

    private void Load()
    {
        try
        {
            if (!File.Exists(_statePath))
            {
                return;
            }

            UpdateScheduleState? state = JsonSerializer.Deserialize<UpdateScheduleState>(
                File.ReadAllText(_statePath));

            if (state is null)
            {
                return;
            }

            _lastCheckUtc = state.LastCheckUtc;
            _lastCheckSucceeded = state.LastCheckSucceeded;
        }
        catch (Exception ex)
        {
            Log.Warn(
                $"Update schedule could not be loaded: {ex.GetType().Name}: {ex.Message}");
        }
    }

    private void Save()
    {
        try
        {
            string? directory = Path.GetDirectoryName(_statePath);
            if (string.IsNullOrEmpty(directory))
            {
                return;
            }

            Directory.CreateDirectory(directory);

            // Replace through a temporary file so a failure mid-write cannot
            // leave a truncated state file behind.
            string tempPath = _statePath + ".tmp";
            File.WriteAllText(
                tempPath,
                JsonSerializer.Serialize(
                    new UpdateScheduleState
                    {
                        LastCheckUtc = _lastCheckUtc,
                        LastCheckSucceeded = _lastCheckSucceeded
                    },
                    new JsonSerializerOptions { WriteIndented = true }));
            File.Move(tempPath, _statePath, overwrite: true);
        }
        catch (Exception ex)
        {
            Log.Warn(
                $"Update schedule could not be saved: {ex.GetType().Name}: {ex.Message}");
        }
    }

    private sealed class UpdateScheduleState
    {
        public DateTimeOffset? LastCheckUtc { get; set; }

        public bool LastCheckSucceeded { get; set; }
    }
}
