using TMPro;
using UnityEngine;

namespace Oakhaven
{
    /// <summary>Shared paper, type and ink for street prompts, counter forms and the notebook.</summary>
    public sealed class PaperUI
    {
        public readonly TownSettings theme;
        public static readonly Color32 Ink = new(37, 61, 58, 255), Pine = new(23, 80, 68, 255),
            Cream = new(255, 246, 216, 255), Gold = new(255, 200, 89, 255),
            Red = new(169, 60, 44, 255), Muted = new(95, 106, 90, 255), Rule = new(205, 184, 141, 255),
            Shade = new(28, 27, 44, 96);
        public static readonly Vector2 TL = new(0, 1), TR = new(1, 1), Mid = new(.5f, .5f),
            Bottom = new(.5f, 0), BL = Vector2.zero, BR = new(1, 0);

        public PaperUI(TownSettings settings) => theme = settings;

        public static RectTransform Box(Transform parent, string name, float x, float y, float w, float h,
            Vector2? anchor = null, Vector2? pivot = null)
        {
            var r = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            r.SetParent(parent, false);
            r.anchorMin = r.anchorMax = anchor ?? TL;
            r.pivot = pivot ?? r.anchorMin;
            r.sizeDelta = new Vector2(w, h);
            r.anchoredPosition = new Vector2(x, -y);
            return r;
        }

        public static UnityEngine.UI.Image Paint(RectTransform r, Color color, Sprite art = null)
        {
            var image = r.gameObject.AddComponent<UnityEngine.UI.Image>();
            image.color = color;
            image.sprite = art;
            image.raycastTarget = false;
            return image;
        }

        public static RectTransform Strip(Transform parent, string name, float x, float y, float w, float h, Color color)
        {
            var r = Box(parent, name, x, y, w, h);
            Paint(r, color);
            return r;
        }

        public RectTransform Card(Transform parent, string name, float x, float y, float w, float h,
            Vector2? anchor = null, Color? color = null)
        {
            var r = Box(parent, name, x, y, w, h, anchor);
            Strip(r, "Shadow", 3, 5, w, h, Shade);
            Strip(r, "Ink", 0, 0, w, h, Ink);
            var paper = Box(r, "Paper", 2, 2, w - 4, h - 4);
            Paint(paper, color ?? Cream, color.HasValue ? null : theme.paper);
            return r;
        }

        public TextMeshProUGUI Label(Transform parent, string name, float x, float y, float w, float h,
            string text, float size, Color? color = null, bool heading = false,
            TextAlignmentOptions align = TextAlignmentOptions.MidlineLeft, bool wrap = false)
        {
            var t = Box(parent, name, x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
            t.font = heading ? theme.heading : theme.body;
            t.color = color ?? Ink;
            t.fontSize = size;
            t.alignment = align;
            t.raycastTarget = false;
            t.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
            t.text = text;
            return t;
        }

        public UnityEngine.UI.Image Icon(Transform parent, string key, float x, float y, float size)
        {
            var image = Paint(Box(parent, key, x, y, size, size), Color.white, theme.Icon(key));
            image.preserveAspect = true;
            return image;
        }
    }
}
