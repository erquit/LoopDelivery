using UnityEngine;

public sealed class PostOfficeExit : MonoBehaviour, IInteractable
{
    public void Interact(GameObject interactor)
    {
        PostOffice office = FindFirstObjectByType<PostOffice>();
        if (office != null) office.Leave(interactor);
    }
}
