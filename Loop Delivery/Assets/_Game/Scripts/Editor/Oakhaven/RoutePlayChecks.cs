using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using static Oakhaven.EditorTools.RouteAudit;
using Object = UnityEngine.Object;

namespace Oakhaven.EditorTools
{
    /// <summary>Play mode probes. The door test approaches each exit and uses the gameplay E binding.</summary>
    public static class RoutePlayChecks
    {
        public static TownSession Game => TownSession.Current;
        public static string Status { get; private set; }
        static readonly List<string> log = new();
        static readonly string[] circuit = { "OfficeDoor", "OfficeExit", "DocksRoad", "GinoDoor", "GinoExit",
            "OldRoad","MeridianDoor","AtelierExit","Gate","TowerDoor","WorkshopExit","HillRoad","OldRoadWest","SquareRoad" };

        public static string Snapshot()
        {
            var g = Game;
            return !g ? "No route" :
                $"{g.Zone.id}, {g.player.transform.position}, target {g.Target?.id}, map {g.map.IsExpanded}, " +
                $"lock {g.map.PinnedId}, travel {g.Travelling}, modal {g.Modal}, frame {Time.frameCount}, " +
                $"screen {Screen.width} x {Screen.height}, scale {Time.timeScale}, {Status}";
        }

        public static WalkGrid Grid()
        {
            var capsule = Game.player.GetComponent<CapsuleCollider2D>();
            Vector2 scale = capsule.transform.lossyScale;
            var grid = new WalkGrid(Game.Zone, capsule.size*scale, capsule.offset*scale);
            grid.Explore(Game.player.transform.position);
            return grid;
        }

        public static string Near(string key)
        {
            var target = Game.Zone.Find(key);
            if (!target) throw new InvalidOperationException("No " + key + " at " + Game.Zone.id);
            var path = Grid().Path(target,true);
            if (path.Length == 0) throw new InvalidOperationException(key + " cannot be reached from " + Game.player.transform.position);
            Game.Relocate(path[^1]);
            return Snapshot();
        }

        public static IEnumerator KeyPress(Key key)
        {
            // CLI calls may begin in the Editor's input pass. Queue from a game
            // frame so that key down and key up land in distinct player updates.
            yield return null;
            var keyboard = Keyboard.current;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return null;
            yield return null;
        }

        public static string TestDoors()
        {
            if (Game.Zone.id != "Main" || Game.Occupied) return Snapshot();
            Status = "Starting";
            log.Clear();
            Directory.CreateDirectory(Evidence);
            Game.StartCoroutine(Circuit());
            return Status;
        }

        static IEnumerator Circuit()
        {
            yield return KeyPress(Key.M);
            if (!Game.map.IsExpanded) { Fail("M did not open map"); yield break; }
            yield return KeyPress(Key.DownArrow);
            yield return KeyPress(Key.Enter);
            string pin = Game.map.PinnedId;
            if (string.IsNullOrEmpty(pin)) { Fail("Enter did not lock a stop"); yield break; }
            yield return KeyPress(Key.M);
            if (Game.map.IsExpanded) { Fail("M did not close map"); yield break; }
            log.Add("M, DownArrow, Enter, M → " + pin);
            foreach (var key in circuit)
            {
                Status = "Approaching " + key;
                Near(key);
                yield return null;
                var p = Game.Target;
                if (!p || p.id != key) { Fail($"Expected {key}, found {p?.id}"); yield break; }
                string title = Game.Zone.id + "/" + key;
                string arrival = p.arrival, destination = p.leadsTo;
                yield return KeyPress(Key.E);
                float start = Time.realtimeSinceStartup;
                while (Game.Travelling && Time.realtimeSinceStartup - start < 18) yield return null;
                yield return null;
                if (Game.Travelling || Game.Zone.id != destination) { Fail("Failed " + title); yield break; }
                float shift = Vector2.Distance(Game.Zone.Find(arrival).Position, Game.player.transform.position);
                bool pinKept = Game.map.PinnedId == pin;
                if (shift > .15f || !pinKept || Object.FindObjectsByType<PlayerController>(FindObjectsSortMode.None).Length != 1
                    || Camera.allCamerasCount != 1 || Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Length != 1)
                { Fail("Bad landing, pin, camera or player at " + destination + " offset " + shift); yield break; }
                log.Add(title + " + E → " + destination + "/" + arrival + "   lock " + pin + "   landing error " + shift.ToString("0.000"));
                File.WriteAllLines(Evidence + "SceneTravel.txt",log);
            }
            Status = $"PASS • {circuit.Length} passages, all eight scenes • lock retained";
            log.Add(Status);
            File.WriteAllLines(Evidence + "SceneTravel.txt",log);
        }

