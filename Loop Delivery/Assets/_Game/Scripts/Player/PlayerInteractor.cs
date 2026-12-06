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

    private void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    private void OnInteract()
    {
        if (Time.timeScale <= 0f || GameManager.isResetting) return;
        Collider2D target = FindTarget();
        if (target == null) return;

        foreach (var interactable in target.GetComponents<IInteractable>())
            if (interactable is not Behaviour behaviour || behaviour.isActiveAndEnabled)
                interactable.Interact(gameObject);
    }

    private Vector2 GetProbeCenter(Vector2 facing)
    {
        return (Vector2)transform.position + facing * probeDistance;
    }

    private Collider2D FindTarget()
    {
        Vector2 probeCenter = GetProbeCenter(player.Facing);
        var filter = new ContactFilter2D { useTriggers = true };
        filter.SetLayerMask(interactableLayer);
        Physics2D.OverlapCircle(probeCenter, probeRadius, filter, candidates);

        Collider2D nearest = null;
        float nearestDistance = float.PositiveInfinity;
        foreach (Collider2D candidate in candidates)
        {
            if (!candidate.TryGetComponent(out IInteractable _)) continue;
            float distance = ((Vector2)candidate.bounds.center - probeCenter).sqrMagnitude;
            if (distance >= nearestDistance) continue;
            nearest = candidate;
            nearestDistance = distance;
        }

        return nearest;
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 facing = player != null ? player.Facing : Vector2.right;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(GetProbeCenter(facing), probeRadius);
    }
}
