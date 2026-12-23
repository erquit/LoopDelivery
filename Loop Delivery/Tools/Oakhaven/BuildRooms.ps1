# Rebuild the four playable interiors from the licensed local Scene Kit.
# Run from any directory via Windows PowerShell -File <path> [-Preview].
param([switch]$Preview)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$project = (Resolve-Path "$PSScriptRoot/../..").Path
$kit = (Resolve-Path "$project/../astra_persistent/Scene_Kit").Path
$roots = @{
    ME = "$project/../asset_packs/modernexteriors-win/Modern_Exteriors_16x16"
    MI = "$project/../asset_packs/moderninteriors-win"
    Free = "$kit/../Downloads/Visual"
}
$images = @{}
$paths = Get-Content "$kit/Sources.json" -Raw -Encoding UTF8 | ConvertFrom-Json
# Import just the drawing primitives, never execute the renderer's publication step.
$tree = [System.Management.Automation.Language.Parser]::ParseFile("$kit/Render-Scenes.ps1",[ref]$null,[ref]$null)
foreach ($statement in $tree.EndBlock.Statements) {
    if ($statement -is [System.Management.Automation.Language.FunctionDefinitionAst] -and
        $statement.Name -in 'Get-SceneSprite','Draw-SceneSprite','Draw-SceneTiles','Draw-SceneFill') {
        . ([scriptblock]::Create($statement.Extent.Text))
    }
}
function Add-Anchor($name,[int]$x,[int]$y) { $plan.anchors += [ordered]@{name=$name;x=$x;y=$y} }
function Add-Solid([int]$x,[int]$y,[int]$w,[int]$h) { $plan.solids += [ordered]@{x=$x;y=$y;w=$w;h=$h} }
function New-Patch($x,$y,$w,$h,$colour) { @{x=$x;y=$y;width=$w;height=$h;fill=$colour} }

# Coordinates, collider rectangles and foot anchors are pixels from the NW corner.
# Crop transparent padding so the bottom of an order-zero sprite can drive Y sorting.
function Add-Art($name,[int]$order,$items,[int]$dy=0,[int]$dx=0) {
    $bmp = [Drawing.Bitmap]::new(384,256)
    $canvas = [Drawing.Graphics]::FromImage($bmp)
    try {
        $canvas.PixelOffsetMode = 'Half'
        $canvas.InterpolationMode = 'NearestNeighbor'
        $canvas.SmoothingMode = 'None'
        foreach ($item in $items) {
            $px = $item.x + $dx
            $py = $item.y + $dy
            if ($item.sprite) { Draw-SceneSprite $item $px $py }
            elseif ($item.tile) { Draw-SceneTiles $item $px $py }
            elseif ($item.fill) { Draw-SceneFill $item $px $py }
            else { throw "Invalid item in $room/$name" }
        }
        $canvas.Flush()
        $left=384; $top=256; $right=-1; $bottom=-1
        for ($v=0; $v -lt 256; $v++) {
            for ($u=0; $u -lt 384; $u++) {
                if ($bmp.GetPixel($u,$v).A -eq 0) { continue }
                if ($u -lt $left) { $left=$u }
                if ($v -lt $top) { $top=$v }
                if ($u -gt $right) { $right=$u }
                $bottom=$v
            }
        }
        if ($right -lt $left) { throw "Empty layer $room/$name" }
        $rect=[Drawing.Rectangle]::new($left,$top,($right-$left+1),($bottom-$top+1))
        $crop=$bmp.Clone($rect,$bmp.PixelFormat)
        try { $crop.Save("$dest/$name.png",[Drawing.Imaging.ImageFormat]::Png) }
        finally { $crop.Dispose() }
        $plan.layers += [ordered]@{name=$name;x=$left;y=$top;order=$order;file="$name.png"}
        if ($Preview -and $name -notin 'GraphFlat','Rolls','Spring') { $screen.DrawImageUnscaled($bmp,0,0) }
    } finally { $canvas.Dispose(); $bmp.Dispose() }
}

function Add-Shell {
    $base=$recipe[0].items
    # Lengthen continuous tiles and jambs, then move the south wall and mat together.
    foreach ($i in 0,1,3,4,7,8,9,10,11,12) { $base[$i].height+=32 }
    Add-Art Floor -100 $base[0..4]
    Add-Art Walls -99 $base[5,6,7,8,9,10,11,12,17]
    Add-Art Sill 1000 $base[13..16] 32
    Add-Art Mat -90 ([pscustomobject]@{sprite='Furniture';x=168;y=219;crop=0,704,48,32})
    Add-Solid 0 0 384 64
    Add-Solid 0 64 17 192
    Add-Solid 367 64 17 192
    Add-Solid 17 239 149 17
    Add-Solid 218 239 149 17
    Add-Solid 166 251 52 5
    Add-Anchor Exit 192 238
    Add-Anchor Arrival 192 201
}

