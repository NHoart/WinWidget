[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release',

    [string]$OutputDirectory,

    [switch]$SkipSign,

    # Skips the layout tests. The Windows workflows run scripts/Test.ps1 in
    # their own step and package with this switch, so the tests run once.
    [switch]$SkipTests,

    # Signs with this PFX instead of the local development certificate. The
    # release workflow signs with one fixed key, so every release carries the
    # publisher and trust chain the installed copies already accepted.
    [string]$CertificatePath,

    # Password of -CertificatePath. Prefer CUSTOMWIDGETS_CERTIFICATE_PASSWORD:
    # an argument can end up in a log.
    [string]$CertificatePassword,

    # Packages the app for the Microsoft Store: the identity from
    # store\store.config.json replaces the sideloading identity and the package
    # stays unsigned, because the Store signs every submitted package.
    [switch]$Store,

    # Validates the Store configuration, the manifest and the identity injection
    # without building anything. Use it together with -Store.
    [switch]$Check,

    # Test builds only: allows a placeholder identity and writes a *-test
    # package so the packaging can be exercised. Such a package must never be
    # submitted to Partner Center.
    [switch]$AllowPlaceholderIdentity
)

$ErrorActionPreference = 'Stop'

$scriptRoot = $PSScriptRoot
if ([string]::IsNullOrEmpty($scriptRoot)) {
    $scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
}

$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $scriptRoot '..'))
$projectPath = Join-Path $repoRoot 'src\WidgetProvider\WidgetProvider.csproj'
$manifestPath = Join-Path $repoRoot 'src\WidgetProvider\Package.appxmanifest'
$storeConfigPath = Join-Path $repoRoot 'store\store.config.json'

# The sideloading identity and the capabilities the Store validates.
$placeholderIdentityName = 'CustomWidgets.WidgetProvider'
$placeholderPublisher = 'CN=CustomWidgets Development'
$restrictedCapabilityNamespace = 'http://schemas.microsoft.com/appx/manifest/foundation/windows10/restrictedcapabilities'
$widgetsCapabilityNamespace = 'http://schemas.microsoft.com/appx/manifest/uap/windows10/7'

if ($Check -and -not $Store) {
    throw '-Check validates the Store build; use it together with -Store.'
}

if (-not [string]::IsNullOrWhiteSpace($CertificatePath)) {
    if ($Store) {
        throw 'Store packages are never signed locally; -CertificatePath applies to the sideloading MSIX only.'
    }

    if ($SkipSign) {
        throw '-CertificatePath signs the package; drop -SkipSign.'
    }
}

# The CI workflow sets this instead of passing the switch (like Toolbox's
# ALLOW_STORE_PLACEHOLDER for test artifacts).
$AllowPlaceholderIdentity = $AllowPlaceholderIdentity -or ($env:ALLOW_STORE_PLACEHOLDER -eq '1')

if ([string]::IsNullOrEmpty($OutputDirectory)) {
    if ($Store) {
        $OutputDirectory = Join-Path $repoRoot 'artifacts\store'
    }
    else {
        $OutputDirectory = Join-Path $repoRoot 'artifacts'
    }
}

$outputRoot = [System.IO.Path]::GetFullPath($OutputDirectory)
$publishDir = Join-Path $outputRoot 'publish'
$layoutDir = Join-Path $outputRoot 'layout'

function Find-BuildTool {
    param([string]$Name)

    $packageRoot = Join-Path $env:USERPROFILE '.nuget\packages\microsoft.windows.sdk.buildtools'
    if (-not (Test-Path $packageRoot)) {
        return $null
    }

    return Get-ChildItem -Path $packageRoot -Recurse -Filter $Name -File |
        Where-Object { $_.FullName -match '\\x64\\' } |
        Sort-Object LastWriteTime -Descending |
        Select-Object -First 1
}

