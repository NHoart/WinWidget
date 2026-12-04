[CmdletBinding()]
param(
    [string]$OutputDirectory,

    # Public certificate of the release key. The release workflow refuses a
    # package signed by any other key, so this file is the trust anchor and is
    # committed.
    [string]$TrustAnchorPath,

    # Exports this certificate from Cert:\CurrentUser\My instead of creating a
    # new key. Reusing the development certificate keeps already installed
    # copies updatable, because they already trust it.
    [string]$Thumbprint,

    # Lifetime of a new key. Rotating the key means every installation has to
    # trust the new certificate once, so it should outlive a few releases.
    [ValidateRange(1, 30)]
    [int]$Years = 10,

    # Password of the PFX. Asked for when omitted.
    [securestring]$Password
)

$ErrorActionPreference = 'Stop'

$scriptRoot = $PSScriptRoot
if ([string]::IsNullOrEmpty($scriptRoot)) {
    $scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
}

$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $scriptRoot '..'))
$manifestPath = Join-Path $repoRoot 'src\WidgetProvider\Package.appxmanifest'

if ([string]::IsNullOrEmpty($OutputDirectory)) {
    $OutputDirectory = Join-Path $repoRoot 'artifacts'
}

$document = New-Object System.Xml.XmlDocument
$document.Load($manifestPath)
$identity = $document.SelectSingleNode("/*[local-name()='Package']/*[local-name()='Identity']")
if (-not $identity) {
    throw "The manifest has no Identity element: '$manifestPath'."
}

# Windows only installs a package whose publisher matches the signing
# certificate, so the subject has to be the manifest publisher exactly.
$publisher = $identity.GetAttribute('Publisher')
if ([string]::IsNullOrWhiteSpace($publisher)) {
    throw "The manifest has no publisher at '$manifestPath'."
}

if (-not $Password) {
    $first = Read-Host -Prompt 'Password for the signing key' -AsSecureString
    $second = Read-Host -Prompt 'Repeat the password' -AsSecureString

    $firstPlain = [System.Net.NetworkCredential]::new('', $first).Password
    $secondPlain = [System.Net.NetworkCredential]::new('', $second).Password
    if ($firstPlain -ne $secondPlain) {
        throw 'The passwords do not match.'
    }

    $Password = $first
}

# The workflow rejects an empty password secret, so the key must not be
# protected with one.
if ([string]::IsNullOrEmpty(([System.Net.NetworkCredential]::new('', $Password).Password))) {
    throw 'The password must not be empty; the workflow needs it as SIDELOAD_SIGNING_PFX_PASSWORD.'
}

if ([string]::IsNullOrWhiteSpace($Thumbprint)) {
    Write-Host "==> Creating a signing certificate for '$publisher' ($Years years)" -ForegroundColor Cyan
    $certificate = New-SelfSignedCertificate `
        -Type Custom `
        -Subject $publisher `
        -KeyUsage DigitalSignature `
        -KeyExportPolicy Exportable `
        -FriendlyName 'CustomWidgets sideloading release' `
        -CertStoreLocation 'Cert:\CurrentUser\My' `
        -TextExtension @('2.5.29.37={text}1.3.6.1.5.5.7.3.3', '2.5.29.19={text}') `
        -NotAfter (Get-Date).AddYears($Years)
}
else {
    $certificate = Get-ChildItem Cert:\CurrentUser\My |
        Where-Object { $_.Thumbprint -eq $Thumbprint -and $_.HasPrivateKey } |
        Select-Object -First 1

    if (-not $certificate) {
        throw "No certificate with the thumbprint '$Thumbprint' and a private key in Cert:\CurrentUser\My."
    }

    if ($certificate.Subject -ne $publisher) {
        throw "The certificate subject '$($certificate.Subject)' does not match the manifest publisher '$publisher'."
    }
}

