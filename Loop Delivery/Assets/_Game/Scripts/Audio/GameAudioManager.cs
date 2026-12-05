using System.Collections;
using UnityEngine;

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

    private AudioSource sfxSource;
    private BossNPC[] bosses;
    private BuildingDoor[] doors;
    private ClueInventory[] clueInventories;
    private TabMenu[] tabMenus;
    private MinimapController[] minimaps;
    private DialogueController[] dialogueControllers;

    private int lastParcelFrame = -1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        sfxSource = GetComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;
    }

    private void OnEnable()
    {
        bosses = FindObjectsByType<BossNPC>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (BossNPC boss in bosses)
        {
            boss.OnParcelsGiven += HandleParcelsGiven;
            boss.OnDeliveriesPending += HandleDeliveriesPending;
            boss.OnShiftCompleted += HandleShiftCompleted;
        }

        doors = FindObjectsByType<BuildingDoor>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (BuildingDoor door in doors)
        {
            door.OnDeliveryAccepted += HandleDeliveryAccepted;
            door.OnWrongAddress += HandleWrongAddress;
        }

        clueInventories = FindObjectsByType<ClueInventory>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (ClueInventory inv in clueInventories)
            inv.OnClueDiscovered += HandleClueDiscovered;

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
    }

    private void OnDisable()
    {
        if (bosses != null)
        {
            foreach (BossNPC boss in bosses)
            {
                if (boss == null) continue;
                boss.OnParcelsGiven -= HandleParcelsGiven;
                boss.OnDeliveriesPending -= HandleDeliveriesPending;
                boss.OnShiftCompleted -= HandleShiftCompleted;
            }
        }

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
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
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
