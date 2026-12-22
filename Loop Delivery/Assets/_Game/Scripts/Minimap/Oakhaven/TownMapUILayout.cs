using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Oakhaven.PaperUI;
using Image = UnityEngine.UI.Image;

namespace Oakhaven
{
    internal sealed class TownMapPointer : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler
    {
        public Action click, hover;
        public void OnPointerEnter(PointerEventData e) => hover?.Invoke();
        public void OnPointerClick(PointerEventData e)
        {
            if (e.button == PointerEventData.InputButton.Left) click();
        }
    }

    public sealed partial class TownMapUI
    {
        const int RowHeight = 36;
        PaperUI ui;
        RectTransform root, corner, overlay, board, smallSlot, largeSlot, plot, markers, courier, waypoint;
        RectTransform compass, edge, needle;
        TMP_Text title, miniPin, distance, edgeDistance, location, lockTitle, lockDetail, hint;
        Image artwork, outside, inside, clear;
        ScrollRect scroll;
        TownMapChart route;
        readonly Dictionary<TownMapPage, Image> tabs = new();
        readonly List<StopView> slots = new();

        class StopView
        {
            public TownMapStop stop;
            public Image hit, marker, row;
            public TMP_Text label;
        }

        static RectTransform Stretch(RectTransform parent, string name)
        {
            var rect = Box(parent, name, 0, 0, 0, 0, Vector2.zero, Mid);
            rect.anchorMax = Vector2.one;
            return rect;
        }

        static void Click(Image image, Action click, Action hover = null)
        {
            image.raycastTarget = true;
            var pointer = image.gameObject.AddComponent<TownMapPointer>();
            pointer.click = click;
            pointer.hover = hover;
        }

        TMP_Text Text(RectTransform parent, string name, float x, float y, float w, float h,
            string value, float size, Color color, TextAlignmentOptions align = TextAlignmentOptions.MidlineLeft)
        {
            var text = ui.Label(parent, name, x, y, w, h, value, size, color, size >= 20, align);
            text.enableAutoSizing = true;
            text.fontSizeMin = size * .75f;
            text.fontSizeMax = size;
            text.overflowMode = TextOverflowModes.Ellipsis;
            return text;
        }

        Image Button(RectTransform parent, string label, int x, int y, float w, Action click)
        {
            var bg = Paint(Box(parent, label, x, y, w, 32), Rule);
            Text(bg.rectTransform, "Label", 4, 0, w - 8, 32, label, 16, Ink, TextAlignmentOptions.Center);
            Click(bg, click);
            return bg;
        }

        static RectTransform Arrow(RectTransform parent, string name, int x, int y)
        {
            var arrow = Box(parent, name, x, y, 24, 24, TL, Mid);
            foreach (int side in new[] { -1, 1 })
            {
                var bar = Box(arrow, "Chevron", 0, side * 4, 15, 5, Mid);
                Paint(bar, Red);
                bar.localRotation = Quaternion.Euler(0, 0, side * 40);
            }
            return arrow;
        }

