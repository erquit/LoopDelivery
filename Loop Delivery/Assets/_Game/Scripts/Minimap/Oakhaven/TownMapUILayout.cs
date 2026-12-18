using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Oakhaven
{
    public sealed partial class TownMapUI
    {
        private const float BoardWidth = 1120f;
        private const float BoardHeight = 610f;
        private const float RowHeight = 37f;
        private static readonly Color Clear = new Color(1f, 1f, 1f, 0f);
        private static readonly Vector2 TopLeft = new(0f, 1f);
        private static readonly Vector2 TopRight = new(1f, 1f);
        private static readonly Vector2 Center = new(.5f, .5f);
        private static readonly string[] InteriorLabels = { "Post Office", "Canal House", "Meridian Atelier", "Tower Workshop" };

        private sealed class StopMarker
        {
            public string Id;
            public RectTransform Holder;
            public TownMapSymbol Symbol;
            public TownMapPointer Pointer;
        }

        private sealed class StopRow
        {
            public string Id;
            public RectTransform Holder;
            public UnityEngine.UI.Image Background;
            public UnityEngine.UI.Image Rail;
            public TownMapSymbol Icon;
            public TMP_Text Name;
        }

        private sealed class MapTab
        {
            public TownMapPage Page;
            public UnityEngine.UI.Image Background;
            public TMP_Text Text;
            public UnityEngine.UI.Image Rail;
        }

        private sealed class ChartView
        {
            public TownMapChart Base;
            public TownMapChart Route;
            public UnityEngine.UI.Image Artwork;
            public RectTransform MarkerLayer;
            public RectTransform Courier;
            public TownMapSymbol RouteEnd;
            public readonly List<StopMarker> Markers = new();
        }

        private RectTransform root;
        private RectTransform board;
        private GameObject miniPanel;
        private GameObject expandedPanel;
        private ChartView miniChart;
        private ChartView expandedChart;
        private RectTransform stopContent;
        private RectTransform stopViewport;
        private UnityEngine.UI.ScrollRect stopScroll;
        private TMP_Text noStops;
        private readonly List<StopRow> rows = new();
        private readonly List<MapTab> districtTabs = new();
        private MapTab exteriorTab;
        private MapTab interiorTab;
        private TMP_Text miniTitle;
        private TMP_Text miniPin;
        private TMP_Text miniDistance;
        private TMP_Text mapLocation;
        private TMP_Text lockTitle;
        private TMP_Text lockDetail;
        private TMP_Text footerHint;
        private TownMapSymbol lockGlyph;
        private TownMapSymbol miniArrow;
        private RectTransform edgeArrow;
        private TownMapSymbol edgeNeedle;
        private TMP_Text edgeDistance;
        private int displayedEdgeDistance = -1;
        private GameObject clearPin;
        private TMP_FontAsset bodyFont;
        private TMP_FontAsset headingFont;
        private Sprite paperSprite;
        private Sprite courierSprite;

        public event Action OpenRequested;

        private void BuildVisuals(RectTransform canvas, TMP_FontAsset body, TMP_FontAsset heading, Sprite courier, Sprite paper)
        {
            bodyFont = body;
            headingFont = heading != null ? heading : body;
            paperSprite = paper;
            courierSprite = courier;
            root = Fill(canvas, "OakhavenMap");
            BuildMini();
            BuildEdgeArrow();
            BuildExpanded();
        }

        private void BuildMini()
        {
            RectTransform panel = Place(root, "CornerMap", TopRight, TopRight, new Vector2(-18f, -16f), 205f, 172f);
            miniPanel = panel.gameObject;
            DressPaper(panel);
            Paint(Top(panel, "TitleBand", 5f, 5f, 195f, 25f), TownMapInk.Dark);
            miniTitle = Label(Top(panel, "DistrictName", 12f, 4f, 152f, 27f), string.Empty, 16f,
                TownMapInk.LightPaper, useHeading: true);
            MakeKey(panel, "M", 171f, 8f, 21f, 19f);
            RectTransform plot = Top(panel, "CornerChart", 7f, 33f, 191f, 98f);
            miniChart = BuildChart(plot, true);
            Symbol(Top(panel, "NorthRose", 13f, 38f, 15f, 15f), TownMapGlyph.Rose);

            RectTransform track = Top(panel, "CornerRoute", 7f, 134f, 191f, 31f);
            Paint(track, TownMapInk.Edge);
            Paint(Top(track, "Rule", 0f, 0f, 191f, 1f), TownMapInk.Gold);
            miniArrow = Symbol(Place(track, "CompassNeedle", TopLeft, Center, new Vector2(19.5f,-15.5f),
                27f, 27f), TownMapGlyph.Rose, TownMapInk.Red);
            miniPin = Label(Top(track, "Destination", 38f, 0f, 149f, 16f), "", 14f, TownMapInk.Dark);
            miniDistance = Label(Top(track, "Distance", 38f, 15f, 149f, 14f), "", 11.5f, TownMapInk.Quiet);
            Clickable(Fill(panel, "OpenMapHitArea"), () => OpenRequested?.Invoke());
        }

        private void BuildEdgeArrow()
        {
            edgeArrow = Place(root, "OffscreenWaypoint", Center, Center, Vector2.zero, 50f, 44f);
            Paint(edgeArrow, TownMapInk.Dark);
            Paint(Top(edgeArrow, "Paper", 1f, 1f, 48f, 42f), TownMapInk.LightPaper);
            edgeNeedle = Symbol(Place(edgeArrow, "Needle", TopLeft, Center, new Vector2(25f,-15f),
                26f, 26f), TownMapGlyph.Arrow, TownMapInk.Red);
            edgeDistance = Label(Top(edgeArrow, "Distance", 2f, 25f, 46f, 17f), string.Empty, 13f,
                TownMapInk.Dark, TextAlignmentOptions.Center);
        }

        private void BuildExpanded()
        {
            RectTransform overlay = Fill(root, "ExpandedMap");
            expandedPanel = overlay.gameObject;
            Paint(overlay, new Color32(21, 33, 26, 220), raycast: true);
            board = Place(overlay, "MapBoard", Center, Center, Vector2.zero, BoardWidth, BoardHeight);
            DressPaper(board);
            Paint(Top(board, "HeaderBand", 6f, 6f, BoardWidth - 12f, 66f), TownMapInk.Dark);
            Paint(Top(board, "HeaderRule", 6f, 71f, BoardWidth - 12f, 2f), TownMapInk.Gold);

            Symbol(Top(board, "MapCompassRose", 26f, 18f, 42f, 42f), TownMapGlyph.Rose);
            Label(Top(board, "Title", 80f, 10f, 538f, 49f), "OAKHAVEN", 37f, TownMapInk.LightPaper, useHeading: true);
            Label(Top(board, "MapType", 83f, 49f, 430f, 15f), "COURIER MAP", 13f, TownMapInk.Edge, tracking: 3f);
            mapLocation = Label(Top(board, "CourierLocation", 637f, 17f, 372f, 43f), string.Empty, 16f,
                TownMapInk.LightPaper, TextAlignmentOptions.MidlineRight);
            MakeButton(Top(board, "CloseMap", 1021f, 21f, 76f, 35f), "Close", () => CloseRequested?.Invoke(),
                TownMapInk.Paper, TownMapInk.Dark);
            BuildDistrictTabs();
            BuildExpandedChart();
            BuildStopLedger();
            BuildFooter();
        }

        private void BuildDistrictTabs()
        {
            int count = navigation.Districts.Count;
            if (count > 0)
            {
                float width = (BoardWidth - 50f - (count - 1) * 7f) / count;
                for (int i = 0; i < count; i++)
                {
                    TownMapPage district = navigation.Districts[i];
                    RectTransform slot = Top(board, "DistrictTab", 25f + i * (width + 7f), 86f, width, 36f);
                    MapTab tab = CreateTab(slot, district.title, () => ViewPage(district));
                    tab.Page = district;
                    districtTabs.Add(tab);
                }
            }

            RectTransform pageTabs = Top(board, "LocalPages", 25f, 133f, 420f, 28f);
            exteriorTab = CreateTab(Top(pageTabs, "Exterior", 0f, 0f, 105f, 28f), "Exterior", () =>
                ViewPage(navigation.GetExterior(viewed)));
            interiorTab = CreateTab(Top(pageTabs, "Interior", 112f, 0f, 178f, 28f), "Interior", () =>
                ViewPage(navigation.GetInterior(viewed)));
        }

        private void BuildExpandedChart()
        {
            RectTransform chartFrame = Top(board, "DistrictChart", 25f, 169f, 728f, 370f);
            Paint(chartFrame, TownMapInk.Gold);
            RectTransform chart = Fill(chartFrame, "Plot", 2f);
            expandedChart = BuildChart(chart, false);
            RectTransform rose = Top(chart, "NorthRose", 16f, 16f, 39f, 39f);
            Symbol(rose, TownMapGlyph.Rose);
            Label(Top(chart, "North", 25f, 2f, 22f, 17f), "N", 14f, TownMapInk.Ink,
                TextAlignmentOptions.Center, useHeading: true);

            RectTransform key = Top(chart, "MapKey", 13f, 319f, 86f, 36f);
            Paint(key, new Color32(247, 235, 207, 240));
            Symbol(Top(key, "CourierKey", 3f, 4f, 14f, 14f), TownMapGlyph.Courier);
            Label(Top(key, "Courier", 21f, 3f, 63f, 15f), "Courier", 11f, TownMapInk.Ink);
            Symbol(Top(key, "ExitKey", 3f, 19f, 14f, 14f), TownMapGlyph.Exit);
            Label(Top(key, "Exit", 21f, 18f, 63f, 15f), "Passage", 11f, TownMapInk.Ink);
        }

        private ChartView BuildChart(RectTransform panel, bool compact)
        {
            Paint(panel, new Color32(229, 212, 171, 255));
            RectTransform artworkRect = Place(panel, "Artwork", Center, Center, Vector2.zero, 1f, 1f);
            UnityEngine.UI.Image artwork = Paint(artworkRect, Color.white);
            TownMapChart chart = Fill(panel, "Schematic").gameObject.AddComponent<TownMapChart>();
            chart.Compact = compact;
            chart.raycastTarget = false;
            TownMapChart route = Fill(panel, "Route").gameObject.AddComponent<TownMapChart>();
            route.Compact = compact;
            route.RouteOnly = true;
            route.raycastTarget = false;
            RectTransform markerLayer = Fill(panel, "Stops");
            float markerSize = compact ? 21f : 34f;

            TownMapSymbol routeEnd = Symbol(Place(markerLayer, "NextWaypoint", Center, Center,
                Vector2.zero, markerSize - 2f, markerSize - 2f), TownMapGlyph.Preview);
            RectTransform courierDot = Place(markerLayer, "Courier", Center, Center, Vector2.zero, markerSize, markerSize);
            Symbol(courierDot, TownMapGlyph.Courier);
            if (courierSprite != null)
            {
                RectTransform portrait = Fill(courierDot, "CourierSprite", compact ? 3f : 5f);
                Paint(portrait, Color.white, courierSprite).preserveAspect = true;
            }

            return new ChartView
            {
                Base = chart, Route = route, Artwork = artwork, MarkerLayer = markerLayer, Courier = courierDot,
                RouteEnd = routeEnd
            };
        }

        private void BuildStopLedger()
        {
            RectTransform ledger = Top(board, "DestinationLedger", 771f, 169f, 324f, 370f);
            Paint(ledger, new Color32(229, 213, 176, 255));
            Paint(Top(ledger, "Header", 0f, 0f, 324f, 39f), TownMapInk.Gold);
            Label(Top(ledger, "Title", 13f, 2f, 297f, 32f), "DESTINATIONS", 19f, TownMapInk.Dark, useHeading: true);

            RectTransform scrollRoot = Top(ledger, "StopScroll", 10f, 48f, 304f, 222f);
            stopScroll = scrollRoot.gameObject.AddComponent<UnityEngine.UI.ScrollRect>();
            stopScroll.horizontal = false;
            stopScroll.vertical = true;
            stopScroll.movementType = UnityEngine.UI.ScrollRect.MovementType.Clamped;
            stopScroll.scrollSensitivity = 26f;
            stopViewport = Fill(scrollRoot, "Viewport");
            stopViewport.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
            Paint(stopViewport, Clear, raycast: true);
            stopContent = Fill(stopViewport, "Rows");
            stopContent.anchorMin = TopLeft;
            stopContent.anchorMax = new Vector2(1f, 1f);
            stopContent.pivot = TopLeft;
            stopContent.anchoredPosition = Vector2.zero;
            stopScroll.viewport = stopViewport;
            stopScroll.content = stopContent;
            noStops = Label(Top(ledger, "EmptyStopList", 14f, 52f, 293f, 38f), "No stops marked", 17f, TownMapInk.Quiet);

            RectTransform lockCard = Top(ledger, "LockedDestination", 10f, 277f, 304f, 83f);
            Paint(lockCard, TownMapInk.LightPaper);
            Paint(Top(lockCard, "RedRule", 0f, 0f, 304f, 2f), TownMapInk.Red);
            lockGlyph = Symbol(Top(lockCard, "LockMarker", 10f, 12f, 28f, 28f), TownMapGlyph.Preview);
            lockTitle = Label(Top(lockCard, "LockTitle", 43f, 6f, 199f, 33f), "", 18f, TownMapInk.Dark, useHeading: true);
            lockDetail = Label(Top(lockCard, "LockDetail", 12f, 46f, 277f, 25f), "", 14f, TownMapInk.Quiet);
            clearPin = Top(lockCard, "ClearLock", 245f, 11f, 49f, 28f).gameObject;
            MakeButton((RectTransform)clearPin.transform, "Clear", () => Pin(null), TownMapInk.Paper, TownMapInk.Red);
        }

        private void BuildFooter()
        {
            Paint(Top(board, "FooterRule", 25f, 551f, 1070f, 1f), TownMapInk.Gold);
            MakeKey(board, "Up / Down", 26f, 565f, 76f, 25f);
            Label(Top(board, "StopsHelp", 110f, 563f, 103f, 27f), "Choose stop", 15f, TownMapInk.Ink);
            MakeKey(board, "Left / Right", 216f, 565f, 80f, 25f);
            Label(Top(board, "DistrictHelp", 305f, 563f, 120f, 27f), "Change district", 15f, TownMapInk.Ink);
            MakeKey(board, "Enter", 429f, 565f, 55f, 25f);
            Label(Top(board, "PinHelp", 492f, 563f, 145f, 27f), "Lock or clear stop", 15f, TownMapInk.Ink);
            footerHint = Label(Top(board, "PreviewedStop", 640f, 562f, 454f, 28f), "",
                16f, TownMapInk.DarkGold, TextAlignmentOptions.MidlineRight);
        }

        private MapTab CreateTab(RectTransform rect, string title, Action activate)
        {
            UnityEngine.UI.Image backing = Paint(rect, TownMapInk.Edge, raycast: true);
            TownMapPointer pointer = rect.gameObject.AddComponent<TownMapPointer>();
            pointer.Click = activate;
            TMP_Text text = Label(Fill(rect, "Label", 5f), title, 17f, TownMapInk.Dark, TextAlignmentOptions.Center);
            RectTransform rail = Fill(rect, "SelectedRule");
            rail.anchorMin = Vector2.zero;
            rail.anchorMax = Vector2.right;
            rail.offsetMin = Vector2.zero;
            rail.offsetMax = new Vector2(0f, 2f);
            return new MapTab { Background = backing, Text = text, Rail = Paint(rail, TownMapInk.Gold) };
        }

        private void SetPageLabels()
        {
            TownMapPage exterior = navigation.GetExterior(viewed);
            TownMapPage interior = navigation.GetInterior(viewed);
            foreach (MapTab tab in districtTabs)
                ColorTab(tab, tab.Page == exterior);
            ColorTab(exteriorTab, viewed != null && viewed == exterior);
            ColorTab(interiorTab, viewed != null && viewed == interior);
            interiorTab.Background.gameObject.SetActive(interior != null);
            if (interior != null)
            {
                int districtIndex = navigation.Districts.IndexOf(exterior);
                interiorTab.Text.text = districtIndex >= 0 && districtIndex < InteriorLabels.Length
                    ? InteriorLabels[districtIndex] : interior.title;
            }
            mapLocation.text = current == null ? "" : "You are in " + current.title;
        }

        private static void ColorTab(MapTab tab, bool active)
        {
            tab.Background.color = active ? TownMapInk.Dark : TownMapInk.Edge;
            tab.Text.color = active ? TownMapInk.Paper : TownMapInk.Ink;
            tab.Rail.enabled = active;
        }

        private void BindChart(ChartView view, TownMapPage page)
        {
            view.Base.Page = page;
            view.Route.Page = page;
            view.Route.HasRoute = false;
            view.Base.SetVerticesDirty();
            view.Route.SetVerticesDirty();
            view.Artwork.sprite = page?.art;
            view.Artwork.enabled = page?.art != null;
            if (view.Artwork.enabled)
            {
                Rect bounds = view.Base.PlotBounds;
                view.Artwork.rectTransform.anchoredPosition = bounds.center;
                view.Artwork.rectTransform.sizeDelta = bounds.size;
            }

            int count = 0;
            if (page?.map != null && page.stops != null)
            {
                foreach (TownMapStop stop in page.stops)
                {
                    if (!navigation.IsVisible(stop)) continue;
                    if (count == view.Markers.Count) view.Markers.Add(CreateMarker(view));
                    StopMarker marker = view.Markers[count++];
                    marker.Id = stop.id;
                    marker.Holder.anchoredPosition = view.Base.Project(stop.position);
                    marker.Holder.gameObject.SetActive(true);
                }
            }
            for (int i = count; i < view.Markers.Count; i++)
                view.Markers[i].Holder.gameObject.SetActive(false);
            view.Courier.SetAsLastSibling();
        }

        private StopMarker CreateMarker(ChartView view)
        {
            bool compact = view.Base.Compact;
            float hitSize = compact ? 13f : 29f;
            RectTransform holder = Place(view.MarkerLayer, "MapStop", Center, Center, Vector2.zero, hitSize, hitSize);
            RectTransform mark = Fill(holder, "Marker", compact ? .75f : 4f);
            var marker = new StopMarker { Holder = holder, Symbol = Symbol(mark, TownMapGlyph.Landmark) };
            if (!compact)
            {
                marker.Pointer = Clickable(holder, () => TogglePin(marker.Id));
                marker.Pointer.Hover = () => Select(marker.Id);
            }
            return marker;
        }

        private void BindStopRows()
        {
            for (int i = 0; i < visibleStops.Count; i++)
            {
                if (i == rows.Count) rows.Add(CreateStopRow(i));
                StopRow row = rows[i];
                TownMapStop stop = visibleStops[i];
                row.Id = stop.id;
                row.Name.text = stop.label;
                row.Holder.gameObject.SetActive(true);
            }
            for (int i = visibleStops.Count; i < rows.Count; i++) rows[i].Holder.gameObject.SetActive(false);
            stopContent.sizeDelta = new Vector2(0f, Mathf.Max(0f, visibleStops.Count * RowHeight));
            stopScroll.StopMovement();
            stopContent.anchoredPosition = Vector2.zero;
            noStops.gameObject.SetActive(visibleStops.Count == 0);
        }

        private StopRow CreateStopRow(int index)
        {
            RectTransform entry = Top(stopContent, "StopRow", 0f, index * RowHeight, 304f, RowHeight - 3f);
            var row = new StopRow
            {
                Holder = entry,
                Background = Paint(entry, TownMapInk.Paper, raycast: true),
                Rail = Paint(Top(entry, "Rule", 0f, 0f, 3f, RowHeight - 3f), TownMapInk.Gold),
                Icon = Symbol(Top(entry, "Marker", 9f, 5f, 26f, 26f), TownMapGlyph.Landmark),
                Name = Label(Top(entry, "StopName", 43f, 1f, 252f, RowHeight - 5f), "", 17f, TownMapInk.Ink)
            };
            TownMapPointer pointer = entry.gameObject.AddComponent<TownMapPointer>();
            pointer.Click = () => TogglePin(row.Id);
            pointer.Hover = () => Select(row.Id);
            return row;
        }

        private void ScrollToSelection()
        {
            if (stopViewport == null || visibleStops.Count * RowHeight <= stopViewport.rect.height) return;
            int index = visibleStops.FindIndex(stop => stop.id == selectedId);
            if (index < 0) return;
            float rowTop = index * RowHeight;
            float currentTop = stopContent.anchoredPosition.y;
            float viewportHeight = stopViewport.rect.height;
            float nextTop = Mathf.Clamp(currentTop, rowTop + RowHeight - viewportHeight, rowTop);
            stopScroll.StopMovement();
            stopContent.anchoredPosition = new Vector2(0f, nextTop);
        }

        private void RefreshHighlights()
        {
            if (root == null) return;
            ApplyMarkerStyles(miniChart);
            ApplyMarkerStyles(expandedChart);
            string previewText = "";
            foreach (StopRow row in rows)
            {
                if (!row.Holder.gameObject.activeSelf || !navigation.TryFindDestination(row.Id, out TownMapDestination destination))
                    continue;
                bool selected = row.Id == selectedId;
                bool pinned = row.Id == PinnedId;
                row.Background.color = pinned ? TownMapInk.Dark : selected ? TownMapInk.LightPaper : TownMapInk.Paper;
                row.Name.color = pinned ? TownMapInk.LightPaper : TownMapInk.Ink;
                row.Rail.enabled = pinned || selected;
                row.Rail.color = pinned ? TownMapInk.Red : TownMapInk.DarkGold;
                row.Icon.Glyph = GetStopGlyph(destination.Stop, selected);
                if (selected) previewText = (pinned ? "Locked  ·  " : "Selected  ·  ") + row.Name.text;
            }
            footerHint.text = previewText;
        }

        private void ApplyMarkerStyles(ChartView chart)
        {
            foreach (StopMarker marker in chart.Markers)
                if (marker.Holder.gameObject.activeSelf &&
                    navigation.TryFindDestination(marker.Id, out TownMapDestination destination))
                    marker.Symbol.Glyph = GetStopGlyph(destination.Stop, !chart.Base.Compact && marker.Id == selectedId);
        }

        private TownMapGlyph GetStopGlyph(TownMapStop stop, bool selected)
        {
            if (stop.id == PinnedId) return TownMapGlyph.Locked;
            if (selected) return TownMapGlyph.Preview;
            return string.IsNullOrEmpty(stop.leadsTo) ? TownMapGlyph.Landmark : TownMapGlyph.Exit;
        }

        private void UpdatePlot(ChartView chart, bool showCourier, Vector2 position, bool hasLeg, TownMapLeg leg, float bounce)
        {
            bool hasPage = chart.Base.Page?.map != null;
            showCourier = showCourier && hasPage;
            Toggle(chart.Courier.gameObject, showCourier);
            if (showCourier) chart.Courier.anchoredPosition = chart.Base.Project(position);
            bool showRoute = showCourier && hasLeg && !leg.Arrived;
            if (chart.Route.HasRoute != showRoute || showRoute &&
                ((chart.Route.RouteStart - position).sqrMagnitude > .00001f || chart.Route.Waypoint != leg.Waypoint ||
                 chart.Route.CrossingEnd != leg.CrossingEnd || chart.Route.RouteEnd != leg.LocalDestination))
            {
                chart.Route.HasRoute = showRoute;
                chart.Route.RouteStart = position;
                chart.Route.Waypoint = leg.Waypoint;
                chart.Route.CrossingEnd = leg.CrossingEnd;
                chart.Route.RouteEnd = leg.LocalDestination;
                chart.Route.SetVerticesDirty();
            }
            bool hasDestination = navigation.TryFindDestination(PinnedId, out TownMapDestination destination);
            bool actualPinOnPage = hasDestination && destination.Page == chart.Base.Page;
            bool routedViaAnotherPoint = !actualPinOnPage || (leg.Waypoint - leg.LocalDestination).sqrMagnitude > .01f;
            Toggle(chart.RouteEnd.gameObject, showRoute && routedViaAnotherPoint);
            if (chart.RouteEnd.gameObject.activeSelf)
                chart.RouteEnd.rectTransform.anchoredPosition = chart.Base.Project(leg.Waypoint);
            foreach (StopMarker marker in chart.Markers)
                if (marker.Holder.gameObject.activeSelf)
                    marker.Symbol.rectTransform.localScale = Vector3.one * (marker.Id == PinnedId ? 1f + .46f * bounce : 1f);
        }

        private void FitBoard()
        {
            Rect bounds = root.rect;
            float ratio = Mathf.Min(bounds.width / (BoardWidth + 34f), bounds.height / (BoardHeight + 22f));
            board.localScale = Vector3.one * Mathf.Min(1f, ratio);
        }

        private void DressPaper(RectTransform rect)
        {
            Paint(rect, TownMapInk.Dark);
            RectTransform shadow = Fill(rect, "InsetGold", 2f);
            Paint(shadow, TownMapInk.Gold);
            RectTransform paper = Fill(rect, "Paper", 5f);
            Paint(paper, TownMapInk.Paper);
            if (paperSprite != null)
                Paint(Fill(paper, "Texture"), new Color(1f, 1f, 1f, .21f), paperSprite);
        }

        private void MakeKey(RectTransform parent, string label, float x, float y, float width, float height)
        {
            RectTransform cap = Top(parent, "Key", x, y, width, height);
            Paint(cap, TownMapInk.LightPaper);
            Label(Fill(cap, "Text", 2f), label, 13f, TownMapInk.Dark, TextAlignmentOptions.Center);
        }

        private void MakeButton(RectTransform rect, string name, Action activate, Color paper, Color ink)
        {
            Paint(rect, paper, raycast: true);
            rect.gameObject.AddComponent<TownMapPointer>().Click = activate;
            Label(Fill(rect, "Label", 1f), name, 15f, ink, TextAlignmentOptions.Center);
        }

        private TMP_Text Label(RectTransform rect, string label, float size, Color ink,
            TextAlignmentOptions align = TextAlignmentOptions.MidlineLeft, bool useHeading = false, float tracking = 0f)
        {
            TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            TMP_FontAsset font = useHeading ? headingFont : bodyFont;
            if (font != null) text.font = font;
            text.text = label;
            text.fontSize = size;
            text.fontSizeMin = Mathf.Max(10f, size * .72f);
            text.fontSizeMax = size;
            text.enableAutoSizing = true;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Ellipsis;
            text.alignment = align;
            text.color = ink;
            text.characterSpacing = tracking;
            text.raycastTarget = false;
            return text;
        }

        private static TownMapSymbol Symbol(RectTransform rect, TownMapGlyph glyph, Color? color = null)
        {
            TownMapSymbol symbol = rect.gameObject.AddComponent<TownMapSymbol>();
            symbol.Glyph = glyph;
            symbol.color = color ?? TownMapInk.Ink;
            symbol.raycastTarget = false;
            return symbol;
        }

        private static TownMapPointer Clickable(RectTransform rect, Action action)
        {
            Paint(rect, Clear, raycast: true);
            TownMapPointer pointer = rect.gameObject.AddComponent<TownMapPointer>();
            pointer.Click = action;
            return pointer;
        }

        private static UnityEngine.UI.Image Paint(RectTransform rect, Color color, Sprite sprite = null, bool raycast = false)
        {
            UnityEngine.UI.Image image = rect.gameObject.AddComponent<UnityEngine.UI.Image>();
            image.color = color;
            image.sprite = sprite;
            image.raycastTarget = raycast;
            return image;
        }

        private static RectTransform Top(RectTransform parent, string name, float x, float y, float width, float height) =>
            Place(parent, name, TopLeft, TopLeft, new Vector2(x, -y), width, height);

        private static RectTransform Place(RectTransform parent, string name, Vector2 anchor, Vector2 pivot,
            Vector2 position, float width, float height)
        {
            RectTransform rect = AddRect(parent, name);
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(width, height);
            return rect;
        }

        private static RectTransform Fill(RectTransform parent, string name, float inset = 0f)
        {
            RectTransform rect = AddRect(parent, name);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.one * inset;
            rect.offsetMax = -Vector2.one * inset;
            return rect;
        }

        private static RectTransform AddRect(RectTransform parent, string name)
        {
            var gameObject = new GameObject(name, typeof(RectTransform)) { layer = parent.gameObject.layer };
            RectTransform rect = (RectTransform)gameObject.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        private static void Toggle(GameObject gameObject, bool active)
        {
            if (gameObject.activeSelf != active) gameObject.SetActive(active);
        }
    }
}
