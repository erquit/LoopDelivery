using UnityEngine;

public class PackagesTabPage : MonoBehaviour
{
    [SerializeField] private Transform packagesTabContent;
    [SerializeField] private PackageListItem packagesTabItemPrefab;

    private ParcelInventory playerInventory;

    internal Transform List => packagesTabContent;
    internal PackageListItem Item => packagesTabItemPrefab;
    internal bool RouteManaged { get; set; }

    void OnEnable()
    {
        if (RouteManaged) return;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("Player GameObject not found in the scene.");
            return;
        }

        playerInventory = player.GetComponent<ParcelInventory>();
        if (playerInventory == null)
        {
            Debug.LogWarning("ParcelInventory component not found on the player.");
            return;
        }

        RefreshList();
    }

    private void RefreshList()
    {
        if (packagesTabContent == null || packagesTabItemPrefab == null || playerInventory == null)
            return;

        foreach (Transform child in packagesTabContent)
        {
            Destroy(child.gameObject);
        }

        int index = 1;
        foreach (ParcelDataSO parcel in playerInventory.Parcels)
        {
            PackageListItem item = Instantiate(packagesTabItemPrefab, packagesTabContent);
            item.Setup(parcel, index);
            index++;
        }
    }
}
