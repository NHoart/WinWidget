#requires -Version 5.1
<#
.SYNOPSIS
Captures the two changed German Store motifs de-01 and de-06.

.DESCRIPTION
de-01 is a 1366 x 768 crop of the open classic Widgets board with both own
cards ("System" and "Jetzt laeuft"), no foreign feed cards and no open picker
or context menu. de-06 is a 1366 x 768 crop of the desktop host at 50 % volume,
clearly different from the 4 % full-frame host in de-05.

Everything happens in one process: hide Settings, move Chrome, Freebuff and
other visible app windows off-screen, show the board if it is hidden, wait for
both own cards, remove foreign cards, capture, then move the board off-screen
for the host capture, set the host volume, capture and restore all state. Freebuff is moved
off-screen instead of minimized, because minimizing changes focus and closes
the board. Desktop icons are hidden and shown again.

de-03 and de-05 are frozen full-frame references. The script validates their
1920 x 1032 dimensions in All mode but never rewrites them. It does not run
WACK, sign or upload anything.

.PARAMETER Mode
All (default), Board or Host. All captures de-01 first and de-06 afterwards.

.PARAMETER HostVolume
Volume used for de-06. Default 50; de-05 uses 4.

.EXAMPLE
powershell -ExecutionPolicy Bypass -File .\scripts\Capture-StoreScreenshots.ps1

.EXAMPLE
powershell -ExecutionPolicy Bypass -File .\scripts\Capture-StoreScreenshots.ps1 -Mode Host
#>
param(
    [ValidateSet('All', 'Board', 'Host')]
    [string]$Mode = 'All',
    [ValidateRange(0, 100)]
    [int]$HostVolume = 50
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms
Add-Type -TypeDefinition @"
using System;
using System.Text;
using System.Runtime.InteropServices;
public static class StoreCaptureNative
{
    public delegate bool EnumProc(IntPtr hWnd, IntPtr lParam);
    [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc callback, IntPtr lParam);
    [DllImport("user32.dll")] public static extern bool EnumChildWindows(IntPtr parent, EnumProc callback, IntPtr lParam);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindow(string className, IntPtr windowName);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr hWnd, StringBuilder text, int count);
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int command);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr hWnd, uint message, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);
    [StructLayout(LayoutKind.Sequential)] public struct RECT { public int Left, Top, Right, Bottom; }
    [DllImport("user32.dll")] public static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);
}
"@

$repoRoot = Split-Path -Parent $PSScriptRoot
$targetDirectory = Join-Path $repoRoot 'store\screenshots\de'
if (-not (Test-Path $targetDirectory)) {
    throw "Screenshot directory not found: $targetDirectory"
}

# The Store set is captured on the documented 1920 x 1080 desktop. The two
# full-frame references de-03 and de-05 are kept at 1920 x 1032.
$screenWidth = 1920
$screenHeight = 1080
$boardCrop = [System.Drawing.Rectangle]::new(0, 0, 1366, 768)
$hostCrop = [System.Drawing.Rectangle]::new(290, 0, 1366, 768)
$frozenFullFrames = @('de-03-system.png', 'de-05-desktop-host.png')

function Send-WinW {
    [StoreCaptureNative]::keybd_event(0x5B, 0, 0, [UIntPtr]::Zero)
    [StoreCaptureNative]::keybd_event(0x57, 0, 0, [UIntPtr]::Zero)
    Start-Sleep -Milliseconds 40
    [StoreCaptureNative]::keybd_event(0x57, 0, 2, [UIntPtr]::Zero)
    [StoreCaptureNative]::keybd_event(0x5B, 0, 2, [UIntPtr]::Zero)
}

function Send-Escape {
    [StoreCaptureNative]::keybd_event(0x1B, 0, 0, [UIntPtr]::Zero)
    [StoreCaptureNative]::keybd_event(0x1B, 0, 2, [UIntPtr]::Zero)
}

