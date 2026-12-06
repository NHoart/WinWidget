using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using Windows.ApplicationModel;

namespace CustomWidgets.WidgetProvider.Services;

/// <summary>
/// The installed package identity an update has to match. It is passed in
/// instead of reading <see cref="Package.Current"/> directly so the update
/// logic can be tested without a packaged identity.
/// </summary>
internal sealed record UpdateContext(
    Version CurrentVersion,
    string PackageName,
    string Publisher,
    string AppUserModelId)
{
    public string DisplayVersion => UpdateVersions.Format(CurrentVersion);
}

internal sealed record UpdateOffer(Version Version, Uri DownloadUri, string AssetName)
{
    public string DisplayVersion => UpdateVersions.Format(Version);
}

internal sealed class UpdateCheckResult
{
    public static UpdateCheckResult None { get; } = new();

    /// <summary>
    /// The check succeeded, but the repository has no published release yet
    /// (HTTP 404). That is not the same as being on the newest version.
    /// </summary>
    public static UpdateCheckResult NoRelease { get; } = new() { ReleaseMissing = true };

    public UpdateOffer? Offer { get; private init; }

    public string? Error { get; private init; }

    public bool ReleaseMissing { get; private init; }

    public bool Succeeded => Error is null;

    public static UpdateCheckResult Found(UpdateOffer offer) => new() { Offer = offer };

    public static UpdateCheckResult Failed(string error) => new() { Error = error };
}

internal sealed class UpdateException : Exception
{
    public UpdateException(string message)
        : base(message)
    {
    }

    public UpdateException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

internal static class UpdateVersions
{
    /// <summary>
    /// Parses a release tag or manifest version such as <c>v1.3.0</c> or
    /// <c>1.3.0.0</c>. Prerelease suffixes are rejected: the app only installs
    /// stable releases.
    /// </summary>
    public static bool TryParse(string? text, out Version version)
    {
        version = new Version(0, 0, 0, 0);
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        string value = text.Trim();
        if (value.StartsWith('v') || value.StartsWith('V'))
        {
            value = value[1..];
        }

        if (value.Contains('-') || value.Contains('+'))
        {
            return false;
        }

        string[] parts = value.Split('.');
        if (parts.Length is < 1 or > 4)
        {
            return false;
        }

        var numbers = new int[4];
        for (int index = 0; index < parts.Length; index++)
        {
            if (!int.TryParse(
                    parts[index],
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out numbers[index]))
            {
                return false;
            }
        }

        version = new Version(numbers[0], numbers[1], numbers[2], numbers[3]);
        return true;
    }

    public static string Format(Version version) =>
        version.Revision <= 0
            ? $"{version.Major}.{version.Minor}.{version.Build}"
            : $"{version.Major}.{version.Minor}.{version.Build}.{version.Revision}";
}

#if STORE_BUILD
/// <summary>
/// Store builds never check for updates or install packages themselves: the
/// Store updates the app. This stub keeps the updates UI code compiling while
/// the endpoint, download and installer code are compiled out.
/// </summary>
internal sealed class UpdateService : IDisposable
{
    private UpdateService(UpdateContext context) => Context = context;

    public UpdateContext Context { get; }

    public static bool TryCreateForCurrentPackage(
        [NotNullWhen(true)] out UpdateService? service,
        out string reason)
    {
        service = null;
        reason = "Store builds do not check for updates; the Store updates the app.";
        return false;
    }

    public Task<UpdateCheckResult> CheckAsync(CancellationToken cancellationToken) =>
        Task.FromResult(UpdateCheckResult.Failed("Store builds do not check for updates."));

    public Task<string> DownloadAsync(
        UpdateOffer offer,
        IProgress<double?>? progress,
        CancellationToken cancellationToken) =>
        Task.FromException<string>(new UpdateException("Store builds do not download updates."));

    public void StartInstaller(string packagePath) =>
        throw new UpdateException("Store builds do not install updates.");

