using System;
using UnityEngine;

// Sandbox-only delivery interaction. Owns the inventory operation, not the dialogue.
public class DemoBuildingDoor : MonoBehaviour, IInteractable
{
    [SerializeField] private BuildingDataSO building;

    public event Action<GameObject> OnDeliveryAccepted;
    public event Action<GameObject> OnWrongAddress;

    public void Interact(GameObject interactor)
    {
        if (interactor == null || !interactor.TryGetComponent(out ParcelInventory inventory)) return;
        if (inventory.DeliverTo(building) > 0) OnDeliveryAccepted?.Invoke(interactor);
        else OnWrongAddress?.Invoke(interactor);
    }
}
