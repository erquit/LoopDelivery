using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class TasksTabPage : MonoBehaviour
{
    [SerializeField] private TMP_FontAsset uiFont;

    private RectTransform listContainer;
    internal System.Collections.Generic.IReadOnlyList<TaskManager.TaskEntry> RouteTasks { get; set; }

    internal void ScrollRoute(int direction)
    {
        if (!listContainer) return;
        var scroll = listContainer.GetComponentInParent<ScrollRect>();
        float travel = listContainer.rect.height - scroll.viewport.rect.height;
        if (travel > 0) scroll.verticalNormalizedPosition = Mathf.Clamp01(scroll.verticalNormalizedPosition - direction * 88f / travel);
    }
    private static readonly Color CardBg = new Color32(236, 222, 189, 255);
    private static readonly Color CardBorder = new Color32(168, 138, 86, 255);
    private static readonly Color AccentBrass = new Color32(175, 124, 54, 255);
    private static readonly Color AccentPersist = new Color32(94, 126, 98, 255);
    private static readonly Color TitleInk = new Color32(43, 56, 46, 255);
    private static readonly Color BodyInk = new Color32(76, 66, 52, 255);
    private static readonly Color EmptyInk = new Color32(108, 96, 78, 255);

    private void OnEnable()
    {
        EnsureLayout();
        if (RouteTasks != null)
        {
            RefreshList();
            listContainer.anchoredPosition = Vector2.zero;
            return;
        }
        TaskManager manager = TaskManager.EnsureInstance();
        manager.OnTasksChanged += RefreshList;
        RefreshList();
    }

    private void OnDisable()
    {
        if (TaskManager.Instance != null)
            TaskManager.Instance.OnTasksChanged -= RefreshList;
    }

    private void EnsureLayout()
    {
        if (listContainer != null) return;

        if (uiFont == null)
        {
            var tabMenu = GetComponentInParent<TabMenu>(true);
            var sample = tabMenu != null ? tabMenu.GetComponentInChildren<TMP_Text>(true) : null;
            if (sample != null) uiFont = sample.font;
        }

        // Top heading inside the Tasks page.
        var headerGo = new GameObject("TasksHeader");
        headerGo.transform.SetParent(transform, false);
        var headerRect = headerGo.AddComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0f, 1f);
        headerRect.anchorMax = new Vector2(1f, 1f);
        headerRect.pivot = new Vector2(0.5f, 1f);
        headerRect.sizeDelta = new Vector2(0f, 38f);
        headerRect.anchoredPosition = Vector2.zero;

        var headerText = headerGo.AddComponent<TextMeshProUGUI>();
        if (uiFont != null) headerText.font = uiFont;
        headerText.text = "ACTIVE TASKS & REMINDERS";
        headerText.fontSize = 24f;
        headerText.fontStyle = FontStyles.Bold;
        headerText.color = TitleInk;
        headerText.alignment = TextAlignmentOptions.MidlineLeft;
        headerText.raycastTarget = false;

        var ruleGo = new GameObject("HeaderRule");
        ruleGo.transform.SetParent(transform, false);
        var ruleRect = ruleGo.AddComponent<RectTransform>();
        ruleRect.anchorMin = new Vector2(0f, 1f);
        ruleRect.anchorMax = new Vector2(1f, 1f);
        ruleRect.pivot = new Vector2(0.5f, 1f);
        ruleRect.sizeDelta = new Vector2(0f, 2f);
        ruleRect.anchoredPosition = new Vector2(0f, -40f);
        var ruleImg = ruleGo.AddComponent<Image>();
        ruleImg.color = CardBorder;
        ruleImg.raycastTarget = false;

        // Scrollable vertical list container.
        var scrollGo = new GameObject("TasksScroll");
        scrollGo.transform.SetParent(transform, false);
        var scrollRectTransform = scrollGo.AddComponent<RectTransform>();
        scrollRectTransform.anchorMin = new Vector2(0f, 0f);
        scrollRectTransform.anchorMax = new Vector2(1f, 1f);
        scrollRectTransform.offsetMin = new Vector2(0f, 0f);
        scrollRectTransform.offsetMax = new Vector2(0f, -52f);

        var viewportMask = scrollGo.AddComponent<RectMask2D>();
        viewportMask.enabled = true;

        var scroll = scrollGo.AddComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 28f;

        var contentGo = new GameObject("TasksList");
        contentGo.transform.SetParent(scrollGo.transform, false);
        listContainer = contentGo.AddComponent<RectTransform>();
        listContainer.anchorMin = new Vector2(0f, 1f);
        listContainer.anchorMax = new Vector2(1f, 1f);
        listContainer.pivot = new Vector2(0.5f, 1f);
        listContainer.anchoredPosition = Vector2.zero;
        listContainer.sizeDelta = Vector2.zero;

        var vlg = contentGo.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 12f;
        vlg.padding = new RectOffset(4, 4, 4, 12);
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        var fitter = contentGo.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scroll.viewport = scrollRectTransform;
        scroll.content = listContainer;
    }

    private void RefreshList()
    {
        if (listContainer == null) return;

        for (int i = listContainer.childCount - 1; i >= 0; i--)
        {
            listContainer.GetChild(i).gameObject.SetActive(false);
            Destroy(listContainer.GetChild(i).gameObject);
        }

        var tasks = RouteTasks ?? (TaskManager.Instance != null ? TaskManager.Instance.ActiveTasks : null);
        if (tasks == null || tasks.Count == 0)
        {
            CreateEmptyState();
            return;
        }

        foreach (TaskManager.TaskEntry task in tasks)
            CreateTaskCard(task);
    }

    private void CreateEmptyState()
    {
        var go = new GameObject("EmptyState");
        go.transform.SetParent(listContainer, false);
        var layout = go.AddComponent<LayoutElement>();
        layout.preferredHeight = 90f;

        var text = go.AddComponent<TextMeshProUGUI>();
        if (uiFont != null) text.font = uiFont;
        text.text = "No active tasks right now.\nTalk to locals around Oakhaven or check your clues in Notebook.";
        text.fontSize = 20f;
        text.color = EmptyInk;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
    }

    private void CreateTaskCard(TaskManager.TaskEntry task)
    {
        var card = new GameObject("TaskCard_" + task.Id);
        card.transform.SetParent(listContainer, false);

        var bg = card.AddComponent<Image>();
        bg.color = CardBg;
        bg.raycastTarget = false;

        var outline = card.AddComponent<Outline>();
        outline.effectColor = CardBorder;
        outline.effectDistance = new Vector2(1.5f, -1.5f);

        var layout = card.AddComponent<LayoutElement>();
        layout.minHeight = 72f;
        layout.preferredHeight = 76f;

        var accent = new GameObject("Accent");
        accent.transform.SetParent(card.transform, false);
        var accentRect = accent.AddComponent<RectTransform>();
        accentRect.anchorMin = new Vector2(0f, 0f);
        accentRect.anchorMax = new Vector2(0f, 1f);
        accentRect.pivot = new Vector2(0f, 0.5f);
        accentRect.sizeDelta = new Vector2(7f, 0f);
        accentRect.anchoredPosition = Vector2.zero;
        var accentImg = accent.AddComponent<Image>();
        accentImg.color = task.PersistAcrossLoops ? AccentPersist : AccentBrass;
        accentImg.raycastTarget = false;

        var titleGo = new GameObject("Title");
        titleGo.transform.SetParent(card.transform, false);
        var titleRect = titleGo.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0f, 0.52f);
        titleRect.anchorMax = new Vector2(1f, 0.94f);
        titleRect.offsetMin = new Vector2(20f, 0f);
        titleRect.offsetMax = new Vector2(-14f, 0f);
        var titleText = titleGo.AddComponent<TextMeshProUGUI>();
        if (uiFont != null) titleText.font = uiFont;
        titleText.text = task.Title;
        titleText.fontSize = 21f;
        titleText.fontStyle = FontStyles.Bold;
        titleText.color = TitleInk;
        titleText.alignment = TextAlignmentOptions.MidlineLeft;
        titleText.enableAutoSizing = true;
        titleText.fontSizeMin = 16f;
        titleText.fontSizeMax = 21f;
        titleText.raycastTarget = false;

        var descGo = new GameObject("Description");
        descGo.transform.SetParent(card.transform, false);
        var descRect = descGo.AddComponent<RectTransform>();
        descRect.anchorMin = new Vector2(0f, 0.08f);
        descRect.anchorMax = new Vector2(1f, 0.54f);
        descRect.offsetMin = new Vector2(20f, 0f);
        descRect.offsetMax = new Vector2(-14f, 0f);
        var descText = descGo.AddComponent<TextMeshProUGUI>();
        if (uiFont != null) descText.font = uiFont;
        descText.text = task.Description;
        descText.fontSize = 17f;
        descText.color = BodyInk;
        descText.alignment = TextAlignmentOptions.MidlineLeft;
        descText.enableAutoSizing = true;
        descText.fontSizeMin = 13f;
        descText.fontSizeMax = 17f;
        descText.raycastTarget = false;
    }
}
