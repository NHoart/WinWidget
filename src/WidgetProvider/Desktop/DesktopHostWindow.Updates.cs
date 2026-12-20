using System.Windows;
using System.Windows.Automation;
using System.Windows.Threading;
using CustomWidgets.WidgetProvider.Services;

namespace CustomWidgets.WidgetProvider.Desktop;

/// <summary>
/// The self-updater of the sideloaded build: a daily check against the GitHub
/// releases, the manual check in the settings, an in-app offer and the
/// installation of the downloaded MSIX. Store installations never get here
/// because <see cref="UpdateService"/> disables itself for them.
/// </summary>
#if STORE_BUILD
public partial class DesktopHostWindow
{
    private void InitializeUpdates()
    {
    }

    private void OnSettingsVisibilityChanged(bool open)
    {
    }

    private void DisposeUpdates()
    {
    }

    private void AfterBaseLayoutReset()
    {
    }
}
#else

public partial class DesktopHostWindow
{
    private const string UpdateStatusDefault = "Automatische Prüfung täglich.";
    private const string UpdateStatusCurrent = "Sie verwenden die neueste Version.";
    private const string UpdateStatusNoRelease = "Kein Release veröffentlicht.";
    private const string UpdateStatusFailed = "Update-Prüfung fehlgeschlagen.";
    private const string UpdateStatusUnavailable = "Updates nur in der installierten App verfügbar.";

    private double _baseWindowHeight = 300;
    private static readonly TimeSpan FirstCheckDelay = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan CheckTimerInterval = TimeSpan.FromMinutes(30);

    private readonly DispatcherTimer _updateTimer = new()
    {
        Interval = CheckTimerInterval
    };
    private readonly UpdateScheduleStore _updateSchedule = new();

    private CancellationTokenSource? _updateLifetime;
    private UpdateService? _updates;
    private UpdateOffer? _pendingUpdate;
    private bool _updatesInitialized;
    private bool _updateCheckInProgress;
    private bool _updateInstallInProgress;
    private bool _updateInstallerStarted;
    private bool _updateFailureVisible;
    private bool _settingsOpen;
    private bool _offerPostponed;
    private string _updateSettingsStatus = UpdateStatusDefault;
    private string? _updateSettingsHint;

    private void InitializeUpdates()
    {
        if (_updatesInitialized)
        {
            return;
        }

        _updatesInitialized = true;
        _baseWindowHeight = Height;

        _updateLifetime = new CancellationTokenSource();

        if (!UpdateService.TryCreateForCurrentPackage(out UpdateService? service, out string reason))
        {
            Log.Info($"Update checks are disabled: {reason}");
            _updateSettingsStatus = UpdateStatusUnavailable;
            SyncUpdateSettingsSection();
            return;
        }

        _updates = service;

        string? installFailure = _updates.ReadInstallFailure();
        if (installFailure is not null)
        {
            ShowUpdateFailure(installFailure);
        }

        // The marker has been consumed either way; a failure banner is now
        // visible and survives a due check without an offer.
        _updates.ClearInstallResult();

        _updateTimer.Tick += OnUpdateTimerTick;
        _updateTimer.Start();
        Log.Info(
            $"Update checks enabled for {service.Context.DisplayVersion} " +
            $"({service.Context.PackageName}).");

        SyncUpdateSettingsSection();
        _ = RunInitialUpdateCheckAsync();
    }

    private async Task RunInitialUpdateCheckAsync()
    {
        try
        {
            await Task.Delay(
                FirstCheckDelay,
                _updateLifetime?.Token ?? CancellationToken.None);
            await CheckForUpdatesIfDueAsync();
        }
        catch (OperationCanceledException)
        {
            // The window closed before the first check.
        }
        catch (Exception ex)
        {
            Log.Error("Initial update check failed.", ex);
        }
    }

    private void OnUpdateTimerTick(object? sender, EventArgs e) =>
        _ = CheckForUpdatesIfDueAsync();

