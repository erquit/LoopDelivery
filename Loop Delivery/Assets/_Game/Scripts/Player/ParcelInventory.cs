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
        return delivered;
    }

    public bool HasDeliveryFor(BuildingDataSO building) => parcels.Exists(parcel => parcel.destination == building);

    public void ResetInventory()
    {
        parcels.Clear();
        DeliveryCount = 0;
        HasMorningDispatch = false;
    }
}
