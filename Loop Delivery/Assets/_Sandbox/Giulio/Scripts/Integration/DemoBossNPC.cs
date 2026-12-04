using System;
using UnityEngine;

// Sandbox-only version of the team's dispatch interaction, with presentation events.
// This lets the demo exercise the real ParcelInventory without changing _Game's BossNPC.
public class DemoBossNPC : MonoBehaviour, IInteractable
{
    [SerializeField] private ParcelDataSO[] parcelsToGive;
    private bool alreadyGave;

    public event Action<GameObject> OnParcelsGiven;
    public event Action<GameObject> OnDeliveriesPending;
    public event Action<GameObject> OnShiftCompleted;

    public void Interact(GameObject interactor)
    {
        if (interactor == null || !interactor.TryGetComponent(out ParcelInventory inventory)) return;
        if (alreadyGave)
        {
            if (inventory.AllDelivered) OnShiftCompleted?.Invoke(interactor);
            else OnDeliveriesPending?.Invoke(interactor);
            return;
        }

        foreach (ParcelDataSO parcel in parcelsToGive) inventory.Add(parcel);
        alreadyGave = true;
        OnParcelsGiven?.Invoke(interactor);
    }
}
