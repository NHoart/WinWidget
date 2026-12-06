[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [string]$Path,

    # Allows a *-test package with a placeholder identity.
    [switch]$TestIdentity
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
$storeConfigPath = Join-Path $repoRoot 'store\store.config.json'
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

$visualElements = $document.SelectSingleNode("/*[local-name()='Package']/*[local-name()='Applications']/*[local-name()='Application']/*[local-name()='VisualElements']")
$resources = @($document.SelectNodes("/*[local-name()='Package']/*[local-name()='Resources']/*[local-name()='Resource']") |
    ForEach-Object { $_.GetAttribute('Language') } |
    Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
$capabilities = @($document.SelectNodes("/*[local-name()='Package']/*[local-name()='Capabilities']/*") |
    ForEach-Object { "$($_.NamespaceURI)|$($_.GetAttribute('Name'))" })

$problems = @()
$version = $identity.GetAttribute('Version')

if ($version -notmatch '^\d{1,5}\.\d{1,5}\.\d{1,5}\.0$') {
    $problems += "Version '$version' must be <major>.<minor>.<build>.0."
}

if ($identity.GetAttribute('ProcessorArchitecture') -ne 'x64') {
    $problems += "ProcessorArchitecture is '$($identity.GetAttribute('ProcessorArchitecture'))', expected x64."
}

if ($resources -notcontains 'de-DE') {
    $problems += 'The package declares no de-DE resource.'
}

if ($visualElements -and $visualElements.HasAttribute('AppListEntry') -and $visualElements.GetAttribute('AppListEntry') -eq 'none') {
    $problems += 'AppListEntry="none" is a headless app; the Store rejects it without the HeadlessAppBypass waiver.'
}

if ($capabilities -notcontains "$restrictedCapabilityNamespace|runFullTrust") {
    $problems += 'rescap:runFullTrust is missing.'
}

if ($capabilities -notcontains "$widgetsCapabilityNamespace|globalMediaControl") {
    $problems += 'uap7:globalMediaControl is missing; "Jetzt läuft" cannot read the media session without it.'
}

if ($TestIdentity) {
    if ($identity.GetAttribute('Name') -notmatch '-test$') {
        $problems += "The test package does not carry a -test identity ('$($identity.GetAttribute('Name'))')."
    }

    if ($identity.GetAttribute('Publisher') -ne 'CN=CustomWidgets Development') {
        $problems += "The test package does not carry the development publisher ('$($identity.GetAttribute('Publisher'))')."
    }
}
else {
    if (-not (Test-Path $storeConfigPath)) {
        throw "Store configuration not found at '$storeConfigPath'."
    }

    $config = Get-Content -Path $storeConfigPath -Raw | ConvertFrom-Json
    if ($identity.GetAttribute('Name') -ne "$($config.identityName)") {
        $problems += "The package identity is '$($identity.GetAttribute('Name'))', store.config.json has '$($config.identityName)'."
    }

    if ($identity.GetAttribute('Publisher') -ne "$($config.publisher)") {
        $problems += "The package publisher is '$($identity.GetAttribute('Publisher'))', store.config.json has '$($config.publisher)'."
    }
}

# Windows PowerShell reads a BOM-less script as ANSI, so the umlaut comes
# from a code point instead of a literal in this file.
$updateAvailable = 'Update verf' + [char]0x00FC + 'gbar'

$signature = Get-AuthenticodeSignature -FilePath $packagePath
if ($signature.Status -ne 'NotSigned') {
    $problems += "The package is '$($signature.Status)'; Store submissions stay unsigned because the Store signs them."
}

# Store packages never carry the self-updater or any updates UI: Build.ps1
# builds them with -p:StoreBuild=true (the updater code is compiled out) and
# New-StoreWindowXaml.ps1 generates the window XAML without the banner, without
# the updates section of the settings, and with a subtitle that does not
# mention updates.
$dllBytes = Read-PackageEntryBytes -Package $packagePath -Name 'CustomWidgets.WidgetProvider.dll'
if (-not $dllBytes) {
    $problems += 'The package has no CustomWidgets.WidgetProvider.dll.'
}
elseif ((Test-TextInEntry -Bytes $dllBytes -Text 'api.github.com') -or
    (Test-TextInEntry -Bytes $dllBytes -Text 'UpdateBanner') -or
    (Test-TextInEntry -Bytes $dllBytes -Text 'SettingsUpdateSection') -or
    (Test-TextInEntry -Bytes $dllBytes -Text 'Nach Updates suchen') -or
    (Test-TextInEntry -Bytes $dllBytes -Text $updateAvailable) -or
    (Test-TextInEntry -Bytes $dllBytes -Text 'Werte, Design und Updates')) {
    $problems += 'The package still contains the self-updater or its updates UI; Store builds must compile them out.'
}

if ($problems.Count -gt 0) {
    Write-Host ''
    Write-Host 'The Store package is not ready:' -ForegroundColor Red
    foreach ($problem in $problems) {
        Write-Host "  - $problem" -ForegroundColor Red
    }
    Write-Host ''
    exit 1
}

$sizeMb = [Math]::Round((Get-Item $packagePath).Length / 1MB, 1)
$hash = (Get-FileHash -Path $packagePath -Algorithm SHA256).Hash.ToLowerInvariant()

Write-Host ''
Write-Host "Package verified: $(Split-Path -Leaf $packagePath)" -ForegroundColor Green
Write-Host "  Version:      $version"
Write-Host "  Identity:     $($identity.GetAttribute('Name'))"
Write-Host "  Publisher:    $($identity.GetAttribute('Publisher'))"
Write-Host "  Languages:    $($resources -join ', ')"
Write-Host "  Signature:    $($signature.Status)"
Write-Host "  Size:         $sizeMb MB"
Write-Host "  SHA256:       $hash"
