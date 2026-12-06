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
            dialogue.TryStart(beforeUnloading, courier);
        else if (now < unloadingEnds.ToTotalSeconds())
            dialogue.TryStart(duringUnloading, courier, () => notebook.Discover(addressEvidence));
        else
            dialogue.TryStart(afterUnloading, courier);
    }
}