function Resolve-SigningCertificate {
    param(
        [string]$Publisher,
        [string]$PfxPath,
        [string]$Password
    )

    if (-not [string]::IsNullOrWhiteSpace($PfxPath)) {
        $fullPath = [System.IO.Path]::GetFullPath($PfxPath)
        if (-not (Test-Path $fullPath)) {
            throw "Signing certificate not found at '$fullPath'."
        }

        if ([string]::IsNullOrEmpty($Password)) {
            # Only a trailing line break is stripped; spaces can be part of a
            # password. The environment keeps the secret out of the command line
            # and the build log.
            $Password = $env:CUSTOMWIDGETS_CERTIFICATE_PASSWORD
            if (-not [string]::IsNullOrEmpty($Password)) {
                $Password = $Password.TrimEnd("`r", "`n")
            }
        }

        $securePassword = if ([string]::IsNullOrEmpty($Password)) {
            New-Object System.Security.SecureString
        }
        else {
            ConvertTo-SecureString -String $Password -AsPlainText -Force
        }

        Write-Host "==> Importing the signing certificate from '$(Split-Path -Leaf $fullPath)'" -ForegroundColor Cyan
        try {
            $certificate = Import-PfxCertificate -FilePath $fullPath -CertStoreLocation 'Cert:\CurrentUser\My' -Password $securePassword
        }
        catch {
            throw "The signing certificate could not be imported: $($_.Exception.Message)"
        }

        if (-not $certificate -or -not $certificate.HasPrivateKey) {
            throw "The signing certificate '$fullPath' has no usable private key."
        }
    }
    else {
        # Local builds use a development certificate generated on this machine.
        # It carries the manifest publisher so the package installs, but it is
        # not the key the release workflow uses.
        # Prefer the longest-lived valid development certificate: a short-lived
        # test certificate can otherwise be selected by accident.
        $certificate = Get-ChildItem Cert:\CurrentUser\My |
            Where-Object { $_.Subject -eq $Publisher -and $_.NotAfter -gt (Get-Date).AddDays(1) } |
            Sort-Object NotAfter -Descending |
            Select-Object -First 1

        if (-not $certificate) {
            $certificate = New-SelfSignedCertificate `
                -Type Custom `
                -Subject $Publisher `
                -KeyUsage DigitalSignature `
                -KeyExportPolicy Exportable `
                -FriendlyName 'CustomWidgets Widget Provider development' `
                -CertStoreLocation 'Cert:\CurrentUser\My' `
                -TextExtension @('2.5.29.37={text}1.3.6.1.5.5.7.3.3', '2.5.29.19={text}') `
                -NotAfter (Get-Date).AddYears(3)
        }
    }

    # Windows only installs a package whose publisher matches the signing
    # certificate, so a mismatched key has to fail here and not on the device.
    if ($certificate.Subject -ne $Publisher) {
        throw "The signing certificate's subject '$($certificate.Subject)' does not match the manifest publisher '$Publisher'. Windows rejects a package whose publisher differs from its signing certificate."
    }

    return $certificate
}

function Read-StoreConfig {
    if (-not (Test-Path $storeConfigPath)) {
        throw "Store configuration not found at '$storeConfigPath'."
    }

    return Get-Content -Path $storeConfigPath -Raw | ConvertFrom-Json
}

function Read-PackageManifest {
    param([string]$Path)

    $document = New-Object System.Xml.XmlDocument
    $document.Load($Path)

    $identity = $document.SelectSingleNode("/*[local-name()='Package']/*[local-name()='Identity']")
    if (-not $identity) {
        throw "The manifest has no Identity element: '$Path'."
    }

    $displayName = $document.SelectSingleNode("/*[local-name()='Package']/*[local-name()='Properties']/*[local-name()='DisplayName']")
    $publisherDisplayName = $document.SelectSingleNode("/*[local-name()='Package']/*[local-name()='Properties']/*[local-name()='PublisherDisplayName']")
    $visualElements = $document.SelectSingleNode("/*[local-name()='Package']/*[local-name()='Applications']/*[local-name()='Application']/*[local-name()='VisualElements']")

    $resources = @($document.SelectNodes("/*[local-name()='Package']/*[local-name()='Resources']/*[local-name()='Resource']") |
        ForEach-Object { $_.GetAttribute('Language') } |
        Where-Object { -not [string]::IsNullOrWhiteSpace($_) })

    $capabilities = @($document.SelectNodes("/*[local-name()='Package']/*[local-name()='Capabilities']/*") |
        ForEach-Object { "$($_.NamespaceURI)|$($_.GetAttribute('Name'))" })

    return [pscustomobject]@{
        Version              = $identity.GetAttribute('Version')
        Name                 = $identity.GetAttribute('Name')
        Publisher            = $identity.GetAttribute('Publisher')
        DisplayName          = if ($displayName) { $displayName.InnerText.Trim() } else { '' }
        PublisherDisplayName = if ($publisherDisplayName) { $publisherDisplayName.InnerText.Trim() } else { '' }
        AppListEntry         = if ($visualElements) { $visualElements.GetAttribute('AppListEntry') } else { '' }
        Resources            = $resources
        Capabilities         = $capabilities
    }
}

