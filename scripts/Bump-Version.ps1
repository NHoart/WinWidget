[CmdletBinding()]
param(
    [Parameter(Position = 0)]
    [string]$Version,

    # Verifies all version sources (and the tag, if given) without changing them.
    [switch]$Check,

    # Checks the release tag (for example v1.2.8) against the manifest.
    [string]$Tag
)

$ErrorActionPreference = 'Stop'

# Windows PowerShell reads text files as ANSI by default, which would corrupt
# the German documentation when a version is written back. Be explicit.
$utf8 = [System.Text.UTF8Encoding]::new($false, $true)

$scriptRoot = $PSScriptRoot
if ([string]::IsNullOrEmpty($scriptRoot)) {
    $scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
}

$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $scriptRoot '..'))
$manifestPath = Join-Path $repoRoot 'src\WidgetProvider\Package.appxmanifest'
$appManifestPath = Join-Path $repoRoot 'src\WidgetProvider\app.manifest'
$readmePath = Join-Path $repoRoot 'README.md'
$storeReadmePath = Join-Path $repoRoot 'store\README.md'
$storeListingPath = Join-Path $repoRoot 'store\listing.md'
$screenshotGuidePath = Join-Path $repoRoot 'store\screenshots\README.md'
$releaseNotesPath = Join-Path $repoRoot '.github\windows-release-notes.md'

# The package manifest is the source of truth; the docs and the Win32 manifest
# repeat the version deliberately.
$manifestPattern = '(<Identity\b[^>]*?\bVersion=")(\d+\.\d+\.\d+\.\d+)(")'
$appManifestPattern = '(?i)(<assemblyIdentity\b[^>]*?\bversion=")(\d+\.\d+\.\d+\.\d+)(")'
$readmePattern = '(\|\s*App-Paket\s*\|\s*)(\d+\.\d+\.\d+\.\d+)(\s*\|)'
$storeReadmePattern = '(\|\s*Paketversion\s*\|\s*)(\d+\.\d+\.\d+\.\d+)(\s*\|)'

# Every file that repeats the package version. The check and the bump share
# this list, so adding a source is a one-line change.
$versionSources = @(
    @{ Path = $manifestPath; Pattern = $manifestPattern; Label = 'Package.appxmanifest'; Hint = 'the Identity version' },
    @{ Path = $appManifestPath; Pattern = $appManifestPattern; Label = 'app.manifest'; Hint = 'the assemblyIdentity version' },
    @{ Path = $readmePath; Pattern = $readmePattern; Label = 'README.md'; Hint = 'the App-Paket row' },
    @{ Path = $storeReadmePath; Pattern = $storeReadmePattern; Label = 'store/README.md'; Hint = 'the Paketversion row' }
)

# The version references for the person doing the upload live in one table
# inside the -Check block. Patterns stay ASCII: Windows PowerShell reads
# BOM-less scripts as ANSI and would otherwise compare a mangled umlaut
# against the UTF-8 documentation. The first-submission sentences become
# obsolete once that submission is live; remove them and their rows together.

function Find-VersionValue {
    param([string]$Path, [string]$Pattern)

    if (-not (Test-Path $Path)) {
        return [pscustomobject]@{ FileExists = $false; Value = $null; Count = 0 }
    }

    $hits = [regex]::Matches([System.IO.File]::ReadAllText($Path, $utf8), $Pattern)
    $value = if ($hits.Count -gt 0) { $hits[0].Groups[2].Value } else { $null }
    return [pscustomobject]@{ FileExists = $true; Value = $value; Count = $hits.Count }
}

function Read-VersionSource {
    param([string]$Path, [string]$Pattern, [string]$Label)

    $found = Find-VersionValue -Path $Path -Pattern $Pattern
    if (-not $found.FileExists) {
        throw "$Label not found at '$Path'."
    }

    if ($null -eq $found.Value) {
        throw "$Label has no version field."
    }

    if ($found.Count -gt 1) {
        throw "$Label has $($found.Count) version fields; expected exactly one."
    }

    return $found.Value
}

