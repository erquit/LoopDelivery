using UnityEngine;

// Adapter only: sandbox demo boss/door own every inventory change. _Game is untouched.
// Outcome events make this independent of IInteractable component ordering.
public class DeliveryDialogue : MonoBehaviour
{
    [SerializeField] private DialogueController controller;
    [Header("Boss responses")]
    [SerializeField] private DialogueDataSO parcelsGiven;
    [SerializeField] private DialogueDataSO deliveriesPending;
    [SerializeField] private DialogueDataSO shiftCompleted;
    [Header("Door responses")]
    [SerializeField] private DialogueDataSO deliveryAccepted;
    [SerializeField] private DialogueDataSO wrongAddress;

    private DemoBossNPC boss;
    private DemoBuildingDoor door;

    private void Awake()
    {
        boss = GetComponent<DemoBossNPC>();
        door = GetComponent<DemoBuildingDoor>();
        if (controller == null) controller = FindFirstObjectByType<DialogueController>();
    }

    private void OnEnable()
    {
        if (boss != null)
        {
            boss.OnParcelsGiven += ShowParcelsGiven;
            boss.OnDeliveriesPending += ShowDeliveriesPending;
            boss.OnShiftCompleted += ShowShiftCompleted;
        }
        if (door != null)
        {
            door.OnDeliveryAccepted += ShowDeliveryAccepted;
            door.OnWrongAddress += ShowWrongAddress;
        }
    }

    private void OnDisable()
    {
        if (boss != null)
        {
            boss.OnParcelsGiven -= ShowParcelsGiven;
            boss.OnDeliveriesPending -= ShowDeliveriesPending;
            boss.OnShiftCompleted -= ShowShiftCompleted;
        }
        if (door != null)
        {
            door.OnDeliveryAccepted -= ShowDeliveryAccepted;
            door.OnWrongAddress -= ShowWrongAddress;
        }
    }

    private void Show(DialogueDataSO data, GameObject interactor)
    {
        if (controller != null) controller.TryStart(data, interactor);
    }

    private void ShowParcelsGiven(GameObject player) => Show(parcelsGiven, player);
    private void ShowDeliveriesPending(GameObject player) => Show(deliveriesPending, player);
    private void ShowShiftCompleted(GameObject player) => Show(shiftCompleted, player);
    private void ShowDeliveryAccepted(GameObject player) => Show(deliveryAccepted, player);
    private void ShowWrongAddress(GameObject player) => Show(wrongAddress, player);
}
