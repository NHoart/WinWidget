<#
.SYNOPSIS
    Generates the Store window XAML from the single window XAML.

.DESCRIPTION
    The Store build must not contain the updates banner: the window is compiled
    from a copy of DesktopHostWindow.xaml without the banner. The copy is
    generated from the same source on every Store build, so the two variants
    cannot drift apart. The build target in WidgetProvider.csproj runs this
    script before the XAML is compiled.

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
