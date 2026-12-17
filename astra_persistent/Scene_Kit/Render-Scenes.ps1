<#
Windows only. Run from PowerShell in this directory.
  .\Render-Scenes.ps1 -Scene square
  .\Render-Scenes.ps1 -Scene square -WithGuide
  .\Render-Scenes.ps1 -Verify
Rendering writes to Preview unless you explicitly choose -Publish.
The script only reads existing art. All output stays inside astra_persistent.
#>
[CmdletBinding(DefaultParameterSetName='Preview')]
param(
    [ValidateSet('all','square','office','quay','gino','quarter','atelier','hill','workshop')]
    [string] $Scene = 'all',
    [Parameter(ParameterSetName='Preview')] [switch] $WithGuide,
    [Parameter(ParameterSetName='Verify')] [switch] $Verify,
    [Parameter(ParameterSetName='Publish')] [switch] $Publish,
    [string] $Exteriors,
    [string] $Interiors
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$guideRoot = Split-Path -Parent $PSScriptRoot
$projectRoot = Split-Path -Parent $guideRoot
if (!$Exteriors) { $Exteriors = Join-Path $projectRoot 'Modern_Exteriors_16x16' }
if (!$Interiors) { $Interiors = Join-Path $projectRoot 'moderninteriors-win' }
$roots = @{
    ME = $Exteriors
    MI = $Interiors
    Free = Join-Path $guideRoot 'Downloads/Visual'
}
$sceneFolder = Join-Path $guideRoot 'References/Scenes'
$previewFolder = Join-Path $PSScriptRoot 'Preview'
$paths = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'Sources.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$images = @{}

# Source keys are shared between the eight layouts. Load each original once.
function Get-SceneSprite([string] $Key) {
    if (!$images.ContainsKey($Key)) {
        $path = $paths.PSObject.Properties[$Key].Value
        if (!$path) { throw "No file listed for $Key in Sources.json" }
        $pack, $relative = $path -split '/', 2
        if (!$roots[$pack] -or $relative -match '(^|/)\.\.(/|$)' -or !$relative.EndsWith('.png')) {
            throw "Check the pack and PNG path for $Key"
        }
        $file = Join-Path $roots[$pack] $relative
        if (!(Test-Path -LiteralPath $file -PathType Leaf)) {
            throw "Missing $file. Check the two pack paths in Scene_Kit/README.md."
        }
        $images[$Key] = [System.Drawing.Bitmap]::new((Resolve-Path -LiteralPath $file).Path)
    }
    return $images[$Key]
}

# Shortcuts used in the layouts are crop = [left, top, width, height]
# and offset = [horizontal, vertical]. All values are whole pixels.
function Draw-SceneSprite($Item, $X, $Y) {
    $source = Get-SceneSprite $Item.sprite
    $sx, $sy, $sw, $sh = 0, 0, $source.Width, $source.Height
    if ($Item.crop) { $sx, $sy, $sw, $sh = $Item.crop }
    $width, $height = $sw, $sh
    if ($Item.width) { $width, $height = $Item.width, $Item.height }
    $box = [System.Drawing.Rectangle]::new($X, $Y, $width, $height)
    $pixels = [System.Drawing.GraphicsUnit]::Pixel
    if (!$Item.palette) {
        $canvas.DrawImage($source, $box, [int]$sx, [int]$sy, [int]$sw, [int]$sh, $pixels)
        return
    }

    # The skateboard uses blue in the scene. The original sprite stays red.
    $colours = foreach ($pair in $Item.palette.PSObject.Properties) {
        $mapped = [System.Drawing.Imaging.ColorMap]::new()
        $mapped.OldColor = [System.Drawing.ColorTranslator]::FromHtml($pair.Name)
        $mapped.NewColor = [System.Drawing.ColorTranslator]::FromHtml($pair.Value)
        $mapped
    }
    $tint = [System.Drawing.Imaging.ImageAttributes]::new()
    try {
        $tint.SetRemapTable([System.Drawing.Imaging.ColorMap[]]$colours)
        $canvas.DrawImage($source, $box, [int]$sx, [int]$sy, [int]$sw, [int]$sh, $pixels, $tint)
    } finally { $tint.Dispose() }
}

# Repeat an area of the source sheet. Stop at the room edge even for a partial tile.
function Draw-SceneTiles($Item, $X, $Y) {
    $source = Get-SceneSprite $Item.tile
    $sx, $sy, $sw, $sh = $Item.crop
    if ($sw -le 0 -or $sh -le 0) { throw 'A tile must be at least one pixel wide and tall.' }
    for ($row = 0; $row -lt $Item.height; $row += $sh) {
        $height = [Math]::Min([int]$sh, [int]($Item.height - $row))
        for ($col = 0; $col -lt $Item.width; $col += $sw) {
            $width = [Math]::Min([int]$sw, [int]($Item.width - $col))
            $box = [System.Drawing.Rectangle]::new($X+$col, $Y+$row, $width, $height)
            $canvas.DrawImage($source, $box, [int]$sx, [int]$sy, $width, $height, [System.Drawing.GraphicsUnit]::Pixel)
        }
    }
}

# Each oval is made of four-pixel strips of paving. Align the texture across strips.
function Draw-SceneOval($Item, $Left, $Top) {
    $source = Get-SceneSprite $Item.oval
    $sx, $sy, $sw, $sh = $Item.crop
    $rx, $ry = $Item.rx, $Item.ry
    if ($sw -le 0 -or $sh -lt 4) { throw 'Check the paving crop.' }
    for ($y = -$ry; $y -lt $ry; $y += 4) {
        $v = ($y + 2.0) / $ry
        $half = [int](4 * [Math]::Floor(0.5 + $rx * [Math]::Sqrt(1 - $v*$v) / 4))
        $skip = ($rx - $half) % $sw
        $sourceY = [int]($sy + (($y + $ry) % $sh))
        for ($x = -$half; $x -lt $half; $x += $width) {
            $width = [Math]::Min([int]($sw - $skip), [int]($half - $x))
            $box = [System.Drawing.Rectangle]::new($Left+$Item.cx+$x, $Top+$Item.cy+$y, $width, 4)
            $canvas.DrawImage($source, $box, [int]($sx+$skip), $sourceY, $width, 4, [System.Drawing.GraphicsUnit]::Pixel)
            $skip = 0
        }
    }
}

# The water uses a short row of digits for each row of 16 px tiles.
function Draw-SceneMosaic($Item, $X, $Y) {
    $cell = $Item.cell
    for ($row = 0; $row -lt $Item.rows.Count; $row++) {
        $pattern = $Item.rows[$row]
        for ($col = 0; $col -lt $pattern.Length; $col++) {
            $number = [int]($pattern.Substring($col,1))
            $source = Get-SceneSprite $Item.mosaic[$number]
            $box = [System.Drawing.Rectangle]::new($X+$col*$cell, $Y+$row*$cell, $cell, $cell)
            $canvas.DrawImage($source, $box, 0, 0, [int]$cell, [int]$cell, [System.Drawing.GraphicsUnit]::Pixel)
        }
    }
}

# A flat colour can have two extra hex digits for opacity, from 00 to FF.
function Draw-SceneFill($Item, $X, $Y) {
    $colour = [System.Drawing.ColorTranslator]::FromHtml($Item.fill.Substring(0,7))
    if ($Item.fill.Length -eq 9) {
        $opacity = [Convert]::ToInt32($Item.fill.Substring(7),16)
        $colour = [System.Drawing.Color]::FromArgb($opacity, $colour)
    }
    $brush = [System.Drawing.SolidBrush]::new($colour)
    try { $canvas.FillRectangle($brush, [int]$X, [int]$Y, [int]$Item.width, [int]$Item.height) }
    finally { $brush.Dispose() }
}

function New-ScenePreview([string] $Name) {
    $path = Join-Path $PSScriptRoot "Layouts/$Name.json"
    $layout = Get-Content -LiteralPath $path -Raw -Encoding UTF8 | ConvertFrom-Json
    $bitmap = [System.Drawing.Bitmap]::new($layout.width, $layout.height, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $canvas = [System.Drawing.Graphics]::FromImage($bitmap)
    $output = [System.IO.MemoryStream]::new()
    try {
        $canvas.PageUnit = [System.Drawing.GraphicsUnit]::Pixel
        $canvas.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::Half
        $canvas.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
        $canvas.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::None
        foreach ($layer in $layout.layers) {
            if ($layer.hidden) { continue }
            $left, $top = $layer.offset
            foreach ($item in $layer.items) {
                $x = $left + $item.x
                $y = $top + $item.y
                if ($item.sprite) { Draw-SceneSprite $item $x $y }
                elseif ($item.tile) { Draw-SceneTiles $item $x $y }
                elseif ($item.mosaic) { Draw-SceneMosaic $item $x $y }
                elseif ($item.oval) { Draw-SceneOval $item $left $top }
                elseif ($item.fill) { Draw-SceneFill $item $x $y }
                else { throw "Unknown item in $Name, layer $($layer.name)" }
            }
        }
        $bitmap.Save($output, [System.Drawing.Imaging.ImageFormat]::Png)
        $destination = Join-Path $sceneFolder "$Name.png"
        if ($Verify) {
            $output.Position = 0
            $actual = (Get-FileHash -InputStream $output -Algorithm SHA256).Hash
            $expected = (Get-FileHash -LiteralPath $destination -Algorithm SHA256).Hash
            if ($actual -ne $expected) { throw "Different PNG for $Name. Render a preview to compare." }
            Write-Output "Identical PNG for $Name"
        } else {
            if (!$Publish) {
                [void][System.IO.Directory]::CreateDirectory($previewFolder)
                $destination = Join-Path $previewFolder "$Name.png"
            }
            [System.IO.File]::WriteAllBytes($destination, $output.ToArray())
            Write-Output "Saved $destination"
        }
    } finally {
        $output.Dispose()
        $canvas.Dispose()
        $bitmap.Dispose()
    }
}

# The guide keeps its eight pictures together in one JSON block.
# Replace only the named pictures, leaving the original team guide untouched.
function New-GuidePreview([string[]] $Names) {
    $html = [System.IO.File]::ReadAllText((Join-Path $guideRoot 'Field_Guide.html'))
    $startTag = '<script type="application/json" id="scene-media">'
    $start = $html.IndexOf($startTag, [StringComparison]::Ordinal)
    if ($start -lt 0) { throw 'Cannot find the pictures in Field_Guide.html.' }
    $start += $startTag.Length
    $end = $html.IndexOf('</script>', $start, [StringComparison]::Ordinal)
    if ($end -lt 0) { throw 'The picture list in Field_Guide.html is incomplete.' }
    $original = $html.Substring($start, $end - $start)
    $pictures = $original | ConvertFrom-Json
    $updated = $original
    foreach ($name in $Names) {
        $previous = $pictures.PSObject.Properties[$name].Value
        if (!$previous -or !$previous.StartsWith('data:image/png;base64,')) {
            throw "Could not find the original picture for $name."
        }
        $png = [System.IO.File]::ReadAllBytes((Join-Path $previewFolder "$name.png"))
        $replacement = 'data:image/png;base64,' + [Convert]::ToBase64String($png)
        $updated = $updated.Replace($previous, $replacement)
    }
    $copy = $html.Substring(0, $start) + $updated + $html.Substring($end)
    $path = Join-Path $previewFolder 'Field_Guide.html'
    [System.IO.File]::WriteAllText($path, $copy, [System.Text.UTF8Encoding]::new($false))
    Write-Output "Saved $path"
}

$names = if ($Scene -eq 'all') {
    'square','office','quay','gino','quarter','atelier','hill','workshop'
} else { $Scene.ToLowerInvariant() }

try {
    foreach ($name in $names) { New-ScenePreview $name }
    if ($WithGuide) { New-GuidePreview -Names $names }
} finally {
    foreach ($image in $images.Values) { $image.Dispose() }
}
