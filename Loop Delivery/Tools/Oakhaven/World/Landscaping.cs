using System;
using System.Drawing;
using System.Linq;

partial class Town {
    const string Grass = "Grass paving", Cream = "Cream paving", Tan = "Plaza paving",
        Cobble = "Cobbles", Slate = "Dock paving", Road = "Asphalt", Pine = "Cliff paving";
    void Materials() {
        images[Grass] = Piece("Terrain",16,112,16,16);
        images[Cream] = Piece("Paving",144,0,64,64);
        images[Tan] = Piece("Paving",144,368,64,64);
        images[Cobble] = Piece("Terrain",400,144,32,32);
        images[Slate] = Piece("Paving",624,368,64,64);
        images[Road] = Piece("Paving",0,64,64,64);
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
    // Narrow bands of cut stone. Keep the grout and lit edge on whole pixels.
    void Border(double x,double y,double length,bool vertical=false,string stone="#b3967d") {
        int left=P(x), top=P(y), size=P(length);
        void Strip(int offset,int thickness,string color) {
            if(vertical) Fill(ground,color,left+offset,top,thickness,size);
            else Fill(ground,color,left,top+offset,size,thickness);
        }
        Strip(-3,6,"#837571");
        Strip(-2,4,stone);
        Strip(-2,1,"#fff1c58a");
        Strip(3,1,"#fff6dfb0");
        for(int i=8;i<size;i+=16) {
            if(vertical) Fill(ground,"#574d604a",left-2,top+i,4,1);
            else Fill(ground,"#574d604a",left+i,top-2,1,4);
        }
    }

    void InlaidTile(double x,double y,string stone) {
        int cx=P(x), cy=P(y);
        void Diamond(int radius,string color) {
            for(int j=-radius;j<=radius;j++) {
                int span=radius-Math.Abs(j);
                Fill(ground,color,cx-span,cy+j,span*2+1,1);
            }
        }
        Diamond(9,"#897671");
        Diamond(8,"#f7e3be");
        Diamond(6,stone);
        Diamond(2,"#ffe3a2");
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
    void Pair(string key,double x,double y,double space,double bw=.7,double bh=.45,int padding=0) {
        Prop(key,x-space,y,bw,bh,padding:padding);
        Prop(key,x+space,y,bw,bh,padding:padding);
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
        // The pack supplies separate left and right ends. Keep the existing
        // asset key so every table in the square retains its sprite reference.
        const string table = "10:Street_Food_Table_2";
        if (!files.ContainsKey(table)) {
            var top = new Bitmap(32,32);
            Blit(top,Art(table),0,0);
            Blit(top,Art("10:Street_Food_Table_8"),16,0);
            Register(table,top);
        }
        Prop(table,x,y,30.0/16,.6);
        Pair("10:Street_Food_Chair_1",x,y,26.0/16,.7,.53);
    }
}
