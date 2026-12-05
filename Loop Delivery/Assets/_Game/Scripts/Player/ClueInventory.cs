using System;
using System.Collections.Generic;
using UnityEngine;

public class ClueInventory : MonoBehaviour
{
    private readonly HashSet<NotebookEntryDataSO> discovered = new HashSet<NotebookEntryDataSO>();
    public event Action<NotebookEntryDataSO> OnClueDiscovered;

    public bool IsDiscovered(NotebookEntryDataSO entry) => entry != null && discovered.Contains(entry);

    // Returns false if the clue was already known (handy for "New clue!" popups)
    public bool Discover(NotebookEntryDataSO clue) {
        if (clue == null)
        {
            Debug.LogWarning("Attempted to discover a null clue.");
            return false;
        } else if (discovered.Contains(clue))
        {
            Debug.Log($"Clue '{clue.entryTitle}' is already discovered.");
            return false;
        }
        Debug.Log($"Clue '{clue.entryTitle}' discovered.");
        bool added = discovered.Add(clue);
        if (added)
            OnClueDiscovered?.Invoke(clue);
        return added;
    }
}
