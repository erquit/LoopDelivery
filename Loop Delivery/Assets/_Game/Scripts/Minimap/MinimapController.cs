using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class MinimapController : MonoBehaviour
{
    [SerializeField] private MinimapDataSO data;
    [SerializeField] private Transform player;
    [SerializeField] private MinimapLandmark[] landmarks = Array.Empty<MinimapLandmark>();
    [SerializeField] private MinimapView smallView;
    [SerializeField] private MinimapView expandedView;
    [SerializeField] private GameObject expandedPanel;
    [SerializeField] private TMP_Text pinText;
    [SerializeField] private TMP_Text legendText;
    [SerializeField] private UnityEngine.UI.Button closeButton;
    [SerializeField] private UnityEngine.UI.Button pinButton;
    [SerializeField, Min(0)] private float arrivalDistance = 1f;

    private ClueInventory clueInventory;
    private int selection;
    private bool resumeClock;
    private readonly List<MinimapLandmark> visibleLandmarks = new();

    public MinimapDataSO Data => data;
    public Transform Player => player;
    public IReadOnlyList<MinimapLandmark> Landmarks => landmarks;
    public MinimapLandmark PinnedLandmark { get; private set; }
    public MinimapLandmark SelectedLandmark =>
        visibleLandmarks.Count > 0 && selection >= 0 && selection < visibleLandmarks.Count
            ? visibleLandmarks[selection]
            : null;
    public bool IsExpanded { get; private set; }
    public event Action<MinimapLandmark> OnPinChanged;
    public event Action<bool> OnMapToggled;

    private Canvas rootCanvas;

    private void Awake()
    {
        rootCanvas = GetComponentInParent<Canvas>();
        ResolvePlayer();
        expandedPanel.SetActive(false);
        closeButton.onClick.AddListener(CloseMap);
        pinButton.onClick.AddListener(ToggleSelectedPin);

        Transform helpTransform = expandedPanel.transform.Find("Help");
        if (helpTransform != null && helpTransform.TryGetComponent(out TMP_Text helpText))
            helpText.text = "Tan roads · Green footpaths    Click a stop to pin    M / Esc Close";
    }

    private void Start()
    {
        ResolvePlayer();
    }

    private void ResolvePlayer()
    {
        if (player != null && player.gameObject.activeInHierarchy)
        {
            if (clueInventory == null) clueInventory = player.GetComponent<ClueInventory>();
            return;
        }

        GameObject tagged = GameObject.FindWithTag("Player");
        if (tagged != null)
        {
            player = tagged.transform;
            clueInventory = tagged.GetComponent<ClueInventory>();
        }
    }

    private void OnDestroy()
    {
        closeButton.onClick.RemoveListener(CloseMap);
        pinButton.onClick.RemoveListener(ToggleSelectedPin);
    }

    private void OnDisable()
    {
        CloseMap();
    }

    public bool IsVisible(MinimapLandmark landmark)
    {
        return landmark != null && landmark.IsVisible(clueInventory);
    }

    private void Update()
    {
        if (player == null) ResolvePlayer();

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.mKey.wasPressedThisFrame)
            {
                if (IsExpanded) CloseMap();
                else OpenMap();
            }
            else if (IsExpanded)
            {
                if (keyboard.escapeKey.wasPressedThisFrame || keyboard.tabKey.wasPressedThisFrame) CloseMap();
                else if (keyboard.downArrowKey.wasPressedThisFrame) selection++;
                else if (keyboard.upArrowKey.wasPressedThisFrame) selection--;
                else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
                    ToggleSelectedPin();
            }
        }

        HandleMouseInput();
    }

    private Camera UiCamera =>
        rootCanvas != null && rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay
            ? rootCanvas.worldCamera
            : null;

    private void HandleMouseInput()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        Vector2 mousePos = mouse.position.ReadValue();
        bool clicked = mouse.leftButton.wasPressedThisFrame;

        if (!IsExpanded)
        {
            if (clicked && smallView != null && Time.timeScale > 0f &&
                RectTransformUtility.RectangleContainsScreenPoint(smallView.rectTransform, mousePos, UiCamera))
            {
                OpenMap();
            }
            return;
        }

        RefreshVisibleLandmarks();
        if (visibleLandmarks.Count == 0) return;

        // 1. Check hover/click on the Legend stop list (lines 0 = "DELIVERY STOPS", 1 = blank, 2+ = stops)
        if (legendText != null &&
            RectTransformUtility.RectangleContainsScreenPoint(legendText.rectTransform, mousePos, UiCamera))
        {
            int line = TMP_TextUtilities.FindIntersectingLine(legendText, mousePos, UiCamera);
            int stopIndex = line - 2;
            if (stopIndex >= 0 && stopIndex < visibleLandmarks.Count)
            {
                selection = stopIndex;
                if (clicked) ToggleSelectedPin();
                return;
            }
        }

        // 2. Check hover/click directly on landmark house icons on the Expanded Map
        if (expandedView != null &&
            expandedView.TryGetLandmarkAtScreenPoint(mousePos, UiCamera, out MinimapLandmark hitLandmark))
        {
            int hitIndex = visibleLandmarks.IndexOf(hitLandmark);
            if (hitIndex >= 0)
            {
                selection = hitIndex;
                if (clicked) ToggleSelectedPin();
            }
        }
    }

    private void LateUpdate()
    {
        RefreshVisibleLandmarks();
        if (PinnedLandmark != null && !IsVisible(PinnedLandmark)) ClearPin();
        smallView.SetVerticesDirty();
        if (pinText != null)
            pinText.text = PinnedLandmark == null ? "Oakhaven  |  M Map" :
                PinnedLandmark.displayName + " | " + GetBearing();
        if (!IsExpanded) return;
        expandedView.SetVerticesDirty();
        var legend = new StringBuilder("DELIVERY STOPS\n\n");
        for (int i = 0; i < visibleLandmarks.Count; i++)
        {
            MinimapLandmark landmark = visibleLandmarks[i];
            legend.Append(i == selection ? "> " : "   ").Append(landmark.displayName);
            if (landmark == PinnedLandmark) legend.Append(" [Pin]");
            legend.AppendLine();
        }
        legendText.text = legend.ToString();
    }

    private void RefreshVisibleLandmarks()
    {
        visibleLandmarks.Clear();
        foreach (MinimapLandmark landmark in landmarks)
            if (IsVisible(landmark)) visibleLandmarks.Add(landmark);
        selection = visibleLandmarks.Count == 0 ? 0 :
            (selection % visibleLandmarks.Count + visibleLandmarks.Count) % visibleLandmarks.Count;
    }

    public void OpenMap()
    {
        // One modal at a time: never resume a clock paused by dialogue or the notebook.
        if (!isActiveAndEnabled || IsExpanded || Time.timeScale <= 0f) return;
        IsExpanded = true;
        resumeClock = GlobalClockManager.Instance != null && GlobalClockManager.Instance.IsClockRunning;
        if (resumeClock) GlobalClockManager.Instance.StopClock(false);
        if (GameManager.Instance != null) GameManager.Instance.PauseGame();
        else Time.timeScale = 0f;
        expandedPanel.SetActive(true);
        OnMapToggled?.Invoke(true);
    }

    public void CloseMap()
    {
        if (!IsExpanded) return;
        IsExpanded = false;
        expandedPanel.SetActive(false);
        if (GameManager.Instance != null) GameManager.Instance.ResumeGame();
        else Time.timeScale = 1f;
        if (resumeClock && GlobalClockManager.Instance != null) GlobalClockManager.Instance.StartClock();
        resumeClock = false;
        OnMapToggled?.Invoke(false);
    }

    public void ToggleSelectedPin()
    {
        RefreshVisibleLandmarks();
        if (visibleLandmarks.Count == 0) return;
        MinimapLandmark selected = visibleLandmarks[selection];
        if (PinnedLandmark == selected) ClearPin();
        else PinLandmark(selected);
    }

    // Public methods also work as Inspector UnityEvent targets (e.g. a dialogue option).
    public void PinLandmark(MinimapLandmark landmark)
    {
        if (!IsVisible(landmark) || Array.IndexOf(landmarks, landmark) < 0) return;
        PinnedLandmark = landmark;
        OnPinChanged?.Invoke(landmark);
    }

    public void ClearPin()
    {
        PinnedLandmark = null;
        OnPinChanged?.Invoke(null);
    }

    public string GetBearing()
    {
        if (PinnedLandmark == null || player == null) return "";
        Vector2 direction = PinnedLandmark.transform.position - player.position;
        if (direction.magnitude <= arrivalDistance) return "Here";
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y) * 2f)
            return direction.x > 0 ? "East" : "West";
        string vertical = direction.y > 0 ? "North" : "South";
        if (Mathf.Abs(direction.y) > Mathf.Abs(direction.x) * 2f) return vertical;
        return vertical + (direction.x > 0 ? "east" : "west");
    }
}
