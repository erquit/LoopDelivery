using TMPro;
using UnityEngine;

public class PackageListItem : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI idText;
    [SerializeField] private TextMeshProUGUI destinationText;

    public void Setup(ParcelDataSO parcel) => Setup(parcel, 1);

    public void Setup(ParcelDataSO parcel, int fallbackIndex)
    {
        if (parcel == null) return;

        int displayId = parcel.parcelID > 0 ? parcel.parcelID : fallbackIndex;
        if (idText != null)
            idText.text = $"#{displayId:00}";

        if (destinationText != null)
        {
            string destinationName = parcel.destination != null && !string.IsNullOrWhiteSpace(parcel.destination.displayName)
                ? parcel.destination.displayName
                : "Unknown";
            destinationText.text = $"Destination: {destinationName}";
        }
    }
}
