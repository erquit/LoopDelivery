using UnityEngine;
using UnityEngine.UI;

namespace Oakhaven
{
    internal static class TownMapInk
    {
        public static readonly Color Ink = new Color32(49, 67, 55, 255);
        public static readonly Color Dark = new Color32(29, 45, 37, 255);
        public static readonly Color Paper = new Color32(247, 235, 207, 255);
        public static readonly Color LightPaper = new Color32(255, 246, 220, 255);
        public static readonly Color Edge = new Color32(218, 198, 155, 255);
        public static readonly Color Gold = new Color32(179, 146, 83, 255);
        public static readonly Color DarkGold = new Color32(128, 89, 39, 255);
        public static readonly Color Red = new Color32(156, 50, 39, 255);
        public static readonly Color Shade = new Color32(27, 35, 29, 160);
        public static readonly Color Quiet = new Color32(86, 97, 75, 255);
        public static readonly Color Grid = new Color32(136, 115, 77, 42);
    }

    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class TownMapChart : UnityEngine.UI.MaskableGraphic
    {
        public TownMapPage Page { get; set; }
        public bool Compact { get; set; }
        public bool RouteOnly { get; set; }
        public bool HasRoute { get; set; }
        public Vector2 RouteStart { get; set; }
        public Vector2 Waypoint { get; set; }
        public Vector2? CrossingEnd { get; set; }
        public Vector2 RouteEnd { get; set; }

        private Rect MapArea
        {
            get
            {
                Rect area = rectTransform.rect;
                float margin = Compact ? 7f : 20f;
                area.min += Vector2.one * margin;
                area.max -= Vector2.one * margin;
                return area;
            }
        }

        public Vector2 Project(Vector2 position) => Page?.map == null ? Vector2.zero : Page.map.Project(position, MapArea);

        public Rect PlotBounds
        {
            get
            {
                if (Page?.map == null) return MapArea;
                Rect bounds = Page.map.worldBounds;
                Vector2 min = Project(bounds.min);
                Vector2 max = Project(bounds.max);
                return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
            }
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (Page?.map == null || MapArea.width <= 0f || MapArea.height <= 0f) return;
            if (RouteOnly)
            {
                if (HasRoute)
                {
                    DrawRouteLeg(mesh, RouteStart, Waypoint);
                    Vector2 lastTurn = CrossingEnd ?? Waypoint;
                    if (CrossingEnd.HasValue) DrawRouteLeg(mesh, Waypoint, lastTurn);
                    DrawRouteLeg(mesh, lastTurn, RouteEnd);
                }
                return;
            }

            Rect bounds = PlotBounds;
            if (Page.art == null)
            {
                TownMapMesh.Rect(mesh, bounds, new Color32(239, 222, 181, 255));
                DrawGrid(mesh, Page.map.worldBounds);
                DrawPaths(mesh, Page.map.paths);
            }
            TownMapMesh.Frame(mesh, bounds, Compact ? 1f : 1.5f, TownMapInk.Gold);
        }

        private void DrawGrid(VertexHelper mesh, Rect bounds)
        {
            float interval = Mathf.Max(Compact ? 8f : 5f, Mathf.Max(bounds.width, bounds.height) / 24f);
            float firstX = Mathf.Ceil(bounds.xMin / interval) * interval;
            float firstY = Mathf.Ceil(bounds.yMin / interval) * interval;
            for (float x = firstX; x < bounds.xMax; x += interval)
                TownMapMesh.Line(mesh, Project(new Vector2(x, bounds.yMin)),
                    Project(new Vector2(x, bounds.yMax)), .75f, TownMapInk.Grid);
            for (float y = firstY; y < bounds.yMax; y += interval)
                TownMapMesh.Line(mesh, Project(new Vector2(bounds.xMin, y)),
                    Project(new Vector2(bounds.xMax, y)), .75f, TownMapInk.Grid);
        }

        private void DrawPaths(VertexHelper mesh, MinimapDataSO.Path[] paths)
        {
            if (paths == null) return;
            foreach (MinimapDataSO.Path path in paths)
            {
                if (path.points == null || path.dashed) continue;
                for (int i = 1; i < path.points.Length; i++)
                    TownMapMesh.Line(mesh, Project(path.points[i - 1]), Project(path.points[i]),
                        Compact ? 3f : 8f, TownMapInk.Edge);
            }
            foreach (MinimapDataSO.Path path in paths)
            {
                if (path.points == null) continue;
                Color ink = path.color.a > 0f ? path.color : TownMapInk.Quiet;
                for (int i = 1; i < path.points.Length; i++)
                {
                    Vector2 start = Project(path.points[i - 1]);
                    Vector2 end = Project(path.points[i]);
                    if (path.dashed)
                        TownMapMesh.DashedLine(mesh, start, end, Compact ? 1f : 2f, Compact ? 4f : 8f, ink);
                    else
                        TownMapMesh.Line(mesh, start, end, Compact ? 1.5f : 4.5f, ink);
                }
            }
        }

        private void DrawRouteLeg(VertexHelper mesh, Vector2 start, Vector2 end)
        {
            Vector2 a = Project(start);
            Vector2 b = Project(end);
            float dash = Compact ? 5f : 12f;
            TownMapMesh.DashedLine(mesh, a, b, Compact ? 3.2f : 5f, dash, TownMapInk.LightPaper);
            TownMapMesh.DashedLine(mesh, a, b, Compact ? 1.4f : 2.7f, dash, TownMapInk.Red);
        }
    }