function Assert-CaptureDesktop {
    $bounds = [System.Windows.Forms.SystemInformation]::VirtualScreen
    if ($bounds.Width -lt $screenWidth -or $bounds.Height -lt $screenHeight) {
        throw ("The capture layout needs at least {0}x{1}; the virtual screen is {2}x{3}." -f $screenWidth, $screenHeight, $bounds.Width, $bounds.Height)
    }
}

function Test-FrozenFullFrames {
    foreach ($name in $frozenFullFrames) {
        $path = Join-Path $targetDirectory $name
        if (-not (Test-Path $path)) { throw ("Frozen full-frame motif is missing: {0}" -f $path) }
        $image = [System.Drawing.Image]::FromFile($path)
        try {
            if ($image.Width -ne 1920 -or $image.Height -ne 1032) {
                throw ("Frozen full-frame motif {0} is {1}x{2}, expected 1920x1032." -f $name, $image.Width, $image.Height)
            }
        }
        finally {
            $image.Dispose()
        }
    }
    Write-Host 'Frozen full frames de-03 and de-05 are intact (1920x1032).'
}

function Close-OpenPickerOrMenu {
    $picker = Find-PickerWindow
    if ($picker -ne [IntPtr]::Zero) {
        # Close the picker window directly. Escape can reach the board when
        # the picker has already lost focus and would close the board too.
        [StoreCaptureNative]::PostMessage($picker, 0x0010, [IntPtr]::Zero, [IntPtr]::Zero) | Out-Null
        Start-Sleep -Seconds 1
        $picker = Find-PickerWindow
        if ($picker -ne [IntPtr]::Zero) { throw 'The Widget picker is still open; close it and run the script again.' }
        Write-Host 'Open Widget picker closed.'
    }

    foreach ($menuName in @('Widget ausblenden', 'Ausblenden', 'Widget entfernen', 'Entfernen')) {
        $menu = Find-ElementByName ([System.Windows.Automation.AutomationElement]::RootElement) $menuName $null
        if ($menu) {
            Send-Escape
            Start-Sleep -Milliseconds 700
            Write-Host 'Open context menu closed.'
            break
        }
    }
}

function Find-WindowByTitle([string]$title) {
    return Find-WindowByTitlePrefix $title -Exact
}

function Find-WindowByTitlePrefix([string]$prefix, [switch]$Exact) {
    $script:titleResult = [IntPtr]::Zero
    $callback = [StoreCaptureNative+EnumProc]{
        param($hWnd, $lParam)
        $text = [System.Text.StringBuilder]::new(512)
        $null = [StoreCaptureNative]::GetWindowText($hWnd, $text, $text.Capacity)
        $isMatch = if ($Exact) { $text.ToString() -eq $prefix } else { $text.ToString() -like ($prefix + '*') }
        if ($isMatch -and [StoreCaptureNative]::IsWindowVisible($hWnd)) {
            $script:titleResult = $hWnd
            return $false
        }
        return $true
    }
    $null = [StoreCaptureNative]::EnumWindows($callback, [IntPtr]::Zero)
    return $script:titleResult
}

function Find-WindowByClass([string]$className) {
    $script:classResult = [IntPtr]::Zero
    $callback = [StoreCaptureNative+EnumProc]{
        param($hWnd, $lParam)
        $class = [System.Text.StringBuilder]::new(256)
        $null = [StoreCaptureNative]::GetClassName($hWnd, $class, $class.Capacity)
        if ($class.ToString() -eq $className -and [StoreCaptureNative]::IsWindowVisible($hWnd)) {
            $script:classResult = $hWnd
            return $false
        }
        return $true
    }
    $null = [StoreCaptureNative]::EnumWindows($callback, [IntPtr]::Zero)
    return $script:classResult
}

function Find-PickerWindow {
    return Find-WindowByClass 'ShellUXFrameWindowClass'
}

