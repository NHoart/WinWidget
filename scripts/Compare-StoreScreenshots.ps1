<#
.SYNOPSIS
    Read-only byte and RGB-pixel comparison of the archived Partner Center
    screenshots with the local German Store screenshots.

.DESCRIPTION
    Compares the six files in store\cleanvm\partner-center-2026-12-05\ with
    store\screenshots\de\. It asserts the documented SHA256 values, byte
    relationships and pixel counts of the frozen 2026-12-05 comparison.
    The script writes nothing and uploads nothing.

.PARAMETER PartnerCenterPath
    Folder with the archived Partner Center original bytes.

.PARAMETER ScreenshotsPath
    Folder with the local German screenshots.

.NOTES
    Windows PowerShell 5.1 only (System.Drawing). The expectations are frozen
    to the archived comparison; adjust the $cases table for a new screenshot set.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File scripts\Compare-StoreScreenshots.ps1
#>
#Requires -Version 5.1
[CmdletBinding()]
param(
    [string]$PartnerCenterPath,
    [string]$ScreenshotsPath
)

$ErrorActionPreference = 'Stop'

if ($PSVersionTable.PSEdition -eq 'Core') {
    throw 'Run this script with Windows PowerShell 5.1 (powershell.exe), not PowerShell 7 (pwsh): the System.Drawing pixel helper is only available there.'
}

$scriptRoot = $PSScriptRoot
if ([string]::IsNullOrEmpty($scriptRoot)) {
    $scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
}

$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $scriptRoot '..'))
if ([string]::IsNullOrEmpty($PartnerCenterPath)) {
    $PartnerCenterPath = Join-Path $repoRoot 'store\cleanvm\partner-center-2026-12-05'
}
if ([string]::IsNullOrEmpty($ScreenshotsPath)) {
    $ScreenshotsPath = Join-Path $repoRoot 'store\screenshots\de'
}

if (-not (Test-Path -LiteralPath $PartnerCenterPath -PathType Container)) {
    throw "Partner Center archive not found: '$PartnerCenterPath'."
}
if (-not (Test-Path -LiteralPath $ScreenshotsPath -PathType Container)) {
    throw "Local screenshot folder not found: '$ScreenshotsPath'."
}

Add-Type -AssemblyName System.Drawing
if (-not ('StoreScreenshotPixelComparer' -as [type])) {
    Add-Type -TypeDefinition @'
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

public static class StoreScreenshotPixelComparer
{
    // Returns the number of pixels with equal RGB values, or -1 when the
    // dimensions differ. Alpha is ignored, matching the archived comparison.
    public static long CountEqualRgb(
        string leftPath,
        string rightPath,
        out int leftWidth,
        out int leftHeight,
        out int rightWidth,
        out int rightHeight)
    {
        using (var left = new Bitmap(leftPath))
        using (var right = new Bitmap(rightPath))
        {
            leftWidth = left.Width;
            leftHeight = left.Height;
            rightWidth = right.Width;
            rightHeight = right.Height;
            if (leftWidth != rightWidth || leftHeight != rightHeight)
            {
                return -1;
            }

            var rect = new Rectangle(0, 0, leftWidth, leftHeight);
            var leftData = left.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            var rightData = right.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                int stride = leftData.Stride;
                var leftBytes = new byte[stride * leftHeight];
                var rightBytes = new byte[stride * leftHeight];
                Marshal.Copy(leftData.Scan0, leftBytes, 0, leftBytes.Length);
                Marshal.Copy(rightData.Scan0, rightBytes, 0, rightBytes.Length);

                long equal = 0;
                for (int y = 0; y < leftHeight; y++)
                {
                    int row = y * stride;
                    for (int x = 0; x < leftWidth; x++)
                    {
                        int i = row + (x * 4);
                        if (leftBytes[i] == rightBytes[i] &&
                            leftBytes[i + 1] == rightBytes[i + 1] &&
                            leftBytes[i + 2] == rightBytes[i + 2])
                        {
                            equal++;
                        }
                    }
                }
                return equal;
            }
            finally
            {
                left.UnlockBits(leftData);
                right.UnlockBits(rightData);
            }
        }
    }
}
'@ -ReferencedAssemblies System.Drawing
}

