using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewMinimap", menuName = "Minimap/Map Data")]
public class MinimapDataSO : ScriptableObject
{
    [Serializable]
    public struct Path
    {
        public string name;
        public Vector2[] points;
        public Color color;
        public bool dashed;
    }

    [Tooltip("XY world coordinates covered by this schematic map, not camera coordinates.")]
    public Rect worldBounds = new Rect(-10, -8, 20, 16);
    public Path[] paths = Array.Empty<Path>();

    [Header("Oakhaven • generated from the district scene")]
    public Sprite art;
    public Oakhaven.TownMapStop[] stops = Array.Empty<Oakhaven.TownMapStop>();
    public bool hasBridge;
    public Vector2 bridgeWest, bridgeEast;

    // Both map views use this projection. Uniform scaling keeps bearings and shapes correct.
    public Vector2 Project(Vector2 worldPosition, Rect mapRect)
    {
        float scale = Mathf.Min(mapRect.width / Mathf.Max(worldBounds.width, 0.01f),
            mapRect.height / Mathf.Max(worldBounds.height, 0.01f));
        Vector2 clamped = new Vector2(
            Mathf.Clamp(worldPosition.x, worldBounds.xMin, worldBounds.xMax),
            Mathf.Clamp(worldPosition.y, worldBounds.yMin, worldBounds.yMax));
        return mapRect.center + (clamped - worldBounds.center) * scale;
    }

    private void OnValidate()
    {
        worldBounds.width = Mathf.Max(worldBounds.width, 0.01f);
        worldBounds.height = Mathf.Max(worldBounds.height, 0.01f);
    }
}
