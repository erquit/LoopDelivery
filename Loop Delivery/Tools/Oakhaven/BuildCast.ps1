# Rebuild the NPC sheets directly from the licensed LimeZu Character Generator.
# Run from any directory with Windows PowerShell. No Unity dependencies.
[CmdletBinding()]
param()

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$project = (Resolve-Path "$PSScriptRoot/../..").Path
$source = (Resolve-Path "$project/../asset_packs/moderninteriors-win/2_Characters/Character_Generator").Path
$target = Join-Path $project 'Assets/_Game/Sprites/Oakhaven/Cast'
[void][IO.Directory]::CreateDirectory($target)

# Body, eyes, outfit, hairstyle, then accessories in painter's order.
$cast = [ordered]@{
    Beppe     = '07 01 06_01 12_05 12_Mustache_04 06_Policeman_Hat_01'
    Rosa      = '02 01 14_01 07_01 18_Chef_01'
    Ivo       = '02 01 05_03 19_05 15_Glasses_06'
    Marta     = '04 01 06_03 07_04'
    Nico      = '07 01 16_01 05_04 11_Beanie_01 03_Backpack_01'
    Teo       = '07 01 14_02 05_04'
    Ada       = '07 01 13_03 26_04'
    Gino      = '03 02 22_02 02_05 13_Beard_04'
    Simo      = '03 02 18_01 12_06 11_Beanie_04'
    Fisherman = '01 01 25_03 12_06 08_Detective_Hat_03 13_Beard_02'
    Vera      = '01 01 22_04 26_07 15_Glasses_01'
    Elia      = '04 02 22_03 11_04'
    Marco     = '07 01 22_01 12_03 04_Snapback_02'
    Arthur    = '02 03 05_02 14_05 16_Monocle_01 12_Mustache_04'
}

function Set-PostalEmblem([Drawing.Bitmap]$sheet) {
    # Anchor the gold envelope to the moving top of the cap in each front view.
    $gold = [Drawing.Color]::FromArgb(249,183,74)
    $fold = [Drawing.Color]::FromArgb(151,81,48)
    $light = [Drawing.Color]::FromArgb(255,230,149)
    foreach ($row in 0,4) {
        foreach ($frame in 0..5) {
            $x = 16*$frame + 5
            $y = 32*$row
            while ($y -lt 32*$row+12 -and $sheet.GetPixel($x+3,$y).A -eq 0) { $y++ }
            $y += 5
            foreach ($i in 0..5) {
                $sheet.SetPixel($x+$i,$y,$light)
                $sheet.SetPixel($x+$i,$y+1,$gold)
                $sheet.SetPixel($x+$i,$y+2,$gold)
                $sheet.SetPixel($x+$i,$y+[Math]::Min($i,5-$i),$fold)
            }
        }
    }
}

# Source rows 1 and 2 have right/up/left/down groups. Row 4 starts seated right.
# Output rows have six 16x32 frames each, top down. Preserve the native foot anchor.
$sourceColumns = 18,12,0,6,18,12,0,6,0
$sourceRows = 1,1,1,1,2,2,2,2,4
foreach ($name in $cast.Keys) {
    $ids = $cast[$name].Split(' ')
    $paths = @(
        "Bodies/16x16/Body_$($ids[0]).png"
        "Eyes/16x16/Eyes_$($ids[1]).png"
        "Outfits/16x16/Outfit_$($ids[2]).png"
        "Hairstyles/16x16/Hairstyle_$($ids[3]).png"
        for ($i=4; $i -lt $ids.Length; $i++) { "Accessories/16x16/Accessory_$($ids[$i]).png" }
    )
    $sheet = [Drawing.Bitmap]::new(96,288)
    try {
        $graphics = [Drawing.Graphics]::FromImage($sheet)
        try {
            foreach ($path in $paths) {
                $layer = [Drawing.Bitmap]::new((Join-Path $source $path))
                try {
                    # Lift low brims clear of the eyes. These layers have enough
                    # transparent padding above and below every source frame.
                    $lift = 0
                    if ($path -match 'Policeman_Hat|Snapback|Beanie') { $lift = 2 }
                    for ($r=0; $r -lt 9; $r++) {
                        $graphics.SetClip([Drawing.Rectangle]::new(0,32*$r,96,32))
                        $graphics.DrawImageUnscaled($layer, -16*$sourceColumns[$r], 32*($r-$sourceRows[$r])-$lift)
                    }
                } finally { $layer.Dispose() }
            }
        } finally { $graphics.Dispose() }
        if ($name -eq 'Beppe') { Set-PostalEmblem $sheet }
        $sheet.Save((Join-Path $target "$name.png"), [Drawing.Imaging.ImageFormat]::Png)
        Write-Output "Built $name.png"
    } finally { $sheet.Dispose() }
}
