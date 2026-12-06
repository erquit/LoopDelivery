using UnityEngine;

// A Canvas graphic, not a second camera or a dependency on the sandbox's town generator.
// Only draws; input, selection and pinning belong to MinimapController.
[RequireComponent(typeof(CanvasRenderer))]
public class MinimapView : UnityEngine.UI.MaskableGraphic
{
    [SerializeField] private MinimapController controller;
    [SerializeField] private UnityEngine.UI.Image mapArtwork;
    [SerializeField, Min(1)] private float markerSize = 5f;
    [SerializeField, Min(1)] private float pathThickness = 2f;
    [SerializeField] private Color pinColor = new Color32(170, 68, 51, 255);
    [SerializeField] private Color inkColor = new Color32(56, 69, 57, 255);
    [SerializeField] private Color paperColor = new Color32(249, 239, 214, 255);
    [SerializeField] private Color gridColor = new Color32(145, 128, 93, 30);
    [SerializeField] private Color roadEdgeColor = new Color32(163, 145, 109, 255);
    [SerializeField, Min(0.1f)] private float gridSpacing = 2f;

    private Rect GetMapArea()
    {
        Rect area = GetPixelAdjustedRect();
        // Keep the entire marker inside the rectangle, even at the world bounds.
        area.min += Vector2.one * markerSize * 1.4f;
        area.max -= Vector2.one * markerSize * 1.4f;
        return area;
    }

