using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelController : MonoBehaviour
{
    public const string MasterVolumeKey = "LD_MasterVolume";
    public const string FullscreenKey = "LD_Fullscreen";
    public const string ResolutionWidthKey = "LD_ResWidth";
    public const string ResolutionHeightKey = "LD_ResHeight";

    [Header("UI Controls")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private TMP_Text volumeValueText;
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Button prevResolutionButton;
    [SerializeField] private Button nextResolutionButton;
    [SerializeField] private TMP_Text resolutionValueText;
    [SerializeField] private Button applyButton;
    [SerializeField] private Button backButton;

    public event Action OnClosed;
    public event Action OnInteractionSfx;

    private readonly List<Vector2Int> resolutions = new();
    private int appliedResolutionIndex;
    private int pendingResolutionIndex;
    private float appliedVolume = 1f;
    private float pendingVolume = 1f;
    private bool appliedFullscreen = true;
    private bool pendingFullscreen = true;
    private bool suppressCallbacks;
    private CanvasGroup applyButtonGroup;

    public static void ApplySavedSettings()
    {
        float savedVolume = PlayerPrefs.GetFloat(MasterVolumeKey, 1f);
        AudioListener.volume = Mathf.Clamp01(savedVolume);

        bool fullscreen = PlayerPrefs.HasKey(FullscreenKey)
            ? PlayerPrefs.GetInt(FullscreenKey, 1) == 1
            : Screen.fullScreen;

        if (PlayerPrefs.HasKey(ResolutionWidthKey) && PlayerPrefs.HasKey(ResolutionHeightKey))
        {
            int w = PlayerPrefs.GetInt(ResolutionWidthKey, Screen.width);
            int h = PlayerPrefs.GetInt(ResolutionHeightKey, Screen.height);
            if (w >= 640 && h >= 360)
                Screen.SetResolution(w, h, fullscreen);
        }
        else if (PlayerPrefs.HasKey(FullscreenKey))
        {
            Screen.fullScreen = fullscreen;
        }
    }

    private void Awake()
    {
        BuildResolutionList();

        if (masterVolumeSlider != null)
            masterVolumeSlider.onValueChanged.AddListener(HandleVolumeChanged);
        if (fullscreenToggle != null)
            fullscreenToggle.onValueChanged.AddListener(HandleFullscreenChanged);
        if (prevResolutionButton != null)
            prevResolutionButton.onClick.AddListener(HandlePreviousResolution);
        if (nextResolutionButton != null)
            nextResolutionButton.onClick.AddListener(HandleNextResolution);
        if (applyButton != null)
        {
            applyButton.onClick.AddListener(ApplyPendingChanges);
            applyButtonGroup = applyButton.GetComponent<CanvasGroup>();
            if (applyButtonGroup == null)
                applyButtonGroup = applyButton.gameObject.AddComponent<CanvasGroup>();
        }
        if (backButton != null)
            backButton.onClick.AddListener(Close);
    }

    private void OnDestroy()
    {
        if (masterVolumeSlider != null)
            masterVolumeSlider.onValueChanged.RemoveListener(HandleVolumeChanged);
        if (fullscreenToggle != null)
            fullscreenToggle.onValueChanged.RemoveListener(HandleFullscreenChanged);
        if (prevResolutionButton != null)
            prevResolutionButton.onClick.RemoveListener(HandlePreviousResolution);
        if (nextResolutionButton != null)
            nextResolutionButton.onClick.RemoveListener(HandleNextResolution);
        if (applyButton != null)
            applyButton.onClick.RemoveListener(ApplyPendingChanges);
        if (backButton != null)
            backButton.onClick.RemoveListener(Close);
    }

    public void Open()
    {
        if (resolutions.Count == 0)
            BuildResolutionList();
        SyncControlsFromSaved();
        gameObject.SetActive(true);
    }

    public void Close()
    {
        if (!gameObject.activeSelf) return;
        // Revert any unapplied volume preview if the user leaves without clicking Apply.
        AudioListener.volume = appliedVolume;
        gameObject.SetActive(false);
        OnClosed?.Invoke();
    }

    private void BuildResolutionList()
    {
        resolutions.Clear();
        var seen = new HashSet<Vector2Int>();

        foreach (Resolution res in Screen.resolutions)
        {
            if (res.width < 800 || res.height < 600) continue;
            var size = new Vector2Int(res.width, res.height);
            if (seen.Add(size))
                resolutions.Add(size);
        }

        Vector2Int[] fallbacks =
        {
            new Vector2Int(1280, 720),
            new Vector2Int(1600, 900),
            new Vector2Int(1920, 1080),
            new Vector2Int(2560, 1440)
        };
        foreach (Vector2Int preset in fallbacks)
        {
            if (seen.Add(preset))
                resolutions.Add(preset);
        }

        resolutions.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
    }

    private void SyncControlsFromSaved()
    {
        suppressCallbacks = true;

        appliedVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MasterVolumeKey, AudioListener.volume));
        pendingVolume = appliedVolume;
        AudioListener.volume = appliedVolume;
        if (masterVolumeSlider != null)
            masterVolumeSlider.value = appliedVolume;
        UpdateVolumeLabel(appliedVolume);

        appliedFullscreen = PlayerPrefs.HasKey(FullscreenKey)
            ? PlayerPrefs.GetInt(FullscreenKey, 1) == 1
            : Screen.fullScreen;
        pendingFullscreen = appliedFullscreen;
        if (fullscreenToggle != null)
            fullscreenToggle.isOn = appliedFullscreen;

        int targetW = PlayerPrefs.GetInt(ResolutionWidthKey, Screen.width);
        int targetH = PlayerPrefs.GetInt(ResolutionHeightKey, Screen.height);
        appliedResolutionIndex = FindClosestResolutionIndex(targetW, targetH);
        pendingResolutionIndex = appliedResolutionIndex;
        UpdateResolutionLabel();

        suppressCallbacks = false;
        RefreshApplyButtonState();
    }

    private int FindClosestResolutionIndex(int width, int height)
    {
        if (resolutions.Count == 0) return 0;

        int bestIndex = 0;
        int bestDiff = int.MaxValue;
        for (int i = 0; i < resolutions.Count; i++)
        {
            if (resolutions[i].x == width && resolutions[i].y == height)
                return i;
            int diff = Mathf.Abs(resolutions[i].x - width) + Mathf.Abs(resolutions[i].y - height);
            if (diff < bestDiff)
            {
                bestDiff = diff;
                bestIndex = i;
            }
        }
        return bestIndex;
    }

    private void HandlePreviousResolution()
    {
        if (resolutions.Count == 0) return;
        pendingResolutionIndex = (pendingResolutionIndex - 1 + resolutions.Count) % resolutions.Count;
        UpdateResolutionLabel();
        RefreshApplyButtonState();
        OnInteractionSfx?.Invoke();
    }

    private void HandleNextResolution()
    {
        if (resolutions.Count == 0) return;
        pendingResolutionIndex = (pendingResolutionIndex + 1) % resolutions.Count;
        UpdateResolutionLabel();
        RefreshApplyButtonState();
        OnInteractionSfx?.Invoke();
    }

    private void UpdateResolutionLabel()
    {
        if (resolutionValueText == null || resolutions.Count == 0) return;
        Vector2Int selected = resolutions[pendingResolutionIndex];
        resolutionValueText.text = $"{selected.x} x {selected.y}";
    }

    private void HandleVolumeChanged(float value)
    {
        pendingVolume = Mathf.Clamp01(value);
        AudioListener.volume = pendingVolume;
        UpdateVolumeLabel(pendingVolume);

        if (!suppressCallbacks)
            RefreshApplyButtonState();
    }

    private void HandleFullscreenChanged(bool isFullscreen)
    {
        pendingFullscreen = isFullscreen;
        if (!suppressCallbacks)
        {
            RefreshApplyButtonState();
            OnInteractionSfx?.Invoke();
        }
    }

    private bool HasPendingChanges()
    {
        bool volumeChanged = Mathf.Abs(pendingVolume - appliedVolume) > 0.005f;
        bool fullscreenChanged = pendingFullscreen != appliedFullscreen;
        bool resolutionChanged = pendingResolutionIndex != appliedResolutionIndex;
        return volumeChanged || fullscreenChanged || resolutionChanged;
    }

    private void RefreshApplyButtonState()
    {
        bool dirty = HasPendingChanges();
        if (applyButton != null)
            applyButton.interactable = dirty;
        if (applyButtonGroup != null)
            applyButtonGroup.alpha = dirty ? 1f : 0.45f;
    }

    public void ApplyPendingChanges()
    {
        if (!HasPendingChanges()) return;

        appliedVolume = pendingVolume;
        appliedFullscreen = pendingFullscreen;
        appliedResolutionIndex = pendingResolutionIndex;

        AudioListener.volume = appliedVolume;
        PlayerPrefs.SetFloat(MasterVolumeKey, appliedVolume);
        PlayerPrefs.SetInt(FullscreenKey, appliedFullscreen ? 1 : 0);

        if (resolutions.Count > 0)
        {
            Vector2Int selected = resolutions[appliedResolutionIndex];
            Screen.SetResolution(selected.x, selected.y, appliedFullscreen);
            PlayerPrefs.SetInt(ResolutionWidthKey, selected.x);
            PlayerPrefs.SetInt(ResolutionHeightKey, selected.y);
            Debug.Log($"Settings applied: {selected.x}x{selected.y}, Fullscreen={appliedFullscreen}, Volume={Mathf.RoundToInt(appliedVolume * 100f)}% (Note: resolution resizing takes effect in Standalone Builds, not the Unity Editor Game View).");
        }
        else
        {
            Screen.fullScreen = appliedFullscreen;
        }

        PlayerPrefs.Save();
        RefreshApplyButtonState();
        OnInteractionSfx?.Invoke();
    }

    private void UpdateVolumeLabel(float volume)
    {
        if (volumeValueText != null)
            volumeValueText.text = $"{Mathf.RoundToInt(volume * 100f)}%";
    }
}