function Add-Office {
    Add-Art Postboxes -87 $recipe[1].items
    Add-Art Shelves -86 $recipe[2].items
    # Keep the separately painted noticeboard intact when rebuilding the room.
    $plan.layers += [ordered]@{name='WallOfShame';x=206;y=22;order=-85;file='WallOfShame.png'}
    if ($Preview) {
        $wall=[Drawing.Bitmap]::FromFile("$dest/WallOfShame.png")
        try { $screen.DrawImageUnscaled($wall,206,22) } finally { $wall.Dispose() }
    }
    $desk=$recipe[3].items
    Add-Art Chair -85 $desk[0] 15
    Add-Art Desk 0 $desk[1..11] 15
    Add-Art Rolls 1000 @(
        (New-Patch 201 104 22 3 '#925141')
        (New-Patch 201 103 22 2 '#fff5db')
        @{sprite='EN25:bread_loaf_brown';x=199;y=94}
        @{sprite='EN25:bread_loaf_brown';x=208;y=94}
    )
    Add-Art LeftStand -81 $recipe[4].items 15
    Add-Art RightStand -81 $recipe[5].items 15
    Add-Art Parcel -80 $recipe[6].items 15
    Add-Art Board -80 $recipe[7].items 15
    $r=$recipe[8].items
    Add-Art Rug -89 $r[1..7] 26
    Add-Art Seat 0 $r[8] 32
    Add-Art Mailbags 0 $r[9..10] 32
    Add-Art FernLeft 0 $r[11] 32
    Add-Art FernRight 0 $r[12] 32
    Add-Art ReadingTable 0 $r[13..14] 32
    # The staff corridor is behind the service desk.
    Add-Solid 17 64 350 15
    Add-Solid 94 102 195 22
    Add-Solid 94 79 19 23
    Add-Solid 272 79 17 23
    Add-Solid 31 130 29 18
    Add-Solid 324 130 29 18
    Add-Solid 25 210 17 17
    Add-Solid 52 203 38 32
    Add-Solid 282 191 24 28
    Add-Solid 329 194 23 14
    Add-Solid 347 213 17 17
    Add-Anchor Beppe 192 92
    Add-Anchor Counter 192 125
    Add-Anchor WallOfShame 232 125
    Add-Anchor Parcel 46 149
    Add-Anchor Board 339 149
}

function Add-Gino {
    Add-Art Windows -89 $recipe[1].items
    Add-Art TackleAndStove -88 $recipe[2].items
    Add-Art Breakfast 0 $recipe[3].items 14
    $r=$recipe[4].items
    Add-Art Rug -87 $r[0..6] 16
    Add-Art Sofa 0 $r[7..10] 16
    Add-Art CoffeeTable -84 $r[11] 16
    Add-Art EasyChair 0 $r[12] 16
    $r=$recipe[5].items
    Add-Art FishingCase 0 $r[0..2] 32
    Add-Art Books 0 $r[3..6] 32
    Add-Art Photo -83 @(
        (New-Patch 247 155 16 11 '#70402e')
        (New-Patch 247 154 16 11 '#fff6db')
        (New-Patch 248 155 14 7 '#8dc5db')
        (New-Patch 248 159 14 1 '#5c4d53')
        (New-Patch 251 157 1 5 '#88583d')
        (New-Patch 258 157 1 5 '#88583d')
        (New-Patch 248 161 14 1 '#5083ad')
    )
    Add-Art Sunlight -74 $recipe[7].items
    Add-Solid 17 64 350 16
    Add-Solid 292 79 72 26
    Add-Solid 60 128 33 25
    Add-Solid 222 131 63 23
    Add-Solid 244 161 23 17
    Add-Solid 317 164 21 15
    Add-Solid 32 207 117 28
    Add-Solid 299 213 64 22
    Add-Anchor Gino 155 146
    Add-Anchor Photo 255 180
}

function Add-Atelier {
    Add-Art Portraits -89 $recipe[1].items
    Add-Art PartsAndParcels -88 $recipe[2].items
    $table=$recipe[3].items
    Add-Art Worktable -81 $table[0,1,2,3,4,5,6,7,10,11,12,13] 16
    Add-Art Ledger -80 @{sprite='m5:25';x=167;y=93}
    $r=$recipe[4].items
    Add-Art WallClock -87 $r[7]
    Add-Art Lamps 0 $r[0..3] 18
    Add-Art RepairBench 0 $r[4..6] 18
    Add-Art Fern 0 $recipe[5].items[0] 32
    Add-Art Rug -86 $recipe[5].items[1] 27
    $r=$recipe[6].items
    Add-Art Drawings 0 $r[0] 32
    Add-Art Outgoing 0 $r[1] 32
    Add-Art Palm 0 $r[2] 32
    Add-Art Fig 0 $r[3] 32
    Add-Art LooseTools 0 $r[4..6] 32
    Add-Solid 17 64 350 17
    Add-Solid 58 81 30 18
    Add-Solid 293 81 48 13
    Add-Solid 106 81 166 48
    Add-Solid 37 146 68 23
    Add-Solid 271 142 94 32
    Add-Solid 18 204 72 24
    Add-Solid 105 195 31 22
    Add-Solid 247 206 26 19
    Add-Solid 279 217 81 18
    Add-Anchor Vera 230 150
    Add-Anchor Ledger 186 131
}