    public void Dispose()
    {
    }
}
#else
/// <summary>
/// Checks the GitHub releases of WinWidget for a newer package, downloads the
/// MSIX, verifies that it belongs to this app, and hands the installation to a
/// small PowerShell script that waits for the desktop host to exit.
/// </summary>
internal sealed class UpdateService : IDisposable
{
    private const string DefaultSourceUrl =
        "https://api.github.com/repos/NHoart/WinWidget/releases/latest";

    // Test hook: points the check at a local feed with the same JSON shape as
    // the GitHub API. Only HTTPS or loopback addresses are accepted.
    private const string SourceOverrideVariable = "CUSTOMWIDGETS_UPDATE_SOURCE";

    private const string UserAgent =
        "CustomWidgets-UpdateCheck/1.0 (+https://github.com/NHoart/WinWidget)";

    private static readonly TimeSpan ApiTimeout = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan DownloadTimeout = TimeSpan.FromMinutes(20);

    private readonly HttpClient _http;
    private readonly Uri _sourceUri;
    private readonly string _updatesDirectory;

    public UpdateService(
        UpdateContext context,
        Uri? sourceUri = null,
        string? updatesDirectory = null)
    {
        Context = context;
        _sourceUri = sourceUri ?? ResolveSourceUri();
        _updatesDirectory = updatesDirectory ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CustomWidgets",
            "updates");

        _http = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
        _http.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
        _http.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        _http.DefaultRequestHeaders.Add("X-GitHub-Api-Version", "2022-11-28");
    }

    public UpdateContext Context { get; }

    public string InstallResultPath => Path.Combine(_updatesDirectory, "install-result.txt");

    /// <summary>
    /// Creates the updater for the running package. Store installations are
    /// excluded: the Store updates them, and a Store-signed package cannot
    /// install an update signed with the development certificate, because the
    /// Store re-signs the package with its own publisher identity.
    /// </summary>
    public static bool TryCreateForCurrentPackage(
        [NotNullWhen(true)] out UpdateService? service,
        out string reason)
    {
        service = null;

        try
        {
            Package package = Package.Current;
            if (package.SignatureKind == PackageSignatureKind.Store)
            {
                reason = "The package was installed by the Microsoft Store; the Store handles updates.";
                return false;
            }

            var version = new Version(
                package.Id.Version.Major,
                package.Id.Version.Minor,
                package.Id.Version.Build,
                package.Id.Version.Revision);

            service = new UpdateService(new UpdateContext(
                version,
                package.Id.Name,
                package.Id.Publisher,
                $"{package.Id.FamilyName}!WidgetProvider"));
            reason = string.Empty;
            return true;
        }
        catch (Exception ex)
        {
            reason = $"No packaged identity ({ex.GetType().Name}: {ex.Message}).";
            return false;
        }
    }

    public async Task<UpdateCheckResult> CheckAsync(CancellationToken cancellationToken)
    {
        if (!IsAllowedUri(_sourceUri))
        {
            return UpdateCheckResult.Failed("Die Update-Quelle ist keine HTTPS-Adresse.");
        }

        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(ApiTimeout);

            using HttpResponseMessage response = await _http.GetAsync(
                _sourceUri,
                HttpCompletionOption.ResponseHeadersRead,
                timeout.Token);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                // The repository exists but no release has been published yet.
                Log.Info("Update check: no published release found.");
                return UpdateCheckResult.NoRelease;
            }

            if (!response.IsSuccessStatusCode)
            {
                return UpdateCheckResult.Failed(
                    $"Die Update-Prüfung wurde mit HTTP {(int)response.StatusCode} beantwortet.");
            }

            await using Stream stream = await response.Content.ReadAsStreamAsync(timeout.Token);
            using JsonDocument document = await JsonDocument.ParseAsync(
                stream,
                cancellationToken: timeout.Token);

