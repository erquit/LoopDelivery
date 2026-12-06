using UnityEngine;

public sealed class MysteryParcel : MonoBehaviour, IInteractable
{
    [SerializeField] private NotebookEntryDataSO labelFragment;
    [SerializeField] private DialogueDataSO inspect;
    [SerializeField] private NotebookEntryDataSO addressEvidence;
    [SerializeField] private NotebookEntryDataSO identifiedAddress;
    [SerializeField] private DialogueDataSO match;

    public void Interact(GameObject courier)
    {
        var dialogue = FindFirstObjectByType<DialogueController>();
        if (dialogue == null || courier == null || !courier.TryGetComponent(out ClueInventory notebook))
            return;

        if (notebook.IsDiscovered(addressEvidence))
            dialogue.TryStart(match, courier, () =>
            {
                notebook.Discover(labelFragment);
                notebook.Discover(identifiedAddress);
                TaskManager tasks = TaskManager.EnsureInstance();
                tasks.CompleteTask("parcel_0000_check", notify: false);
                tasks.CompleteTask("parcel_0000_return", notify: true);
            });
        else
            dialogue.TryStart(inspect, courier, () =>
            {
                notebook.Discover(labelFragment);
                if (!notebook.IsDiscovered(identifiedAddress))
                    TaskManager.EnsureInstance().AddOrUpdateTask("parcel_0000_check",
                        "Investigate Parcel #0000's symbol",
                        "Look around Oakhaven for the 'sun over three waves' mark (try helping Ada & Teo in Central Plaza).",
                        persistAcrossLoops: true);
            });
    }
}