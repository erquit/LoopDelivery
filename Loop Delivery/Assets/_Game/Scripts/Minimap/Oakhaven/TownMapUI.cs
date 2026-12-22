using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using static Oakhaven.PaperUI;

namespace Oakhaven
{
    [DisallowMultipleComponent]
    public sealed partial class TownMapUI : MonoBehaviour
    {
        public event Action OpenRequested, CloseRequested;
        public bool IsExpanded { get; private set; }
        public string PinnedId => pin?.id;

        TownMapNavigation nav;
        Transform player;
        Camera lens;
        TownMapPage viewed;
        TownMapPage Page => IsExpanded ? viewed : nav.Current;
        TownMapStop pin;
        readonly Dictionary<TownMapPage, TownMapStop> selections = new();
        int count, selected;
        Rect area;
        int lastDistance = -1;
        string lastLabel;
        float pinTime;

        public void Initialize(RectTransform canvas, PaperUI paper, Transform courier, Camera camera, TownMapPage[] pages)
        {
            ui = paper;
            player = courier;
            lens = camera;
            nav = new TownMapNavigation(pages);
            viewed = nav.Current;
            Build(canvas, pages.Max(p => p.stops.Length));
            Show(false);
        }

        public void SetLocation(string zone)
        {
            if (zone == nav.Current.id) return;
            nav.SetLocation(zone);
            viewed = nav.Current;
            Refresh();
        }

        public void SetVisible(bool visible) => root.gameObject.SetActive(visible);

        public void Show(bool expanded)
        {
            IsExpanded = expanded;
            if (expanded) root.SetAsLastSibling();
            plot.SetParent(expanded ? largeSlot : smallSlot, false);
            corner.gameObject.SetActive(!expanded);
            overlay.gameObject.SetActive(expanded);
            Refresh();
        }

        public void SetStopVisible(string id, bool shown)
        {
            var stop = nav.Find(id);
            if (stop == null || stop.hidden == !shown) return;
            stop.hidden = !shown;
            if (!shown && stop == pin) pin = null;
            Refresh();
        }

        public void MoveStop(string id, Vector2 position)
        {
            var stop = nav.Find(id);
            if (stop == null) return;
            stop.position = position;
            if (nav.PageOf(stop) == Page) Refresh();
        }

        public void Pin(string id)
        {
            var stop = nav.Find(id);
            if (id != null && (stop == null || stop.hidden)) return;
            pin = stop;
            pinTime = Time.unscaledTime;
            UpdatePin();
            Highlight();
        }

        void UpdatePin()
        {
            lockTitle.text = pin?.label ?? "No destination locked";
            lockDetail.text = pin == null ? "Choose a stop and press Enter." : nav.PageOf(pin).title;
            clear.gameObject.SetActive(pin != null);
            miniPin.text = pin?.label ?? "Open map";
            distance.text = pin == null ? "Stops and routes" : "Route unavailable";
            lastDistance = -1;
            compass.gameObject.SetActive(false);
            edge.gameObject.SetActive(false);
        }

        void Browse(TownMapPage page)
        {
            if (page == null || viewed == page) return;
            viewed = page;
            Refresh();
        }

        Vector2 Project(Vector2 position) => Page.map.Project(position, area);

        void Refresh()
        {
            var page = Page;
            title.text = nav.Current.title;
            location.text = "You are in " + nav.Current.title;
            var district = nav.Exterior(page);
            var room = nav.Interior(district);
            foreach (var tab in tabs) tab.Value.color = tab.Key == district ? Gold : Rule;
            outside.color = page == district ? Gold : Rule;
            inside.gameObject.SetActive(room != null);
            inside.color = page == room ? Gold : Rule;
            inside.GetComponentInChildren<TMPro.TMP_Text>(true).text = room?.title;

            area = plot.rect;
            area.size -= Vector2.one * (IsExpanded ? 40 : 14);
            area.center = Vector2.zero;
            artwork.sprite = page.art;
            artwork.rectTransform.sizeDelta = Project(page.map.worldBounds.max) - Project(page.map.worldBounds.min);
            courier.localScale = Vector3.one * (IsExpanded ? 1 : .65f);
            courier.gameObject.SetActive(page == nav.Current);

            selections.TryGetValue(page, out var remembered);
            if (remembered == null || remembered.hidden) remembered = pin;
            count = selected = 0;
            foreach (var stop in page.stops)
            {
                if (stop.hidden) continue;
                if (stop == remembered) selected = count;
                var slot = slots[count++];
                slot.stop = stop;
                slot.label.text = stop.label;
                var marker = slot.marker.rectTransform;
                slot.hit.raycastTarget = IsExpanded;
                slot.hit.rectTransform.anchoredPosition = Project(stop.position);
                marker.localRotation = Quaternion.Euler(0, 0, stop.IsExit ? 45 : 0);
            }
            for (int i = 0; i < slots.Count; i++)
            {
                slots[i].row.gameObject.SetActive(i < count);
                slots[i].hit.gameObject.SetActive(i < count);
            }
            scroll.content.sizeDelta = new Vector2(304, count * RowHeight);
            UpdatePin();
            Highlight();
            RevealSelection();
        }

        void Select(int index)
        {
            selected = index;
            selections[viewed] = slots[index].stop;
            Highlight();
        }

