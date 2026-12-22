using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Oakhaven
{
    [Serializable]
    public class TownMapPage
    {
        public string id, title;
        public MinimapDataSO map;
        public Sprite art;
        public TownMapStop[] stops;
    }

    [Serializable]
    public class TownMapStop
    {
        public string id, label, leadsTo;
        public Vector2 position;
        public bool hidden;
        public bool IsExit => !string.IsNullOrEmpty(leadsTo);
    }

    // A leg ends at the local stop or the next exit. Only the canal needs extra turns.
    internal struct TownMapLeg
    {
        public Vector2 waypoint, end;
        public Vector2? farBank;
        public string label;
        public float distance;
        public bool arrived;

        public TownMapLeg(Vector2 from, TownMapStop stop, MinimapDataSO map)
        {
            waypoint = end = stop.position;
            label = stop.label;
            farBank = null;
            distance = Vector2.Distance(from, end);
            arrived = !stop.IsExit && distance < 1.75f;
            if (!map.hasBridge || arrived) return;

            // Work along the authored span so moving or rotating the bridge still works.
            Vector2 span = map.bridgeEast - map.bridgeWest;
            Vector2 axis = span.normalized;
            Vector2 middle = (map.bridgeEast + map.bridgeWest) / 2;
            float bank = Vector2.Dot(from - middle, axis);
            float target = Vector2.Dot(end - middle, axis);
            float offset = Mathf.Abs(Vector2.Dot(from - middle, Vector2.Perpendicular(axis)));
            float half = span.magnitude / 2;
            bool onDeck = Mathf.Abs(bank) < half - 1 && offset <= 2;
            if (Mathf.Abs(target) <= half || (!onDeck && bank * target >= 0)) return;

            Vector2 exit = target < 0 ? map.bridgeWest : map.bridgeEast;
            waypoint = exit;
            if (!onDeck && offset > 1.65f)
            {
                waypoint = target < 0 ? map.bridgeEast : map.bridgeWest;
                farBank = exit;
            }
            label = "Drawbridge";
            distance = Vector2.Distance(from, waypoint) + Vector2.Distance(waypoint, exit) + Vector2.Distance(exit, end);
        }
    }

    internal sealed class TownMapNavigation
    {
        readonly Dictionary<string, TownMapPage> pages;
        readonly Dictionary<TownMapPage, TownMapPage> interiors = new(), exteriors = new();
        readonly Dictionary<string, (TownMapPage page, TownMapStop stop)> stops = new();
        readonly Dictionary<TownMapPage, TownMapStop> exits = new();
        public readonly List<TownMapPage> districts = new();
        public TownMapPage Current { get; private set; }

        public TownMapNavigation(TownMapPage[] definitions)
        {
            pages = definitions.ToDictionary(p => p.id);
            foreach (var page in definitions)
            {
                foreach (var stop in page.stops) stops.Add(stop.id, (page, stop));
                // Every room has one exit. Streets have both a road and a building entrance.
                var doors = page.stops.Where(s => s.IsExit).ToArray();
                if (doors.Length == 1 && pages.TryGetValue(doors[0].leadsTo, out var street))
                {
                    interiors[street] = page;
                    exteriors[page] = street;
                }
                else districts.Add(page);
            }
            SetLocation("Main");
        }

        public TownMapStop Find(string id) =>
            id != null && stops.TryGetValue(id, out var entry) ? entry.stop : null;

        public TownMapPage PageOf(TownMapStop stop) => stops[stop.id].page;

        public TownMapPage Exterior(TownMapPage page) => exteriors.GetValueOrDefault(page, page);
        public TownMapPage Interior(TownMapPage street) => interiors.GetValueOrDefault(street);

        public void SetLocation(string id)
        {
            Current = pages[id];
            // Breadth first from here, remembering the first exit to each reachable page.
            exits.Clear();
            exits.Add(Current, null);
            var queue = new Queue<TownMapPage>();
            queue.Enqueue(Current);
            while (queue.Count > 0)
            {
                var page = queue.Dequeue();
                foreach (var stop in page.stops)
                {
                    if (!stop.IsExit || !pages.TryGetValue(stop.leadsTo, out var next)) continue;
                    if (exits.TryAdd(next, exits[page] ?? stop)) queue.Enqueue(next);
                }
            }
        }

        public TownMapLeg? Route(Vector2 from, TownMapStop pin)
        {
            if (pin == null) return null;
            if (pin.leadsTo == Current.id) return new TownMapLeg { arrived = true };
            if (!exits.TryGetValue(PageOf(pin), out var exit)) return null;
            return new TownMapLeg(from, exit ?? pin, Current.map);
        }
    }
}
