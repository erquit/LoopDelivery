using UnityEngine;

/// <summary>
/// Follows a target on the X/Y plane and keeps the view inside the map bounds.
/// </summary>
[DefaultExecutionOrder(-100)]                       // NEW: run before the Pixel Perfect Camera
[RequireComponent(typeof(Camera))]
public class CameraFollow2D : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothTime = 0.12f;
    [SerializeField] private float pixelsPerUnit = 16f;   // NEW: must match the Pixel Perfect Camera

    [Tooltip("World-space rectangle the camera view stays inside. Leave width or height at 0 to disable.")]
    [SerializeField] private Rect bounds;

    private Camera _camera;
    private Vector3 _velocity;
    private Vector3 _smoothPosition;                 // NEW: unrounded position used for smoothing

    public void Configure(Transform followTarget, Rect worldBounds)
    {
        target = followTarget;
        bounds = worldBounds;
    }

    private void Awake()
    {
        _camera = GetComponent<Camera>();
        _smoothPosition = transform.position;        // NEW
    }

    private void Start()
    {
        if (target != null)
        {                                            // NEW: braces, there are two lines now
            transform.position = Goal();
            _smoothPosition = transform.position;
        }
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 goal = Goal();
        _smoothPosition = Vector3.SmoothDamp(_smoothPosition, goal, ref _velocity, smoothTime);

        Vector3 pos = Snap(goal) + Snap(_smoothPosition - goal);
        pos.z = transform.position.z;
        transform.position = pos;
    }

    // Goal() stays unchanged here

    private Vector3 Snap(Vector3 v)
    {
        return new Vector3(
            Mathf.Round(v.x * pixelsPerUnit) / pixelsPerUnit,
            Mathf.Round(v.y * pixelsPerUnit) / pixelsPerUnit,
            v.z);
    }

    private Vector3 Goal()
    {
        Vector3 goal = new Vector3(target.position.x, target.position.y, transform.position.z);
        if (bounds.width <= 0f || bounds.height <= 0f)
            return goal;

        float halfHeight = _camera.orthographicSize;
        float halfWidth = halfHeight * _camera.aspect;

        goal.x = bounds.width > halfWidth * 2f
            ? Mathf.Clamp(goal.x, bounds.xMin + halfWidth, bounds.xMax - halfWidth)
            : bounds.center.x;
        goal.y = bounds.height > halfHeight * 2f
            ? Mathf.Clamp(goal.y, bounds.yMin + halfHeight, bounds.yMax - halfHeight)
            : bounds.center.y;
        return goal;
    }

    public void SnapToTarget()
    {
        if (target == null) return;
        Vector3 goal = Goal();
        _smoothPosition = goal;
        _velocity = Vector3.zero;
        Vector3 pos = Snap(goal);
        pos.z = transform.position.z;
        transform.position = pos;
    }
}
