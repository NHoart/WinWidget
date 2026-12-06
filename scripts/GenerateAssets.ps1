[CmdletBinding()]
param(
    [string]$OutputRoot,
    [string]$PalettePath,
    [switch]$Check
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$scriptRoot = $PSScriptRoot
if ([string]::IsNullOrEmpty($scriptRoot)) {
    $scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
}

# The window XAML owns the palette. The app paints its cards from those brushes
# and the picker artwork below reads the very same values, so app and picker
# cannot drift apart. Only the light picker preview adds neutral tones of its
# own, because the host itself is dark-only.
if ([string]::IsNullOrEmpty($PalettePath)) {
    $PalettePath = Join-Path $scriptRoot '..\src\WidgetProvider\Desktop\DesktopHostWindow.xaml'
}

if ([string]::IsNullOrEmpty($OutputRoot)) {
    $OutputRoot = Join-Path $scriptRoot '..\src\WidgetProvider\Assets'
}

$PalettePath = [System.IO.Path]::GetFullPath($PalettePath)
$OutputRoot = [System.IO.Path]::GetFullPath($OutputRoot)

# The picker artwork reuses the metric labels from the app so the mock cannot
# drift from the cards. Reading the constants keeps this script free of a
# second copy of the labels.
$metricLabelsPath = Join-Path $scriptRoot '..\src\WidgetProvider\SystemMetricLabels.cs'
$metricLabelsSource = [System.IO.File]::ReadAllText($metricLabelsPath, [System.Text.UTF8Encoding]::new($false, $true))

function Read-MetricLabel([string]$Name) {
    $match = [regex]::Match($metricLabelsSource, 'public const string ' + $Name + ' = "([^"]+)";')
    if (-not $match.Success) {
        throw "SystemMetricLabels.cs has no $Name label."
    }

    return $match.Groups[1].Value
}

$metricLabels = [ordered]@{
    Cpu = Read-MetricLabel 'Cpu'
    Ram = Read-MetricLabel 'Ram'
    Gpu = Read-MetricLabel 'Gpu'
    Battery = Read-MetricLabel 'Battery'
}

function Convert-WpfColor {
    param(
        [string]$Value,
        [string]$Key
    )

    $text = "$Value".Trim()
    if (-not $text.StartsWith('#')) {
        throw "The colour of '$Key' ('$Value') is not a hex value."
    }

    $hex = $text.Substring(1)
    if ($hex.Length -eq 6) {
        $hex = 'FF' + $hex
    }

    if ($hex.Length -ne 8) {
        throw "The colour of '$Key' ('$Value') must be #RRGGBB or #AARRGGBB."
    }

    return [System.Drawing.Color]::FromArgb(
        [Convert]::ToInt32($hex.Substring(0, 2), 16),
        [Convert]::ToInt32($hex.Substring(2, 2), 16),
        [Convert]::ToInt32($hex.Substring(4, 2), 16),
        [Convert]::ToInt32($hex.Substring(6, 2), 16))
}

function Read-PickerPalette {
    param([string]$Path)

    if (-not (Test-Path -LiteralPath $Path)) {
        throw "Window XAML not found at '$Path'. The asset palette is read from it."
    }

    $document = New-Object System.Xml.XmlDocument
    $document.Load((Resolve-Path -LiteralPath $Path).Path)

    $namespaces = New-Object System.Xml.XmlNamespaceManager($document.NameTable)
    $namespaces.AddNamespace('default', 'http://schemas.microsoft.com/winfx/2006/xaml/presentation')
    $namespaces.AddNamespace('x', 'http://schemas.microsoft.com/winfx/2006/xaml')

    function Get-BrushColor {
        param(
            [string]$Key,
            [int]$Stop = 0
        )

        $brush = $document.SelectSingleNode("//*[@x:Key='$Key']", $namespaces)
        if ($null -eq $brush) {
            throw "The window XAML at '$Path' has no resource with the key '$Key'."
        }

        if ($brush.LocalName -eq 'SolidColorBrush') {
            return Convert-WpfColor -Value $brush.Color -Key $Key
        }

        if ($brush.LocalName -eq 'LinearGradientBrush') {
            $stops = @($brush.SelectNodes('default:GradientStop', $namespaces))
            if ($stops.Count -le $Stop) {
                throw "The brush '$Key' has no gradient stop at index $Stop."
            }

            return Convert-WpfColor -Value $stops[$Stop].Color -Key $Key
        }

        throw "The resource '$Key' is not a brush the asset generator can read."
    }

    function Get-Opaque {
        param([System.Drawing.Color]$Color)

        return [System.Drawing.Color]::FromArgb(255, $Color.R, $Color.G, $Color.B)
    }

    $cardTop = Get-Opaque (Get-BrushColor -Key 'CardBrush' -Stop 0)
    $accent = Get-BrushColor -Key 'AccentBrush'

    # A darker tone of the same accent: brand tiles and the light picker preview
    # need more contrast than the near-white accent offers.
    $accentDark = New-Tone -Color $accent -Factor 0.65

    return @{
        CardTop      = $cardTop
        CardBottom   = Get-Opaque (Get-BrushColor -Key 'CardBrush' -Stop 1)
        CardBorder   = Get-BrushColor -Key 'CardBorderBrush' -Stop 0
        Primary      = Get-BrushColor -Key 'PrimaryTextBrush'
        Secondary    = Get-BrushColor -Key 'SecondaryTextBrush'
        Tertiary     = Get-BrushColor -Key 'TertiaryTextBrush'
        Accent       = $accent
        AccentDark   = $accentDark
        Track        = Get-BrushColor -Key 'TrackBrush'
        CoverSurface = Get-BrushColor -Key 'CoverSurfaceBrush'
        CoverFrame   = Get-BrushColor -Key 'CoverFrameBrush'
        TileStart    = $accentDark
        TileEnd      = $cardTop
    }
}

function New-Tone {
    param(
        [System.Drawing.Color]$Color,
        [double]$Factor
    )

    return [System.Drawing.Color]::FromArgb(
        255,
        [int][Math]::Round($Color.R * $Factor),
        [int][Math]::Round($Color.G * $Factor),
        [int][Math]::Round($Color.B * $Factor))
}

function New-RoundedPath {
    param([float]$X, [float]$Y, [float]$Width, [float]$Height, [float]$Radius)

    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $diameter = [Math]::Min($Radius * 2, [Math]::Min($Width, $Height))
    $path.AddArc($X, $Y, $diameter, $diameter, 180, 90)
    $path.AddArc($X + $Width - $diameter, $Y, $diameter, $diameter, 270, 90)
    $path.AddArc($X + $Width - $diameter, $Y + $Height - $diameter, $diameter, $diameter, 0, 90)
    $path.AddArc($X, $Y + $Height - $diameter, $diameter, $diameter, 90, 90)
    $path.CloseFigure()
    return $path
}

function Get-LightPreviewPalette {
    param([hashtable]$Palette)

    # The host has no light design, but Windows' light picker still shows these
    # screenshots, so they need their own neutral furniture. The accent stays a
    # tone of the window palette.
    $card = [System.Drawing.ColorTranslator]::FromHtml('#F8F9FA')

    return @{
        CardTop      = $card
        CardBottom   = $card
        CardBorder   = [System.Drawing.Color]::FromArgb(30, 0, 0, 0)
        Primary      = [System.Drawing.ColorTranslator]::FromHtml('#1B1D20')
        Secondary    = [System.Drawing.ColorTranslator]::FromHtml('#5C6066')
        Tertiary     = [System.Drawing.ColorTranslator]::FromHtml('#7C8086')
        Accent       = $Palette.AccentDark
        Track        = [System.Drawing.ColorTranslator]::FromHtml('#DADDE2')
        CoverSurface = [System.Drawing.Color]::FromArgb(14, 0, 0, 0)
        CoverFrame   = [System.Drawing.Color]::FromArgb(24, 0, 0, 0)
    }
}

function New-Icon {
    param(
        [string]$Root,
        [string]$FileName,
        [int]$Size,
        [System.Drawing.Color]$Color1,
        [System.Drawing.Color]$Color2,
        [ValidateSet('Note', 'Bars', 'Mark')]
        [string]$Kind
    )

    $bitmap = [System.Drawing.Bitmap]::new($Size, $Size)
    $bitmap.SetResolution(96, 96)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $graphics.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
    $graphics.Clear([System.Drawing.Color]::Transparent)

    $path = New-RoundedPath 0 0 $Size $Size ($Size * 0.22)
    $rect = [System.Drawing.Rectangle]::new(0, 0, $Size, $Size)
    $brush = [System.Drawing.Drawing2D.LinearGradientBrush]::new($rect, $Color1, $Color2, 45.0)
    $graphics.FillPath($brush, $path)

    # Glyph ink on the tinted tile, with stepped emphasis per shape.
    $ink = [System.Drawing.Color]::FromArgb(255, 255, 255, 255)

    switch ($Kind) {
        'Note' {
            $font = [System.Drawing.Font]::new('Segoe UI Symbol', $Size * 0.55, [System.Drawing.FontStyle]::Regular, [System.Drawing.GraphicsUnit]::Pixel)
            $format = [System.Drawing.StringFormat]::new()
            $format.Alignment = [System.Drawing.StringAlignment]::Center
            $format.LineAlignment = [System.Drawing.StringAlignment]::Center
            $textBrush = [System.Drawing.SolidBrush]::new($ink)
            $graphics.DrawString([char]0x266A, $font, $textBrush, [System.Drawing.RectangleF]::new(0, 0, $Size, $Size * 0.98), $format)
            $textBrush.Dispose()
            $format.Dispose()
            $font.Dispose()
        }
        'Bars' {
            $barWidth = $Size * 0.12
            $gap = $Size * 0.09
            $baseY = $Size * 0.72
            $heights = @(($Size * 0.22), ($Size * 0.40), ($Size * 0.58))
            $colors = @(
                [System.Drawing.Color]::FromArgb(170, $ink),
                [System.Drawing.Color]::FromArgb(215, $ink),
                $ink
            )
            for ($i = 0; $i -lt 3; $i++) {
                $x = $Size * 0.28 + $i * ($barWidth + $gap)
                $barPath = New-RoundedPath $x ($baseY - $heights[$i]) $barWidth $heights[$i] ($barWidth / 2)
                $barBrush = [System.Drawing.SolidBrush]::new($colors[$i])
                $graphics.FillPath($barBrush, $barPath)
                $barBrush.Dispose()
                $barPath.Dispose()
            }
        }
        'Mark' {
            $cell = $Size * 0.19
            $gap = $Size * 0.07
            $start = ($Size - ($cell * 2 + $gap)) / 2
            $alpha = @(255, 190, 190, 255)
            $index = 0
            for ($row = 0; $row -lt 2; $row++) {
                for ($column = 0; $column -lt 2; $column++) {
                    $x = $start + $column * ($cell + $gap)
                    $y = $start + $row * ($cell + $gap)
                    $cellPath = New-RoundedPath $x $y $cell $cell ($cell * 0.24)
                    $cellBrush = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb($alpha[$index], $ink))
                    $graphics.FillPath($cellBrush, $cellPath)
                    $cellBrush.Dispose()
                    $cellPath.Dispose()
                    $index++
                }
            }
        }
    }

    $destination = Join-Path $Root $FileName
    $bitmap.Save($destination, [System.Drawing.Imaging.ImageFormat]::Png)

    $brush.Dispose()
    $path.Dispose()
    $graphics.Dispose()
    $bitmap.Dispose()
    if (-not $Quiet) {
        Write-Host "Created $FileName"
    }
}

