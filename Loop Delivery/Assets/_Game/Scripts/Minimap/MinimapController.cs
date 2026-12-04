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
    public bool IsExpanded { get; private set; }
    public event Action<MinimapLandmark> OnPinChanged;

    private void Awake()
    {
        if (player != null) clueInventory = player.GetComponent<ClueInventory>();
        expandedPanel.SetActive(false);
        closeButton.onClick.AddListener(CloseMap);
        pinButton.onClick.AddListener(ToggleSelectedPin);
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
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;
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

    private void LateUpdate()
    {
        RefreshVisibleLandmarks();
        if (PinnedLandmark != null && !IsVisible(PinnedLandmark)) ClearPin();
        smallView.SetVerticesDirty();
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
