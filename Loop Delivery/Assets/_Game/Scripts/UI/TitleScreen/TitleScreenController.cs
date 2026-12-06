using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class TitleScreenController : MonoBehaviour
{
    [Header("Modular Config (swap artwork, texts & scene here)")]
    [SerializeField] private TitleScreenConfigSO config;

    [Header("Scene Visuals")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text titleShadowText;
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private TMP_Text footerText;

    [Header("Menu & Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private Button startGameButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private SettingsPanelController settingsPanel;
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private Button creditsBackButton;
    [SerializeField] private TMP_Text creditsBodyText;
    [SerializeField] private TMP_Text creditsFooterText;

    [Header("Transitions & Audio")]
    [SerializeField] private CanvasGroup fadeOverlay;
    [SerializeField] private AudioSource uiAudioSource;

    private bool isTransitioning;
    private TitleMenuButtonVisual[] buttonVisuals;

    private void Awake()
    {
        Time.timeScale = 1f;
        SettingsPanelController.ApplySavedSettings();
        ApplyConfig();

        if (uiAudioSource == null)
            uiAudioSource = GetComponent<AudioSource>();

        if (startGameButton != null)
            startGameButton.onClick.AddListener(HandleStartGame);
        if (settingsButton != null)
            settingsButton.onClick.AddListener(HandleOpenSettings);
        if (creditsButton != null)
            creditsButton.onClick.AddListener(HandleOpenCredits);
        if (exitButton != null)
            exitButton.onClick.AddListener(HandleExit);

        if (settingsPanel != null)
        {
            settingsPanel.gameObject.SetActive(false);
            settingsPanel.OnClosed += HandleSettingsClosed;
            settingsPanel.OnInteractionSfx += PlayClickSfx;
        }

        if (creditsPanel != null)
            creditsPanel.SetActive(false);
        if (creditsBackButton != null)
            creditsBackButton.onClick.AddListener(HandleCloseCredits);

        buttonVisuals = GetComponentsInChildren<TitleMenuButtonVisual>(true);
        foreach (TitleMenuButtonVisual visual in buttonVisuals)
            visual.OnHovered += PlayHoverSfx;
    }

    private void Start()
    {
        if (config != null && config.titleMusicClip != null)
            MusicPlayer.EnsureInstance().PlayOrKeep(config.titleMusicClip, config.musicVolume, 0.9f);

        if (fadeOverlay != null)
        {
            fadeOverlay.alpha = 1f;
            fadeOverlay.blocksRaycasts = true;
            float fadeIn = config != null ? config.fadeInDuration : 0.4f;
            StartCoroutine(FadeRoutine(1f, 0f, fadeIn));
        }
    }

    private void OnDestroy()
    {
        if (startGameButton != null)
            startGameButton.onClick.RemoveListener(HandleStartGame);
        if (settingsButton != null)
            settingsButton.onClick.RemoveListener(HandleOpenSettings);
        if (creditsButton != null)
            creditsButton.onClick.RemoveListener(HandleOpenCredits);
        if (exitButton != null)
            exitButton.onClick.RemoveListener(HandleExit);
        if (creditsBackButton != null)
            creditsBackButton.onClick.RemoveListener(HandleCloseCredits);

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

    private void OnValidate()
    {
        ApplyConfig();
        if (Application.isPlaying && config != null && MusicPlayer.Instance != null)
            MusicPlayer.Instance.UpdateLiveVolume(config.musicVolume);
    }

    [ContextMenu("Apply Config Now")]
    public void ApplyConfig()
    {
        if (config == null) return;

        if (titleText != null && !string.IsNullOrEmpty(config.gameTitle))
            titleText.text = config.gameTitle;
        if (titleShadowText != null && !string.IsNullOrEmpty(config.gameTitle))
            titleShadowText.text = config.gameTitle;
        if (subtitleText != null)
            subtitleText.text = config.subtitle ?? string.Empty;
        if (footerText != null)
            footerText.text = config.versionFooter ?? string.Empty;
        if (backgroundImage != null)
        {
            if (config.backgroundSprite != null)
                backgroundImage.sprite = config.backgroundSprite;
            backgroundImage.color = config.backgroundTint;
        }
        if (creditsBodyText != null && config.credits != null && config.credits.Length > 0)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < config.credits.Length; i++)
            {
                var entry = config.credits[i];
                if (i > 0) sb.AppendLine();
                sb.Append("<b>").Append(entry.memberName).Append("</b>");
                if (!string.IsNullOrWhiteSpace(entry.roleTag))
                    sb.Append("   <color=#AA4433>—  ").Append(entry.roleTag).Append("</color>");
            }
            creditsBodyText.text = sb.ToString();
        }
        if (creditsFooterText != null)
            creditsFooterText.text = config.creditsFooter ?? string.Empty;
    }

    private void Update()
    {
        if (isTransitioning || Keyboard.current == null) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (settingsPanel != null && settingsPanel.gameObject.activeSelf)
            {
                PlayClickSfx();
                settingsPanel.Close();
            }
            else if (creditsPanel != null && creditsPanel.activeSelf)
            {
                HandleCloseCredits();
            }
        }
    }

    private void HandleStartGame()
    {
        if (isTransitioning) return;
        StartCoroutine(StartGameRoutine());
    }

    private IEnumerator StartGameRoutine()
    {
        isTransitioning = true;
        PlayStartSfx();

        float fadeOut = config != null ? config.fadeOutDuration : 0.35f;
        float duckFactor = config != null ? config.transitionDuckFactor : 0.4f;
        if (MusicPlayer.Instance != null)
            MusicPlayer.Instance.DuckVolume(duckFactor, fadeOut);
        if (fadeOverlay != null)
            yield return FadeRoutine(fadeOverlay.alpha, 1f, fadeOut);

        string targetScene = config != null && !string.IsNullOrWhiteSpace(config.gameplaySceneName)
            ? config.gameplaySceneName
            : "Main";

        SceneManager.LoadScene(targetScene);
    }

    private void HandleOpenSettings()
    {
        if (isTransitioning || settingsPanel == null) return;
        PlayClickSfx();
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        settingsPanel.Open();
    }

    private void HandleSettingsClosed()
    {
        PlayClickSfx();
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    private void HandleOpenCredits()
    {
        if (isTransitioning || creditsPanel == null) return;
        PlayClickSfx();
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    private void HandleCloseCredits()
    {
        if (creditsPanel == null || !creditsPanel.activeSelf) return;
        PlayClickSfx();
        creditsPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    private void HandleExit()
    {
        if (isTransitioning) return;
        PlayClickSfx();
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator FadeRoutine(float from, float to, float duration)
    {
        if (fadeOverlay == null) yield break;
        fadeOverlay.blocksRaycasts = true;
        if (duration > 0f)
        {
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                fadeOverlay.alpha = Mathf.Lerp(from, to, t / duration);
                yield return null;
            }
        }
        fadeOverlay.alpha = to;
        fadeOverlay.blocksRaycasts = to > 0.01f;
    }

    private void PlayHoverSfx()
    {
        if (config != null) PlaySfx(config.hoverSfx, 0.32f, 1.06f);
    }

    private void PlayClickSfx()
    {
        if (config != null) PlaySfx(config.clickSfx, 0.5f, 1f);
    }

    private void PlayStartSfx()
    {
        if (config != null) PlaySfx(config.startGameSfx != null ? config.startGameSfx : config.clickSfx, 0.6f, 1f);
    }

    private void PlaySfx(AudioClip clip, float scale, float pitch)
    {
        if (clip == null || uiAudioSource == null) return;
        float vol = config != null ? config.sfxVolume : 0.7f;
        uiAudioSource.pitch = pitch;
        uiAudioSource.PlayOneShot(clip, vol * scale);
    }
}
