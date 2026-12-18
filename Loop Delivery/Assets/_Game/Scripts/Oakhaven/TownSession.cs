using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static Oakhaven.PaperUI;

namespace Oakhaven
{
    /// <summary>
    /// Main owns a single courier, camera, clock and HUD. Its square is a sibling of this host.
    /// Visiting a room or another district streams only that scene's TownZone and keeps Main loaded.
    /// </summary>
    [DefaultExecutionOrder(-20)]
    public sealed class TownSession : MonoBehaviour
    {
        public static TownSession Current { get; private set; }
        public TownSettings settings;
        public TownZone square;
        public PlayerController player;
        public CameraFollow2D follow;
        public GlobalClockManager clock;
        public PauseMenuController pause;
        public TownMapUI map;
        public RectTransform canvas;
        public TownZone Zone { get; private set; }
        public bool Travelling { get; private set; }
        public bool Modal { get; private set; }
        public bool Occupied => Travelling || Modal || map.IsExpanded;
        public bool Paused => pause && pause.IsOpen;
        public bool MapAvailable => AllowMap == null || AllowMap();
        public TownPoint Target => Zone.Nearest(player.transform.position, player.Facing);
        public event Action<TownZone> Entered;
        public Func<TownPoint, bool> Interaction;
        public Func<TownPoint, string> Prompt;
        public event Action<bool> MapChanged;
        public event Action<string> Leaving;
        public Func<bool> AllowMap;

        Camera lens;
        Rigidbody2D body;
        SortingGroup depth;
        RectTransform promptCard;
        TextMeshProUGUI prompt;
        int lastInput;
        public bool InputReady => Time.frameCount > lastInput;
        public void Consume() => lastInput = Time.frameCount;

        void Awake()
        {
            Current = this;
            Zone = square;
            lens = follow.GetComponent<Camera>();
            body = player.GetComponent<Rigidbody2D>();
            depth = player.GetComponent<SortingGroup>();
            player.TuneMovement(settings.walk, settings.skate, settings.cycle);
            player.GetComponent<PlayerInteractor>().TownInteraction = Use;
            var ui = new PaperUI(settings);
            promptCard = Box(canvas, "Key caption", 0, 0, 180, 26, Mid, Bottom);
            Paint(promptCard, new Color32(27,44,40,229));
            prompt = ui.Label(promptCard, "Action", 0, 0, 280, 25, "", 16, Cream, false, TextAlignmentOptions.Center);
            prompt.rectTransform.anchorMin = prompt.rectTransform.anchorMax = prompt.rectTransform.pivot = Mid;
            promptCard.gameObject.SetActive(false);

            // Never mutate editor assets with a run's discoveries.
            var pages = settings.pages.Select(page => new TownMapPage
            {
                id = page.id, title = page.title, map = page.map, art = page.map.art,
                stops = page.map.stops.Select(s => new TownMapStop
                { id = s.id, label = s.label, leadsTo = s.leadsTo, position = s.position, hidden = s.hidden }).ToArray()
            }).ToArray();
            map.Initialize(canvas, settings.body, settings.heading, settings.courier, settings.paper,
                player.transform, pages);
            map.SetWorldCamera(lens);
            map.OpenRequested += OpenMap;
            map.CloseRequested += CloseMap;
        }

        void Start()
        {
            // Unity can restore Main and one or more rooms together. They share the
            // same coordinates, so hide both the art and collisions until we enter.
            if (SceneManager.sceneCount > 1)
            {
                SceneManager.SetActiveScene(gameObject.scene);
                foreach (var zone in FindObjectsByType<TownZone>(FindObjectsSortMode.None))
                    if (zone != square) zone.gameObject.SetActive(false);
            }
            clock.StopClock(false);
            Activate(square, "DepotArrival");
        }

        void OnDestroy()
        {
            if (Current == this) Current = null;
        }

        public void OpenMap()
        {
            if (Occupied || Paused || (AllowMap != null && !AllowMap())) return;
            map.Show(true);
            Reconcile();
            MapChanged?.Invoke(true);
        }

        public void CloseMap()
        {
            if (!map.IsExpanded) return;
            map.Show(false);
            Reconcile();
            MapChanged?.Invoke(false);
        }

        public void SetModal(bool open)
        {
            Modal = open;
            Reconcile();
        }

        void Reconcile()
        {
            Consume();
            Time.timeScale = Occupied || Paused ? 0f : 1f;
            map.SetVisible(!Modal && !Travelling && MapAvailable);
            if (Occupied) promptCard.gameObject.SetActive(false);
        }

