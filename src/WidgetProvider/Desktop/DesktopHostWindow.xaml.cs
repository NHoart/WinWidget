using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using CustomWidgets.WidgetProvider.Services;

namespace CustomWidgets.WidgetProvider.Desktop;

public partial class DesktopHostWindow : Window
{
    private static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");
    private const double CenterSnapDistance = 18;

    // Display change messages: the host re-applies its size and position after
    // a Remote Desktop session or a Windows scaling change.
    private const int WmDisplayChange = 0x007E;
    private const int WmSettingChange = 0x001A;
    private const int WmDpiChanged = 0x02E0;

    // GA_ROOT walks the parent chain up to the top-level window, so a child of
    // the desktop (the icon list) resolves to the desktop itself.
    private const int GaRoot = 2;

    private readonly MediaWatcher _media = new();
    private readonly SystemMetricsService _metrics = new();
    private readonly DesktopLayer _desktopLayer = new();
    private readonly VolumeController _volume = new();
    private readonly DispatcherTimer _systemTimer = new()
    {
        Interval = TimeSpan.FromSeconds(15)
    };
    private readonly DispatcherTimer _volumeTimer = new()
    {
        Interval = TimeSpan.FromSeconds(1)
    };
    private readonly DispatcherTimer _visibilityTimer = new()
    {
        Interval = TimeSpan.FromMilliseconds(250)
    };
    private readonly DesktopHostSettings _settings;
    private readonly List<ThemeTileVisual> _themeTiles = new();
    private IReadOnlyList<WidgetTheme> _themes = Array.Empty<WidgetTheme>();

    private HwndSource? _source;
    private bool? _desktopVisible;
    private bool _shownAboveApps;
    private DateTime _showUntil;
    private int _taskbarCreatedMessage;
    private bool _mediaRefreshInProgress;
    private bool _mediaRefreshPending;
    private bool _systemRefreshInProgress;
    private bool _isDragging;
    private bool _mediaLinkPressed;
    private bool _dragMoved;
    private string? _sourceAppUserModelId;
    private bool _updatingVolumeSlider;
    private bool _updatingMetricToggles;
    private bool _updatingCardToggles;
    private bool _updatingBoardThemeToggle;
    private bool _hasBattery;
    private bool _hasGpu = true;
    private SystemSnapshot? _lastSystemSnapshot;
    private int _lastVolumePercent = -1;
    private Point _dragStartScreen;
    private double _dragStartLeft;
    private double _dragStartTop;

    /// <summary>
    /// Set when the host was started by an explicit launch (for example from the
    /// Start menu): the window shows itself once after loading, even when
    /// another app is foreground.
    /// </summary>
    public bool ShowOnLaunch { get; init; }

    public DesktopHostWindow()
    {
        InitializeComponent();

        DesktopHostSettings? savedSettings = DesktopHostSettings.Load();
        _settings = savedSettings ?? new DesktopHostSettings();

        // Know the battery state before the first paint, so a battery-less
        // machine never flashes an Akku tile while the first sample runs.
        _hasBattery = SystemMetricsService.IsBatteryPresent();
        if (savedSettings is not null)
        {
            Left = savedSettings.Left;
            Top = savedSettings.Top;
        }
        else
        {
            ApplyDefaultLayout();
        }

        // Read the default palette from this window's XAML before the first
        // theme is applied; Build takes that default explicitly, so a later
        // theme change cannot alter the gallery's Graphit entry.
        _themes = WidgetThemes.Build(WidgetTheme.FromWindowResources(Resources));
        InitializeThemeGallery();
        ApplyTheme(WidgetThemes.Find(_themes, _settings.Theme), persist: false);

        EnsureVisible();
        SyncMetricToggles();
        SyncCardToggles();
        ApplyCardVisibility();
        ApplyMetricLayout();

        SourceInitialized += OnSourceInitialized;
        Loaded += OnLoaded;
        Closed += OnClosed;
        DpiChanged += OnWindowDpiChanged;
        MouseMove += OnDragMouseMove;
        MouseLeftButtonUp += OnDragMouseLeftButtonUp;
        LostMouseCapture += OnLostMouseCapture;

        _systemTimer.Tick += OnSystemTimerTick;
        _volumeTimer.Tick += OnVolumeTimerTick;
        _visibilityTimer.Tick += OnVisibilityTimerTick;
    }

    private void OnSourceInitialized(object? sender, EventArgs e)
    {
        _source = HwndSource.FromHwnd(new WindowInteropHelper(this).Handle);
        _source?.AddHook(WndProc);
        _taskbarCreatedMessage = RegisterWindowMessage("TaskbarCreated");

        if (ActualWidth > 0 && ActualHeight > 0)
        {
            _desktopLayer.Attach(this, ActualWidth, ActualHeight);
        }
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (_desktopLayer.IsAttached)
        {
            _desktopLayer.Reattach(this, ActualWidth, ActualHeight);
        }
        else
        {
            _desktopLayer.Attach(this, ActualWidth, ActualHeight);
        }

        _media.Changed += OnMediaChanged;
        _ = InitializeMediaAsync();
        RefreshVolume();

        _visibilityTimer.Start();
        if (ShowOnLaunch)
        {
            ShowFromLaunch();
        }
        else
        {
            UpdateDesktopVisibility(force: true);
        }

        InitializeUpdates();
        Log.Info("Desktop host window loaded.");
    }

    private void OnClosed(object? sender, EventArgs e)
    {
        DisposeUpdates();
        _systemTimer.Stop();
        _systemTimer.Tick -= OnSystemTimerTick;
        _volumeTimer.Stop();
        _volumeTimer.Tick -= OnVolumeTimerTick;
        _visibilityTimer.Stop();
        _visibilityTimer.Tick -= OnVisibilityTimerTick;
        _media.Changed -= OnMediaChanged;
        _metrics.Dispose();
        _volume.Dispose();
        _source?.RemoveHook(WndProc);
        Log.Info("Desktop host window closed.");
    }

    private async Task InitializeMediaAsync()
    {
        try
        {
            await _media.InitializeAsync();
            await RefreshMediaAsync();
        }
        catch (Exception ex)
        {
            Log.Error("Desktop media initialization failed.", ex);
        }
    }

