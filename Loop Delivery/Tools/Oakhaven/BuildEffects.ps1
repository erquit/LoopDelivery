# Rebuild Oakhaven's animated sprite sheets from the team's local source art.
[CmdletBinding()]
param()

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$project = (Resolve-Path "$PSScriptRoot/../..").Path
$reference = Join-Path $project '../astra_persistent'
$exteriors = Join-Path $project '../asset_packs/modernexteriors-win/Modern_Exteriors_16x16'
$target = Join-Path $project 'Assets/_Game/Sprites/Oakhaven/Effects'
[void][IO.Directory]::CreateDirectory($target)

$sources = Get-Content (Join-Path $reference 'Scene_Kit/Sources.json') -Raw | ConvertFrom-Json
$sheets = [ordered]@{
    Fountain = $sources.'ani:Garden_Fountain_5'
    Hours = $sources.'ani:School_Clock_Tower_Hand_Hours'
    Minutes = $sources.'ani:School_Clock_Tower_Hand_Minutes'
}
foreach ($sheet in $sheets.GetEnumerator()) {
    $path = $sheet.Value.Substring('ME/'.Length)
    Copy-Item -LiteralPath (Join-Path $exteriors $path) -Destination (Join-Path $target "$($sheet.Key).png")
}

$particles = [Drawing.Bitmap]::new((Join-Path $reference 'Downloads/Effects/Smoke & Fire.png'))
try {
    $crops = [ordered]@{ Smoke = 0; Fire = 32 }
    foreach ($crop in $crops.GetEnumerator()) {
        $rect = [Drawing.Rectangle]::new(0, $crop.Value, 64, 32)
        $sheet = $particles.Clone($rect, [Drawing.Imaging.PixelFormat]::Format32bppArgb)
        try {
            $sheet.Save((Join-Path $target "$($crop.Key).png"), [Drawing.Imaging.ImageFormat]::Png)
        } finally { $sheet.Dispose() }
    }
} finally { $particles.Dispose() }
