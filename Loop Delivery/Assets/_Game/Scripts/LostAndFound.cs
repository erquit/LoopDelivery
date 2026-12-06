using UnityEngine;

public sealed class LostAndFound : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject board;
    [SerializeField] private DialogueDataSO unknownOwner;
    [SerializeField] private DialogueDataSO borrowBoard;
    [SerializeField] private DialogueDataSO checkedOut;

    private CourierMemory memory;

    private void Start()
    {
        memory = FindFirstObjectByType<CourierMemory>();
        UpdateDisplay();
    }

    public void Interact(GameObject courier)
    {
        if (courier == null || !courier.TryGetComponent(out CourierMemory playerMemory)) return;
        var dialogue = FindFirstObjectByType<DialogueController>();
        if (dialogue == null) return;

        if (playerMemory.CanBorrowBoard)
            dialogue.TryStart(borrowBoard, courier, onOptionalAction: () =>
            {
                playerMemory.BorrowBoard();
                if (courier.TryGetComponent(out PlayerController movement)) movement.PrepareBorrowedSkateboard();
                TaskManager tasks = TaskManager.EnsureInstance();
                tasks.CompleteTask("borrow_skate", notify: true);
                tasks.AddOrUpdateTask("return_skate",
                    "Return skateboard to Nico",
                    "Ride Nico's board back to him by the plaza bench (press Space to hop on/off).");
                UpdateDisplay();
            });
        else
            dialogue.TryStart(playerMemory.HasBoard || playerMemory.BoardReturnedToday ? checkedOut : unknownOwner, courier);
    }

    private void UpdateDisplay()
    {
        if (board != null && memory != null)
            board.SetActive(!memory.HasBoard && !memory.BoardReturnedToday);
    }
}
