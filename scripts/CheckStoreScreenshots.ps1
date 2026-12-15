[CmdletBinding()]
param(
    # Default: store\screenshots.
    [string]$ScreenshotsPath,

    # Optional: also compare the set with the live Store listing.
    [string]$StoreId,

    # Windows builds without lock screen widgets cannot provide motif 04.
    [switch]$SkipLockScreen
)

$ErrorActionPreference = 'Stop'

$scriptRoot = $PSScriptRoot
if ([string]::IsNullOrEmpty($scriptRoot)) {
    $scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
}

$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $scriptRoot '..'))
$storeConfigPath = Join-Path $repoRoot 'store\store.config.json'

if ([string]::IsNullOrEmpty($ScreenshotsPath)) {
    $ScreenshotsPath = Join-Path $repoRoot 'store\screenshots'
}

# Keep this list in sync with store\screenshots\README.md.
$minimumWidth = 1366
$minimumHeight = 768
$maximumWidth = 3840
$maximumHeight = 2160
$maximumBytes = 50MB
$motifs = @(
    '01-board',
    '02-jetzt-laeuft',
    '03-system',
    '04-sperrbildschirm',
    '05-desktop-host',
    '06-lautstaerke'
)

if ($SkipLockScreen) {
    $motifs = @($motifs | Where-Object { $_ -ne '04-sperrbildschirm' })
}

function Get-PngSize {
    param([string]$Path)

    $bytes = [System.IO.File]::ReadAllBytes($Path)
    if ($bytes.Length -lt 24 -or
        $bytes[0] -ne 0x89 -or $bytes[1] -ne 0x50 -or
        $bytes[2] -ne 0x4E -or $bytes[3] -ne 0x47) {
        throw "Not a PNG file: '$Path'."
    }

    # Shifting [byte] values would stay byte-sized and truncate the dimensions.
    $width = ([int]$bytes[16] * 16777216) + ([int]$bytes[17] * 65536) + ([int]$bytes[18] * 256) + [int]$bytes[19]
    $height = ([int]$bytes[20] * 16777216) + ([int]$bytes[21] * 65536) + ([int]$bytes[22] * 256) + [int]$bytes[23]
    return [pscustomobject]@{ Width = $width; Height = $height }
}

if (-not (Test-Path $storeConfigPath)) {
    throw "Store configuration not found at '$storeConfigPath'."
}

$config = Get-Content -Path $storeConfigPath -Raw | ConvertFrom-Json

# The screenshots show the app UI, so the local folders follow the package
# languages. The live comparison covers every Store listing language; an
# additional listing language such as en-US reuses the German screenshots
# because the UI is German.
$packageLanguages = @($config.packageLanguages | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
if ($packageLanguages.Count -eq 0) {
    throw 'store.config.json: packageLanguages is empty.'
}

$listingLanguages = @($config.listingLanguages | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
if ($listingLanguages.Count -eq 0) {
    throw 'store.config.json: listingLanguages is empty.'
}

$problems = @()

foreach ($language in $packageLanguages) {
    $short = $language.Split('-')[0].ToLowerInvariant()
    $folder = Join-Path $ScreenshotsPath $short

    if (-not (Test-Path $folder)) {
        $problems += "Missing folder '$folder' for the listing language '$language'."
        continue
    }

    foreach ($motif in $motifs) {
        $fileName = "$short-$motif.png"
        $filePath = Join-Path $folder $fileName
        if (-not (Test-Path $filePath)) {
            $problems += "Missing screenshot '$filePath'."
            continue
        }

        try {
            $size = Get-PngSize -Path $filePath
        }
        catch {
            $problems += "'$fileName' is not a readable PNG: $($_.Exception.Message)"
            continue
        }

        if ($size.Width -lt $minimumWidth -or $size.Height -lt $minimumHeight) {
            $problems += "'$fileName' is $($size.Width)x$($size.Height); the Store needs at least ${minimumWidth}x${minimumHeight}."
        }

        if ($size.Width -gt $maximumWidth -or $size.Height -gt $maximumHeight) {
            $problems += "'$fileName' is $($size.Width)x$($size.Height); the Store accepts at most ${maximumWidth}x${maximumHeight}."
        }

        $sizeBytes = (Get-Item $filePath).Length
        if ($sizeBytes -gt $maximumBytes) {
            $sizeMb = [Math]::Round($sizeBytes / 1MB, 1)
            $problems += "'$fileName' is $sizeMb MB; the Store accepts at most 50 MB."
        }
    }
}

if (-not [string]::IsNullOrWhiteSpace($StoreId)) {
    if ($StoreId -notmatch '^9[A-Z0-9]{11}$') {
        throw "storeId '$StoreId' does not look like a Store product ID (12 characters, starting with 9)."
    }

    if ($PSVersionTable.PSVersion.Major -lt 6) {
        [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
    }

    foreach ($language in $listingLanguages) {
        $short = $language.Split('-')[0].ToLowerInvariant()
        $market = $language.Split('-')[1].ToUpperInvariant()
        $uri = "https://displaycatalog.mp.microsoft.com/v7.0/products?bigIds=$StoreId&market=$market&languages=$short-$($market.ToLowerInvariant())"

        try {
            $response = Invoke-RestMethod -Uri $uri -Method Get
        }
        catch {
            $problems += "The Store catalog for '$language' could not be read: $($_.Exception.Message)"
            continue
        }

        $product = @($response.Products)[0]
        if (-not $product) {
            $problems += "The Store returned no product for '$language' (Store ID $StoreId)."
            continue
        }

        $images = @((@($product.LocalizedProperties)[0].Images) | Where-Object { $_.ImagePurpose -eq 'Screenshot' })
        if ($images.Count -ne $motifs.Count) {
            $problems += "The live listing has $($images.Count) screenshots, the local set has $($motifs.Count). Upload the complete set again."
            continue
        }

        foreach ($image in $images) {
            if ($image.Width -lt $minimumWidth -or $image.Height -lt $minimumHeight) {
                $problems += "A live screenshot is $($image.Width)x$($image.Height); the Store needs at least ${minimumWidth}x${minimumHeight}."
            }
        }

        $sizes = @($images | ForEach-Object { "$($_.Width)x$($_.Height)" }) -join ', '
        Write-Host "Live: $language has $($images.Count) screenshots ($sizes)."
    }
}

if ($problems.Count -gt 0) {
    Write-Host ''
    Write-Host 'The Store screenshots are not ready:' -ForegroundColor Red
    foreach ($problem in $problems) {
        Write-Host "  - $problem" -ForegroundColor Red
    }
    Write-Host ''
    exit 1
}

Write-Host "Store screenshots: ok ($($packageLanguages.Count) package languages x $($motifs.Count) motifs, ${minimumWidth}x${minimumHeight} to ${maximumWidth}x${maximumHeight}, max 50 MB)." -ForegroundColor Green
