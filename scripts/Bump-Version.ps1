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

# Every place that repeats the package version. The bump rewrites the primary
# sources; the prose references for the person doing the upload are maintained
# by hand and only checked. Patterns stay ASCII: Windows PowerShell reads
# BOM-less scripts as ANSI and would otherwise compare a mangled umlaut against
# the UTF-8 documentation. Sentences about Submission 1 are historical: the
# first submitted package remains 1.3.1, so they are pinned instead of following
# the manifest. Remove a pinned sentence and its row together when the history
# is retired.
$versionSources = @(
    @{ Path = $manifestPath; Pattern = $manifestPattern; Label = 'Package.appxmanifest'; Hint = 'the Identity version'; Primary = $true; Short = $false },
    @{ Path = $appManifestPath; Pattern = $appManifestPattern; Label = 'app.manifest'; Hint = 'the assemblyIdentity version'; Primary = $true; Short = $false },
    @{ Path = $readmePath; Pattern = $readmePattern; Label = 'README.md'; Hint = 'the App-Paket row'; Primary = $true; Short = $false },
    @{ Path = $storeReadmePath; Pattern = $storeReadmePattern; Label = 'store/README.md'; Hint = 'the Paketversion row'; Primary = $true; Short = $false },
    @{ Path = $screenshotGuidePath; Pattern = '(Eingereicht wird\s+)(\d+\.\d+\.\d+\.\d+)(\s*;)'; Label = 'store/screenshots/README.md: the submission version'; Primary = $false; Short = $false },
    @{ Path = $screenshotGuidePath; Pattern = '(Erwartet:\s*`)(\d+\.\d+\.\d+\.\d+)(`)'; Label = 'store/screenshots/README.md: the expected installed version'; Primary = $false; Short = $false },
    @{ Path = $screenshotGuidePath; Pattern = '(\[Release v)(\d+\.\d+\.\d+)(\])'; Label = 'store/screenshots/README.md: the release link text'; Primary = $false; Short = $true },
    @{ Path = $screenshotGuidePath; Pattern = '(releases/tag/v)(\d+\.\d+\.\d+)(\))'; Label = 'store/screenshots/README.md: the release link URL'; Primary = $false; Short = $true },
    @{ Path = $storeReadmePath; Pattern = '(die erste eingereichte Paketversion war\s+`)(\d+\.\d+\.\d+\.\d+)(`)'; Label = 'store/README.md: the first submitted package version'; Primary = $false; Short = $false; Pinned = '1.3.1.0' },
    @{ Path = $storeReadmePath; Pattern = '(Einreichung \()(\d+\.\d+\.\d+)(\) gibt es)'; Label = 'store/README.md: the first submission in "Was ist neu"'; Primary = $false; Short = $true; Pinned = '1.3.1' },
    @{ Path = $storeReadmePath; Pattern = '(listing are in German\. Version\s+)(\d+\.\d+\.\d+\.\d+)(\.)'; Label = 'store/README.md: the certification notes'; Primary = $false; Short = $false },
    @{ Path = $storeListingPath; Pattern = '(Einreichung \()(\d+\.\d+\.\d+)(\) gibt es)'; Label = 'store/listing.md: the first submission in "Was ist neu"'; Primary = $false; Short = $true; Pinned = '1.3.1' }
)

function Find-VersionValue {
    param([string]$Path, [string]$Pattern)

    if (-not (Test-Path $Path)) {
        return [pscustomobject]@{ FileExists = $false; Value = $null; Count = 0; Values = @() }
    }

    $hits = [regex]::Matches([System.IO.File]::ReadAllText($Path, $utf8), $Pattern)
    $values = @($hits | ForEach-Object { $_.Groups[2].Value })
    $value = if ($values.Count -gt 0) { $values[0] } else { $null }
    return [pscustomobject]@{ FileExists = $true; Value = $value; Count = $hits.Count; Values = $values }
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

    $shortVersion = Get-ShortVersion -PackageVersion $manifestVersion

    foreach ($source in $versionSources) {
        $found = Find-VersionValue -Path $source.Path -Pattern $source.Pattern

        if ($source.Primary) {
            if (-not $found.FileExists) {
                $problems += "$($source.Label): file not found."
            }
            elseif ($found.Count -eq 0) {
                $problems += "$($source.Label): $($source.Hint) was not found."
            }
            elseif ($found.Count -gt 1) {
                $problems += "$($source.Label): $($found.Count) matches for $($source.Hint) ($($found.Values -join ', ')); expected exactly one."
            }
            elseif ($found.Value -ne $manifestVersion) {
                $problems += "$($source.Label): $($source.Hint) is $($found.Value), the manifest has $manifestVersion."
            }

            continue
        }

        $expected = if ($source.Pinned) { $source.Pinned } elseif ($source.Short) { $shortVersion } else { $manifestVersion }

        if (-not $found.FileExists) {
            $problems += "$($source.Label): file not found at '$($source.Path)'."
        }
        elseif ($found.Count -eq 0) {
            $problems += "$($source.Label): the sentence with the version was not found."
        }
        elseif ($found.Count -gt 1) {
            $problems += "$($source.Label): $($found.Count) matches ($($found.Values -join ', ')); expected exactly one."
        }
        elseif ($found.Value -ne $expected) {
            if ($source.Pinned) {
                $problems += "$($source.Label) says $($found.Value), the historical sentence needs $expected."
            }
            else {
                $problems += "$($source.Label) says $($found.Value), the manifest has $expected."
            }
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
    $checkedSources = (($versionSources | Where-Object { $_.Primary } | ForEach-Object { $_.Label }) -join ', ')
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
$primarySources = @($versionSources | Where-Object { $_.Primary })

foreach ($source in $primarySources) {
    $found = Find-VersionValue -Path $source.Path -Pattern $source.Pattern
    if (-not $found.FileExists) {
        throw "'$($source.Path)' not found. Nothing was changed."
    }

    if ($found.Count -ne 1) {
        $foundValues = if ($found.Count -gt 0) { " ($($found.Values -join ', '))" } else { '' }
        throw "The version pattern matches $($found.Count) times in '$($source.Path)'$foundValues; expected exactly one. Nothing was changed."
    }
}

Write-Host "==> Bumping $previousVersion -> $targetVersion" -ForegroundColor Cyan
foreach ($source in $primarySources) {
    Write-VersionSource -Path $source.Path -Pattern $source.Pattern -TargetVersion $targetVersion
}

if (-not (Select-String -Path $releaseNotesPath -Pattern "^### Neu in $([regex]::Escape($targetShortVersion))\s*$" -Quiet)) {
    Write-Host "Warning: add '### Neu in $targetShortVersion' with at least one bullet to '$releaseNotesPath'." -ForegroundColor Yellow
}

if ((Test-Path $storeListingPath) -and (Select-String -Path $storeListingPath -Pattern ([regex]::Escape($previousVersion)) -Quiet)) {
    Write-Host "Warning: store\listing.md still mentions $previousVersion; update 'Was ist neu' from the release notes." -ForegroundColor Yellow
}

Write-Host ''
Write-Host "Version bumped: $targetVersion" -ForegroundColor Green
Write-Host 'Next: scripts\Check-ReleaseNotes.ps1, scripts\Build.ps1 -Store -Check, scripts\Build.ps1 -Store.'
