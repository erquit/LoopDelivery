using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;

// This offline importer is deliberately separate from gameplay. One tile is 16 px.
// All artist coordinates use a top-left origin. Objects are positioned by their feet.
// Only art actually used by the scenes gets copied to the Unity project.
partial class Town
{
    static string project, kit, pack, output, preview;
    static Dictionary<string,string> paths;
    static readonly JavaScriptSerializer json = new JavaScriptSerializer { MaxJsonLength = 10000000 };
    static readonly Dictionary<string,Bitmap> images = new Dictionary<string,Bitmap>();
    static readonly Dictionary<string,object[]> recipes = new Dictionary<string,object[]>();
    static readonly Dictionary<string,string> files = new Dictionary<string,string>();

    class Stamp {
        public string name, file, group;
        public int x, y, order, sortY;
        public bool hidden;
    }
    readonly List<Stamp> layers = new List<Stamp>();
    readonly List<object> solids = new List<object>();
    readonly List<object> anchors = new List<object>();
    readonly List<object> wood = new List<object>();
    readonly string scene;
    readonly int w, h;
    readonly Bitmap ground, detail;
    readonly Random dice;
    string folder = "Street furniture";
    static int P(double units) => (int)Math.Round(units * 16);
    static Color C(string value) {
        var c = ColorTranslator.FromHtml(value.Substring(0,7));
        return value.Length > 7 ? Color.FromArgb(Convert.ToInt32(value.Substring(7),16),c) : c;
    }
    static void Main(string[] args) {
        project = args[0];
        kit = Path.GetFullPath(Path.Combine(project, "../astra_persistent/Scene_Kit"));
        var assets = Path.GetFullPath(Path.Combine(project, "../Asset_Packs"));
        pack = Path.Combine(assets, "Modern_Exteriors_16x16");
        if (!Directory.Exists(pack))
            pack = Path.Combine(assets, "modernexteriors-win/Modern_Exteriors_16x16");
        if (!Directory.Exists(pack)) throw new DirectoryNotFoundException("Missing Modern Exteriors in " + assets);
        preview = Path.Combine(project, "Library/Oakhaven");
        output = args.Length > 2 && args[2] == "preview"
            ? Path.Combine(preview, "Streets")
            : Path.Combine(project, "Assets/_Game/Sprites/Oakhaven/Streets");
        Directory.CreateDirectory(output);
        Directory.CreateDirectory(Path.Combine(output,"Pieces"));
        paths = json.Deserialize<Dictionary<string,string>>(File.ReadAllText(Path.Combine(kit,"Sources.json")));
        string scope = args[1];
        if (scope == "Main" || scope == "All") new Town("Main",71,58,197).Square();
        if (scope == "CanalDocks" || scope == "All") new Town("CanalDocks",70,56,341).Canal();
        if (scope == "OldTown" || scope == "All") new Town("OldTown",70,56,913).Quarter();
        if (scope == "ClockTowerHill" || scope == "All") new Town("ClockTowerHill",68,56,104).Hill();
    }
    Town(string key, int width, int height, int seed) {
        scene = key; w = width; h = height;
        dice = new Random(seed);
        ground = new Bitmap(w*16,h*16); detail = new Bitmap(w*16,h*16);
        // All exits are deliberate interact points inside the play boundary.
        Solid(0,0,w,.45); Solid(0,h-.45,w,.45); Solid(0,0,.45,h); Solid(w-.45,0,.45,h);
    }
    static Graphics Ink(Bitmap target) {
        var g = Graphics.FromImage(target);
        g.PixelOffsetMode = PixelOffsetMode.Half;
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.SmoothingMode = SmoothingMode.None;
        return g;
    }
    static Bitmap Art(string key) {
        if (images.TryGetValue(key,out var bmp)) return bmp;
        string file;
        if (paths.TryGetValue(key,out var src)) {
            var root = src.StartsWith("ME/") ? pack : src.StartsWith("MI/") ?
                Path.Combine(project,"../asset_packs/moderninteriors-win") : Path.Combine(kit,"../Downloads/Visual");
            file = Path.Combine(root,src.Substring(src.IndexOf('/')+1));
        } else if (key.StartsWith("game/")) file = Path.Combine(project,"Assets/_Game",key.Substring(5));
        else {
            string[] id = key.Split(':');
            var dir = Directory.GetDirectories(Path.Combine(pack,"ME_Theme_Sorter_16x16"),id[0]+"_*").First();
            file = Directory.GetFiles(dir,"*16x16_"+id[1]+".png").Single();
        }
        using (var stream = File.OpenRead(@"\\?\" + Path.GetFullPath(file)))
        using (var original = new Bitmap(stream))
            return images[key] = new Bitmap(original);
    }
    static Bitmap Piece(string key, int x, int y, int width, int height, int targetW=0, int targetH=0) {
        var bmp = new Bitmap(targetW>0?targetW:width,targetH>0?targetH:height);
        using (var g=Ink(bmp)) g.DrawImage(Art(key), new Rectangle(0,0,bmp.Width,bmp.Height),x,y,width,height,GraphicsUnit.Pixel);
        return bmp;
    }
    static void Fill(Bitmap bmp, string hex, int x, int y, int width, int height) {
        using(var g=Ink(bmp)) using (var b=new SolidBrush(C(hex))) g.FillRectangle(b,x,y,width,height);
    }
    static void Blit(Bitmap bmp, Bitmap item,int x,int y) {
        using(var g=Ink(bmp)) g.DrawImageUnscaled(item,x,y);
    }
    static void Tile(Bitmap bmp, Bitmap tile, int x,int y,int width,int height) {
        using(var g=Ink(bmp)) {
            g.SetClip(new Rectangle(x,y,width,height));
            for(int j=y; j<y+height; j+=tile.Height)
            for(int i=x; i<x+width; i+=tile.Width) g.DrawImageUnscaled(tile,i,j);
        }
    }

    // Reuse a concept layer's original component crops to build a single movable landmark.
    static Bitmap KitLayer(string view, string title,int x0,int y0,int width,int height,bool includeShadows=true) {
        if (!recipes.TryGetValue(view,out var recipe)) {
            var jsonText = File.ReadAllText(Path.Combine(kit, "Layouts", view+".json"));
            recipe = recipes[view] = (object[])json.DeserializeObject(jsonText).AsDict()["layers"];
        }
        var result = new Bitmap(width,height);
        var layer=recipe.Select(e=>e.AsDict()).Single(e=>(string)e["name"]==title);
        foreach (var raw in (object[])layer["items"]) {
            var item=raw.AsDict();
            int I(string key) => item.TryGetValue(key,out var v)?Convert.ToInt32(v):0;
            int x=I("x")-x0, y=I("y")-y0;
            if(item.ContainsKey("fill")) {
                if(includeShadows) Fill(result,(string)item["fill"],x,y,I("width"),I("height"));
                continue;
            }
            bool tile=item.ContainsKey("tile");
            string id=(string)item[tile?"tile":"sprite"];
            Bitmap sprite=Art(id);
            if(item.TryGetValue("crop",out var area)) {
                int[] a=((object[])area).Cast<int>().ToArray();
                sprite=Piece(id,a[0],a[1],a[2],a[3],tile?0:I("width"),tile?0:I("height"));
            }
            if(tile) Tile(result,sprite,x,y,I("width"),I("height")); else Blit(result,sprite,x,y);
        }
        return result;
    }
    static string Register(string id, Bitmap img) {
        if(files.TryGetValue(id,out var p)) return p;
        p="Pieces/"+id.Replace(':','-').Replace('/','_').Replace(' ','_')+".png";
        img.Save(Path.Combine(output,p),ImageFormat.Png);
        images[id]=img; files[id]=p;
        return p;
    }
    // order 0 participates in actor sorting by foot height, others are explicit planes.
    void Put(string id,double x,double y,string label=null,int order=0, bool hidden=false, double footOffset=0) {
        var b=Art(id);
        var file=Register(id,b);
        layers.Add(new Stamp {name=label??id.Split(':').Last().Replace('_',' '), file=file, x=P(x)-b.Width/2,
            y=P(y)-b.Height, order=order, sortY=P(y+footOffset), group=folder, hidden=hidden});
    }
    // One-based indices let the editor parent each footprint and shadow to the same movable prop.
    void Solid(double x,double y,double width,double height,int owner=0,int shadow=0) =>
        solids.Add(new {x=P(x),y=P(y),w=P(width),h=P(height),owner,shadow});
    void Boardwalk(double x,double y,double width,double height) => wood.Add(new {x=P(x),y=P(y),w=P(width),h=P(height)});
    void At(string name,double x,double y) => anchors.Add(new {name,x=P(x),y=P(y)});
    void Block(double x,double y,double width,double height,int owner=0,int shadow=0) =>
        Solid(x-width/2,y-height,width,height,owner,shadow);
    // Some original sprites include empty rows below their feet. Keep their
    // shadows, sorting and collision on the ground even when the image is padded.
    void Prop(string key,double x,double y,double bw=.72,double bh=.46,string label=null,int padding=0) {
        double extra=padding/16.0;
        Put(key,x,y+extra,label,footOffset:-extra);
        if(bw<=0) return;
        Block(x,y,bw,bh,layers.Count,1);
    }
    void Building(string id,double x,double y,double width,double depth,string label,int padding=0) {
        double extra=padding/16.0;
        Put(id,x,y+extra,label,footOffset:-extra);
        Block(x,y,width,depth,layers.Count,2);
    }
    void End() {
        var root=Path.Combine(output,scene);
        Directory.CreateDirectory(root);
        ground.Save(Path.Combine(root,"Ground.png"),ImageFormat.Png);
        detail.Save(Path.Combine(root,"Decals.png"),ImageFormat.Png);
        // Keep a full scene proof in Library. In-game the base is a Tilemap, not this proof.
        var composite=new Bitmap(ground);
        Blit(composite,detail,0,0);
        foreach(var item in layers.Where(i=>!i.hidden).OrderBy(i=>i.order==0?i.sortY:i.order*1000)) {
            var id=files.First(pair=>pair.Value==item.file).Key;
            Blit(composite,images[id],item.x,item.y);
        }
        composite.Save(Path.Combine(preview,scene+".png"),ImageFormat.Png);
        File.WriteAllText(Path.Combine(root,"layout.json"),json.Serialize(new{width=w,height=h,layers,solids,anchors,wood}));
        Console.WriteLine("{0}: {1} sprites, {2} colliders, {3} anchors",scene,layers.Count,solids.Count,anchors.Count);
    }
}
static class JsonNodes {
    public static Dictionary<string,object> AsDict(this object item) => (Dictionary<string,object>) item;
}