    private async Task RefreshMediaAsync()
    {
        if (_mediaRefreshInProgress)
        {
            _mediaRefreshPending = true;
            return;
        }

        _mediaRefreshInProgress = true;
        try
        {
            MediaSnapshot snapshot = await _media.GetSnapshotAsync();
            await Dispatcher.InvokeAsync(() => ApplyMedia(snapshot));
        }
        catch (Exception ex)
        {
            Log.Error("Desktop media refresh failed.", ex);
        }
        finally
        {
            _mediaRefreshInProgress = false;
            if (_mediaRefreshPending)
            {
                _mediaRefreshPending = false;
                _ = RefreshMediaAsync();
            }
        }
    }

    private void OnMediaChanged()
    {
        Dispatcher.BeginInvoke(
            DispatcherPriority.Background,
            new Action(() => _ = RefreshMediaAsync()));
    }

    private async Task RefreshSystemAsync()
    {
        if (_systemRefreshInProgress)
        {
            return;
        }

        _systemRefreshInProgress = true;
        try
        {
            SystemSnapshot snapshot = await _metrics.GetSnapshotAsync();
            await Dispatcher.InvokeAsync(() => ApplySystem(snapshot));
        }
        catch (Exception ex)
        {
            Log.Error("Desktop system refresh failed.", ex);
        }
        finally
        {
            _systemRefreshInProgress = false;
        }
    }

    private void ApplyMedia(MediaSnapshot media)
    {
        bool available = media.Status == MediaStatus.Available;
        _sourceAppUserModelId = available ? media.SourceAppUserModelId : null;

        bool canOpenSourceApp = !string.IsNullOrWhiteSpace(_sourceAppUserModelId);
        MediaLinkArea.Cursor = canOpenSourceApp ? Cursors.Hand : Cursors.SizeAll;
        MediaLinkArea.ToolTip = canOpenSourceApp ? "In der Player-App öffnen" : null;
        if (!canOpenSourceApp)
        {
            MediaLinkHighlight.ClearValue(Border.BackgroundProperty);
        }

        if (available)
        {
            TitleText.Text = string.IsNullOrWhiteSpace(media.Title) ? "Unbekannter Titel" : media.Title;
            ArtistText.Text = string.IsNullOrWhiteSpace(media.Artist) ? "Unbekannter Interpret" : media.Artist;
            AlbumText.Text = media.Album ?? string.Empty;
            AlbumText.Visibility = string.IsNullOrWhiteSpace(media.Album)
                ? Visibility.Collapsed
                : Visibility.Visible;
            MediaMessageText.Visibility = Visibility.Collapsed;
            PlaybackStatusText.Text = media.IsPaused ? "Pausiert" : "Wiedergabe läuft";
            SetCover(media.ArtDataUri);
        }
        else
        {
            (string title, string hint) = media.Status switch
            {
                MediaStatus.AccessDenied => (
                    "Medienzugriff verweigert",
                    "Die Berechtigung für die globale Mediensteuerung fehlt."),
                MediaStatus.Error => (
                    "Medien nicht verfügbar",
                    media.ErrorMessage ?? "Die Wiedergabeinformationen konnten nicht gelesen werden."),
                _ => (
                    "Keine Wiedergabe",
                    "Starten Sie einen Player, um Titel, Interpret und Cover zu sehen.")
            };

            TitleText.Text = title;
            ArtistText.Text = hint;
            AlbumText.Visibility = Visibility.Collapsed;
            MediaMessageText.Visibility = Visibility.Collapsed;
            PlaybackStatusText.Text = string.Empty;
            SetCover(null);
        }

        PreviousButton.IsEnabled = available;
        PlayPauseButton.IsEnabled = available;
        NextButton.IsEnabled = available;
        PlayPauseButton.Content = media.IsPaused ? "\uE768" : "\uE769";
        PlayPauseButton.ToolTip = media.IsPaused ? "Wiedergabe fortsetzen" : "Wiedergabe pausieren";
    }

    private void ApplySystem(SystemSnapshot snapshot)
    {
        _lastSystemSnapshot = snapshot;
        _hasGpu = snapshot.HasGpu;
        _hasBattery = snapshot.HasBattery;

        string cpu = Percent(snapshot.CpuPercent);
        CpuGauge.Value = snapshot.CpuPercent;
        CpuToggleValue.Text = cpu;

        string ram = Percent(snapshot.MemoryPercent);
        RamGauge.Value = snapshot.MemoryPercent;
        RamToggleValue.Text = ram;

        string gpu = Percent(snapshot.GpuPercent);
        GpuGauge.Value = snapshot.GpuPercent;
        GpuToggleValue.Text = gpu;
        GpuDetail.Text = snapshot.GpuMemoryUsedBytes is ulong gpuMemory
            ? $"{Gigabytes(gpuMemory)} GB VRAM"
            : string.Empty;

        string battery = snapshot.BatteryPercent is int batteryPercent
            ? batteryPercent.ToString(German) + " %"
            : "–";
        BatteryToggleValue.Text = battery;

        SetGaugeAccessibilityNames(cpu, ram, gpu, battery);
        ApplyMetricLayout();

        if (snapshot.HasBattery)
        {
            BatteryGauge.Value = snapshot.BatteryPercent;
            BatteryDetail.Text = snapshot.Battery switch
            {
                BatteryState.Charging => "Lädt",
                BatteryState.OnAc => "Netzbetrieb",
                BatteryState.OnBattery => "Akkubetrieb",
                _ => "Nicht verfügbar"
            };
        }

        UpdatedText.Text = $"Aktualisiert um {snapshot.UpdatedAt.ToLocalTime().ToString("HH:mm", German)}";
    }

    /// <summary>
    /// The gauges paint their reading, so it is not text a screen reader can
    /// pick up; their automation peer exposes the name with the value instead.
    /// </summary>
    private void SetGaugeAccessibilityNames(
        string cpu,
        string ram,
        string gpu,
        string battery)
    {
        AutomationProperties.SetName(CpuGauge, $"CPU-Auslastung: {cpu}");
        AutomationProperties.SetName(RamGauge, $"Arbeitsspeicher: {ram}");
        AutomationProperties.SetName(GpuGauge, $"GPU-Auslastung: {gpu}");
        AutomationProperties.SetName(BatteryGauge, $"Akkustand: {battery}");
    }