function Test-VersionReference {
    param([string]$Path, [string]$Pattern, [string]$Expected, [string]$Label)

    $found = Find-VersionValue -Path $Path -Pattern $Pattern
    if (-not $found.FileExists) {
        return "${Label}: file not found at '$Path'."
    }

    if ($null -eq $found.Value) {
        return "${Label}: the sentence with the version was not found."
    }

    if ($found.Count -gt 1) {
        return "${Label}: $($found.Count) matches; expected exactly one."
    }

    if ($found.Value -ne $Expected) {
        return "$Label says $($found.Value), the manifest has $Expected."
    }

    return $null
}

function Write-VersionSource {
    param([string]$Path, [string]$Pattern, [string]$TargetVersion)

    $text = [System.IO.File]::ReadAllText($Path, $utf8)
    $updated = [regex]::Replace($text, $Pattern, {
        param($match)
        $match.Groups[1].Value + $TargetVersion + $match.Groups[3].Value
    })

    [System.IO.File]::WriteAllText($Path, $updated, $utf8)
}

function Resolve-TargetVersion {
    param([string]$InputVersion)

    $match = [regex]::Match($InputVersion, '^(?<major>\d{1,5})\.(?<minor>\d{1,5})\.(?<build>\d{1,5})(?:\.(?<revision>\d{1,5}))?$')
    if (-not $match.Success) {
        throw "'$InputVersion' is not a version like 1.2.9 or 1.2.9.0."
    }

    $revision = $match.Groups['revision'].Value
    if ($revision -ne '' -and $revision -ne '0') {
        throw "The fourth part of '$InputVersion' must be 0 for the Store."
    }

    return "$($match.Groups['major'].Value).$($match.Groups['minor'].Value).$($match.Groups['build'].Value).0"
}

function Get-ShortVersion {
    param([string]$PackageVersion)

    return $PackageVersion -replace '\.0$', ''
}

$manifestVersion = Read-VersionSource -Path $manifestPath -Pattern $manifestPattern -Label 'The package manifest'

if ($Check) {
    $problems = @()

    if ($manifestVersion -notmatch '^\d{1,5}\.\d{1,5}\.\d{1,5}\.0$') {
        $problems += "Package.appxmanifest: version '$manifestVersion' must be <major>.<minor>.<build>.0."
    }

    foreach ($source in $versionSources) {
        $found = Find-VersionValue -Path $source.Path -Pattern $source.Pattern

        if (-not $found.FileExists) {
            $problems += "$($source.Label): file not found."
            continue
        }

        if ($found.Count -eq 0) {
            $problems += "$($source.Label): $($source.Hint) was not found."
            continue
        }

        if ($found.Count -gt 1) {
            $problems += "$($source.Label): $($found.Count) matches for $($source.Hint); expected exactly one."
            continue
        }

        if ($found.Value -ne $manifestVersion) {
            $problems += "$($source.Label): $($source.Hint) is $($found.Value), the manifest has $manifestVersion."
        }
    }

    $shortVersion = Get-ShortVersion -PackageVersion $manifestVersion
    $versionReferences = @(
        @{ Path = $screenshotGuidePath; Pattern = '(Eingereicht wird\s+)(\d+\.\d+\.\d+\.\d+)(\s*;)'; Expected = $manifestVersion; Label = 'store/screenshots/README.md: the submission version' },
        @{ Path = $screenshotGuidePath; Pattern = '(Erwartet:\s*`)(\d+\.\d+\.\d+\.\d+)(`)'; Expected = $manifestVersion; Label = 'store/screenshots/README.md: the expected installed version' },
        @{ Path = $screenshotGuidePath; Pattern = '(\[Release v)(\d+\.\d+\.\d+)(\])'; Expected = $shortVersion; Label = 'store/screenshots/README.md: the release link text' },
        @{ Path = $screenshotGuidePath; Pattern = '(releases/tag/v)(\d+\.\d+\.\d+)(\))'; Expected = $shortVersion; Label = 'store/screenshots/README.md: the release link URL' },
        @{ Path = $storeReadmePath; Pattern = '(die erste Einreichung ist\s+`)(\d+\.\d+\.\d+\.\d+)(`)'; Expected = $manifestVersion; Label = 'store/README.md: the first-submission version' },
        @{ Path = $storeReadmePath; Pattern = '(Einreichung \()(\d+\.\d+\.\d+)(\) gibt es)'; Expected = $shortVersion; Label = 'store/README.md: the first submission in "Was ist neu"' },
        @{ Path = $storeReadmePath; Pattern = '(listing are in German\. Version\s+)(\d+\.\d+\.\d+\.\d+)(\.)'; Expected = $manifestVersion; Label = 'store/README.md: the certification notes' },
        @{ Path = $storeListingPath; Pattern = '(Einreichung \()(\d+\.\d+\.\d+)(\) gibt es)'; Expected = $shortVersion; Label = 'store/listing.md: the first submission in "Was ist neu"' }
    )

    foreach ($reference in $versionReferences) {
        $problem = Test-VersionReference -Path $reference.Path -Pattern $reference.Pattern -Expected $reference.Expected -Label $reference.Label
        if ($problem) {
            $problems += $problem
        }
    }

    if (-not [string]::IsNullOrWhiteSpace($Tag)) {
        $tagMatch = [regex]::Match($Tag, '^v(?<major>\d{1,5})\.(?<minor>\d{1,5})\.(?<build>\d{1,5})$')
        if (-not $tagMatch.Success) {
            $problems += "The tag '$Tag' does not look like v<major>.<minor>.<build>."
        }
        else {
            $tagVersion = "$($tagMatch.Groups['major'].Value).$($tagMatch.Groups['minor'].Value).$($tagMatch.Groups['build'].Value).0"
            if ($tagVersion -ne $manifestVersion) {
                $problems += "The tag '$Tag' is $tagVersion, the manifest is $manifestVersion."
            }
        }
    }

    if ($problems.Count -gt 0) {
        Write-Host ''
        Write-Host 'The version sources are not consistent:' -ForegroundColor Red
        foreach ($problem in $problems) {
            Write-Host "  - $problem" -ForegroundColor Red
        }
        Write-Host ''
        exit 1
    }

    $tagNote = if ([string]::IsNullOrWhiteSpace($Tag)) { '' } else { ", tag $Tag" }
    $checkedSources = ($versionSources | ForEach-Object { $_.Label }) -join ', '
    Write-Host "Version check passed: $manifestVersion ($checkedSources, store/listing.md, store/screenshots/README.md$tagNote)." -ForegroundColor Green
    exit 0
}

