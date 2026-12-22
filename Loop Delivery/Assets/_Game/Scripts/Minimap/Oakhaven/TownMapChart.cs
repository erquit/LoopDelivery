using UnityEngine;
using UnityEngine.UI;

namespace Oakhaven
{
    // One transparent overlay on the baked artwork. All points are local to the plot.
    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class TownMapChart : MaskableGraphic
    {
        Vector2 start, turn, crossing, end;
        float dash;

        public void Draw(Vector2 from, Vector2 waypoint, Vector2 farBank, Vector2 target, bool expanded)
        {
            float spacing = expanded ? 12 : 5;
            if (start == from && turn == waypoint && crossing == farBank && end == target && dash == spacing) return;
            start = from;
            turn = waypoint;
            crossing = farBank;
            end = target;
            dash = spacing;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (dash == 0) return;
            Line(mesh, start, turn);
            Line(mesh, turn, crossing);
            Line(mesh, crossing, end);
        }

        void Line(VertexHelper mesh, Vector2 a, Vector2 b)
        {
            float length = Vector2.Distance(a, b);
            if (length < .01f) return;
            Vector2 direction = (b - a) / length;
            Vector2 normal = Vector2.Perpendicular(direction);
            for (float i = 0; i < length; i += dash)
            {
                Vector2 p = a + direction * i;
                Vector2 q = a + direction * Mathf.Min(length, i + dash * .65f);
                Stripe(mesh, p, q, normal * (dash > 5 ? 2.5f : 1.6f), PaperUI.Cream);
                Stripe(mesh, p, q, normal * (dash > 5 ? 1.4f : .8f), PaperUI.Red);
            }
        }

        static void Stripe(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 offset, Color32 color)
        {
            int i = mesh.currentVertCount;
            mesh.AddVert(a + offset, color, Vector2.zero);
            mesh.AddVert(b + offset, color, Vector2.zero);
            mesh.AddVert(b - offset, color, Vector2.zero);
            mesh.AddVert(a - offset, color, Vector2.zero);
            mesh.AddTriangle(i, i + 1, i + 2);
            mesh.AddTriangle(i, i + 2, i + 3);
        }
    }
}