function Write-StoreManifest {
    param(
        [string]$SourcePath,
        [string]$DestinationPath,
        $Identity
    )

    $document = New-Object System.Xml.XmlDocument
    $document.PreserveWhitespace = $true
    $document.Load($SourcePath)

    $identityNode = $document.SelectSingleNode("/*[local-name()='Package']/*[local-name()='Identity']")
    if (-not $identityNode) {
        throw "The manifest has no Identity element: '$SourcePath'."
    }

    $identityNode.SetAttribute('Name', $Identity.Name)
    $identityNode.SetAttribute('Publisher', $Identity.Publisher)

    if (-not [string]::IsNullOrWhiteSpace($Identity.PublisherDisplayName)) {
        $displayNameNode = $document.SelectSingleNode("/*[local-name()='Package']/*[local-name()='Properties']/*[local-name()='PublisherDisplayName']")
        if (-not $displayNameNode) {
            throw "The manifest has no Properties/PublisherDisplayName element: '$SourcePath'."
        }

        $displayNameNode.InnerText = $Identity.PublisherDisplayName
    }

    $settings = New-Object System.Xml.XmlWriterSettings
    $settings.Encoding = New-Object System.Text.UTF8Encoding($false)
    $settings.Indent = $false

    $writer = [System.Xml.XmlWriter]::Create($DestinationPath, $settings)
    try {
        $document.Save($writer)
    }
    finally {
        $writer.Dispose()
    }
}

function Resolve-StoreIdentity {
    param(
        $Config,
        [switch]$AllowPlaceholder
    )

    $problems = @()
    $warnings = @()

    $name = "$($Config.identityName)".Trim()
    $publisher = "$($Config.publisher)".Trim()
    $publisherDisplayName = "$($Config.publisherDisplayName)".Trim()
    $storeId = "$($Config.storeId)".Trim()

    if ($AllowPlaceholder) {
        if ($name -eq '' -or $name -eq $placeholderIdentityName) {
            $name = "$placeholderIdentityName-test"
        }

        if ($publisher -eq '' -or $publisher -eq $placeholderPublisher) {
            $publisher = $placeholderPublisher
        }

        if ($publisherDisplayName -eq '') {
            $publisherDisplayName = 'CustomWidgets Test'
        }

        $warnings += 'Placeholder identity in use: the package name carries -test and must never be submitted.'
    }
    else {
        if ($name -eq '') {
            $problems += 'store.config.json: identityName is empty. Copy Package/Identity/Name from Partner Center.'
        }
        elseif ($name -eq $placeholderIdentityName) {
            $problems += "store.config.json: identityName is still the sideloading placeholder '$placeholderIdentityName'."
        }
        elseif ($name -notmatch '^[A-Za-z0-9][A-Za-z0-9._-]{2,49}$') {
            $problems += "store.config.json: identityName '$name' is not a valid package identity name."
        }

        if ($publisher -eq '') {
            $problems += 'store.config.json: publisher is empty. Copy Package/Identity/Publisher from Partner Center.'
        }
        elseif ($publisher -eq $placeholderPublisher) {
            $problems += "store.config.json: publisher is still the development certificate '$placeholderPublisher'."
        }
        elseif ($publisher -notmatch '^CN=\{?[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}\}?$') {
            $problems += "store.config.json: publisher '$publisher' must be 'CN=<publisher GUID from Partner Center>'."
        }

        if ($publisherDisplayName -eq '') {
            $problems += 'store.config.json: publisherDisplayName is empty. Copy the publisher display name from Partner Center.'
        }
    }

    if ($storeId -eq '') {
        $warnings += 'storeId is empty: fill it once the product name is reserved in Partner Center.'
    }
    elseif ($storeId -notmatch '^9[A-Z0-9]{11}$') {
        $warnings += "storeId '$storeId' does not look like a Store product ID (12 characters, starting with 9)."
    }

    return [pscustomobject]@{
        Identity = [pscustomobject]@{
            Name                 = $name
            Publisher            = $publisher
            PublisherDisplayName = $publisherDisplayName
            StoreId              = $storeId
        }
        Problems = $problems
        Warnings = $warnings
    }
}

