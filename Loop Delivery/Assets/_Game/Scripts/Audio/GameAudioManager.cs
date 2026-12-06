using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class GameAudioManager : MonoBehaviour
{
    public static GameAudioManager Instance { get; private set; }

    [Header("Volume")]
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.85f;

    [Header("Gameplay SFX")]
    [Tooltip("Played when receiving parcels from the Boss.")]
    [SerializeField] private AudioClip parcelsReceivedClip;
    [Tooltip("Played when a parcel delivery is accepted or the shift is completed.")]
    [SerializeField] private AudioClip deliveryConfirmedClip;
    [Tooltip("Played on wrong delivery address or pending-deliveries reminder.")]
    [SerializeField] private AudioClip errorClip;
    [Tooltip("Played when discovering a new clue.")]
    [SerializeField] private AudioClip clueDiscoveredClip;

    [Header("UI SFX")]
    [Tooltip("Played when opening or closing the Tab ledger or Paper Minimap.")]
    [SerializeField] private AudioClip bookOpenClip;
    [Tooltip("Played when advancing dialogue, switching tabs, or pinning a landmark.")]
    [SerializeField] private AudioClip uiClickClip;

    [Header("Background Music")]
    [Tooltip("Cozy daytime loop track (07:00 - 18:30). Continues seamlessly from Title Screen if same clip.")]
    [SerializeField] private AudioClip dayMusicClip;
    [Tooltip("Optional dusk track (18:30 - 20:00). Falls back to Day Music if empty.")]
    [SerializeField] private AudioClip duskMusicClip;
    [Tooltip("Night / final-hour track (20:00 - 00:00). Crossfades in gradually at night.")]
    [SerializeField] private AudioClip nightMusicClip;
    [Tooltip("Adjustable loudness for daytime music (lowered by default for loud source tracks).")]
    [SerializeField, Range(0f, 1f)] private float dayMusicVolume = 0.2f;
    [Tooltip("Adjustable loudness for dusk/night music.")]
    [SerializeField, Range(0f, 1f)] private float nightMusicVolume = 0.2f;
    [SerializeField, Min(0.2f)] private float musicCrossfadeSeconds = 2.2f;

    private AudioSource sfxSource;
    private bool isPlayingNightTrack;
    private readonly HashSet<BossNPC> bosses = new();
    private BuildingDoor[] doors;
    private ClueInventory[] clueInventories;
    private PlayerController[] players;
    private TabMenu[] tabMenus;
    private MinimapController[] minimaps;
    private DialogueController[] dialogueControllers;
    private DepotDoor[] depotDoors;

    private int lastParcelFrame = -1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        SettingsPanelController.ApplySavedSettings();

        sfxSource = GetComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;
    }

    private void Start()
    {
        if (GlobalClockManager.Instance != null)
        {
            GlobalClockManager.Instance.OnTimeOfDayChanged += HandleTimeOfDayChanged;
            UpdateMusicForTimeOfDay(GlobalClockManager.Instance.GetCurrentTimeOfDay());
        }
        else
        {
            PlayMusicClip(dayMusicClip, dayMusicVolume, 1.0f);
        }
    }

    private void OnValidate()
    {
        if (Application.isPlaying && MusicPlayer.Instance != null)
            MusicPlayer.Instance.UpdateLiveVolume(isPlayingNightTrack ? nightMusicVolume : dayMusicVolume);
    }

    private void OnEnable()
    {
        foreach (BossNPC boss in FindObjectsByType<BossNPC>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            SubscribeToBoss(boss);
        SceneManager.sceneLoaded += HandleSceneLoaded;
        SceneManager.sceneUnloaded += HandleSceneUnloaded;
        PostOffice.DoorUsed += HandleDepotDoorUsed;

        doors = FindObjectsByType<BuildingDoor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (BuildingDoor door in doors)
        {
            door.OnDeliveryAccepted += HandleDeliveryAccepted;
            door.OnWrongAddress += HandleWrongAddress;
        }

        clueInventories = FindObjectsByType<ClueInventory>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach (ClueInventory inv in clueInventories)
            inv.OnClueDiscovered += HandleClueDiscovered;

        players = FindObjectsByType<PlayerController>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach (PlayerController pc in players)
        {
            pc.OnBikeUnlocked += HandleBikeUnlocked;
            pc.OnBikeToggled += HandleBikeToggled;
        }

        tabMenus = FindObjectsByType<TabMenu>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (TabMenu menu in tabMenus)
        {
            menu.OnNotebookToggled += HandlePaperToggled;
            menu.OnTabChanged += HandleTabChanged;
        }

        minimaps = FindObjectsByType<MinimapController>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (MinimapController map in minimaps)
        {
            map.OnMapToggled += HandlePaperToggled;
            map.OnPinChanged += HandlePinChanged;
        }

        dialogueControllers = FindObjectsByType<DialogueController>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (DialogueController dc in dialogueControllers)
            dc.OnLineAdvanced += HandleDialogueAdvance;

        depotDoors = FindObjectsByType<DepotDoor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (DepotDoor door in depotDoors)
            door.OnDoorUsed += HandleDepotDoorUsed;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneUnloaded -= HandleSceneUnloaded;
        PostOffice.DoorUsed -= HandleDepotDoorUsed;
        foreach (BossNPC boss in bosses)
        {
            if (boss == null) continue;
            boss.OnParcelsGiven -= HandleParcelsGiven;
            boss.OnDeliveriesPending -= HandleDeliveriesPending;
            boss.OnShiftCompleted -= HandleShiftCompleted;
        }
        bosses.Clear();

        if (doors != null)
        {
            foreach (BuildingDoor door in doors)
            {
                if (door == null) continue;
                door.OnDeliveryAccepted -= HandleDeliveryAccepted;
                door.OnWrongAddress -= HandleWrongAddress;
            }
        }

        if (clueInventories != null)
        {
            foreach (ClueInventory inv in clueInventories)
            {
                if (inv == null) continue;
                inv.OnClueDiscovered -= HandleClueDiscovered;
            }
        }

        if (players != null)
        {
            foreach (PlayerController pc in players)
            {
                if (pc == null) continue;
                pc.OnBikeUnlocked -= HandleBikeUnlocked;
                pc.OnBikeToggled -= HandleBikeToggled;
            }
        }

        if (tabMenus != null)
        {
            foreach (TabMenu menu in tabMenus)
            {
                if (menu == null) continue;
                menu.OnNotebookToggled -= HandlePaperToggled;
                menu.OnTabChanged -= HandleTabChanged;
            }
        }

        if (minimaps != null)
        {
            foreach (MinimapController map in minimaps)
            {
                if (map == null) continue;
                map.OnMapToggled -= HandlePaperToggled;
                map.OnPinChanged -= HandlePinChanged;
            }
        }

        if (dialogueControllers != null)
        {
            foreach (DialogueController dc in dialogueControllers)
            {
                if (dc == null) continue;
                dc.OnLineAdvanced -= HandleDialogueAdvance;
            }
        }

        if (depotDoors != null)
        {
            foreach (DepotDoor door in depotDoors)
            {
                if (door == null) continue;
                door.OnDoorUsed -= HandleDepotDoorUsed;
            }
        }
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Additive || scene.path != PostOffice.RoomPath) return;
        foreach (GameObject root in scene.GetRootGameObjects())
            foreach (BossNPC boss in root.GetComponentsInChildren<BossNPC>(true))
                SubscribeToBoss(boss);
    }

    private void HandleSceneUnloaded(Scene scene)
    {
        if (scene.path == PostOffice.RoomPath) bosses.RemoveWhere(boss => boss == null);
    }

    private void SubscribeToBoss(BossNPC boss)
    {
        if (!bosses.Add(boss)) return;
        boss.OnParcelsGiven += HandleParcelsGiven;
        boss.OnDeliveriesPending += HandleDeliveriesPending;
        boss.OnShiftCompleted += HandleShiftCompleted;
    }

    private void OnDestroy()
    {
        if (GlobalClockManager.Instance != null)
            GlobalClockManager.Instance.OnTimeOfDayChanged -= HandleTimeOfDayChanged;
        if (Instance == this)
            Instance = null;
    }

    private void HandleTimeOfDayChanged(GlobalClockManager.TimeOfDay timeOfDay)
    {
        UpdateMusicForTimeOfDay(timeOfDay);
    }

    private void UpdateMusicForTimeOfDay(GlobalClockManager.TimeOfDay timeOfDay)
    {
        bool nightPhase = timeOfDay == GlobalClockManager.TimeOfDay.Night;
        AudioClip target = timeOfDay switch
        {
            GlobalClockManager.TimeOfDay.Night => nightMusicClip != null ? nightMusicClip : (duskMusicClip != null ? duskMusicClip : dayMusicClip),
            GlobalClockManager.TimeOfDay.Dusk => duskMusicClip != null ? duskMusicClip : dayMusicClip,
            _ => dayMusicClip
        };
        isPlayingNightTrack = nightPhase && target == nightMusicClip;
        float vol = isPlayingNightTrack ? nightMusicVolume : dayMusicVolume;
        PlayMusicClip(target, vol, musicCrossfadeSeconds);
    }

    public void PlayMusicClip(AudioClip clip, float volume, float fadeSeconds = 1.5f)
    {
        if (clip == null) return;
        MusicPlayer.EnsureInstance().PlayOrKeep(clip, volume, fadeSeconds);
    }

    private void HandleParcelsGiven(GameObject _)
    {
        lastParcelFrame = Time.frameCount;
        Play(parcelsReceivedClip, 0.5f, 1f);
        StartCoroutine(PlayDelayed(deliveryConfirmedClip, 0.16f, 0.42f, 1f));
    }

    private void HandleDeliveriesPending(GameObject _) => Play(errorClip, 0.32f, 0.95f);
    private void HandleShiftCompleted(GameObject _) => Play(deliveryConfirmedClip, 0.5f, 1.15f);
    private void HandleDeliveryAccepted(GameObject _) => Play(deliveryConfirmedClip, 0.5f, 1f);
    private void HandleWrongAddress(GameObject _) => Play(errorClip, 0.45f, 1f);

    private void HandleClueDiscovered(NotebookEntryDataSO _)
    {
        // Slight stagger if the Boss grants both parcels and a clue in the same interaction
        if (Time.frameCount == lastParcelFrame)
            StartCoroutine(PlayDelayed(clueDiscoveredClip, 0.34f, 0.45f, 1f));
        else
            Play(clueDiscoveredClip, 0.48f, 1f);
    }

    private void HandlePaperToggled(bool opened) => Play(bookOpenClip, 0.42f, opened ? 1f : 0.9f);
    private void HandleTabChanged(int _) => Play(uiClickClip, 0.4f, 1f);
    private void HandlePinChanged(MinimapLandmark pin) => Play(uiClickClip, 0.4f, pin != null ? 1.08f : 0.92f);
    private void HandleDialogueAdvance() => Play(uiClickClip, 0.35f, 1f);
    private void HandleBikeUnlocked() => Play(clueDiscoveredClip, 0.5f, 1.08f);
    private void HandleBikeToggled(bool mounted) => Play(parcelsReceivedClip, 0.38f, mounted ? 1.12f : 0.88f);
    private void HandleDepotDoorUsed() => Play(bookOpenClip, 0.4f, 0.85f);

    public void Play(AudioClip clip, float volumeScale = 1f, float pitch = 1f)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.pitch = pitch;
        sfxSource.PlayOneShot(clip, sfxVolume * volumeScale);
    }

    private IEnumerator PlayDelayed(AudioClip clip, float delaySeconds, float volumeScale, float pitch)
    {
        yield return new WaitForSecondsRealtime(delaySeconds);
        Play(clip, volumeScale, pitch);
    }
}
