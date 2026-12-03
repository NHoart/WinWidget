[CmdletBinding()]
param(
    # The short version (1.2.8). Defaults to the manifest version without .0.
    [string]$Version
)

$ErrorActionPreference = 'Stop'

$scriptRoot = $PSScriptRoot
if ([string]::IsNullOrEmpty($scriptRoot)) {
    $scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
}

$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $scriptRoot '..'))
$manifestPath = Join-Path $repoRoot 'src\WidgetProvider\Package.appxmanifest'
$releaseNotesPath = Join-Path $repoRoot '.github\windows-release-notes.md'
$manifestPattern = '(<Identity\b[^>]*?\bVersion=")(\d+\.\d+\.\d+\.\d+)(")'

if ([string]::IsNullOrWhiteSpace($Version)) {
    if (-not (Test-Path $manifestPath)) {
        throw "The package manifest not found at '$manifestPath'."
    }

    $manifestVersion = [regex]::Match((Get-Content -Path $manifestPath -Raw), $manifestPattern).Groups[2].Value
    if ([string]::IsNullOrEmpty($manifestVersion)) {
        throw "The package manifest has no Identity Version."
    }

    $Version = $manifestVersion -replace '\.0$', ''
}

if (-not (Test-Path $releaseNotesPath)) {
    throw "Release notes not found at '$releaseNotesPath'."
}

$notes = Get-Content -Path $releaseNotesPath -Raw
$heading = "### Neu in $Version"
$start = $notes.IndexOf($heading, [System.StringComparison]::Ordinal)

$problems = @()
$bullets = @()

if ($start -lt 0) {
    $problems += "No heading '$heading' in .github\windows-release-notes.md."
}
else {
    $rest = $notes.Substring($start + $heading.Length)
    $next = $rest.IndexOf('###', [System.StringComparison]::Ordinal)
    if ($next -ge 0) {
        $rest = $rest.Substring(0, $next)
    }

    $bullets = @($rest -split "`n" | Where-Object { $_.TrimStart().StartsWith('- ') })
    if ($bullets.Count -eq 0) {
        $problems += "The section '$heading' needs at least one bullet."
    }
}

if ($problems.Count -gt 0) {
    Write-Host ''
    Write-Host 'The release notes are not ready:' -ForegroundColor Red
    foreach ($problem in $problems) {
        Write-Host "  - $problem" -ForegroundColor Red
    }
    Write-Host ''
    exit 1
}

Write-Host "Release notes for ${Version}: ok ($($bullets.Count) bullets)." -ForegroundColor Green
