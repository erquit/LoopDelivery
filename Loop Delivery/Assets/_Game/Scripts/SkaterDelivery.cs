using UnityEngine;

public sealed class SkaterDelivery : MonoBehaviour, IInteractable
{
    [SerializeField] private BuildingDataSO deliveryAddress;
    [SerializeField] private DialogueController dialogue;
    [SerializeField] private DialogueDataSO introduction;
    [SerializeField] private DialogueDataSO receipt;
    [SerializeField] private DialogueDataSO offerReturn;
    [SerializeField] private DialogueDataSO boardReturned;
    [SerializeField] private DialogueDataSO afterBoardReturned;
    [SerializeField] private NotebookEntryDataSO boardDescriptionClue;

    private DialogueDataSO runtimeAfterBoardReturned;

    private void OnDestroy()
    {
        if (runtimeAfterBoardReturned != null)
            Destroy(runtimeAfterBoardReturned);
    }

    public void Interact(GameObject courier)
    {
        if (courier == null || dialogue.IsOpen ||
            !courier.TryGetComponent(out ParcelInventory bag) ||
            !courier.TryGetComponent(out CourierMemory memory))
            return;

        if (bag.HasDeliveryFor(deliveryAddress))
        {
            DialogueDataSO deliveryDialogue = memory.BoardReturnedToday
                ? GetAfterBoardReturnedDialogue()
                : receipt;
            if (dialogue.TryStart(deliveryDialogue, courier, () => OnBoardDescribed(courier, memory),
                memory.HasBoard ? () => ReturnBoard(courier, memory) : null))
                bag.DeliverTo(deliveryAddress);
        }
        else if (memory.HasBoard)
            dialogue.TryStart(offerReturn, courier, onOptionalAction: () => ReturnBoard(courier, memory));
        else if (memory.BoardReturnedToday)
            dialogue.TryStart(GetAfterBoardReturnedDialogue(), courier);
        else
            dialogue.TryStart(introduction, courier, () => OnBoardDescribed(courier, memory));
    }

    private DialogueDataSO GetAfterBoardReturnedDialogue()
    {
        if (afterBoardReturned != null) return afterBoardReturned;
        if (runtimeAfterBoardReturned == null)
        {
            runtimeAfterBoardReturned = ScriptableObject.CreateInstance<DialogueDataSO>();
            DialogueSpeakerSO speaker = boardReturned != null ? boardReturned.defaultSpeaker : null;
            runtimeAfterBoardReturned.defaultSpeaker = speaker;
            runtimeAfterBoardReturned.lines = new[]
            {
                new DialogueDataSO.Line
                {
                    speakerProfile = speaker,
                    text = "Thanks again for bringing my skate back! Feels good having it with me again. Good luck with the rest of your route!"
                }
            };
        }
        return runtimeAfterBoardReturned;
    }

    private void OnBoardDescribed(GameObject courier, CourierMemory memory)
    {
        memory.LearnBoardDescription();
        if (boardDescriptionClue != null && courier != null && courier.TryGetComponent(out ClueInventory notebook))
            notebook.Discover(boardDescriptionClue);
        if (!memory.HasBoard && !memory.BoardReturnedToday)
        {
            TaskManager.EnsureInstance().AddOrUpdateTask("borrow_skate",
                "Grab Nico's skateboard",
                "Borrow the blue board with a crooked sun from Lost & Found in the Post Office.");
        }
    }

    private void ReturnBoard(GameObject courier, CourierMemory memory)
    {
        memory.ReturnBoard();
        if (courier.TryGetComponent(out PlayerController movement)) movement.PutAwaySkateboard();
        TaskManager tasks = TaskManager.EnsureInstance();
        tasks.CompleteTask("borrow_skate", notify: false);
        tasks.CompleteTask("return_skate", notify: true);
        dialogue.TryStart(boardReturned, courier);
    }
}
