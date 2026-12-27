# Run with pwsh -STA -File design-system/clipalka/Export-TurboIcon.ps1 on Windows.
param([string]$Destination = (Join-Path $PSScriptRoot '..\..\src\Clipalka.App\Assets'))
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName WindowsBase, PresentationCore

function New-TurboGradient([string]$Top, [string]$Middle, [string]$Bottom) {
    $brush = [Windows.Media.LinearGradientBrush]::new()
    $brush.EndPoint = [Windows.Point]::new(0.65, 1)
    foreach ($stop in @(@($Top, 0), @($Middle, 0.55), @($Bottom, 1))) {
        $color = [Windows.Media.ColorConverter]::ConvertFromString($stop[0])
        $brush.GradientStops.Add([Windows.Media.GradientStop]::new($color, $stop[1]))
    }
    return $brush
}

function New-TurboFrame([int]$Size) {
    # The 64-unit drawing uses the same 16-degree slope as the replay button.
    # Keep the gaps open and both speed lines visible at tray sizes.
    $mark = if ($Size -le 24) {
        'M15 17 H21 L12.4 47 H6.4 Z M25.5 13 H33 L22.1 51 H14.6 Z M37.5 10 L58 29 Q61.5 32 57 34.6 L24.9 54 Z'
    } else {
        'M15.5 19 H20 L12.55 45 H8.05 Z M24.5 14 H31 L20.68 50 H14.18 Z M36 11 L58 29 Q61.5 32 57 34.5 L23.96 53 Z'
    }
    $tile = New-TurboGradient '#E5D6FF' '#C19FFF' '#945BF3'
    $ink = New-TurboGradient '#312449' '#1A1429' '#120E1B'
    $visual = [Windows.Media.DrawingVisual]::new()
    $dc = $visual.RenderOpen()
    $scale = $Size * 4 / 64
    $dc.PushTransform([Windows.Media.ScaleTransform]::new($scale, $scale))
    $dc.DrawRoundedRectangle($tile, $null, [Windows.Rect]::new(0,0,64,64), 14, 14)
    $dc.DrawGeometry($ink, $null, [Windows.Media.Geometry]::Parse($mark))
    $dc.Pop()
    $dc.Close()

    $bitmap = [Windows.Media.Imaging.RenderTargetBitmap]::new($Size*4, $Size*4, 96, 96, [Windows.Media.PixelFormats]::Pbgra32)
    $bitmap.Render($visual)
    $frame = [Windows.Media.Imaging.TransformedBitmap]::new($bitmap, [Windows.Media.ScaleTransform]::new(0.25, 0.25))
    $encoder = [Windows.Media.Imaging.PngBitmapEncoder]::new()
    $encoder.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($frame))
    $stream = [IO.MemoryStream]::new()
    try {
        $encoder.Save($stream)
        return ,$stream.ToArray()
    } finally { $stream.Dispose() }
}

$sizes = 16, 20, 24, 28, 32, 36, 40, 48, 64, 96, 128, 256
$frames = foreach ($size in $sizes) { New-TurboFrame $size }
$stream = [IO.MemoryStream]::new()
$writer = [IO.BinaryWriter]::new($stream)
try {
    $writer.Write([uint16]0)
    $writer.Write([uint16]1)
    $writer.Write([uint16]$sizes.Count)
    $offset = 6 + 16 * $sizes.Count
    for ($i = 0; $i -lt $sizes.Count; $i++) {
        $edge = [byte]($sizes[$i] % 256) # ICO encodes 256 as zero.
        $writer.Write([byte[]]@($edge, $edge, 0, 0))
        $writer.Write([uint16]1)
        $writer.Write([uint16]32)
        $writer.Write([uint32]$frames[$i].Length)
        $writer.Write([uint32]$offset)
        $offset += $frames[$i].Length
    }
    foreach ($frame in $frames) { $writer.Write([byte[]]$frame) }
    [IO.File]::WriteAllBytes((Join-Path $Destination 'clipalka.ico'), $stream.ToArray())
    [IO.File]::WriteAllBytes((Join-Path $Destination 'clipalka-icon.png'), (New-TurboFrame 512))
} finally { $writer.Dispose() }
