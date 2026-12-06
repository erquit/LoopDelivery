using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class PlayerInteractor : MonoBehaviour
{
    [Tooltip("Distance of probe from the player to check for interactable objects.")]
    [SerializeField] private float probeDistance = 1f;

    [Tooltip("Radius of the probe to check for interactable objects.")]
    [SerializeField] private float probeRadius = 0.3f;

    [SerializeField] private LayerMask interactableLayer;

    private PlayerController player;

    public LayerMask InteractableLayer => interactableLayer;
    public float ProbeDistance => probeDistance;
    public float ProbeRadius => probeRadius;

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    private void OnInteract()
    {
        foreach (var interactable in FindInteractables())
            interactable.Interact(gameObject);
    }

    private Vector2 GetProbeCenter(Vector2 facing)
    {
        return (Vector2)transform.position + facing * probeDistance;
    }

    public Collider2D FindActiveTargetCollider()
    {
        if (player == null) return null;
        Vector2 probeCenter = GetProbeCenter(player.Facing);
        return Physics2D.OverlapCircle(probeCenter, probeRadius, interactableLayer);
    }

    private IInteractable[] FindInteractables()
    {
        Collider2D hit = FindActiveTargetCollider();

        if (hit == null)
            return System.Array.Empty<IInteractable>();

        return hit.GetComponents<IInteractable>();
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 facing = player != null ? player.Facing : Vector2.right;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(GetProbeCenter(facing), probeRadius);
    }
}