function Find-DesktopIconList {
    $progman = [StoreCaptureNative]::FindWindow('Progman', [IntPtr]::Zero)
    if ($progman -eq [IntPtr]::Zero) { return [IntPtr]::Zero }
    $script:iconResult = [IntPtr]::Zero
    $callback = [StoreCaptureNative+EnumProc]{
        param($hWnd, $lParam)
        $class = [System.Text.StringBuilder]::new(256)
        $null = [StoreCaptureNative]::GetClassName($hWnd, $class, $class.Capacity)
        if ($class.ToString() -eq 'SysListView32') {
            $script:iconResult = $hWnd
            return $false
        }
        return $true
    }
    $null = [StoreCaptureNative]::EnumChildWindows($progman, $callback, [IntPtr]::Zero)
    return $script:iconResult
}

function Hide-DesktopIcons {
    $icons = Find-DesktopIconList
    if ($icons -eq [IntPtr]::Zero) {
        Write-Host 'Desktop icon list not found; continuing.'
        return [IntPtr]::Zero
    }
    [StoreCaptureNative]::ShowWindow($icons, 0) | Out-Null
    Write-Host 'Desktop icons hidden.'
    return $icons
}

function Show-DesktopIcons([IntPtr]$icons) {
    if ($icons -ne [IntPtr]::Zero) {
        [StoreCaptureNative]::ShowWindow($icons, 5) | Out-Null
        Write-Host 'Desktop icons shown.'
    }
}

function Move-WindowOffScreen([IntPtr]$handle, [string]$label) {
    if ($handle -eq [IntPtr]::Zero) { return $null }
    $rect = New-Object StoreCaptureNative+RECT
    [StoreCaptureNative]::GetWindowRect($handle, [ref]$rect) | Out-Null
    [StoreCaptureNative]::SetWindowPos($handle, [IntPtr]::Zero, 2000, $rect.Top, 0, 0, 0x0001 -bor 0x0004 -bor 0x0010) | Out-Null
    Write-Host ("{0} moved off-screen." -f $label)
    return [pscustomobject]@{ Handle = $handle; Rect = $rect }
}

function Restore-MovedWindow($state) {
    if ($null -eq $state) { return }
    [StoreCaptureNative]::SetWindowPos(
        $state.Handle,
        [IntPtr]::Zero,
        $state.Rect.Left,
        $state.Rect.Top,
        $state.Rect.Right - $state.Rect.Left,
        $state.Rect.Bottom - $state.Rect.Top,
        0x0004) | Out-Null
}

function Hide-SettingsWindow {
    $settings = Find-WindowByTitle 'Einstellungen'
    if ($settings -eq [IntPtr]::Zero) { return [IntPtr]::Zero }
    [StoreCaptureNative]::ShowWindow($settings, 0) | Out-Null
    Start-Sleep -Milliseconds 500
    Write-Host 'Settings hidden.'
    return $settings
}

function Restore-SettingsWindow([IntPtr]$settings) {
    if ($settings -ne [IntPtr]::Zero) {
        [StoreCaptureNative]::ShowWindow($settings, 5) | Out-Null
        Write-Host 'Settings shown.'
    }
}

function Move-ChromeWindowsOffScreen {
    $states = @()
    foreach ($chrome in (Get-Process chrome -ErrorAction SilentlyContinue | Where-Object { $_.MainWindowHandle -ne 0 })) {
        $state = Move-WindowOffScreen ([IntPtr]$chrome.MainWindowHandle) ('Chrome (PID {0})' -f $chrome.Id)
        if ($null -ne $state) { $states += $state }
    }
    if ($states.Count -gt 0) { Start-Sleep -Milliseconds 500 }
    return $states
}

function Restore-MovedWindows($states) {
    foreach ($state in @($states)) { Restore-MovedWindow $state }
}

function Move-FreebuffOffScreen {
    $freebuff = Get-Process Freebuff -ErrorAction SilentlyContinue |
        Where-Object { $_.MainWindowHandle -ne 0 } |
        Select-Object -First 1
    if (-not $freebuff) {
        Write-Host 'No visible Freebuff window; continuing without moving it.'
        return $null
    }
    $state = Move-WindowOffScreen ([IntPtr]$freebuff.MainWindowHandle) ('Freebuff (PID {0})' -f $freebuff.Id)
    Start-Sleep -Seconds 1
    return $state
}