function Draw-Text {
    param(
        [System.Drawing.Graphics]$Graphics,
        [string]$Text,
        [System.Drawing.Font]$Font,
        [System.Drawing.Brush]$Brush,
        [float]$X,
        [float]$Y,
        [float]$Width,
        [float]$Height,
        [string]$Align = 'Near'
    )

    $format = [System.Drawing.StringFormat]::new()
    $format.Alignment = [System.Drawing.StringAlignment]::$Align
    $format.LineAlignment = [System.Drawing.StringAlignment]::Center
    $format.Trimming = [System.Drawing.StringTrimming]::EllipsisCharacter
    $format.FormatFlags = [System.Drawing.StringFormatFlags]::NoWrap
    $rect = [System.Drawing.RectangleF]::new($X, $Y, $Width, $Height)
    $Graphics.DrawString($Text, $Font, $Brush, $rect, $format)
    $format.Dispose()
}

function New-Screenshot {
    param(
        [string]$Root,
        [string]$FileName,
        [bool]$Dark,
        [ValidateSet('NowPlaying', 'System')]
        [string]$Kind,
        [hashtable]$Palette
    )

    $width = 300
    $height = 304
    $bitmap = [System.Drawing.Bitmap]::new($width, $height)
    $bitmap.SetResolution(96, 96)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $graphics.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
    $graphics.Clear([System.Drawing.Color]::Transparent)

    $colors = if ($Dark) { $Palette } else { Get-LightPreviewPalette -Palette $Palette }

    $cardPath = New-RoundedPath 0.5 0.5 ($width - 1) ($height - 1) 18
    $cardRect = [System.Drawing.Rectangle]::new(0, 0, $width, $height)
    $cardBrush = [System.Drawing.Drawing2D.LinearGradientBrush]::new($cardRect, $colors.CardTop, $colors.CardBottom, 90.0)
    $graphics.FillPath($cardBrush, $cardPath)
    $borderPen = [System.Drawing.Pen]::new($colors.CardBorder, 1)
    $graphics.DrawPath($borderPen, $cardPath)

    $primaryBrush = [System.Drawing.SolidBrush]::new($colors.Primary)
    $secondaryBrush = [System.Drawing.SolidBrush]::new($colors.Secondary)
    $tertiaryBrush = [System.Drawing.SolidBrush]::new($colors.Tertiary)
    $accentBrush = [System.Drawing.SolidBrush]::new($colors.Accent)

    if ($Kind -eq 'NowPlaying') {
        $labelFont = [System.Drawing.Font]::new('Segoe UI', 10, [System.Drawing.FontStyle]::Bold, [System.Drawing.GraphicsUnit]::Pixel)
        $titleFont = [System.Drawing.Font]::new('Segoe UI', 18, [System.Drawing.FontStyle]::Bold, [System.Drawing.GraphicsUnit]::Pixel)
        $bodyFont = [System.Drawing.Font]::new('Segoe UI', 13, [System.Drawing.FontStyle]::Regular, [System.Drawing.GraphicsUnit]::Pixel)
        $smallFont = [System.Drawing.Font]::new('Segoe UI', 11, [System.Drawing.FontStyle]::Regular, [System.Drawing.GraphicsUnit]::Pixel)

        Draw-Text $graphics 'JETZT LÄUFT' $labelFont $accentBrush 20 20 260 18
        Draw-Text $graphics 'Midnight City' $titleFont $primaryBrush 20 52 260 30
        Draw-Text $graphics 'M83' $bodyFont $secondaryBrush 20 84 260 20

        # The cover shows the host's own placeholder, not invented artwork.
        $artRect = [System.Drawing.RectangleF]::new(20, 120, 104, 104)
        $artPath = New-RoundedPath 20 120 104 104 10
        $artBrush = [System.Drawing.SolidBrush]::new($colors.CoverSurface)
        $graphics.FillPath($artBrush, $artPath)
        $artFrame = [System.Drawing.Pen]::new($colors.CoverFrame, 1)
        $graphics.DrawPath($artFrame, $artPath)

        $noteFont = [System.Drawing.Font]::new('Segoe UI Symbol', 34, [System.Drawing.FontStyle]::Regular, [System.Drawing.GraphicsUnit]::Pixel)
        $noteFormat = [System.Drawing.StringFormat]::new()
        $noteFormat.Alignment = [System.Drawing.StringAlignment]::Center
        $noteFormat.LineAlignment = [System.Drawing.StringAlignment]::Center
        $graphics.DrawString([char]0x266A, $noteFont, $tertiaryBrush, $artRect, $noteFormat)

        Draw-Text $graphics 'Hurry Up, We''re Dreaming' $bodyFont $primaryBrush 20 242 260 22
        Draw-Text $graphics 'Album · 2011' $smallFont $tertiaryBrush 20 264 260 18
        Draw-Text $graphics 'Wiedergabe läuft' $smallFont $secondaryBrush 20 282 260 18

        $noteFormat.Dispose()
        $noteFont.Dispose()
        $artFrame.Dispose()
        $artBrush.Dispose()
        $artPath.Dispose()
        $labelFont.Dispose()
        $titleFont.Dispose()
        $bodyFont.Dispose()
        $smallFont.Dispose()
    }
    else {
        $titleFont = [System.Drawing.Font]::new('Segoe UI', 18, [System.Drawing.FontStyle]::Bold, [System.Drawing.GraphicsUnit]::Pixel)
        $smallFont = [System.Drawing.Font]::new('Segoe UI', 11, [System.Drawing.FontStyle]::Regular, [System.Drawing.GraphicsUnit]::Pixel)
        $valueFont = [System.Drawing.Font]::new('Segoe UI', 22, [System.Drawing.FontStyle]::Bold, [System.Drawing.GraphicsUnit]::Pixel)
        $labelFont = [System.Drawing.Font]::new('Segoe UI', 10, [System.Drawing.FontStyle]::Regular, [System.Drawing.GraphicsUnit]::Pixel)

        Draw-Text $graphics 'System' $titleFont $primaryBrush 20 22 260 26
        Draw-Text $graphics 'Aktualisiert um 18:42' $smallFont $secondaryBrush 20 50 260 18

        $values = @('23 %', '61 %', '73 %', '87 %')
        $labels = @($metricLabels.Cpu, $metricLabels.Ram, $metricLabels.Gpu, $metricLabels.Battery)
        $details = @('16 Kerne', '19,5 GB', '7,7 GB', 'Lädt')

        for ($i = 0; $i -lt 4; $i++) {
            $x = 18 + $i * 66
            Draw-Text $graphics $values[$i] $valueFont $primaryBrush $x 90 62 36
            Draw-Text $graphics $labels[$i] $labelFont $secondaryBrush $x 128 62 16

            $trackPath = New-RoundedPath $x 154 56 5 2.5
            $trackBrush = [System.Drawing.SolidBrush]::new($colors.Track)
            $graphics.FillPath($trackBrush, $trackPath)
            $trackBrush.Dispose()
            $trackPath.Dispose()

            $fillWidths = @(13, 34, 41, 49)
            $fillPath = New-RoundedPath $x 154 $fillWidths[$i] 5 2.5
            $fillBrush = [System.Drawing.SolidBrush]::new($colors.Accent)
            $graphics.FillPath($fillBrush, $fillPath)
            $fillBrush.Dispose()
            $fillPath.Dispose()

            Draw-Text $graphics $details[$i] $smallFont $secondaryBrush $x 172 62 18
        }

        $dividerPen = [System.Drawing.Pen]::new($colors.CardBorder, 1)
        $graphics.DrawLine($dividerPen, 20, 218, 280, 218)
        $dividerPen.Dispose()

        Draw-Text $graphics 'Kleine und mittlere Größe' $smallFont $secondaryBrush 20 232 260 18
        Draw-Text $graphics 'Aktualisierung bei Bedarf' $smallFont $secondaryBrush 20 252 260 18

        $titleFont.Dispose()
        $smallFont.Dispose()
        $valueFont.Dispose()
        $labelFont.Dispose()
    }

    $destination = Join-Path $Root $FileName
    $bitmap.Save($destination, [System.Drawing.Imaging.ImageFormat]::Png)

    $accentBrush.Dispose()
    $tertiaryBrush.Dispose()
    $secondaryBrush.Dispose()
    $primaryBrush.Dispose()
    $borderPen.Dispose()
    $cardBrush.Dispose()
    $cardPath.Dispose()
    $graphics.Dispose()
    $bitmap.Dispose()
    if (-not $Quiet) {
        Write-Host "Created $FileName"
    }
}

