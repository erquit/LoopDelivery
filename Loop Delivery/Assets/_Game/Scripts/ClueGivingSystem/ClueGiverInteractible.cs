using System.Collections;
using UnityEngine;

public class ClueGiverInteractible : MonoBehaviour, IInteractable
{
    [SerializeField] private NotebookEntryDataSO[] clues;
    [Tooltip("Hide and remove standalone clue pickups after collecting (ignored on Boss/Building NPCs).")]
    [SerializeField] private bool disappearAfterCollect = true;

    private bool collected;

    private bool ShouldDisappear =>
        disappearAfterCollect &&
        GetComponent<BossNPC>() == null &&
        GetComponent<BuildingDoor>() == null &&
        GetComponent<CanalWitness>() == null;

    private void Start()
    {
        if (!ShouldDisappear || clues == null || clues.Length == 0) return;

        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null && playerObj.TryGetComponent(out ClueInventory inventory) && AllCluesDiscovered(inventory))
            Destroy(gameObject);
    }

    public void Interact(GameObject interactor)
    {
        if (collected) return;
        if (interactor == null || !interactor.TryGetComponent(out ClueInventory inventory)) return;

        Debug.Log("Clue given!");
        if (clues != null)
        {
            foreach (var clue in clues)
                inventory.Discover(clue);
        }

        if (ShouldDisappear)
        {
            collected = true;
            HidePickupVisuals();
            StartCoroutine(DestroyAfterDialogue());
        }
    }

    private bool AllCluesDiscovered(ClueInventory inventory)
    {
        foreach (var clue in clues)
        {
            if (clue != null && !inventory.IsDiscovered(clue))
                return false;
        }
        return true;
    }

    private void HidePickupVisuals()
    {
        foreach (var sr in GetComponentsInChildren<SpriteRenderer>(true))
            sr.enabled = false;
        foreach (var col in GetComponentsInChildren<Collider2D>(true))
            col.enabled = false;
        if (TryGetComponent(out MinimapLandmark landmark))
            landmark.enabled = false;
    }

    private IEnumerator DestroyAfterDialogue()
    {
        // Let sibling DialogueInteractable start on the same frame and keep it alive until closed.
        yield return null;
        if (GetComponent<DialogueInteractable>() != null)
        {
            var controller = FindFirstObjectByType<DialogueController>();
            while (controller != null && controller.IsOpen)
                yield return null;
        }
        Destroy(gameObject);
    }
}
