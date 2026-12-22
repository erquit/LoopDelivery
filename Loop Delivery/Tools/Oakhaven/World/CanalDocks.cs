using System;
using System.Drawing;

partial class Town {
    void Pier(int x,int y,int width,int height) {
        Surface("11:Pier_11",x,y,width,height);
        Boardwalk(x,y,width,height);
        Surface("11:Pier_14",x,y+height-1,width,1);
        for(int i=0;i<width;i+=2) {
            Put("11:Pier_Pole_2",x+i+.5,y+height+.27,"Bollard",0,false,-.32);
            Fill(detail,"#261d4744",P(x+i),P(y+height),16,6);
        }
    }
    void Cargo(double x,double y) {
        string cargo=Pick("11:Pier_Crates_4","11:Pier_Crates_5","11:Pier_Barrel_3","11:Fish_Crate_3");
        Prop(cargo,x,y,1.56,1.1,padding:cargo=="11:Pier_Barrel_3"?8:0);
        Prop(Pick("11:Pier_Crates_1","11:Pier_Crates_2","11:Rope_1"),x+1.35,y+.18,.79,.53);
    }
    partial void Canal() {
        Materials();
        Surface(Cream,0,0,w,h);
        Surface(Slate,42,0,28,56);
        Street(0,25,70,6);
        // Keep the central lane continuous from the west bank through to the freight road.
        Surface(Tan,5,32,6,24);
        Surface(Tan,5,18,17,5);
        Surface(Tan,16,19,6,6);
        Patch(0,0,25,17); Patch(0,32,5,24);
        Patch(12,34,11,8); Patch(13,49,12,7);
        Patch(42,0,28,5); Patch(59,50,11,6);
        folder="Canal";
        string[] water={"1:Props_Water_10","1:Props_Water_10","1:Props_Water_2","1:Props_Water_3","1:Props_Water_4","1:Props_Water_5"};
        for(int row=0;row<56;row++) for(int col=28;col<42;col++)
            Blit(ground,Art(water[dice.Next(water.Length)]),col*16,row*16);
        Fill(ground,"#10567958",P(28),0,27,P(56));
        Fill(ground,"#10567948",P(42)-21,0,21,P(56));
        for(int n=0;n<109;n++) {
            int x=dice.Next(458,652), y=dice.Next(4,892);
            Fill(detail,dice.Next(2)==0?"#a4e7e95d":"#15689b5e",x,y,dice.Next(3,14),1);
            if(n%7==0) Fill(detail,"#caf5f476",x+6,y+3,4,1);
        }
        // The fishing pier extends three tiles beyond the bank.
        Solid(28,0,14,25.9); Solid(28,30.1,14,12.9);
        Solid(31,43,11,5); Solid(28,48,14,8);
        Surface("11:Pier_11",26,0,2,25); Surface("11:Pier_11",26,31,2,25);
        Surface("11:Pier_11",42,0,2,25); Surface("11:Pier_11",42,31,2,25);
        Boardwalk(26,0,2,56); Boardwalk(42,0,2,56);
        for(int i=2;i<56;i+=3) if(i<24 || (i>32 && (i<42 || i>48))) {
            Put("11:Pier_Pole_1",27.75,i);
            Put("11:Pier_Pole_2",42.25,i==53?54.75:i);
        }
        Put("10:Boat_2_Left_2",31.4,8.5,"Moored tender",-2);
        Put("10:Boat_1_Right_2",31.1,21.5,"Freighter tender",-2);
        Put("10:Boat_3_Left_1",37.4,39.6,"Fishing boat",-2);
        Put("10:Boat_1_Right_1",33.8,53,"Skiff",-2);
        for(int i=0;i<6;i++) Put("11:Buoy_3",32+i%2*6,2.4+i*9.8,"Red buoy",-1);
        images["Deck"] = KitLayer("quay","Turning bridge",225,171,256,99);
        Put("Deck",35,31.08,"Deck",-1);
        Boardwalk(27,25,16,6); At("Bridge",35,28);
        At("BridgeWest",26.3,28); At("BridgeEast",43.7,28);
        Pair("3:Stop_Barrier_Up_Front",35,26.35,8.45);
        Pair("3:Stop_Barrier_Up_Back",35,31.22,8.45);
        Pair("11:Life_Buoy_1",35,31.72,9.78,padding:6);
        Pair("3:Traffic_Barrier_1",35,24.3,10.05,1.63,.32);
        Pair("3:Street_Lamp_5",35,31.8,11.67,.51,.38);
        At("Barge",35,28);

        folder="Retired postman's quay";
        Edge(0,24,3); Grove(.6,6,6,12,12);
        Grove(18,6,6.6,8,7); Grove(.7,34,3,22,10);
        Grove(14.5,35,6.4,4.6,7,1);
        Edge(13,25,53);
        Building("7:Villa_1",12.5,17.6,8,5.4,"Canal house");
        At("GinoDoor",10.23,17.82); At("GinoArrival",10.23,19.65); At("Thermos",13.5,18.16);
        Plants(17.92,7.51,16.75,19.2); Prop("22:Red_Mailbox_1_Front",15.88,18.35);
        Prop("3:Hanging_Clothes_7",20.32,15.7,3.8,.4);
        Prop("3:Hanging_Clothes_3",23.74,16.74,2.7,.45);
        Prop("11:Benched_Table_2",6.47,20.56,1.76,1);
        Prop("10:Public_Phone_1",3.9,22.94,1.55,.8);
        Bench(12.36,23); Bench(22.54,39.4);
        Birds(15.86,21.94); Plants(22.9,8.65,14.58);
        Lights(24,5.4,16.5,22.64); Lights(33,4.75,12.86,18);
        Lights(48,4.9,12.22,25.25);
        Prop("11:Sign_5",10.35,53.42); Prop("3:Info_Sign_3",24.18,26.36);
        At("SquareRoad",8,54.89); At("FromSquare",8,52.7);
        folder="South pier";
        Pier(14,43,17,5);
        Cargo(15.44,46.45); Cargo(19.2,45.21);
        Prop("11:Fish_Crate_4",24.27,47.3,1.8,.79);
        Prop("11:Life_Buoy_1",27.5,47.58,padding:6); Prop("11:Rope_1",25.5,44.1);
        Prop("11:Fishing_Spot_1",21.93,45,1.66,.86);
        At("Fisherman",30.08,45.56); At("PierSign",13.46,43.3);
        Prop("11:Sign_5",13.46,43.3); Birds(13,49.34);
        folder="Simo's freight yard";
        Edge(42,71,3); Grove(63,49,7,7,6,1);
        images["Crane"] = KitLayer("quay","Crane arm",364,-6,161,151,includeShadows:false);
        images["Hoist"] = KitLayer("quay","Suspended box",383,38,34,90);
        Prop("Crane",42.06,17.49,0,0,"Freight crane");
        Block(44.93,17.49,3,2.84,layers.Count,1);
        Put("Hoist",39.27,16.46,"Hoist",0,false,1.25);
        Prop("3:Danger_Sign_15",43.81,19.5,padding:6);
        Building("8:Building_Skeleton_2",51.7,14,6.8,4.72,"Cargo office");
        Building("3:Junk_Shack_1",61.45,12.18,5.8,3.94,"Shipping depot");
        Put("16:Shutter_Dish_Roof_Prop",62.6,8,footOffset:4.25);
        At("Truck",57,22.47); Block(57,22.47,7.36,1.83);
        At("Simo",51.3,22.96); At("Clipboard",48.84,22.46);
        Cargo(46,22.84); Cargo(56.13,15); Cargo(64.53,22.7);
        for(int i=0;i<5;i++) {
            double x=46.76+i*4.68;
            Prop("3:Container_"+(2+i%3),x,36.85+(i%2),3.7,1.8);
            Prop("3:Container_"+(2+(i+1)%3),x,41.82,3.7,1.9);
            if(i%2==0) Cargo(x,44.34);
        }
        Prop("3:Container_4",66.42,16.46,3.7,1.9);
        Prop("8:Scissor_Lifter_1",60,45.96,2.65,1.72);
        Pier(42,48,17,5); Cargo(44.34,50); Cargo(52.46,52.41); Cargo(56.75,49.47);
        Lights(24.77,50.1,62.6); Lights(32,51.75,60.25,65.35);
        Prop("11:Sign_5",67.85,24.45);
        At("OldRoad",68.8,28); At("FromOld",66.55,28);
        StreetMarkings(); End();
    }
    void StreetMarkings() {
        for(int x=46;x<69;x+=6) {
            Fill(detail,"#f7dc918c",P(x),P(16),2,P(8));
            Fill(detail,"#f7dc918c",P(x),P(24),P(5.1),2);
            Fill(detail,"#f7dc918c",P(x),P(34),2,P(9));
        }
        for(int y=4;y<53;y+=2) {
            if(y>=24 && y<=32) continue;
            Fill(detail,"#ffd589be",P(25.7),P(y),2,P(1.37));
            Fill(detail,"#ffd589be",P(44.3),P(y),2,P(1.37));
        }
        Surface("Crossing",7,25,2,6); Surface("Crossing",57,25,2,6);
    }
}
