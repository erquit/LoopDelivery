using System;
using UnityEngine;

// Script to be assigned to a child object of each building, in the position of the door to make it interactable
public class BuildingDoor : MonoBehaviour, IInteractable
{
    [SerializeField] private BuildingDataSO building;

    public BuildingDataSO Building => building;
    public event Action<GameObject> OnDeliveryAccepted;
    public event Action<GameObject> OnWrongAddress;

    public void Interact(GameObject interactor)
    {
        if (interactor == null || !interactor.TryGetComponent(out ParcelInventory inventory))
            return;

        if (inventory.HasDeliveryFor(building) && TryGetComponent(out BakeryIncident incident) &&
            !incident.CanHandOff(interactor))
            return;

        int delivered = inventory.DeliverTo(building);
        if (delivered > 0)
        {
            Debug.Log("Thank you for the delivery!");
            OnDeliveryAccepted?.Invoke(interactor);
        }
        else
        {
            Debug.Log("Wrong address!");
            OnWrongAddress?.Invoke(interactor);
        }
    }
}
