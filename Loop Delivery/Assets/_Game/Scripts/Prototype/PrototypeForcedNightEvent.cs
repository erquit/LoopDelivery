using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Prototype-only scripted event:
// 1. After completing all deliveries and reporting to the Boss, skips to 23:00, hides daytime NPCs,
//    spawns the mysterious NightStranger outside the Depot, and darkens the town.
// 2. As midnight approaches (23:45 -> 00:00), black-violet fog rolls across the screen, engulfs the
//    player in pitch black, plays the Courier's inner monologue, flashes, resets the loop to 07:00,
//    and plays a wake-up realization once back inside the Depot.
public class PrototypeForcedNightEvent : MonoBehaviour
{
    public static bool IsSequenceActive { get; private set; }
    private static bool hasPlayedFirstDayIntro;
    private static bool pendingWakeUpDialogue;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void ResetSessionFlags()
    {
        IsSequenceActive = false;
        hasPlayedFirstDayIntro = false;
        pendingWakeUpDialogue = false;
    }

    [Header("Forced Time Skip")]
    [SerializeField] private uint targetHour = 23;
    [SerializeField] private uint targetMinute = 0;
    [Tooltip("Fallback outside-depot teleport position if no DepotDoor exists in the scene.")]
    [SerializeField] private Vector2 fallbackOutsidePosition = new Vector2(-2.5f, -22.9f);

    [Header("Transition Timing")]
    [SerializeField, Min(0.05f)] private float fadeOutDuration = 0.45f;
    [SerializeField, Min(0f)] private float holdBlackDuration = 0.25f;
    [SerializeField, Min(0.05f)] private float fadeInDuration = 0.55f;

    [Header("Night Atmosphere Overlay")]
    [Tooltip("Midnight indigo-violet tint drawn over the world (below HUD canvases).")]
    [SerializeField] private Color nightOverlayColor = new Color32(14, 16, 44, 165);
    [Tooltip("Brighter subtle glow around screen center so the courier remains legible at night.")]
    [SerializeField, Range(0f, 1f)] private float centerVisibility = 0.35f;
    [SerializeField] private int overlaySortingOrder = 5;

    [Header("Night NPC Swap")]
    [Tooltip("Hide all daytime Boss & BuildingDoor NPCs once the clock jumps to night.")]
    [SerializeField] private bool hideDaytimeNpcsAtNight = true;
    [Tooltip("Mysterious night NPC activated just outside the Depot at 23:00.")]
    [SerializeField] private GameObject nightStrangerObject;

    [Header("Intro & Loop Monologues (Editable DialogueDataSO Assets)")]
    [Tooltip("Played once when starting Loop 1 inside the Depot.")]
    [SerializeField] private DialogueDataSO firstDayIntroMonologue;
    [Tooltip("In-game minute past 23:00 when subtle fog wisps begin creeping in (default 23:45).")]
    [SerializeField, Range(0, 59)] private uint fogCreepMinute = 45;
    [SerializeField, Min(0.4f)] private float fogEngulfDuration = 1.8f;
    [SerializeField] private int fogSortingOrder = 28;
    [Tooltip("Played in the pitch black right after the fog swallows Oakhaven.")]
    [SerializeField] private DialogueDataSO blackoutMonologue;
    [Tooltip("Played right after waking up back at 07:00 inside the Depot.")]
    [SerializeField] private DialogueDataSO wakeUpMonologue;

    private readonly HashSet<BossNPC> bosses = new();
    private bool hasTriggeredNightSkip;
    private bool hasTriggeredMidnightFog;
    private bool isNightActive;

    private GameObject nightOverlayCanvas;
    private Texture2D vignetteTexture;

    private GameObject fogCanvas;
    private RawImage fogLayerA;
    private RawImage fogLayerB;
    private Image blackoutImage;
    private Image flashImage;
    private Texture2D fogNoiseTexture;
    private float currentFogIntensity;