            JsonElement root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("tag_name", out JsonElement tagElement))
            {
                return UpdateCheckResult.Failed("Die Release-Antwort enthält kein Tag.");
            }

            string? tag = tagElement.GetString();
            if (!UpdateVersions.TryParse(tag, out Version releaseVersion))
            {
                return UpdateCheckResult.Failed(
                    $"Das Release-Tag '{tag}' ist keine stabile Versionsnummer.");
            }

            if (releaseVersion <= Context.CurrentVersion)
            {
                Log.Info(
                    $"Update check: release {UpdateVersions.Format(releaseVersion)} is not newer " +
                    $"than the installed {Context.DisplayVersion}.");
                return UpdateCheckResult.None;
            }

            if (!root.TryGetProperty("assets", out JsonElement assets) ||
                assets.ValueKind != JsonValueKind.Array)
            {
                return UpdateCheckResult.Failed("Das Release enthält keine Dateien.");
            }

            var candidates = new List<(string Name, Uri Uri)>();
            foreach (JsonElement asset in assets.EnumerateArray())
            {
                if (asset.ValueKind != JsonValueKind.Object ||
                    !asset.TryGetProperty("name", out JsonElement nameElement) ||
                    nameElement.GetString() is not string assetName ||
                    !assetName.EndsWith(".msix", StringComparison.OrdinalIgnoreCase) ||
                    !asset.TryGetProperty("browser_download_url", out JsonElement urlElement) ||
                    urlElement.GetString() is not string url ||
                    !Uri.TryCreate(url, UriKind.Absolute, out Uri? downloadUri) ||
                    !IsAllowedUri(downloadUri))
                {
                    continue;
                }

                candidates.Add((assetName, downloadUri));
            }

            if (candidates.Count == 0)
            {
                return UpdateCheckResult.Failed(
                    $"Das Release {UpdateVersions.Format(releaseVersion)} enthält kein MSIX-Paket.");
            }

            if (candidates.Count > 1)
            {
                return UpdateCheckResult.Failed(
                    $"Das Release {UpdateVersions.Format(releaseVersion)} enthält mehrere " +
                    "MSIX-Pakete; erwartet wird genau eines.");
            }

            (string selectedName, Uri selectedUri) = candidates[0];
            Log.Info(
                $"Update available: {UpdateVersions.Format(releaseVersion)} " +
                $"({selectedName}).");
            return UpdateCheckResult.Found(
                new UpdateOffer(releaseVersion, selectedUri, selectedName));
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return UpdateCheckResult.Failed("Die Update-Prüfung hat zu lange gedauert.");
        }
        catch (OperationCanceledException)
        {
            // Closing the app cancels the request; the caller must not record
            // this as a failed check.
            throw;
        }
        catch (HttpRequestException ex)
        {
            return UpdateCheckResult.Failed($"Die Update-Quelle ist nicht erreichbar: {ex.Message}");
        }
        catch (JsonException ex)
        {
            return UpdateCheckResult.Failed($"Die Release-Antwort ist ungültig: {ex.Message}");
        }
        catch (Exception ex)
        {
            Log.Error("Update check failed unexpectedly.", ex);
            return UpdateCheckResult.Failed("Die Update-Prüfung ist fehlgeschlagen.");
        }
    }

    /// <summary>
    /// Downloads the offer to local app data and verifies that the package is a
    /// valid MSIX for this app and the expected version. Windows validates the
    /// package signature during deployment.
    /// </summary>
    public async Task<string> DownloadAsync(
        UpdateOffer offer,
        IProgress<double?>? progress,
        CancellationToken cancellationToken)
    {
        if (!IsAllowedUri(offer.DownloadUri))
        {
            throw new UpdateException("Die Download-Adresse ist keine HTTPS-Adresse.");
        }

        Directory.CreateDirectory(_updatesDirectory);
        string targetPath = Path.Combine(
            _updatesDirectory,
            $"CustomWidgets-{offer.DisplayVersion}.msix");
        string temporaryPath = targetPath + ".download";

        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(DownloadTimeout);

            using HttpResponseMessage response = await _http.GetAsync(
                offer.DownloadUri,
                HttpCompletionOption.ResponseHeadersRead,
                timeout.Token);

            if (!response.IsSuccessStatusCode)
            {
                throw new UpdateException(
                    $"Das Update konnte nicht geladen werden (HTTP {(int)response.StatusCode}).");
            }

            long? totalBytes = response.Content.Headers.ContentLength;
            progress?.Report(0);

            await using Stream source = await response.Content.ReadAsStreamAsync(timeout.Token);
            await using (var target = new FileStream(
                temporaryPath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                81920,
                FileOptions.Asynchronous))
            {
                var buffer = new byte[81920];
                long receivedBytes = 0;
                int read;
                while ((read = await source.ReadAsync(buffer, timeout.Token)) > 0)
                {
                    await target.WriteAsync(buffer.AsMemory(0, read), timeout.Token);
                    receivedBytes += read;
                    progress?.Report(
                        totalBytes is > 0
                            ? (double)receivedBytes / totalBytes.Value
                            : null);
                }
            }

            UpdatePackageInspector.Validate(temporaryPath, offer.Version, Context);
            File.Move(temporaryPath, targetPath, overwrite: true);
            progress?.Report(1);
            DeleteStalePackages(targetPath);
            Log.Info($"Update package ready: {targetPath}.");
            return targetPath;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new UpdateException("Der Download hat zu lange gedauert.");
        }
        catch (HttpRequestException ex)
        {
            throw new UpdateException(
                $"Das Update konnte nicht geladen werden: {ex.Message}",
                ex);
        }
        catch (IOException ex)
        {
            throw new UpdateException(
                $"Das Update konnte nicht gespeichert werden: {ex.Message}",
                ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new UpdateException(
                $"Das Update konnte nicht gespeichert werden: {ex.Message}",
                ex);
        }
        finally
        {
            TryDeleteFile(temporaryPath);
        }
    }

    /// <summary>
    /// Starts a detached PowerShell script that waits for this process to exit,
    /// installs the downloaded MSIX, and starts the new desktop host again.
    /// </summary>
    public void StartInstaller(string packagePath)
    {
        Directory.CreateDirectory(_updatesDirectory);
        string scriptPath = Path.Combine(_updatesDirectory, "install-update.ps1");
        string logPath = Path.Combine(_updatesDirectory, "install.log");
        TryDeleteFile(InstallResultPath);
        string script = BuildInstallerScript(
            packagePath,
            logPath,
            InstallResultPath,
            Environment.ProcessId,
            Context.AppUserModelId);

        File.WriteAllText(scriptPath, script, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

        string powershell = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.System),
            "WindowsPowerShell",
            "v1.0",
            "powershell.exe");

        if (!File.Exists(powershell))
        {
            throw new UpdateException("Windows PowerShell wurde nicht gefunden.");
        }

        var startInfo = new ProcessStartInfo
        {
            FileName = powershell,
            UseShellExecute = false,
            CreateNoWindow = true,
            WindowStyle = ProcessWindowStyle.Hidden,
            WorkingDirectory = _updatesDirectory
        };
        startInfo.ArgumentList.Add("-NoProfile");
        startInfo.ArgumentList.Add("-NonInteractive");
        startInfo.ArgumentList.Add("-ExecutionPolicy");
        startInfo.ArgumentList.Add("Bypass");
        startInfo.ArgumentList.Add("-File");
        startInfo.ArgumentList.Add(scriptPath);

        try
        {
            using Process? process = Process.Start(startInfo);
            if (process is null)
            {
                throw new UpdateException("Der Installer konnte nicht gestartet werden.");
            }
        }
        catch (Exception ex) when (ex is not UpdateException)
        {
            throw new UpdateException(
                $"Der Installer konnte nicht gestartet werden: {ex.Message}",
                ex);
        }

        Log.Info($"Update installer started for '{Path.GetFileName(packagePath)}'.");
    }

    internal static string BuildInstallerScript(
        string packagePath,
        string logPath,
        string resultPath,
        int processId,
        string appUserModelId)
    {
        string escapedPackage = EscapeSingleQuotes(packagePath);
        string escapedLog = EscapeSingleQuotes(logPath);
        string escapedResult = EscapeSingleQuotes(resultPath);
        string escapedApp = EscapeSingleQuotes(appUserModelId);
        string escapedProcessId = processId.ToString(CultureInfo.InvariantCulture);

        return $$"""
            $ErrorActionPreference = 'Stop'
            $msix = '{{escapedPackage}}'
            $log = '{{escapedLog}}'
            $result = '{{escapedResult}}'
            $app = '{{escapedApp}}'
            $processId = {{escapedProcessId}}

            function Write-UpdateLog([string] $message) {
                $line = (Get-Date).ToString('yyyy-MM-dd HH:mm:ss') + ' ' + $message
                Add-Content -LiteralPath $log -Value $line -Encoding UTF8
            }

            try {
                Write-UpdateLog "Waiting for process $processId to exit."
                $deadline = (Get-Date).AddSeconds(30)
                while ((Get-Process -Id $processId -ErrorAction SilentlyContinue) -and ((Get-Date) -lt $deadline)) {
                    Start-Sleep -Milliseconds 250
                }

                Write-UpdateLog "Installing $msix."
                Remove-Item -LiteralPath $result -Force -ErrorAction SilentlyContinue
                Add-AppxPackage -Path $msix -ForceUpdateFromAnyVersion -ForceApplicationShutdown
                Write-UpdateLog 'The update was installed.'
                try {
                    Set-Content -LiteralPath $result -Value 'ok' -Encoding UTF8
                }
                catch {
                    Write-UpdateLog ('Could not write the install result: ' + $_.Exception.Message)
                }

                Start-Sleep -Seconds 2
                Remove-Item -LiteralPath $msix -Force -ErrorAction SilentlyContinue
                Write-UpdateLog 'The downloaded package was removed.'
            }
            catch {
                $message = $_.Exception.Message
                Write-UpdateLog ('Update failed: ' + $message)
                try {
                    Set-Content -LiteralPath $result -Value ('failed ' + $message) -Encoding UTF8
                }
                catch {
                    Write-UpdateLog ('Could not write the install result: ' + $_.Exception.Message)
                }
            }
            finally {
                try {
                    Start-Process explorer.exe -ArgumentList ('shell:AppsFolder\' + $app)
                    Write-UpdateLog 'The desktop host relaunch was requested.'
                }
                catch {
                    Write-UpdateLog ('Relaunch failed: ' + $_.Exception.Message)
                }
            }
            """;
    }

    /// <summary>
    /// Reads the result the installer writes after the app has exited. The
    /// marker is removed by <see cref="ClearInstallResult"/> only after the
    /// message has been shown, so a crash while starting does not lose it.
    /// </summary>
    public string? ReadInstallFailure()
    {
        try
        {
            if (!File.Exists(InstallResultPath))
            {
                return null;
            }

            string text = File.ReadAllText(InstallResultPath, Encoding.UTF8).Trim();

            const string prefix = "failed";
            if (!text.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            string message = text[prefix.Length..].TrimStart(' ', '\t', ':');
            return message.Length == 0
                ? "Das Update konnte nicht installiert werden."
                : message;
        }
        catch (Exception ex)
        {
            Log.Warn(
                $"Update install result could not be read: {ex.GetType().Name}: {ex.Message}");
            return null;
        }
    }

    public void ClearInstallResult() => TryDeleteFile(InstallResultPath);

    public void Dispose() => _http.Dispose();

    private static Uri ResolveSourceUri()
    {
        string? configured = Environment.GetEnvironmentVariable(SourceOverrideVariable);
        if (!string.IsNullOrWhiteSpace(configured) &&
            Uri.TryCreate(configured, UriKind.Absolute, out Uri? uri) &&
            IsAllowedUri(uri))
        {
            Log.Info("Update check uses the configured source.");
            return uri;
        }

        if (!string.IsNullOrWhiteSpace(configured))
        {
            Log.Warn(
                $"Ignoring {SourceOverrideVariable}: only HTTPS or loopback addresses are allowed.");
        }

        return new Uri(DefaultSourceUrl);
    }

    private static bool IsAllowedUri(Uri uri) =>
        uri.Scheme == Uri.UriSchemeHttps ||
        (uri.Scheme == Uri.UriSchemeHttp && uri.IsLoopback);

    private static string EscapeSingleQuotes(string value) => value.Replace("'", "''");

    private void DeleteStalePackages(string keepPath)
    {
        try
        {
            foreach (string path in Directory.EnumerateFiles(_updatesDirectory, "*.msix"))
            {
                if (!string.Equals(path, keepPath, StringComparison.OrdinalIgnoreCase))
                {
                    TryDeleteFile(path);
                }
            }
        }
        catch (Exception ex)
        {
            Log.Warn($"Old update packages could not be removed: {ex.GetType().Name}: {ex.Message}");
        }
    }

    private static void TryDeleteFile(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch
        {
            // Cleanup is best effort only.
        }
    }
}

