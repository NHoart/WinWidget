<#
.SYNOPSIS
    Captures the medium System widget in the Windows Widgets Board for the
    three-value and four-value layouts.

.DESCRIPTION
    Writes the value selection, restarts only the board's provider (a running
    desktop host is left alone), opens the board and captures it for each value
    count. The previous selection is restored and the board is closed.

    Review the PNGs: four values show four rings, the battery state and GPU
    memory as "x GB"; three values show three rings, GPU memory as "x GB VRAM"
    and no battery. Four values need a battery; without one the script skips
    that capture. Prerequisites and the recovery hint for a missing System card
    are in CONTRIBUTING.md ("Live board check").

.PARAMETER Values
    Value counts to capture, in order. Default: 4, 3. Four values need a
    battery; without one only the three-value layout is captured.

.PARAMETER OutputDirectory
    Directory for the PNGs and the settings backup. Relative paths resolve
    against the repository root. Default: artifacts\board-check.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File .\scripts\Test-BoardRendering.ps1

.NOTES
    Needs an interactive desktop; the board takes the foreground. The previous
    selection is kept in system-widget.before.json. If the board shows no
    System card, pin it via + > Eigene Widgets > System (medium); the script
    stops with that hint. Not part of CI.
#>
[CmdletBinding()]
param(
    [ValidateSet(3, 4)]
    [int[]]$Values = @(4, 3),

    [string]$OutputDirectory
)

$ErrorActionPreference = 'Stop'

$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$settingsPath = Join-Path $env:LOCALAPPDATA 'CustomWidgets\system-widget.json'

if ([string]::IsNullOrWhiteSpace($OutputDirectory)) {
    $OutputDirectory = Join-Path $repoRoot 'artifacts\board-check'
}
elseif (-not [System.IO.Path]::IsPathRooted($OutputDirectory)) {
    $OutputDirectory = Join-Path $repoRoot $OutputDirectory
}

$OutputDirectory = [System.IO.Path]::GetFullPath($OutputDirectory)
New-Item -ItemType Directory -Force -Path $OutputDirectory | Out-Null

Add-Type -AssemblyName System.Drawing

if (-not ('BoardRendering.Native' -as [type])) {
    Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;

namespace BoardRendering
{
    public static class Native
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr FindWindow(string lpClassName, IntPtr lpWindowName);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetSystemPowerStatus(out SYSTEM_POWER_STATUS status);

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SYSTEM_POWER_STATUS
        {
            public byte ACLineStatus;
            public byte BatteryFlag;
            public byte BatteryLifePercent;
            public byte SystemStatusFlag;
            public uint BatteryLifeTime;
            public uint BatteryFullLifeTime;
        }
    }
}
'@
}

function Get-BoardWindow {
    $handle = [BoardRendering.Native]::FindWindow('WindowsDashboard', [IntPtr]::Zero)
    if ($handle -eq [IntPtr]::Zero) {
        return [IntPtr]::Zero
    }

    if (-not [BoardRendering.Native]::IsWindowVisible($handle)) {
        return [IntPtr]::Zero
    }

    $cloaked = 0
    $result = [BoardRendering.Native]::DwmGetWindowAttribute($handle, 14, [ref]$cloaked, 4)
    if ($result -eq 0 -and $cloaked -ne 0) {
        return [IntPtr]::Zero
    }

    return $handle
}

function Wait-BoardState([bool]$Visible, [int]$TimeoutSeconds = 15) {
    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    while ((Get-Date) -lt $deadline) {
        $handle = Get-BoardWindow
        if (($handle -ne [IntPtr]::Zero) -eq $Visible) {
            return $handle
        }

        Start-Sleep -Milliseconds 200
    }

    return Get-BoardWindow
}

function Send-WinW {
    [BoardRendering.Native]::keybd_event(0x5B, 0, 0, [UIntPtr]::Zero)
    [BoardRendering.Native]::keybd_event(0x57, 0, 0, [UIntPtr]::Zero)
    Start-Sleep -Milliseconds 40
    [BoardRendering.Native]::keybd_event(0x57, 0, 2, [UIntPtr]::Zero)
    [BoardRendering.Native]::keybd_event(0x5B, 0, 2, [UIntPtr]::Zero)
}