    public bool TryGetLandmarkAtScreenPoint(Vector2 screenPoint, Camera uiCamera, out MinimapLandmark hitLandmark, float hitRadius = 18f)
    {
        hitLandmark = null;
        if (controller == null || controller.Data == null) return false;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, uiCamera, out Vector2 localPoint))
            return false;

        Rect area = GetMapArea();
        if (!GetPixelAdjustedRect().Contains(localPoint))
            return false;

        float bestDistSq = Mathf.Pow(Mathf.Max(hitRadius, markerSize * 2.5f), 2f);
        foreach (MinimapLandmark landmark in controller.Landmarks)
        {
            if (!controller.IsVisible(landmark)) continue;
            Vector2 projected = controller.Data.Project(landmark.transform.position, area);
            float distSq = (projected - localPoint).sqrMagnitude;
            if (distSq <= bestDistSq)
            {
                bestDistSq = distSq;
                hitLandmark = landmark;
            }
        }

        return hitLandmark != null;
    }

    protected override void OnPopulateMesh(UnityEngine.UI.VertexHelper mesh)
    {
        mesh.Clear();
        if (controller == null || controller.Data == null) return;
        Rect area = GetMapArea();
        MinimapDataSO data = controller.Data;
        if (mapArtwork == null || !mapArtwork.isActiveAndEnabled || mapArtwork.sprite == null)
            DrawSchematic(mesh, data, area);

        foreach (MinimapLandmark landmark in controller.Landmarks)
        {
            if (!controller.IsVisible(landmark)) continue;
            bool pinned = landmark == controller.PinnedLandmark;
            bool selected = controller.IsExpanded && landmark == controller.SelectedLandmark;
            Vector2 point = data.Project(landmark.transform.position, area);
            if (selected && !pinned)
                DrawDiamond(mesh, point, markerSize * 1.45f, inkColor);
            DrawHouse(mesh, point, landmark.markerColor);
            if (pinned)
            {
                DrawDiamond(mesh, point, markerSize * 1.3f, pinColor);
                DrawHouse(mesh, point, paperColor);
            }
        }
        if (controller.Player != null)
        {
            Vector2 point = data.Project(controller.Player.position, area);
            DrawDiamond(mesh, point, markerSize, inkColor);
            DrawDiamond(mesh, point, markerSize * .65f, paperColor);
        }
    }

    private void DrawSchematic(UnityEngine.UI.VertexHelper mesh, MinimapDataSO data, Rect area)
    {
        DrawGrid(mesh, data, area);
        if (data.paths != null)
        {
            // Outline all roads first, then all centers, so intersections join cleanly.
            for (int pass = 0; pass < 2; pass++)
            {
                foreach (MinimapDataSO.Path path in data.paths)
                {
                    if (path.points == null) continue;
                    for (int i = 1; i < path.points.Length; i++)
                        DrawPath(mesh, data.Project(path.points[i - 1], area),
                            data.Project(path.points[i], area), pass == 0 ? roadEdgeColor : path.color,
                            path.dashed, pathThickness + (pass == 0 ? 2f : 0f));
                }
            }
        }
    }

    private void DrawGrid(UnityEngine.UI.VertexHelper mesh, MinimapDataSO data, Rect area)
    {
        Rect bounds = data.worldBounds;
        // Cap decorative line counts for very large maps or an accidentally tiny spacing.
        float spacing = Mathf.Max(gridSpacing, Mathf.Max(bounds.width, bounds.height) / 80f);
        for (float x = bounds.xMin; x <= bounds.xMax; x += spacing)
            DrawLine(mesh, data.Project(new Vector2(x, bounds.yMin), area),
                data.Project(new Vector2(x, bounds.yMax), area), gridColor, .7f);
        for (float y = bounds.yMin; y <= bounds.yMax; y += spacing)
            DrawLine(mesh, data.Project(new Vector2(bounds.xMin, y), area),
                data.Project(new Vector2(bounds.xMax, y), area), gridColor, .7f);
    }

    private void DrawPath(UnityEngine.UI.VertexHelper mesh, Vector2 start, Vector2 end, Color tint, bool dashed, float width)
    {
        if (!dashed)
        {
            DrawLine(mesh, start, end, tint, width);
            return;
        }
        float length = Vector2.Distance(start, end);
        Vector2 direction = (end - start).normalized;
        for (float distance = 0; distance < length; distance += 8f)
            DrawLine(mesh, start + direction * distance,
                start + direction * Mathf.Min(distance + 4f, length), tint, width);
    }

    private static void DrawLine(UnityEngine.UI.VertexHelper mesh, Vector2 start, Vector2 end, Color tint, float width)
    {
        Vector2 normal = Vector2.Perpendicular((end - start).normalized) * width / 2f;
        Quad(mesh, start - normal, start + normal, end + normal, end - normal, tint);
    }

    private void DrawHouse(UnityEngine.UI.VertexHelper mesh, Vector2 point, Color tint)
    {
        float size = markerSize;
        DrawMarker(mesh, point, size + 2f, inkColor);
        DrawMarker(mesh, point, size, tint);
        Triangle(mesh, point + new Vector2(-size * .7f, size * .25f),
            point + new Vector2(0, size), point + new Vector2(size * .7f, size * .25f), inkColor);
        DrawMarker(mesh, point + Vector2.down * size * .15f, size * .3f, paperColor);
    }

    private static void DrawDiamond(UnityEngine.UI.VertexHelper mesh, Vector2 center, float radius, Color tint)
    {
        Quad(mesh, center + Vector2.down * radius, center + Vector2.left * radius,
            center + Vector2.up * radius, center + Vector2.right * radius, tint);
    }

    private static void Triangle(UnityEngine.UI.VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Color tint)
    {
        int index = mesh.currentVertCount;
        mesh.AddVert(a, tint, Vector2.zero);
        mesh.AddVert(b, tint, Vector2.zero);
        mesh.AddVert(c, tint, Vector2.zero);
        mesh.AddTriangle(index, index + 1, index + 2);
    }

    private static void DrawMarker(UnityEngine.UI.VertexHelper mesh, Vector2 center, float size, Color tint)
    {
        Vector2 half = Vector2.one * size / 2f;
        Quad(mesh, center - half, center + new Vector2(-half.x, half.y),
            center + half, center + new Vector2(half.x, -half.y), tint);
    }

    private static void Quad(UnityEngine.UI.VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color tint)
    {
        int index = mesh.currentVertCount;
        mesh.AddVert(a, tint, Vector2.zero);
        mesh.AddVert(b, tint, Vector2.zero);
        mesh.AddVert(c, tint, Vector2.zero);
        mesh.AddVert(d, tint, Vector2.zero);
        mesh.AddTriangle(index, index + 1, index + 2);
        mesh.AddTriangle(index, index + 2, index + 3);
    }
}
