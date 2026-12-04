using UnityEngine;
using UnityEngine.Events;

// Add beside other IInteractable components, not instead of them.
public class DialogueInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private DialogueController controller;
    [SerializeField] private DialogueDataSO dialogue;
    [Tooltip("Dynamic GameObject arguments are the player who interacted.")]
    [SerializeField] private UnityEvent<GameObject> onStarted = new();
    [SerializeField] private UnityEvent<GameObject> onCompleted = new();
    [SerializeField] private UnityEvent<GameObject> onOptionalAction = new();

    public void Interact(GameObject interactor)
    {
        if (controller == null) controller = FindFirstObjectByType<DialogueController>();
        if (controller == null) return;
        if (controller.TryStart(dialogue, interactor,
            () => onCompleted.Invoke(interactor), () => onOptionalAction.Invoke(interactor)))
            onStarted.Invoke(interactor);
    }
}