function Move-OtherWindowsOffScreen {
    param([switch]$KeepHost)

    $script:otherWindowStates = New-Object System.Collections.Generic.List[object]
    $currentProcessId = $PID
    $skipClasses = @(
        'Progman', 'WorkerW', 'Shell_TrayWnd', 'Shell_SecondaryTrayWnd',
        'WindowsDashboard', 'DummyDWMListenerWindow', 'ThumbnailDeviceHelperWnd',
        'XamlExplorerHostIslandWindow_WASDK', 'EdgeUiInputTopWndClass',
        'Microsoft.UI.Content.PopupWindowSiteBridge'
    )
    $callback = [StoreCaptureNative+EnumProc]{
        param($hWnd, $lParam)
        if (-not [StoreCaptureNative]::IsWindowVisible($hWnd)) { return $true }

        $title = [System.Text.StringBuilder]::new(512)
        $null = [StoreCaptureNative]::GetWindowText($hWnd, $title, $title.Capacity)
        $titleText = $title.ToString()
        if ([string]::IsNullOrWhiteSpace($titleText)) { return $true }
        if ($titleText -eq 'Einstellungen' -or
            $titleText -eq 'Windows-Eingabeerfahrung' -or
            $titleText -eq 'Windows-Widgets') { return $true }

        $class = [System.Text.StringBuilder]::new(256)
        $null = [StoreCaptureNative]::GetClassName($hWnd, $class, $class.Capacity)
        if ($skipClasses -contains $class.ToString()) { return $true }

        [uint32]$ownerProcessId = 0
        [StoreCaptureNative]::GetWindowThreadProcessId($hWnd, [ref]$ownerProcessId) | Out-Null
        if ($ownerProcessId -eq $currentProcessId) { return $true }

        $process = Get-Process -Id $ownerProcessId -ErrorAction SilentlyContinue
        $processName = if ($process) { $process.ProcessName } else { '' }
        if ($processName -eq 'WidgetBoard' -or $processName -eq 'Freebuff' -or $processName -eq 'chrome') {
            return $true
        }
        if ($KeepHost -and ($processName -eq 'CustomWidgets.WidgetProvider' -or $titleText -eq 'Eigene Widgets')) {
            return $true
        }

        $rect = New-Object StoreCaptureNative+RECT
        [StoreCaptureNative]::GetWindowRect($hWnd, [ref]$rect) | Out-Null
        if ($rect.Left -ge $script:screenWidth -or ($rect.Right - $rect.Left) -le 1 -or ($rect.Bottom - $rect.Top) -le 1) {
            return $true
        }

        $state = Move-WindowOffScreen $hWnd ("other window '{0}'" -f $titleText)
        if ($null -ne $state) { $script:otherWindowStates.Add($state) }
        return $true
    }
    [StoreCaptureNative]::EnumWindows($callback, [IntPtr]::Zero) | Out-Null
    if ($script:otherWindowStates.Count -gt 0) { Start-Sleep -Milliseconds 500 }
    return $script:otherWindowStates.ToArray()
}

function Get-BoardWindowHandle {
    $handle = Find-WindowByClass 'WindowsDashboard'
    if ($handle -ne [IntPtr]::Zero) { return $handle }

    # EnumWindows can miss the Widgets Board when it is owned by a different
    # window station. The process handle is still valid, so use it as a
    # fallback and verify the class before returning it.
    foreach ($process in (Get-Process WidgetBoard -ErrorAction SilentlyContinue)) {
        $candidate = [IntPtr]$process.MainWindowHandle
        if ($candidate -eq [IntPtr]::Zero) { continue }
        $class = New-Object System.Text.StringBuilder 256
        [StoreCaptureNative]::GetClassName($candidate, $class, 256) | Out-Null
        if ($class.ToString() -eq 'WindowsDashboard') { return $candidate }
    }
    return [IntPtr]::Zero
}

