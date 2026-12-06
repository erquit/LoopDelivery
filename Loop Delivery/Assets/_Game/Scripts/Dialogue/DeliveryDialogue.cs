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

    private BossNPC boss;
    private BuildingDoor door;
    private DemoBossNPC demoBoss;
    private DemoBuildingDoor demoDoor;

    private void Awake()
    {
        boss = GetComponent<BossNPC>();
        door = GetComponent<BuildingDoor>();
        demoBoss = GetComponent<DemoBossNPC>();
        demoDoor = GetComponent<DemoBuildingDoor>();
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
        if (demoBoss != null)
        {
            demoBoss.OnParcelsGiven += ShowParcelsGiven;
            demoBoss.OnDeliveriesPending += ShowDeliveriesPending;
            demoBoss.OnShiftCompleted += ShowShiftCompleted;
        }
        if (demoDoor != null)
        {
            demoDoor.OnDeliveryAccepted += ShowDeliveryAccepted;
            demoDoor.OnWrongAddress += ShowWrongAddress;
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
        if (demoBoss != null)
        {
            demoBoss.OnParcelsGiven -= ShowParcelsGiven;
            demoBoss.OnDeliveriesPending -= ShowDeliveriesPending;
            demoBoss.OnShiftCompleted -= ShowShiftCompleted;
        }
        if (demoDoor != null)
        {
            demoDoor.OnDeliveryAccepted -= ShowDeliveryAccepted;
            demoDoor.OnWrongAddress -= ShowWrongAddress;
        }
    }

    private void Show(DialogueDataSO data, GameObject interactor)
    {
        if (controller != null) controller.TryStart(data, interactor);
    }

    private void ShowParcelsGiven(GameObject player) => Show(parcelsGiven, player);
    private void ShowDeliveriesPending(GameObject player) => Show(deliveriesPending, player);
    private void ShowShiftCompleted(GameObject player) => Show(shiftCompleted, player);
    private void ShowDeliveryAccepted(GameObject player)
    {
        DialogueDataSO receipt = TryGetComponent(out BakeryIncident bakery) ? bakery.TakeReceipt(player) : deliveryAccepted;
        Show(receipt, player);
    }
    private void ShowWrongAddress(GameObject player) => Show(wrongAddress, player);
}