    internal enum TownMapGlyph { Landmark, Exit, Preview, Locked, Courier, Arrow, Rose }

    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class TownMapSymbol : UnityEngine.UI.MaskableGraphic
    {
        private TownMapGlyph glyph;

        public TownMapGlyph Glyph
        {
            get => glyph;
            set
            {
                if (glyph == value) return;
                glyph = value;
                SetVerticesDirty();
            }
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect = rectTransform.rect;
            float r = Mathf.Min(rect.width, rect.height) * .5f;
            if (r <= 0f) return;
            Vector2 center = rect.center;
            switch (glyph)
            {
                case TownMapGlyph.Arrow:
                    DrawArrow(mesh, center, r, color);
                    break;
                case TownMapGlyph.Courier:
                    DrawCourier(mesh, center, r);
                    break;
                case TownMapGlyph.Rose:
                    DrawRose(mesh, center, r);
                    break;
                case TownMapGlyph.Locked:
                    DrawPin(mesh, center, r, TownMapInk.Red);
                    break;
                case TownMapGlyph.Preview:
                    DrawPin(mesh, center, r, TownMapInk.DarkGold);
                    break;
                case TownMapGlyph.Exit:
                    TownMapMesh.Diamond(mesh, center, r * .88f, TownMapInk.Dark);
                    TownMapMesh.Diamond(mesh, center, r * .72f, TownMapInk.Gold);
                    DrawArrow(mesh, center, r * .48f, TownMapInk.LightPaper);
                    break;
                default:
                    TownMapMesh.Disc(mesh, center, r * .75f, TownMapInk.Ink);
                    TownMapMesh.Disc(mesh, center, r * .55f, TownMapInk.LightPaper);
                    TownMapMesh.Disc(mesh, center, r * .23f, TownMapInk.Ink);
                    break;
            }
        }

        private static void DrawArrow(VertexHelper mesh, Vector2 center, float r, Color fill)
        {
            ArrowShape(mesh, center, r, TownMapInk.Dark);
            ArrowShape(mesh, center, r * .77f, fill);
        }

        private static void ArrowShape(VertexHelper mesh, Vector2 center, float r, Color tint)
        {
            Vector2 point = center + Vector2.right * r;
            Vector2 upper = center + new Vector2(-.76f, .73f) * r;
            Vector2 lower = center + new Vector2(-.76f, -.73f) * r;
            Vector2 notch = center + Vector2.left * (.30f * r);
            TownMapMesh.Triangle(mesh, point, upper, notch, tint);
            TownMapMesh.Triangle(mesh, point, notch, lower, tint);
        }

        private static void DrawPin(VertexHelper mesh, Vector2 center, float r, Color red)
        {
            TownMapMesh.Disc(mesh, center, r * .90f, TownMapInk.LightPaper);
            TownMapMesh.Disc(mesh, center, r * .73f, red);
            TownMapMesh.Disc(mesh, center, r * .27f, TownMapInk.LightPaper);
        }

        private static void DrawCourier(VertexHelper mesh, Vector2 center, float r)
        {
            TownMapMesh.Disc(mesh, center, r * .98f, TownMapInk.Dark);
            TownMapMesh.Disc(mesh, center, r * .84f, TownMapInk.LightPaper);
            TownMapMesh.Disc(mesh, center + Vector2.up * (.24f * r), r * .25f, TownMapInk.Ink);
            TownMapMesh.Rect(mesh, new Rect(center + new Vector2(-.39f, .37f) * r,
                new Vector2(.76f, .12f) * r), TownMapInk.Ink);
            TownMapMesh.Rect(mesh, new Rect(center + new Vector2(-.32f, -.50f) * r,
                new Vector2(.64f, .45f) * r), TownMapInk.Ink);
            TownMapMesh.Rect(mesh, new Rect(center + new Vector2(.09f, -.43f) * r,
                new Vector2(.31f, .26f) * r), TownMapInk.Red);
        }

        private static void DrawRose(VertexHelper mesh, Vector2 center, float r)
        {
            TownMapMesh.Diamond(mesh, center, r * .9f, TownMapInk.Gold);
            TownMapMesh.Diamond(mesh, center, r * .8f, TownMapInk.LightPaper);
            TownMapMesh.Triangle(mesh, center + Vector2.up * r, center + Vector2.left * (.22f * r),
                center + Vector2.right * (.22f * r), TownMapInk.Red);
            TownMapMesh.Triangle(mesh, center + Vector2.down * (.74f * r), center + Vector2.left * (.16f * r),
                center + Vector2.right * (.16f * r), TownMapInk.Ink);
        }
    }

