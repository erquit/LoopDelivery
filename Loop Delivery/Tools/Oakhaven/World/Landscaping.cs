using System;
using System.Drawing;
using System.Linq;

partial class Town {
    const string Grass = "Grass paving", Cream = "Cream paving", Tan = "Plaza paving",
        Cobble = "Cobbles", Slate = "Dock paving", Road = "Asphalt", Brick = "Brick paving", Pine = "Cliff paving";
    void Materials() {
        images[Grass] = Piece("Terrain",16,112,16,16);
        images[Cream] = Piece("Paving",144,0,64,64);
        images[Tan] = Piece("Paving",144,368,64,64);
        images[Cobble] = Piece("Terrain",400,144,32,32);
        images[Slate] = Piece("Paving",624,368,64,64);
        images[Road] = Piece("Paving",0,64,64,64);
        images[Brick] = Piece("Paving",624,736,32,32);
        images[Pine] = Piece("Paving",624,0,32,32);
        images["Crossing"] = Piece("Paving",112,64,32,32);
        images["White Dash"] = Piece("Paving",448,1120,16,16);
        images["Petals"] = Piece("Terrain",400,144,32,32);
        images["HomeA"] = Art("24:24_Additional_Houses_Terraced_House_1_16x16");
        images["HomeB"] = Art("24:24_Additional_Houses_Terraced_House_5_16x16");
    }
    void Surface(string key, double x,double y,double width,double height) =>
        Tile(ground,Art(key),P(x),P(y),P(width),P(height));
    void Patch(double x,double y,double width,double height) {
        // Blend grass edges with the original 9-slice corners and highlights.
        for(int i=0;i<width;i++)
        for(int j=0;j<height;j++) {
            int u=i==0?0:i==width-1?2:1, v=j==0?0:j==height-1?2:1;
            string id="Lawn"+u+v;
            if(!images.ContainsKey(id)) images[id]=Piece("Terrain",u*16,96+16*v,16,16);
            Blit(ground,images[id],P(x+i),P(y+j));
        }
        Scatter(x+.4,y+.4,width-.9,height-.9,(int)(width*height*.22));
    }
    void Scatter(double x,double y,double width,double height,int count) {
        for(int i=0;i<count;i++) {
            string key=dice.Next(6)==0?"3:Flowers_3":"3:Flowers_"+dice.Next(1,4);
            Blit(detail,Art(key),P(x+(width-.55)*dice.NextDouble()),P(y+(height-.55)*dice.NextDouble()));
        }
    }
    void Oval(string key,double x,double y,double radiusX,double radiusY) {
        using(var g=Ink(ground)) using(var b=new TextureBrush(Art(key)))
            g.FillEllipse(b,P(x-radiusX),P(y-radiusY),P(radiusX*2),P(radiusY*2));
    }
    void Street(int x,int y,int length,int size=5, bool vertical=false) {
        Surface(Cream,x-1,y-1,vertical?size+2:length+2,vertical?length+2:size+2);
        Surface(Road,x,y,vertical?size:length,vertical?length:size);
        for(int n=1;n<length-1;n+=3){
            if (vertical) Fill(ground,"#ebdcc9ba",P(x+size*.5)-1,P(y+n),2,16);
            else Fill(ground,"#ebdcc9ba",P(x+n),P(y+size*.5)-1,16,2);
        }
        if(!vertical) {
            Fill(ground,"#382f4540",P(x),P(y),P(length),3);
            Fill(ground,"#e8c98485",P(x),P(y+size)-2,P(length),2);
        }
    }
    string Pick(params string[] options) => options[dice.Next(options.Length)];
    void Tree(double x,double y,int variety=0) {
        string key=variety==2 ? Pick("11:Tree_194","11:Tree_210","11:Tree_206","11:Tree_214") :
            variety==1?Pick("3:Tree_11","3:Tree_12","3:Tree_14","3:Tree_6"):
            Pick("7:Tree_1","7:Tree_3","7:Tree_4","3:Tree_5","3:Tree_7","11:Tree_52");
        Put(key,x,y,null,0,false,-.25);
        Block(x,y-.12,.94,.75,layers.Count,3);
    }
    void Grove(double x,double y,double width,double height,int count,int style=0) {
        for(int i=0;i<count;i++) Tree(x+width*dice.NextDouble(), y+height*dice.NextDouble(),style);
    }
    void Edge(double a,double b,double y, int style=0) {
        for(double x=a;x<b;x+=1.55+dice.NextDouble()*1.14) Tree(x,y+dice.NextDouble()*1.6,style);
    }
    void Pair(string key,double x,double y,double space,double bw=.7,double bh=.45) {
        Prop(key,x-space,y,bw,bh); Prop(key,x+space,y,bw,bh);
    }
    void Bench(double x,double y,bool flowers=true) {
        Prop("3:Bench_2",x,y,2.7,.74);
        if(flowers) Prop("3:Flower_Bush_5",x,y+.56,2.7,.51);
    }
    void Lights(double y,params double[] coords) {
        foreach(double x in coords) Prop("3:Street_Lamp_5",x,y,.45,.4);
    }
    void Plants(double y,params double[] coords) {
        foreach(double x in coords) Prop(Pick("7:Potted_Plant_1","17:Red_Flower_Bench","17:Big_Sunflower_Vase","17:Bush_Potted_3"),x,y);
    }
    void Birds(double x,double y) {
        Put("3:Pigeon_1",x,y,"Pigeon"); Put("3:Pigeon_2",x+1.25,y+.46,"Pigeon");
    }
    void FlowersAlong(double start,double end,double y) {
        for(double x=start;x<end;x+=2.95) Prop(Pick("3:Flower_Bush_4","3:Flower_Bush_5"),x,y,2.68,.54);
    }
    void Cafe(double x,double y) {
        Prop("10:Street_Food_Table_2",x,y,1,.6);
        Pair("10:Street_Food_Chair_1",x,y,1.12,.7,.53);
    }
}
