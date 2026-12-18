# Offline cartographic rendering. One map pixel per world pixel, no padding.
# Source layout positions are in top-left pixel coordinates. Layer atlas sizes
# are read from the same PNGs used for the playable scenes.
[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$art = (Resolve-Path "$PSScriptRoot/../../Assets/_Game/Sprites/Oakhaven").Path
$target = Join-Path $art 'Maps'
[void][IO.Directory]::CreateDirectory($target)
if (-not ('TownSketch' -as [type])) {
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

public class TownSketch : IDisposable {
    const int Ink=0x304d46, Fir=0x47735c, Leaf=0x81a66a, Lime=0xb2c77c,
        Lawn=0xc4d39a, Wheat=0xe6b25f, Clay=0xca5b42, Rust=0x913e32,
        Ivory=0xfff4ce, Paper=0xf7e7bd, Tan=0xe4c28a, Umber=0xa7754e,
        Sea=0x92cbd0, Bay=0x4c909b, Foam=0xcce3d8, Slate=0x547480;
    readonly Bitmap sheet;
    readonly Graphics g;
    readonly Random dice=new Random(13);
    readonly Dictionary<int,SolidBrush> brushes=new Dictionary<int,SolidBrush>();
    readonly Dictionary<string,Pen> pens=new Dictionary<string,Pen>();
    readonly bool room;
    static Color ColorOf(int n){return Color.FromArgb(255,n>>16,(n>>8)&255,n&255);}
    Brush Brush(int n){
        if(!brushes.ContainsKey(n))brushes.Add(n,new SolidBrush(ColorOf(n)));
        return brushes[n];
    }
    Pen Stroke(int c,int w){
        string key=c+"-"+w;
        if(!pens.ContainsKey(key))pens.Add(key,new Pen(Brush(c),w){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round});
        return pens[key];
    }
    void Box(int c,int x,int y,int w,int h,int edge=0,int thickness=2){
        g.FillRectangle(Brush(c),x,y,w,h);
        if(edge!=0)g.DrawRectangle(Stroke(edge,thickness),x,y,w,h);
    }
    void Oval(int c,int x,int y,int rx,int ry,int edge=0,int thickness=2){
        g.FillEllipse(Brush(c),x-rx,y-ry,rx*2,ry*2);
        if(edge!=0)g.DrawEllipse(Stroke(edge,thickness),x-rx,y-ry,rx*2,ry*2);
    }
    void Line(int c,int size,int x,int y,int u,int v){g.DrawLine(Stroke(c,size),x,y,u,v);}
    void Poly(int c,int edge,params int[] pts){
        Point[] p=new Point[pts.Length/2];
        for(int i=0;i<p.Length;i++)p[i]=new Point(pts[2*i],pts[2*i+1]);
        g.FillPolygon(Brush(c),p);
        if(edge!=0)g.DrawPolygon(Stroke(edge,3),p);
    }
    static int Terrain(int rgb){
        int r=rgb>>16,b=rgb&255,g=(rgb>>8)&255;
        if(g>r+22 && g>b+8)return g<125?Leaf:Lawn;
        if(b>r+42 && b>g-12 && g>r+32)return Sea;
        if(b>r+15 && b>g && g>r)return r<120?0xb7af97:0xe9d7b3;
        if(r<105 && b<110 && g<105)return 0x918579;
        if(r>g+32)return r>175?Tan:Umber;
        if(r<170)return 0xb69c76;
        if(r<200)return 0xe9cea0;
        if(g-b>=15)return 0xf3daaa;
        return Ivory;
    }
    // Work directly on the unpadded bitmap buffer to preserve fine road edges.
    void Wash(bool terrain){
        var area=new Rectangle(0,0,sheet.Width,sheet.Height);
        var data=sheet.LockBits(area,ImageLockMode.ReadWrite,PixelFormat.Format32bppArgb);
        try{
            int[] p=new int[sheet.Width*sheet.Height];
            Marshal.Copy(data.Scan0,p,0,p.Length);
            for(int i=0;i<p.Length;i++){
                int c=p[i]&0xffffff;
                if(terrain)c=Terrain(c);
                else {
                    int n=dice.Next(-5,6);
                    int r=Math.Min(255,(c>>16)+n),b=Math.Min(255,(c&255)+n),g=Math.Min(255,((c>>8)&255)+n);
                    c=(r<<16)|(g<<8)|b;
                }
                p[i]=unchecked((int)0xff000000)|c;
            }
            Marshal.Copy(p,0,data.Scan0,p.Length);
        }finally{sheet.UnlockBits(data);}
    }
    public TownSketch(string ground,int width,int height){
        room=ground=="";
        sheet=new Bitmap(width,height);
        if(!room){
            using(Bitmap src=new Bitmap(ground)){
                if(src.Size!=sheet.Size)throw new InvalidDataException(ground);
                using(Graphics paint=Graphics.FromImage(sheet))paint.DrawImageUnscaled(src,0,0);
            }
            Wash(true);
        }
        g=Graphics.FromImage(sheet);
        g.SmoothingMode=SmoothingMode.AntiAlias;
        if(room){
            g.Clear(ColorOf(Paper));
            for(int y=0;y<height;y+=16){
                Line(0xecd4a7,1,0,y,width,y);
                for(int x=y%32==0?24:56;x<width;x+=80)Line(0xecd4a7,1,x,y,x,y+16);
            }
        }else{
            // Spots of dry-brush pigment and ripples only on the matching material.
            for(int i=0;i<width*height/320;i++){
                int x=dice.Next(width),y=dice.Next(height),c=sheet.GetPixel(x,y).ToArgb()&0xffffff;
                if(c==Lawn){
                    Line(0xa6bf82,2,x-2,y-3,x,y);
                    Line(0xa6bf82,2,x+2,y,x+4,y-4);
                }else if(c==Sea && dice.Next(3)==0){
                    Line(Foam,2,x-7,y,x+7,y);
                    Line(Foam,2,x+8,y-4,x+14,y-4);
                }else if(c==Ivory&&dice.Next(4)==0)Line(0xf4deaf,2,x,y,x+5,y);
            }
        }
    }
    void Tree(int x,int y,int r){
        r=Math.Max(r,6);
        int color=dice.Next(3)==0?Lime:Leaf;
        Oval(Fir,x+2,y+3,r,r*4/5,Ink);
        Oval(color,x-1,y-2,r-1,r*4/5,Fir);
        Oval(color,x-r/3,y-r/3,r*2/3,r/2);
        Line(color==Leaf?Lime:0xd9df94,Math.Max(2,r/6),x-r/2,y-r/2,x-r/5,y-r*2/3);
        if(r>11){
            Line(Fir,2,x,y+2,x+4,y+6);
            Line(Fir,2,x+4,y+6,x+8,y+1);
        }
    }
    void House(string name,int x,int y,int w,int h){
        int bottom=y+h,mid=x+w/2;
        bool kiosk=Regex.IsMatch(name,"espresso|gelato");
        bool tower=name.Contains("tower");
        int paint=Regex.IsMatch(name,"bookshop|atelier|gelato|gino|depot")?Fir:
            Regex.IsMatch(name,"embassy|espresso|house|villa")?Umber:
            Regex.IsMatch(name,"express|tower")?Ink:Clay;
        int roof=paint==Clay?0xe47850:paint==Fir?0x72a284:paint==Ink?Slate:Wheat;
        if(kiosk)y+=h/3;
        int top=y+5,eaves=y+(bottom-y)*5/9,left=x+6,right=x+w-6;
        int inset=kiosk?14:w/7;
        Box(Tan,left+5,eaves+6,right-left,bottom-eaves-1);
        Box(Ivory,left,eaves,right-left,bottom-eaves-1,Ink,4);
        Box(Tan,left+2,eaves,right-left-4,9);
        Box(Tan,left+2,bottom-12,right-left-4,9);
        int n=Math.Max(1,w/76);
        int arch=Math.Min(15,w/10);
        Oval(Ink,mid,bottom-25,arch,arch);
        Box(Ink,mid-arch,bottom-25,2*arch,24);
        Box(paint,mid-arch+3,bottom-23,2*arch-6,21);
        Line(Wheat,2,mid,bottom-20,mid,bottom-3);
        for(int i=0;i<n;i++)foreach(int side in new[]{-1,1}){
            int wx=mid+side*(arch+6+(w/2-arch-12)*(2*i+1)/(2*n));
            for(int wy=eaves+19;wy<bottom-14;wy+=28){
                Box(Slate,wx-6,wy-8,12,16,Ink);
                Line(Foam,2,wx,wy-6,wx,wy+5);
                Line(Foam,2,wx-5,wy-1,wx+5,wy-1);
                Line(Umber,3,wx-8,wy+9,wx+8,wy+9);
            }
        }
        if(!kiosk&&!tower)Box(Umber,right-inset-12,top-4,12,23,Ink,3);
        int peak=tower?w/2:inset;
        Poly(paint,Ink,x+1,eaves,x+peak,top,x+w-peak,top,x+w-1,eaves);
        Poly(roof,0,x+6,eaves-7,x+peak+1,top+3,x+w-peak-2,top+3,x+w-peak-2,eaves-7);
        for(int yy=top+10;yy<eaves-9;yy+=10){
            int margin=(eaves-yy)*peak/(eaves-top)+4;
            Line(paint,2,x+margin,yy,x+w-margin,yy);
        }
        Line(Ivory,3,x+4,eaves-4,x+w-4,eaves-4);
        if(name.Contains("express")){
            Box(Clay,left,eaves,right-left,13,Ink);
            Line(Ivory,2,left+4,eaves+6,right-4,eaves+6);
        }else if(kiosk||name.Contains("bakery")){
            for(int i=0;i<8;i++){
                int width=(w-10)/8;
                Box(i%2==0?paint:Ivory,left+width*i,eaves,width,10);
                Oval(i%2==0?paint:Ivory,left+width*i+width/2,eaves+10,width/2,4);
            }
        }else if(w>=120){
            Poly(Ivory,Ink,mid-23,eaves+2,mid,eaves-21,mid+23,eaves+2);
            Oval(Umber,mid,eaves-6,4,4);
        }
        if(tower){
            int cy=eaves+(bottom-eaves)/3;
            Oval(Ivory,mid,cy,23,23,Ink,4);
            Line(Ink,3,mid,cy,mid,cy-15);
            Line(Ink,3,mid,cy,mid+10,cy+4);
        }
    }

    // Preserve open spaces between objects even when a layer has a wide canvas.
    void Silhouette(Bitmap source,int x,int y,int fill,int outline){
        using(Bitmap shape=new Bitmap(source.Width,source.Height)){
            for(int j=0;j<source.Height;j++)for(int i=0;i<source.Width;i++){
                Color c=source.GetPixel(i,j);
                if(c.A>140)shape.SetPixel(i,j,ColorOf(outline));
            }
            foreach(Point delta in new[]{new Point(-1,0),new Point(1,0),new Point(0,-1),new Point(0,2)})
                g.DrawImageUnscaled(shape,x+delta.X,y+delta.Y);
            for(int j=0;j<source.Height;j++)for(int i=0;i<source.Width;i++){
                Color c=source.GetPixel(i,j);
                if(c.A<141)continue;
                float lum=c.GetBrightness();
                int color=lum<.29?outline:lum>.74?Ivory:lum<.45?Umber:fill;
                if(c.G>c.R+18 && c.G>c.B)color=Leaf;
                if(c.B>c.R+25)color=Slate;
                shape.SetPixel(i,j,ColorOf(color));
            }
            g.DrawImageUnscaled(shape,x,y);
        }
    }
    void RoomPiece(string name,Bitmap source,int x,int y,int w,int h){
        int mx=x+w/2,my=y+h/2;
        if(Regex.IsMatch(name,"^(floor|light|sunlight|rolls|parcel|board|photo|spring|graphflat|ledger|outgoing|loosetools)$"))return;
        if(name=="rug"||name=="mat"){
            Box(name=="rug"?Fir:Clay,x,y,w,h,Ink);
            Box(name=="rug"?Fir:Clay,x+4,y+4,w-8,h-8,Tan,1);
            if(name=="rug"){
                int radius=Math.Min(16,h/4);
                Poly(Leaf,Tan,mx-radius,my,mx,my-radius,mx+radius,my,mx,my+radius);
                Oval(0xe4c28a,mx,my,4,4);
            }
        }else if(name=="walls"){
            Box(0xacc4af,x,y,w,54,Ink);
            Box(Slate,x,y+39,w,12,Ink);
            Box(Umber,x,y,10,h,Ink);Box(Umber,x+w-10,y,10,h,Ink);
        }else if(name=="sill"){
            Box(Umber,x,y,w/2-22,h,Ink);
            Box(Umber,x+w/2+22,y,w/2-22,h,Ink);
        }else if(Regex.IsMatch(name,"fern|palm|fig|plant")){
            Box(Clay,mx-5,y+h-10,10,9,Ink);
            Tree(mx,my-3,Math.Max(w/2,9));
        }else if(Regex.IsMatch(name,"^(desk|worktable|repairbench|leftstand|rightstand)$")){
            Box(Umber,x,y,w,h,Ink);
            Box(Wheat,x,y,w,h*2/3,Ink);
            Line(Ivory,2,x+3,y+3,x+w-3,y+3);
            for(int k=x+16;k<x+w-10;k+=30)Line(Ink,2,k,y+h-6,k+6,y+h-6);
        }else{
            int fill=Regex.IsMatch(name,"clocks|mechanism|console|brass|register|lamps")?Wheat:
                Regex.IsMatch(name,"windows|globe")?Sea:Regex.IsMatch(name,"sofa|chair|seat|boxes")?Clay:Tan;
            Silhouette(source,x,y,fill,Ink);
        }
    }
    public void Add(string name,string path,int x,int y){
        name=name.ToLowerInvariant();
        using(Bitmap source=new Bitmap(path)){
            int w=source.Width,h=source.Height,mx=x+w/2,my=y+h/2;
            if(room){ RoomPiece(name,source,x,y,w,h);return; }
            if(Regex.IsMatch(name,"^tree ")){
                int r=Math.Min(w*2/5,h*2/5);
                Line(Ink,5,mx,my,mx,y+h-4);
                Tree(mx,y+h-r-10,r);
            }else if(Regex.IsMatch(name,"potted|bush|vase|flowers|garden bed")){
                Oval(Fir,mx,y+h-9,w*2/5,8,Ink);
                for(int i=0;i<w/9;i++)Oval(i%3==0?Wheat:Ivory,mx-w/3+i*7,y+h-9-dice.Next(5),2,2);
            }else if(name=="fountain"){
                Oval(Ink,mx,my+9,33,30);
                Oval(Ivory,mx,my+7,31,28);
                Oval(Sea,mx,my+7,26,23,Bay);
                Oval(Foam,mx,my+6,15,12,Bay);
                Oval(Slate,mx,my+3,9,8,Ink);
                Oval(Ivory,mx,my,5,5);
            }else if(Regex.IsMatch(name,"bench|pergola")){
                Box(Umber,x+3,my,w-6,h/3,Ink);
                Line(Tan,3,x+4,my+4,x+w-4,my+4);
            }else if(name=="deck"){
                Box(Tan,x,y,w,h,Ink,4);
                for(int i=x+8;i<x+w;i+=13)Line(Umber,2,i,y+3,i,y+h-3);
                Line(Ink,3,x,y+8,x+w,y+8);Line(Ink,3,x,y+h-8,x+w,y+h-8);
            }else if(Regex.IsMatch(name,"tender|skiff|boat")){
                Oval(Ivory,mx,my,w*2/5,h/3,Ink,3);
                Oval(Umber,mx,my,w/3,h/4);
                Line(Tan,3,mx-w/6,my-h/5,mx-w/6,my+h/5);
                Box(Clay,mx,my-h/5,w/5,h*2/5,Ink);
                Line(Ivory,2,mx+2,my-h/5+2,mx+2,my+h/5-2);
            }else if(name.Contains("container")){
                int color=name.EndsWith("2")?Slate:name.EndsWith("3")?Clay:Wheat;
                Box(color,x+1,y+1,w-2,h-2,Ink);
                Line(Ivory,2,x+4,y+4,x+w-5,y+4);
                for(int i=x+7;i<x+w-4;i+=8)Line(Ink,1,i,y+9,i,y+h-5);
            }else if(Regex.IsMatch(name,"container|crane|truck|crate|gate|wall|stairs|bridge|hedge|fence|steps")){
                Silhouette(source,x,y,name.Contains("crane")?Wheat:Tan,Ink);
            }else if(w>=80&&h>=88&&!Regex.IsMatch(name,"pigeon|lamp|clothes|van|hoist|shutter|shadow|glow|light|petal")){
                House(name,x,y,w,h);
            }
        }
    }
    public void Save(string path){
        g.Flush();Wash(false);sheet.Save(path,ImageFormat.Png);
    }
    public void Dispose(){
        g.Dispose();sheet.Dispose();
        foreach(var b in brushes.Values)b.Dispose();
        foreach(var p in pens.Values)p.Dispose();
    }
}
'@
}
$zones = [ordered]@{
    Main=''; CanalDocks=''; OldTown=''; ClockTowerHill=''
    PostOfficeInterior='Office'; GinoHouseInterior='Gino'
    MeridianAtelierInterior='Atelier'; ClockTowerWorkshop='Workshop'
}
foreach ($id in $zones.Keys) {
    $room = $zones[$id]
    $base = if ($room) { "$art/Rooms/$room" } else { "$art/Streets" }
    $folder = if ($room) { $base } else { "$base/$id" }
    if (-not (Test-Path -LiteralPath "$folder/layout.json")) {
        Write-Output "Skipping $id until layout.json exists"
        continue
    }
    $layout = Get-Content -LiteralPath "$folder/layout.json" -Raw -Encoding UTF8 | ConvertFrom-Json
    if ($room) {
        $ground = ''
        $floor = $layout.layers | Where-Object name -eq 'Floor'
        $size = [Drawing.Bitmap]::new((Join-Path $base $floor.file))
        $width = $size.Width
        $height = $size.Height
        $size.Dispose()
    } else {
        $ground = "$folder/Ground.png"
        $width = $layout.width*16
        $height = $layout.height*16
    }
    $map = [TownSketch]::new($ground,$width,$height)
    try {
        $index = 0
        foreach ($l in $layout.layers) {
            $l | Add-Member -NotePropertyName sequence -NotePropertyValue $index
            $index++
        }
        $layers = $layout.layers | Sort-Object @{Expression={if ($_.order -eq 0) { $_.sortY } else { $_.order*1000 }}},sequence
        foreach ($layer in $layers) {
            if ($layer.hidden) { continue }
            $map.Add($layer.name,(Join-Path $base $layer.file),$layer.x,$layer.y)
        }
        $map.Save("$target/$id.png")
        Write-Output "$id ${width}x${height}"
    } finally { $map.Dispose() }
}
