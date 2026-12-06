using UnityEngine;

public sealed class CanalWitness : MonoBehaviour, IInteractable
{
    [SerializeField] private DialogueController dialogue;
    [SerializeField] private DialogueDataSO beforeUnloading;
    [SerializeField] private DialogueDataSO duringUnloading;
    [SerializeField] private DialogueDataSO afterUnloading;
    [SerializeField] private NotebookEntryDataSO addressEvidence;
    [SerializeField] private GameTime unloadingStarts = new(10, 0, 0);
    [SerializeField] private GameTime unloadingEnds = new(10, 35, 0);

    public void Interact(GameObject courier)
    {
        if (courier == null || !courier.TryGetComponent(out ClueInventory notebook)) return;
        uint now = GlobalClockManager.Instance.GetCurrentGameTimeInSeconds();
        if (now < unloadingStarts.ToTotalSeconds())
        {
            dialogue.TryStart(beforeUnloading, courier, () =>
            {
                if (!notebook.IsDiscovered(addressEvidence))
                    TaskManager.EnsureInstance().AddOrUpdateTask("canal_bridge_simo",
                        "Investigate Canal Bridge (10:00–10:35)",
                        "Return to Simo at Canal Bridge between 10:00 and 10:35 while the supply barge unloads.",
                        persistAcrossLoops: true);
            });
        }
        else if (now < unloadingEnds.ToTotalSeconds())
        {
            dialogue.TryStart(duringUnloading, courier, () =>
            {
                notebook.Discover(addressEvidence);
                TaskManager tasks = TaskManager.EnsureInstance();
                tasks.CompleteTask("canal_bridge_simo", notify: true);
                tasks.CompleteTask("parcel_0000_check", notify: false);
                tasks.AddOrUpdateTask("parcel_0000_return",
                    "Match address on Parcel #0000",
                    "Go back to Parcel #0000 inside the Post Office with Simo's Meridian House clue.",
                    persistAcrossLoops: true);
            });
        }
        else
        {
            dialogue.TryStart(afterUnloading, courier, () =>
            {
                if (!notebook.IsDiscovered(addressEvidence))
                    TaskManager.EnsureInstance().AddOrUpdateTask("canal_bridge_simo",
                        "Investigate Canal Bridge (10:00–10:35)",
                        "Missed today's barge — talk to Simo between 10:00 and 10:35 on the next loop.",
                        persistAcrossLoops: true);
            });
        }
    }
}