using UnityEngine;

public sealed class SkaterDelivery : MonoBehaviour, IInteractable
{
    [SerializeField] private BuildingDataSO deliveryAddress;
    [SerializeField] private DialogueController dialogue;
    [SerializeField] private DialogueDataSO introduction;
    [SerializeField] private DialogueDataSO receipt;
    [SerializeField] private DialogueDataSO offerReturn;
    [SerializeField] private DialogueDataSO boardReturned;

    public void Interact(GameObject courier)
    {
        if (courier == null || dialogue.IsOpen ||
            !courier.TryGetComponent(out ParcelInventory bag) ||
            !courier.TryGetComponent(out CourierMemory memory))
            return;

        if (bag.HasDeliveryFor(deliveryAddress))
        {
            if (dialogue.TryStart(receipt, courier, () => OnBoardDescribed(memory),
                memory.HasBoard ? () => ReturnBoard(courier, memory) : null))
                bag.DeliverTo(deliveryAddress);
        }
        else if (memory.HasBoard)
            dialogue.TryStart(offerReturn, courier, onOptionalAction: () => ReturnBoard(courier, memory));
        else
            dialogue.TryStart(introduction, courier, () => OnBoardDescribed(memory));
    }

    private static void OnBoardDescribed(CourierMemory memory)
    {
        memory.LearnBoardDescription();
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
