[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [string]$Path,

    # The release tag (for example v1.3.0). When given, the package version has
    # to match it, because the in-app updater compares the installed version
    # with the tag of the newest published release.
    [string]$Tag,

    # The public certificate the package has to be signed with. Build.ps1 writes
    # the matching dev-cert.cer next to the package; the release passes the
    # committed trust anchor .github/sideload-signing.cer.
    [string]$CertificatePath
)

$ErrorActionPreference = 'Stop'

if ($PSVersionTable.PSVersion.Major -lt 6) {
    Add-Type -AssemblyName System.IO.Compression.FileSystem
}

$scriptRoot = $PSScriptRoot
if ([string]::IsNullOrEmpty($scriptRoot)) {
    $scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
}

$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $scriptRoot '..'))
$manifestPath = Join-Path $repoRoot 'src\WidgetProvider\Package.appxmanifest'
$packagePath = [System.IO.Path]::GetFullPath($Path)

$restrictedCapabilityNamespace = 'http://schemas.microsoft.com/appx/manifest/foundation/windows10/restrictedcapabilities'
$widgetsCapabilityNamespace = 'http://schemas.microsoft.com/appx/manifest/uap/windows10/7'

if (-not (Test-Path $packagePath)) {
    throw "Package not found at '$packagePath'."
}

function Read-PackageEntryBytes {
    param([string]$Package, [string]$Name)

    $archive = [System.IO.Compression.ZipFile]::OpenRead($Package)
    try {
        $entry = $archive.Entries | Where-Object { $_.FullName -eq $Name } | Select-Object -First 1
        if (-not $entry) {
            return $null
        }

        $stream = $entry.Open()
        try {
            $memory = New-Object System.IO.MemoryStream
            $stream.CopyTo($memory)
            return $memory.ToArray()
        }
        finally {
            $stream.Dispose()
        }
    }
    finally {
        $archive.Dispose()
    }
}

function Test-BytesContain {
    param([byte[]]$Haystack, [byte[]]$Needle)

    for ($index = 0; $index -le $Haystack.Length - $Needle.Length; $index++) {
        $found = $true
        for ($needleIndex = 0; $needleIndex -lt $Needle.Length; $needleIndex++) {
            if ($Haystack[$index + $needleIndex] -ne $Needle[$needleIndex]) {
                $found = $false
                break
            }
        }

        if ($found) {
            return $true
        }
    }

    return $false
}

function Test-TextInEntry {
    param([byte[]]$Bytes, [string]$Text)

    return (Test-BytesContain -Haystack $Bytes -Needle ([System.Text.Encoding]::UTF8.GetBytes($Text))) -or
        (Test-BytesContain -Haystack $Bytes -Needle ([System.Text.Encoding]::Unicode.GetBytes($Text)))
}

function Read-ManifestFromPackage {
    param([string]$Package)

    $archive = [System.IO.Compression.ZipFile]::OpenRead($Package)
    try {
        $entry = $archive.Entries | Where-Object { $_.FullName -eq 'AppxManifest.xml' } | Select-Object -First 1
        if (-not $entry) {
            throw "'$(Split-Path -Leaf $Package)' has no AppxManifest.xml."
        }

        $stream = $entry.Open()
        try {
            $reader = New-Object System.IO.StreamReader($stream)
            try {
                return $reader.ReadToEnd()
            }
            finally {
                $reader.Dispose()
            }
        }
        finally {
            $stream.Dispose()
        }
    }
    finally {
        $archive.Dispose()
    }
}

$manifestXml = Read-ManifestFromPackage -Package $packagePath
$document = New-Object System.Xml.XmlDocument
$document.LoadXml($manifestXml)

$identity = $document.SelectSingleNode("/*[local-name()='Package']/*[local-name()='Identity']")
if (-not $identity) {
    throw 'The packaged manifest has no Identity element.'
}

