using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-90)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private bool isGamePaused = false;

    [SerializeField] private GameTime loopResetTime = new GameTime(8, 0, 0);
    [SerializeField] private ScreenFader fader;
    [SerializeField] private PlayerLoopReset player;
    [SerializeField] private CameraFollow2D cameraFollow;

    public static bool isResetting = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (GlobalClockManager.Instance == null)
        {
            Debug.LogError("GlobalClockManager instance not found. Ensure that a GlobalClockManager exists in the scene.");
            return;
        }
        if (FindFirstObjectByType<MorningShift>() == null)
            SubscribeToClock();
    }

    private void SubscribeToClock()
    {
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

        ScreenFader screen = fader != null ? fader : ScreenFader.Instance;
        if (screen != null) yield return screen.FadeOut();

        if (player != null && player.TryGetComponent(out ParcelInventory inventory))
            inventory.ResetInventory();
        if (player != null && player.TryGetComponent(out CourierMemory memory))
        {
            memory.BeginNewMorning();
            if (player.TryGetComponent(out PlayerController movement)) movement.DismountBike();
        }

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
