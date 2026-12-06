using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class TaskManager : MonoBehaviour
{
    public sealed class TaskEntry
    {
        public string Id;
        public string Title;
        public string Description;
        public bool PersistAcrossLoops;
    }

    private struct ToastMessage
    {
        public string Header;
        public string Detail;
        public Color AccentColor;
    }

    public static TaskManager Instance { get; private set; }

    public event Action OnTasksChanged;

    private readonly List<TaskEntry> activeTasks = new();
    private readonly Queue<ToastMessage> toastQueue = new();

    private Canvas toastCanvas;
    private CanvasGroup toastGroup;
    private RectTransform toastRect;
    private Image toastAccentBar;
    private TMP_Text toastHeaderText;
    private TMP_Text toastDetailText;
    private Coroutine toastRoutine;

    private static readonly Color PanelBg = new Color32(34, 48, 39, 242);
    private static readonly Color BorderColor = new Color32(179, 146, 83, 255);
    private static readonly Color NewTaskAccent = new Color32(226, 174, 72, 255);
    private static readonly Color CompletedAccent = new Color32(126, 196, 134, 255);
    private static readonly Color DetailColor = new Color32(247, 235, 207, 255);

    public IReadOnlyList<TaskEntry> ActiveTasks => activeTasks;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        Instance = null;
    }

    public static TaskManager EnsureInstance()
    {
        if (Instance != null) return Instance;
        var existing = FindFirstObjectByType<TaskManager>();
        if (existing != null)
        {
            Instance = existing;
            return Instance;
        }

        var go = new GameObject("PersistentTaskManager");
        return go.AddComponent<TaskManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        BuildToastOverlay();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public bool HasTask(string id)
    {
        if (string.IsNullOrEmpty(id)) return false;
        return activeTasks.Exists(t => t.Id == id);
    }

    public void AddOrUpdateTask(string id, string title, string description, bool persistAcrossLoops = false, bool notify = true)
    {
        if (string.IsNullOrEmpty(id)) return;

        TaskEntry existing = activeTasks.Find(t => t.Id == id);
        if (existing != null)
        {
            bool changed = existing.Title != title || existing.Description != description || existing.PersistAcrossLoops != persistAcrossLoops;
            existing.Title = title;
            existing.Description = description;
            existing.PersistAcrossLoops = existing.PersistAcrossLoops || persistAcrossLoops;
            if (changed) OnTasksChanged?.Invoke();
            return;
        }

        activeTasks.Add(new TaskEntry
        {
            Id = id,
            Title = title,
            Description = description,
            PersistAcrossLoops = persistAcrossLoops
        });

        OnTasksChanged?.Invoke();

        if (notify)
        {
            EnqueueToast("NEW TASK  ·  CHECK YOUR NOTEBOOK [TAB]", title, NewTaskAccent);
        }
    }

    public void CompleteTask(string id, bool notify = true)
    {
        if (string.IsNullOrEmpty(id)) return;
        int idx = activeTasks.FindIndex(t => t.Id == id);
        if (idx < 0) return;

        TaskEntry removed = activeTasks[idx];
        activeTasks.RemoveAt(idx);
        OnTasksChanged?.Invoke();

        if (notify)
        {
            EnqueueToast("TASK COMPLETED  ·  NOTEBOOK UPDATED", removed.Title, CompletedAccent);
        }
    }

    public void ResetForNewLoop()
    {
        int removed = activeTasks.RemoveAll(t => !t.PersistAcrossLoops);
        toastQueue.Clear();
        if (toastRoutine != null)
        {
            StopCoroutine(toastRoutine);
            toastRoutine = null;
        }
        if (toastGroup != null)
            toastGroup.alpha = 0f;

        if (removed > 0)
            OnTasksChanged?.Invoke();
    }

    private void EnqueueToast(string header, string detail, Color accent)
    {
        toastQueue.Enqueue(new ToastMessage
        {
            Header = header,
            Detail = detail,
            AccentColor = accent
        });

        if (toastRoutine == null)
            toastRoutine = StartCoroutine(RunToastQueue());
    }

    private IEnumerator RunToastQueue()
    {
        while (toastQueue.Count > 0)
        {
            ToastMessage msg = toastQueue.Dequeue();
            if (toastCanvas == null) BuildToastOverlay();

            toastHeaderText.text = msg.Header;
            toastHeaderText.color = msg.AccentColor;
            toastDetailText.text = msg.Detail;
            toastAccentBar.color = msg.AccentColor;

            const float hiddenY = 26f;
            const float shownY = -20f;
            const float fadeIn = 0.22f;
            const float hold = 2.85f;
            const float fadeOut = 0.35f;

            float t = 0f;
            while (t < fadeIn)
            {
                t += Time.unscaledDeltaTime;
                float u = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / fadeIn));
                toastGroup.alpha = u;
                toastRect.anchoredPosition = new Vector2(0f, Mathf.Lerp(hiddenY, shownY, u));
                yield return null;
            }

            toastGroup.alpha = 1f;
            toastRect.anchoredPosition = new Vector2(0f, shownY);

            float waited = 0f;
            while (waited < hold)
            {
                waited += Time.unscaledDeltaTime;
                // Shorten wait slightly if another toast is queued right behind.
                if (toastQueue.Count > 0 && waited >= 1.6f) break;
                yield return null;
            }

            t = 0f;
            while (t < fadeOut)
            {
                t += Time.unscaledDeltaTime;
                float u = Mathf.Clamp01(t / fadeOut);
                toastGroup.alpha = 1f - u;
                toastRect.anchoredPosition = new Vector2(0f, Mathf.Lerp(shownY, hiddenY * 0.5f, u));
                yield return null;
            }

            toastGroup.alpha = 0f;
        }

        toastRoutine = null;
    }

    private void BuildToastOverlay()
    {
        var canvasGo = new GameObject("TaskNotificationCanvas");
        canvasGo.transform.SetParent(transform, false);

        toastCanvas = canvasGo.AddComponent<Canvas>();
        toastCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        toastCanvas.sortingOrder = 95;

        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        var panelGo = new GameObject("ToastBanner");
        panelGo.transform.SetParent(canvasGo.transform, false);

        toastRect = panelGo.AddComponent<RectTransform>();
        toastRect.anchorMin = new Vector2(0.5f, 1f);
        toastRect.anchorMax = new Vector2(0.5f, 1f);
        toastRect.pivot = new Vector2(0.5f, 1f);
        toastRect.sizeDelta = new Vector2(460f, 64f);
        toastRect.anchoredPosition = new Vector2(0f, 26f);

        toastGroup = panelGo.AddComponent<CanvasGroup>();
        toastGroup.alpha = 0f;
        toastGroup.blocksRaycasts = false;
        toastGroup.interactable = false;

        var bg = panelGo.AddComponent<Image>();
        bg.color = PanelBg;
        bg.raycastTarget = false;

        var outline = panelGo.AddComponent<Outline>();
        outline.effectColor = BorderColor;
        outline.effectDistance = new Vector2(2f, -2f);

        var accentGo = new GameObject("AccentBar");
        accentGo.transform.SetParent(panelGo.transform, false);
        var accentRect = accentGo.AddComponent<RectTransform>();
        accentRect.anchorMin = new Vector2(0f, 0f);
        accentRect.anchorMax = new Vector2(0f, 1f);
        accentRect.pivot = new Vector2(0f, 0.5f);
        accentRect.sizeDelta = new Vector2(6f, 0f);
        accentRect.anchoredPosition = Vector2.zero;
        toastAccentBar = accentGo.AddComponent<Image>();
        toastAccentBar.color = NewTaskAccent;
        toastAccentBar.raycastTarget = false;

        TMP_FontAsset uiFont = ResolveUiFont();

        var headerGo = new GameObject("Header");
        headerGo.transform.SetParent(panelGo.transform, false);
        var headerRect = headerGo.AddComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0f, 0.52f);
        headerRect.anchorMax = new Vector2(1f, 0.94f);
        headerRect.offsetMin = new Vector2(18f, 0f);
        headerRect.offsetMax = new Vector2(-14f, 0f);
        toastHeaderText = headerGo.AddComponent<TextMeshProUGUI>();
        if (uiFont != null) toastHeaderText.font = uiFont;
        toastHeaderText.fontSize = 15f;
        toastHeaderText.fontStyle = FontStyles.Bold;
        toastHeaderText.alignment = TextAlignmentOptions.MidlineLeft;
        toastHeaderText.raycastTarget = false;

        var detailGo = new GameObject("Detail");
        detailGo.transform.SetParent(panelGo.transform, false);
        var detailRect = detailGo.AddComponent<RectTransform>();
        detailRect.anchorMin = new Vector2(0f, 0.08f);
        detailRect.anchorMax = new Vector2(1f, 0.54f);
        detailRect.offsetMin = new Vector2(18f, 0f);
        detailRect.offsetMax = new Vector2(-14f, 0f);
        toastDetailText = detailGo.AddComponent<TextMeshProUGUI>();
        if (uiFont != null) toastDetailText.font = uiFont;
        toastDetailText.fontSize = 19f;
        toastDetailText.color = DetailColor;
        toastDetailText.alignment = TextAlignmentOptions.MidlineLeft;
        toastDetailText.enableAutoSizing = true;
        toastDetailText.fontSizeMin = 14f;
        toastDetailText.fontSizeMax = 19f;
        toastDetailText.raycastTarget = false;
    }

    private static TMP_FontAsset ResolveUiFont()
    {
        var tabMenu = FindFirstObjectByType<TabMenu>(FindObjectsInactive.Include);
        if (tabMenu != null)
        {
            var existingText = tabMenu.GetComponentInChildren<TMP_Text>(true);
            if (existingText != null && existingText.font != null)
                return existingText.font;
        }
        return TMP_Settings.defaultFontAsset;
    }
}