    /// <summary>
    /// Shows only the values the user enabled and lets the remaining stats use
    /// the freed width. Without a battery the battery stat cannot be shown; the
    /// choice is kept so it applies again when a battery is reported.
    /// </summary>
    private void ApplyMetricLayout()
    {
        bool batteryVisible = _hasBattery && _settings.ShowBattery;
        bool gpuVisible = _hasGpu && _settings.ShowGpu;

        CpuStat.Visibility = Shown(_settings.ShowCpu);
        RamStat.Visibility = Shown(_settings.ShowRam);
        GpuStat.Visibility = Shown(gpuVisible);
        BatteryStat.Visibility = Shown(batteryVisible);

        int columns = VisibleColumnCount();
        bool compact = SystemMetricsLayout.IsCompact(columns);
        ApplyStatDetails(compact);

        // The settings panel is an opaque surface above the cards, so the
        // values can stay visible underneath it.
        bool anyVisible = columns > 0;
        SystemMetricsGrid.Visibility = Shown(anyVisible);
        if (anyVisible)
        {
            SystemMetricsGrid.Columns = columns;

            // Rings shrink so four fit side by side and grow into the free
            // width when fewer values are visible. This is the only place that
            // sets their size, so the XAML tiles need no default.
            double gaugeSize = columns switch
            {
                4 => 78,
                3 => 88,
                2 => 94,
                _ => 98
            };

            foreach (MetricGauge gauge in new[]
            {
                CpuGauge,
                RamGauge,
                GpuGauge,
                BatteryGauge
            })
            {
                gauge.Width = gaugeSize;
                gauge.Height = gaugeSize;
            }
        }

        MetricsEmptyState.Visibility = Shown(!anyVisible);

        // The settings panel repeats each value, so the effect of a switch is
        // visible without closing it; hidden values are dimmed there.
        CpuToggleValue.Opacity = _settings.ShowCpu ? 1 : 0.45;
        RamToggleValue.Opacity = _settings.ShowRam ? 1 : 0.45;
        GpuToggleValue.Opacity = gpuVisible ? 1 : 0.45;
        BatteryToggleValue.Opacity = batteryVisible ? 1 : 0.45;

        GpuToggle.IsEnabled = _hasGpu;
        GpuRow.Cursor = _hasGpu ? Cursors.Hand : Cursors.Arrow;
        GpuSettingLabel.SetResourceReference(
            TextBlock.ForegroundProperty,
            _hasGpu ? "PrimaryTextBrush" : "TertiaryTextBrush");
        GpuSettingDetail.Text = _hasGpu
            ? "Last der Grafik-Engine"
            : $"Keine {SystemMetricLabels.Gpu} gefunden";

        BatteryToggle.IsEnabled = _hasBattery;
        BatteryRow.Cursor = _hasBattery ? Cursors.Hand : Cursors.Arrow;
        BatterySettingLabel.SetResourceReference(
            TextBlock.ForegroundProperty,
            _hasBattery ? "PrimaryTextBrush" : "TertiaryTextBrush");
        BatterySettingDetail.Text = _hasBattery
            ? "Ladestand und Netzbetrieb"
            : $"Kein {SystemMetricLabels.Battery} vorhanden";

        bool allVisible = _settings.ShowCpu &&
                          _settings.ShowRam &&
                          (!_hasGpu || _settings.ShowGpu) &&
                          (!_hasBattery || _settings.ShowBattery);
        ShowAllButton.IsEnabled = !allVisible;
    }

    /// <summary>
    /// The CPU and memory detail lines switch to the short form at four visible
    /// values, where the columns are narrow. Called from the layout as well, so
    /// toggling a value updates them immediately instead of waiting for the
    /// next 15 s sample.
    /// </summary>
    private void ApplyStatDetails(bool compact)
    {
        if (_lastSystemSnapshot is not { } snapshot)
        {
            return;
        }

        CpuDetail.Text = compact
            ? $"{snapshot.LogicalProcessors} Kerne"
            : $"{snapshot.LogicalProcessors} logische Kerne";
        RamDetail.Text = snapshot.MemoryTotalBytes > 0
            ? compact
                ? $"{Gigabytes(snapshot.MemoryUsedBytes)} / {Gigabytes(snapshot.MemoryTotalBytes)} GB"
                : $"{Gigabytes(snapshot.MemoryUsedBytes)} von {Gigabytes(snapshot.MemoryTotalBytes)} GB"
            : "Nicht verfügbar";
    }

    /// <summary>Number of value columns the current selection shows.</summary>
    private int VisibleColumnCount() =>
        (_settings.ShowCpu ? 1 : 0) +
        (_settings.ShowRam ? 1 : 0) +
        (_hasGpu && _settings.ShowGpu ? 1 : 0) +
        (_hasBattery && _settings.ShowBattery ? 1 : 0);

    private void SyncMetricToggles()
    {
        _updatingMetricToggles = true;
        try
        {
            CpuToggle.IsChecked = _settings.ShowCpu;
            RamToggle.IsChecked = _settings.ShowRam;
            GpuToggle.IsChecked = _settings.ShowGpu;
            BatteryToggle.IsChecked = _settings.ShowBattery;
        }
        finally
        {
            _updatingMetricToggles = false;
        }
    }

    private void OnSettingsClick(object sender, RoutedEventArgs e)
    {
        bool open = SettingsOverlay.Visibility != Visibility.Visible;
        SetSettingsOpen(open);
        Log.Info(open ? "Desktop settings opened." : "Desktop settings closed.");
    }

    private void OnSettingsCloseClick(object sender, RoutedEventArgs e)
    {
        SetSettingsOpen(false);
        Log.Info("Desktop settings closed.");
    }

    /// <summary>
    /// The settings panel holds every option of the host: the visible system
    /// values and the design. It covers the cards and a pending update banner,
    /// so its height does not depend on whether a banner is visible.
    /// </summary>
    private void SetSettingsOpen(bool open)
    {
        if (open)
        {
            SyncMetricToggles();
            SyncCardToggles();
            SyncBoardThemeToggle();
            MarkThemeSelection(WidgetThemes.Find(_themes, _settings.Theme));
        }

        SettingsOverlay.Visibility = Shown(open);
        ApplyMetricLayout();
        OnSettingsVisibilityChanged(open);
        if (IsLoaded)
        {
            UpdateDesktopVisibility(force: true);
        }
    }