if ([string]::IsNullOrWhiteSpace($Thumbprint)) {
    $otherKeys = @(Get-ChildItem Cert:\CurrentUser\My |
        Where-Object { $_.Subject -eq $publisher -and $_.Thumbprint -ne $certificate.Thumbprint })
    if ($otherKeys.Count -gt 0) {
        Write-Host 'Note: another certificate with the same subject exists in Cert:\CurrentUser\My.' -ForegroundColor Yellow
        Write-Host 'Packages signed with this new key are trusted separately: every installation has to trust' -ForegroundColor Yellow
        Write-Host 'the new certificate once before it can install an update.' -ForegroundColor Yellow
    }
}

if ([string]::IsNullOrWhiteSpace($TrustAnchorPath)) {
    $TrustAnchorPath = Join-Path $repoRoot '.github\sideload-signing.cer'
}

$anchorPath = [System.IO.Path]::GetFullPath($TrustAnchorPath)
$previousAnchor = $null
if (Test-Path $anchorPath) {
    $previousAnchor = (New-Object System.Security.Cryptography.X509Certificates.X509Certificate2($anchorPath)).Thumbprint
}

New-Item -ItemType Directory -Force -Path $OutputDirectory | Out-Null
$anchorDirectory = Split-Path -Parent $anchorPath
if (-not [string]::IsNullOrEmpty($anchorDirectory)) {
    New-Item -ItemType Directory -Force -Path $anchorDirectory | Out-Null
}

$pfxPath = Join-Path $OutputDirectory 'sideload-signing.pfx'
$cerPath = Join-Path $OutputDirectory 'sideload-signing.cer'
$base64Path = Join-Path $OutputDirectory 'sideload-signing.pfx.base64.txt'

Write-Host '==> Exporting the key' -ForegroundColor Cyan
try {
    Export-PfxCertificate -Cert $certificate -FilePath $pfxPath -Password $Password | Out-Null
}
catch {
    throw "The private key could not be exported: $($_.Exception.Message) Certificates created by Build.ps1 use -KeyExportPolicy Exportable; create a new key if needed."
}

Export-Certificate -Cert $certificate -FilePath $cerPath | Out-Null
Export-Certificate -Cert $certificate -FilePath $anchorPath | Out-Null

$base64 = [System.Convert]::ToBase64String([System.IO.File]::ReadAllBytes($pfxPath))
[System.IO.File]::WriteAllText($base64Path, $base64, [System.Text.UTF8Encoding]::new($false))

Write-Host ''
Write-Host "Certificate: $($certificate.Subject) ($($certificate.Thumbprint))" -ForegroundColor Green
Write-Host "  Valid until: $($certificate.NotAfter.ToString('yyyy-MM-dd'))"
Write-Host "  PFX:         $pfxPath"
Write-Host "  Public cert: $cerPath"
Write-Host "  Base64:      $base64Path"
Write-Host "  Trust anchor: $anchorPath"
Write-Host ''
Write-Host 'Add two repository secrets under Settings > Secrets and variables > Actions:' -ForegroundColor Cyan
Write-Host '  SIDELOAD_SIGNING_PFX          = content of sideload-signing.pfx.base64.txt'
Write-Host '  SIDELOAD_SIGNING_PFX_PASSWORD = the password you entered'
Write-Host ''
Write-Host 'Commit the trust anchor (.github\sideload-signing.cer). The release workflow verifies every package'
Write-Host 'against it and refuses a key that differs, so an accidentally rotated key cannot ship a broken update.'
Write-Host 'Keep the .pfx and the base64 file out of the repository.'

if ($previousAnchor -and $previousAnchor -ne $certificate.Thumbprint) {
    Write-Host ''
    Write-Host "Warning: this replaces the previous trust anchor ($previousAnchor)." -ForegroundColor Yellow
    Write-Host 'Installed copies only install updates signed by the key they trusted before; every installation' -ForegroundColor Yellow
    Write-Host 'must import the new CustomWidgets.cer once.' -ForegroundColor Yellow
}