    private void Start()
    {
        if (nightStrangerObject != null && !hasTriggeredNightSkip)
            nightStrangerObject.SetActive(false);

        if (GlobalClockManager.Instance != null)
            GlobalClockManager.Instance.SubscribeToGameTime(new GameTime(24, 0, 0), TriggerMidnightFogSequence);

        if (pendingWakeUpDialogue)
        {
            pendingWakeUpDialogue = false;
            StartCoroutine(PlayMonologueAfterFadeRoutine(wakeUpMonologue));
        }
        else if (!hasPlayedFirstDayIntro && firstDayIntroMonologue != null)
        {
            hasPlayedFirstDayIntro = true;
            StartCoroutine(PlayMonologueAfterFadeRoutine(firstDayIntroMonologue));
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += RegisterBosses;
        SceneManager.sceneUnloaded += ForgetUnloadedBosses;
        for (int i = 0; i < SceneManager.sceneCount; i++)
            RegisterBosses(SceneManager.GetSceneAt(i), LoadSceneMode.Additive);
    }

    private void RegisterBosses(Scene scene, LoadSceneMode mode)
    {
        if (!scene.isLoaded) return;
        foreach (GameObject root in scene.GetRootGameObjects())
            foreach (BossNPC boss in root.GetComponentsInChildren<BossNPC>(true))
                if (bosses.Add(boss))
                    boss.OnShiftCompleted += HandleShiftCompleted;
    }

    private void ForgetUnloadedBosses(Scene scene) => bosses.RemoveWhere(boss => boss == null);

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= RegisterBosses;
        SceneManager.sceneUnloaded -= ForgetUnloadedBosses;
        foreach (BossNPC boss in bosses)
            if (boss != null)
                boss.OnShiftCompleted -= HandleShiftCompleted;
        bosses.Clear();
    }

    private void OnDestroy()
    {
        IsSequenceActive = false;
        if (GlobalClockManager.Instance != null)
            GlobalClockManager.Instance.UnsubscribeFromGameTime(new GameTime(24, 0, 0), TriggerMidnightFogSequence);
        if (nightOverlayCanvas != null) Destroy(nightOverlayCanvas);
        if (vignetteTexture != null) Destroy(vignetteTexture);
        if (fogCanvas != null) Destroy(fogCanvas);
        if (fogNoiseTexture != null) Destroy(fogNoiseTexture);
    }

    private void Update()
    {
        if (!isNightActive) return;

        // Subtle creeping fog between 23:45 and 23:59 before midnight hits.
        if (!hasTriggeredMidnightFog && GlobalClockManager.Instance != null)
        {
            uint now = GlobalClockManager.Instance.GetCurrentGameTimeInSeconds();
            uint creepStart = 23u * 3600u + fogCreepMinute * 60u;
            uint midnight = 24u * 3600u;
            if (now >= creepStart && midnight > creepStart)
            {
                float t = Mathf.Clamp01((now - creepStart) / (float)(midnight - creepStart));
                EnsureFogOverlay();
                SetFogVisuals(t * 0.42f, 0f);
            }
        }

        // Scroll swirling fog layers continuously when visible.
        if (fogLayerA != null && fogLayerB != null && currentFogIntensity > 0.001f)
        {
            float dt = Time.unscaledDeltaTime;
            Rect uvA = fogLayerA.uvRect;
            uvA.x = (uvA.x + dt * 0.055f) % 1f;
            uvA.y = (uvA.y - dt * 0.025f + 1f) % 1f;
            fogLayerA.uvRect = uvA;

            Rect uvB = fogLayerB.uvRect;
            uvB.x = (uvB.x - dt * 0.08f + 1f) % 1f;
            uvB.y = (uvB.y + dt * 0.035f) % 1f;
            fogLayerB.uvRect = uvB;
        }
    }

    private void HandleShiftCompleted(GameObject interactor) => TriggerNightSkip(interactor);

    public bool TriggerNightSkip(GameObject interactor)
    {
        if (hasTriggeredNightSkip || interactor == null || GameManager.isResetting) return false;
        GlobalClockManager clock = GlobalClockManager.Instance;
        if (clock == null) return false;

        uint targetSeconds = targetHour * 3600 + targetMinute * 60;
        if (clock.GetCurrentGameTimeInSeconds() >= targetSeconds || targetSeconds > clock.gameClockEndHour * 3600)
            return false;

        hasTriggeredNightSkip = true;
        StartCoroutine(ForcedNightSequence(interactor, targetSeconds));
        return true;
    }

