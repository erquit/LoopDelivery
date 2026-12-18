using System.Collections.Generic;
using UnityEngine;

namespace Oakhaven
{
    /// <summary>A point-edged grid of colored rectangles rendered without a runtime texture.</summary>
    internal sealed class DaybreakPixels : UnityEngine.UI.MaskableGraphic
    {
        internal readonly struct Block
        {
            internal readonly int X, Y, Width, Height;
            internal readonly Color32 Ink;

            internal Block(int x, int y, int width, int height, Color32 ink)
            {
                X = x;
                Y = y;
                Width = width;
                Height = height;
                Ink = ink;
            }
        }

        List<Block> blocks;
        int columns, rows;

        internal void SetGrid(int width, int height, List<Block> content)
        {
            columns = width;
            rows = height;
            blocks = content;
            raycastTarget = false;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(UnityEngine.UI.VertexHelper mesh)
        {
            mesh.Clear();
            if (blocks == null) return;

            Rect rect = GetPixelAdjustedRect();
            float cellWidth = rect.width / columns;
            float cellHeight = rect.height / rows;
            foreach (var block in blocks)
            {
                float left = rect.xMin + block.X * cellWidth;
                float right = left + block.Width * cellWidth;
                float bottom = rect.yMin + block.Y * cellHeight;
                float top = bottom + block.Height * cellHeight;
                int first = mesh.currentVertCount;
                mesh.AddVert(new Vector3(left, bottom), block.Ink, Vector2.zero);
                mesh.AddVert(new Vector3(left, top), block.Ink, Vector2.zero);
                mesh.AddVert(new Vector3(right, top), block.Ink, Vector2.zero);
                mesh.AddVert(new Vector3(right, bottom), block.Ink, Vector2.zero);
                mesh.AddTriangle(first, first + 1, first + 2);
                mesh.AddTriangle(first + 2, first + 3, first);
            }
        }
    }
}
