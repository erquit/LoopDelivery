using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Oakhaven.EditorTools
{
    /// <summary>
    /// Checks hand-edited streets against the courier's actual swept footprint at quarter-tile
    /// resolution. Includes diagonal clearance. Used only in editor tests and layout inspection.
    /// </summary>
    public sealed class WalkGrid
    {
        public const int Subdivisions = 4;
        readonly int w, h;
        readonly Vector2 origin;
        readonly List<Rect> solids = new();
        readonly bool[] blocked;
        readonly TownZone zone;
        int[] previous;
        int[] distance;

        public WalkGrid(TownZone zone, Vector2 size, Vector2 offset)
        {
            this.zone = zone;
            origin = zone.bounds.min;
            w = Mathf.CeilToInt(zone.bounds.width * Subdivisions) + 1;
            h = Mathf.CeilToInt(zone.bounds.height * Subdivisions) + 1;
            blocked = new bool[w*h];
            Physics2D.SyncTransforms();
            foreach (var box in zone.GetComponentsInChildren<BoxCollider2D>())
            {
                if (box.isTrigger || !box.enabled) continue;
                var min = (Vector2)box.bounds.min - offset - size * .5f;
                var max = (Vector2)box.bounds.max - offset + size * .5f;
                solids.Add(Rect.MinMaxRect(min.x,min.y,max.x,max.y));
                var lo = Vector2Int.CeilToInt((min - origin) * Subdivisions);
                var hi = Vector2Int.FloorToInt((max - origin) * Subdivisions);
                for (int y = Mathf.Max(0,lo.y); y <= Mathf.Min(h-1,hi.y); y++)
                for (int x = Mathf.Max(0,lo.x); x <= Mathf.Min(w-1,hi.x); x++)
                    blocked[y*w + x] = true;
            }
        }

        public bool Clear(Vector2 feet) => zone.bounds.Contains(feet) && !solids.Any(b => b.Contains(feet));

        Vector2 Position(int index) => origin + new Vector2(index % w, index / w) / Subdivisions;

        public void Explore(Vector2 start)
        {
            previous = Enumerable.Repeat(-1,w*h).ToArray();
            distance = new int[w*h];
            int root = -1;
            float best = 1f;
            foreach (int i in Around(start, 1))
            {
                float d = (Position(i)-start).sqrMagnitude;
                if (blocked[i] || d >= best) continue;
                root = i;
                best = d;
            }
            if (root < 0) throw new InvalidOperationException(zone.id + " has an obstructed entry at " + start);
            var open = new Queue<int>();
            open.Enqueue(root);
            previous[root] = root;
            while (open.Count != 0)
            {
                int i = open.Dequeue();
                int x = i%w, y = i/w;
                for (int a=-1; a<=1; a++)
                for (int b=-1; b<=1; b++)
                {
                    if (x+a<0 || x+a>=w || y+b<0 || y+b>=h) continue;
                    int next = i + a + w*b;
                    if (blocked[next] || previous[next] >= 0 || blocked[i+a] || blocked[i+w*b]) continue;
                    previous[next] = i;
                    distance[next] = distance[i] + (a*b==0 ? 10 : 14);
                    open.Enqueue(next);
                }
            }
        }

        IEnumerable<int> Around(Vector2 position, float range)
        {
            var c = Vector2Int.RoundToInt((position-origin)*Subdivisions);
            int r = Mathf.CeilToInt(range*Subdivisions);
            for (int y=Mathf.Max(0,c.y-r); y<=Mathf.Min(h-1,c.y+r); y++)
            for (int x=Mathf.Max(0,c.x-r); x<=Mathf.Min(w-1,c.x+r); x++)
                yield return y*w+x;
        }

        public Vector2[] Path(TownPoint point, bool close = false)
        {
            int best = -1;
            float score = float.MaxValue;
            var target = point.Position;
            var other = zone.Points.Where(p => p.interactable && p != point && p.isActiveAndEnabled).ToArray();
            float limit = point.interactable ? point.radius - .08f : .45f;
            foreach (int i in Around(target, limit))
            {
                if (previous[i] < 0) continue;
                Vector2 feet = Position(i);
                float delta = Vector2.Distance(feet,target);
                if (delta > limit) continue;
                if (point.interactable && other.Any(p => Vector2.Distance(p.Position,feet) < delta+.11f)) continue;
                float cost = close ? Mathf.Abs(delta - 1.08f) + Mathf.Abs(feet.x - target.x) * .17f +
                    Mathf.Max(0, feet.y - target.y) + distance[i]*.000015f : distance[i];
                if (cost >= score) continue;
                best = i;
                score = cost;
            }
            var path = new List<Vector2>();
            if (best < 0) return path.ToArray();
            path.Add(Position(best));
            while (previous[best] != best)
            {
                best = previous[best];
                path.Add(Position(best));
            }
            path.Reverse();
            return path.ToArray();
        }
    }
}
