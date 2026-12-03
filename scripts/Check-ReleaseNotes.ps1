[CmdletBinding()]
param(
    # The short version (1.2.8). Defaults to the manifest version without .0.
    [string]$Version,

    # Writes the section as a Markdown body for the GitHub release.
    [string]$ExtractPath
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

# Windows PowerShell reads files as ANSI by default, which would garble the
# German text on its way into the release body. Decode UTF-8 explicitly.
$notes = [System.IO.File]::ReadAllText($releaseNotesPath, [System.Text.UTF8Encoding]::new($false, $true))
$heading = "### Neu in $Version"
$start = $notes.IndexOf($heading, [System.StringComparison]::Ordinal)

$problems = @()
$bullets = @()
$section = ''

if ($start -lt 0) {
    $problems += "No heading '$heading' in .github\windows-release-notes.md."
}
else {
    $rest = $notes.Substring($start + $heading.Length)
    $next = $rest.IndexOf('###', [System.StringComparison]::Ordinal)
    if ($next -ge 0) {
        $rest = $rest.Substring(0, $next)
    }

    $section = $rest.Trim()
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

if (-not [string]::IsNullOrWhiteSpace($ExtractPath)) {
    $target = [System.IO.Path]::GetFullPath($ExtractPath)
    $directory = Split-Path -Parent $target
    if (-not [string]::IsNullOrEmpty($directory)) {
        New-Item -ItemType Directory -Force -Path $directory | Out-Null
    }

    # UTF-8 without a BOM: gh writes the file into the release body verbatim.
    $markdown = "## Neu in $Version`n`n$section`n"
    [System.IO.File]::WriteAllText($target, $markdown, [System.Text.UTF8Encoding]::new($false))
    Write-Host "Release body written to $target." -ForegroundColor Green
}

exit 0
