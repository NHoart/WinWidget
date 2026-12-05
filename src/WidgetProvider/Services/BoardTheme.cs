using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;

namespace CustomWidgets.WidgetProvider.Services;

/// <summary>
/// Optional board and lock-screen theme published by the desktop host. The
/// desktop host owns the palette and writes the resolved background image and
/// text tone here; the widget provider only reads the file and applies it to
/// the Adaptive Card JSON. Without this file the cards keep their existing
/// host-theme colors.
/// </summary>
internal sealed class BoardTheme
{
    public bool Enabled { get; set; }

    public string Key { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string BackgroundImage { get; set; } = string.Empty;

    /// <summary>Either "light" or "dark", matching the card background.</summary>
    public string TextColor { get; set; } = string.Empty;

    /// <summary>Ring accent as #AARRGGBB; optional for files from older hosts.</summary>
    public string Accent { get; set; } = string.Empty;

    /// <summary>Ring track as #AARRGGBB; optional for files from older hosts.</summary>
    public string Track { get; set; } = string.Empty;

    private const string PngDataUriPrefix = "data:image/png;base64,";

    internal static string SettingsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CustomWidgets",
        "board-theme.json");

    internal static BoardTheme? Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
            {
                return null;
            }

            BoardTheme? theme = JsonSerializer.Deserialize<BoardTheme>(
                ReadWithRetry(SettingsPath));

            if (theme is null ||
                !theme.Enabled ||
                !IsValidPngDataUri(theme.BackgroundImage) ||
                theme.TextColor is not ("light" or "dark"))
            {
                return null;
            }

            return theme;
        }
        catch (Exception ex)
        {
            Log.Warn($"Board theme could not be loaded: {ex.GetType().Name}: {ex.Message}");
            return null;
        }
    }

    internal static bool Save(BoardTheme theme)
    {
        try
        {
            string? directory = Path.GetDirectoryName(SettingsPath);
            if (string.IsNullOrEmpty(directory))
            {
                return false;
            }

            Directory.CreateDirectory(directory);
            string tempPath = SettingsPath + ".tmp";
            string json = JsonSerializer.Serialize(theme, new JsonSerializerOptions
            {
                WriteIndented = false
            });

            // The provider may be reading the previous file at the same time.
            // Retry the short atomic replace instead of silently losing a theme.
            for (int attempt = 0; ; attempt++)
            {
                try
                {
                    File.WriteAllText(tempPath, json);
                    File.Move(tempPath, SettingsPath, overwrite: true);
                    Log.Info($"Board theme published: {theme.Key} ({theme.Name}).");
                    return true;
                }
                catch (Exception ex) when (
                    attempt < 3 &&
                    (ex is IOException or UnauthorizedAccessException))
                {
                    Thread.Sleep(25);
                }
            }
        }
        catch (Exception ex)
        {
            Log.Warn($"Board theme could not be saved: {ex.GetType().Name}: {ex.Message}");
            return false;
        }
    }

    internal static bool Clear()
    {
        try
        {
            if (!File.Exists(SettingsPath))
            {
                return true;
            }

            for (int attempt = 0; ; attempt++)
            {
                try
                {
                    File.Delete(SettingsPath);
                    Log.Info("Board theme removed; the board and lock screen use the system design.");
                    return true;
                }
                catch (Exception ex) when (
                    attempt < 3 &&
                    (ex is IOException or UnauthorizedAccessException))
                {
                    Thread.Sleep(25);
                }
            }
        }
        catch (Exception ex)
        {
            Log.Warn($"Board theme could not be removed: {ex.GetType().Name}: {ex.Message}");
            return false;
        }
    }

    private static string ReadWithRetry(string path)
    {
        for (int attempt = 0; attempt < 4; attempt++)
        {
            try
            {
                return File.ReadAllText(path);
            }
            catch (Exception ex) when (
                attempt < 3 &&
                (ex is IOException or UnauthorizedAccessException))
            {
                Thread.Sleep(25);
            }
        }

        return File.ReadAllText(path);
    }

    private static bool IsValidPngDataUri(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) ||
            !value.StartsWith(PngDataUriPrefix, StringComparison.Ordinal))
        {
            return false;
        }

        try
        {
            byte[] bytes = Convert.FromBase64String(value[PngDataUriPrefix.Length..]);
            return bytes.Length >= 8 &&
                bytes[0] == 0x89 &&
                bytes[1] == 0x50 &&
                bytes[2] == 0x4E &&
                bytes[3] == 0x47 &&
                bytes[4] == 0x0D &&
                bytes[5] == 0x0A &&
                bytes[6] == 0x1A &&
                bytes[7] == 0x0A;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    /// <summary>
    /// Applies an optional board theme to an already serialized Adaptive Card.
    /// With no theme the template is returned byte for byte, preserving the
    /// existing host-theme behavior.
    /// </summary>
    internal static string Apply(string template, BoardTheme? theme)
    {
        if (theme is null)
        {
            return template;
        }

        try
        {
            if (JsonNode.Parse(template) is not JsonObject card)
            {
                return template;
            }

            card["backgroundImage"] = new JsonObject
            {
                ["url"] = theme.BackgroundImage,
                ["fillMode"] = "cover",
                ["verticalAlignment"] = "top",
                ["horizontalAlignment"] = "center"
            };
            ApplyTextColor(card, theme.TextColor);

            return card.ToJsonString(new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
        }
        catch (Exception ex)
        {
            Log.Warn($"Board theme could not be applied: {ex.GetType().Name}: {ex.Message}");
            return template;
        }
    }

    private static void ApplyTextColor(JsonNode? node, string color)
    {
        switch (node)
        {
            case JsonObject obj:
                if (obj["type"] is JsonValue typeValue &&
                    typeValue.TryGetValue<string>(out string? type) &&
                    string.Equals(type, "TextBlock", StringComparison.Ordinal))
                {
                    obj["color"] = color;
                }

                foreach (KeyValuePair<string, JsonNode?> property in obj)
                {
                    ApplyTextColor(property.Value, color);
                }

                break;

            case JsonArray array:
                foreach (JsonNode? child in array)
                {
                    ApplyTextColor(child, color);
                }

                break;
        }
    }
}