/// <summary>
/// Reads the AppxManifest.xml of a downloaded MSIX and checks that it carries
/// the identity and version of this app. This rejects a wrong or tampered
/// package before the deployment API sees it.
/// </summary>
internal static class UpdatePackageInspector
{
    public static void Validate(string packagePath, Version expectedVersion, UpdateContext context)
    {
        try
        {
            using ZipArchive archive = ZipFile.OpenRead(packagePath);
            ZipArchiveEntry? manifestEntry = archive.Entries.FirstOrDefault(entry =>
                string.Equals(entry.FullName, "AppxManifest.xml", StringComparison.OrdinalIgnoreCase));

            if (manifestEntry is null)
            {
                throw new UpdateException("Das geladene Paket enthält kein AppxManifest.xml.");
            }

            using Stream stream = manifestEntry.Open();
            XDocument document = XDocument.Load(stream);
            XElement? identity = document.Root?
                .Elements()
                .FirstOrDefault(element => element.Name.LocalName == "Identity");

            if (identity is null)
            {
                throw new UpdateException("Das geladene Paket enthält keine Paketidentität.");
            }

            string name = identity.Attribute("Name")?.Value.Trim() ?? string.Empty;
            string publisher = identity.Attribute("Publisher")?.Value.Trim() ?? string.Empty;
            string versionText = identity.Attribute("Version")?.Value.Trim() ?? string.Empty;
            string architecture =
                identity.Attribute("ProcessorArchitecture")?.Value.Trim() ?? string.Empty;

            if (!string.Equals(name, context.PackageName, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(publisher, context.Publisher, StringComparison.OrdinalIgnoreCase))
            {
                throw new UpdateException("Das geladene Paket gehört nicht zu dieser App.");
            }

            if (architecture.Length > 0 &&
                !string.Equals(architecture, "x64", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(architecture, "neutral", StringComparison.OrdinalIgnoreCase))
            {
                throw new UpdateException(
                    $"Das geladene Paket ist für {architecture} gebaut, nicht für x64.");
            }

            if (!UpdateVersions.TryParse(versionText, out Version version) ||
                version != expectedVersion)
            {
                throw new UpdateException(
                    $"Das geladene Paket hat die Version {versionText} statt " +
                    $"{UpdateVersions.Format(expectedVersion)}.");
            }
        }
        catch (UpdateException)
        {
            throw;
        }
        catch (InvalidDataException ex)
        {
            throw new UpdateException("Die geladene Datei ist kein gültiges MSIX-Paket.", ex);
        }
        catch (XmlException ex)
        {
            throw new UpdateException("Das Paketmanifest ist ungültig.", ex);
        }
        catch (IOException ex)
        {
            throw new UpdateException("Das geladene Paket konnte nicht geprüft werden.", ex);
        }
    }
}
#endif
