using UnityEngine;

public class PlayerLoopReset : MonoBehaviour
{
    private Rigidbody2D rb;
    private ParcelInventory parcelInventory;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        parcelInventory = GetComponent<ParcelInventory>();
    }

    public void ResetForNewLoop(Vector2 spawnPos)
    {
        if (GetComponent<PlayerController>() is PlayerController controller)
            controller.DismountBike();
        if (parcelInventory != null) parcelInventory.ResetInventory();
        TeleportForSceneTransition(spawnPos);
    }

    public void TeleportForSceneTransition(Vector2 spawnPos)
    {
        transform.position = spawnPos;
        rb.position = spawnPos;
        rb.linearVelocity = Vector2.zero;
    }
}
