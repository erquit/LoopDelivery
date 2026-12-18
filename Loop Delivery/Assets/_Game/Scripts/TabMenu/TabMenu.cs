using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TabMenu : MonoBehaviour
{
    [System.Serializable]
    public struct Tab
    {
        public Button tabButton;
        public GameObject tabContent;
    }

    private static readonly Color ActiveTabBg = new Color32(247, 235, 207, 255);
    private static readonly Color ActiveTabText = new Color32(49, 67, 55, 255);
    private static readonly Color InactiveTabBg = new Color32(38, 53, 43, 255);
    private static readonly Color InactiveTabText = new Color32(247, 235, 207, 255);

    public GameObject NotebookPanel;
    public bool IsOpen => NotebookPanel != null && NotebookPanel.activeInHierarchy;

    [SerializeField]
    private Tab[] tabs;
    [SerializeField] private Button fastForwardButton;
    [SerializeField, Min(1)] private uint fastForwardMinutes = 30;
    [SerializeField] private Button rewindButton;
    [SerializeField] private GameObject rewindPrompt;
    [SerializeField] private Button confirmRewindButton;
    [SerializeField] private Button cancelRewindButton;

    public event Action<bool> OnNotebookToggled;
    public event Action<int> OnTabChanged;

    private bool resumeClock;
    private int selectedIndex;
    // The full route uses this same ledger and tab styling. Its day controller owns
    // the clock, the keyboard and the contents of the three pages.
    private Oakhaven.RouteNotebook route;

    internal void BindRoute(Oakhaven.RouteNotebook notebook)
    {
        route = notebook;
        OnTabChanged += route.SelectPage;
    }

    internal void ShowPage(int page, bool visible)
    {
        rewindPrompt.SetActive(false);
        SelectTab(page, false);
        NotebookPanel.SetActive(visible);
    }

    internal void PrepareRoute(Oakhaven.NotebookSheet sheet, int count, int minutes)
    {
        fastForwardButton.gameObject.SetActive(sheet.canWait);
        rewindButton.gameObject.SetActive(sheet.canRestart);
        fastForwardButton.GetComponentInChildren<TMP_Text>(true).text = $"Fast forward {minutes} min";
        tabs[2].tabButton.GetComponentInChildren<TMP_Text>(true).text = count > 0 ? $"Tasks ({count})" : "Tasks";
        foreach (var b in GetComponentsInChildren<Button>(true))
            b.navigation = new Navigation { mode = Navigation.Mode.None };
    }

    internal void TimePrompt(string title = null, string explanation = null, string action = null)
    {
        rewindPrompt.SetActive(title != null);
        if (title == null) return;
        var card = rewindPrompt.transform.Find("ConfirmationCard");
        card.Find("Title").GetComponent<TMP_Text>().text = title;
        var body = card.Find("Explanation").GetComponent<TMP_Text>();
        body.enableAutoSizing = true;
        body.fontSizeMax = 21;
        body.fontSizeMin = 14;
        body.text = explanation;
        confirmRewindButton.GetComponentInChildren<TMP_Text>().text = action;
    }

    private void Awake()
    {
        if (fastForwardButton != null) fastForwardButton.onClick.AddListener(FastForwardTime);
        if (rewindButton != null) rewindButton.onClick.AddListener(OpenRewindPrompt);
        if (confirmRewindButton != null) confirmRewindButton.onClick.AddListener(ConfirmRewind);
        if (cancelRewindButton != null) cancelRewindButton.onClick.AddListener(CloseRewindPrompt);

        if (tabs != null)
        {
            for (int i = 0; i < tabs.Length; i++)
            {
                int index = i;
                if (tabs[i].tabButton != null)
                    tabs[i].tabButton.onClick.AddListener(() => SelectTab(index, true));
            }
        }
    }

    private void Start()
    {
        if (route != null) return;
        if (NotebookPanel != null)
            NotebookPanel.SetActive(false);
        if (fastForwardButton != null)
            fastForwardButton.gameObject.SetActive(GlobalClockManager.Instance != null);
        if (rewindButton != null)
            rewindButton.gameObject.SetActive(FindFirstObjectByType<MorningShift>() != null);
    }

    private void OnDestroy()
    {
        if (fastForwardButton != null) fastForwardButton.onClick.RemoveListener(FastForwardTime);
        if (rewindButton != null) rewindButton.onClick.RemoveListener(OpenRewindPrompt);
        if (confirmRewindButton != null) confirmRewindButton.onClick.RemoveListener(ConfirmRewind);
        if (cancelRewindButton != null) cancelRewindButton.onClick.RemoveListener(CloseRewindPrompt);
    }

    private void Update()
    {
        if (route != null) return;
        if (NotebookPanel != null && NotebookPanel.activeSelf &&
            Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (rewindPrompt != null && rewindPrompt.activeSelf) CloseRewindPrompt();
            else CloseNotebook();
        }
    }

    private void OnDisable()
    {
        if (route != null) return;
        if (NotebookPanel != null && NotebookPanel.activeSelf)
            CloseNotebook();
    }

    // Used by the Input System to toggle the notebook panel on and off
    private void OnToggleNotebook(InputValue value)
    {
        if (route != null) return;
        if (NotebookPanel == null) return;

        if (NotebookPanel.activeSelf)
            CloseNotebook();
        else
            OpenNotebook();
    }

    public void OpenNotebook()
    {
        if (NotebookPanel == null || NotebookPanel.activeSelf || Time.timeScale <= 0f || GameManager.isResetting) return;

        resumeClock = GlobalClockManager.Instance != null && GlobalClockManager.Instance.IsClockRunning;
        if (resumeClock)
            GlobalClockManager.Instance.StopClock(false);

        if (GameManager.Instance != null)
            GameManager.Instance.PauseGame();
        else
            Time.timeScale = 0f;

        NotebookPanel.SetActive(true);
        RefreshFastForwardButton();
        RefreshTasksTabBadge();
        SelectTab(selectedIndex < (tabs?.Length ?? 0) ? selectedIndex : 0, false);
        OnNotebookToggled?.Invoke(true);
    }

    public void CloseNotebook()
    {
        if (NotebookPanel == null || !NotebookPanel.activeSelf) return;

        if (rewindPrompt != null) rewindPrompt.SetActive(false);
        NotebookPanel.SetActive(false);

        if (GameManager.Instance != null)
            GameManager.Instance.ResumeGame();
        else
            Time.timeScale = 1f;

        if (resumeClock && GlobalClockManager.Instance != null)
            GlobalClockManager.Instance.StartClock();
        resumeClock = false;
        OnNotebookToggled?.Invoke(false);
    }

    private void RefreshTasksTabBadge()
    {
        if (tabs == null) return;
        int count = TaskManager.Instance != null ? TaskManager.Instance.ActiveTasks.Count : 0;
        for (int i = 0; i < tabs.Length; i++)
        {
            if (tabs[i].tabContent != null && tabs[i].tabContent.GetComponent<TasksTabPage>() != null && tabs[i].tabButton != null)
            {
                TMP_Text label = tabs[i].tabButton.GetComponentInChildren<TMP_Text>(true);
                if (label != null)
                    label.text = count > 0 ? $"Tasks ({count})" : "Tasks";
                break;
            }
        }
    }

    private void FastForwardTime()
    {
        if (route != null) { route.Ask("wait"); return; }
        GlobalClockManager clock = GlobalClockManager.Instance;
        if (clock == null || GameManager.isResetting) return;

        uint now = clock.GetCurrentGameTimeInSeconds();
        uint limit = GetFastForwardLimit(clock, now);
        if (now >= limit)
        {
            RefreshFastForwardButton();
            return;
        }

        uint target = Math.Min(now + fastForwardMinutes * 60u, limit);
        if (!clock.TryAdvanceTo(target, skipIntermediateEvents: false))
            return;

        RefreshFastForwardButton();
        if (target >= limit)
            CloseNotebook();
    }

    private void RefreshFastForwardButton()
    {
        if (fastForwardButton == null) return;
        GlobalClockManager clock = GlobalClockManager.Instance;
        fastForwardButton.gameObject.SetActive(clock != null);
        if (clock == null)
        {
            fastForwardButton.interactable = false;
            return;
        }

        uint now = clock.GetCurrentGameTimeInSeconds();
        fastForwardButton.interactable = now < GetFastForwardLimit(clock, now);
    }

    private uint GetFastForwardLimit(GlobalClockManager clock, uint now)
    {
        uint endOfDay = clock.gameClockEndHour * 3600u;
        uint midday = clock.gameMiddayStartTime.ToTotalSeconds();
        if (now < midday && FindFirstObjectByType<MorningShift>() != null)
            return Math.Min(midday, endOfDay);
        return endOfDay;
    }

    private void OpenRewindPrompt()
    {
        if (route != null) { route.Ask("restart"); return; }
        if (rewindPrompt == null || GameManager.Instance == null || GameManager.isResetting) return;
        rewindPrompt.SetActive(true);
        if (cancelRewindButton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(cancelRewindButton.gameObject);
    }

    private void CloseRewindPrompt()
    {
        if (route != null) { route.Back(); return; }
        rewindPrompt.SetActive(false);
        if (rewindButton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(rewindButton.gameObject);
    }

    private void ConfirmRewind()
    {
        if (route != null) { route.Confirm(); return; }
        var manager = GameManager.Instance;
        if (manager == null || GameManager.isResetting || rewindPrompt == null || !rewindPrompt.activeInHierarchy)
            return;

        // Keep the old morning stopped until the replacement scene is loaded.
        resumeClock = false;
        CloseNotebook();
        manager.ResetGameLoop();
    }

    private void SelectTab(int index, bool notifyUserSwitch)
    {
        if (tabs == null || tabs.Length == 0) return;

        int nextIndex = Mathf.Clamp(index, 0, tabs.Length - 1);
        bool changed = nextIndex != selectedIndex;
        selectedIndex = nextIndex;
        for (int i = 0; i < tabs.Length; i++)
        {
            bool isSelected = i == selectedIndex;
            if (tabs[i].tabContent != null)
                tabs[i].tabContent.SetActive(isSelected);

            if (tabs[i].tabButton != null)
            {
                var image = tabs[i].tabButton.GetComponent<Image>();
                if (image != null)
                    image.color = isSelected ? ActiveTabBg : InactiveTabBg;

                var label = tabs[i].tabButton.GetComponentInChildren<TMP_Text>(true);
                if (label != null)
                {
                    label.color = isSelected ? ActiveTabText : InactiveTabText;
                    label.fontStyle = isSelected ? FontStyles.Bold : FontStyles.Normal;
                }
            }
        }

        if (notifyUserSwitch && changed)
            OnTabChanged?.Invoke(selectedIndex);
    }
}
