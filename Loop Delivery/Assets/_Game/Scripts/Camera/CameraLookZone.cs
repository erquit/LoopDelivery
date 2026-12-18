using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// While the camera's target stands in this box, <see cref="CameraFollow2D"/> raises the view to show
/// something tall above it (the clock face of the Clock Tower).
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class CameraLookZone : MonoBehaviour
{
    private static readonly List<CameraLookZone> Active = new List<CameraLookZone>();

    [Tooltip("Height above the zone's centre that should be visible at the top of the view.")]
    [SerializeField] private float viewTop = 10f;

    private BoxCollider2D _box;

    public float ViewTop => transform.position.y + viewTop;

    private void Awake() => _box = GetComponent<BoxCollider2D>();

    private void OnEnable() => Active.Add(this);

    private void OnDisable() => Active.Remove(this);

    /// <summary>The zone containing a world position, or null.</summary>
    public static CameraLookZone At(Vector2 position)
    {
        foreach (CameraLookZone zone in Active)
        {
            Vector2 offset = position - (Vector2)zone.transform.position;
            Vector2 half = zone._box.size * 0.5f;
            if (Mathf.Abs(offset.x) <= half.x && Mathf.Abs(offset.y) <= half.y)
                return zone;
        }
        return null;
    }
}
