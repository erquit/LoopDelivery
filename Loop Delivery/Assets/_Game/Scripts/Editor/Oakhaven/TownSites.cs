using System.Collections.Generic;
using UnityEngine;

namespace Oakhaven.EditorTools
{
    internal sealed partial class ZoneAssembly
    {
        void PlaceSites()
        {
            switch (zone.id)
            {
                case "Main": Square(); break;
                case "CanalDocks": Canal(); break;
                case "OldTown": Quarter(); break;
                case "ClockTowerHill": Hill(); break;
                default: Room(); break;
            }
        }

        // Every named site has a single handle at its threshold. Child art, shadows,
        // NPCs, return mat, doors and footprints follow when the site is moved.
        Transform Site(string title, string artwork, string center, params string[] others)
        {
            var site = Child(Group("Landmarks"), "Site · " + title, points[center].Position);
            sites[title] = site;
            if (artwork != null) named[artwork].SetParent(site, true);
            points[center].transform.SetParent(site, true);
            foreach (string key in others) points[key].transform.SetParent(site, true);
            return site;
        }

        TownPoint Stop(string key, string label, string verb, float radius = 1.65f, bool map = true)
        {
            var point = points[key];
            point.label = label;
            point.verb = verb;
            point.interactable = !string.IsNullOrEmpty(verb);
            point.radius = radius;
            point.showOnMap = map;
            return point;
        }

        void Door(string id, string label, string zoneName, string at, float radius = 1.95f, string verb = null)
        {
            var exit = Stop(id, label, verb ?? ("Enter " + label), radius);
            exit.leadsTo = zoneName;
            exit.arrival = at;
        }

        SpriteRenderer Detail(string art, string point, Vector2 offset, float? foot = null, int bias = 1,
            bool active = true, string id = null)
        {
            var sprite = ArtLibrary.Sprite(art.Contains("/") ? art : "Details/" + art);
            var p = points[point];
            var sr = Render(p.transform, id ?? art, sprite, p.Position + offset, 0);
            Feet(sr, foot ?? p.Position.y, bias);
            props.Add(sr.transform);
            sr.gameObject.SetActive(active);
            return sr;
        }

        void Person(string key, string label = null, string actor = null, bool interactive = true,
            bool map = true, Resident.Facing facing = Resident.Facing.South)
        {
            actor ??= key;
            var point = Stop(key, label ?? actor, interactive ? "Talk to " + actor : null, 1.78f, map);
            var frames = ArtLibrary.Frames("Cast/" + actor);
            int frame = facing == Resident.Facing.Seated ? 48 : (int)facing * 6;
            var sr = Render(point.transform, actor, frames[frame], point.Position, 0);
            Feet(sr, point.Position.y, 3);
            var resident = sr.gameObject.AddComponent<Resident>();
            resident.facing = facing;
            resident.frames = frames;
            var shade = Render(point.transform, "Foot shadow", Shape(false), point.Position, -1300);
            shade.transform.localScale = new Vector3(.9f,.3f,1);
            shade.color = new Color32(47,30,53,79);
        }

