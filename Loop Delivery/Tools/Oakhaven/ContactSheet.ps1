param(
    [string] $Folder = 'Phase2',
    [int] $Columns = 3,
    [int] $Width = 448
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$project = (Resolve-Path "$PSScriptRoot/../..").Path
$files = @(Get-ChildItem (Join-Path $project "Screenshots/$Folder") -File -Filter '*.png' | Sort-Object Name)
if ($files.Length -eq 0) { throw 'No screenshots available yet.' }
$height = [int]($Width * 9 / 16)
$canvas = New-Object Drawing.Bitmap ($Width * $Columns),([int]([Math]::Ceiling($files.Length / $Columns) * ($height + 22)))
$g = [Drawing.Graphics]::FromImage($canvas)
$font = New-Object Drawing.Font 'Segoe UI',10
try {
    $g.Clear([Drawing.Color]::FromArgb(24,36,35))
    $g.InterpolationMode = [Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    for ($i=0; $i -lt $files.Length; $i++) {
        $x = ($i % $Columns) * $Width
        $y = [int]([Math]::Floor($i / $Columns) * ($height+22))
        $im = [Drawing.Image]::FromFile($files[$i].FullName)
        try {
            $g.DrawImage($im,[Drawing.Rectangle]::new($x,$y,$Width,$height))
            $g.DrawString($files[$i].BaseName,$font,[Drawing.Brushes]::Wheat,$x+8,$y+$height+1)
        } finally { $im.Dispose() }
    }
    $dir = [IO.Directory]::CreateDirectory((Join-Path $project 'Library/Oakhaven'))
    $canvas.Save((Join-Path $dir.FullName 'Overview.png'),[Drawing.Imaging.ImageFormat]::Png)
} finally { $font.Dispose(); $g.Dispose(); $canvas.Dispose() }
