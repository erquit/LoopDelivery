using UnityEngine;

public class BikePickup : MonoBehaviour, IInteractable
{
    [SerializeField] private DialogueDataSO pickupDialogue;
    [SerializeField] private string fallbackSpeaker = "Courier Bike";
    [TextArea(2, 4)]
    [SerializeField] private string fallbackMessage = "You found a bicycle! Press Space anytime to hop on or off for faster deliveries.";

    private void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null && playerObj.TryGetComponent(out PlayerController player) && player.HasBike)
            Destroy(gameObject);
    }

    public void Interact(GameObject interactor)
    {
        if (interactor == null || !interactor.TryGetComponent(out PlayerController player)) return;

        player.UnlockBike();
        ShowPickupDialogue(interactor);
        Destroy(gameObject);
    }

    private void ShowPickupDialogue(GameObject interactor)
    {
        DialogueController controller = FindFirstObjectByType<DialogueController>();
        if (controller == null) return;

        if (pickupDialogue != null)
        {
            controller.TryStart(pickupDialogue, interactor);
            return;
        }

        if (string.IsNullOrWhiteSpace(fallbackMessage)) return;

        DialogueDataSO runtimeData = ScriptableObject.CreateInstance<DialogueDataSO>();
        runtimeData.lines = new[]
        {
            new DialogueDataSO.Line
            {
                speaker = fallbackSpeaker,
                text = fallbackMessage
            }
        };

        if (!controller.TryStart(runtimeData, interactor, () => Destroy(runtimeData)))
            Destroy(runtimeData);
    }
}
