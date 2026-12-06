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
    [SerializeField] private Button rewindButton;
    [SerializeField] private GameObject rewindPrompt;
    [SerializeField] private Button confirmRewindButton;
    [SerializeField] private Button cancelRewindButton;

    public event Action<bool> OnNotebookToggled;
    public event Action<int> OnTabChanged;

    private bool resumeClock;
    private int selectedIndex;

    private void Awake()
    {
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
        if (NotebookPanel != null)
            NotebookPanel.SetActive(false);
        if (rewindButton != null)
            rewindButton.gameObject.SetActive(FindFirstObjectByType<MorningShift>() != null);
    }

    private void OnDestroy()
    {
        if (rewindButton != null) rewindButton.onClick.RemoveListener(OpenRewindPrompt);
        if (confirmRewindButton != null) confirmRewindButton.onClick.RemoveListener(ConfirmRewind);
        if (cancelRewindButton != null) cancelRewindButton.onClick.RemoveListener(CloseRewindPrompt);
    }

    private void Update()
    {
        if (NotebookPanel != null && NotebookPanel.activeSelf &&
            Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (rewindPrompt != null && rewindPrompt.activeSelf) CloseRewindPrompt();
            else CloseNotebook();
        }
    }

    private void OnDisable()
    {
        if (NotebookPanel != null && NotebookPanel.activeSelf)
            CloseNotebook();
    }

    // Used by the Input System to toggle the notebook panel on and off
    private void OnToggleNotebook(InputValue value)
    {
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

    private void OpenRewindPrompt()
    {
        if (rewindPrompt == null || GameManager.Instance == null || GameManager.isResetting) return;
        rewindPrompt.SetActive(true);
        if (cancelRewindButton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(cancelRewindButton.gameObject);
    }

    private void CloseRewindPrompt()
    {
        rewindPrompt.SetActive(false);
        if (rewindButton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(rewindButton.gameObject);
    }

    private void ConfirmRewind()
    {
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
