using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public sealed class PostOffice : MonoBehaviour, IInteractable
{
    public const string RoomPath = "Assets/_Game/Scenes/PostOfficeInterior.unity";
    public static event Action DoorUsed;

    [SerializeField] private GameObject townMap;
    [SerializeField] private Transform streetArrival;

    private PlayerLoopReset courier;
    private CameraFollow2D cameraFollow;
    private Rect streetBounds;
    private Camera worldCamera;
    private PixelPerfectCamera pixelCamera;
    private Color streetBackdrop;
    private Vector2Int streetResolution;
    private PostOfficeRoom room;
    private bool transitioning;
    private bool resumeClock;
    public bool IsInteriorLoaded => room != null && !transitioning;

    private void Start()
    {
        // Scene reload discards duplicate copies of the persistent courier and camera.
        courier = FindFirstObjectByType<PlayerLoopReset>();
        cameraFollow = FindFirstObjectByType<CameraFollow2D>();
        if (courier == null || cameraFollow == null)
        {
            Debug.LogError("The post office requires the active courier and world camera.");
            enabled = false;
            return;
        }

        streetBounds = cameraFollow.WorldBounds;
        worldCamera = cameraFollow.GetComponent<Camera>();
        pixelCamera = cameraFollow.GetComponent<PixelPerfectCamera>();
        streetBackdrop = worldCamera.backgroundColor;
        if (pixelCamera != null)
            streetResolution = new Vector2Int(pixelCamera.refResolutionX, pixelCamera.refResolutionY);
        StartCoroutine(Enter(initialArrival: true));
    }

    public void Interact(GameObject interactor)
    {
        if (enabled && interactor == courier.gameObject && room == null && !transitioning && !GameManager.isResetting)
        {
            DoorUsed?.Invoke();
            StartCoroutine(Enter(initialArrival: false));
        }
    }

    public void Leave(GameObject interactor)
    {
        if (enabled && interactor == courier.gameObject && room != null && !transitioning && !GameManager.isResetting)
        {
            DoorUsed?.Invoke();
            StartCoroutine(Exit());
        }
    }

    private IEnumerator Enter(bool initialArrival)
    {
        if (!Application.CanStreamedLevelBeLoaded(RoomPath))
        {
            Debug.LogError($"Add {RoomPath} to the build scene list before opening the post office.");
            yield break;
        }

        transitioning = true;
        GlobalClockManager clock = GlobalClockManager.Instance;
        resumeClock = clock != null && clock.IsClockRunning;
        if (clock != null)
            clock.StopClock(false);
        Time.timeScale = 0f;
        ScreenFader fader = ScreenFader.Instance;
        bool fade = !initialArrival && fader != null;
        if (fade)
            yield return fader.FadeOut();

        Scene interior = SceneManager.GetSceneByPath(RoomPath);
        if (!interior.isLoaded)
        {
            yield return SceneManager.LoadSceneAsync(RoomPath, LoadSceneMode.Additive);
            interior = SceneManager.GetSceneByPath(RoomPath);
        }
        room = FindRoom(interior);

        if (room != null)
        {
            if (townMap != null) townMap.SetActive(false);
            ConfigureCamera(room.CameraBounds, room.Backdrop, room.ReferenceResolution);
            MoveCourier(initialArrival ? room.SpawnPosition : room.DoorArrival);
        }
        else
        {
            Debug.LogError("The Post Office interior scene has no room marker.");
            yield return SceneManager.UnloadSceneAsync(interior);
            if (resumeClock && clock != null) clock.StartClock();
        }

        if (fade)
            yield return fader.FadeIn();
        Time.timeScale = 1f;
        transitioning = false;
    }

    private static PostOfficeRoom FindRoom(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
            if (root.TryGetComponent(out PostOfficeRoom marker))
                return marker;
        return null;
    }

    private IEnumerator Exit()
    {
        transitioning = true;
        Time.timeScale = 0f;
        ScreenFader fader = ScreenFader.Instance;
        if (fader != null)
            yield return fader.FadeOut();

        yield return ReturnToStreet();

        if (fader != null)
            yield return fader.FadeIn();
        if (resumeClock && GlobalClockManager.Instance != null)
            GlobalClockManager.Instance.StartClock();
        Time.timeScale = 1f;
        transitioning = false;
    }

    internal IEnumerator CloseForTheNight()
    {
        // The night sequence owns the fade and restarts the clock after the jump.
        if (room != null)
            yield return ReturnToStreet();
        else if (courier != null && streetArrival != null)
            MoveCourier(streetArrival.position);
        enabled = false;
    }

    private IEnumerator ReturnToStreet()
    {
        Scene interior = room.gameObject.scene;
        room = null;
        RestoreStreetCamera();
        MoveCourier(streetArrival.position);
        if (townMap != null) townMap.SetActive(true);
        yield return SceneManager.UnloadSceneAsync(interior);
    }

    internal void RestoreStreetCamera()
    {
        if (courier != null && cameraFollow != null && worldCamera != null)
            ConfigureCamera(streetBounds, streetBackdrop, streetResolution);
    }

    private void MoveCourier(Vector2 position)
    {
        courier.TeleportForSceneTransition(position);
        cameraFollow.SnapToTarget();
    }

    private void ConfigureCamera(Rect bounds, Color backdrop, Vector2Int referenceResolution)
    {
        cameraFollow.Configure(courier.transform, bounds);
        worldCamera.backgroundColor = backdrop;
        if (pixelCamera == null) return;
        pixelCamera.refResolutionX = referenceResolution.x;
        pixelCamera.refResolutionY = referenceResolution.y;
    }
}
