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
            if (dialogue.TryStart(receipt, courier, memory.LearnBoardDescription,
                memory.HasBoard ? () => ReturnBoard(courier, memory) : null))
                bag.DeliverTo(deliveryAddress);
        }
        else if (memory.HasBoard)
            dialogue.TryStart(offerReturn, courier, onOptionalAction: () => ReturnBoard(courier, memory));
        else
            dialogue.TryStart(introduction, courier, memory.LearnBoardDescription);
    }

    private void ReturnBoard(GameObject courier, CourierMemory memory)
    {
        memory.ReturnBoard();
        if (courier.TryGetComponent(out PlayerController movement)) movement.PutAwaySkateboard();
        dialogue.TryStart(boardReturned, courier);
    }
}