        void Build(RectTransform canvas, int capacity)
        {
            root = Stretch(canvas, "OakhavenMap");
            corner = ui.Card(root, "CornerMap", -18, 16, 205, 172, TR);
            Click(Paint(Stretch(corner, "Open"), Color.clear), () => OpenRequested?.Invoke());
            Strip(corner, "Header", 4, 4, 197, 27, Pine);
            title = Text(corner, "District", 11, 4, 157, 27, "", 16, Cream);
            Text(corner, "Key", 176, 4, 23, 27, "M", 16, Gold);
            smallSlot = Box(corner, "CornerChart", 6, 32, 193, 98);
            var track = Strip(corner, "CornerRoute", 4, 132, 197, 36, Cream);
            compass = Arrow(track, "CompassNeedle", 17, 18);
            miniPin = Text(track, "Stop", 34, 0, 159, 19, "", 15, Ink);
            distance = Text(track, "Distance", 34, 18, 159, 17, "", 13, Pine);
            edge = ui.Card(root, "OffscreenWaypoint", 0, 0, 58, 48, Mid);
            needle = Arrow(edge, "Needle", 29, 15);
            edgeDistance = Text(edge, "Distance", 3, 25, 52, 19, "", 14, Ink, TextAlignmentOptions.Center);

            overlay = Stretch(root, "ExpandedMap");
            Paint(overlay, new Color32(21, 33, 26, 220)).raycastTarget = true;
            board = ui.Card(overlay, "MapBoard", 0, 0, 1120, 610, Mid);
            Strip(board, "Header", 6, 6, 1108, 65, Pine);
            Text(board, "Title", 25, 6, 470, 65, "OAKHAVEN   /   COURIER MAP", 34, Cream);
            location = Text(board, "Location", 505, 6, 490, 65, "", 18, Cream, TextAlignmentOptions.MidlineRight);
            Button(board, "Close", 1015, 22, 80, () => CloseRequested?.Invoke());
            int width = 1076 / nav.districts.Count;
            foreach (var district in nav.districts)
                tabs[district] = Button(board, district.title, 25 + tabs.Count * width, 86, width - 6, () => Browse(district));
            outside = Button(board, "Exterior", 25, 128, 112, () => Browse(nav.Exterior(viewed)));
            inside = Button(board, "Interior", 144, 128, 200, () => Browse(nav.Interior(nav.Exterior(viewed))));
            Text(board, "Key", 360, 128, 393, 32, "Diamond = passage     Red = locked     N = up", 15, Pine,
                TextAlignmentOptions.MidlineRight);
            largeSlot = Box(board, "DistrictChart", 25, 169, 728, 370);
            Strip(board, "Rule", 25, 554, 1070, 2, Rule);
            Text(board, "Controls", 25, 563, 666, 31, "Left / Right   District       Up / Down   Stop       Enter   Lock or clear", 16, Ink);
            hint = Text(board, "Selection", 700, 563, 395, 31, "", 17, Pine, TextAlignmentOptions.MidlineRight);
            BuildLedger();

            // The two views are mutually exclusive. Move this plot between the two slots.
            plot = Stretch(smallSlot, "Plot");
            Paint(plot, Rule);
            artwork = Paint(Box(plot, "Artwork", 0, 0, 1, 1, Mid), Color.white);
            route = Stretch(plot, "Route").gameObject.AddComponent<TownMapChart>();
            route.raycastTarget = false;
            markers = Stretch(plot, "Stops");
            for (int i = 0; i < capacity; i++) AddStop(i);
            waypoint = Box(markers, "NextWaypoint", 0, 0, 12, 12, Mid);
            Paint(waypoint, Gold);
            courier = Box(markers, "Courier", 0, 0, 30, 30, Mid);
            Paint(courier, Ink);
            Paint(Box(courier, "Paper", 0, 0, 26, 26, Mid), Cream);
            Paint(Box(courier, "CourierSprite", 0, 0, 24, 24, Mid), Color.white, ui.theme.courier).preserveAspect = true;
        }

        void BuildLedger()
        {
            var ledger = Strip(board, "DestinationLedger", 771, 169, 324, 370, Rule);
            Text(ledger, "Heading", 12, 0, 300, 40, "DESTINATIONS", 22, Ink);
            var window = Box(ledger, "Scroll", 10, 41, 304, RowHeight * 6);
            scroll = window.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = RowHeight;
            scroll.viewport = Stretch(window, "Viewport");
            Paint(scroll.viewport, Cream).raycastTarget = true;
            scroll.viewport.gameObject.AddComponent<RectMask2D>();
            scroll.content = Box(scroll.viewport, "Rows", 0, 0, 304, 0);
            var card = Strip(ledger, "Destination", 10, 268, 304, 92, Cream);
            Strip(card, "Rule", 0, 0, 304, 3, Red);
            lockTitle = Text(card, "Locked", 10, 8, 210, 35, "", 18, Red);
            lockDetail = Text(card, "Detail", 10, 46, 284, 34, "", 15, Ink);
            clear = Button(card, "Clear", 229, 10, 65, () => Pin(null));
        }

        void AddStop(int index)
        {
            var row = Box(scroll.content, "Stop", 0, index * RowHeight, 304, RowHeight - 1);
            var hit = Box(markers, "Marker", 0, 0, 26, 26, Mid);
            var slot = new StopView
            {
                hit = Paint(hit, Color.clear),
                row = Paint(row, Cream),
                label = Text(row, "Label", 11, 0, 282, RowHeight - 1, "", 17, Ink),
                marker = Paint(Box(hit, "Outline", 0, 0, 16, 16, Mid), Ink)
            };
            Paint(Box(slot.marker.rectTransform, "Center", 0, 0, 7, 7, Mid), Cream);
            void Hover() => Select(index);
            void Toggle() { Select(index); TogglePin(); }
            Click(slot.row, Toggle, Hover);
            Click(slot.hit, Toggle, Hover);
            slots.Add(slot);
        }
    }
}
