using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenuController : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private string mainMenuSceneName = "TitleScreen";
    [SerializeField, Min(0f)] private float returnFadeDuration = 0.25f;

    [Header("Panels & Buttons")]
    [SerializeField] private GameObject pauseOverlay;
    [SerializeField] private GameObject menuCard;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private SettingsPanelController settingsPanel;

    [Header("Audio")]
    [SerializeField] private AudioClip hoverSfx;
    [SerializeField] private AudioClip clickSfx;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.65f;

    public bool IsOpen => pauseOverlay != null && pauseOverlay.activeSelf;

    private AudioSource uiAudioSource;
    private TitleMenuButtonVisual[] buttonVisuals;
    private TabMenu tabMenu;
    private MinimapController minimap;
    private DialogueController dialogue;

    private bool resumeClock;
    private bool isReturningToMenu;
    private bool otherModalWasOpen;

    private void Awake()
    {
        uiAudioSource = GetComponent<AudioSource>();
        if (uiAudioSource == null)
        {
            uiAudioSource = gameObject.AddComponent<AudioSource>();
            uiAudioSource.playOnAwake = false;
            uiAudioSource.spatialBlend = 0f;
        }

        if (resumeButton != null)
            resumeButton.onClick.AddListener(Resume);
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(ReturnToMainMenu);

        if (settingsPanel != null)
        {
            settingsPanel.gameObject.SetActive(false);
            settingsPanel.OnClosed += HandleSettingsClosed;
            settingsPanel.OnInteractionSfx += PlayClickSfx;
        }

        if (pauseOverlay != null)
            pauseOverlay.SetActive(false);

        buttonVisuals = GetComponentsInChildren<TitleMenuButtonVisual>(true);
        foreach (TitleMenuButtonVisual visual in buttonVisuals)
            visual.OnHovered += PlayHoverSfx;
    }

    private void Start()
    {
        ResolveSceneModals();
    }

    private void OnDestroy()
    {
        if (resumeButton != null)
            resumeButton.onClick.RemoveListener(Resume);
        if (settingsButton != null)
            settingsButton.onClick.RemoveListener(OpenSettings);
        if (mainMenuButton != null)
            mainMenuButton.onClick.RemoveListener(ReturnToMainMenu);

        if (settingsPanel != null)
        {
            settingsPanel.OnClosed -= HandleSettingsClosed;
            settingsPanel.OnInteractionSfx -= PlayClickSfx;
        }

        if (buttonVisuals != null)
        {
            foreach (TitleMenuButtonVisual visual in buttonVisuals)
            {
                if (visual != null)
                    visual.OnHovered -= PlayHoverSfx;
            }
        }
    }

    private void OnDisable()
    {
        if (IsOpen && !isReturningToMenu)
            Resume();
    }

    private void ResolveSceneModals()
    {
        if (tabMenu == null) tabMenu = FindFirstObjectByType<TabMenu>();
        if (minimap == null) minimap = FindFirstObjectByType<MinimapController>();
        if (dialogue == null) dialogue = FindFirstObjectByType<DialogueController>();
    }

    private bool IsAnyOtherModalOpen()
    {
        if (Oakhaven.TownSession.Current) return Oakhaven.TownSession.Current.Occupied;
        ResolveSceneModals();
        return (tabMenu != null && tabMenu.IsOpen) ||
               (minimap != null && minimap.IsExpanded) ||
               (dialogue != null && dialogue.IsOpen) ||
               DepotDoor.IsTransitioning ||
               GameManager.isResetting ||
               PrototypeForcedNightEvent.IsSequenceActive;
    }

    private void Update()
    {
        if (isReturningToMenu || Keyboard.current == null) return;

        bool otherOpenNow = IsAnyOtherModalOpen();

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (IsOpen)
            {
                if (settingsPanel != null && settingsPanel.gameObject.activeSelf)
                {
                    PlayClickSfx();
                    settingsPanel.Close();
                }
                else
                {
                    PlayClickSfx();
                    Resume();
                }
            }
            else if (!otherOpenNow && !otherModalWasOpen && Time.timeScale > 0f)
            {
                PlayClickSfx();
                OpenPauseMenu();
            }
        }

        otherModalWasOpen = otherOpenNow;
    }

    public void OpenPauseMenu()
    {
        if (pauseOverlay == null || IsOpen || isReturningToMenu) return;

        resumeClock = GlobalClockManager.Instance != null && GlobalClockManager.Instance.IsClockRunning;
        if (resumeClock)
            GlobalClockManager.Instance.StopClock(false);

        if (GameManager.Instance != null)
            GameManager.Instance.PauseGame();
        else
            Time.timeScale = 0f;

        if (settingsPanel != null)
            settingsPanel.gameObject.SetActive(false);
        if (menuCard != null)
            menuCard.SetActive(true);

        pauseOverlay.SetActive(true);
    }

    public void Resume()
    {
        if (pauseOverlay == null || !IsOpen) return;

        if (settingsPanel != null && settingsPanel.gameObject.activeSelf)
            settingsPanel.gameObject.SetActive(false);

        pauseOverlay.SetActive(false);

        if (GameManager.Instance != null)
            GameManager.Instance.ResumeGame();
        else
            Time.timeScale = 1f;

        if (resumeClock && GlobalClockManager.Instance != null)
            GlobalClockManager.Instance.StartClock();
        resumeClock = false;
    }

    private void OpenSettings()
    {
        if (settingsPanel == null || isReturningToMenu) return;
        PlayClickSfx();
        if (menuCard != null) menuCard.SetActive(false);
        settingsPanel.Open();
    }

    private void HandleSettingsClosed()
    {
        PlayClickSfx();
        if (menuCard != null && IsOpen)
            menuCard.SetActive(true);
    }

    public void ReturnToMainMenu()
    {
        if (isReturningToMenu) return;
        PlayClickSfx();
        StartCoroutine(ReturnToMainMenuRoutine());
    }

    private IEnumerator ReturnToMainMenuRoutine()
    {
        isReturningToMenu = true;
        resumeClock = false;

        ScreenFader fader = ScreenFader.Instance != null
            ? ScreenFader.Instance
            : FindFirstObjectByType<ScreenFader>();

        if (fader != null && returnFadeDuration > 0f)
            yield return fader.FadeOut(returnFadeDuration);

        Time.timeScale = 1f;
        GameManager.isResetting = false;
        PrototypeForcedNightEvent.ResetSessionFlags();

        // Clean up DontDestroyOnLoad gameplay objects so TitleScreen and a fresh Start Game start clean.
        PersistentObject.DestroyAllPersistentObjects();
        if (fader != null)
            Destroy(fader.gameObject);

        string target = string.IsNullOrWhiteSpace(mainMenuSceneName) ? "TitleScreen" : mainMenuSceneName;
        SceneManager.LoadScene(target);
    }

    private void PlayHoverSfx() => PlaySfx(hoverSfx, 0.32f, 1.06f);
    private void PlayClickSfx() => PlaySfx(clickSfx, 0.5f, 1f);

    private void PlaySfx(AudioClip clip, float scale, float pitch)
    {
        if (clip == null || uiAudioSource == null) return;
        uiAudioSource.pitch = pitch;
        uiAudioSource.PlayOneShot(clip, sfxVolume * scale);
    }
}
