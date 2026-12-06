using System;
using UnityEngine;

public class BossNPC : MonoBehaviour, IInteractable
{
    [SerializeField] private ParcelDataSO[] parcelsToGive;
    [SerializeField] private bool rememberDispatchOnCourier;
    private bool alreadyGave = false;

    public event Action<GameObject> OnParcelsGiven;
    public event Action<GameObject> OnDeliveriesPending;
    public event Action<GameObject> OnShiftCompleted;

    public void Interact(GameObject interactor)
    {
        if (interactor == null || !interactor.TryGetComponent(out ParcelInventory inventory))
            return;

        if (rememberDispatchOnCourier ? inventory.HasMorningDispatch : alreadyGave)
        {
            if (inventory.AllDelivered)
            {
                Debug.Log("Boss: Congratulations! Your shift is over, no other deliveries for today.");
                OnShiftCompleted?.Invoke(interactor);
            }
            else
            {
                Debug.Log("Boss: I already gave you the parcels, go away!");
                OnDeliveriesPending?.Invoke(interactor);
            }
            return;
        }

        if (rememberDispatchOnCourier)
            inventory.AddMorningDispatch(parcelsToGive);
        else
            foreach (ParcelDataSO parcel in parcelsToGive)
                inventory.Add(parcel);

        alreadyGave = true;
        Debug.Log($"Boss: Here are {parcelsToGive.Length} parcels to deliver! Good luck!");
        OnParcelsGiven?.Invoke(interactor);
    }
}