    /// <summary>True when at least one of the two cards is shown on the desktop.</summary>
    private bool AnyCardVisible => _settings.ShowNowPlaying || _settings.ShowSystem;

    /// <summary>
    /// Shows or hides each card without touching the other card or the layout.
    /// The hidden card keeps its place, so the visible card does not jump.
    /// </summary>
    private void ApplyCardVisibility()
    {
        NowPlayingCard.Visibility = Shown(_settings.ShowNowPlaying);
        SystemCard.Visibility = Shown(_settings.ShowSystem);
    }

    private void SyncCardToggles()
    {
        _updatingCardToggles = true;
        try
        {
            NowPlayingCardToggle.IsChecked = _settings.ShowNowPlaying;
            SystemCardToggle.IsChecked = _settings.ShowSystem;
        }
        finally
        {
            _updatingCardToggles = false;
        }
    }

    private void OnCardToggleChanged(object sender, RoutedEventArgs e)
    {
        if (_updatingCardToggles || !IsLoaded)
        {
            return;
        }

        if (ReferenceEquals(sender, NowPlayingCardToggle))
        {
            _settings.ShowNowPlaying = NowPlayingCardToggle.IsChecked == true;
        }
        else if (ReferenceEquals(sender, SystemCardToggle))
        {
            _settings.ShowSystem = SystemCardToggle.IsChecked == true;
        }
        else
        {
            return;
        }

        ApplyCardVisibility();
        SaveSettings();
        UpdateDesktopVisibility(force: true);
        Log.Info(
            $"Desktop cards updated: nowPlaying={_settings.ShowNowPlaying}, " +
            $"system={_settings.ShowSystem}.");
    }

    // Clicking the card name toggles its switch too.
    private void OnCardRowMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (FindButtonBase(e.OriginalSource as DependencyObject) is not null)
        {
            return;
        }

        string? card = (sender as FrameworkElement)?.Tag as string;
        ToggleButton? toggle = card switch
        {
            "NowPlaying" => NowPlayingCardToggle,
            "System" => SystemCardToggle,
            _ => null
        };