    private async Task CheckForUpdatesIfDueAsync()
    {
        if (_updates is null || _updateCheckInProgress || _updateInstallInProgress)
        {
            return;
        }

        if (!_updateSchedule.IsCheckDue(DateTimeOffset.UtcNow))
        {
            return;
        }

        _updateCheckInProgress = true;
        _updateSettingsStatus = "Suche nach Updates …";
        _updateSettingsHint = null;
        SyncUpdateSettingsSection();
        try
        {
            CancellationToken token = _updateLifetime?.Token ?? CancellationToken.None;
            UpdateCheckResult result = await _updates.CheckAsync(token);
            _updateSchedule.Record(DateTimeOffset.UtcNow, result.Succeeded);

            if (!result.Succeeded)
            {
                Log.Warn($"Update check failed: {result.Error}");
                _updateSettingsStatus = UpdateStatusFailed;
                _updateSettingsHint = result.Error;
                return;
            }

            if (result.Offer is null)
            {
                if (_pendingUpdate is null && !_updateFailureVisible)
                {
                    _updateSettingsStatus = result.ReleaseMissing
                        ? UpdateStatusNoRelease
                        : UpdateStatusCurrent;
                    _updateSettingsHint = null;
                    SetUpdateBannerVisible(false);
                }

                return;
            }

            ShowUpdateOffer(result.Offer);
        }
        catch (OperationCanceledException)
        {
            // The window closed while the check was running.
        }
        catch (Exception ex)
        {
            _updateSchedule.Record(DateTimeOffset.UtcNow, succeeded: false);
            _updateSettingsStatus = UpdateStatusFailed;
            _updateSettingsHint = null;
            Log.Error("Update check failed unexpectedly.", ex);
        }
        finally
        {
            _updateCheckInProgress = false;
            SyncUpdateSettingsSection();
        }
    }

    /// <summary>
    /// The check behind the settings button (and behind the banner's retry
    /// button when no offer is pending). It ignores the daily schedule, but it
    /// records the timestamp so the automatic check does not run right after.
    /// </summary>
    private async Task CheckForUpdatesNowAsync(bool fromSettings)
    {
        if (_updates is null || _updateCheckInProgress || _updateInstallInProgress)
        {
            return;
        }

        _updateCheckInProgress = true;
        _updateSettingsStatus = "Suche nach Updates …";
        _updateSettingsHint = null;

        if (!fromSettings)
        {
            UpdateInstallButton.IsEnabled = false;
            UpdateLaterButton.IsEnabled = false;
            UpdateDetailText.Text = "Update wird gesucht …";
        }

        SyncUpdateSettingsSection();

        try
        {
            CancellationToken token = _updateLifetime?.Token ?? CancellationToken.None;
            UpdateCheckResult result = await _updates.CheckAsync(token);
            _updateSchedule.Record(DateTimeOffset.UtcNow, result.Succeeded);

            if (result.Offer is not null)
            {
                ShowUpdateOffer(result.Offer);
                return;
            }

            if (result.Succeeded)
            {
                _pendingUpdate = null;
                _updateFailureVisible = false;
                _updateSettingsStatus = result.ReleaseMissing
                    ? UpdateStatusNoRelease
                    : UpdateStatusCurrent;
                _updateSettingsHint = null;

                if (!fromSettings)
                {
                    // The retry button lives in the banner; it takes the result
                    // directly instead of the settings status.
                    ShowUpdateFailure(
                        result.ReleaseMissing
                            ? "Es ist noch kein Release veröffentlicht."
                            : "Für diese Version ist kein Update verfügbar.",
                        result.ReleaseMissing
                            ? "Kein Release veröffentlicht"
                            : "Kein Update verfügbar");
                }
                else
                {
                    SetUpdateBannerVisible(false);
                    Log.Info(result.ReleaseMissing
                        ? "Manual update check: no release published."
                        : "Manual update check: no newer release.");
                }

                return;
            }

            Log.Warn($"Update check failed: {result.Error}");

            // ShowUpdateFailure defers while the settings are open and reuses a
            // banner that is already visible, so a check that finishes after
            // "Fertig" cannot leave stale text behind.
            ShowUpdateFailure(
                "Die Update-Prüfung ist fehlgeschlagen.",
                "Update-Prüfung fehlgeschlagen",
                result.Error,
                UpdateStatusFailed);
        }
        catch (OperationCanceledException)
        {
            // The window closed while the check was running.
        }
        catch (Exception ex)
        {
            Log.Error("Update check failed unexpectedly.", ex);
            ShowUpdateFailure(
                "Die Update-Prüfung ist fehlgeschlagen.",
                "Update-Prüfung fehlgeschlagen",
                status: UpdateStatusFailed);
        }
        finally
        {
            _updateCheckInProgress = false;
            SyncUpdateSettingsSection();
        }
    }