function Test-StoreManifest {
    param($Manifest, $Config)

    $problems = @()
    $notes = @()

    if ($Manifest.Version -notmatch '^\d{1,5}\.\d{1,5}\.\d{1,5}\.0$') {
        $problems += "Manifest: version '$($Manifest.Version)' must be <major>.<minor>.<build>.0; Partner Center rejects other revisions."
    }

    if ($Manifest.AppListEntry -eq 'none') {
        $problems += 'Manifest: AppListEntry="none" makes the package a headless app. The Store rejects headless apps without the HeadlessAppBypass waiver, so the attribute has to go and the app needs a Start menu entry.'
    }

    # packageLanguages are the languages of the package (resources and the
    # installed name); listingLanguages are the Store listings. An additional
    # listing may use a language the package does not support, for example
    # en-US with the product name "Custom Widgets" while the package stays
    # German. productNames holds the product name per Store listing.
    $packageLanguages = @($Config.packageLanguages | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
    $listingLanguages = @($Config.listingLanguages | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })

    if ($packageLanguages.Count -eq 0) {
        $problems += 'store.config.json: packageLanguages is empty. List the languages of the package resources.'
    }

    if ($listingLanguages.Count -eq 0) {
        $problems += 'store.config.json: listingLanguages is empty.'
    }

    if ($packageLanguages.Count -gt 0) {
        if ($Manifest.Resources.Count -eq 0) {
            $problems += 'Manifest: the package declares no <Resource Language="..."/> entries.'
        }

        foreach ($language in $Manifest.Resources) {
            if ($packageLanguages -notcontains $language) {
                $problems += "Manifest: the resource language '$language' is not listed in store.config.json packageLanguages. Add it there or drop the resource."
            }
        }

        foreach ($language in $packageLanguages) {
            if ($Manifest.Resources -notcontains $language) {
                $problems += "Manifest: the package language '$language' is missing from the package resources."
            }

            if ($listingLanguages.Count -gt 0 -and $listingLanguages -notcontains $language) {
                $problems += "store.config.json: the package language '$language' has no Store listing in listingLanguages."
            }
        }
    }

    $productNames = $Config.productNames
    foreach ($language in $listingLanguages) {
        $productName = ''
        if ($productNames) {
            $property = $productNames.PSObject.Properties[$language]
            if ($property) {
                $productName = "$($property.Value)".Trim()
            }
        }

        if ($productName -eq '') {
            $problems += "store.config.json: productNames has no name for the Store listing '$language'. Reserve the name in Partner Center and enter it here."
            continue
        }

        if ($Manifest.DisplayName -eq '' -or $productName -eq $Manifest.DisplayName) {
            continue
        }

        if ($packageLanguages -contains $language) {
            $problems += "store.config.json: productNames '$language' is '$productName', the manifest DisplayName is '$($Manifest.DisplayName)'. Store listing and installed app should use the same name in a package language."
        }
        else {
            $notes += "Store listing '$language' uses the name '$productName'; the installed app keeps the manifest DisplayName '$($Manifest.DisplayName)' (additional listing language without package resources)."
        }
    }

    if ($Manifest.Capabilities -notcontains "$restrictedCapabilityNamespace|runFullTrust") {
        $problems += 'Manifest: rescap:runFullTrust is missing; packaged Win32 apps need it.'
    }
    else {
        $notes += 'Restricted capability rescap:runFullTrust is declared: justify it in Partner Center under Submission options -> Restricted capabilities.'
    }

    if ($Manifest.Capabilities -notcontains "$widgetsCapabilityNamespace|globalMediaControl") {
        $problems += 'Manifest: uap7:globalMediaControl is missing; "Jetzt läuft" cannot read the media session without it.'
    }

    return [pscustomobject]@{
        Problems = $problems
        Notes = $notes
    }
}

