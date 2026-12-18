using System;
using System.Drawing;

partial class Town {
    // The fountain sits where the north-south walk meets the two kiosk queues.
    void FountainCourt() {
        Surface(Cream,19,16,33,14);
        Surface(Cream,27,13,17,20);
        Surface(Tan,19,21,33,4);
        Surface(Tan,33,13,5,21);
        Surface(Cream,28,19,15,8);

        // Four open corners give the main paths a clear run into the square.
        foreach (bool east in new[]{false,true}) {
            double x=east?43.5:27.5;
            foreach (bool south in new[]{false,true}) {
                double y=south?27.5:18.5;
                Border(east?38.5:27.5,y,5);
                Border(x,south?24.75:18.5,2.75,true);
                InlaidTile(x,y,"#6b9492");
            }
            Surface(Tan,east?41:28,20,2,6);
        }
        // A short strip of blue tile echoes the basin without blocking the walkway.
        Border(32,20,7,false,"#7da5a2");
        Border(32,26,7,false,"#7da5a2");
        foreach(double x in new[]{32.0,39.0}) {
            InlaidTile(x,20,"#b8785c");
            InlaidTile(x,26,"#b8785c");
        }
    }

    Bitmap Bookshop() {
        // Use the entire shopfront. The old concept crop cut off its sill and
        // included part of a pavement plant that already exists in the scene.
        var books = new Bitmap(112,192);
        Blit(books,Art("5:Roof_2"),0,0);
        Blit(books,Art("5:Middle_Floor_3"),0,80);
        Blit(books,Art("5:Ground_Floor_Shop_1"),0,144);
        Blit(books,Piece("Library",0,209,46,32),3,155);
        Blit(books,Piece("Library",48,209,20,32),49,155);
        Blit(books,Art("4:Shop_Tent_3"),7,131);
        return books;
    }

