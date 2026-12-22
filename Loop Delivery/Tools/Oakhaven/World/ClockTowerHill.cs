using System;
using System.Drawing;

partial class Town {
    // The brass strip is a ruler up the hillside. Three shallow stone steps
    // between the columns mark the change from the garden to Arthur's door.
    void ClockTerrace() {
        const string slate="#84919a";
        Surface(Pine,23,17,22,10);
        Surface(Cream,24,18,20,8);
        Surface(Tan,30,17,8,10);
        Surface(Cream,31,17,6,10);
        foreach (bool east in new[]{false,true}) {
            double outer=east?44.5:23.5;
            double inner=east?37.5:30.5;
            double start=east?37.5:23.5;
            Border(start,18.5,7,false,slate);
            Border(outer,18.5,3.5,true,slate);
            Border(outer,24.5,2,true,slate);
            Border(start,26.5,7,false,slate);
            Border(inner,26.5,1.5,true,slate);
            InlaidTile(outer,26.5,slate);
            InlaidTile(inner,26.5,slate);
            Border(east?36.5:31.5,28,13,true,slate);
            Border(east?36.5:31.5,45,11,true,slate);
        }
        for(int i=0;i<3;i++) {
            int y=P(26.5)+i*8;
            Fill(ground,"#efe3cd",P(30.75),y,P(6.5),1);
            Fill(ground,"#b6aeaa",P(30.75),y+5,P(6.5),2);
            Fill(ground,"#897e7c",P(30.75),y+7,P(6.5),1);
        }
        int centre=P(34);
        Fill(ground,"#99704d",centre-2,P(20),4,P(h-20));
        Fill(ground,"#ffdd8a",centre-1,P(20),2,P(h-20));
        for(int y=23;y<h;y+=2) {
            int half=(y-23)%6==0 ? 8 : 4;
            Fill(ground,"#99704d",centre-half,P(y),half*2,3);
            Fill(ground,"#ffdd8a",centre-half+1,P(y)+1,half*2-2,1);
        }
    }

    partial void Hill() {
        Materials();
        Surface(Grass,0,0,w,h);
        Scatter(0,13,28,4,85); Scatter(40,13,28,4,85);
        Scatter(0,27,9,25,54); Scatter(59,27,9,25,54);
        Scatter(15,27,15,13,57); Scatter(39,27,14,13,57);
        Scatter(8,48,22,6,40); Scatter(39,48,22,6,40);
        folder="Above the clouds";
        var sky=KitLayer("hill","Sunrise",0,0,704,172);
        Blit(ground,sky,0,0); sky.RotateFlip(RotateFlipType.RotateNoneFlipX); Blit(ground,sky,704,0);
        Solid(0,0,w,12.86);
        // Firs frame the skyline. Leave the tower and its clock readable.
        for(int i=0;i<4;i++) {
            for(int x=0;x<70;x+=2)
                Put(Pick("11:Tree_230","11:Tree_231","11:Tree_236","11:Tree_238","11:Tree_239"),x+dice.NextDouble(),10.9+.9*i+dice.NextDouble()*.93,"Distant pine",-15+i);
        }
        Surface(Cream,4,19,60,8);
        Surface(Pine,4,22,60,3);
        Surface(Tan,31,20,6,36);
        Surface(Cream,32,20,4,36);
        Surface(Cobble,10,26,4,16);
        Surface(Cobble,54,26,4,16);
        Surface(Tan,10,41,48,4);
        ClockTerrace();
        folder="Observatory terrace";
        images["Observatory"]=KitLayer("hill","Observatory dome",60,53,162,212);
        Building("Observatory",16,20.44,9.37,5.84,"Observatory");
        Building("17:Large_Greenhouse_Example",52,20.55,7.7,4.25,"Orangery");
        Building("13:Clock_Tower_2",34,20.3125,7.14,3.8,"Clock tower",padding:9);
        At("ClockFace",34,12.37); At("TowerDoor",34,20.97);
        At("Arthur",35.26,21.88); At("TowerArrival",34,23.12); At("Notice",32.22,21.54);
        Pair("3:Tree_7",34,20.75,8.75,1,.65);
        Prop("22:Red_Mailbox_1_Front",40.5,21.75); Prop("22:Big_Blue_Mailbox",27.5,21.75);
        Pair("17:Bush_Potted_9",34,21.38,4.79,1.3,.77);
        Pair("17:Flowers_Bench_Horizontal",34,25.5,12.51,2.77,.6);
        Lights(25.71,10,19.36,25,43,48.64,58);
        Bench(16,26.28); Bench(52,26.28);
        Birds(26.65,23.34); Birds(44.85,23);
        Prop("11:Sign_5",43.94,22.27);
        Pair("17:Pillar_4",34,26.92,3.5,1,.84);
        folder="Terraced gardens";
        for(int row=0;row<5;row++) {
            double y=30+row*2.35;
            for(int j=0;j<4;j++) {
                double x=16.8+j*3.1;
                Tree(x,y+dice.NextDouble(),2); Tree(68-x,y+dice.NextDouble(),2);
            }
        }
        for(int edge=0;edge<2;edge++) {
            Grove(edge==0?0:60,16,8,36,39,2);
            Grove(edge==0?0:55,45,13,11,18,2);
            for(int i=0;i<3;i++) {
                double x=edge==0?29.15:38.85;
                Prop("17:Big_Sunflower_Vase",x,30.43+4.12*i);
            }
        }
        Lights(32,31.12,36.88); Lights(39.12,31.12,36.88);
        Lights(47.1,25.25,31.12,36.88,42.75);
        Bench(23,46.56); Bench(45,46.56);
        FlowersAlong(15,26,49.05); FlowersAlong(42,53,49.05);
        Edge(1,30,53,2); Edge(38,69,53,2);
        Pair("17:Pillar_2",34,52.74,2.36,.74,.94);
        At("HillRoad",34,54.86); At("FromGate",34,52.52);
        End();
    }
}