function Close-Board {
    if ((Get-BoardWindow) -eq [IntPtr]::Zero) {
        return
    }

    Send-WinW
    if ((Wait-BoardState $false 10) -ne [IntPtr]::Zero) {
        throw 'The Widgets Board did not close. Close it once with Win+W and run the script again.'
    }
}

function Get-BoardProviderProcesses {
    Get-CimInstance Win32_Process -Filter "Name='CustomWidgets.WidgetProvider.exe'" -ErrorAction SilentlyContinue |
        Where-Object { $_.CommandLine -match '-RegisterProcessAsComServer|-Embedding' }
}

function Stop-BoardProvider {
    $providers = @(Get-BoardProviderProcesses)
    foreach ($provider in $providers) {
        Stop-Process -Id $provider.ProcessId -Force -ErrorAction SilentlyContinue
    }

    if ($providers.Count -gt 0) {
        Start-Sleep -Milliseconds 500
    }
}

function Test-BatteryPresent {
    $status = [BoardRendering.Native+SYSTEM_POWER_STATUS]::new()
    if (-not [BoardRendering.Native]::GetSystemPowerStatus([ref]$status)) {
        # SystemMetricsService keeps Unknown when the probe fails, and Unknown
        # still shows the battery tile.
        return $true
    }

    # Same rule as SystemMetricsService.IsBatteryPresent: 128 means no
    # battery; 255 is unknown and still shows the battery tile.
    return $status.BatteryFlag -eq 255 -or ($status.BatteryFlag -band 128) -eq 0
}

function Set-ValueSelection([int]$Count) {
    # The four-value layout is CPU, RAM, GPU and the battery; the three-value
    # layout hides the battery, so it also works on devices without one.
    $selection = [ordered]@{
        ShowCpu     = $true
        ShowRam     = $true
        ShowGpu     = $true
        ShowBattery = ($Count -eq 4)
    }

    $json = $selection | ConvertTo-Json
    [System.IO.File]::WriteAllText($settingsPath, $json, [System.Text.UTF8Encoding]::new($false))
}

function Restore-Settings([byte[]]$Bytes) {
    if ($null -ne $Bytes) {
        [System.IO.File]::WriteAllBytes($settingsPath, $Bytes)
    }
    elseif (Test-Path -LiteralPath $settingsPath) {
        Remove-Item -LiteralPath $settingsPath -Force
    }
}

function Open-Board {
    if ((Get-BoardWindow) -ne [IntPtr]::Zero) {
        throw 'The Widgets Board is still open; close it before opening it again.'
    }

    Send-WinW
    $handle = Wait-BoardState $true 20
    if ($handle -eq [IntPtr]::Zero) {
        throw 'The Widgets Board did not open. Press Win+W once and run the script again.'
    }

    $providerDeadline = (Get-Date).AddSeconds(20)
    while (-not (Get-BoardProviderProcesses) -and (Get-Date) -lt $providerDeadline) {
        Start-Sleep -Milliseconds 250
    }

    if (-not (Get-BoardProviderProcesses)) {
        Write-Host "Provider log: $env:LOCALAPPDATA\CustomWidgets\logs\provider.log"
        throw 'The Widgets Board did not start the widget provider. Pin the System widget in medium size to the board (+ > Eigene Widgets > System) and run the script again.'
    }

    # Provider start, first measurement (CPU/GPU use 500 ms) and the board
    # animation need a moment before the card shows final values.
    Start-Sleep -Seconds 7
    return $handle
}

function Save-BoardCapture([IntPtr]$Handle, [string]$Path) {
    if ((Get-BoardWindow) -eq [IntPtr]::Zero) {
        throw 'The Widgets Board closed before the capture.'
    }

    $rect = [BoardRendering.Native+RECT]::new()
    if (-not [BoardRendering.Native]::GetWindowRect($Handle, [ref]$rect)) {
        throw 'Could not read the board window rectangle.'
    }

    $width = $rect.Right - $rect.Left
    $height = $rect.Bottom - $rect.Top
    if ($width -lt 400 -or $height -lt 400) {
        throw "Unexpected board window size ${width}x${height}."
    }

    $bitmap = [System.Drawing.Bitmap]::new($width, $height)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    try {
        $graphics.CopyFromScreen($rect.Left, $rect.Top, 0, 0, $bitmap.Size)
        $bitmap.Save($Path, [System.Drawing.Imaging.ImageFormat]::Png)
    }
    finally {
        $graphics.Dispose()
        $bitmap.Dispose()
    }
}

