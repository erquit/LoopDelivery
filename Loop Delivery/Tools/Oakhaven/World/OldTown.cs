using System;
using System.Drawing;

partial class Town {
    partial void Quarter() {
        Materials();
        Surface(Cobble,0,0,w,h);
        Surface(Tan,0,1,w,18); Surface(Tan,0,36,w,20);
        Surface(Cream,0,24,70,2); Surface(Cream,0,33,70,3);
        Surface(Cream,52,0,8,34); Surface(Cobble,53,0,6,24);
        Surface(Cream,5,8,6,40); Surface(Cream,31,20,6,28);
        Surface(Cream,11,45,54,4);
        Patch(0,0,52,15); Patch(60,0,10,24); Patch(0,12,5,11);
        Patch(1,36,26,8); Patch(2,49,66,7);
        Patch(40,37,11,6); Patch(55,35,15,10);
        Patch(29,15,23,9); Patch(11,10,15,13);
        folder="Shaded mews";
        Edge(0,52,3); Edge(60,70,4); Edge(0,27,42.75); Edge(2,70,54);
        Grove(0,4.5,4.3,18,12); Grove(29,4,12,11,10);
        Grove(60,5,10,12,12); Grove(62,34,8,7.7,9);
        Grove(3,49,8,4,6); Grove(43,38,7,3,4,1);
        Tree(7,22.94,1); Tree(29,23.1,1); Tree(50.63,23.8,1);
        folder="Letterbox lane";
        Building("HomeA",17,22.63,11.44,6.42,"Marco's studio");
        At("Marco",19.8,23.32);
        Pair("7:Potted_Plant_1",17,22.97,5.88); Prop("8:Tool_Box_1",18.46,22.99,1.33,.67);
        Prop("3:Hanging_Clothes_5",25.52,20.23,3.8,.34);
        Prop("3:Hanging_Clothes_7",26.3,17.8,3.8,.34);
        Prop("17:Wood_Box_Empty",15.45,22.96,1.28,.6);
        Prop("22:Red_Mailbox_1_Side_1",8.65,23.49); Bench(25.24,24.38,false);
        images["Meridian House"] = KitLayer("quarter","Meridian House",180,-43,288,268);
        Building("Meridian House",39.15,24.72,17.4,7.72,"Meridian House");
        At("MeridianDoor",41.86,24.3); At("MeridianArrival",41.86,26.06);
        At("SunSign",40.42,19.5); At("Vera",39.7,24.77);
        Prop("3:Info_Sign_3",43.94,25.09); Bench(34.84,25.32,false);
        Prop("17:Big_Sunflower_Vase",48.58,24.03);
        Plants(25.3,31.75,38.6,46.25);
        At("OldRoadWest",1.24,28); At("FromCanal",3.42,28);
        Prop("11:Sign_5",2.4,25.49);
        Lights(25.65,5.7,13.4,30.55,49.29,62.15);
        Lights(34.76,3.21,6.4,29.89,37.92,53.42,65);
        Birds(33.54,28.46); Birds(15.7,32.13); Birds(50.1,30.3);
        folder="Elia's flower garden";
        Patch(11,33,15,7);
        Prop("17:Pergola_Example",17.1,36.91,3.88,1.55);
        Prop("17:Grass_Arch_2",22.13,36.17,0,0);
        At("Elia",19.75,33.25); At("Bloom",21.9,37.17);
        FlowersAlong(11.25,15,34.65); FlowersAlong(24.4,27.7,34.68);
        FlowersAlong(14,26,37.95); Plants(36.84,13,19.76,24.74);
        Bench(8.7,34.8,false); Bench(44.08,34.65,false);
        Prop("3:Hanging_Clothes_3",48,36.34,3.4,.51);
        Prop("17:Flowers_Bench_Horizontal",32,34.27,2.77,.6);
        Prop("17:Flowers_Bench_Horizontal",58,34.1,2.77,.6);
        folder="Repairer's court";
        Building("HomeB",64.26,22.94,10.5,6.32,"Weaver's row",padding:8);
        Pair("7:Potted_Flowers_5",64.26,23.94,4.46);
        Bench(64,25.01,false);
        Pair("3:Street_Lamp_5",56,22.6,2.85);
        Prop("11:Sign_5",58.25,24.56);
        for(int i=0;i<6;i++) {
            Tree(51.96,18.1-i*2.85,1); Tree(59.75,16.9-i*2.64,1);
        }
        // The arch is a scene boundary. Its hedge closes the remaining northern gap.
        Solid(50,14.4,10,3.83);
        Block(54.05,20.6,1.07,2.9); Block(57.95,20.6,1.07,2.9);
        At("Gate",56,20.5); At("FromHill",56,22.64);
        folder="Lower courtyards";
        Prop("17:Large_Greenhouse_Example",40,46.6,7.7,2.84);
        Prop("3:Hanging_Clothes_5",50.5,43.48,3.7,.34);
        Plants(46.66,35.35,44.78,54.76);
        Prop("11:Benched_Table_2",58.6,40.5,1.9,1.13);
        Prop("10:Fruit_Flowers_Cart_4",57.03,44.92,2.48,1,padding:10);
        for (int i=0;i<3;i++) {
            Bench(16.33+i*14.25,48.25); Tree(23.24+i*14.33,51.58);
        }
        Lights(46.75,4.25,26.3,49,64.68);
        End();
    }
}
