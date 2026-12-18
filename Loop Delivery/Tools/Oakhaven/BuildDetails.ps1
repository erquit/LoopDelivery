# World props and scene-state overlays. Run from Windows PowerShell with
# -Preview for 5x inspection PNGs and a native contact sheet in tmp/details.
param([switch]$Preview)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$project=(Resolve-Path "$PSScriptRoot/../..").Path
$sheet=[Drawing.Bitmap]::new("$project/Assets/_Game/Sprites/FigmaImports/Courier_SpriteSheet.png")
$catalog=Get-Content "$project/../astra_persistent/Scene_Kit/Sources.json" -Raw | ConvertFrom-Json
function Read-DetailArt($name) {
    $relative=$catalog.PSObject.Properties[$name].Value.Substring(3)
    [Drawing.Bitmap]::new("$project/../asset_packs/modernexteriors-win/Modern_Exteriors_16x16/$relative")
}
function Show-Detail($bmp,$name) {
    $dir="$project/../../tmp/details"
    [void][IO.Directory]::CreateDirectory($dir)
    $zoom=[Drawing.Bitmap]::new(($bmp.Width*5),($bmp.Height*5))
    $g=[Drawing.Graphics]::FromImage($zoom)
    $g.InterpolationMode='NearestNeighbor'
    $g.PixelOffsetMode='Half'
    $g.DrawImage($bmp,0,0,$zoom.Width,$zoom.Height)
    $zoom.Save("$dir/$name.png",[Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose();$zoom.Dispose()
}

$dest="$project/Assets/_Game/Sprites/Oakhaven/Details"
[void][IO.Directory]::CreateDirectory($dest)
$store= @{}
$palette=@{}
function New-Detail([string]$name,[int]$w,[int]$h) {
    $script:art=[Drawing.Bitmap]::new($w,$h)
    $store[$name]=$art
}
function Get-Ink([string]$hex) {
    if (!$palette.ContainsKey($hex)) { $palette[$hex]=[Drawing.ColorTranslator]::FromHtml('#'+$hex) }
    $palette[$hex]
}
function Paint-Box([int]$x,[int]$y,[int]$w,[int]$h,[string]$ink) {
    $c=Get-Ink $ink
    for ($v=$y; $v -lt $y+$h; $v++) {
        for ($u=$x; $u -lt $x+$w; $u++) { $art.SetPixel($u,$v,$c) }
    }
}
function Paint-Pattern([int]$x,[int]$y,$inks,$rows) {
    foreach ($row in $rows) {
        for ($i=0; $i -lt $row.Length; $i++) {
            $k=[string]$row[$i]
            if ($k -ne '.') { $art.SetPixel(($x+$i),$y,(Get-Ink $inks[$k])) }
        }
        $y++
    }
}
function Paint-Copy($source,[int]$x=0,[int]$y=0) {
    $g=[Drawing.Graphics]::FromImage($art)
    try { $g.DrawImageUnscaled($source,$x,$y) } finally { $g.Dispose() }
}
$outline='3a3a50'
$iron='565972'
$metal='9096b3'
$brass='c58749'
$gold='ffca62'
$sun='ffe898'
$ivory='fff1cc'
$sea='24576a'
$teal='488d96'
$mint='9be2d9'
$rust='82513d'

function Paint-Display([bool]$good) {
    # Keep the original trim and doors intact. Three shadowed glass bays.
    Paint-Box 9 44 60 29 '47475e'
    Paint-Box 10 45 58 27 '5b5970'
    foreach ($y in 44,54,64) {
        Paint-Box 10 $y 58 2 '414156'
        Paint-Box 11 ($y+6) 56 1 'a4a4b7'
        Paint-Box 10 ($y+7) 58 1 '767c9a'
        Paint-Box 10 ($y+8) 58 1 $outline
        if ($good) {
            for ($n=0;$n -lt 6;$n++) {
                $x=12+9*$n
                $bun=@{d='7f4334';h='fff0aa';g='ffbc43';s='d87a2e';b='a45428'}
                if (($n+$y)%3 -eq 1) { $bun.g='ed9330'; $bun.s='c16537' }
                Paint-Pattern $x $y $bun @(
                    '..dddd..','.dhghggd','dhggghgs','dggggggs','dsggggss','.bssssb.','..dddd..')
            }
        } else {
            Paint-Box 12 ($y+4) 54 2 '777991'
            Paint-Box 14 ($y+4) 50 1 '414559'
            foreach ($x in 12,20,36,49,60) { Paint-Box $x ($y+5) 3 1 'afb0be' }
        }
    }
    if (!$good) {
        # Smudged glass above the trays, cloth folded over the empty middle rack.
        foreach ($x in 10..67) {
            $len=1+(($x*7)%4)
            if ($x -lt 25) { $len+=2 }
            Paint-Box $x 44 1 $len '383442'
        }
        foreach ($x in 12,16,24,39,56,62) {
            Paint-Box $x 49 1 1 '322e3b'
            Paint-Box ($x+2) 53 2 2 '393442'
        }
        foreach ($x in 22..54) {
            $len=9+[math]::Round(2*[math]::Sin($x*0.52))
            $shade=switch ($x%8) { 0 {'a8aec3'} 1 {'c1c6d6'} 2 {'d6d6e5'} default {'f1e8e1'} }
            Paint-Box $x 58 1 ($len+1) $outline
            Paint-Box $x 58 1 $len $shade
            Paint-Box $x (56+$len) 1 1 '809ab7'
        }
        Paint-Box 23 57 30 1 'd7d2de'
        Paint-Box 25 56 25 1 'fff5e3'
    }
    foreach ($x in 9,68) { Paint-Box $x 44 1 29 '575972' }
    foreach ($y in 46,56,66) {
        for ($i=0;$i -lt 5;$i++) {
            $art.SetPixel((18-$i),($y+$i),[Drawing.Color]::FromArgb(160,218,237,254))
            $art.SetPixel((21-$i),($y+$i),[Drawing.Color]::FromArgb(120,218,237,254))
        }
    }
}

function Paint-Gate([bool]$open) {
    $arch=Read-DetailArt '17:Grass_Arch_4'
    try {
        # Paired wrought iron leaves fold against the stone posts when unlocked.
        foreach ($side in 0,1) {
            $direction=1-2*$side
            $origin=15+49*$side
            $span=if ($open) { 5 } else { 24 }
            for ($i=0;$i -le $span;$i++) {
                $x=$origin+$direction*$i
                $y=if ($open) { 30+$i } else { 29-[math]::Round(7*[math]::Sin(1.57*$i/24)) }
                $end=if ($open) { 57+$i } else { 57 }
                if ($i%4 -le 1 -or $i -eq $span) {
                    $col=if ($i%4 -eq 0) { '29293d' } else { $iron }
                    Paint-Box $x ($y-3) 1 ($end-$y+4) $col
                    if ($i%4 -eq 0) {
                        Paint-Box $x ($y-4) 1 2 $gold
                        Paint-Box ($x-1) ($y-3) 3 1 $brass
                    }
                }
                foreach ($t in $y,39,($end-2)) {
                    Paint-Box $x $t 1 3 '2c2d42'
                    Paint-Box $x $t 1 1 '898baa'
                }
                if ($i%4 -eq 0) { Paint-Box $x 40 1 1 $gold }
            }
        }
        if (!$open) {
            Paint-Pattern 36 36 @{a=$outline;b=$brass;c=$gold;d=$sun} @(
                '..aaaa..','.abcdaa.','abccccba','abcaacba','abcaacba','abcaacba','.abbbba.','..aaaa..')
        }
        Paint-Copy $arch
        $led=if ($open) { '72ffac' } else { 'ff6650' }
        Paint-Box 61 36 11 16 $outline
        Paint-Box 62 37 9 14 $rust
        Paint-Box 62 37 8 13 $brass
        Paint-Box 62 37 8 1 'f8cf97'
        Paint-Box 63 39 7 10 '40354a'
        Paint-Box 64 40 5 2 $led
        foreach ($x in 64,66,68) { foreach ($y in 43,45,47) { Paint-Box $x $y 1 1 'e6d6bb' } }
    } finally { $arch.Dispose() }
}

function Paint-DeliveryBike {
    # Stand and lock sit behind the courier's actual parked frame.
    Paint-Box 2 21 35 2 '46465e'
    Paint-Box 3 20 33 1 $metal
    Paint-Box 8 5 2 16 $outline
    Paint-Box 16 5 2 16 $outline
    Paint-Box 9 4 8 2 $iron
    Paint-Box 9 4 7 1 'a8afc3'
    $greens=@{'ff8dbcb6'='5ed081';'ff5f9a96'='299154'}
    for ($y=0;$y -lt 16;$y++) {
        for ($x=0;$x -lt 28;$x++) {
            $c=$sheet.GetPixel((40+$x),(168+$y))
            if ($c.A -eq 0) { continue }
            if ($greens[$c.Name]) { $c=Get-Ink $greens[$c.Name] }
            $art.SetPixel((4+$x),(5+$y),$c)
        }
    }
    Paint-Pattern 25 4 @{o=$outline;g='58be75';s='29844e';h='b3ec9f';w=$ivory} @(
        '..ww......','..wwwww...','oooooooooo','ohgggggggo','.ogsgsgso.','.oggggggo.','.ogsgsgso.','..oooooo..')
}

function Paint-Truck {
    $source=Read-DetailArt '22:Truck_Right_Side'
    $paint=@{'ffebe4f2'='f8ca60';'ffc6bdd5'='da932f';'ffd8d0e0'='edb247';'ffb2aecb'='bf7840';'ff4280dd'=$sea;'ff3d56d2'=$sea;'ff49a92f'=$rust}
    try {
        for ($y=0;$y -lt 80;$y++) {
            for ($x=0;$x -lt 128;$x++) {
                $c=$source.GetPixel($x,$y)
                if ($paint[$c.Name] -and $y -lt 73) { $c=Get-Ink $paint[$c.Name] }
                $art.SetPixel($x,$y,$c)
            }
        }
        # Replace the postal wordmark with blue harbour stripes and an anchor.
        Paint-Box 9 41 63 20 'da932f'
        Paint-Box 10 44 61 15 $sea
        Paint-Box 10 43 61 1 'ffda72'
        Paint-Box 10 59 61 1 'ae6433'
        foreach ($x in 12,63) {
            foreach ($y in 46,50,54) { Paint-Box $x $y 6 2 $teal }
        }
        foreach ($x in 21,46) {
            Paint-Box $x 48 13 1 $gold
            Paint-Box ($x+2) 51 9 1 $gold
            Paint-Box ($x+4) 54 5 1 $gold
        }
        Paint-Pattern 34 45 @{c=$ivory} @(
            '....cccc....','...cc..cc...','...cc..cc...','....cccc....','.....cc.....','..cccccccc..',
            '.....cc.....','c....cc....c','ccc..cc..ccc','.cc..cc..cc.','..cccccccc..','....cccc....','.....cc.....')
        Paint-Box 11 62 59 3 $outline
        foreach ($x in 12,20,28,36,44,52,60) {
            foreach ($i in 0..2) { Paint-Box ($x+$i) (64-$i) 4 1 'ffcc56' }
        }
    } finally { $source.Dispose() }
}

function Paint-Emblem($x,$y) {
    Paint-Pattern $x $y @{s=$gold;h=$sun;w=$mint} @(
        '......h......','..h.......h..','.....sss.....','....shsss....','h..shsssss..h',
        '...sssssss...','.............','.www....www..','w...wwww...ww','.............',
        '.www....www..','w...wwww...ww','.............','.www....www..','w...wwww...ww')
}
function Paint-Crate {
    $box=Read-DetailArt '11:Pier_Crates_2'
    try {
        $g=[Drawing.Graphics]::FromImage($art)
        $g.InterpolationMode='NearestNeighbor'
        $g.PixelOffsetMode='Half'
        $g.DrawImage($box,0,0,32,32)
        $g.Dispose()
    } finally { $box.Dispose() }
    Paint-Box 8 10 17 19 $outline
    Paint-Box 9 11 15 17 $sea
    Paint-Emblem 10 12
    foreach ($x in 3,26) { foreach ($y in 12,25) { Paint-Box $x $y 2 2 $iron; Paint-Box $x $y 1 1 $metal } }
}
function Paint-Clipboard {
    Paint-Box 0 3 16 21 $outline
    Paint-Box 1 4 14 19 $brass
    Paint-Box 2 5 12 16 'fff0d6'
    Paint-Box 4 1 8 5 $outline
    Paint-Box 5 2 6 3 $metal
    Paint-Box 6 0 4 2 $iron
    Paint-Box 4 8 5 1 $iron
    Paint-Box 10 7 3 3 'c6623d'
    foreach ($v in 11,13,15) { Paint-Box 4 $v 8 1 $metal }
    Paint-Box 8 18 4 1 $sea
}
function Paint-Sign($kind) {
    Paint-Box 1 1 30 3 $outline
    Paint-Box 2 1 28 1 $brass
    foreach ($x in 7,23) {
        Paint-Box $x 3 2 7 $outline
        Paint-Box $x 3 1 6 $gold
    }
    Paint-Box 4 8 24 22 $outline
    Paint-Box 3 10 26 18 $outline
    Paint-Box 5 9 22 20 $brass
    Paint-Box 4 10 24 18 $gold
    Paint-Box 5 11 22 16 $sea
    Paint-Box 6 10 20 18 $sea
    switch ($kind) {
        Sun { Paint-Emblem 10 11 }
        Hall {
            Paint-Pattern 8 12 @{a=$ivory;b=$gold;c=$brass} @(
                '.......bb.......','.....bbaabb.....','...bbaaaaaabb...','.bbaaaabbaaaabb.',
                'bbbbbbbbbbbbbbbb','................','..aa...aa...aa..','..aa...aa...aa..',
                '..aa...aa...aa..','..aa...aa...aa..','..aa...aa...aa..','.bbbbbbbbbbbbbb.',
                'cccccccccccccccc')
        }
        Book {
            Paint-Pattern 8 13 @{a=$ivory;b=$gold;c='c76d4b';d='99876f'} @(
                '.aaaaa....aaaaa.','.aaaaaabbaaaaaa.','caaddaa..aaddaac','caaaaaa..aaaaaac',
                'caaddaa..aaddaac','caaaaaa..aaaaaac','caaddaa..aaddaac','caaaaaa..aaaaaac',
                'caaaaaa..aaaaaac','cbbbbbaaaabbbbbc','ccccccbbbbcccccc','......cccc......')
        }
    }
}
function Paint-Angler {
    foreach ($x in 4,16) { Paint-Box $x 26 3 10 $outline; Paint-Box ($x+1) 27 1 8 $brass }
    Paint-Box 2 21 19 8 $outline
    Paint-Box 3 22 17 6 $rust
    Paint-Box 3 22 17 3 'd1884d'
    Paint-Box 4 22 15 1 'ffcb77'
    for ($i=0; $i -lt 31; $i++) {
        $h=[int][Math]::Round(2+21*[Math]::Pow(1-$i/30,1.7))
        Paint-Box (16+$i) $h 1 2 $outline
        Paint-Box (16+$i) $h 1 1 $brass
    }
    Paint-Box 46 3 1 33 'c8dfdf'
    Paint-Box 44 36 5 1 'cfede7'
    Paint-Box 45 33 3 4 $ivory
    Paint-Box 45 33 3 2 'e26c4f'
    Paint-Box 20 19 4 4 $outline
    Paint-Box 21 20 2 2 $metal
}

try {
    New-Detail BakeryGood 112 80
    Paint-Display $true
    New-Detail BakeryLate 112 80
    Paint-Display $false
    New-Detail GateClosed 80 64
    Paint-Gate $false
    New-Detail GateOpen 80 64
    Paint-Gate $true
    New-Detail GreenBike 40 24
    Paint-DeliveryBike
    New-Detail YellowTruck 128 80
    Paint-Truck
    New-Detail MarkedCrate 32 32
    Paint-Crate
    New-Detail Clipboard 16 24
    Paint-Clipboard
    foreach ($kind in 'Sun','Hall','Book') {
        New-Detail "Sign$kind" 32 32
        Paint-Sign $kind
    }
    New-Detail AnglerSeat 56 40
    Paint-Angler
    foreach ($name in $store.Keys) {
        $store[$name].Save("$dest/$name.png",[Drawing.Imaging.ImageFormat]::Png)
    }
    if ($Preview) {
        $contact=[Drawing.Bitmap]::new(368,184)
        $g=[Drawing.Graphics]::FromImage($contact)
        $base=Read-DetailArt '5:Ground_Floor_Bakery_5'
        try {
            $g.Clear((Get-Ink '97b8b2'))
            $g.DrawImageUnscaled($base,0,0)
            $g.DrawImageUnscaled($base,116,0)
            foreach ($slot in @(
                @('BakeryGood',0,0),@('BakeryLate',116,0),@('YellowTruck',236,0),
                @('GateClosed',3,92),@('GateOpen',87,92),@('GreenBike',179,144),@('MarkedCrate',179,96),
                @('Clipboard',216,101),@('SignSun',244,95),@('SignBook',284,95),@('SignHall',324,95),
                @('AnglerSeat',267,138)
            )) { $g.DrawImageUnscaled($store[$slot[0]],$slot[1],$slot[2]) }
            Show-Detail $contact Enlarged
            $contact.Save("$project/../../tmp/details/Native.png",[Drawing.Imaging.ImageFormat]::Png)
        } finally { $base.Dispose();$g.Dispose();$contact.Dispose() }
    }
} finally {
    $sheet.Dispose()
    foreach ($img in $store.Values) { $img.Dispose() }
}
