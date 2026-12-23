# Repaint only the masked paving in the current district PNGs. The older
# BuildWorld layouts predate the district prefabs. Use -Preview to write to
# Temp/Paving instead. After applying, rebuild the district prefabs' Ground
# tilemaps with StreetTiles.Build and refresh the maps with MapBaker.
[CmdletBinding()]
param([switch]$Preview)
$ErrorActionPreference = 'Stop'
$project = (Resolve-Path "$PSScriptRoot/../..").Path
$source = "$project/../asset_packs/modernexteriors-win/Modern_Exteriors_16x16/ME_Theme_Sorter_16x16/1_Terrains_and_Fences_16x16.png"
$streets = "$project/Assets/_Game/Sprites/Oakhaven/Streets"
$references = @('System.Drawing')
if ($PSVersionTable.PSEdition -eq 'Core') {
    $references += 'System.Drawing.Common','System.Drawing.Primitives'
    $references += Get-ChildItem "$PSHOME/System.Private.Windows.*.dll" | Select-Object -ExpandProperty FullName
}
if (-not ('OakhavenPaving' -as [type])) {
Add-Type -ReferencedAssemblies $references -TypeDefinition @'
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

public static class OakhavenPaving
{
    // Mask swatches double as the base colours. Transparent pixels keep
    // the roads, timber, foliage, water and other existing artwork intact.
    const int Square = 0xdeccb3, Band = 0xd49961, Path = 0xb99476, Rim = 0x8e7060;
    const int Canal = 0xd2c9bc, Quay = 0x9ca5ae, Shadow = 0x798492;
    const int Old = 0xb49b84, Hill = 0xe6d7bf;

    static Color Tint(int rgb, int delta)
    {
        return Color.FromArgb((rgb >> 16) + delta, ((rgb >> 8) & 255) + delta, (rgb & 255) + delta);
    }

    // Distance from the edge of the paving in source pixels, including outside corners.
    // Clamp at the map edge so a road continues through the district exit.
    static int Edge(int[,] mask, int x, int y, out bool vertical)
    {
        vertical = false;
        int w = mask.GetLength(0), h = mask.GetLength(1);
        for (int d = 1; d <= 6; d++)
        {
            int l = Math.Max(0, x-d), r = Math.Min(w-1, x+d);
            int t = Math.Max(0, y-d), b = Math.Min(h-1, y+d);
            for (int i = t; i <= b; i++)
                if (mask[l,i] == 0 || mask[r,i] == 0) { vertical = true; return d; }
            for (int i = l+1; i < r; i++)
                if (mask[i,t] == 0 || mask[i,b] == 0) return d;
        }
        return 0;
    }

    static int Curb(int depth, int along, bool cool)
    {
        if (depth == 1) return cool ? 0x797581 : 0x94735e;
        if (depth == 6 || (along & 15) == 3) return cool ? 0x90868a : 0xaa8e76;
        if (depth == 2) return cool ? 0xebdfcc : 0xf1d8ae;
        if (depth == 5) return cool ? 0xb4a69e : 0xc3a080;
        return cool ? 0xcabeb2 : 0xd7b995;
    }

    static bool Paint(Bitmap ground, int x, int y, Color color)
    {
        if (ground.GetPixel(x,y).ToArgb() == color.ToArgb()) return false;
        ground.SetPixel(x,y,color);
        return true;
    }

    static int[,] Pattern(Bitmap sheet, int left)
    {
        // Original LimeZu cobbles and herringbone, reduced contrast for readability.
        var tone = new int[32,32];
        for (int y = 0; y < 32; y++)
        for (int x = 0; x < 32; x++)
        {
            Color c = sheet.GetPixel(left + x, 144 + y);
            int light = (3*c.R + 6*c.G + c.B) / 10;
            tone[x,y] = Math.Max(-36, (light - 150) / 2);
        }
        return tone;
    }

    public static void Render(string district, string source, string input, string maskPath, string output)
    {
        using (var sheet = new Bitmap(source))
        using (var maskImage = new Bitmap(maskPath))
        using (var buffer = new MemoryStream(File.ReadAllBytes(input)))
        using (var ground = new Bitmap(buffer))
        {
            int w = ground.Width, h = ground.Height;
            if (maskImage.Size != ground.Size) throw new InvalidDataException("Check paving mask size for " + district);
            var mask = new int[w,h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color swatch = maskImage.GetPixel(x,y);
                if (swatch.A == 0) continue;
                int color = swatch.ToArgb() & 0xffffff;
                if (color != Square && color != Band && color != Path && color != Rim &&
                    color != Canal && color != Quay && color != Shadow && color != Old && color != Hill)
                    throw new InvalidDataException("Unknown paving colour at " + district + " " + x + "," + y);
                mask[x,y] = color;
            }

            // AllDistricts top-left offsets from Fountain Square, in 16 PPU source pixels.
            Point origin = Point.Empty;
            if (district == "CanalDocks") origin = new Point(24,-1264);
            if (district == "OldTown") origin = new Point(1208,-1240);
            if (district == "ClockTowerHill") origin = new Point(1400,-1800);

            bool changed = false;
            int[,] stones = Pattern(sheet,400), bricks = Pattern(sheet,432);
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int material = mask[x,y];
                if (material == 0) continue;
                int u = x + origin.X, v = y + origin.Y;
                int tone = (material == Band ? bricks : stones)[u & 31,v & 31];

                if (material == Square || material == Canal || material == Quay)
                {
                    bool vertical;
                    int d = Edge(mask,x,y,out vertical);
                    if (d > 0)
                    {
                        changed |= Paint(ground,x,y,Tint(Curb(d,vertical ? v : u,material != Square),0));
                        continue;
                    }
                }
                // Vary individual stones without introducing seams or unique tiles everywhere.
                int seed = ((u >> 5) * 31 + (v >> 5) * 17) & 7;
                if (material != Band && seed == 2 && (u & 31) < 14 && (v & 31) < 9 && tone > -16) tone += 5;
                if (material != Band && seed == 5 && (u & 31) > 18 && (v & 31) > 18 && tone > -16) tone -= 5;
                if (material == Rim) tone = 0;
                if (material == Old && tone < -20 && (seed == 0 || seed == 5))
                {
                    material = 0x92926c;
                    tone /= 3;
                }
                changed |= Paint(ground,x,y,Tint(material,tone));
            }
            // Preserve PNG colour profile and resolution on an unchanged rebuild.
            if (changed) ground.Save(output,ImageFormat.Png);
            else if (input != output) File.Copy(input,output,true);
        }
    }
}
'@
}
foreach ($id in 'Main','CanalDocks','OldTown','ClockTowerHill') {
    $inputFile = "$streets/$id/Ground.png"
    $outputFile = $inputFile
    if ($Preview) {
        [void][IO.Directory]::CreateDirectory("$project/Temp/Paving")
        $outputFile = "$project/Temp/Paving/$id.png"
    }
    [OakhavenPaving]::Render($id,$source,$inputFile,"$PSScriptRoot/Paving/$id.png",$outputFile)
    Write-Output $outputFile
}