$resources = @($document.SelectNodes("/*[local-name()='Package']/*[local-name()='Resources']/*[local-name()='Resource']") |
    ForEach-Object { $_.GetAttribute('Language') } |
    Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
$capabilities = @($document.SelectNodes("/*[local-name()='Package']/*[local-name()='Capabilities']/*") |
    ForEach-Object { "$($_.NamespaceURI)|$($_.GetAttribute('Name'))" })

$problems = [System.Collections.Generic.List[string]]::new()

$name = $identity.GetAttribute('Name')
$publisher = $identity.GetAttribute('Publisher')
$version = $identity.GetAttribute('Version')
$architecture = $identity.GetAttribute('ProcessorArchitecture')

if ((Get-Item $packagePath).Length -le 0) {
    $problems.Add('The package file is empty.')
}

if ($version -notmatch '^\d{1,5}\.\d{1,5}\.\d{1,5}\.\d{1,5}$') {
    $problems.Add("Version '$version' is not a four-part package version.")
}

if ($architecture -ne 'x64') {
    $problems.Add("ProcessorArchitecture is '$architecture', expected x64.")
}

if ($resources -notcontains 'de-DE') {
    $problems.Add('The package declares no de-DE resource.')
}

if ($capabilities -notcontains "$restrictedCapabilityNamespace|runFullTrust") {
    $problems.Add('rescap:runFullTrust is missing; packaged Win32 apps need it.')
}

if ($capabilities -notcontains "$widgetsCapabilityNamespace|globalMediaControl") {
    $problems.Add('uap7:globalMediaControl is missing; the media widget cannot read the player without it.')
}

# Every asset the manifest references has to be in the package; a missing icon
# makes Windows reject the package although the manifest is well-formed.
$archive = [System.IO.Compression.ZipFile]::OpenRead($packagePath)
try {
    # Zip entries always use forward slashes; the manifest uses backslashes.
    $entryNames = @($archive.Entries | ForEach-Object { $_.FullName -replace '\\', '/' })
}
finally {
    $archive.Dispose()
}

$assetPaths = @($document.SelectNodes('//@*') |
    ForEach-Object { $_.Value } |
    Where-Object { $_ -match '\.(png|jpe?g)$' } |
    Sort-Object -Unique)

foreach ($assetPath in $assetPaths) {
    $normalized = $assetPath -replace '\\', '/'
    if ($entryNames -notcontains $normalized) {
        $problems.Add("The package is missing the manifest asset '$assetPath'.")
    }
}

# The package has to be the one this repository describes: a different identity,
# publisher or version would not replace an installed copy.
$sourceDocument = New-Object System.Xml.XmlDocument
$sourceDocument.Load($manifestPath)
$sourceIdentity = $sourceDocument.SelectSingleNode("/*[local-name()='Package']/*[local-name()='Identity']")
if (-not $sourceIdentity) {
    throw "The manifest has no Identity element: '$manifestPath'."
}

if ($name -ne $sourceIdentity.GetAttribute('Name')) {
    $problems.Add("The package identity is '$name', the manifest has '$($sourceIdentity.GetAttribute('Name'))'.")
}

if ($publisher -ne $sourceIdentity.GetAttribute('Publisher')) {
    $problems.Add("The package publisher is '$publisher', the manifest has '$($sourceIdentity.GetAttribute('Publisher'))'.")
}

if ($version -ne $sourceIdentity.GetAttribute('Version')) {
    $problems.Add("The package version is '$version', the manifest has '$($sourceIdentity.GetAttribute('Version'))'. Build again after a version bump.")
}

if (-not [string]::IsNullOrWhiteSpace($Tag)) {
    $tagMatch = [regex]::Match($Tag, '^v(?<major>\d{1,5})\.(?<minor>\d{1,5})\.(?<build>\d{1,5})$')
    if (-not $tagMatch.Success) {
        $problems.Add("The tag '$Tag' does not look like v<major>.<minor>.<build>.")
    }
    else {
        $tagVersion = "$($tagMatch.Groups['major'].Value).$($tagMatch.Groups['minor'].Value).$($tagMatch.Groups['build'].Value).0"
        if ($version -ne $tagVersion) {
            $problems.Add("The package version is '$version', the tag '$Tag' expects '$tagVersion'.")
        }
    }
}

# Windows verifies this signature during Add-AppxPackage. A package signed by a
# key no installation trusts is exactly the failure the updater cannot repair,
# so the signing key is compared with the trust anchor before the trust check:
# a rotated key then names both thumbprints instead of only 'not trusted'.
$signature = Get-AuthenticodeSignature -FilePath $packagePath
$signerCertificate = $signature.SignerCertificate

if (-not $signerCertificate) {
    $problems.Add("The package has no signer certificate (signature status '$($signature.Status)').")
}
else {
    if (-not [string]::IsNullOrWhiteSpace($CertificatePath)) {
        $expectedPath = [System.IO.Path]::GetFullPath($CertificatePath)
        if (-not (Test-Path $expectedPath)) {
            throw "Certificate not found at '$expectedPath'."
        }

        $expected = New-Object System.Security.Cryptography.X509Certificates.X509Certificate2($expectedPath)
        if ($signerCertificate.Thumbprint -ne $expected.Thumbprint) {
            $problems.Add(
                "The package is signed by '$($signerCertificate.Thumbprint)' instead of the trust anchor " +
                "'$($expected.Thumbprint)' from '$expectedPath'. Installed copies only install updates " +
                'signed by the anchored key; if the key was rotated, replace the anchor and have every ' +
                'installation trust the new certificate once.')
        }
    }

    if ($signerCertificate.Subject -ne $publisher) {
        $problems.Add(
            "The signing certificate is '$($signerCertificate.Subject)', the manifest publisher " +
            "is '$publisher'. Windows only installs a package whose publisher matches its signing certificate.")
    }

    if ($signature.Status -ne 'Valid') {
        $problems.Add(
            "The signature is '$($signature.Status)' instead of Valid. Trust the signing certificate in " +
            'LocalMachine\TrustedPeople before verifying - scripts\Install.ps1 does that as administrator - ' +
            'because Windows refuses a package from an untrusted publisher.')
    }
}

# Store builds compile the updater out; such a package would install but could
# never offer the next version.
$dllBytes = Read-PackageEntryBytes -Package $packagePath -Name 'CustomWidgets.WidgetProvider.dll'
if (-not $dllBytes) {
    $problems.Add('The package has no CustomWidgets.WidgetProvider.dll.')
}
elseif (-not (Test-TextInEntry -Bytes $dllBytes -Text 'api.github.com')) {
    $problems.Add('The package has no GitHub update endpoint; it looks like a Store build and cannot update itself.')
}

if ($problems.Count -gt 0) {
    Write-Host ''
    Write-Host 'The sideloading package is not ready:' -ForegroundColor Red
    foreach ($problem in $problems) {
        Write-Host "  - $problem" -ForegroundColor Red
    }
    Write-Host ''
    exit 1
}

$sizeMb = [Math]::Round((Get-Item $packagePath).Length / 1MB, 1)
$hash = (Get-FileHash -Path $packagePath -Algorithm SHA256).Hash.ToLowerInvariant()
$thumbprint = if ($signature.SignerCertificate) { $signature.SignerCertificate.Thumbprint } else { 'none' }

Write-Host ''
Write-Host "MSIX verified: $(Split-Path -Leaf $packagePath)" -ForegroundColor Green
Write-Host "  Version:      $version"
if (-not [string]::IsNullOrWhiteSpace($Tag)) {
    Write-Host "  Tag:          $Tag"
}
Write-Host "  Identity:     $name"
Write-Host "  Publisher:    $publisher"
Write-Host "  Signature:    $($signature.Status) ($thumbprint)"
Write-Host "  Size:         $sizeMb MB"
Write-Host "  SHA256:       $hash"

# A caller that chains this script relies on the exit code, not on output.
exit 0
