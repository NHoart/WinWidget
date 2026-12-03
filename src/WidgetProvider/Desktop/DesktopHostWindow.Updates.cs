using System.Windows;
using System.Windows.Threading;
using CustomWidgets.WidgetProvider.Services;

namespace CustomWidgets.WidgetProvider.Desktop;

/// <summary>
/// The self-updater of the sideloaded build: a daily check against the GitHub
/// releases, an in-app offer and the installation of the downloaded MSIX. Store
/// installations never get here because <see cref="UpdateService"/> disables
/// itself for them.
/// </summary>
#if STORE_BUILD
public partial class DesktopHostWindow
{
    private void InitializeUpdates()
    {
    }

    private void DisposeUpdates()
    {
    }

    // The full window XAML references these handlers even when the updater is
    // compiled out; the banner stays collapsed, so they never run.
    private void OnUpdateInstallClick(object sender, RoutedEventArgs e)
    {
    }

    private void OnUpdateLaterClick(object sender, RoutedEventArgs e)
    {
    }
}
#else

public partial class DesktopHostWindow
{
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
    private bool _updateFailureVisible;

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
        try
        {
            CancellationToken token = _updateLifetime?.Token ?? CancellationToken.None;
            UpdateCheckResult result = await _updates.CheckAsync(token);
            _updateSchedule.Record(DateTimeOffset.UtcNow, result.Succeeded);

            if (!result.Succeeded)
            {
                Log.Warn($"Update check failed: {result.Error}");
                return;
            }

            if (result.Offer is null)
            {
                if (_pendingUpdate is null && !_updateFailureVisible)
                {
                    SetUpdateBannerVisible(false);
                }

                return;
            }

            _pendingUpdate = result.Offer;
            ShowUpdateOffer(result.Offer);
        }
        catch (OperationCanceledException)
        {
            // The window closed while the check was running.
        }
        catch (Exception ex)
        {
            _updateSchedule.Record(DateTimeOffset.UtcNow, succeeded: false);
            Log.Error("Update check failed unexpectedly.", ex);
        }
        finally
        {
            _updateCheckInProgress = false;
        }
    }

    private void ShowUpdateOffer(UpdateOffer offer)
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

        SetUpdateBannerVisible(true);
        ResizeForUpdateBanner();
        Log.Info($"Update offer shown: {offer.DisplayVersion}.");
    }

    private void OnUpdateLaterClick(object sender, RoutedEventArgs e)
    {
        _updateFailureVisible = false;
        SetUpdateBannerVisible(false);
        Log.Info("Update offer postponed by the user.");
    }

    private async void OnUpdateInstallClick(object sender, RoutedEventArgs e)
    {
        if (_updates is null || _updateInstallInProgress)
        {
            return;
        }

        if (_pendingUpdate is null)
        {
            // A previous installation failed before an offer existed again;
            // the retry button starts a fresh check.
            await ForceUpdateCheckAsync();
            return;
        }

        UpdateOffer offer = _pendingUpdate;
        _updateInstallInProgress = true;
        UpdateInstallButton.IsEnabled = false;
        UpdateLaterButton.IsEnabled = false;
        UpdateInstallButton.Content = "Wird geladen …";
        UpdateDetailText.Text = $"Update {offer.DisplayVersion} wird geladen …";

        try
        {
            var progress = new Progress<double?>(value =>
            {
                UpdateDetailText.Text = value is double fraction
                    ? $"Update wird geladen … {(fraction * 100).ToString("0", German)} %"
                    : "Update wird geladen …";
            });

            CancellationToken token = _updateLifetime?.Token ?? CancellationToken.None;
            string packagePath = await _updates.DownloadAsync(offer, progress, token);

            UpdateDetailText.Text = "Update wird installiert. Die App startet gleich neu.";
            UpdateInstallButton.Content = "Wird installiert …";
            UpdateLaterButton.Visibility = Visibility.Collapsed;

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

    private async Task ForceUpdateCheckAsync()
    {
        if (_updates is null || _updateCheckInProgress || _updateInstallInProgress)
        {
            return;
        }

        _updateCheckInProgress = true;
        UpdateInstallButton.IsEnabled = false;
        UpdateLaterButton.IsEnabled = false;
        UpdateDetailText.Text = "Update wird gesucht …";

        try
        {
            CancellationToken token = _updateLifetime?.Token ?? CancellationToken.None;
            UpdateCheckResult result = await _updates.CheckAsync(token);
            _updateSchedule.Record(DateTimeOffset.UtcNow, result.Succeeded);

            if (result.Offer is not null)
            {
                _pendingUpdate = result.Offer;
                ShowUpdateOffer(result.Offer);
                return;
            }

            ShowUpdateFailure(
                result.Succeeded
                    ? "Für diese Version ist kein Update verfügbar."
                    : "Die Update-Prüfung ist fehlgeschlagen.",
                result.Succeeded ? "Kein Update verfügbar" : "Update-Prüfung fehlgeschlagen");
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
                "Update-Prüfung fehlgeschlagen");
        }
        finally
        {
            _updateCheckInProgress = false;
        }
    }

    private void ShowUpdateFailure(string message, string title = "Update nicht installiert")
    {
        UpdateTitleText.Text = title;
        UpdateDetailText.Text = message;
        UpdateInstallButton.Content = "Erneut versuchen";
        UpdateInstallButton.IsEnabled = true;
        UpdateLaterButton.Content = "Später";
        UpdateLaterButton.IsEnabled = true;
        UpdateLaterButton.Visibility = Visibility.Visible;
        _updateInstallInProgress = false;
        _updateFailureVisible = true;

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
}

#endif