function Show-BoardWindow {
    $handle = Get-BoardWindowHandle
    if ($handle -eq [IntPtr]::Zero -or -not [StoreCaptureNative]::IsWindowVisible($handle)) {
        Send-WinW
        $deadline = (Get-Date).AddSeconds(15)
        while ((Get-Date) -lt $deadline) {
            $handle = Get-BoardWindowHandle
            if ($handle -ne [IntPtr]::Zero -and [StoreCaptureNative]::IsWindowVisible($handle)) { break }
            Start-Sleep -Milliseconds 250
        }
    }
    if ($handle -eq [IntPtr]::Zero -or -not [StoreCaptureNative]::IsWindowVisible($handle)) {
        throw 'The Widgets Board is not open. Press Win+W once, keep both own cards pinned, and run the script again.'
    }
    Start-Sleep -Seconds 2
    Write-Host 'Widgets Board is visible.'
    return $handle
}

function Find-ElementByName($root, [string]$name, $controlType) {
    $conditions = New-Object System.Collections.Generic.List[System.Windows.Automation.Condition]
    $conditions.Add((New-Object System.Windows.Automation.PropertyCondition(
        [System.Windows.Automation.AutomationElement]::NameProperty, $name)))
    if ($controlType) {
        $conditions.Add((New-Object System.Windows.Automation.PropertyCondition(
            [System.Windows.Automation.AutomationElement]::ControlTypeProperty, $controlType)))
    }
    $condition = if ($conditions.Count -eq 1) {
        $conditions[0]
    }
    else {
        New-Object System.Windows.Automation.AndCondition($conditions.ToArray())
    }
    return $root.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $condition)
}

function Invoke-Element($element) {
    try {
        $invoke = $element.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern)
        $invoke.Invoke()
        return $true
    }
    catch {
        try {
            $selection = $element.GetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern)
            $selection.Select()
            return $true
        }
        catch {
            return $false
        }
    }
}

function Find-OwnCard($board, [string]$kind) {
    $condition = New-Object System.Windows.Automation.AndCondition(
        (New-Object System.Windows.Automation.PropertyCondition(
            [System.Windows.Automation.AutomationElement]::ControlTypeProperty,
            [System.Windows.Automation.ControlType]::Group)),
        (New-Object System.Windows.Automation.PropertyCondition(
            [System.Windows.Automation.AutomationElement]::AutomationIdProperty,
            'RootGrid')))
    $groups = $board.FindAll([System.Windows.Automation.TreeScope]::Descendants, $condition)
    foreach ($group in $groups) {
        $name = $group.Current.Name
        if ($kind -eq 'System' -and $name -eq 'System') { return $group }
        if ($kind -eq 'NowPlaying' -and $name -like 'Jetzt *') { return $group }
    }
    return $null
}

function Hide-ForeignCards($board) {
    foreach ($foreignName in @('Watchlist', 'Wetter', 'Sport', 'Verkehr', 'Fotos', 'Instant Play')) {
        $group = Find-ElementByName $board $foreignName ([System.Windows.Automation.ControlType]::Group)
        if (-not $group) { continue }

        $rect = $group.Current.BoundingRectangle
        $buttons = $board.FindAll(
            [System.Windows.Automation.TreeScope]::Descendants,
            (New-Object System.Windows.Automation.AndCondition(
                (New-Object System.Windows.Automation.PropertyCondition(
                    [System.Windows.Automation.AutomationElement]::AutomationIdProperty,
                    'WidgetFrame_MoreButton')),
                (New-Object System.Windows.Automation.PropertyCondition(
                    [System.Windows.Automation.AutomationElement]::ControlTypeProperty,
                    [System.Windows.Automation.ControlType]::Button)))))
        $targetButton = $null
        $bestDistance = [double]::MaxValue
        foreach ($button in $buttons) {
            $b = $button.Current.BoundingRectangle
            $distance = [math]::Abs(($b.X + $b.Width / 2) - ($rect.X + $rect.Width - 16)) +
                [math]::Abs(($b.Y + $b.Height / 2) - ($rect.Y + 16))
            if ($distance -lt $bestDistance) {
                $bestDistance = $distance
                $targetButton = $button
            }
        }
        if (-not $targetButton) {
            throw ("No more button found for foreign card '{0}'." -f $foreignName)
        }
        Invoke-Element $targetButton | Out-Null
        Start-Sleep -Milliseconds 700
        $menuAction = $null
        foreach ($menuName in @('Widget ausblenden', 'Ausblenden', 'Widget entfernen', 'Entfernen')) {
            $menuAction = Find-ElementByName ([System.Windows.Automation.AutomationElement]::RootElement) $menuName $null
            if ($menuAction) { break }
        }
        if (-not $menuAction) {
            Send-Escape
            throw ("No hide/remove menu item found for foreign card '{0}'." -f $foreignName)
        }
        Write-Host ("Removing foreign card '{0}' via '{1}'." -f $foreignName, $menuAction.Current.Name)
        Invoke-Element $menuAction | Out-Null
        Start-Sleep -Seconds 2
    }
}

