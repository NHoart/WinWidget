[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [string]$StoreId
)

$ErrorActionPreference = 'Stop'

if ($StoreId -notmatch '^9[A-Z0-9]{11}$') {
    throw "'$StoreId' does not look like a Store product ID (12 characters, starting with 9)."
}

if ($PSVersionTable.PSVersion.Major -lt 6) {
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
}

$uri = "https://displaycatalog.mp.microsoft.com/v7.0/products?bigIds=$StoreId&market=DE&languages=de-de"
$response = Invoke-RestMethod -Uri $uri -Method Get
$product = @($response.Products)[0]
if (-not $product) {
    throw "The Store returned no product for '$StoreId'."
}

$localized = @($product.LocalizedProperties)[0]
$availability = @($product.DisplaySkuAvailabilities)[0]
$package = @($availability.Sku.Properties.Packages)[0]
$packageFullName = "$($package.PackageFullName)"

if ([string]::IsNullOrWhiteSpace($packageFullName)) {
    throw "The Store entry for '$StoreId' lists no package."
}

$versionMatch = [regex]::Match($packageFullName, '_(\d+\.\d+\.\d+\.\d+)_')
$version = if ($versionMatch.Success) { $versionMatch.Groups[1].Value } else { 'unbekannt' }

Write-Host ''
Write-Host "Store: $($localized.ProductTitle)" -ForegroundColor Green
Write-Host "  Store-ID: $StoreId"
Write-Host "  Paket:    $packageFullName"
Write-Host "  Version:  $version"
Write-Host "  Seite:    https://apps.microsoft.com/detail/$StoreId"