function Add-Graph([bool]$flat) {
    $trace=@(
        (New-Patch 41 125 39 20 '#345387')
        foreach ($i in 47,55,63,71) { New-Patch $i 125 1 20 '#43689b' }
        foreach ($i in 130,135,140) { New-Patch 41 $i 39 1 '#43689b' }
        for ($i=0; $i -lt 19; $i++) {
            if ($flat) { New-Patch (42+2*$i) 134 2 2 '#90fff0' }
            else { New-Patch (42+2*$i) (127+[math]::Floor(0.8*$i)) 2 2 '#ffb883' }
        }
        if ($flat) {
            New-Patch 67 172 6 3 '#90fff0'
            New-Patch 70 170 3 4 '#ebfffb'
        } else {
            New-Patch 67 172 6 3 '#ed8658'
            New-Patch 67 173 3 4 '#fff1be'
        }
    )
    if ($flat) { Add-Art GraphFlat -76 $trace }
    else { Add-Art GraphDown -76 $trace }
}

function Add-Workshop {
    Add-Art SkyAndWindows -89 $recipe[1].items
    Add-Art Shelves -88 $recipe[2].items
    Add-Art Clocks -87 $recipe[3].items
    $machine=$recipe[4].items
    $machine[0].height+=30
    Add-Art BrassLine -90 $machine[0]
    Add-Art Mechanism -86 $machine[1..5]
    # Gold spiral seen through the aperture when Arthur fits the spring.
    Add-Art Spring -85 @(
        (New-Patch 179 82 26 8 '#2a2342')
        (New-Patch 181 82 22 1 '#ffefac')
        (New-Patch 180 83 2 6 '#db9444')
        (New-Patch 182 88 20 1 '#db9444')
        (New-Patch 201 84 2 4 '#efb84d')
        (New-Patch 185 84 16 1 '#ffdb72')
        (New-Patch 185 85 1 2 '#fab750')
        (New-Patch 186 86 12 1 '#ffefac')
    )
    Add-Art Console -77 $recipe[5].items 16
    Add-Graph $false
    Add-Graph $true
    $r=$recipe[6].items
    Add-Art Globe 0 $r[0] 12
    Add-Art WestLog 0 $r[1] 12
    Add-Art Station 0 $r[2..4] 16
    Add-Art EastColumn 0 $r[5] 32
    Add-Art WestColumn 0 $r[6] 32
    Add-Art WestPlant 0 $r[7] 32
    Add-Art EastPlant 0 $r[8] 32
    Add-Art EastLog 0 $r[9] 12
    Add-Art Register 0 $r[10..11] 32
    Add-Art FigRight 0 $r[12] 12
    Add-Art FigLeft 0 $r[13] 12
    Add-Solid 17 64 350 15
    Add-Solid 132 79 120 12
    Add-Solid 168 91 48 19
    Add-Solid 87 111 22 31
    Add-Solid 110 139 13 14
    Add-Solid 131 128 29 20
    Add-Solid 228 121 32 23
    Add-Solid 266 112 22 31
    Add-Solid 317 135 36 29
    Add-Solid 20 145 65 21
    Add-Solid 55 166 31 43
    Add-Solid 118 213 16 18
    Add-Solid 250 213 16 18
    Add-Solid 273 194 19 21
    Add-Solid 20 216 27 21
    Add-Solid 335 216 27 21
    Add-Anchor Arthur 218 138
    Add-Anchor Console 88 169
    Add-Anchor Mechanism 192 113
}

try {
    foreach ($room in 'Office','Gino','Atelier','Workshop') {
        $recipe=(Get-Content "$kit/Layouts/$($room.ToLowerInvariant()).json" -Raw -Encoding UTF8 | ConvertFrom-Json).layers
        $dest="$project/Assets/_Game/Sprites/Oakhaven/Rooms/$room"
        [void][IO.Directory]::CreateDirectory($dest)
        $plan=[ordered]@{layers=@();solids=@();anchors=@()}
        if ($Preview) {
            $composite=[Drawing.Bitmap]::new(384,256)
            $screen=[Drawing.Graphics]::FromImage($composite)
        }
        try {
            Add-Shell
            switch ($room) {
                Office { Add-Office }
                Gino { Add-Gino }
                Atelier { Add-Atelier }
                Workshop { Add-Workshop }
            }
            $light=$recipe[-1].items[0]
            $light.height=256
            Add-Art Light 1000 $light
            [IO.File]::WriteAllText("$dest/layout.json",($plan | ConvertTo-Json -Depth 6))
            if ($Preview) {
                $folder="$project/../../tmp/rooms"
                [void][IO.Directory]::CreateDirectory($folder)
                $composite.Save("$folder/$room.png",[Drawing.Imaging.ImageFormat]::Png)
            }
            Write-Output "$room - $($plan.layers.Count) layers"
        } finally {
            if ($Preview) { $screen.Dispose(); $composite.Dispose() }
        }
    }
} finally { foreach ($bmp in $images.Values) { $bmp.Dispose() } }