        void Square()
        {
            Site("Post office", "Oakhaven Express", "OfficeDoor", "Bike", "DepotArrival");
            Door("OfficeDoor", "Post Office", "PostOfficeInterior", "Arrival");
            Detail("GreenBike","Bike", new Vector2(0,.75f));
            Stop("Bike", "Gino's bicycle", "Check the bicycle lock");
            Site("Bakery", "Rosa's bakery", "BakeryGlass", "Rosa");
            Detail("BakeryGood","BakeryGlass", Vector2.up * 2.5f, active:false);
            Detail("BakeryLate","BakeryGlass", Vector2.up * 2.5f, active:false);
            Person("Rosa","Rosa · Bakery");
            Site("Bookshop","Ivo's bookshop","Ivo","BookSign","WindowMap");
            Detail("SignBook","BookSign",Vector2.zero,points["Ivo"].Position.y + .94f);
            var window = Detail("Icons/Maps","WindowMap",Vector2.up * .55f,
                points["Ivo"].Position.y + .94f, id:"Window map");
            window.transform.localScale = Vector3.one * .72f;
            window.transform.localRotation = Quaternion.Euler(0,0,180);
            Person("Ivo","Ivo · Bookshop");
            Site("Town Hall","Town Hall","Marta","HallSign");
            Detail("SignHall","HallSign",Vector2.zero,points["Marta"].Position.y + .62f);
            Person("Marta","Marta · Town Hall");
            Site("Fountain","Fountain","Fountain","Nico");
            Stop("Fountain", "Fountain", "Sit by the fountain", 1.7f);
            Person("Nico","Nico · Fountain");
            Site("Espresso kiosk","Teo's espresso","Teo");
            Site("Gelato kiosk","Ada's gelato","Ada");
            Person("Teo","Teo · Coffee");
            Person("Ada","Ada · Gelato");
            Site("Docks road",null,"DocksRoad","FromDocks");
            Door("DocksRoad","Canal Docks","CanalDocks","FromSquare",2.65f,"North to Canal Docks");
        }

        void Canal()
        {
            Site("Canal house","Canal house","GinoDoor","GinoArrival","Thermos");
            Door("GinoDoor","Gino's Canal House","GinoHouseInterior","Arrival");
            Detail("Icons/Thermos","Thermos",Vector2.up * .66f, id:"Lunch flask").transform.localScale = Vector3.one * .7f;
            Stop("Thermos", "Lunch flask", "Check the flask", 1.45f, false);
            Site("South pier",null,"Fisherman");
            Person("Fisherman","Fisherman", facing:Resident.Facing.Seated);
            Detail("AnglerSeat","Fisherman", new Vector2(17f/16f,14f/16f), bias:-1);
            Stop("PierSign","South pier","Read the pier notice", 1.8f, false);
            Site("Freight",null,"Truck","Simo","Clipboard");
            Detail("YellowTruck","Truck",Vector2.up * 2.5f);
            Detail("MarkedCrate","Clipboard",Vector2.up);
            Detail("Clipboard","Clipboard",Vector2.up * 1.35f, bias:2);
            Person("Simo","Simo · Freight yard");
            Stop("Clipboard","Dispatch records","Read the clipboard");
            var deck = Site("Drawbridge","Deck","Bridge","Barge","BridgeWest","BridgeEast");
            Stop("Bridge","Drawbridge",null);
            Stop("BridgeWest","Bridge timetable","Read the crossing times",1.3f,false);
            Stop("BridgeEast","Bridge timetable","Read the crossing times",1.3f,false);
            zone.raisedBridge = Child(deck,"Closed crossing",points["Bridge"].Position).gameObject.AddComponent<BoxCollider2D>();
            zone.raisedBridge.size = new Vector2(15.75f,5.5f);
            zone.raisedBridge.enabled = false;
            Site("Square road",null,"SquareRoad","FromSquare");
            Site("Old Town road",null,"OldRoad","FromOld");
            Door("SquareRoad","Fountain Square","Main","FromDocks",2.65f,"South to Fountain Square");
            Door("OldRoad","Old Town","OldTown","FromCanal",2.65f,"East to Old Town");
        }

        void Quarter()
        {
            Site("Atelier","Meridian House","MeridianDoor","MeridianArrival","SunSign","Vera");
            Door("MeridianDoor","Meridian House","MeridianAtelierInterior","Arrival");
            Detail("SignSun","SunSign",Vector2.zero,points["Vera"].Position.y);
            Person("Vera","Vera · Atelier");
            Site("Studio","Marco's studio","Marco");
            Person("Marco","Marco · Studio");
            Site("Garden",null,"Elia","Bloom");
            Person("Elia","Elia · Garden");
            Site("Arch",null,"Gate","FromHill");
            Detail("GateClosed","Gate",Vector2.up * 2f);
            Detail("GateOpen","Gate",Vector2.up * 2f,active:false);
            Door("Gate","Hill gate","ClockTowerHill","FromGate",2.1f,"Inspect the keypad");
            Site("Canal road",null,"OldRoadWest","FromCanal");
            Door("OldRoadWest","Canal Docks","CanalDocks","FromOld",2.65f,"West to Canal Docks");
        }

