using UnityEngine;

public sealed class MorningShift : MonoBehaviour
{
    [SerializeField] private DialogueController dialogue;
    [SerializeField] private KioskTwinsQuest twins;
    [SerializeField] private DialogueDataSO firstDayIntro;
    [SerializeField] private DialogueDataSO firstResetReaction;
    [SerializeField] private PostOffice postOffice;
    [SerializeField, Min(1)] private int expectedDeliveries = 4;

    private GlobalClockManager clock;
    private ParcelInventory parcels;
    private CourierMemory memory;
    private GameTime closingTime;
    private DialogueDataSO recap;
    private bool ended;
    private bool introShown;

    private void Start()
    {
        clock = GlobalClockManager.Instance;
        GameObject courier = GameObject.FindWithTag("Player");
        if (clock == null || courier == null || dialogue == null || postOffice == null ||
            !courier.TryGetComponent(out parcels) || !courier.TryGetComponent(out memory))
        {
            Debug.LogError("Morning Shift needs the clock, courier, dialogue and post office.", this);
            enabled = false;
            return;
        }
        closingTime = new GameTime(clock.gameClockEndHour, 0, 0);
        clock.SubscribeToGameTime(closingTime, EndMorning);
    }

    private void OnDestroy()
    {
        if (clock != null) clock.UnsubscribeFromGameTime(closingTime, EndMorning);
        if (recap != null) Destroy(recap);
    }

    private void EndMorning()
    {
        clock.StopClock(false);
        ended = true;
        recap = ScriptableObject.CreateInstance<DialogueDataSO>();
        string time = $"{clock.gameClockEndHour:D2}:00";
        string twinsResult = twins != null && twins.Completed
            ? "Ada and Teo got their orders." : "The twins are packing up their kiosks.";
        recap.lines = new[]
        {
            new DialogueDataSO.Line
            {
                speaker = "End of the morning",
                text = $"{time} · {parcels.DeliveryCount}/{expectedDeliveries} postal deliveries signed.\n{twinsResult}\n\nPress E or Enter to start another morning."
            }
        };
    }

    private void Update()
    {
        var manager = GameManager.Instance;
        if (manager == null || GameManager.isResetting || Time.timeScale <= 0f || dialogue.IsOpen) return;

        if (ended)
        {
            dialogue.TryStart(recap, parcels.gameObject, manager.ResetGameLoop);
            return;
        }

        if (!postOffice.IsInteriorLoaded) return;
        if (memory.Morning == 0 && !introShown && firstDayIntro != null)
            introShown = dialogue.TryStart(firstDayIntro, parcels.gameObject);
        else if (memory.Morning == 1 && !memory.ReactedToReset && firstResetReaction != null &&
            dialogue.TryStart(firstResetReaction, parcels.gameObject))
            memory.MarkResetReaction();
    }
}