        void Highlight()
        {
            hint.text = count > 0 ? slots[selected].stop.label : "No stops marked";
            for (int i = 0; i < count; i++)
            {
                var slot = slots[i];
                bool locked = slot.stop == pin;
                bool focused = IsExpanded && i == selected;
                slot.row.color = locked ? Red : focused ? Gold : Cream;
                slot.label.color = locked ? Cream : Ink;
                slot.marker.color = locked ? Red : focused ? Gold : Ink;
                float scale = IsExpanded ? 1 : .45f;
                slot.marker.transform.localScale = Vector3.one * scale * (locked || focused ? 1.3f : 1);
            }
        }

        void RevealSelection()
        {
            if (!IsExpanded) return;
            scroll.StopMovement();
            float limit = Mathf.Max(0, scroll.content.rect.height - scroll.viewport.rect.height);
            scroll.content.anchoredPosition = Vector2.up * Mathf.Clamp((selected - 2) * RowHeight, 0, limit);
        }

        void TogglePin()
        {
            if (count > 0) Pin(slots[selected].stop == pin ? null : slots[selected].stop.id);
        }

        void Update()
        {
            var k = Keyboard.current;
            if (!IsExpanded || !root.gameObject.activeSelf || k == null) return;
            int horizontal = k.leftArrowKey.wasPressedThisFrame ? -1 : k.rightArrowKey.wasPressedThisFrame ? 1 : 0;
            int vertical = k.upArrowKey.wasPressedThisFrame ? -1 : k.downArrowKey.wasPressedThisFrame ? 1 : 0;
            if (horizontal != 0)
            {
                var districts = nav.districts;
                int index = districts.IndexOf(nav.Exterior(viewed));
                Browse(districts[(index + horizontal + districts.Count) % districts.Count]);
            }
            else if (vertical != 0 && count > 0)
            {
                Select((selected + vertical + count) % count);
                RevealSelection();
            }
            else if (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame) TogglePin();
        }

        void LateUpdate()
        {
            if (!root || !root.gameObject.activeSelf) return;
            if (IsExpanded)
            {
                var size = root.rect.size;
                board.localScale = Vector3.one * Mathf.Min(1, Mathf.Min(size.x / 1154, size.y / 632));
            }
            Vector2 position = player.position;
            courier.anchoredPosition = Project(position);
            var leg = nav.Route(position, pin);
            bool guiding = leg.HasValue && !leg.Value.arrived;
            bool draw = guiding && Page == nav.Current;
            route.enabled = draw;
            waypoint.gameObject.SetActive(draw && leg.Value.waypoint != pin.position);
            if (draw)
            {
                var path = leg.Value;
                waypoint.anchoredPosition = Project(path.waypoint);
                route.Draw(courier.anchoredPosition, waypoint.anchoredPosition,
                    Project(path.farBank ?? path.waypoint), Project(path.end), IsExpanded);
            }
            if (!IsExpanded && leg.HasValue) Guide(position, leg.Value);
        }

        void Guide(Vector2 from, TownMapLeg leg)
        {
            int meters = leg.arrived ? 0 : Mathf.CeilToInt(leg.distance);
            if (meters != lastDistance || leg.label != lastLabel)
            {
                lastDistance = meters;
                lastLabel = leg.label;
                edgeDistance.text = meters + " m";
                distance.text = leg.arrived ? "Destination reached" : leg.label == pin.label ?
                    edgeDistance.text : edgeDistance.text + "  ·  " + leg.label;
            }
            compass.gameObject.SetActive(!leg.arrived);
            edge.gameObject.SetActive(!leg.arrived && leg.distance > 4.5f);
            if (leg.arrived) return;
            Vector2 direction = (leg.waypoint - from).normalized;
            compass.localRotation = Rotation(direction);
            float pulse = Mathf.Max(0, 1 - (Time.unscaledTime - pinTime) * 2);
            compass.localScale = Vector3.one * (1 + pulse * .3f);
            if (!edge.gameObject.activeSelf) return;

            // Point to the target inside the camera, or to the next turn at the screen edge.
            Vector2 viewport = lens.WorldToViewportPoint(new Vector3(leg.waypoint.x, leg.waypoint.y, player.position.z));
            Vector2 size = root.rect.size;
            Vector2 target = (viewport - Mid) * size;
            bool visible = new Rect(.05f, .14f, .9f, .73f).Contains(viewport);
            float x = (size.x / 2 - 43) / Mathf.Max(.001f, Mathf.Abs(direction.x));
            float y = (size.y / 2 - (direction.y > 0 ? 64 : 112)) / Mathf.Max(.001f, Mathf.Abs(direction.y));
            Vector2 card = visible ? target + Vector2.up * Mathf.Min(115, size.y * .16f) : direction * Mathf.Min(x, y);
            card.y = Mathf.Min(card.y, size.y / 2 - (Mathf.Abs(card.x) > size.x / 2 - 250 ? 211 : 45));
            edge.anchoredPosition = card;
            needle.localRotation = Rotation(visible ? target - card : direction);
        }

        static Quaternion Rotation(Vector2 direction) =>
            Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);

        void OnDestroy()
        {
            if (root) Destroy(root.gameObject);
        }
    }
}