    private async void OnSettingsUpdateCheckClick(object sender, RoutedEventArgs e)
    {
        if (_updates is null || _updateCheckInProgress || _updateInstallInProgress)
        {
            return;
        }

        if (_pendingUpdate is not null)
        {
            await InstallUpdateAsync();
            return;
        }

        await CheckForUpdatesNowAsync(fromSettings: true);
    }

    /// <summary>
    /// Called when the settings panel opens or closes. While it is open the
    /// overlay covers the banner, so the banner is collapsed: the panel keeps
    /// its height and a check that finds an update reports in the panel first.
    /// The banner follows when the panel closes again.
    /// </summary>
    private void OnSettingsVisibilityChanged(bool open)
    {
        _settingsOpen = open;

        if (open)
        {
            SetUpdateBannerVisible(false);
            SyncUpdateSettingsSection();
            return;
        }

        ShowUpdateBannerAfterSettings();
    }

    private void ShowUpdateBannerAfterSettings()
    {
        // Opening the settings collapsed the banner, so showing it always
        // includes the resize through SetUpdateBannerVisible.
        if (_updateFailureVisible || (_pendingUpdate is not null && !_offerPostponed))
        {
            SetUpdateBannerVisible(true);
        }
    }

    private void ShowUpdateOffer(UpdateOffer offer)
    {
        _pendingUpdate = offer;
        _offerPostponed = false;
        _updateSettingsStatus = $"Update {offer.DisplayVersion} verfügbar.";
        _updateSettingsHint = null;
        ApplyUpdateOfferTexts(offer);

        if (_settingsOpen)
        {
            // The settings panel is the visible surface; its own button offers
            // the installation. The banner appears after "Fertig".
            Log.Info($"Update offer {offer.DisplayVersion} shown in the settings panel.");
            SyncUpdateSettingsSection();
            return;
        }

        SetUpdateBannerVisible(true);
        ResizeForUpdateBanner();
        SyncUpdateSettingsSection();
        Log.Info($"Update offer shown: {offer.DisplayVersion}.");
    }

    private void ApplyUpdateOfferTexts(UpdateOffer offer)
    {
        UpdateTitleText.Text = $"Update {offer.DisplayVersion} verfügbar";
        UpdateDetailText.Text =
            $"Installiert ist {_updates?.Context.DisplayVersion ?? "–"}. " +
            "Nach der Installation startet die App neu.";
        UpdateInstallButton.Content = "Installieren";
        UpdateInstallButton.IsEnabled = true;
        UpdateLaterButton.Content = "Später";
        UpdateLaterButton.IsEnabled = true;
        UpdateLaterButton.Visibility = Visibility.Visible;
        _updateFailureVisible = false;
    }

    private void OnUpdateLaterClick(object sender, RoutedEventArgs e)
    {
        _updateFailureVisible = false;
        _offerPostponed = true;
        SetUpdateBannerVisible(false);
        Log.Info("Update offer postponed by the user.");
    }

    private async void OnUpdateInstallClick(object sender, RoutedEventArgs e) =>
        await InstallUpdateAsync();