function Get-Sha256 {
    param([string]$Path)
    return (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash.ToLowerInvariant()
}

# Keep this table in sync with 2026-12-05-partner-center-vergleich.md.
$cases = @(
    [pscustomobject]@{ Slot = 1; File = 'de-01-board.png'; OriginalSha = '9a8cff29b639db74f54aad2607228302378ed6d0c8099a7cd79438fd14d78451'; LocalSha = 'c65f36870274495189fd763bf567cb4436cd800964be08e523cfe1c775db298d'; Expected = 'different'; EqualPixels = 0 }
    [pscustomobject]@{ Slot = 2; File = 'de-02-jetzt-laeuft.png'; OriginalSha = '4f3dfeeb38d924b182399b675ea26c407efd6cedc63a34e8c3cf9e0e3c9c3666'; LocalSha = '960f32aa5a785a29c5b31aa92bf006122058e1d5b8104986d9bc4eb5572dddc6'; Expected = 'dimensions'; EqualPixels = $null }
    [pscustomobject]@{ Slot = 3; File = 'de-03-system.png'; OriginalSha = 'ba9ac6ca9215cadfbc8615166fecded64d952d6bb00d9f7feb0b6f5ab5e3243d'; LocalSha = 'e9c4c3a918aafd1d736b99a83fa329e5512cb0007ba2a7c0b1e8d3eba6577bfe'; Expected = 'different'; EqualPixels = 2 }
    [pscustomobject]@{ Slot = 4; File = 'de-04-sperrbildschirm.png'; OriginalSha = '4f3dfeeb38d924b182399b675ea26c407efd6cedc63a34e8c3cf9e0e3c9c3666'; LocalSha = '4f3dfeeb38d924b182399b675ea26c407efd6cedc63a34e8c3cf9e0e3c9c3666'; Expected = 'same'; EqualPixels = $null }
    [pscustomobject]@{ Slot = 5; File = 'de-05-desktop-host.png'; OriginalSha = '798e5959984dc541db8589f3efd57636d3f4352233177fe8e696fa2bb0c426b1'; LocalSha = '1fa8f55b06b3c073986c6c1b269cb2367a10b952981b6d1015ca05b2d4beb0b3'; Expected = 'different'; EqualPixels = 2 }
    [pscustomobject]@{ Slot = 6; File = 'de-06-lautstaerke.png'; OriginalSha = '6b095a2c53bef312c22d1aabc7273fa3dcf58b4c07c1d0441ed1d54dba1a0956'; LocalSha = '3702056e0a440e95c003b976ee1b5bbf24e688b1856d18b644b1f057dabeb517'; Expected = 'different'; EqualPixels = 2 }
)

$failures = 0
Write-Output "Partner Center originals: $PartnerCenterPath"
Write-Output "Local screenshots:        $ScreenshotsPath"
Write-Output ''

foreach ($case in $cases) {
    $originalPath = Join-Path $PartnerCenterPath $case.File
    $localPath = Join-Path $ScreenshotsPath $case.File
    $missing = @()
    if (-not (Test-Path -LiteralPath $originalPath -PathType Leaf)) { $missing += $originalPath }
    if (-not (Test-Path -LiteralPath $localPath -PathType Leaf)) { $missing += $localPath }
    if ($missing.Count -gt 0) {
        Write-Output ("{0}  {1,-28}  MISSING: {2}" -f $case.Slot, $case.File, ($missing -join ', '))
        $failures++
        continue
    }

    $originalHash = Get-Sha256 -Path $originalPath
    $localHash = Get-Sha256 -Path $localPath
    $sameBytes = $originalHash -eq $localHash
    $hashesMatch = ($originalHash -eq $case.OriginalSha) -and ($localHash -eq $case.LocalSha)
    $originalBytes = (Get-Item -LiteralPath $originalPath).Length
    $localBytes = (Get-Item -LiteralPath $localPath).Length

    [int]$originalWidth = 0
    [int]$originalHeight = 0
    [int]$localWidth = 0
    [int]$localHeight = 0
    $equalPixels = [StoreScreenshotPixelComparer]::CountEqualRgb(
        $originalPath,
        $localPath,
        [ref]$originalWidth,
        [ref]$originalHeight,
        [ref]$localWidth,
        [ref]$localHeight)
    $sameDimensions = $equalPixels -ge 0

    $diffText = 'n/a'
    $equalText = 'n/a'
    if ($sameDimensions) {
        $totalPixels = [long]$originalWidth * [long]$originalHeight
        $equalText = $equalPixels.ToString()
        $diff = (($totalPixels - $equalPixels) / [double]$totalPixels) * 100.0
        $diffText = $diff.ToString('0.0000', [System.Globalization.CultureInfo]::InvariantCulture) + '%'
    }

    $matchesExpected = $hashesMatch
    if ($case.Expected -eq 'same') {
        $matchesExpected = $matchesExpected -and $sameBytes -and $sameDimensions -and ($equalPixels -eq ([long]$originalWidth * [long]$originalHeight))
    }
    elseif ($case.Expected -eq 'different') {
        $matchesExpected = $matchesExpected -and (-not $sameBytes) -and $sameDimensions -and ($equalPixels -eq $case.EqualPixels)
    }
    elseif ($case.Expected -eq 'dimensions') {
        $matchesExpected = $matchesExpected -and (-not $sameBytes) -and (-not $sameDimensions) -and ($equalPixels -eq -1)
    }
    if (-not $matchesExpected) { $failures++ }

    Write-Output ("{0}  {1,-28}  bytes={2}  hashes={3}  size={4}x{5} vs {6}x{7}  equalPixels={8}  different={9}  expected={10}  {11}" -f `
        $case.Slot, $case.File,
        $(if ($sameBytes) { 'same' } else { 'different' }),
        $(if ($hashesMatch) { 'ok' } else { 'MISMATCH' }),
        $originalWidth, $originalHeight, $localWidth, $localHeight,
        $equalText, $diffText, $case.Expected,
        $(if ($matchesExpected) { 'ok' } else { 'MISMATCH' }))
    Write-Verbose ("sha256 original={0} ({1} bytes)" -f $originalHash, $originalBytes)
    Write-Verbose ("sha256 local   ={0} ({1} bytes)" -f $localHash, $localBytes)
}

Write-Output ''
if ($failures -gt 0) {
    Write-Output "Result: $failures of $($cases.Count) pairs do not match the documented comparison."
    exit 1
}
Write-Output "Result: $($cases.Count) of $($cases.Count) pairs match the documented comparison (read-only)."
exit 0