        void Hill()
        {
            Site("Clock tower","Clock tower","TowerDoor","ClockFace","Arthur","TowerArrival","Notice");
            points["ClockFace"].name = "ClockHands";
            Person("Arthur","Arthur · Clockmaker");
            Detail("Icons/Letter","Notice",Vector2.up * .65f,id:"Visiting hours").transform.localScale = Vector3.one * .68f;
            Stop("Notice","Tower hours","Read the visiting hours",1.4f,false);
            Door("TowerDoor","Clock workshop","ClockTowerWorkshop","Arrival",1.85f,"Enter the workshop");
            Site("South road",null,"HillRoad","FromGate");
            Door("HillRoad","Old Town","OldTown","FromHill",2.65f,"Downhill to Old Town");
        }

        void Room()
        {
            var destinations = new Dictionary<string, (string title,string scene,string spawn)>
            {
                ["Office"] = ("Fountain Square", "Main","DepotArrival"),
                ["Gino"] = ("Canal Docks","CanalDocks","GinoArrival"),
                ["Atelier"] = ("Old Town","OldTown","MeridianArrival"),
                ["Workshop"] = ("Clock Tower Hill","ClockTowerHill","TowerArrival")
            };
            var back = destinations[room];
            Site("Exit","Mat","Exit","Arrival");
            Door("Exit",back.title,back.scene,back.spawn,1.8f,"Leave for " + back.title);
            points["Exit"].id = room + "Exit";
            switch (room)
            {
                case "Office":
                    var counter = Site("Counter","Desk","Counter","Beppe");
                    named["Rolls"].SetParent(counter,true);
                    named["Chair"].SetParent(counter,true);
                    Person("Beppe",interactive:false,map:false);
                    Stop("Counter","Beppe · Counter","Talk to Beppe",2.3f);
                    named["WallOfShame"].SetParent(counter,true);
                    points["WallOfShame"].transform.SetParent(counter,true);
                    Stop("WallOfShame","Wall of Shame","Read the Wall of Shame",1.65f,false).promptHeight = 3.2f;
                    named["Parcel"].SetParent(Site("Parcel shelf","LeftStand","Parcel"),true);
                    named["Board"].SetParent(Site("Lost property","RightStand","Board"),true);
                    Stop("Parcel","Unclaimed parcel","Examine parcel #0000");
                    Stop("Board","Lost property","Check lost property");
                    break;
                case "Gino":
                    Site("Gino",null,"Gino");
                    Person("Gino","Gino · Retired courier");
                    named["Photo"].SetParent(Site("Coffee table","CoffeeTable","Photo"),true);
                    Stop("Photo","Photograph","Look at the photograph");
                    break;
                case "Atelier":
                    named["Ledger"].SetParent(Site("Worktable","Worktable","Ledger","Vera"),true);
                    Person("Vera","Vera · Master repairer");
                    points["Vera"].id = "VeraInside";
                    Stop("Ledger","Dispatch ledger","Examine the ledger",1.8f);
                    break;
                case "Workshop":
                    named["Spring"].SetParent(Site("Movement","Mechanism","Mechanism","Arthur"),true);
                    Person("Arthur","Arthur · The movement");
                    points["Arthur"].id = "ArthurInside";
                    Stop("Mechanism","Clock movement","Inspect the movement");
                    var console = Site("Power console","Console","Console");
                    named["GraphDown"].SetParent(console,true);
                    named["GraphFlat"].SetParent(console,true);
                    Stop("Console","Blue console","Inspect the breaker",1.85f);
                    break;
            }
        }
    }
}
