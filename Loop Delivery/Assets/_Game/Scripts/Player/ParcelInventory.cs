using UnityEngine;
using System.Collections.Generic;

public class ParcelInventory : MonoBehaviour
{
    private readonly List<ParcelDataSO> parcels = new();
    
    public IReadOnlyList<ParcelDataSO> Parcels => parcels;
    public bool AllDelivered => parcels.Count == 0;
    public int DeliveryCount { get; private set; }
    public bool HasMorningDispatch { get; private set; }

    public void Add(ParcelDataSO parcel)
    {
        if (parcel == null) return;
        parcels.Add(parcel);
    }

    public void AddMorningDispatch(IEnumerable<ParcelDataSO> manifest)
    {
        if (HasMorningDispatch) return;
        foreach (ParcelDataSO parcel in manifest)
            Add(parcel);
        HasMorningDispatch = true;
    }

    public int DeliverTo(BuildingDataSO building)
    {
        int delivered = parcels.RemoveAll(p => p.destination == building);
        DeliveryCount += delivered;
        if (delivered > 0 && HasMorningDispatch)
        {
            TaskManager tasks = TaskManager.EnsureInstance();
            if (AllDelivered)
            {
                tasks.CompleteTask("deliver_parcels", notify: true);
                tasks.AddOrUpdateTask("return_to_boss", "Report back to Beppe",
                    "All parcels delivered! Head back to the Post Office counter. (This will jump the game to nighttime, complete as your last task)");
            }
            else
            {
                tasks.AddOrUpdateTask("deliver_parcels",
                    $"Deliver morning parcels ({parcels.Count} left)",
                    "Check your Packages tab for remaining stops, then return to Beppe.", notify: false);
            }
        }
        return delivered;
    }

    public bool HasDeliveryFor(BuildingDataSO building) => parcels.Exists(parcel => parcel.destination == building);

    // The new route has optional parcels as well as four signatures, so clearing
    // the bag cannot by itself decide whether the shift is complete.
    public bool Contains(ParcelDataSO parcel) => parcels.Contains(parcel);
    public bool HandOver(ParcelDataSO parcel, bool regular)
    {
        if (!parcels.Remove(parcel)) return false;
        if (regular) DeliveryCount++;
        return true;
    }

    public void ResetInventory()
    {
        parcels.Clear();
        DeliveryCount = 0;
        HasMorningDispatch = false;
    }
}
