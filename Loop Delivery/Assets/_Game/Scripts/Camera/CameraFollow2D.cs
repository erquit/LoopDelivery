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

    [Header("Look zones")]
    [Tooltip("Seconds the view takes to rise inside a CameraLookZone and to settle back outside it.")]
    [SerializeField] private float lookTime = 0.6f;
    [Tooltip("The target always stays at least this far above the bottom edge of the view.")]
    [SerializeField] private float lookBottomMargin = 2.5f;

    private Camera _camera;
    private Vector3 _velocity;
    private Vector3 _smoothPosition;                 // NEW: unrounded position used for smoothing

    private float _lift;                             // how far the view is currently raised by a look zone
    private float _liftVelocity;

    public Rect WorldBounds => bounds;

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
            _lift = DesiredLift();
            transform.position = Goal();
            _smoothPosition = transform.position;
        }
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        if (Time.deltaTime > 0f)                     // SmoothDamp returns NaN while the game is paused
            _lift = Mathf.SmoothDamp(_lift, DesiredLift(), ref _liftVelocity, lookTime);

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
        Vector3 goal = new Vector3(target.position.x, target.position.y + _lift, transform.position.z);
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

    /// <summary>How far the view has to rise to show what the target's look zone points at.</summary>
    private float DesiredLift()
    {
        CameraLookZone zone = CameraLookZone.At(target.position);
        if (zone == null)
            return 0f;

        float halfHeight = _camera.orthographicSize;
        float needed = zone.ViewTop - halfHeight - target.position.y;
        return Mathf.Clamp(needed, 0f, Mathf.Max(0f, halfHeight - lookBottomMargin));
    }

    public void SnapToTarget()
    {
        if (target == null) return;
        _lift = DesiredLift();
        _liftVelocity = 0f;
        _smoothPosition = Goal();
        _velocity = Vector3.zero;
        transform.position = Snap(_smoothPosition);
    }
}