using System;
using System.Collections.Generic;
using UnityEngine;

namespace Oakhaven
{
    [Serializable]
    public class TownMapPage
    {
        public string id;
        public string title;
        public MinimapDataSO map;
        public Sprite art;
        public TownMapStop[] stops;
    }

    [Serializable]
    public class TownMapStop
    {
        public string id;
        public string label;
        public string leadsTo;
        public Vector2 position;
        public bool hidden;
    }

    internal readonly struct TownMapDestination
    {
        public readonly TownMapPage Page;
        public readonly TownMapStop Stop;

        public TownMapDestination(TownMapPage page, TownMapStop stop)
        {
            Page = page;
            Stop = stop;
        }
    }

    internal readonly struct TownMapLeg
    {
        public readonly Vector2 Waypoint;
        public readonly Vector2 LocalDestination;
        public readonly Vector2? CrossingEnd;
        public readonly string Name;
        public readonly float Distance;
        public readonly bool Arrived;

        public TownMapLeg(Vector2 waypoint, Vector2 localDestination, string name, float distance, bool arrived,
            Vector2? crossingEnd = null)
        {
            Waypoint = waypoint;
            LocalDestination = localDestination;
            CrossingEnd = crossingEnd;
            Name = name;
            Distance = distance;
            Arrived = arrived;
        }
    }

    internal sealed class TownMapNavigation
    {
        private const string Docks = "CanalDocks";
        private static readonly string[] ExteriorIds = { "Main", Docks, "OldTown", "ClockTowerHill" };
        private static readonly string[] InteriorIds =
        {
            "PostOfficeInterior", "GinoHouseInterior", "MeridianAtelierInterior", "ClockTowerWorkshop"
        };
        private static readonly TownMapStop[] NoStops = Array.Empty<TownMapStop>();

        private readonly Dictionary<string, TownMapPage> pages = new(StringComparer.Ordinal);
        private readonly Dictionary<string, TownMapDestination> stops = new(StringComparer.Ordinal);
        private readonly Dictionary<(string source, string destination), TownMapStop> nextExits = new();
        private readonly Dictionary<string, bool> stopVisibility = new(StringComparer.Ordinal);
        public readonly List<TownMapPage> Districts = new();

        public TownMapNavigation(TownMapPage[] definitions)
        {
            if (definitions == null) return;
            foreach (TownMapPage page in definitions)
            {
                if (page == null || string.IsNullOrEmpty(page.id) || !pages.TryAdd(page.id, page)) continue;
                foreach (TownMapStop stop in page.stops ?? NoStops)
                    if (stop != null && !string.IsNullOrEmpty(stop.id))
                        stops.TryAdd(stop.id, new TownMapDestination(page, stop));
            }

            foreach (string id in ExteriorIds)
                if (pages.TryGetValue(id, out TownMapPage page))
                    Districts.Add(page);
            foreach (TownMapPage page in pages.Values)
                if (Array.IndexOf(ExteriorIds, page.id) < 0 && GetExterior(page) == page)
                    Districts.Add(page);
            foreach (TownMapPage page in pages.Values)
                BuildConnections(page);
        }

        public TownMapPage FindPage(string id) =>
            id != null && pages.TryGetValue(id, out TownMapPage page) ? page : null;

        public TownMapPage GetExterior(TownMapPage page)
        {
            if (page == null) return null;
            int interiorIndex = Array.IndexOf(InteriorIds, page.id);
            return interiorIndex >= 0 ? FindPage(ExteriorIds[interiorIndex]) ?? page : page;
        }

        public TownMapPage GetInterior(TownMapPage page)
        {
            if (page == null) return null;
            int exteriorIndex = Array.IndexOf(ExteriorIds, GetExterior(page).id);
            return exteriorIndex >= 0 ? FindPage(InteriorIds[exteriorIndex]) : null;
        }