function New-AllAssets {
    param(
        [string]$Root,
        [hashtable]$Palette
    )

    New-Icon -Root $Root -FileName 'ProviderIcon.png' -Size 64 -Color1 $Palette.TileStart -Color2 $Palette.TileEnd -Kind Mark
    New-Icon -Root $Root -FileName 'NowPlayingIcon.png' -Size 64 -Color1 $Palette.TileStart -Color2 $Palette.TileEnd -Kind Note
    New-Icon -Root $Root -FileName 'SystemIcon.png' -Size 64 -Color1 $Palette.TileStart -Color2 $Palette.TileEnd -Kind Bars
    New-Icon -Root $Root -FileName 'StoreLogo.png' -Size 50 -Color1 $Palette.TileStart -Color2 $Palette.TileEnd -Kind Mark
    New-Icon -Root $Root -FileName 'Square44x44Logo.png' -Size 44 -Color1 $Palette.TileStart -Color2 $Palette.TileEnd -Kind Mark
    New-Icon -Root $Root -FileName 'Square150x150Logo.png' -Size 150 -Color1 $Palette.TileStart -Color2 $Palette.TileEnd -Kind Mark

    New-Screenshot -Root $Root -FileName 'NowPlayingScreenshot.png' -Dark $true -Kind NowPlaying -Palette $Palette
    New-Screenshot -Root $Root -FileName 'NowPlayingScreenshotDark.png' -Dark $true -Kind NowPlaying -Palette $Palette
    New-Screenshot -Root $Root -FileName 'NowPlayingScreenshotLight.png' -Dark $false -Kind NowPlaying -Palette $Palette
    New-Screenshot -Root $Root -FileName 'SystemScreenshot.png' -Dark $true -Kind System -Palette $Palette
    New-Screenshot -Root $Root -FileName 'SystemScreenshotDark.png' -Dark $true -Kind System -Palette $Palette
    New-Screenshot -Root $Root -FileName 'SystemScreenshotLight.png' -Dark $false -Kind System -Palette $Palette
}