        void Update()
        {
            if (Paused || Travelling || Modal || !InputReady || Keyboard.current == null) return;
            var k = Keyboard.current;
            if (map.IsExpanded)
            {
                if (k.mKey.wasPressedThisFrame || k.escapeKey.wasPressedThisFrame) CloseMap();
            }
            else if (k.mKey.wasPressedThisFrame) OpenMap();
        }

        void LateUpdate()
        {
            depth.sortingOrder = StreetDepth.Order(player.transform.position.y) + 1;
            var target = Occupied || Paused || !Zone ? null : Target;
            // Familiar conversations retain just the original E. Show a short caption for a route or special action.
            string description = target ? Prompt?.Invoke(target) ?? target.verb : null;
            if (description != null && description.StartsWith("Talk to ", StringComparison.Ordinal)) description = null;
            bool show = !string.IsNullOrEmpty(description);
            if (promptCard.gameObject.activeSelf != show) promptCard.gameObject.SetActive(show);
            if (show && prompt.text != description)
            {
                prompt.text = description;
                promptCard.sizeDelta = new Vector2(Mathf.Ceil(prompt.GetPreferredValues(description).x) + 18f, 26f);
            }
        }

        public void PositionKeyCaption(Vector2 world)
        {
            if (!promptCard.gameObject.activeSelf) return;
            var viewport = lens.WorldToViewportPoint(world + Vector2.up * .5f);
            Vector2 size = canvas.rect.size;
            Vector2 limit = (size - promptCard.sizeDelta) * .5f - Vector2.one * 8;
            promptCard.anchoredPosition = new Vector2(
                Mathf.Clamp((viewport.x - .5f) * size.x, -limit.x, limit.x),
                Mathf.Clamp((viewport.y - .5f) * size.y, -limit.y, limit.y - 14f));
        }

        void Use()
        {
            if (Occupied || Paused || !InputReady) return;
            var target = Target;
            if (!target) return;
            Consume();
            if (Interaction != null && Interaction(target)) return;
            if (target.IsExit) Travel(target.leadsTo, target.arrival);
        }

        public void Travel(string destination, string arrival, Action onArrival = null)
        {
            if (Travelling) return;
            StartCoroutine(Cross(destination, arrival, onArrival, true));
        }

        // A story transition owns its own opaque frame. Loading under it avoids a second fade.
        public IEnumerator MatchCut(string destination, string arrival) =>
            Cross(destination, arrival, null, false);

        IEnumerator Cross(string destination, string arrival, Action onArrival, bool fade)
        {
            Travelling = true;
            Leaving?.Invoke(destination);
            Reconcile();
            if (clock.IsClockRunning) clock.StopClock(false);
            var fader = fade ? ScreenFader.Instance : null;
            if (fader) yield return fader.FadeOut(settings.fadeSeconds);
            if (Zone.id != destination)
            {
                var old = Zone;
                if (old == square) square.gameObject.SetActive(false);
                else yield return SceneManager.UnloadSceneAsync(old.gameObject.scene);
                if (destination == square.id) Zone = square;
                else
                {
                    // Reuse a room already open at startup. Loading a second copy
                    // would leave the first one on the street when we unload it.
                    var scene = SceneManager.GetSceneByName(destination);
                    if (!scene.IsValid() || !scene.isLoaded)
                    {
                        yield return SceneManager.LoadSceneAsync(destination, LoadSceneMode.Additive);
                        scene = SceneManager.GetSceneByName(destination);
                    }
                    Zone = scene.GetRootGameObjects()
                        .Select(obj => obj.GetComponent<TownZone>()).First(obj => obj);
                }
                Zone.gameObject.SetActive(true);
            }
            Activate(Zone, arrival);
            onArrival?.Invoke();
            if (fader) yield return fader.FadeIn(settings.fadeSeconds);
            Travelling = false;
            Reconcile();
        }

        void Activate(TownZone zone, string arrival)
        {
            player.RidesAllowed = !zone.interior;
            if (zone.interior) player.DismountTransport();
            follow.Configure(player.transform, zone.bounds);
            Relocate(zone.Find(arrival).Position);
            map.SetLocation(zone.id);
            if (zone.scenery) zone.scenery.Refresh(settings.start, false, false, false, false, false, false, false);
            Entered?.Invoke(zone);
        }

        public void Relocate(Vector2 position)
        {
            body.linearVelocity = Vector2.zero;
            body.position = position;
            player.transform.position = position;
            Physics2D.SyncTransforms();
            follow.SnapToTarget();
        }
    }
}