# --- Validate -----------------------------------------------------------

Write-Host '==> Reading the package manifest' -ForegroundColor Cyan
$manifest = Read-PackageManifest -Path $manifestPath

$problems = [System.Collections.Generic.List[string]]::new()
$warnings = [System.Collections.Generic.List[string]]::new()
$notes = [System.Collections.Generic.List[string]]::new()
$storeConfig = $null
$storeIdentity = $null

if ($Store) {
    Write-Host "==> Reading the Store configuration ($storeConfigPath)" -ForegroundColor Cyan
    $storeConfig = Read-StoreConfig

    $resolved = Resolve-StoreIdentity -Config $storeConfig -AllowPlaceholder:$AllowPlaceholderIdentity
    $storeIdentity = $resolved.Identity
    $problems.AddRange([string[]]$resolved.Problems)
    $warnings.AddRange([string[]]$resolved.Warnings)

    $manifestCheck = Test-StoreManifest -Manifest $manifest -Config $storeConfig
    $problems.AddRange([string[]]$manifestCheck.Problems)
    $notes.AddRange([string[]]$manifestCheck.Notes)

    # Prove that the Store identity really ends up in a copy of the manifest.
    $probePath = Join-Path ([System.IO.Path]::GetTempPath()) ("customwidgets-store-manifest-{0}.xml" -f [guid]::NewGuid().ToString('N'))
    try {
        Write-StoreManifest -SourcePath $manifestPath -DestinationPath $probePath -Identity $storeIdentity
        $injected = Read-PackageManifest -Path $probePath

        if ($injected.Name -ne $storeIdentity.Name) {
            $problems.Add("Manifest injection: identity name is '$($injected.Name)' instead of '$($storeIdentity.Name)'.")
        }

        if ($injected.Publisher -ne $storeIdentity.Publisher) {
            $problems.Add("Manifest injection: publisher is '$($injected.Publisher)' instead of '$($storeIdentity.Publisher)'.")
        }

        if ($storeIdentity.PublisherDisplayName -ne '' -and $injected.PublisherDisplayName -ne $storeIdentity.PublisherDisplayName) {
            $problems.Add("Manifest injection: publisher display name is '$($injected.PublisherDisplayName)' instead of '$($storeIdentity.PublisherDisplayName)'.")
        }
    }
    finally {
        Remove-Item -Path $probePath -Force -ErrorAction SilentlyContinue
    }
}
else {
    if ($AllowPlaceholderIdentity) {
        $warnings.Add('-AllowPlaceholderIdentity only affects -Store builds and is ignored.')
    }

    if ($manifest.Version -notmatch '^\d+\.\d+\.\d+\.\d+$') {
        $problems.Add("Manifest: version '$($manifest.Version)' is not a four-part package version.")
    }

    if ($manifest.Name -ne $placeholderIdentityName -or $manifest.Publisher -ne $placeholderPublisher) {
        $warnings.Add('The manifest carries a non-development identity; sideloading then needs a matching trusted certificate.')
    }
}

# Release notes are part of the Store submission (and of Toolbox's release
# convention): a Store build fails without a non-empty "### Neu in <version>".
$releaseNotesPath = Join-Path $repoRoot '.github\windows-release-notes.md'
if ($Store) {
    $shortVersion = $manifest.Version -replace '\.0$', ''
    if (-not (Test-Path $releaseNotesPath)) {
        $problems.Add("Release notes not found at '$releaseNotesPath'.")
    }
    elseif (-not (Select-String -Path $releaseNotesPath -Pattern "^### Neu in $([regex]::Escape($shortVersion))\s*$" -Quiet)) {
        $problems.Add("Release notes: add '### Neu in $shortVersion' with at least one bullet to '$releaseNotesPath'.")
    }
    else {
        $releaseNotesText = Get-Content -Path $releaseNotesPath -Raw
        $start = $releaseNotesText.IndexOf("### Neu in $shortVersion")
        $rest = $releaseNotesText.Substring($start + "### Neu in $shortVersion".Length)
        $next = $rest.IndexOf('###')
        if ($next -ge 0) {
            $rest = $rest.Substring(0, $next)
        }

        if (-not ($rest -split "`n" | Where-Object { $_.TrimStart().StartsWith('- ') })) {
            $problems.Add("Release notes: the section '### Neu in $shortVersion' needs at least one bullet.")
        }
    }
}

