using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLoopReset : MonoBehaviour
{
    private Rigidbody2D rb;
    private ParcelInventory parcelInventory;
    private PlayerController playerController;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        parcelInventory = GetComponent<ParcelInventory>();
        playerController = GetComponent<PlayerController>();
    }

    public void ResetForNewLoop(Vector2 spawnPos)
    {
        transform.position = spawnPos;     // moves right away
        rb.position = spawnPos;            // keeps the physics body in sync
        rb.linearVelocity = Vector2.zero;
        if (playerController != null)
            playerController.DismountBike();
        if (parcelInventory != null)
            parcelInventory.ResetInventory();
    }

    void Update()
    {
        // if (Keyboard.current.rKey.wasPressedThisFrame)
        //     ResetForNewLoop(GameObject.FindWithTag("Respawn").transform.position);
    }
}