<#
.SYNOPSIS
    Generates the Store window XAML from the single window XAML.

.DESCRIPTION
    The Store build must not contain any updates UI: the window is compiled
    from a copy of DesktopHostWindow.xaml without the update banner, without
    the updates section of the settings, and with a subtitle that does not
    mention updates. The copy is generated from the same
    source on every Store build, so the two variants cannot drift apart. The
    build target in WidgetProvider.csproj runs this script before the XAML is
    compiled.

.PARAMETER SourcePath
    The window XAML with the updates banner.

.PARAMETER DestinationPath
    The generated XAML for the Store build.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File .\scripts\New-StoreWindowXaml.ps1 `
        -SourcePath .\src\WidgetProvider\Desktop\DesktopHostWindow.xaml `
        -DestinationPath .\src\WidgetProvider\obj\StoreWindow\DesktopHostWindow.xaml
#>

[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$SourcePath,

    [Parameter(Mandatory = $true)]
    [string]$DestinationPath)

$ErrorActionPreference = 'Stop'

if (-not (Test-Path -LiteralPath $SourcePath)) {
    throw "Window XAML not found at '$SourcePath'."
}

$document = New-Object System.Xml.XmlDocument
$document.Load((Resolve-Path -LiteralPath $SourcePath).Path)

$namespaceManager = New-Object System.Xml.XmlNamespaceManager($document.NameTable)
$namespaceManager.AddNamespace('default', 'http://schemas.microsoft.com/winfx/2006/xaml/presentation')
$namespaceManager.AddNamespace('x', 'http://schemas.microsoft.com/winfx/2006/xaml')

$banner = $document.SelectSingleNode(
    '/default:Window/default:Grid/default:Border[@x:Name="UpdateBanner"]',
    $namespaceManager)

if ($null -eq $banner) {
    throw "The window XAML at '$SourcePath' has no 'UpdateBanner' element to remove."
}

[void]$banner.ParentNode.RemoveChild($banner)

# The settings panel carries its own manual update check. It lives inside the
# left column of the settings grid, so the name is the stable anchor.
$updateSection = $document.SelectSingleNode(
    '/default:Window/default:Grid/default:Grid[@x:Name="SettingsOverlay"]//default:StackPanel[@x:Name="SettingsUpdateSection"]',
    $namespaceManager)

if ($null -eq $updateSection) {
    throw "The window XAML at '$SourcePath' has no 'SettingsUpdateSection' element to remove."
}

[void]$updateSection.ParentNode.RemoveChild($updateSection)

# The subtitle must not announce an updates section in the Store build. Only
# ASCII literals here: Windows PowerShell reads BOM-less scripts as ANSI and
# would mangle the umlaut in the rest of the sentence.
$subtitle = $document.SelectSingleNode(
    '/default:Window/default:Grid/default:Grid[@x:Name="SettingsOverlay"]//default:TextBlock[@x:Name="SettingsSubtitleText"]',
    $namespaceManager)

if ($null -eq $subtitle) {
    throw "The window XAML at '$SourcePath' has no 'SettingsSubtitleText' element to rewrite."
}

$subtitlePattern = 'Werte, Design und Updates'
$subtitleText = $subtitle.GetAttribute('Text')
if (-not $subtitleText.Contains($subtitlePattern)) {
    throw "The settings subtitle no longer contains '$subtitlePattern'; update New-StoreWindowXaml.ps1."
}

$subtitle.SetAttribute('Text', $subtitleText.Replace($subtitlePattern, 'Werte und Design'))

$directory = Split-Path -Parent $DestinationPath
if ($directory -and -not (Test-Path -LiteralPath $directory)) {
    New-Item -ItemType Directory -Path $directory | Out-Null
}

$settings = New-Object System.Xml.XmlWriterSettings
$settings.Indent = $true
$settings.IndentChars = '    '
$settings.NewLineChars = "`r`n"
$settings.OmitXmlDeclaration = $document.FirstChild -is [System.Xml.XmlDeclaration] -eq $false

$tempPath = "$DestinationPath.tmp"
try {
    $writer = [System.Xml.XmlWriter]::Create($tempPath, $settings)
    try {
        $document.Save($writer)
    }
    finally {
        $writer.Dispose()
    }

    # Replace the file in one step, so an interrupted build never leaves a
    # half written XAML that the next build would treat as up to date.
    Move-Item -LiteralPath $tempPath -Destination $DestinationPath -Force
}
catch {
    Remove-Item -LiteralPath $tempPath -Force -ErrorAction SilentlyContinue
    throw
}

Write-Host "Generated Store window XAML: $DestinationPath"