        public void SetVisible(string id, bool visible)
        {
            if (!string.IsNullOrEmpty(id)) stopVisibility[id] = visible;
        }

        public bool IsVisible(TownMapStop stop) =>
            stop != null && !string.IsNullOrEmpty(stop.id) &&
            (stopVisibility.TryGetValue(stop.id, out bool shown) ? shown : !stop.hidden);

        public bool TryFindDestination(string id, out TownMapDestination destination)
        {
            destination = default;
            return id != null && stops.TryGetValue(id, out destination) && IsVisible(destination.Stop);
        }

        public TownMapStop FirstExit(TownMapPage source, TownMapPage destination)
        {
            if (source == null || destination == null) return null;
            return nextExits.TryGetValue((source.id, destination.id), out TownMapStop exit) ? exit : null;
        }

        public bool TryGetLeg(TownMapPage current, string pin, Vector2 courier, out TownMapLeg leg)
        {
            leg = default;
            if (current == null || !TryFindDestination(pin, out TownMapDestination destination)) return false;
            if (destination.Stop.leadsTo == current.id)
            {
                leg = new TownMapLeg(courier, courier, destination.Stop.label, 0f, true);
                return true;
            }

            TownMapStop next = destination.Page == current ? destination.Stop : FirstExit(current, destination.Page);
            if (next == null) return false;
            Vector2 waypoint = next.position;
            string name = next.label;
            float distance = Vector2.Distance(courier, waypoint);
            Vector2? crossingEnd = null;
            // Project onto the authored crossing, including a bridge moved or rotated by a designer.
            if (current.map.hasBridge)
            {
                var west = current.map.bridgeWest;
                var east = current.map.bridgeEast;
                var middle = (east + west) * .5f;
                var along = (east - west).normalized;
                float span = Vector2.Distance(west, east) * .5f;
                float bank = Vector2.Dot(courier - middle, along);
                float target = Vector2.Dot(waypoint - middle, along);
                float lateral = Mathf.Abs(Vector2.Dot(courier - middle, Vector2.Perpendicular(along)));
                bool onDeck = Mathf.Abs(bank) < span - 1f && lateral <= 2f;
                if ((bank * target < 0 || onDeck) && Mathf.Abs(target) > span)
                {
                    Vector2 farBank = target < 0f ? west : east;
                    Vector2 nearBank = target < 0f ? east : west;
                    bool needsApproach = !onDeck && lateral > 1.65f;
                    Vector2 bridgeTurn = needsApproach ? nearBank : farBank;
                    distance = Vector2.Distance(courier, bridgeTurn) +
                               Vector2.Distance(bridgeTurn, farBank) + Vector2.Distance(farBank, waypoint);
                    if (needsApproach) crossingEnd = farBank;
                    waypoint = bridgeTurn;
                    name = "Drawbridge";
                }
            }

            bool arrived = destination.Page == current && string.IsNullOrEmpty(next.leadsTo) && distance < 1.75f;
            leg = new TownMapLeg(waypoint, next.position, name, distance, arrived, crossingEnd);
            return true;
        }

        private void BuildConnections(TownMapPage source)
        {
            var remaining = new Queue<TownMapPage>();
            var firstExits = new Dictionary<string, TownMapStop>(StringComparer.Ordinal)
            {
                [source.id] = null
            };
            remaining.Enqueue(source);
            while (remaining.Count > 0)
            {
                TownMapPage page = remaining.Dequeue();
                foreach (TownMapStop stop in page.stops ?? NoStops)
                {
                    TownMapPage neighbor = FindPage(stop?.leadsTo);
                    if (neighbor == null || firstExits.ContainsKey(neighbor.id)) continue;
                    TownMapStop first = firstExits[page.id] ?? stop;
                    firstExits.Add(neighbor.id, first);
                    nextExits.Add((source.id, neighbor.id), first);
                    remaining.Enqueue(neighbor);
                }
            }
        }
    }
}
