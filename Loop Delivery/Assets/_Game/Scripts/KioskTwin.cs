using UnityEngine;

public sealed class KioskTwin : MonoBehaviour, IInteractable
{
    [SerializeField] private KioskTwinsQuest quest;
    [SerializeField] private bool isAda;

    public void Interact(GameObject interactor) => quest.TalkToTwin(isAda, interactor);
}
