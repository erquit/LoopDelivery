using System;
using System.Drawing;

partial class Town {
    // Fountain Square: diagonal trip from the depot in the south-east to the canal
    // road in the north-west. The bakery interrupts the natural route to the docks.
    void Square() {
        Materials();
        Surface(Cream,0,0,w,h);
        Surface(Tan,1,1,w-2,h-2);
        Street(0,50,71,5);
        Street(0,0,51,5,true);
        Surface("Crossing",11,50,2,5); Surface("Crossing",35,50,2,5); Surface("Crossing",50,50,2,5);
        Surface(Cream,5,0,6,50);
        Surface(Cream,6,11,62,7);
        Surface(Cream,7,36,61,5);
        Surface(Cream,33,12,6,38);
        Surface(Cream,59,12,8,37);
        Surface("Crossing",35,50,2,5);
        Oval(Brick,35.5,23,17,10.3); Oval(Cream,35.5,23,16.75,10.04);
        Oval(Tan,35.5,23,14.4,8.35); Oval(Cream,35.5,23,14.1,8.05);
        Oval(Brick,35.5,23,8,5.2); Oval(Tan,35.5,23,7.77,4.95);
        Oval(Cream,35.5,23,5.75,3.8);

        folder="Linden gardens";
        Patch(11,0,60,10); Patch(11,14,9,10); Patch(52,13,9,11);
        Patch(62,17,9,20); Patch(11,26,8,8);
        Patch(41,32,18,14); Patch(10,40,20,8); Patch(60,40,11,8);
        Patch(6,55,65,3); Patch(28,30,4,5); Patch(43,29,6,3);
        Edge(10,70,4); Edge(6,72,57);
        Grove(66,6,5,32,24); Grove(11,0,7,11,11);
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
        Building("Morning Oven",23.6,35,6.85,5.9,"Rosa's bakery");
        At("BakeryGlass",23.6,35); At("Rosa",25,35.85);
        Pair("7:Potted_Plant_1",23.6,35.46,3.68);
        Prop("10:Fruit_Flowers_Cart_4",16.3,34.65,2.38,1.08);
        Bench(30.2,35,false); Birds(19.2,36.16);
        var books = new Bitmap(112,192);
        Blit(books,Art("5:Roof_3"),0,0);
        Blit(books,KitLayer("square","Bookshop",447,-29,112,119),0,80);
        images["Paper Moon"]=books;
        Building("Paper Moon",24,12,6.85,5.95,"Ivo's bookshop");
        At("Ivo",25.7,12.95); At("WindowMap",22.6,11.8); At("BookSign",24,8.5);
        Birds(22,13.43); Plants(12.37,19.7,28.3);
        var townHall=Piece("13:School_1",0,0,384,368,208,199);
        images["Civic Hall"]=townHall;
        Building("Civic Hall",46,12.9,12.5,6.4,"Town Hall");
        At("Marta",46.6,13.53); At("HallSign",46,10.2);
        Pair("17:Big_Sunflower_Vase",46,13.2,4.75);
        Pair("3:Street_Lamp_1",46,14.16,6.8);
        Prop("3:Info_Sign_3",42,13.85);
        Building("7:Villa_1",60.8,13.05,8.3,5.6,"Embassy row");
        Plants(13.45,56.9,64.7);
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
        Bench(28.43,23.05); Bench(42.57,23.05);
        Pair("3:Flower_Bush_3",35.5,20.05,6.45,1.96,.6);
        Pair("3:Flower_Bush_3",35.5,26.42,6.45,1.96,.6);
        Lights(19.15,23.8,47.2); Lights(28.6,23.8,47.2);
        Birds(30,18.05); Birds(42.8,26.75); Birds(38.1,43.04);
        Building("3:Kiosk_Coffee_Cup",14.75,23.55,4.78,2.4,"Teo's espresso");
        Building("3:Kiosk_Icecream",56,23.55,5.75,2.75,"Ada's gelato");
        At("Teo",14.75,24.03); At("Ada",56,24.03);
        Plants(23.95,11.8,17.92,52.46,59.64);
        Cafe(18.22,26.85); Cafe(52.4,26.96); Cafe(56.48,28.28);
        Bench(51.5,31.29); Prop("10:Public_Phone_1",61.54,34,1.69,1);
        Pair("3:Tree_14",35.5,16.9,14.4,1,.6);
        Pair("3:Tree_11",35.5,29.3,14.45,1,.6);
        folder="Canal road";
        At("DocksRoad",8,1.12); At("FromDocks",8,3.5);
        Lights(5,5.95,10.43); Plants(7.5,5.94,10.72);
        Prop("3:Info_Sign_6",10.35,3.55);
        FlowersAlong(13.45,18.45,11.9);
        Lights(37,6.4,32.8,63.83); Lights(12.5,6.12,30,35.9);
        Tree(6.1,19,1); Tree(6.1,24.3,1); Tree(6,29.65,1);
        Lights(47.8,6.5,24.4); Bench(21.3,47.5);
        FlowerMarket(); End();
    }
    void FlowerMarket() {
        folder="Market lane";
        Prop("17:Pergola_Example",23.5,44.38,3.5,1.17);
        Prop("11:Benched_Table_2",19.6,43.64,1.56,1.38);
        Prop("17:Flowers_Bench_Horizontal",27.5,43.71,2.8,.72);
        FlowersAlong(12,18.3,46.6);
        Tree(30.5,44.8,1); Tree(39.8,41.9,1);
        Prop("17:Bush_Potted_9",33,43);
        Pair("7:Potted_Flowers_5",35.65,48.65,2.34);
        Prop("3:Info_Sign_6",38.02,38.85);
    }
    partial void Canal();
    partial void Quarter();
    partial void Hill();
}