if ([string]::IsNullOrWhiteSpace($Version)) {
    throw 'Pass a version like 1.2.9, or use -Check to verify the sources.'
}

$targetVersion = Resolve-TargetVersion -InputVersion $Version
if ([version]$targetVersion -le [version]$manifestVersion) {
    throw "The target $targetVersion must be higher than the current $manifestVersion."
}

$targetShortVersion = Get-ShortVersion -PackageVersion $targetVersion
$previousVersion = $manifestVersion

# Validate every write target before touching any of them: a pattern that no
# longer matches must fail the bump instead of reporting a success that leaves a
# file at the old version.
$writeTargets = $versionSources

foreach ($target in $writeTargets) {
    if (-not (Test-Path -LiteralPath $target.Path)) {
        throw "'$($target.Path)' not found. Nothing was changed."
    }

    $count = [regex]::Matches([System.IO.File]::ReadAllText($target.Path, $utf8), $target.Pattern).Count
    if ($count -ne 1) {
        throw "The version pattern matches $count times in '$($target.Path)'; expected exactly one. Nothing was changed."
    }
}

Write-Host "==> Bumping $previousVersion -> $targetVersion" -ForegroundColor Cyan
foreach ($target in $writeTargets) {
    Write-VersionSource -Path $target.Path -Pattern $target.Pattern -TargetVersion $targetVersion
}

if (-not (Select-String -Path $releaseNotesPath -Pattern "^### Neu in $([regex]::Escape($targetShortVersion))\s*$" -Quiet)) {
    Write-Host "Warning: add '### Neu in $targetShortVersion' with at least one bullet to '$releaseNotesPath'." -ForegroundColor Yellow
}

$listingPath = Join-Path $repoRoot 'store\listing.md'
if ((Test-Path $listingPath) -and (Select-String -Path $listingPath -Pattern ([regex]::Escape($previousVersion)) -Quiet)) {
    Write-Host "Warning: store\listing.md still mentions $previousVersion; update 'Was ist neu' from the release notes." -ForegroundColor Yellow
}

Write-Host ''
Write-Host "Version bumped: $targetVersion" -ForegroundColor Green
Write-Host 'Next: scripts\Check-ReleaseNotes.ps1, scripts\Build.ps1 -Store -Check, scripts\Build.ps1 -Store.'
