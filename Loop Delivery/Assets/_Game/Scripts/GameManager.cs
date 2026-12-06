using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-90)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private bool isGamePaused = false;

    [SerializeField] private GameTime loopResetTime = new GameTime(24, 0, 0);
    [SerializeField] private bool autoResetAtLoopTime;
    [SerializeField] private ScreenFader fader;
    [SerializeField] private PlayerLoopReset player;
    [SerializeField] private CameraFollow2D cameraFollow;

    public static bool isResetting = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        Instance = null;
        isResetting = false;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            if (Instance.gameObject.scene == gameObject.scene) return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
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
        if (autoResetAtLoopTime && FindFirstObjectByType<MorningShift>() == null &&
            FindFirstObjectByType<PrototypeForcedNightEvent>() == null && GlobalClockManager.Instance != null)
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
        if (GlobalClockManager.Instance != null)
            GlobalClockManager.Instance.StopClock(false);
        isGamePaused = false;
        Time.timeScale = 0f;

        ScreenFader screen = fader != null ? fader : ScreenFader.Instance;
        if (screen != null) yield return screen.FadeOut();

        if (player == null) player = FindFirstObjectByType<PlayerLoopReset>();
        if (cameraFollow == null) cameraFollow = FindFirstObjectByType<CameraFollow2D>();
        if (player != null && player.TryGetComponent(out ParcelInventory inventory))
            inventory.ResetInventory();
        if (player != null && player.TryGetComponent(out CourierMemory memory))
            memory.BeginNewMorning();
        if (player != null && player.TryGetComponent(out PlayerController movement))
            movement.ResetTransportForMorning();
        if (TaskManager.Instance != null)
            TaskManager.Instance.ResetForNewLoop();

        // The camera survives the scene. The next post office needs the street settings to exit correctly.
        var postOffice = FindFirstObjectByType<PostOffice>();
        if (postOffice != null) postOffice.RestoreStreetCamera();
        yield return SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);

        if (FindFirstObjectByType<PostOffice>() == null)
        {
            GameObject spawn = GameObject.FindWithTag("Respawn");
            if (player != null && spawn != null) player.ResetForNewLoop(spawn.transform.position);
            if (cameraFollow != null) cameraFollow.SnapToTarget();
            SubscribeToClock();
            Time.timeScale = 1f;
        }

        yield return new WaitForSecondsRealtime(0.5f);
        if (screen != null) yield return screen.FadeIn();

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
