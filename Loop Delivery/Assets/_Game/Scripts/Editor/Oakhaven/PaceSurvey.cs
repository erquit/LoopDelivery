using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static Oakhaven.EditorTools.TownBuilder;

namespace Oakhaven.EditorTools
{
    /// <summary>
    /// Recompute travel budgets from the saved collision shapes whenever a site moves.
    /// These are route lengths, not human play times. A timed keyboard run covers execution.
    /// </summary>
    public static class PaceSurvey
    {
        static readonly string[] Paths =
        {
            "Main DepotArrival Rosa",
            "Main DepotArrival DocksRoad",
            "Main DepotArrival Bike DocksRoad",
            "Main DepotArrival Bike Rosa DocksRoad",
            "Main DepotArrival Rosa DocksRoad",
            "Main DepotArrival Rosa Ivo Marta Nico OfficeDoor",
            "Main DepotArrival Nico Ivo Teo Ada Teo Marta Rosa OfficeDoor",
            "CanalDocks FromSquare BridgeEast",
            "CanalDocks FromSquare OldRoad",
            "CanalDocks FromSquare GinoDoor",
            "CanalDocks GinoArrival BridgeEast",
            "CanalDocks GinoArrival Fisherman Simo Clipboard GinoDoor",
            "CanalDocks GinoArrival Simo Clipboard GinoDoor",
            "OldTown FromCanal Gate",
            "OldTown FromCanal Vera Elia Marco MeridianDoor",
            "OldTown MeridianArrival Gate",
            "ClockTowerHill FromGate TowerDoor",
            "PostOfficeInterior Parcel OfficeExit",
            "GinoHouseInterior Arrival Gino GinoExit",
            "MeridianAtelierInterior Arrival Ledger AtelierExit",
            "ClockTowerWorkshop Arrival Console"
        };

        [MenuItem("Tools/Loop Delivery/Measure route times")]
        static void Menu() => Debug.Log(Measure());

        public static string Measure()
        {
            CheckClean();
            var setup = EditorSceneManager.GetSceneManagerSetup();
            var capsule = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Player.prefab").GetComponent<CapsuleCollider2D>();
            var tuning = AssetDatabase.LoadAssetAtPath<TownSettings>(Data + "Route.asset");
            var log = new List<string> { "Route survey • lengths in tiles across static collision, bridge down",
                "Inspector speeds (tiles/sec) and clock (game minutes/sec)",
                $"Walk {tuning.walk:0.00}   Skate {tuning.skate:0.00}   Bike {tuning.cycle:0.00}   Clock {tuning.gameMinutesPerSecond:0.000}" };
            var lengths = new Dictionary<string, float>();
            try
            {
                foreach (var group in Paths.GroupBy(p => p.Split(' ')[0]))
                {
                    var scene = EditorSceneManager.OpenScene(Scenes + group.Key + ".unity");
                    var zone = scene.GetRootGameObjects().Select(r => r.GetComponent<TownZone>()).Single(z => z);
                    var stops = zone.Points.ToDictionary(p => p.id);
                    Vector2 scale = capsule.transform.lossyScale;
                    var grid = new WalkGrid(zone,capsule.size*scale,capsule.offset*scale);
                    foreach (var route in group)
                    {
                        var ids = route.Split(' ');
                        Vector2 pos = stops[ids[1]].Position;
                        if (ids[1] == "Parcel") pos += new Vector2(1.05f,-.78f);
                        float dist = 0;
                        foreach (var target in ids.Skip(2))
                        {
                            grid.Explore(pos);
                            var path = grid.Path(stops[target],true);
                            if (path.Length == 0) throw new InvalidDataException("No approach to " + target);
                            foreach (var p in path) { dist += Vector2.Distance(pos,p); pos = p; }
                        }
                        lengths.Add(route,dist);
                        log.Add($"{dist,6:0.0}   {route}");
                    }
                }
            }
            finally { EditorSceneManager.RestoreSceneManagerSetup(setup); }
            float D(string key) => lengths[key];
            int at(float distance, float speed) => tuning.start + Mathf.FloorToInt(distance / speed * tuning.gameMinutesPerSecond);
            string clock(float distance,float speed) => TownSettings.TimeText(at(distance,speed));
            log.Add("Uninterrupted earliest arrivals • excludes reading, unlocking, turns and route finding");
            foreach ((string mode, float speed) in new[] { ("Walk",tuning.walk), ("Skate",tuning.skate), ("Bike",tuning.cycle) })
            {
                string bike = mode == "Bike" ? "Bike " : "";
                foreach (bool bakery in new[]{ false,true })
                {
                    float hub = D("Main DepotArrival " + bike + (bakery ? "Rosa " : "") + "DocksRoad");
                    float bridge = hub + D("CanalDocks FromSquare BridgeEast");
                    float tower = hub + D("CanalDocks FromSquare OldRoad") + D("OldTown FromCanal Gate") + D("ClockTowerHill FromGate TowerDoor");
                    log.Add($"{mode,-6} {(bakery ? "via Rosa" : "direct  ")}    cross by {clock(bridge,speed)}    tower {clock(tower,speed)}    {tower:0.0} tiles    {tower/speed:0.0} s");
                }
            }
            log.Add("Walk to Rosa " + clock(D("Main DepotArrival Rosa"),tuning.walk));
            Directory.CreateDirectory(RouteAudit.Evidence);
            File.WriteAllLines(RouteAudit.Evidence+"Pacing.txt",log);
            return string.Join("\n",log);
        }
    }
}
