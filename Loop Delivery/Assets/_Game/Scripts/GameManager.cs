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

        yield return fader.FadeOut();
        yield return SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);

        player.ResetForNewLoop(GameObject.FindWithTag("Respawn").transform.position);
        cameraFollow.SnapToTarget();   // or vcam.PreviousStateIsValid = false;
        SubscribeToClock();   // the reload created a brand-new clock

        yield return new WaitForSecondsRealtime(0.5f);
        yield return fader.FadeIn();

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