    private async Task InstallUpdateAsync()
    {
        if (_updates is null || _updateInstallInProgress)
        {
            return;
        }

        if (_pendingUpdate is null)
        {
            // A previous installation failed before an offer existed again;
            // the retry button starts a fresh check.
            await CheckForUpdatesNowAsync(fromSettings: false);
            return;
        }

        UpdateOffer offer = _pendingUpdate;
        _updateInstallInProgress = true;
        _updateInstallerStarted = false;
        _offerPostponed = false;
        _updateSettingsStatus = $"Update {offer.DisplayVersion} wird geladen …";
        _updateSettingsHint = null;
        UpdateInstallButton.IsEnabled = false;
        UpdateLaterButton.IsEnabled = false;
        UpdateInstallButton.Content = "Wird geladen …";
        UpdateDetailText.Text = _updateSettingsStatus;
        SyncUpdateSettingsSection();

        try
        {
            var progress = new Progress<double?>(value =>
            {
                string text = value is double fraction
                    ? $"Update wird geladen … {(fraction * 100).ToString("0", German)} %"
                    : "Update wird geladen …";
                UpdateDetailText.Text = text;
                _updateSettingsStatus = text;
                SyncUpdateSettingsSection();
            });

            CancellationToken token = _updateLifetime?.Token ?? CancellationToken.None;
            string packagePath = await _updates.DownloadAsync(offer, progress, token);

            _updateSettingsStatus = "Update wird installiert. Die App startet gleich neu.";
            _updateInstallerStarted = true;
            UpdateDetailText.Text = _updateSettingsStatus;
            UpdateInstallButton.Content = "Wird installiert …";
            UpdateLaterButton.Visibility = Visibility.Collapsed;
            SyncUpdateSettingsSection();

            _updates.StartInstaller(packagePath);

            // Give the banner a moment to render, then let the installer take
            // over. It waits for this process to exit before deploying.
            await Task.Delay(800);
            Close();
        }
        catch (OperationCanceledException)
        {
            // The window closed while the update was downloading.
        }
        catch (UpdateException ex)
        {
            Log.Warn($"Update installation failed: {ex.Message}");
            ShowUpdateFailure(ex.Message);
        }
        catch (Exception ex)
        {
            Log.Error("Update installation failed unexpectedly.", ex);
            ShowUpdateFailure("Das Update konnte nicht installiert werden.");
        }
    }

    private void ShowUpdateFailure(
        string message,
        string title = "Update nicht installiert",
        string? hint = null,
        string? status = null)
    {
        UpdateTitleText.Text = title;
        UpdateDetailText.Text = message;
        UpdateInstallButton.Content = "Erneut versuchen";
        UpdateInstallButton.IsEnabled = true;
        UpdateLaterButton.Content = "Später";
        UpdateLaterButton.IsEnabled = true;
        UpdateLaterButton.Visibility = Visibility.Visible;
        _updateInstallInProgress = false;
        _updateInstallerStarted = false;
        _updateFailureVisible = true;

        // The settings column is narrow; it names the state and keeps the full
        // message in the tooltip. The banner (after "Fertig") shows the text.
        _updateSettingsStatus = status ?? title;
        _updateSettingsHint = hint ?? message;
        SyncUpdateSettingsSection();

        if (_settingsOpen)
        {
            // The panel shows the message; the banner follows after "Fertig".
            return;
        }

        // A failure can be the first thing shown after startup, so make the
        // banner visible before measuring it.
        SetUpdateBannerVisible(true);
        ResizeForUpdateBanner();
    }

    private void SetUpdateBannerVisible(bool visible)
    {
        if (visible == (UpdateBanner.Visibility == Visibility.Visible))
        {
            return;
        }

        if (visible)
        {
            UpdateBanner.Visibility = Visibility.Visible;
            ResizeForUpdateBanner();
        }
        else
        {
            UpdateBanner.Visibility = Visibility.Collapsed;
            Height = _baseWindowHeight;
            EnsureVisible();
        }
    }

    /// <summary>
    /// Grows the host when the banner becomes visible or its text wraps, so the
    /// two cards keep their 300 DIP height.
    /// </summary>
    private void ResizeForUpdateBanner()
    {
        if (UpdateBanner.Visibility != Visibility.Visible)
        {
            return;
        }

        UpdateBanner.Measure(new Size(
            ActualWidth > 0 ? ActualWidth - 32 : Width - 32,
            double.PositiveInfinity));
        double bannerHeight = UpdateBanner.DesiredSize.Height;
        if (bannerHeight <= 0)
        {
            return;
        }

        double targetHeight =
            _baseWindowHeight + bannerHeight + UpdateBanner.Margin.Bottom;
        if (Math.Abs(Height - targetHeight) > 0.5)
        {
            Height = targetHeight;
            EnsureVisible();
        }
    }

