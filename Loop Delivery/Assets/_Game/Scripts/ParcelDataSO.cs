using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "NewParcel", menuName = "Delivery/Parcel Data")]
public class ParcelDataSO : ScriptableObject
{
    [FormerlySerializedAs("packageID")]
    public int parcelID;
    public string description;
    public BuildingDataSO destination;
}
