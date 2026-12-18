using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Oakhaven
{
    [DisallowMultipleComponent]
    public sealed partial class TownMapUI : MonoBehaviour
    {
        private readonly Dictionary<string, string> pageSelections = new(StringComparer.Ordinal);
        private readonly List<TownMapStop> visibleStops = new();
        private TownMapNavigation navigation;
        private TownMapPage current;
        private TownMapPage viewed;
        private Transform courier;
        private Camera routeCamera;
        private string selectedId;
        private float pinAnimationTime = -2f;
        private bool visible = true;
        private int lastDistance = -1;
        private string lastLegName;
        private bool lastArrived;

        public bool IsExpanded { get; private set; }
        public string PinnedId { get; private set; }
        public event Action CloseRequested;

        public void Initialize(RectTransform canvas, TMP_FontAsset body, TMP_FontAsset heading,
            Sprite courier, Sprite paper, Transform player, TownMapPage[] pages)
        {
            if (canvas == null || root != null) return;
            navigation = new TownMapNavigation(pages);
            current = navigation.FindPage("Main");
            if (current == null && navigation.Districts.Count > 0) current = navigation.Districts[0];
            viewed = current;
            this.courier = player;
            BuildVisuals(canvas, body, heading, courier, paper);
            RefreshCurrent();
            RefreshViewed();
            RefreshVisibility();
        }

        public void SetLocation(string zone)
        {
            if (navigation == null) return;
            TownMapPage page = navigation.FindPage(zone);
            if (page == null || page == current) return;
            current = page;
            RefreshCurrent();
            if (viewed == current) RefreshViewed();
            else ViewPage(current);
        }

        public void Show(bool expanded)
        {
            if (root == null || IsExpanded == expanded) return;
            IsExpanded = expanded;
            if (expanded)
            {
                root.SetAsLastSibling();
                RefreshViewed();
                ScrollToSelection();
            }
            RefreshVisibility();
        }

        public void Pin(string id)
        {
            if (id != null && (navigation == null || !navigation.TryFindDestination(id, out _))) return;
            if (id == PinnedId) return;
            PinnedId = id;
            pinAnimationTime = Time.unscaledTime;
            lastDistance = -1;
            lastLegName = null;
            RefreshPinLabels();
            RefreshHighlights();
        }

        public void SetVisible(bool visible)
        {
            this.visible = visible;
            RefreshVisibility();
        }

        public void SetStopVisible(string id, bool shown)
        {
            if (navigation == null || string.IsNullOrEmpty(id)) return;
            navigation.SetVisible(id, shown);
            if (!shown && PinnedId == id) Pin(null);
            RefreshCurrent();
            RefreshViewed();
        }

        public void SetWorldCamera(Camera camera) => routeCamera = camera;

        // Pages are runtime copies. A Wednesday visit never changes the map on disk.
        public void MoveStop(string id, Vector2 position)
        {
            if (navigation == null || !navigation.TryFindDestination(id, out var location)) return;
            location.Stop.position = position;
            if (current == location.Page) RefreshCurrent();
            if (viewed == location.Page) RefreshViewed();
        }

        private void Update()
        {
            if (!IsExpanded || !visible || Keyboard.current == null) return;
            Keyboard keyboard = Keyboard.current;
            if (keyboard.leftArrowKey.wasPressedThisFrame) CycleDistrict(-1);
            else if (keyboard.rightArrowKey.wasPressedThisFrame) CycleDistrict(1);
            else if (keyboard.upArrowKey.wasPressedThisFrame) StepSelection(-1);
            else if (keyboard.downArrowKey.wasPressedThisFrame) StepSelection(1);
            else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
                TogglePin(selectedId);
        }

        private void LateUpdate()
        {
            if (root == null || !visible) return;
            if (IsExpanded) FitBoard();
            bool hasPosition = courier != null;
            Vector2 position = hasPosition ? (Vector2)courier.position : Vector2.zero;
            TownMapLeg leg = default;
            bool hasLeg = hasPosition && navigation.TryGetLeg(current, PinnedId, position, out leg);
            float sincePin = Time.unscaledTime - pinAnimationTime;
            float bounce = Mathf.Max(0f, 1f - sincePin * 1.65f) * Mathf.Abs(Mathf.Sin(sincePin * 18f));
            if (IsExpanded)
            {
                UpdatePlot(expandedChart, hasPosition && viewed == current, position, hasLeg, leg, bounce);
                return;
            }

            UpdatePlot(miniChart, hasPosition, position, hasLeg, leg, bounce);
            UpdateCompass(hasLeg, position, leg, bounce);
        }

        private void ViewPage(TownMapPage page)
        {
            if (page == null || viewed == page) return;
            viewed = page;
            RefreshViewed();
            ScrollToSelection();
        }

        private void CycleDistrict(int step)
        {
            int count = navigation.Districts.Count;
            if (count < 2) return;
            int index = navigation.Districts.IndexOf(navigation.GetExterior(viewed));
            ViewPage(navigation.Districts[(Mathf.Max(0, index) + step + count) % count]);
        }

        private void StepSelection(int step)
        {
            int count = visibleStops.Count;
            if (count == 0) return;
            int index = visibleStops.FindIndex(stop => stop.id == selectedId);
            Select(visibleStops[(Mathf.Max(0, index) + step + count) % count].id);
            ScrollToSelection();
        }

        private void Select(string id)
        {
            if (id == null || selectedId == id || viewed == null) return;
            selectedId = id;
            pageSelections[viewed.id] = id;
            RefreshHighlights();
        }

        private void TogglePin(string id)
        {
            if (id == null) return;
            Select(id);
            Pin(PinnedId == id ? null : id);
        }

        private void RefreshCurrent()
        {
            if (root == null) return;
            miniTitle.text = current?.title ?? "Oakhaven";
            BindChart(miniChart, current);
            lastDistance = -1;
            lastLegName = null;
            RefreshPinLabels();
        }

        private void RefreshViewed()
        {
            if (root == null) return;
            visibleStops.Clear();
            if (viewed?.stops != null)
                foreach (TownMapStop stop in viewed.stops)
                    if (navigation.IsVisible(stop)) visibleStops.Add(stop);

            string remembered = null;
            if (viewed != null) pageSelections.TryGetValue(viewed.id, out remembered);
            selectedId = visibleStops.Exists(stop => stop.id == remembered) ? remembered :
                visibleStops.Exists(stop => stop.id == PinnedId) ? PinnedId :
                visibleStops.Count > 0 ? visibleStops[0].id : null;

            SetPageLabels();
            BindChart(expandedChart, viewed);
            BindStopRows();
            RefreshPinLabels();
            RefreshHighlights();
        }

        private void RefreshPinLabels()
        {
            if (root == null) return;
            bool locked = navigation.TryFindDestination(PinnedId, out TownMapDestination destination);
            lockTitle.text = locked ? destination.Stop.label : "No destination locked";
            lockDetail.text = locked ? "LOCKED  •  " + destination.Page.title : "Select a stop and press Enter to lock.";
            lockDetail.color = locked ? TownMapInk.Red : TownMapInk.Quiet;
            lockGlyph.Glyph = locked ? TownMapGlyph.Locked : TownMapGlyph.Preview;
            clearPin.SetActive(locked);
            miniPin.text = locked ? destination.Stop.label : "Open map";
            // Opening the map can clear the caption without moving the courier.
            lastDistance = -1;
            miniDistance.text = locked ? string.Empty : "Stops and routes";
            miniArrow.Glyph = locked ? TownMapGlyph.Arrow : TownMapGlyph.Rose;
            miniArrow.rectTransform.localRotation = Quaternion.identity;
            miniArrow.rectTransform.localScale = Vector3.one;
        }

        private void RefreshVisibility()
        {
            if (root == null) return;
            miniPanel.SetActive(visible && !IsExpanded);
            expandedPanel.SetActive(visible && IsExpanded);
            edgeArrow.gameObject.SetActive(false);
        }

        private void UpdateCompass(bool hasLeg, Vector2 position, TownMapLeg leg, float bounce)
        {
            bool active = hasLeg && !leg.Arrived;
            if (!hasLeg)
            {
                if (PinnedId != null) miniDistance.text = "Route unavailable";
                edgeArrow.gameObject.SetActive(false);
                return;
            }

            int distance = Mathf.CeilToInt(leg.Distance);
            if (distance != lastDistance || leg.Name != lastLegName || leg.Arrived != lastArrived)
            {
                string text = leg.Arrived ? "Destination reached" : distance + " m";
                if (!leg.Arrived && !string.IsNullOrEmpty(leg.Name) && leg.Name != miniPin.text)
                    text = distance + " m  ·  " + leg.Name;
                miniDistance.text = text;
                lastDistance = distance;
                lastLegName = leg.Name;
                lastArrived = leg.Arrived;
            }

            Vector2 direction = leg.Waypoint - position;
            miniArrow.Glyph = active ? TownMapGlyph.Arrow : TownMapGlyph.Locked;
            miniArrow.rectTransform.localRotation = active ? Rotation(direction) : Quaternion.identity;
            miniArrow.rectTransform.localScale = Vector3.one * (1f + .27f * bounce);
            UpdateEdgeArrow(active && leg.Distance > 4.5f, leg.Waypoint, distance, bounce);
        }

        private void UpdateEdgeArrow(bool active, Vector2 waypoint, int distance, float bounce)
        {
            if (!active)
            {
                edgeArrow.gameObject.SetActive(false);
                return;
            }
            Camera camera = routeCamera != null ? routeCamera : Camera.main;
            if (camera != null)
            {
                Vector3 target = camera.WorldToViewportPoint(new Vector3(waypoint.x, waypoint.y, courier.position.z));
                if (target.z > 0f)
                {
                    Rect area = root.rect;
                    Vector2 direction = (waypoint - (Vector2)courier.position).normalized;
                    Vector2 onScreen = new Vector2((target.x - .5f) * area.width, (target.y - .5f) * area.height);
                    float horizontal = (area.width * .5f - 43f) / Mathf.Max(.001f, Mathf.Abs(direction.x));
                    float vertical = (area.height * .5f - (direction.y > 0f ? 64f : 112f)) /
                                     Mathf.Max(.001f, Mathf.Abs(direction.y));
                    bool inView = target.x >= .05f && target.x <= .95f && target.y >= .14f && target.y <= .87f;
                    // Inside the frame, keep the card above the person's head and point down to them.
                    Vector2 placement = inView ? onScreen + Vector2.up * Mathf.Min(115, area.height * .16f)
                        : direction * Mathf.Min(horizontal, vertical);
                    placement.y = Mathf.Min(placement.y, area.height * .5f - 45f);
                    if (Mathf.Abs(placement.x) > area.width * .5f - 250f)
                        placement.y = Mathf.Min(placement.y, area.height * .5f - 211f);
                    edgeArrow.anchoredPosition = placement;
                    edgeNeedle.rectTransform.localRotation = Rotation(inView ? onScreen - placement : direction);
                    float pulse = .07f * Mathf.Sin(Time.unscaledTime * 5.5f);
                    edgeNeedle.rectTransform.localScale = Vector3.one * (1f + bounce * .34f + pulse);
                    if (displayedEdgeDistance != distance)
                    {
                        edgeDistance.text = distance + " m";
                        displayedEdgeDistance = distance;
                    }
                    edgeArrow.gameObject.SetActive(true);
                    return;
                }
            }
            edgeArrow.gameObject.SetActive(false);
        }

        private static Quaternion Rotation(Vector2 direction) =>
            Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);

        private void OnDestroy()
        {
            if (root != null) Destroy(root.gameObject);
        }
    }

    internal sealed class TownMapPointer : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler
    {
        public Action Click;
        public Action Hover;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left) Click?.Invoke();
        }

        public void OnPointerEnter(PointerEventData eventData) => Hover?.Invoke();
    }
}