    /// <summary>
    /// Writes the settings status and sets up its live region. Phase changes
    /// are announced once; the per-percent download ticks stay silent. The
    /// live setting is applied around the text so a failure that follows the
    /// silenced install phase is announced again.
    /// </summary>
    private void SetUpdateStatusText(string text)
    {
        bool changed = !string.Equals(
            SettingsUpdateStatusText.Text,
            text,
            StringComparison.Ordinal);

        if (!_updateInstallInProgress)
        {
            AutomationProperties.SetLiveSetting(
                SettingsUpdateStatusText,
                AutomationLiveSetting.Polite);
            SettingsUpdateStatusText.Text = text;
            return;
        }

        bool announcePhase = changed && !text.Contains('%');
        AutomationProperties.SetLiveSetting(
            SettingsUpdateStatusText,
            announcePhase ? AutomationLiveSetting.Polite : AutomationLiveSetting.Off);
        SettingsUpdateStatusText.Text = text;
        AutomationProperties.SetLiveSetting(
            SettingsUpdateStatusText,
            AutomationLiveSetting.Off);
    }

    /// <summary>
    /// Mirrors the update state into the settings section. The Store window
    /// XAML has no such section, so only the sideloaded build sees this code.
    /// </summary>
    private void SyncUpdateSettingsSection()
    {
        if (_updates is null)
        {
            SetUpdateStatusText(UpdateStatusUnavailable);
            SettingsUpdateVersionText.Text = string.Empty;
            SettingsUpdateStatusText.ToolTip = null;
            SettingsUpdateCheckButton.Content = "Nach Updates suchen";
            SettingsUpdateCheckButton.Style = (Style)FindResource("BannerButton");
            SettingsUpdateCheckButton.IsEnabled = false;
            SettingsUpdateCheckButton.ToolTip =
                "Updates sind nur in der installierten App verfügbar.";
            return;
        }

        SetUpdateStatusText(_updateSettingsStatus);
        SettingsUpdateVersionText.Text = $"Installiert: {_updates.Context.DisplayVersion}";
        SettingsUpdateStatusText.ToolTip = _updateSettingsHint;
        SettingsUpdateCheckButton.ToolTip = null;

        Style secondary = (Style)FindResource("BannerButton");
        Style primary = (Style)FindResource("BannerPrimaryButton");

        if (_updateInstallInProgress)
        {
            SettingsUpdateCheckButton.Content =
                _updateInstallerStarted ? "Wird installiert …" : "Wird geladen …";
            SettingsUpdateCheckButton.Style = primary;
            SettingsUpdateCheckButton.IsEnabled = false;
            return;
        }

        if (_updateCheckInProgress)
        {
            SettingsUpdateCheckButton.Content = "Nach Updates suchen";
            SettingsUpdateCheckButton.Style = secondary;
            SettingsUpdateCheckButton.IsEnabled = false;
            return;
        }

        if (_pendingUpdate is not null)
        {
            SettingsUpdateCheckButton.Content = "Installieren";
            SettingsUpdateCheckButton.Style = primary;
            SettingsUpdateCheckButton.IsEnabled = true;
            return;
        }

        SettingsUpdateCheckButton.Content = "Nach Updates suchen";
        SettingsUpdateCheckButton.Style = secondary;
        SettingsUpdateCheckButton.IsEnabled = true;
    }

    private void DisposeUpdates()
    {
        _updateTimer.Stop();
        _updateTimer.Tick -= OnUpdateTimerTick;
        _updateLifetime?.Cancel();
        _updateLifetime?.Dispose();
        _updateLifetime = null;
        _updates?.Dispose();
        _updates = null;
    }

    /// <summary>
    /// The default host size is also the height of the update banner's base
    /// window. A visible banner keeps its extra height after the reset.
    /// </summary>
    private void AfterBaseLayoutReset() => ResizeForUpdateBanner();
}

#endif