$palette = Read-PickerPalette -Path $PalettePath
Write-Host "Palette read from $PalettePath"

# -Check renders the same artwork into a scratch directory and compares it;
# nothing should report individual files in that mode.
$Quiet = [bool]$Check

if ($Check) {
    # Render into a scratch directory and compare: reports checked-in picker
    # artwork that no longer matches the palette in the window XAML.
    $scratch = Join-Path ([System.IO.Path]::GetTempPath()) ("customwidgets-assets-" + [Guid]::NewGuid().ToString('N'))
    $differences = @()

    try {
        New-Item -ItemType Directory -Force -Path $scratch | Out-Null
        New-AllAssets -Root $scratch -Palette $palette

        foreach ($file in @(Get-ChildItem -LiteralPath $scratch -Filter *.png)) {
            $committedPath = Join-Path $OutputRoot $file.Name
            if (-not (Test-Path -LiteralPath $committedPath)) {
                $differences += "$($file.Name) is missing in $OutputRoot"
                continue
            }

            $fresh = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash
            $committed = (Get-FileHash -LiteralPath $committedPath -Algorithm SHA256).Hash
            if ($fresh -ne $committed) {
                $differences += "$($file.Name) no longer matches the palette"
            }
        }

        if (Test-Path -LiteralPath $OutputRoot) {
            foreach ($file in @(Get-ChildItem -LiteralPath $OutputRoot -Filter *.png)) {
                if (-not (Test-Path -LiteralPath (Join-Path $scratch $file.Name))) {
                    $differences += "$($file.Name) is not produced by this script"
                }
            }
        }
    }
    finally {
        Remove-Item -LiteralPath $scratch -Recurse -Force -ErrorAction SilentlyContinue
    }

    if ($differences.Count -gt 0) {
        foreach ($difference in $differences) {
            Write-Host "Asset out of date: $difference"
        }

        Write-Host "Run scripts\GenerateAssets.ps1 to refresh the picker artwork."
        exit 1
    }

    Write-Host "Assets match the palette in $PalettePath."
    exit 0
}

New-Item -ItemType Directory -Force -Path $OutputRoot | Out-Null
New-AllAssets -Root $OutputRoot -Palette $palette
Write-Host "Assets written to $OutputRoot"
