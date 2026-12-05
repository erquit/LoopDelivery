using System;
using UnityEngine;
using UnityEngine.Events;

// Add beside other IInteractable components, not instead of them.
public class DialogueInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private DialogueController controller;
    [SerializeField] private DialogueDataSO dialogue;
    [Tooltip("Optional landmark to pin on the minimap when the optional dialogue action is chosen.")]
    [SerializeField] private MinimapLandmark optionalPinLandmark;
    [Tooltip("Dynamic GameObject arguments are the player who interacted.")]
    [SerializeField] private UnityEvent<GameObject> onStarted = new();
    [SerializeField] private UnityEvent<GameObject> onCompleted = new();
    [SerializeField] private UnityEvent<GameObject> onOptionalAction = new();

    public UnityEvent<GameObject> OnOptionalActionEvent => onOptionalAction;

    public void Interact(GameObject interactor)
    {
        if (controller == null) controller = FindFirstObjectByType<DialogueController>();
        if (controller == null) return;
        if (controller.TryStart(dialogue, interactor,
            () => onCompleted.Invoke(interactor), () => HandleOptionalAction(interactor)))
            onStarted.Invoke(interactor);
    }

    private void HandleOptionalAction(GameObject interactor)
    {
        onOptionalAction.Invoke(interactor);
        if (onOptionalAction.GetPersistentEventCount() > 0)
            return;

        if (optionalPinLandmark != null)
        {
            var minimap = FindFirstObjectByType<MinimapController>();
            if (minimap != null)
                minimap.PinLandmark(optionalPinLandmark);
            return;
        }

        // Fallback for Pin actions when no Inspector listener was wired yet
        if (dialogue != null && !string.IsNullOrWhiteSpace(dialogue.optionalActionLabel) &&
            dialogue.optionalActionLabel.StartsWith("Pin ", StringComparison.OrdinalIgnoreCase))
        {
            var minimap = FindFirstObjectByType<MinimapController>();
            if (minimap == null) return;

            string targetName = dialogue.optionalActionLabel.Substring(4).Trim();
            foreach (MinimapLandmark landmark in minimap.Landmarks)
            {
                if (landmark == null) continue;
                bool matchesDisplay = !string.IsNullOrWhiteSpace(landmark.displayName) &&
                    landmark.displayName.IndexOf(targetName, StringComparison.OrdinalIgnoreCase) >= 0;
                bool matchesObject = landmark.gameObject.name.IndexOf(targetName, StringComparison.OrdinalIgnoreCase) >= 0;
                bool matchesBakeryAlias = targetName.Equals("Bakery", StringComparison.OrdinalIgnoreCase) &&
                    (landmark.gameObject.name.IndexOf("Backery", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     (!string.IsNullOrWhiteSpace(landmark.displayName) &&
                      landmark.displayName.IndexOf("Backery", StringComparison.OrdinalIgnoreCase) >= 0));

                if (matchesDisplay || matchesObject || matchesBakeryAlias)
                {
                    minimap.PinLandmark(landmark);
                    return;
                }
            }
        }
    }
}
