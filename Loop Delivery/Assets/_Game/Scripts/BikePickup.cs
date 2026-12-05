using UnityEngine;

public class BikePickup : MonoBehaviour, IInteractable
{
    public void Interact(GameObject interactor)
    {
        if (interactor == null || !interactor.TryGetComponent(out PlayerController player)) return;
        player.UnlockBike();
        Destroy(gameObject);
    }
}