function Save-Crop([System.Drawing.Bitmap]$source, [System.Drawing.Rectangle]$area, [string]$path) {
    $crop = [System.Drawing.Bitmap]::new($area.Width, $area.Height)
    try {
        $graphics = [System.Drawing.Graphics]::FromImage($crop)
        $graphics.DrawImage(
            $source,
            [System.Drawing.Rectangle]::new(0, 0, $area.Width, $area.Height),
            $area,
            [System.Drawing.GraphicsUnit]::Pixel)
        $graphics.Dispose()
        $crop.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
    }
    finally {
        $crop.Dispose()
    }
}

function Capture-Board {
    Write-Host 'Capturing de-01 (board with both own cards).'
    Assert-CaptureDesktop
    $settingsState = Hide-SettingsWindow
    $chromeStates = Move-ChromeWindowsOffScreen
    $icons = Hide-DesktopIcons
    $freebuffState = Move-FreebuffOffScreen
    $otherStates = Move-OtherWindowsOffScreen
    try {
        $handle = Show-BoardWindow
        Close-OpenPickerOrMenu
        $board = [System.Windows.Automation.AutomationElement]::FromHandle($handle)
        if ($null -eq $board) { throw 'Could not attach UI Automation to the board.' }

        Hide-ForeignCards $board
        Close-OpenPickerOrMenu
        Start-Sleep -Seconds 2

        $systemCard = $null
        $nowPlayingCard = $null
        $deadline = (Get-Date).AddSeconds(15)
        while ((Get-Date) -lt $deadline) {
            $board = [System.Windows.Automation.AutomationElement]::FromHandle($handle)
            if ($null -ne $board) {
                $systemCard = Find-OwnCard $board 'System'
                $nowPlayingCard = Find-OwnCard $board 'NowPlaying'
                if ($systemCard -and $nowPlayingCard) { break }
            }
            Start-Sleep -Milliseconds 500
        }
        if (-not $systemCard -or -not $nowPlayingCard) {
            throw 'Both own cards (System and Jetzt laeuft) are not visible. Pin both in medium size, close the picker, and run the script again.'
        }

        $board = [System.Windows.Automation.AutomationElement]::FromHandle($handle)
        foreach ($foreignName in @('Watchlist', 'Wetter', 'Sport', 'Verkehr', 'Fotos', 'Instant Play')) {
            if (Find-ElementByName $board $foreignName ([System.Windows.Automation.ControlType]::Group)) {
                throw ("Foreign card '{0}' is still visible." -f $foreignName)
            }
        }

        Start-Sleep -Seconds 2
        $bounds = [System.Windows.Forms.SystemInformation]::VirtualScreen
        $bitmap = [System.Drawing.Bitmap]::new($bounds.Width, $bounds.Height)
        try {
            $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
            $graphics.CopyFromScreen($bounds.Left, $bounds.Top, 0, 0, $bitmap.Size)
            $graphics.Dispose()
            $path = Join-Path $targetDirectory 'de-01-board.png'
            Save-Crop $bitmap $boardCrop $path
        }
        finally {
            $bitmap.Dispose()
        }
        Write-Host ("Saved {0}" -f $path)
    }
    finally {
        $cleanupErrors = New-Object System.Collections.Generic.List[string]
        try { Restore-SettingsWindow $settingsState } catch { $cleanupErrors.Add(("Settings: {0}" -f $_.Exception.Message)) | Out-Null }
        try { Restore-MovedWindows $chromeStates } catch { $cleanupErrors.Add(("Chrome: {0}" -f $_.Exception.Message)) | Out-Null }
        try { Restore-MovedWindows $otherStates } catch { $cleanupErrors.Add(("Other windows: {0}" -f $_.Exception.Message)) | Out-Null }
        try { Restore-MovedWindow $freebuffState } catch { $cleanupErrors.Add(("Freebuff: {0}" -f $_.Exception.Message)) | Out-Null }
        try { Show-DesktopIcons $icons } catch { $cleanupErrors.Add(("Desktop icons: {0}" -f $_.Exception.Message)) | Out-Null }
        if ($cleanupErrors.Count -gt 0) {
            throw ("Capture cleanup failed: {0}" -f ($cleanupErrors -join ' | '))
        }
    }
}