    private IEnumerator ForcedNightSequence(GameObject interactor, uint targetSeconds)
    {
        // Let DeliveryDialogue open the Boss's completion dialogue on this frame, then wait until closed.
        yield return null;
        DialogueController dialogue = FindFirstObjectByType<DialogueController>();
        while (dialogue != null && dialogue.IsOpen)
            yield return null;

        if (GameManager.isResetting || GlobalClockManager.Instance == null)
            yield break;

        if (GlobalClockManager.Instance.GetCurrentGameTimeInSeconds() >= targetSeconds)
            yield break;

        IsSequenceActive = true;
        Time.timeScale = 0f;
        PlayerInput playerInput = interactor != null ? interactor.GetComponent<PlayerInput>() : null;
        bool reenableInput = playerInput != null && playerInput.enabled;
        if (reenableInput)
            playerInput.enabled = false;

        Rigidbody2D rb = interactor != null ? interactor.GetComponent<Rigidbody2D>() : null;
        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        ScreenFader fader = ScreenFader.Instance != null
            ? ScreenFader.Instance
            : FindFirstObjectByType<ScreenFader>();

        if (fader != null)
            yield return fader.FadeOut(fadeOutDuration);

        // The jump bypasses the morning recap and other intermediate clock events.
        GlobalClockManager clock = GlobalClockManager.Instance;
        clock.TryAdvanceTo(targetSeconds, skipIntermediateEvents: true);

        PostOffice postOffice = FindFirstObjectByType<PostOffice>();
        if (postOffice != null)
            yield return postOffice.CloseForTheNight();
        else
            MoveOutsideLegacyDepot(interactor, rb);

        if (hideDaytimeNpcsAtNight)
            HideDaytimeNpcs();
        if (nightStrangerObject != null)
            nightStrangerObject.SetActive(true);

        ShowNightOverlay();
        isNightActive = true;

        if (holdBlackDuration > 0f)
            yield return new WaitForSecondsRealtime(holdBlackDuration);
        if (fader != null)
            yield return fader.FadeIn(fadeInDuration);

        if (reenableInput && playerInput != null)
            playerInput.enabled = true;
        clock.StartClock();
        Time.timeScale = 1f;
        IsSequenceActive = false;
        TaskManager.EnsureInstance().AddOrUpdateTask("night_stranger",
            "Speak to the stranger outside",
            "Talk to the mysterious figure waiting outside the Post Office before midnight.");
        Debug.Log($"ForcedNightPrototypeEvent: skipped to {targetHour:D2}:{targetMinute:D2}, teleported outside depot, and enabled night atmosphere.");
    }

    private void MoveOutsideLegacyDepot(GameObject interactor, Rigidbody2D rb)
    {
        DepotDoor depotDoor = FindFirstObjectByType<DepotDoor>();
        Vector2 outsidePos = depotDoor != null ? depotDoor.OutsideWorldPosition : fallbackOutsidePosition;

        if (interactor != null)
        {
            interactor.transform.position = new Vector3(outsidePos.x, outsidePos.y, interactor.transform.position.z);
            if (rb != null)
            {
                rb.position = outsidePos;
                rb.linearVelocity = Vector2.zero;
            }
        }

        CameraFollow2D cam = FindFirstObjectByType<CameraFollow2D>();
        if (cam != null)
            cam.SnapToTarget();
    }

    private void TriggerMidnightFogSequence()
    {
        if (hasTriggeredMidnightFog || GameManager.isResetting) return;
        hasTriggeredMidnightFog = true;
        StartCoroutine(MidnightFogAndResetRoutine());
    }

