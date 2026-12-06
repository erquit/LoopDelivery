using UnityEngine;

public sealed class BikeKeyHintController : MonoBehaviour
{
    [SerializeField] private GameObject bikeKeyHint;
    [SerializeField] private GameObject skateKeyHint;

    private PlayerController player;
    private bool lastBikeVisible;
    private bool lastSkateVisible;

    private void Awake()
    {
        if (bikeKeyHint == null)
        {
            Transform child = transform.Find("BikeKeyHint");
            if (child != null) bikeKeyHint = child.gameObject;
        }

        if (skateKeyHint == null)
        {
            Transform child = transform.Find("SkateKeyHint");
            if (child != null) skateKeyHint = child.gameObject;
        }

        if (bikeKeyHint != null)
            bikeKeyHint.SetActive(false);

        if (skateKeyHint != null)
            skateKeyHint.SetActive(false);
    }

    private void LateUpdate()
    {
        if (bikeKeyHint == null && skateKeyHint == null) return;

        if (player == null || !player.gameObject.activeInHierarchy)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
                player = playerObj.GetComponent<PlayerController>();
        }

        if (bikeKeyHint != null)
        {
            bool bikeVisible = player != null && player.HasBike;
            if (bikeVisible != lastBikeVisible || bikeKeyHint.activeSelf != bikeVisible)
            {
                lastBikeVisible = bikeVisible;
                bikeKeyHint.SetActive(bikeVisible);
            }
        }

        if (skateKeyHint != null)
        {
            bool skateVisible = player != null && player.HasSkateboard;
            if (skateVisible != lastSkateVisible || skateKeyHint.activeSelf != skateVisible)
            {
                lastSkateVisible = skateVisible;
                skateKeyHint.SetActive(skateVisible);
            }
        }
    }
}
