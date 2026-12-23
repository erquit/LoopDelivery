# Build original 32 px inventory icons. The courier uses a nearest-neighbor crop
# from the game's existing sheet. Optional -PreviewPath writes a contact sheet.
[CmdletBinding()]
param([string]$PreviewPath)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$game = (Resolve-Path "$PSScriptRoot/../..").Path
$target = Join-Path $game 'Assets/_Game/Sprites/Oakhaven/Icons'
[void][IO.Directory]::CreateDirectory($target)
if (-not ('OakhavenIcons' -as [type])) {
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

public static class OakhavenIcons {
    // All coordinates are inclusive pixels. Draw paths as joined square dots.
    const string keys = "xiwptbafgmrlvyshnkdouzecq";
    static string[] values = {
        "353042","554351","fff6d8","eed7a1","d4a36a","985641", // ink, shadow, paper, parchment, tan, leather
        "f39c40","174d49","38836b","85c887","db4939","ff8560", // amber, pine, jade, mint, red, coral
        "983644","ffdb58","92bed0","d3eaf0","58728d","354865", // wine, lemon, steel, shine, slate, navy
        "705784","eb773c","459bda","2072aa","f5b5b1","ffffff","a3d8d1"
    };
    static Bitmap im;
    static string folder;
    static Color C(char c) {
        if(c=='-') return Color.Transparent;
        int n=Convert.ToInt32(values[keys.IndexOf(c)],16);
        return Color.FromArgb(255,n>>16,(n>>8)&255,n&255);
    }
    static void R(char c,int x,int y,int r,int b) {
        Color co=C(c);
        for(int i=x;i<=r;i++) for(int j=y;j<=b;j++) im.SetPixel(i,j,co);
    }
    static void L(char c,int width,params int[] pts) {
        for(int i=2;i<pts.Length;i+=2){
            int x=pts[i-2],y=pts[i-1], dx=pts[i]-x,dy=pts[i+1]-y;
            int n=Math.Max(1,Math.Max(Math.Abs(dx),Math.Abs(dy)));
            for(int j=0;j<=n;j++){
                int a=x+(int)Math.Round(dx*j/(double)n)-(width-1)/2;
                int b=y+(int)Math.Round(dy*j/(double)n)-(width-1)/2;
                R(c,a,b,a+width-1,b+width-1);
            }
        }
    }
    static void D(char c,int x,int y,int r) {
        for(int i=-r;i<=r;i++)for(int j=-r;j<=r;j++)
            if(i*i+j*j<=r*r+r/2) R(c,x+i,y+j,x+i,y+j);
    }
    static void B(char c,int x,int y,int r,int b) {
        R('x',x+1,y,r-1,b); R('x',x,y+1,r,b-1); R(c,x+2,y+2,r-2,b-2);
        R(c,x+2,y+1,r-2,y+1); R(c,x+1,y+2,r-1,b-2);
    }
    static void Save(string name){
        im.Save(Path.Combine(folder,name+".png"),ImageFormat.Png);
        im.Dispose(); im=new Bitmap(32,32);
    }
    static void Sun(int x,int y,int scale) {
        string[] tile={"....a....",".a.....a.","...aaa...","..ayyaa..","a.ayyaa.a","..aaaaa..",".........",".f..f..f.","f.ff.ff.f"};
        for(int j=0;j<9;j++)for(int i=0;i<9;i++){
            char ch=tile[j][i]; if(ch=='.')continue;
            R(ch,x+i*scale,y+j*scale,x+(i+1)*scale-1,y+(j+1)*scale-1);
        }
    }
    static void Bearing(int x,int y){
        D('x',x,y,9);D('s',x,y,8);D('n',x,y,7);D('x',x,y,4);D('s',x,y,3);D('x',x,y,2);
        for(int i=0;i<8;i++){
            double a=i*Math.PI/4;
            int h=x+(int)Math.Round(6*Math.Cos(a)),k=y+(int)Math.Round(6*Math.Sin(a));
            D('h',h,k,1);R('s',h,k+1,h,k+1);
        }
    }
    static void Stamp(char color){
        D(color,15,15,14);D('w',15,15,12);D(color,15,15,11);D('w',15,15,10);
    }
    static void Envelope(){
        B('p',2,10,29,26); R('t',3,20,28,24);
        L('b',1,4,24,14,16,18,16,27,24);
        L('b',2,4,12,15,20,27,12);
        for(int i=0;i<8;i++)R('w',4+i*3/2,11+i,27-i*3/2,11+i);
        D('v',16,19,3);D('r',16,18,2);R('l',15,17,16,17);
    }
    public static void Build(string dir,string courier){
        folder=dir; im=new Bitmap(32,32);
        // Brass shutoff, red handwheel
        B('t',3,18,28,26); R('p',4,19,27,20); R('b',4,24,27,25);
        foreach(int x in new[]{2,24}){ B('a',x,16,x+5,28); R('y',x+1,18,x+2,25); }
        D('x',15,21,7); D('a',15,21,6); D('t',15,22,4); B('t',12,10,18,20);
        D('x',15,10,9);D('r',15,10,8);D('v',15,10,6);D('-',15,10,5);
        L('x',4,10,7,15,10,20,7);L('x',4,15,10,15,16);
        L('r',2,10,7,15,10,20,7);L('r',2,15,10,15,16);
        D('x',15,10,3);D('s',15,10,2);R('h',14,9,15,9);L('l',1,9,6,12,3,16,3);Save("Valve");

        // Accordion map with canal and destination pin
        for(int x=2;x<30;x++){
            int y=x<=11?9-(x-2)/2:x<20?5+(x-11)/2:9-(x-20)/2;
            R('x',x,y,x,y+19);
            if(x!=2&&x!=29)R(x<11?'w':x<20?'p':'w',x,y+2,x,y+17);
        }
        L('s',3,4,18,10,15,14,16,17,21,21,22,27,19);
        L('m',2,5,12,9,10);L('m',2,24,12,26,10);
        L('t',1,11,7,11,21);L('t',1,20,11,20,25);
        L('b',1,5,23,9,20,14,22,19,16);
        D('v',19,9,6);D('r',19,9,5);L('r',3,16,12,19,16,22,12);D('w',19,9,2);Save("Maps");

        // Date stamper with a numbered roller
        B('v',10,2,21,9); R('r',11,3,20,6); R('l',12,3,17,3);B('b',12,8,19,14);
        B('n',4,12,27,25); R('s',6,13,25,14);B('v',3,23,28,28); R('r',5,24,26,25);
        foreach(int x in new[]{8,16}){B('w',x,11,x+7,23);R('t',x+1,20,x+6,21);}
        L('x',1,10,15,11,14,11,18,10,18,12,18);L('x',1,18,14,21,14,19,18);Save("Wheel");
        Bearing(11,12);Bearing(20,20);Save("Bearings");

        // Spool and crank
        B('n',5,3,22,7); B('s',11,6,16,13);
        D('x',13,17,11);D('n',13,17,10);D('a',13,17,8);D('y',13,17,7);D('k',13,17,6);
        for(int i=0;i<6;i++)D('s',13+(int)Math.Round(4*Math.Cos(i*1.047)),17+(int)Math.Round(4*Math.Sin(i*1.047)),1);
        L('x',5,13,17,21,23,26,17);L('s',2,13,17,21,23,26,17);D('x',13,17,3);D('a',13,17,2);
        B('b',24,11,30,19);R('t',25,13,26,16);Save("Reel");

        B('t',2,4,29,27);R('p',3,6,28,12);R('b',3,24,28,26);
        R('v',18,5,21,26);R('r',18,5,20,24);R('v',3,16,28,19);R('r',3,16,28,18);
        L('v',2,19,16,23,11,26,12,24,16,19,17,23,22);
        L('l',1,20,16,24,12,25,13,23,15);
        for(int i=0;i<14;i++) R('w',4,6+i,21-i/2-i%2,6+i);
        Sun(5,7,1);R('b',5,17,11,17);Save("Mystery");
        Sun(2,2,3);Save("Sun");

        // Three scratches, a crooked sun sticker and black wheels
        foreach(int x in new[]{15,27}){D('x',x,42-x,3);D('t',x,42-x,1);}
        L('x',13,9,22,22,9);D('x',9,22,7);D('x',22,9,7);
        L('z',11,9,22,22,9);D('z',9,22,6);D('z',22,9,6);
        L('u',9,9,21,22,8);D('u',9,21,5);D('u',22,8,5);
        L('s',1,5,20,20,5);D('w',20,10,4);D('y',20,10,3);D('a',21,10,2);
        for(int i=0;i<3;i++)L('h',1,6+i*2,22-i,8+i*2,25-i);
        R('k',20,5,21,6);R('k',24,9,25,10);Save("Board");

        foreach(int x in new[]{7,24}){D('x',x,22,7);D('s',x,22,5);D('-',x,22,4);L('s',1,x-3,19,x+3,25);L('s',1,x-3,25,x+3,19);}
        L('x',3,10,12,7,22,15,22,10,11);L('x',3,15,22,21,14,24,22);L('x',3,21,14,19,6,16,6);
        L('g',1,10,12,7,22,15,22,10,11);L('g',1,15,22,21,14,24,22);L('g',1,21,14,19,6,16,6);
        L('b',3,7,10,12,10);D('x',15,22,2);D('a',15,22,1);
        B('g',21,5,30,13);R('m',22,6,29,7);R('f',23,10,28,10);Save("Bike");

        B('w',18,12,29,23);B('-',20,14,27,21);R('-',21,15,26,20);
        B('r',3,10,23,26); R('v',5,23,21,25);R('l',5,14,6,21);R('w',4,11,22,14);R('b',6,12,20,13);
        D('w',14,19,3);D('a',14,19,2);
        foreach(int x in new[]{8,14,20})L('s',2,x,7,x-1,5,x+1,2);Save("Coffee");

        for(int i=0;i<14;i++){int w=(14-i)/2;R('b',15-w,16+i,16+w,16+i);if(w>0)R('a',16-w,16+i,15+w,16+i);}
        L('t',1,12,17,18,23);L('t',1,19,17,13,23);
        D('b',15,11,9);D('y',15,11,8);D('w',13,9,5);D('y',15,12,6);
        D('y',9,15,3);D('y',21,15,3);L('g',3,19,6,24,3,23,5,19,6);L('m',1,20,5,24,3);Save("Gelato");

        B('k',15,9,26,23);R('-',19,12,23,19);
        B('g',6,6,21,29);R('m',8,10,10,25);R('f',18,9,20,27);R('p',7,14,20,20);
        D('r',14,17,2);R('s',7,25,20,26);B('n',6,2,21,8);R('s',8,3,18,5);R('h',9,3,11,5);Save("Thermos");

        B('w',2,3,29,28);R('s',5,6,26,22);D('p',21,10,3);R('n',5,19,26,22);
        L('b',1,5,8,11,14,19,14,25,8);R('i',5,8,6,18);R('i',25,8,26,18);R('i',5,16,26,17);
        foreach(int x in new[]{11,19}){D('i',x,15,4);D('t',x,16,3);R('x',x-1,16,x-1,16);R('x',x+2,16,x+2,16);R(x==11?'f':'b',x-3,19,x+3,22);}
        R('t',10,25,21,25);Save("Photo");

        B('p',6,3,25,29);R('g',7,5,24,9);R('t',7,25,24,27);R('w',9,6,22,6);
        L('f',2,15,14,15,23);L('g',3,15,22,10,19,14,20);L('g',2,16,21,21,18,20,20);
        for(int i=0;i<5;i++)D('r',15+(int)Math.Round(4*Math.Sin(i*1.257)),14-(int)Math.Round(4*Math.Cos(i*1.257)),2);
        D('y',15,14,2);Save("Seeds");

        L('i',2,5,15,7,6,14,3,21,6,23,15); B('n',3,10,24,28);R('s',5,14,20,25);R('h',6,15,8,24);
        R('r',4,11,23,15);R('l',6,11,21,12);L('r',3,11,15,11,20);L('r',3,18,15,18,17);
        L('x',5,18,27,26,11);L('t',3,18,27,26,11);B('s',23,7,29,14);R('u',24,6,28,10);R('z',24,5,26,8);Save("Paint");

        L('x',5,7,6,25,25);L('s',2,7,6,25,25);L('x',7,19,19,25,25);L('r',5,19,19,25,25);L('l',1,20,18,26,24);
        D('x',7,24,5);D('s',7,24,4);L('x',6,7,24,22,9);L('s',4,7,24,22,9);D('x',7,24,2);
        D('x',22,9,7);D('s',22,9,6);L('-',6,22,9,28,3);L('h',1,7,22,18,11);Save("Tools");

        B('k',5,2,26,29);R('n',7,4,24,26);B('m',8,4,23,11);
        for(int j=0;j<4;j++)R('f',10+j*3,7,11+j*3,8);
        for(int j=0;j<3;j++)for(int i=0;i<3;i++){R('x',9+5*i,13+5*j,12+5*i,16+5*j);R(i==2&&j==2?'g':'h',9+5*i,13+5*j,12+5*i,15+5*j);}
        Save("Keypad");

        foreach(int width in new[]{4,2,1}){
            char ink=width==4?'i':width==2?'a':'y';
            int x=28,y=16;
            for(int i=1;i<=140;i++){
                double a=i*0.12,r=13-i*0.079;
                int u=15+(int)Math.Round(r*Math.Cos(a)),v=16+(int)Math.Round(r*Math.Sin(a));
                L(ink,width,x,y,u,v);x=u;y=v;
            }
            L(ink,width,28,16,28,9,25,9);
        }
        Save("Spring");
        Envelope();Save("Letter");
        Envelope(); B('w',6,2,25,16);R('g',7,3,24,6);D('t',11,10,2);R('f',9,13,13,14);
        L('r',1,17,9,18,8,21,8,22,9,22,10,17,13,22,13);
        R('v',17,14,22,14);Save("Staff");

        L('b',15,9,20,22,12);D('b',9,20,8);D('b',22,12,8);
        L('a',13,9,19,22,11);D('a',9,19,7);D('a',22,11,7);
        L('y',6,6,17,21,8);L('w',2,6,15,13,11);
        for(int i=0;i<3;i++){L('b',3,7+5*i,15-3*i,11+5*i,21-3*i);L('p',1,6+5*i,15-3*i,10+5*i,21-3*i);}
        Save("Roll");
        // Front idle cell of ExpressCourier, from cap to chin.
        using(Bitmap player=new Bitmap(courier)){
            for(int y=0;y<16;y++)for(int x=0;x<16;x++){
                Color pixel=player.GetPixel(10+x,11+y);
                for(int j=0;j<2;j++)for(int i=0;i<2;i++)im.SetPixel(2*x+i,2*y+j,pixel);
            }
        }
        Save("Courier");
        L('f',7,5,16,12,23,26,8);L('g',5,5,15,12,22,26,7);L('m',1,4,13,12,21,26,6);Save("Check");
        D('x',15,16,14);D('t',15,16,13);D('b',15,17,12);D('w',15,16,11);
        for(int i=0;i<12;i++)D('i',15+(int)Math.Round(9*Math.Sin(i*Math.PI/6)),16+(int)Math.Round(9*Math.Cos(i*Math.PI/6)),i%3==0?1:0);
        L('x',2,10,16,15,16,15,9);L('r',1,15,16,21,21);D('r',15,16,2);Save("Clock");

        Stamp('b');L('b',2,15,8,15,23);
        for(int i=0;i<3;i++){L('b',2,10,10+i*4,13,13+i*4);L('b',2,20,10+i*4,17,13+i*4);}
        Save("StampValve");
        Stamp('k');L('k',4,17,13,20,10);
        L('k',2,9,21,11,14,15,12,18,15,16,19,9,21);
        L('k',1,9,21,14,16);D('k',14,16,1);L('w',1,16,11,20,15);Save("StampMaps");
        Stamp('v');R('v',9,10,21,21);R('w',11,14,19,19);R('v',12,8,13,11);R('v',17,8,18,11);
        R('v',12,15,13,16);R('v',15,15,16,16);R('v',12,18,13,18);R('v',15,18,16,18);Save("StampWheel");
        Stamp('f');D('f',15,15,8);D('w',15,15,4);D('f',15,15,2);
        for(int i=0;i<8;i++)D('w',15+(int)Math.Round(6*Math.Cos(i*Math.PI/4)),15+(int)Math.Round(6*Math.Sin(i*Math.PI/4)),1);
        Save("StampBearings");
        im.Dispose();
    }
}
'@
}
[OakhavenIcons]::Build($target, "$game/Assets/_Game/Sprites/ExpressCourier.png")
if ($PreviewPath) {
    $out = [IO.Path]::GetFullPath($PreviewPath)
    [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($out))
    $sheet = [Drawing.Bitmap]::new(896,560)
    $graphics = [Drawing.Graphics]::FromImage($sheet)
    try {
        $graphics.Clear([Drawing.Color]::FromArgb(242,232,207))
        $graphics.PixelOffsetMode = 'Half'
        $graphics.InterpolationMode = 'NearestNeighbor'
        $index = 0
        foreach ($file in Get-ChildItem -LiteralPath $target -Filter '*.png' | Sort-Object Name) {
            $icon = [Drawing.Bitmap]::new($file.FullName)
            try {
                $x = ($index%7)*128
                $y = [Math]::Floor($index/7)*140
                $graphics.DrawImage($icon,$x+16,$y+10,96,96)
                $graphics.DrawString($file.BaseName,[Drawing.SystemFonts]::CaptionFont,[Drawing.Brushes]::DarkSlateGray,$x+16,$y+112)
            } finally { $icon.Dispose() }
            $index++
        }
        $sheet.Save($out,[Drawing.Imaging.ImageFormat]::Png)
        Write-Output $out
    } finally { $graphics.Dispose(); $sheet.Dispose() }
}
