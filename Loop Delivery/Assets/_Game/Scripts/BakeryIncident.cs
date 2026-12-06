using UnityEngine;

[RequireComponent(typeof(BuildingDoor))]
public sealed class BakeryIncident : MonoBehaviour
{
    [SerializeField] private GameTime deadline = new(7, 30, 0);
    [SerializeField] private SpriteRenderer bakeryFacade;
    [SerializeField] private GameObject fireDamage;
    [SerializeField] private Color scorchedColor = new Color32(105, 91, 87, 255);
    [SerializeField] private DialogueDataSO busyBaker;
    [SerializeField] private DialogueDataSO lateReceipt;
    [SerializeField] private DialogueDataSO rescueReceipt;

    private GlobalClockManager clock;
    public bool Burned { get; private set; }
    public bool Saved { get; private set; }

    private void Start()
    {
        clock = GlobalClockManager.Instance;
        if (clock == null) return;
        clock.SubscribeToGameTime(deadline, Ignite);
        if (PastDeadline) Ignite();
    }

    private void OnDestroy()
    {
        if (clock != null) clock.UnsubscribeFromGameTime(deadline, Ignite);
    }

    private bool PastDeadline => clock != null && clock.GetCurrentGameTimeInSeconds() >= deadline.ToTotalSeconds();

    public bool CanHandOff(GameObject courier)
    {
        if (PastDeadline)
            Ignite();

        return true;
    }

    public DialogueDataSO TakeReceipt(GameObject courier)
    {
        CourierMemory memory = courier != null ? courier.GetComponent<CourierMemory>() : null;
        TaskManager tasks = TaskManager.EnsureInstance();

        if (Burned)
        {
            if (memory != null) memory.LearnBakeryFire();
            tasks.CompleteTask("bakery_curiosity", notify: true);
            tasks.AddOrUpdateTask("bakery_save",
                "Save Rosa's bakery next morning (before 07:30)",
                "On the next loop, rush the oven valve to The Bakery before 07:30.",
                persistAcrossLoops: true);
            return lateReceipt;
        }

        Saved = true;
        tasks.CompleteTask("bakery_save", notify: true);
        if (memory == null || !memory.KnowsBakeryFire)
        {
            tasks.AddOrUpdateTask("bakery_curiosity",
                "(Optional) See what happens at the Bakery after 07:30",
                "On the next loop, wait until after 07:30 to deliver Rosa's valve and see what happens.",
                persistAcrossLoops: true);
        }
        return rescueReceipt;
    }

    private void Ignite()
    {
        if (Saved || Burned) return;
        Burned = true;
        if (bakeryFacade != null) bakeryFacade.color = scorchedColor;
        if (fireDamage != null) fireDamage.SetActive(true);
    }
}