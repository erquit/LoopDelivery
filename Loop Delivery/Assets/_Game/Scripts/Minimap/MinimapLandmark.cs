using UnityEngine;

// Position comes from this Transform, so moving a building also moves its map marker.
public class MinimapLandmark : MonoBehaviour
{
    public string displayName;
    public Color markerColor = new Color32(164, 219, 192, 255);
    [Tooltip("Optional: hide this landmark until this notebook entry is discovered.")]
    public NotebookEntryDataSO requiredClue;

    public bool IsVisible(ClueInventory inventory)
    {
        return isActiveAndEnabled && (requiredClue == null ||
            inventory != null && inventory.IsDiscovered(requiredClue));
    }
}