foreach ($warning in $warnings) {
    Write-Host "Warning: $warning" -ForegroundColor Yellow
}

foreach ($note in $notes) {
    Write-Host "Note: $note" -ForegroundColor Yellow
}

if ($problems.Count -gt 0) {
    Write-Host ''
    Write-Host 'The Store build is not ready:' -ForegroundColor Red
    foreach ($problem in $problems) {
        Write-Host "  - $problem" -ForegroundColor Red
    }
    Write-Host ''
    exit 1
}

if ($Check) {
    Write-Host ''
    Write-Host 'Store readiness check passed.' -ForegroundColor Green
    Write-Host "  Identity:    $($storeIdentity.Name)"
    Write-Host "  Publisher:   $($storeIdentity.Publisher)"
    Write-Host "  Display:     $($storeIdentity.PublisherDisplayName)"
    Write-Host "  Version:     $($manifest.Version)"
    Write-Host "  Languages:   $($manifest.Resources -join ', ')"
    foreach ($language in @($storeConfig.listingLanguages | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })) {
        $listingName = $storeConfig.productNames.PSObject.Properties[$language]
        Write-Host "  Listing ${language}: $(if ($listingName) { $listingName.Value } else { '(kein Name)' })"
    }
    Write-Host "  AppListEntry: $(if ($manifest.AppListEntry) { $manifest.AppListEntry } else { 'Start menu entry' })"
    if ($storeIdentity.StoreId -ne '') {
        Write-Host "  Store link:  ms-windows-store://pdp/?ProductId=$($storeIdentity.StoreId)"
    }
    Write-Host ''
    exit 0
}

# --- Tests --------------------------------------------------------------

if (-not $SkipTests) {
    & (Join-Path $scriptRoot 'Test.ps1') -Configuration $Configuration
}

# --- Prepare the signing certificate ------------------------------------

# Import and validate the key before the slow publish: a wrong password, a
# missing file or a publisher mismatch then fails in seconds instead of after
# the build.
$signingCertificate = $null
if (-not $SkipSign -and -not $Store) {
    $signingCertificate = Resolve-SigningCertificate -Publisher $manifest.Publisher -PfxPath $CertificatePath -Password $CertificatePassword
}

# --- Build --------------------------------------------------------------

$version = $manifest.Version
$isTestBuild = $Store -and $AllowPlaceholderIdentity
$packageFileName = if ($Store) {
    if ($isTestBuild) { "CustomWidgets-test-$version.appx" } else { "CustomWidgets-$version.appx" }
}
else {
    'CustomWidgets.msix'
}
$packagePath = Join-Path $outputRoot $packageFileName

if ($Store -and $SkipSign) {
    Write-Host 'Store packages are never signed locally; -SkipSign is ignored.' -ForegroundColor Yellow
}

Write-Host '==> Cleaning output' -ForegroundColor Cyan
Remove-Item -Path $publishDir, $layoutDir -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item -Path $packagePath -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $publishDir, $layoutDir | Out-Null

Write-Host '==> Publishing self-contained provider (win-x64)' -ForegroundColor Cyan
$publishArguments = @(
    $projectPath,
    '--configuration', $Configuration,
    '--runtime', 'win-x64',
    '--self-contained', 'true',
    '-p:WindowsAppSDKSelfContained=true'
)

# Store packages must not contain the self-updater; the STORE_BUILD constant
# replaces it with a stub. Verify-Appx.ps1 checks that the endpoint is gone.
if ($Store) {
    $publishArguments += '-p:StoreBuild=true'
}

$publishArguments += @('--output', $publishDir)

