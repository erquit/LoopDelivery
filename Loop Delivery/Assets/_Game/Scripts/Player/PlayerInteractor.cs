using System.Collections.Generic;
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
    private readonly List<Collider2D> candidates = new();
    private readonly List<IInteractable> candidateActions = new();

    public LayerMask InteractableLayer => interactableLayer;
    public float ProbeDistance => probeDistance;
    public float ProbeRadius => probeRadius;
    // A town session supplies its own target selection so the prompt and E always agree.
    public System.Action TownInteraction { get; set; }

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    private void OnInteract()
    {
        if (Time.timeScale <= 0f || GameManager.isResetting) return;
        if (TownInteraction != null)
        {
            TownInteraction();
            return;
        }
        Collider2D target = FindActiveTargetCollider();
        if (target == null) return;

        foreach (var interactable in target.GetComponents<IInteractable>())
            if (IsAvailable(interactable))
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
        var filter = new ContactFilter2D { useTriggers = true };
        filter.SetLayerMask(interactableLayer);
        Physics2D.OverlapCircle(probeCenter, probeRadius, filter, candidates);

        Collider2D nearest = null;
        float nearestDistance = float.PositiveInfinity;
        foreach (Collider2D candidate in candidates)
        {
            float distance = ((Vector2)candidate.bounds.center - probeCenter).sqrMagnitude;
            if (distance >= nearestDistance) continue;

            candidate.GetComponents(candidateActions);
            if (!candidateActions.Exists(IsAvailable)) continue;

            nearest = candidate;
            nearestDistance = distance;
        }

        return nearest;
    }

    private static bool IsAvailable(IInteractable interactable) =>
        interactable is not Behaviour behaviour || behaviour.isActiveAndEnabled;

    private void OnDrawGizmosSelected()
    {
        Vector2 facing = player != null ? player.Facing : Vector2.right;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(GetProbeCenter(facing), probeRadius);
    }
}
