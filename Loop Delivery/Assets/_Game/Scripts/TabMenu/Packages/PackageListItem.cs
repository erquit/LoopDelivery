using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PackageListItem : MonoBehaviour
{
    private static readonly Color InkBg = new Color32(49, 67, 55, 255);
    private static readonly Color PinnedBg = new Color32(170, 68, 51, 255);
    private static readonly Color DisabledBg = new Color32(140, 134, 118, 255);
    private static readonly Color PaperText = new Color32(247, 235, 207, 255);

    [SerializeField] private TextMeshProUGUI idText;
    [SerializeField] private TextMeshProUGUI destinationText;
    [SerializeField] private Button pinButton;
    [SerializeField] private TextMeshProUGUI pinButtonText;

    private MinimapController minimap;
    private MinimapLandmark targetLandmark;

    internal void RouteRow(string number, string destination, bool signed, string target,
        string pinned, Action<string> select)
    {
        idText.text = number;
        idText.enableAutoSizing = true;
        idText.fontSizeMax = 32;
        idText.fontSizeMin = 19;
        destinationText.text = destination;
        pinButton.onClick.RemoveAllListeners();
        pinButton.onClick.AddListener(() => select(target));
        pinButton.interactable = !string.IsNullOrEmpty(target);
        bool locked = target != null && target == pinned;
        pinButton.GetComponent<Image>().color = !pinButton.interactable ? DisabledBg : locked ? PinnedBg : InkBg;
        pinButtonText.text = locked ? "Pinned" : pinButton.interactable ? "Pin Location" : signed ? "Signed" : "";
        idText.color = signed ? InkBg : PinnedBg;
    }

    internal void FocusRow(bool focus)
    {
        var outline = GetComponent<Outline>();
        if (outline) outline.effectColor = focus ? PinnedBg : new Color32(179,146,83,255);
    }

    internal Button PinButton => pinButton;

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

        WirePinButton(parcel.destination);
    }

    private void WirePinButton(BuildingDataSO destination)
    {
        if (pinButton == null) return;

        pinButton.onClick.RemoveAllListeners();
        if (minimap != null)
            minimap.OnPinChanged -= HandlePinChanged;

        minimap = FindFirstObjectByType<MinimapController>();
        targetLandmark = FindLandmarkFor(destination);

        if (minimap != null)
            minimap.OnPinChanged += HandlePinChanged;

        pinButton.onClick.AddListener(TogglePin);
        RefreshPinButton();
    }

    private MinimapLandmark FindLandmarkFor(BuildingDataSO destination)
    {
        if (minimap == null || destination == null) return null;

        // First match by exact BuildingDataSO reference via BuildingDoor
        foreach (MinimapLandmark landmark in minimap.Landmarks)
        {
            if (landmark == null) continue;
            var door = landmark.GetComponent<BuildingDoor>();
            if (door != null && door.Building == destination)
                return landmark;
        }

        // Fallback match by display name
        if (!string.IsNullOrWhiteSpace(destination.displayName))
        {
            foreach (MinimapLandmark landmark in minimap.Landmarks)
            {
                if (landmark == null || string.IsNullOrWhiteSpace(landmark.displayName)) continue;
                if (string.Equals(landmark.displayName, destination.displayName, StringComparison.OrdinalIgnoreCase))
                    return landmark;
            }
        }

        return null;
    }

    private void TogglePin()
    {
        if (minimap == null || targetLandmark == null || !minimap.IsVisible(targetLandmark))
            return;

        if (minimap.PinnedLandmark == targetLandmark)
            minimap.ClearPin();
        else
            minimap.PinLandmark(targetLandmark);
    }

    private void HandlePinChanged(MinimapLandmark _) => RefreshPinButton();

    private void RefreshPinButton()
    {
        if (pinButton == null) return;

        bool canPin = minimap != null && targetLandmark != null && minimap.IsVisible(targetLandmark);
        bool isPinned = canPin && minimap.PinnedLandmark == targetLandmark;

        pinButton.interactable = canPin;

        var img = pinButton.GetComponent<Image>();
        if (img != null)
            img.color = !canPin ? DisabledBg : (isPinned ? PinnedBg : InkBg);

        if (pinButtonText != null)
        {
            pinButtonText.text = !canPin ? "Unknown" : (isPinned ? "Pinned" : "Pin Location");
            pinButtonText.color = PaperText;
        }
    }

    private void OnDestroy()
    {
        if (minimap != null)
            minimap.OnPinChanged -= HandlePinChanged;
        if (pinButton != null)
            pinButton.onClick.RemoveAllListeners();
    }
}
