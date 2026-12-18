using System.Collections.Generic;
using UnityEngine;

namespace Oakhaven
{
    /// <summary>One editable scene. All world locations come from the child transforms.</summary>
    public sealed class TownZone : MonoBehaviour
    {
        public string id, title;
        public bool interior;
        public Rect bounds;
        public MinimapDataSO map;
        public StreetLife scenery;
        [Tooltip("Disabled while the drawbridge is down.")]
        public BoxCollider2D raisedBridge;
        public Transform[] furnishings;
        public BoxCollider2D[] boardwalks;

        readonly Dictionary<string,TownPoint> index = new();
        TownPoint[] points;
        public TownPoint[] Points => Application.isPlaying && points != null
            ? points : GetComponentsInChildren<TownPoint>(true);

        void Awake()
        {
            points = GetComponentsInChildren<TownPoint>(true);
            foreach (var point in points) index.Add(point.id, point);
        }

        public TownPoint Find(string key) => key != null && index.TryGetValue(key, out var p) ? p : null;

        public void Register(TownPoint point)
        {
            if (!point || index.ContainsKey(point.id)) return;
            index.Add(point.id, point);
            System.Array.Resize(ref points, points.Length + 1);
            points[^1] = point;
        }

        public void SetProp(string key, bool visible)
        {
            foreach (Transform prop in furnishings)
                if (prop && prop.name == key && prop.gameObject.activeSelf != visible)
                    prop.gameObject.SetActive(visible);
        }

        public bool IsWood(Vector2 position)
        {
            if (interior) return true;
            foreach (var area in boardwalks)
                if (area && area.OverlapPoint(position)) return true;
            return false;
        }

        public System.Predicate<TownPoint> Available;

        public TownPoint Nearest(Vector2 feet, Vector2 facing)
        {
            float best = float.MaxValue;
            TownPoint result = null;
            foreach (var p in points)
            {
                if (!p.interactable || !p.isActiveAndEnabled) continue;
                var delta = p.Position - feet;
                float distance = delta.magnitude;
                if (distance > p.radius) continue;
                if (Available != null && !Available(p)) continue;
                float score = distance - .24f * Vector2.Dot(facing, delta.normalized);
                if (score >= best) continue;
                result = p;
                best = score;
            }
            return result;
        }

#if UNITY_EDITOR
        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(.22f, .76f, .86f, .8f);
            Gizmos.DrawWireCube(bounds.center, bounds.size);
        }
#endif
    }
}