    private IEnumerator MidnightFogAndResetRoutine()
    {
        IsSequenceActive = true;
        if (GlobalClockManager.Instance != null)
            GlobalClockManager.Instance.StopClock(false);

        GameObject playerObj = GameObject.FindWithTag("Player");
        PlayerInput playerInput = playerObj != null ? playerObj.GetComponent<PlayerInput>() : null;
        bool reenableInput = playerInput != null && playerInput.enabled;
        if (reenableInput)
            playerInput.enabled = false;

        Rigidbody2D rb = playerObj != null ? playerObj.GetComponent<Rigidbody2D>() : null;
        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        EnsureFogOverlay();

        // 1. Dramatic rolling black-violet fog engulfs the screen into pitch black.
        float startFog = currentFogIntensity;
        for (float t = 0f; t < fogEngulfDuration; t += Time.unscaledDeltaTime)
        {
            float p = Mathf.Clamp01(t / fogEngulfDuration);
            float eased = p * p * (3f - 2f * p);
            float fogAlpha = Mathf.Lerp(startFog, 1f, eased);
            float blackAlpha = Mathf.SmoothStep(0.35f, 1f, p);
            SetFogVisuals(fogAlpha, blackAlpha);
            yield return null;
        }
        SetFogVisuals(1f, 1f);

        yield return new WaitForSecondsRealtime(0.45f);

        // 2. Courier's inner monologue in the pitch black (DialogueCanvas sorts at 30 > fog at 28).
        DialogueController dialogue = FindFirstObjectByType<DialogueController>();
        if (dialogue != null && blackoutMonologue != null &&
            blackoutMonologue.lines != null && blackoutMonologue.lines.Length > 0)
        {
            if (Time.timeScale <= 0f)
                Time.timeScale = 1f;

            if (dialogue.TryStart(blackoutMonologue, playerObj))
            {
                while (dialogue != null && dialogue.IsOpen)
                    yield return null;
            }
        }

        // 3. Sudden "BOOM!" time-snap flash right as the courier realizes what's happening.
        if (flashImage != null)
        {
            for (float t = 0f; t < 0.12f; t += Time.unscaledDeltaTime)
            {
                flashImage.color = new Color(0.95f, 0.90f, 1f, Mathf.Lerp(0f, 0.95f, t / 0.12f));
                yield return null;
            }
            flashImage.color = new Color(0.95f, 0.90f, 1f, 0.95f);
            yield return new WaitForSecondsRealtime(0.08f);
            for (float t = 0f; t < 0.2f; t += Time.unscaledDeltaTime)
            {
                flashImage.color = new Color(0.95f, 0.90f, 1f, Mathf.Lerp(0.95f, 0f, t / 0.2f));
                yield return null;
            }
            flashImage.color = new Color(1f, 1f, 1f, 0f);
        }

        // Flag wake-up realization dialogue for the freshly reloaded 07:00 loop.
        pendingWakeUpDialogue = wakeUpMonologue != null;

        if (reenableInput && playerInput != null)
            playerInput.enabled = true;

        IsSequenceActive = false;

        if (GameManager.Instance != null)
            GameManager.Instance.ResetGameLoop();
    }

    private IEnumerator PlayMonologueAfterFadeRoutine(DialogueDataSO data)
    {
        if (data == null || data.lines == null || data.lines.Length == 0)
            yield break;

        // Wait until any loop reset fade-in completes.
        while (GameManager.isResetting)
            yield return null;

        yield return new WaitForSecondsRealtime(0.3f);

        GameObject playerObj = GameObject.FindWithTag("Player");
        DialogueController dialogue = FindFirstObjectByType<DialogueController>();
        if (dialogue != null && !dialogue.IsOpen && Time.timeScale > 0f)
            dialogue.TryStart(data, playerObj);
    }

    private void HideDaytimeNpcs()
    {
        foreach (BossNPC boss in FindObjectsByType<BossNPC>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            if (boss != null && boss.gameObject != nightStrangerObject)
                boss.gameObject.SetActive(false);
        }

        foreach (BuildingDoor door in FindObjectsByType<BuildingDoor>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            if (door != null && door.gameObject != nightStrangerObject)
                door.gameObject.SetActive(false);
        }
    }

    private void ShowNightOverlay()
    {
        if (nightOverlayCanvas != null)
        {
            nightOverlayCanvas.SetActive(true);
            return;
        }

        nightOverlayCanvas = new GameObject("PrototypeNightOverlay", typeof(RectTransform), typeof(Canvas));
        var canvas = nightOverlayCanvas.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = overlaySortingOrder;

        var imgObj = new GameObject("NightTint", typeof(RectTransform), typeof(RawImage));
        imgObj.transform.SetParent(nightOverlayCanvas.transform, false);
        StretchFull((RectTransform)imgObj.transform);

        vignetteTexture = BuildRadialNightTexture(128, centerVisibility);
        var raw = imgObj.GetComponent<RawImage>();
        raw.texture = vignetteTexture;
        raw.color = nightOverlayColor;
        raw.raycastTarget = false;
    }

