using UnityEngine;

public sealed class MorningShift : MonoBehaviour
{
    [SerializeField] private DialogueController dialogue;
    [SerializeField] private KioskTwinsQuest twins;
    [SerializeField] private DialogueDataSO firstResetReaction;
    [SerializeField, Min(1)] private int expectedDeliveries = 4;

    private GlobalClockManager clock;
    private ParcelInventory parcels;
    private CourierMemory memory;
    private GameTime closingTime;
    private DialogueDataSO recap;
    private bool ended;

    private void Start()
    {
        clock = GlobalClockManager.Instance;
        GameObject courier = GameObject.FindWithTag("Player");
        parcels = courier.GetComponent<ParcelInventory>();
        memory = courier.GetComponent<CourierMemory>();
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
        string twinsResult = twins.Completed ? "Ada and Teo got their orders." : "The twins are packing up their kiosks.";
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
        if (GameManager.isResetting) return;

        if (ended)
            dialogue.TryStart(recap, parcels.gameObject, GameManager.Instance.ResetGameLoop);
        else if (memory != null && memory.Morning == 1 && !memory.ReactedToReset &&
            dialogue.TryStart(firstResetReaction, parcels.gameObject))
            memory.MarkResetReaction();
    }
}
