using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-90)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private bool isGamePaused = false;

    [SerializeField] private GameTime loopResetTime = new GameTime(24, 0, 0);
    [Tooltip("When false, GameManager only resets when triggered by events (e.g. PrototypeForcedNightEvent at 00:00).")]
    [SerializeField] private bool autoResetAtLoopTime = false;
    [SerializeField] private ScreenFader fader;
    [SerializeField] private PlayerLoopReset player;
    [SerializeField] private CameraFollow2D cameraFollow;

    public static bool isResetting = false;

    void Awake()
    {
        if (Instance != null && Instance != this) return;
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void Start()
    {
        if (GlobalClockManager.Instance == null)
        {
            Debug.LogError("GlobalClockManager instance not found. Ensure that a GlobalClockManager exists in the scene.");
            return;
        }
        SubscribeToClock();
    }

    private void SubscribeToClock()
    {
        if (!autoResetAtLoopTime) return;
        if (FindFirstObjectByType<PrototypeForcedNightEvent>() != null) return;
        if (GlobalClockManager.Instance != null)
            GlobalClockManager.Instance.SubscribeToGameTime(loopResetTime, ResetGameLoop);
    }

    public void ResetGameLoop()
    {
        if (isResetting) return;
        StartCoroutine(ResetLoop());
    }

    private IEnumerator ResetLoop()
    {
        Debug.Log("Resetting game loop...");

        isResetting = true;
        ResumeGame();

        if (fader == null) fader = ScreenFader.Instance;
        if (fader != null) yield return fader.FadeOut();

        yield return SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);

        if (player == null) player = FindFirstObjectByType<PlayerLoopReset>();
        if (cameraFollow == null) cameraFollow = FindFirstObjectByType<CameraFollow2D>();

        GameObject respawn = GameObject.FindWithTag("Respawn");
        if (player != null && respawn != null)
            player.ResetForNewLoop(respawn.transform.position);
        if (cameraFollow != null)
            cameraFollow.SnapToTarget();

        SubscribeToClock();   // the reload created a brand-new clock

        yield return new WaitForSecondsRealtime(0.5f);
        if (fader != null) yield return fader.FadeIn();

        isResetting = false;
    }

    public void PauseGame()
    {
        isGamePaused = true;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isGamePaused = false;
        Time.timeScale = 1f;
    }

    public bool IsGamePaused()
    {
        return isGamePaused;
    }
}