        if (toggle is not null)
        {
            toggle.IsChecked = toggle.IsChecked != true;
            e.Handled = true;
        }
    }

    private void OnBoardThemeToggleChanged(object sender, RoutedEventArgs e)
    {
        if (_updatingBoardThemeToggle || !IsLoaded)
        {
            return;
        }

        bool requested = BoardThemeToggle.IsChecked == true;
        _settings.BoardTheme = requested;
        if (!PublishBoardTheme())
        {
            // Do not leave the switch claiming a state that could not be
            // written. The detail line explains what happened.
            _settings.BoardTheme = !requested;
            SyncBoardThemeToggle();
            BoardThemeDetail.Text = "Konnte nicht übernommen werden";
        }

        SaveSettings();
        Log.Info($"Windows-board theme {(_settings.BoardTheme ? "enabled" : "disabled")}.");
    }

    /// <summary>
    /// Reflects the saved option without writing it back or touching the board
    /// file while the settings panel is only being opened.
    /// </summary>
    private void SyncBoardThemeToggle()
    {
        _updatingBoardThemeToggle = true;
        try
        {
            BoardThemeToggle.IsChecked = _settings.BoardTheme;
        }
        finally
        {
            _updatingBoardThemeToggle = false;
        }
    }

    private bool PublishBoardTheme()
    {
        bool published = BoardThemePublisher.Publish(
            WidgetThemes.Find(_themes, _settings.Theme),
            _settings.BoardTheme);

        BoardThemeDetail.Text = _settings.BoardTheme
            ? (published
                ? "Board und Sperrbildschirm aktiv"
                : "Board-Design nicht gespeichert")
            : (published
                ? "und auf dem Sperrbildschirm"
                : "Board-Design nicht entfernt");
        return published;
    }

    private void OnThemeTileClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: WidgetTheme theme })
        {
            ApplyTheme(theme, persist: true);
        }
    }

    private void ApplyTheme(WidgetTheme theme, bool persist)
    {
        ThemePalette.Apply(Resources, theme);
        _settings.Theme = theme.Key;
        MarkThemeSelection(theme);
        PublishBoardTheme();

        // A few colours are assigned in code; the parts that own them re-run so
        // they pick up the new brushes.
        ApplyMetricLayout();
        if (IsLoaded)
        {
            RefreshVolume();
        }

        if (!persist)
        {
            return;
        }

        SaveSettings();
        Log.Info($"Desktop theme set to {theme.Key} ({theme.Name}).");
    }

    private void MarkThemeSelection(WidgetTheme selected)
    {
        foreach (ThemeTileVisual tile in _themeTiles)
        {
            bool isSelected = string.Equals(
                tile.Theme.Key,
                selected.Key,
                StringComparison.Ordinal);
            tile.Preview.BorderBrush = new SolidColorBrush(
                isSelected ? tile.Theme.Accent : tile.Theme.CardBorderTop);
            tile.Check.Visibility = Shown(isSelected);
        }
    }

    private void InitializeThemeGallery()
    {
        ThemeGrid.Children.Clear();
        _themeTiles.Clear();

        foreach (WidgetTheme theme in _themes)
        {
            Border preview = CreateThemePreview(theme, out TextBlock check);
            var tile = new Button
            {
                Style = (Style)FindResource("ThemeTileButton"),
                Tag = theme,
                Content = preview,
                ToolTip = $"Design „{theme.Name}“ – {theme.Description}",
                Margin = new Thickness(5)
            };
            AutomationProperties.SetName(
                tile,
                $"Design {theme.Name} wählen. {theme.Description}");
            tile.Click += OnThemeTileClick;

            ThemeGrid.Children.Add(tile);
            _themeTiles.Add(new ThemeTileVisual(theme, preview, check));
        }
    }

    /// <summary>
    /// Builds one gallery swatch from the theme itself: gradient, text tones and
    /// accent are the values the window would show after picking it.
    /// </summary>
    private static Border CreateThemePreview(WidgetTheme theme, out TextBlock check)
    {
        var preview = new Border
        {
            CornerRadius = new CornerRadius(13),
            BorderThickness = new Thickness(2),
            BorderBrush = new SolidColorBrush(theme.CardBorderTop),
            Background = theme.CreateCardBrush(),
            Padding = new Thickness(13, 10, 13, 10),
            VerticalAlignment = VerticalAlignment.Center
        };

        var content = new Grid();
        content.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        content.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        content.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var header = new Grid();
        var label = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            VerticalAlignment = VerticalAlignment.Center
        };
        label.Children.Add(new Border
        {
            Width = 8,
            Height = 8,
            CornerRadius = new CornerRadius(4),
            Background = new SolidColorBrush(theme.Accent),
            VerticalAlignment = VerticalAlignment.Center
        });
        label.Children.Add(new TextBlock
        {
            Text = theme.Name,
            FontSize = 12,
            FontWeight = FontWeights.SemiBold,
            Foreground = new SolidColorBrush(theme.PrimaryText),
            Margin = new Thickness(7, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center
        });
        header.Children.Add(label);

        check = new TextBlock
        {
            Text = "\uE73E",
            FontFamily = new FontFamily("Segoe MDL2 Assets"),
            FontSize = 11,
            Foreground = new SolidColorBrush(theme.Accent),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Visibility = Visibility.Collapsed
        };
        header.Children.Add(check);
        content.Children.Add(header);

        var note = new TextBlock
        {
            Text = theme.Note,
            FontSize = 9.5,
            Foreground = new SolidColorBrush(theme.SecondaryText),
            Margin = new Thickness(0, 3, 0, 0),
            TextTrimming = TextTrimming.CharacterEllipsis
        };
        Grid.SetRow(note, 1);
        content.Children.Add(note);

        var swatches = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Margin = new Thickness(0, 9, 0, 0)
        };
        // The settings panel shows the six designs in three columns, which
        // leaves about 105 px inside each preview; the bars stay inside it.
        swatches.Children.Add(ThemeBar(theme.PrimaryText, 24));
        swatches.Children.Add(ThemeBar(theme.SecondaryText, 14));
        swatches.Children.Add(ThemeBar(theme.TertiaryText, 8));
        Border accentBar = ThemeBar(theme.Accent, 28);
        accentBar.Margin = new Thickness(6, 0, 0, 0);
        swatches.Children.Add(accentBar);
        Grid.SetRow(swatches, 2);
        content.Children.Add(swatches);

        preview.Child = content;
        return preview;
    }

    private static Border ThemeBar(Color color, double width) => new()
    {
        Width = width,
        Height = 4,
        CornerRadius = new CornerRadius(2),
        Background = new SolidColorBrush(color),
        Margin = new Thickness(0, 0, 4, 0)
    };

    /// <summary>A gallery tile and the parts that show its selection state.</summary>
    private sealed record ThemeTileVisual(
        WidgetTheme Theme,
        Border Preview,
        TextBlock Check);

    private void OnMetricToggleChanged(object sender, RoutedEventArgs e)
    {
        if (_updatingMetricToggles || !IsLoaded)
        {
            return;
        }

        if (ReferenceEquals(sender, CpuToggle))
        {
            _settings.ShowCpu = CpuToggle.IsChecked == true;
        }
        else if (ReferenceEquals(sender, RamToggle))
        {
            _settings.ShowRam = RamToggle.IsChecked == true;
        }
        else if (ReferenceEquals(sender, GpuToggle))
        {
            _settings.ShowGpu = GpuToggle.IsChecked == true;
        }
        else if (ReferenceEquals(sender, BatteryToggle))
        {
            _settings.ShowBattery = BatteryToggle.IsChecked == true;
        }
        else
        {
            return;
        }

        ApplyMetricLayout();
        SaveSettings();
        Log.Info(
            $"Desktop metrics updated: cpu={_settings.ShowCpu}, ram={_settings.ShowRam}, " +
            $"gpu={_settings.ShowGpu}, battery={_settings.ShowBattery}.");
    }

    private void OnShowAllClick(object sender, RoutedEventArgs e)
    {
        _settings.ShowCpu = true;
        _settings.ShowRam = true;
        _settings.ShowGpu = true;
        _settings.ShowBattery = true;

        SyncMetricToggles();
        ApplyMetricLayout();
        SaveSettings();
        Log.Info("Desktop metrics: all values shown again.");
    }

    /// <summary>
    /// The reset button restores the default size and position of the host, so
    /// the cards are no longer squeezed or off-screen after a scaling change.
    /// Only the layout is reset; the chosen metrics, theme and board switch
    /// stay as they are.
    /// </summary>
    private void OnResetLayoutClick(object sender, RoutedEventArgs e)
    {
        ApplyDefaultLayout();
        EnsureVisible();

        // The native window size is in pixels. Let WPF finish the new size
        // first, then place the layer with the current display scaling.
        UpdateLayout();
        RefreshLayerSize();
        SaveSettings();
        AfterBaseLayoutReset();
        Log.Info("Desktop layout reset to the default size and position.");
    }

    /// <summary>
    /// Restores the default window size and the default position in the center
    /// of the primary work area. Other saved settings are not touched.
    /// </summary>
    private void ApplyDefaultLayout()
    {
        Width = DesktopLayout.DefaultWidth;
        Height = DesktopLayout.DefaultHeight;

        Point position = DesktopLayout.DefaultPosition(
            SystemParameters.WorkArea,
            DesktopLayout.DefaultWidth,
            DesktopLayout.DefaultHeight);
        Left = position.X;
        Top = position.Y;
    }

    // Clicking the label side of a row toggles its switch as well. Clicks on
    // the switch itself are handled by the ToggleButton and ignored here.
    private void OnMetricRowMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (FindButtonBase(e.OriginalSource as DependencyObject) is not null)
        {
            return;
        }

        string? metric = (sender as FrameworkElement)?.Tag as string;
        ToggleButton? toggle = metric switch
        {
            "Cpu" => CpuToggle,
            "Ram" => RamToggle,
            "Gpu" => GpuToggle,
            "Battery" => BatteryToggle,
            _ => null
        };

        if (toggle is { IsEnabled: true })
        {
            toggle.IsChecked = toggle.IsChecked != true;
            e.Handled = true;
        }
    }

    // Clicks on the empty state must not start the card drag.
    private void OnEmptyStateMouseLeftButtonDown(object sender, MouseButtonEventArgs e) =>
        e.Handled = true;

    private void SaveSettings()
    {
        _settings.Left = Left;
        _settings.Top = Top;
        _settings.Save();
    }

    private static Visibility Shown(bool visible) =>
        visible ? Visibility.Visible : Visibility.Collapsed;

    private void SetCover(string? dataUri)
    {
        if (string.IsNullOrWhiteSpace(dataUri))
        {
            CoverBrush.ImageSource = null;
            CoverPlaceholder.Visibility = Visibility.Visible;
            return;
        }

        try
        {
            int comma = dataUri.IndexOf(',');
            if (comma < 0)
            {
                throw new FormatException("Cover data URI has no payload.");
            }

            byte[] bytes = Convert.FromBase64String(dataUri[(comma + 1)..]);
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.StreamSource = new MemoryStream(bytes);
            image.EndInit();
            image.Freeze();

            CoverBrush.ImageSource = image;
            CoverPlaceholder.Visibility = Visibility.Collapsed;
        }
        catch (Exception ex)
        {
            Log.Warn($"Desktop cover could not be decoded: {ex.GetType().Name}: {ex.Message}");
            CoverBrush.ImageSource = null;
            CoverPlaceholder.Visibility = Visibility.Visible;
        }
    }

    private async void OnPlayPauseClick(object sender, RoutedEventArgs e)
    {
        try
        {
            bool changed = await _media.TogglePlayPauseAsync();
            Log.Info(changed ? "Desktop play/pause toggled." : "Desktop play/pause had no session.");
        }
        catch (Exception ex)
        {
            Log.Error("Desktop play/pause failed.", ex);
        }

        await RefreshMediaAsync();
    }

    private async void OnPreviousClick(object sender, RoutedEventArgs e)
    {
        try
        {
            bool changed = await _media.SkipPreviousAsync();
            Log.Info(changed ? "Desktop previous track requested." : "Desktop previous track had no session.");
        }
        catch (Exception ex)
        {
            Log.Error("Desktop previous track failed.", ex);
        }

        await RefreshMediaAsync();
    }

    private async void OnNextClick(object sender, RoutedEventArgs e)
    {
        try
        {
            bool changed = await _media.SkipNextAsync();
            Log.Info(changed ? "Desktop next track requested." : "Desktop next track had no session.");
        }
        catch (Exception ex)
        {
            Log.Error("Desktop next track failed.", ex);
        }

        await RefreshMediaAsync();
    }

    private void OnMediaLinkMouseEnter(object sender, MouseEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(_sourceAppUserModelId))
        {
            MediaLinkHighlight.SetResourceReference(
                Border.BackgroundProperty,
                "ButtonHoverBrush");
        }
    }

    private void OnMediaLinkMouseLeave(object sender, MouseEventArgs e) =>
        MediaLinkHighlight.ClearValue(Border.BackgroundProperty);

    private void OpenSourceApp()
    {
        if (string.IsNullOrWhiteSpace(_sourceAppUserModelId))
        {
            return;
        }

        if (!MediaAppLauncher.TryOpen(_sourceAppUserModelId))
        {
            Log.Warn($"Desktop host could not open media source app '{_sourceAppUserModelId}'.");
        }
    }

    private void OnMuteClick(object sender, RoutedEventArgs e)
    {
        if (_volume.ToggleMute(out bool muted))
        {
            Log.Info($"Desktop mute toggled: {muted}.");
            UpdateVolumeUi((int)Math.Round(VolumeSlider.Value), muted);
            return;
        }

        SetVolumeUnavailable();
    }

    private void OnVolumeSliderValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_updatingVolumeSlider || !IsLoaded)
        {
            return;
        }

        int percent = (int)Math.Round(e.NewValue);
        if (_volume.SetVolume(percent))
        {
            _lastVolumePercent = percent;
            Log.Info($"Desktop volume set: {percent} %.");
            VolumeValueText.Text = $"{percent} %";
            VolumeSlider.ToolTip = $"Lautstärke: {percent} %";
            return;
        }

        SetVolumeUnavailable();
    }

    private void OnVolumeTimerTick(object? sender, EventArgs e) => RefreshVolume();

    private void RefreshVolume()
    {
        if (!IsLoaded || VolumeSlider.IsMouseCaptureWithin)
        {
            return;
        }

        if (!_volume.TryGetState(out int percent, out bool muted))
        {
            SetVolumeUnavailable();
            return;
        }

        VolumeSlider.IsEnabled = true;
        MuteButton.IsEnabled = true;

        _updatingVolumeSlider = true;
        try
        {
            VolumeSlider.Value = percent;
        }
        finally
        {
            _updatingVolumeSlider = false;
        }

        if (_lastVolumePercent != percent)
        {
            _lastVolumePercent = percent;
            Log.Info($"Desktop volume synced: {percent} % (muted: {muted}).");
        }

        UpdateVolumeUi(percent, muted);
    }

    private void UpdateVolumeUi(int percent, bool muted)
    {
        VolumeValueText.Text = $"{percent} %";
        VolumeSlider.ToolTip = muted
            ? $"Stummgeschaltet ({percent} %)"
            : $"Lautstärke: {percent} %";
        MuteButton.ToolTip = muted ? "Ton einschalten" : "Stummschalten";
        MuteButton.Content = muted ? "\uE74F" : "\uE767";
        MuteButton.SetResourceReference(
            Control.ForegroundProperty,
            muted ? "AccentBrush" : "PrimaryTextBrush");
        VolumeMutedText.Visibility = muted ? Visibility.Visible : Visibility.Collapsed;

        string? deviceName = _volume.DeviceName;
        AudioDeviceText.Text = string.IsNullOrWhiteSpace(deviceName)
            ? "Ausgabe: unbekannt"
            : $"Ausgabe: {deviceName}";
        AudioDeviceText.ToolTip = deviceName;
    }

    private void SetVolumeUnavailable()
    {
        VolumeSlider.IsEnabled = false;
        MuteButton.IsEnabled = false;
        VolumeValueText.Text = "–";
        VolumeSlider.ToolTip = "Lautstärke nicht verfügbar";
        MuteButton.ToolTip = "Audioausgabe nicht verfügbar";
        VolumeMutedText.Visibility = Visibility.Collapsed;
        AudioDeviceText.Text = "Ausgabe: nicht verfügbar";
        AudioDeviceText.ToolTip = null;
    }

    private async void OnRefreshClick(object sender, RoutedEventArgs e) => await RefreshSystemAsync();

    private void OnCardMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton != MouseButton.Left ||
            _isDragging ||
            FindButtonBase(e.OriginalSource as DependencyObject) is not null)
        {
            return;
        }

        _dragStartScreen = PointToScreen(e.GetPosition(this));
        _dragStartLeft = Left;
        _dragStartTop = Top;
        _mediaLinkPressed = MediaLinkArea.IsMouseOver;
        _dragMoved = false;
        _isDragging = true;

        if (!CaptureMouse())
        {
            _isDragging = false;
            return;
        }

        e.Handled = true;
    }

    private void OnDragMouseMove(object sender, MouseEventArgs e)
    {
        if (!_isDragging)
        {
            return;
        }

        Point currentScreen = PointToScreen(e.GetPosition(this));
        if (!_dragMoved &&
            (Math.Abs(currentScreen.X - _dragStartScreen.X) > 4 ||
             Math.Abs(currentScreen.Y - _dragStartScreen.Y) > 4))
        {
            _dragMoved = true;
        }

        DpiScale dpi = VisualTreeHelper.GetDpi(this);
        double left = _dragStartLeft + (currentScreen.X - _dragStartScreen.X) / dpi.DpiScaleX;
        double top = _dragStartTop + (currentScreen.Y - _dragStartScreen.Y) / dpi.DpiScaleY;

        // Snap to the vertical center line of the screen, like an alignment
        // guide in PowerPoint. The vertical position stays free.
        Rect workArea = SystemParameters.WorkArea;
        double centeredLeft = workArea.Left + (workArea.Width - Width) / 2;
        if (Math.Abs(left - centeredLeft) <= CenterSnapDistance)
        {
            left = centeredLeft;
        }

        Left = left;
        Top = top;
        e.Handled = true;
    }

    private void OnDragMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (!_isDragging || e.ChangedButton != MouseButton.Left)
        {
            return;
        }

        bool openSourceApp = !_dragMoved && _mediaLinkPressed;
        _mediaLinkPressed = false;
        EndDrag();

        if (openSourceApp)
        {
            OpenSourceApp();
        }

        e.Handled = true;
    }

    private void OnLostMouseCapture(object sender, MouseEventArgs e) => EndDrag();

    private void EndDrag()
    {
        if (!_isDragging)
        {
            return;
        }

        _isDragging = false;
        if (IsMouseCaptured)
        {
            ReleaseMouseCapture();
        }

        EnsureVisible();
        SaveSettings();
    }

    private void EnsureVisible()
    {
        double width = Width > 0 ? Width : DesktopLayout.DefaultWidth;
        double height = Height > 0 ? Height : DesktopLayout.DefaultHeight;
        double minLeft = SystemParameters.VirtualScreenLeft;
        double minTop = SystemParameters.VirtualScreenTop;
        double maxLeft = minLeft + SystemParameters.VirtualScreenWidth - width;
        double maxTop = minTop + SystemParameters.VirtualScreenHeight - height;

        if (maxLeft < minLeft)
        {
            maxLeft = minLeft;
        }

        if (maxTop < minTop)
        {
            maxTop = minTop;
        }

        Left = Math.Clamp(Left, minLeft, maxLeft);
        Top = Math.Clamp(Top, minTop, maxTop);
    }

    private static ButtonBase? FindButtonBase(DependencyObject? source)
    {
        while (source is not null)
        {
            if (source is ButtonBase button)
            {
                return button;
            }

            source = VisualTreeHelper.GetParent(source);
        }

        return null;
    }

    private async void OnSystemTimerTick(object? sender, EventArgs e) => await RefreshSystemAsync();

    private void OnVisibilityTimerTick(object? sender, EventArgs e) => UpdateDesktopVisibility();

    /// <summary>
    /// Shows the host when the user launched the app explicitly, for example
    /// from the Start menu: it stays visible for eight seconds even when
    /// another app is foreground, then the desktop-only rule applies again.
    /// </summary>
    public void ShowFromLaunch()
    {
        _showUntil = DateTime.UtcNow.AddSeconds(8);

        // With both cards off the desktop host has nothing to show; open the
        // settings so the cards can be switched back on.
        if (!AnyCardVisible)
        {
            SetSettingsOpen(true);
        }

        UpdateDesktopVisibility(force: true);
        Log.Info("Desktop host shown after an explicit launch.");

        // An explicit launch is a good moment for a due update check; the
        // schedule still prevents more than one check per day.
#if !STORE_BUILD
        _ = CheckForUpdatesIfDueAsync();
#endif
    }

    private void UpdateDesktopVisibility(bool force = false)
    {
        // The host's own window can hold the foreground right after it is
        // shown; that is not another app taking over, so it must not flip the
        // state. Counting it would hide and re-show the host about once a
        // second while the desktop is visible.
        if (IsOwnForeground())
        {
            // The host may hold the foreground itself right after a launch.
            // Keep its state, but return to the desktop z-order once the
            // launch window is over, so it stops covering the taskbar.
            bool keepAbove = !AnyCardVisible &&
                SettingsOverlay.Visibility == Visibility.Visible;
            if (_desktopVisible == true && _shownAboveApps &&
                DateTime.UtcNow >= _showUntil && !keepAbove)
            {
                _shownAboveApps = false;
                _desktopLayer.SetVisible(true, aboveApps: false);
            }

            return;
        }

        bool desktop = IsDesktopForeground();
        bool cardsVisible = AnyCardVisible;
        bool settingsOpen = SettingsOverlay.Visibility == Visibility.Visible;
        // With both cards off the host stays visible while the settings are
        // open, so the cards can be switched back on from any app.
        bool settingsRescue = settingsOpen && !cardsVisible;
        // The explicit launch keeps the host above other apps for eight
        // seconds; afterwards it returns to the desktop-only z-order.
        bool aboveApps = !desktop &&
            (DateTime.UtcNow < _showUntil || settingsRescue) &&
            (cardsVisible || settingsOpen);
        bool visible = (desktop && cardsVisible) || aboveApps || settingsRescue;
        if (!force && _desktopVisible == visible && (!visible || _shownAboveApps == aboveApps))
        {
            return;
        }

        _desktopVisible = visible;
        _shownAboveApps = aboveApps;
        _desktopLayer.SetVisible(visible, aboveApps);
        Log.Info(visible
            ? "Desktop visible: widgets shown."
            : "Desktop hidden: widgets hidden.");

        if (visible)
        {
            if (!_systemTimer.IsEnabled)
            {
                _systemTimer.Start();
            }

            if (!_volumeTimer.IsEnabled)
            {
                _volumeTimer.Start();
            }

            RefreshVolume();
            _ = RefreshSystemAsync();
        }
        else
        {
            _systemTimer.Stop();
            _volumeTimer.Stop();
        }
    }

    /// <summary>
    /// True when the host's own window holds the foreground. Showing the host
    /// can move the foreground onto it about a second later; that is not an
    /// app taking over, so the rule must not flip.
    /// </summary>
    private bool IsOwnForeground()
    {
        IntPtr own = _source?.Handle ?? IntPtr.Zero;
        return own != IntPtr.Zero && GetForegroundWindow() == own;
    }

    /// <summary>
    /// True when the desktop is the surface the user works with: the root
    /// window of the foreground is the desktop (Progman) or a WorkerW
    /// wallpaper layer. The taskbar does not count: it takes the foreground
    /// while the user switches to another app there, although an app window is
    /// still in front of the desktop. Counting it made the host appear
    /// mid-switch, and since the host had also activated itself, it stayed
    /// visible over the apps.
    /// </summary>
    private bool IsDesktopForeground()
    {
        IntPtr foreground = GetForegroundWindow();
        if (foreground == IntPtr.Zero)
        {
            return false;
        }

        // The foreground window can be a child of the desktop, for example the
        // icon list when the user clicks a desktop icon; its root decides.
        IntPtr root = GetAncestor(foreground, GaRoot);
        if (root == IntPtr.Zero)
        {
            return false;
        }

        var className = new StringBuilder(256);
        GetClassName(root, className, className.Capacity);
        return DesktopSurface.IsDesktopClass(className.ToString());
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == _taskbarCreatedMessage ||
            msg == WmDisplayChange ||
            msg == WmSettingChange ||
            msg == WmDpiChanged)
        {
            Dispatcher.BeginInvoke(
                DispatcherPriority.Background,
                new Action(OnDisplayChanged));
        }

        return IntPtr.Zero;
    }

    /// <summary>
    /// A Remote Desktop session or a Windows scaling change alters the display
    /// the host lives on. WPF can keep the old scale for a hidden window, so
    /// the current DPI is passed in and the placement runs again even while
    /// the host is hidden. Otherwise the host keeps the old pixel size and the
    /// cards are squeezed together once it is shown again.
    /// </summary>
    private void OnDisplayChanged()
    {
        if (!IsLoaded)
        {
            return;
        }

        SyncWindowDpi();
        RefreshPlacement();
    }

    private void OnWindowDpiChanged(object? sender, DpiChangedEventArgs e)
    {
        Dispatcher.BeginInvoke(
            DispatcherPriority.Background,
            new Action(() =>
            {
                if (IsLoaded)
                {
                    RefreshPlacement();
                }
            }));
    }

    /// <summary>
    /// Makes WPF adopt the DPI Windows currently reports for the window. WPF
    /// updates its scale only when it receives WM_DPICHANGED; a hidden host can
    /// miss that message after a Remote Desktop session. The message is passed
    /// in once with the current window rectangle in pixels.
    /// </summary>
    private void SyncWindowDpi()
    {
        IntPtr hwnd = _source?.Handle ?? IntPtr.Zero;
        if (hwnd == IntPtr.Zero)
        {
            return;
        }

        uint dpi = GetDpiForWindow(hwnd);
        if (dpi == 0)
        {
            return;
        }

        DpiScale wpfDpi = VisualTreeHelper.GetDpi(this);
        if (Math.Abs(wpfDpi.PixelsPerInchX - dpi) < 0.5 &&
            Math.Abs(wpfDpi.PixelsPerInchY - dpi) < 0.5)
        {
            return;
        }

        double scale = dpi / 96.0;
        int width = Math.Max(1, (int)Math.Round(Width * scale));
        int height = Math.Max(1, (int)Math.Round(Height * scale));
        int left = (int)Math.Round(Left * scale);
        int top = (int)Math.Round(Top * scale);
        var rect = new NativeRect
        {
            Left = left,
            Top = top,
            Right = left + width,
            Bottom = top + height
        };

        IntPtr rectPointer = Marshal.AllocHGlobal(Marshal.SizeOf<NativeRect>());
        try
        {
            Marshal.StructureToPtr(rect, rectPointer, false);
            IntPtr wParam = new(unchecked((int)((dpi << 16) | dpi)));
            SendMessage(hwnd, WmDpiChanged, wParam, rectPointer);
            Log.Info($"Desktop host adopted the current display scaling: {dpi} DPI.");
        }
        finally
        {
            Marshal.FreeHGlobal(rectPointer);
        }
    }

    /// <summary>
    /// Re-applies the host position and size to the current display, without
    /// changing whether the host is visible.
    /// </summary>
    private void RefreshPlacement()
    {
        if (ActualWidth <= 0 || ActualHeight <= 0)
        {
            return;
        }

        EnsureVisible();
        RefreshLayerSize();
        _desktopVisible = null;
        UpdateDesktopVisibility(force: true);
    }

    private void RefreshLayerSize()
    {
        double width = ActualWidth > 0 ? ActualWidth : Width;
        double height = ActualHeight > 0 ? ActualHeight : Height;
        if (width <= 0 || height <= 0)
        {
            return;
        }

        if (_desktopLayer.IsAttached)
        {
            _desktopLayer.Reattach(this, width, height);
        }
        else if (IsLoaded)
        {
            _desktopLayer.Attach(this, width, height);
        }
    }

    private static string Percent(double? value) =>
        value is null ? "–" : value.Value.ToString("0", German) + " %";

    private static string Gigabytes(ulong bytes) =>
        (bytes / (1024.0 * 1024.0 * 1024.0)).ToString("0.0", German);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int RegisterWindowMessage(string message);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern IntPtr GetAncestor(IntPtr hWnd, int flags);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetClassName(IntPtr hWnd, StringBuilder className, int maxCount);

    [DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }
}
