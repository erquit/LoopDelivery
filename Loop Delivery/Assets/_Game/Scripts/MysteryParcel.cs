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
            });
        else
            dialogue.TryStart(inspect, courier, () => notebook.Discover(labelFragment));
    }
}
