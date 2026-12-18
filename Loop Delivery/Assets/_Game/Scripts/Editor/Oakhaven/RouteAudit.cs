using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using static Oakhaven.EditorTools.TownBuilder;

namespace Oakhaven.EditorTools
{
    /// <summary>Repeatable, editor-only route and map verification. No playthrough state is edited.</summary>
    public static class RouteAudit
    {
        public const string Evidence = "Screenshots/Verification/";
        static TownZone Active() => SceneManager.GetActiveScene().GetRootGameObjects()
            .Select(g => g.GetComponent<TownZone>()).Single(z => z);
        static void Load(string id) => EditorSceneManager.OpenScene(Scenes + id + ".unity");
        static bool Entry(TownPoint p) => p.id.EndsWith("Arrival", StringComparison.Ordinal) ||
            p.id.StartsWith("From", StringComparison.Ordinal) || p.id is "BridgeWest" or "BridgeEast";

        [MenuItem("Tools/Loop Delivery/Check all routes")]
        static void ValidateMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Debug.Log(Inspect(false));
        }

        public static string Inspect(bool refresh = false)
        {
            CheckClean();
            var setup = EditorSceneManager.GetSceneManagerSetup();
            var report = new List<string>();
            var errors = new List<string>();
            var arrivals = new HashSet<string>();
            var exits = new List<(string point, string target)>();
            var stopIds = new HashSet<string>();
            try
            {
                var player = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Player.prefab");
                var collider = player.GetComponent<CapsuleCollider2D>();
                Vector2 scale = player.transform.lossyScale;
                foreach (string id in Ids)
                {
                    Load(id);
                    TownZone zone = Active();
                    var points = zone.Points;
                    if (points.GroupBy(p => p.id).Any(g => g.Count() != 1)) errors.Add(id + " duplicate ID");
                    if (refresh) MapBaker.Bake(zone);
                    if (zone.bounds != zone.map.worldBounds || !zone.map.art ||
                        zone.map.art.rect.size != zone.bounds.size * 16) errors.Add(id + " bounds differ from artwork");
                    if (!zone.interior && !zone.GetComponentInChildren<Tilemap>()) errors.Add(id + " tilemap missing");
                    var grid = new WalkGrid(zone, collider.size*scale, collider.offset*scale);
                    var entry = points.First(Entry);
                    grid.Explore(entry.Position);
                    foreach (var point in points)
                    {
                        string name = id + "/" + point.id;
                        arrivals.Add(name);
                        if (Entry(point) && !grid.Clear(point.Position)) errors.Add(name + " obstructed");
                        if ((Entry(point) || point.interactable) && grid.Path(point).Length == 0)
                            errors.Add(name + " unreachable");
                        if (point.IsExit) exits.Add((name,point.leadsTo + "/" + point.arrival));
                        if (!point.showOnMap) continue;
                        if (!stopIds.Add(point.id)) errors.Add(name + " duplicate map key");
                        TownMapStop stop = zone.map.stops.FirstOrDefault(s => s.id == point.id);
                        if (stop == null || stop.position != point.Position || stop.leadsTo != point.leadsTo)
                            errors.Add(name + " needs a map refresh");
                    }
                    var missing = zone.GetComponentsInChildren<Transform>(true)
                        .Where(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) != 0);
                    foreach (var t in missing) errors.Add(id + " missing script at " + t.name);
                    report.Add($"{id}  {zone.bounds.width} x {zone.bounds.height}   {points.Count(Entry)} arrivals   " +
                        $"{points.Count(p => p.interactable)} interactions   {zone.map.stops.Length} map stops");
                }
            }
            finally { EditorSceneManager.RestoreSceneManagerSetup(setup); }
            foreach (var exit in exits)
                if (!arrivals.Contains(exit.target)) errors.Add(exit.point + " missing " + exit.target);
            string summary = $"{Ids.Length} scenes, {exits.Count} exits, {stopIds.Count} map stops, {errors.Count} problems";
            Directory.CreateDirectory(Evidence);
            File.WriteAllLines(Evidence + "Layout.txt", new[] { summary }.Concat(report)
                .Concat(exits.Select(p => p.point + " -> " + p.target)).Concat(errors));
            return summary + string.Concat(errors.Select(e => "\n" + e));
        }

        public static string MoveProof()
        {
            CheckClean();
            var setup = EditorSceneManager.GetSceneManagerSetup();
            Load("Main");
            var zone = Active();
            TownPoint rosa = zone.Points.Single(p => p.id == "Rosa");
            var site = rosa.transform.parent;
            var wall = site.GetComponentInChildren<BoxCollider2D>();
            var sign = zone.Points.Single(p => p.id == "BakeryGlass");
            string file = AssetDatabase.GetAssetPath(zone.map.art);
            var prior = File.ReadAllBytes(file);
            Vector3 start = site.position;
            Vector2 point = rosa.Position, window = sign.Position, footprint = wall.transform.position;
            Vector2 by = new(1f, -.5f);
            string result;
            try
            {
                site.position += (Vector3)by;
                MapBaker.Bake(zone);
                Vector2 marker = zone.map.stops.Single(p => p.id == rosa.id).position;
                if (marker != point + by || sign.Position != window + by ||
                    (Vector2)wall.transform.position != footprint + by || prior.SequenceEqual(File.ReadAllBytes(file)))
                    throw new InvalidOperationException("The bakery, its footprint and its map must travel together.");
                result = $"Bakery move {by} • Rosa, window, collision and map updated";
            }
            finally
            {
                site.position = start;
                MapBaker.Bake(zone);
                EditorSceneManager.RestoreSceneManagerSetup(setup);
            }
            if (!prior.SequenceEqual(File.ReadAllBytes(file)))
                throw new InvalidOperationException("Restoring the bakery changed the map image.");
            result += " • original layout and identical PNG restored";
            File.AppendAllText(Evidence + "Layout.txt", result + Environment.NewLine);
            return result;
        }
    }
}