    void Square() {
        Materials();
        Surface(Cream,0,0,w,h);
        Surface(Tan,1,1,w-2,h-2);
        Street(0,50,71,5);
        Street(0,0,51,5,true);
        Surface(Cream,5,0,6,50);
        Surface(Cream,6,11,62,7);
        Surface(Cream,7,36,61,5);
        Surface(Cream,33,12,6,38);
        Surface(Cream,59,12,8,37);
        // Join the two streets without a strip of pavement across the bend.
        Surface(Road,0,50,6,5);
        Fill(ground,"#ebdcc9ba",P(2.5)-1,P(50.5),2,16);
        Fill(ground,"#ebdcc9ba",P(3.5),P(52.5)-1,16,2);
        Fill(ground,"#e8c98485",0,P(55)-2,P(6),2);
        foreach (int x in new[]{11,35,50}) Surface("Crossing",x,50,2,5);
        FountainCourt();

        folder="Linden gardens";
        Patch(11,0,60,10); Patch(11,14,9,10); Patch(52,13,9,11);
        Patch(62,17,9,20); Patch(11,26,8,8);
        Patch(41,32,18,14); Patch(10,40,20,8); Patch(60,40,11,8);
        Patch(6,55,65,3); Patch(28,30,4,5); Patch(43,29,6,3);
        Edge(11.25,71,4); Edge(6,72,57);
        Grove(66,6,5,32,24); Grove(12.25,0,5.75,11,11);
        Grove(31,2,7,10,9); Grove(11,40,6,8,9);
        Grove(61,41,9,5,12); Grove(11,27,6,6,6,1);
        Tree(29.4,33,1); Tree(46.4,31.7,1);
        Edge(42,59,35,1);
        folder="Shops";
        var bakery = new Bitmap(112,192);
        Blit(bakery,Art("5:Roof_6"),0,0);
        Blit(bakery,Art("5:Middle_Floor_6"),0,80);
        Blit(bakery,Art("5:Ground_Floor_Bakery_5"),0,112);
        images["Morning Oven"]=bakery;
        Building("Morning Oven",24,12.75,6.85,5.9,"Rosa's bakery");
        At("BakeryGlass",24,12.75); At("Rosa",25.375,13.625);
        Pair("7:Potted_Plant_1",23.6,35.46,3.68);
        Prop("10:Fruit_Flowers_Cart_4",16.3,34.65,2.38,1.08,padding:10);
        Bench(30.2,35,false); Birds(19.2,36.16);
        images["Paper Moon"]=Bookshop();
        Building("Paper Moon",23.625,35,6.85,5.95,"Ivo's bookshop");
        At("Ivo",25.3125,35.9375); At("WindowMap",22.25,34.8); At("BookSign",23.625,31.5);
        Birds(22.8,14.18); Plants(13.12,19.7,28.3);
        var townHall=Piece("13:School_1",0,0,384,368,208,199);
        images["Civic Hall"]=townHall;
        Building("Civic Hall",46,12.9,12.5,6.4,"Town Hall");
        At("Marta",46.6,13.53); At("HallSign",46,10.2);
        Pair("17:Big_Sunflower_Vase",46,13.2,4.75);
        Pair("3:Street_Lamp_1",46,14.16,6.8);
        Prop("3:Info_Sign_3",42,13.85);
        Building("7:Villa_1",60.8,13.05,8.3,5.6,"Embassy row");
        Plants(13.45,58.4,64.7);
        Bench(60,15.1);
        folder="Post office";
        Building("22:Building_1",51,47,7.85,7,"Oakhaven Express");
        At("OfficeDoor",51,47.3); At("DepotArrival",51,48.55);
        At("Bike",47.77,48.1);
        Prop("22:Red_Mailbox_1_Front",54.6,47.87);
        Prop("22:Big_Blue_Mailbox",45.28,47.58); Lights(48,43.86,56.05);
        Pair("3:Tree_6",51,46.6,8.85,1,.65);
        Prop("22:Truck_Right_Side",62.5,49.12,6.92,1.73,"Postal van");
        Bench(39.6,47); Bench(31.3,47);
        FlowersAlong(39.8,43,43.55); FlowersAlong(56.7,61.8,43.55);

        folder="Fountain plaza";
        images["Fountain"]=Piece("ani:Garden_Fountain_5",128,0,64,80);
        Prop("Fountain",35.5,24.3,3.8,2.4,"Fountain");
        At("Fountain",35.5,24.23); At("Nico",39.15,25.35);
        Bench(29,23.05); Bench(42,23.05);
        Pair("3:Flower_Bush_3",35.5,20.25,6.5,1.96,.6);
        Pair("3:Flower_Bush_3",35.5,26.5,6.5,1.96,.6);
        Lights(19.15,23.8,47.2); Lights(30.25,28.5,42.5);
        Birds(30,18.05); Birds(44.6,26.75); Birds(36.8,43.04);
        Building("3:Kiosk_Coffee_Cup",14.75,23.55,4.78,2.4,"Teo's espresso");
        Building("3:Kiosk_Icecream",56,23.55,5.75,2.75,"Ada's gelato");
        At("Teo",14.75,24.03); At("Ada",56,24.03);
        Plants(23.95,11.8,17.92,52.46,59.64);
        Cafe(16.65,26.1); Cafe(55.25,26.7); Cafe(58.75,28.28);
        Bench(51.5,31.29); Prop("10:Public_Phone_1",61.54,34,1.69,1);
        Pair("3:Tree_14",35.5,16.9,14.4,1,.6);
        Pair("3:Tree_11",35.5,29.3,16.6,1,.6);
        folder="Canal road";
        At("DocksRoad",8,1.12); At("FromDocks",8,3.5);
        Lights(5,5.75,9.25); Plants(7.5,5.75,9.25);
        Prop("11:Sign_5",6.75,2.3);
        FlowersAlong(13.45,18.45,11.9);
        Lights(37,6.4,32.8,63.83); Lights(13.25,6.12,30,35.9);
        Tree(6.1,19,1); Tree(6.1,24.3,1); Tree(6,29.65,1);
        Lights(47.8,6.5,24.4); Bench(21.3,48.25);
        FlowerMarket(); End();
    }
    void FlowerMarket() {
        folder="Market lane";
        Prop("17:Pergola_Example",23.5,44.38,3.5,1.17);
        Prop("11:Benched_Table_2",19.6,43.64,1.56,1.38);
        Prop("17:Flowers_Bench_Horizontal",27.5,43.71,2.8,.72);
        FlowersAlong(14.75,21,46.3);
        Tree(30.5,44.8,1); Tree(39.8,41.9,1);
        Prop("17:Bush_Potted_9",33,43);
        Pair("7:Potted_Flowers_5",35.65,48.65,2.34);
        Prop("3:Info_Sign_3",38.02,38.85);
    }
    partial void Canal();
    partial void Quarter();
    partial void Hill();
}