$package = Get-AppxPackage -Name 'CustomWidgets.WidgetProvider' -ErrorAction SilentlyContinue |
    Select-Object -First 1
if (-not $package) {
    throw 'The app is not installed. Run scripts\Build.ps1 and scripts\Install.ps1 first.'
}

if ($Values.Count -eq 0) {
    throw 'Specify at least one value count (3 or 4).'
}

$batteryAvailable = Test-BatteryPresent
if (-not $batteryAvailable -and ($Values -contains 4)) {
    $Values = @($Values | Where-Object { $_ -ne 4 })
    Write-Warning 'No battery found; skipping the four-value layout (CPU, RAM, GPU, Akku).'
}

if ($Values.Count -eq 0) {
    throw 'The four-value layout needs a battery; without one only the three-value layout is available.'
}

$manifestPath = Join-Path $repoRoot 'src\WidgetProvider\Package.appxmanifest'
if (Test-Path -LiteralPath $manifestPath) {
    $manifestXml = [xml](Get-Content -LiteralPath $manifestPath -Raw)
    $manifestVersion = [version]$manifestXml.Package.Identity.Version
    if ($package.Version -ne $manifestVersion) {
        Write-Warning "Installed version $($package.Version) differs from the repository ($manifestVersion). Build and install the current tree first."
    }
}

$settingsDirectory = Split-Path -Parent $settingsPath
if (-not (Test-Path -LiteralPath $settingsDirectory)) {
    New-Item -ItemType Directory -Force -Path $settingsDirectory | Out-Null
}

$originalSettings = $null
if (Test-Path -LiteralPath $settingsPath) {
    $originalSettings = [System.IO.File]::ReadAllBytes($settingsPath)
}

$settingsBackupPath = Join-Path $OutputDirectory 'system-widget.before.json'
if ($null -ne $originalSettings) {
    [System.IO.File]::WriteAllBytes($settingsBackupPath, $originalSettings)
}
elseif (Test-Path -LiteralPath $settingsBackupPath) {
    Remove-Item -LiteralPath $settingsBackupPath -Force
}

Write-Host 'System widget board check'
Write-Host "  Package: $($package.Version)"
Write-Host "  Output:  $OutputDirectory"
Write-Host '  The board takes the foreground; do not interact until the check finishes.'

# A failed run must not leave screenshots from an earlier run that look like
# the result of this one.
foreach ($name in @('system-4values.png', 'system-3values.png')) {
    $stalePath = Join-Path $OutputDirectory $name
    if (Test-Path -LiteralPath $stalePath) {
        Remove-Item -LiteralPath $stalePath -Force
    }
}

try {
    foreach ($count in $Values) {
        Write-Host "==> Capturing the $count-value layout"

        Close-Board
        Set-ValueSelection $count
        Stop-BoardProvider

        $handle = Open-Board
        $path = Join-Path $OutputDirectory "system-$($count)values.png"
        Save-BoardCapture $handle $path

        Write-Host "    Saved $path"
    }
}
finally {
    $boardClosed = $false
    try {
        Close-Board
        $boardClosed = $true
    }
    catch {
        Write-Warning "Could not close the Widgets Board: $($_.Exception.Message)"
    }

    Restore-Settings $originalSettings

    # Killing the provider while the board still shows the card can make the
    # board drop the pinned widget. Only stop it once the board is closed.
    if ($boardClosed) {
        Stop-BoardProvider
    }
    else {
        Write-Warning 'The widget provider was left running because the board is still open.'
    }
}

Write-Host ''
Write-Host 'Review: 4 values = four rings + battery state + "x GB"; 3 values = three rings + "x GB VRAM", no battery.'
Write-Host 'The previous value selection has been restored.'
