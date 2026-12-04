using UnityEngine;

/// <summary>
/// Follows a target on the X/Y plane and keeps the view inside the map bounds.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraFollow2D : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothTime = 0.12f;

    [Tooltip("World-space rectangle the camera view stays inside. Leave width or height at 0 to disable.")]
    [SerializeField] private Rect bounds;

    private Camera _camera;
    private Vector3 _velocity;

    public void Configure(Transform followTarget, Rect worldBounds)
    {
        target = followTarget;
        bounds = worldBounds;
    }

    private void Awake()
    {
        _camera = GetComponent<Camera>();
    }

    private void Start()
    {
        if (target != null)
            transform.position = Goal();
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        transform.position = Vector3.SmoothDamp(transform.position, Goal(), ref _velocity, smoothTime);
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
}
