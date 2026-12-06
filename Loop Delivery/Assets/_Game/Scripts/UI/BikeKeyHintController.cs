using UnityEngine;

public sealed class BikeKeyHintController : MonoBehaviour
{
    [SerializeField] private GameObject bikeKeyHint;

    private PlayerController player;
    private bool lastVisible;

    private void Awake()
    {
        if (bikeKeyHint == null)
        {
            Transform child = transform.Find("BikeKeyHint");
            if (child != null) bikeKeyHint = child.gameObject;
        }

        if (bikeKeyHint != null)
            bikeKeyHint.SetActive(false);
    }

    private void LateUpdate()
    {
        if (bikeKeyHint == null) return;

        if (player == null || !player.gameObject.activeInHierarchy)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
                player = playerObj.GetComponent<PlayerController>();
        }

        bool visible = player != null && player.HasBike;
        if (visible != lastVisible || bikeKeyHint.activeSelf != visible)
        {
            lastVisible = visible;
            bikeKeyHint.SetActive(visible);
        }
    }
}