    internal static class TownMapMesh
    {
        public static void Rect(VertexHelper mesh, Rect content, Color color) =>
            Quad(mesh, content.min, new Vector2(content.xMin, content.yMax), content.max,
                new Vector2(content.xMax, content.yMin), color);

        public static void Frame(VertexHelper mesh, Rect bounds, float width, Color color)
        {
            Vector2 topLeft = new(bounds.xMin, bounds.yMax);
            Vector2 bottomRight = new(bounds.xMax, bounds.yMin);
            Line(mesh, bounds.min, topLeft, width, color);
            Line(mesh, topLeft, bounds.max, width, color);
            Line(mesh, bounds.max, bottomRight, width, color);
            Line(mesh, bottomRight, bounds.min, width, color);
        }

        public static void Line(VertexHelper mesh, Vector2 a, Vector2 b, float width, Color color)
        {
            Vector2 normal = Vector2.Perpendicular((b - a).normalized) * (width * .5f);
            Quad(mesh, a + normal, b + normal, b - normal, a - normal, color);
        }

        public static void DashedLine(VertexHelper mesh, Vector2 a, Vector2 b, float width, float dash, Color color)
        {
            float length = Vector2.Distance(a, b);
            if (length < .5f) return;
            Vector2 direction = (b - a) / length;
            for (float start = 0f; start < length; start += dash)
                Line(mesh, a + direction * start, a + direction * Mathf.Min(start + dash * .58f, length),
                    width, color);
        }

        public static void Disc(VertexHelper mesh, Vector2 center, float radius, Color color)
        {
            const int sides = 12;
            int root = mesh.currentVertCount;
            mesh.AddVert(center, color, Vector2.zero);
            for (int i = 0; i < sides; i++)
            {
                float theta = -i * (Mathf.PI * 2f / sides);
                mesh.AddVert(center + new Vector2(Mathf.Cos(theta), Mathf.Sin(theta)) * radius, color, Vector2.zero);
                mesh.AddTriangle(root, root + 1 + i, root + 1 + (i + 1) % sides);
            }
        }

        public static void Diamond(VertexHelper mesh, Vector2 center, float r, Color color) =>
            Quad(mesh, center + Vector2.left * r, center + Vector2.up * r,
                center + Vector2.right * r, center + Vector2.down * r, color);

        public static void Triangle(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Color color)
        {
            int i = mesh.currentVertCount;
            mesh.AddVert(a, color, Vector2.zero);
            mesh.AddVert(b, color, Vector2.zero);
            mesh.AddVert(c, color, Vector2.zero);
            mesh.AddTriangle(i, i + 1, i + 2);
        }

        private static void Quad(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color color)
        {
            int i = mesh.currentVertCount;
            mesh.AddVert(a, color, Vector2.zero);
            mesh.AddVert(b, color, Vector2.zero);
            mesh.AddVert(c, color, Vector2.zero);
            mesh.AddVert(d, color, Vector2.zero);
            mesh.AddTriangle(i, i + 1, i + 2);
            mesh.AddTriangle(i, i + 2, i + 3);
        }
    }
}