        static void Fail(string reason)
        {
            Status = "FAIL " + reason + " at frame " + Time.frameCount + " focus " + Application.isFocused +
                " keyboard enabled " + Keyboard.current.enabled + " input " + Game.InputReady +
                " expanded " + Game.map.IsExpanded + " paused " + Game.Paused;
            log.Add(Status);
            File.WriteAllLines(Evidence + "SceneTravel.txt",log);
        }

        public static string Photograph()
        {
            if (Game.Zone.id != "Main" || Game.Occupied) return Snapshot();
            Directory.CreateDirectory("Screenshots/Phase2");
            Game.StartCoroutine(Postcards());
            return "Started the Play Mode photo tour";
        }

        static IEnumerator Photo(string title, string near = null, float x = 0, float y = 0)
        {
            Status = "Photographing " + title;
            if (near != null) Game.Relocate(Game.Zone.Find(near).Position + new Vector2(x,y));
            yield return null;
            yield return null;
            yield return new WaitForSecondsRealtime(.32f);
            ScreenCapture.CaptureScreenshot("Screenshots/Phase2/" + title + ".png");
            yield return new WaitForSecondsRealtime(.25f);
        }

        static IEnumerator Visit(string id, string spawn)
        {
            Game.Travel(id, spawn);
            while (Game.Travelling) yield return null;
        }

        static IEnumerator Postcards()
        {
            Game.map.Pin("Rosa");
            yield return Photo("Arrow","DepotArrival",0,-1f);
            Game.OpenMap();
            yield return Photo("Map");
            Game.CloseMap();
            Game.map.Pin(null);
            yield return Photo("FountainSquare","Fountain",-.75f,-2.25f);
            yield return Photo("Bakery","Rosa",2,-1.47f);
            yield return Photo("Keycap-NPC","Rosa",1.25f,-.5f);
            yield return Photo("Keycap-Door","DepotArrival",.45f,0);
            yield return Visit("PostOfficeInterior","Arrival");
            yield return Photo("PostOffice");
            yield return Visit("CanalDocks","FromSquare");
            yield return Photo("CanalDocks","Bridge",-2,0);
            yield return Photo("FreightYard","Simo",1.5f,-2.6f);
            yield return Photo("SouthPier","Fisherman",-3.25f,-.5f);
            yield return Visit("GinoHouseInterior","Arrival");
            yield return Photo("CanalHouse");
            yield return Visit("OldTown","FromCanal");
            yield return Photo("OldTown","MeridianArrival",-3f,-1f);
            yield return Photo("HillGate","FromHill",-.5f,-1f);
            yield return Visit("MeridianAtelierInterior","Arrival");
            yield return Photo("Atelier");
            yield return Visit("ClockTowerHill","FromGate");
            yield return Photo("ClockTowerHill","TowerArrival",-.5f,.5f);
            yield return Visit("ClockTowerWorkshop","Arrival");
            yield return Photo("Workshop");
            yield return Visit("Main","DepotArrival");
            Status = "Photographed 8 scenes, 2 maps, 4 additional landmarks";
        }
    }
}