function Capture-Host {
    Write-Host 'Capturing de-06 (desktop host at a different volume).'
    Assert-CaptureDesktop
    $settingsState = Hide-SettingsWindow
    $chromeStates = Move-ChromeWindowsOffScreen
    $boardState = $null
    $boardWasVisible = $false
    $board = Get-BoardWindowHandle
    if ($board -ne [IntPtr]::Zero -and [StoreCaptureNative]::IsWindowVisible($board)) {
        $boardWasVisible = $true
        $boardState = Move-WindowOffScreen $board 'Widgets Board'
        Start-Sleep -Seconds 1
    }

    $icons = Hide-DesktopIcons
    $freebuffState = Move-FreebuffOffScreen
    $otherStates = Move-OtherWindowsOffScreen -KeepHost
    $slider = $null
    $originalVolume = $null
    try {
        $hostWindow = Find-WindowByTitle 'Eigene Widgets'
        if ($hostWindow -eq [IntPtr]::Zero) {
            $package = Get-AppxPackage -Name 'CustomWidgets.WidgetProvider' | Select-Object -First 1
            if (-not $package) { throw 'CustomWidgets.WidgetProvider is not installed.' }
            $exe = Join-Path $package.InstallLocation 'CustomWidgets.WidgetProvider.exe'
            Start-Process -FilePath $exe -WorkingDirectory $package.InstallLocation | Out-Null
            $deadline = (Get-Date).AddSeconds(10)
            while ((Get-Date) -lt $deadline -and $hostWindow -eq [IntPtr]::Zero) {
                Start-Sleep -Milliseconds 250
                $hostWindow = Find-WindowByTitle 'Eigene Widgets'
            }
        }
        if ($hostWindow -eq [IntPtr]::Zero) { throw 'No visible desktop host window named "Eigene Widgets".' }
        [StoreCaptureNative]::ShowWindow($hostWindow, 5) | Out-Null
        [StoreCaptureNative]::SetForegroundWindow($hostWindow) | Out-Null
        Start-Sleep -Seconds 2

        $hostUia = [System.Windows.Automation.AutomationElement]::FromHandle($hostWindow)
        if ($null -eq $hostUia) { throw 'UI Automation could not attach to the desktop host.' }
        $sliders = $hostUia.FindAll(
            [System.Windows.Automation.TreeScope]::Descendants,
            (New-Object System.Windows.Automation.PropertyCondition(
                [System.Windows.Automation.AutomationElement]::ControlTypeProperty,
                [System.Windows.Automation.ControlType]::Slider)))
        if ($sliders.Count -eq 0) { throw 'No volume slider found in the desktop host.' }
        $slider = $sliders[0].GetCurrentPattern([System.Windows.Automation.RangeValuePattern]::Pattern)
        $originalVolume = [int]$slider.Current.Value
        $slider.SetValue([double]$HostVolume)
        Start-Sleep -Milliseconds 800
        if ([int]$slider.Current.Value -ne $HostVolume) {
            throw ("Volume did not change to {0}." -f $HostVolume)
        }
        Write-Host ("Volume set from {0} to {1}." -f $originalVolume, $slider.Current.Value)

        $bounds = [System.Windows.Forms.SystemInformation]::VirtualScreen
        $bitmap = [System.Drawing.Bitmap]::new($bounds.Width, $bounds.Height)
        try {
            $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
            $graphics.CopyFromScreen($bounds.Left, $bounds.Top, 0, 0, $bitmap.Size)
            $graphics.Dispose()
            $path = Join-Path $targetDirectory 'de-06-lautstaerke.png'
            Save-Crop $bitmap $hostCrop $path
        }
        finally {
            $bitmap.Dispose()
        }
        Write-Host ("Saved {0}" -f $path)
    }
    finally {
        $cleanupErrors = New-Object System.Collections.Generic.List[string]
        if ($null -ne $slider -and $null -ne $originalVolume) {
            try {
                $slider.SetValue([double]$originalVolume)
                Start-Sleep -Milliseconds 500
                $restoredVolume = [int]$slider.Current.Value
                if ($restoredVolume -ne $originalVolume) {
                    throw ("expected {0}, got {1}" -f $originalVolume, $restoredVolume)
                }
                Write-Host ("Volume restored to {0}." -f $restoredVolume)
            }
            catch { $cleanupErrors.Add(("Volume: {0}" -f $_.Exception.Message)) | Out-Null }
        }
        if ($boardState) {
            try { Restore-MovedWindow $boardState } catch { $cleanupErrors.Add(("Board position: {0}" -f $_.Exception.Message)) | Out-Null }
            if ($boardWasVisible) {
                try {
                    [StoreCaptureNative]::ShowWindow($boardState.Handle, 5) | Out-Null
                    $deadline = (Get-Date).AddSeconds(2)
                    while ((Get-Date) -lt $deadline -and -not [StoreCaptureNative]::IsWindowVisible($boardState.Handle)) {
                        Start-Sleep -Milliseconds 100
                    }
                    if (-not [StoreCaptureNative]::IsWindowVisible($boardState.Handle)) {
                        throw 'The Widgets Board is still hidden after the capture.'
                    }
                    Write-Host 'Widgets Board visibility restored.'
                }
                catch { $cleanupErrors.Add(("Board visibility: {0}" -f $_.Exception.Message)) | Out-Null }
            }
        }
        try { Restore-SettingsWindow $settingsState } catch { $cleanupErrors.Add(("Settings: {0}" -f $_.Exception.Message)) | Out-Null }
        try { Restore-MovedWindows $chromeStates } catch { $cleanupErrors.Add(("Chrome: {0}" -f $_.Exception.Message)) | Out-Null }
        try { Restore-MovedWindows $otherStates } catch { $cleanupErrors.Add(("Other windows: {0}" -f $_.Exception.Message)) | Out-Null }
        try { Restore-MovedWindow $freebuffState } catch { $cleanupErrors.Add(("Freebuff: {0}" -f $_.Exception.Message)) | Out-Null }
        try { Show-DesktopIcons $icons } catch { $cleanupErrors.Add(("Desktop icons: {0}" -f $_.Exception.Message)) | Out-Null }
        if ($cleanupErrors.Count -gt 0) {
            throw ("Capture cleanup failed: {0}" -f ($cleanupErrors -join ' | '))
        }
    }
}

if ($Mode -eq 'All') {
    Assert-CaptureDesktop
    Test-FrozenFullFrames
}
if ($Mode -eq 'All' -or $Mode -eq 'Board') { Capture-Board }
if ($Mode -eq 'All' -or $Mode -eq 'Host') { Capture-Host }
Write-Host 'Store capture complete.'