& dotnet publish @publishArguments

if ($LASTEXITCODE -ne 0) {
    throw 'dotnet publish failed.'
}

Write-Host '==> Assembling MSIX layout' -ForegroundColor Cyan
Copy-Item -Path (Join-Path $publishDir '*') -Destination $layoutDir -Recurse -Force

if ($Store) {
    Write-Host '==> Writing the Store manifest (identity from store.config.json)' -ForegroundColor Cyan
    Write-StoreManifest -SourcePath $manifestPath -DestinationPath (Join-Path $layoutDir 'AppxManifest.xml') -Identity $storeIdentity

    $packagedManifest = Read-PackageManifest -Path (Join-Path $layoutDir 'AppxManifest.xml')
    if ($packagedManifest.Name -ne $storeIdentity.Name -or $packagedManifest.Publisher -ne $storeIdentity.Publisher) {
        throw 'The packaged manifest does not carry the Store identity.'
    }
}
else {
    Copy-Item -Path $manifestPath -Destination (Join-Path $layoutDir 'AppxManifest.xml') -Force
}

# Debug symbols are not needed in the shipped package.
Get-ChildItem -Path $layoutDir -Filter '*.pdb' -Recurse -File | Remove-Item -Force

$makeAppx = Find-BuildTool -Name 'makeappx.exe'
if (-not $makeAppx) {
    throw 'makeappx.exe was not found. Restore the Microsoft.Windows.SDK.BuildTools NuGet package first.'
}

Write-Host '==> Packing the package' -ForegroundColor Cyan
& $makeAppx.FullName pack /d $layoutDir /p $packagePath /o
if ($LASTEXITCODE -ne 0) {
    throw 'makeappx failed.'
}

$sizeMb = [Math]::Round((Get-Item $packagePath).Length / 1MB, 1)

if ($Store) {
    $hash = (Get-FileHash -Path $packagePath -Algorithm SHA256).Hash.ToLowerInvariant()
    $sumsPath = Join-Path $outputRoot 'SHA256SUMS.txt'
    [System.IO.File]::WriteAllText($sumsPath, "$hash  $packageFileName`n")

    Write-Host ''
    Write-Host "APPX: $packagePath ($sizeMb MB)" -ForegroundColor Green
    Write-Host "SHA256: $hash" -ForegroundColor Green
    Write-Host "Checksums: $sumsPath" -ForegroundColor Green

    if ($isTestBuild) {
        Write-Host 'This is a *-test package with a placeholder identity: never submit it.' -ForegroundColor Yellow
    }
    else {
        Write-Host 'Upload it in Partner Center -> Submission -> Packages; the Store signs the package.' -ForegroundColor Green
    }

    return
}

if (-not $SkipSign) {
    $signTool = Find-BuildTool -Name 'signtool.exe'
    if (-not $signTool) {
        throw 'signtool.exe was not found. Restore the Microsoft.Windows.SDK.BuildTools NuGet package first.'
    }

    $certificate = $signingCertificate

    # The exported certificate always matches the key that signed the package;
    # the release attaches it so an installation can trust the update.
    $cerPath = Join-Path $outputRoot 'dev-cert.cer'
    Export-Certificate -Cert $certificate -FilePath $cerPath | Out-Null

    Write-Host "==> Signing with '$($certificate.Subject)' ($($certificate.Thumbprint))" -ForegroundColor Cyan
    & $signTool.FullName sign /fd SHA256 /sha1 $certificate.Thumbprint $packagePath
    if ($LASTEXITCODE -ne 0) {
        throw 'signtool failed.'
    }
}

Write-Host ''
Write-Host "MSIX: $packagePath ($sizeMb MB)" -ForegroundColor Green
if (-not $SkipSign) {
    $certificateLabel = if ([string]::IsNullOrWhiteSpace($CertificatePath)) { 'Development certificate' } else { 'Signing certificate' }
    Write-Host "${certificateLabel}: $(Join-Path $outputRoot 'dev-cert.cer')" -ForegroundColor Green
    Write-Host 'Install with: powershell -ExecutionPolicy Bypass -File .\scripts\Install.ps1 (as administrator)'
}