    private void EnsureFogOverlay()
    {
        if (fogCanvas != null) return;

        fogNoiseTexture = BuildSeamlessFogTexture(128);

        fogCanvas = new GameObject("MidnightFogCanvas", typeof(RectTransform), typeof(Canvas));
        var canvas = fogCanvas.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = fogSortingOrder;

        // Solid blackout layer (behind scrolling wisps, becomes 100% pitch black for monologue)
        var blackObj = new GameObject("Blackout", typeof(RectTransform), typeof(Image));
        blackObj.transform.SetParent(fogCanvas.transform, false);
        StretchFull((RectTransform)blackObj.transform);
        blackoutImage = blackObj.GetComponent<Image>();
        blackoutImage.color = new Color(0.03f, 0.02f, 0.06f, 0f);
        blackoutImage.raycastTarget = false;

        // Swirling deep black-indigo fog layer A
        var layerAObj = new GameObject("FogLayerA", typeof(RectTransform), typeof(RawImage));
        layerAObj.transform.SetParent(fogCanvas.transform, false);
        StretchFull((RectTransform)layerAObj.transform);
        fogLayerA = layerAObj.GetComponent<RawImage>();
        fogLayerA.texture = fogNoiseTexture;
        fogLayerA.uvRect = new Rect(0f, 0f, 2f, 1.2f);
        fogLayerA.color = new Color(0.06f, 0.03f, 0.12f, 0f);
        fogLayerA.raycastTarget = false;

        // Swirling eerie violet fog layer B
        var layerBObj = new GameObject("FogLayerB", typeof(RectTransform), typeof(RawImage));
        layerBObj.transform.SetParent(fogCanvas.transform, false);
        StretchFull((RectTransform)layerBObj.transform);
        fogLayerB = layerBObj.GetComponent<RawImage>();
        fogLayerB.texture = fogNoiseTexture;
        fogLayerB.uvRect = new Rect(0.35f, 0.2f, 1.5f, 1f);
        fogLayerB.color = new Color(0.24f, 0.10f, 0.36f, 0f);
        fogLayerB.raycastTarget = false;

        // Sudden bright flash right before loop reset
        var flashObj = new GameObject("ResetFlash", typeof(RectTransform), typeof(Image));
        flashObj.transform.SetParent(fogCanvas.transform, false);
        StretchFull((RectTransform)flashObj.transform);
        flashImage = flashObj.GetComponent<Image>();
        flashImage.color = new Color(1f, 1f, 1f, 0f);
        flashImage.raycastTarget = false;
    }

    private void SetFogVisuals(float fogIntensity, float blackoutAlpha)
    {
        currentFogIntensity = Mathf.Clamp01(fogIntensity);
        if (blackoutImage != null)
            blackoutImage.color = new Color(0.03f, 0.02f, 0.06f, Mathf.Clamp01(blackoutAlpha));
        if (fogLayerA != null)
            fogLayerA.color = new Color(0.06f, 0.03f, 0.12f, currentFogIntensity * 0.92f);
        if (fogLayerB != null)
            fogLayerB.color = new Color(0.24f, 0.10f, 0.36f, currentFogIntensity * 0.55f);
    }

    private static void StretchFull(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static Texture2D BuildRadialNightTexture(int size, float centerClear)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };

        float half = (size - 1) * 0.5f;
        float minAlpha = Mathf.Clamp01(1f - centerClear);
        var pixels = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            float ny = (y - half) / half;
            for (int x = 0; x < size; x++)
            {
                float nx = (x - half) / half;
                float dist = Mathf.Clamp01(Mathf.Sqrt(nx * nx + ny * ny));
                float alpha = Mathf.Lerp(minAlpha, 1f, Mathf.SmoothStep(0.15f, 0.95f, dist));
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    private static Texture2D BuildSeamlessFogTexture(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Bilinear
        };

        var pixels = new Color[size * size];
        float twoPi = Mathf.PI * 2f;

        // Tileable multi-octave cloud noise via periodic trigonometric harmonics.
        for (int y = 0; y < size; y++)
        {
            float v = (y / (float)size) * twoPi;
            for (int x = 0; x < size; x++)
            {
                float u = (x / (float)size) * twoPi;
                float n =
                    0.45f * Mathf.Sin(u + Mathf.Cos(v)) +
                    0.30f * Mathf.Cos(2f * u - v + 0.7f) +
                    0.18f * Mathf.Sin(3f * u + 2f * v + 1.4f) +
                    0.12f * Mathf.Cos(4f * u - 3f * v + 2.1f);
                float alpha = Mathf.Clamp01(0.55f + 0.45f * n);
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }
}
