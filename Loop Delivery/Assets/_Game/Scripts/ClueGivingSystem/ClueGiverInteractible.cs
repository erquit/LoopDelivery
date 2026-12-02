using UnityEngine;

public class ClueGiverInteractible : MonoBehaviour, IInteractable
{
    [SerializeField] private NotebookEntryDataSO[] clues;
    public void Interact(GameObject interactor)
    {
        Debug.Log("Clue given!");
        interactor.TryGetComponent(out ClueInventory inventory);
        foreach (var clue in clues)
            inventory.Discover(clue);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
