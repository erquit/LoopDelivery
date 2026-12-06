using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public interface IInteractPromptPoint
{
    Vector3 PromptWorldPosition { get; }
}

[RequireComponent(typeof(BoxCollider2D))]
public class DepotDoor : MonoBehaviour, IInteractable, IInteractPromptPoint
{
    public static bool IsTransitioning { get; private set; }

    [Header("Teleport Offsets (relative to door center)")]
    [SerializeField] private Vector2 insideOffset = new Vector2(0f, 2.9f);
    [SerializeField] private Vector2 outsideOffset = new Vector2(0f, -2.9f);

    [Header("Fade Timing")]
    [SerializeField, Min(0.02f)] private float fadeDuration = 0.14f;
    [SerializeField, Min(0f)] private float holdBlackDuration = 0.04f;

    [Header("Prompt Position")]
    [SerializeField] private Vector2 promptOffset = new Vector2(0f, 1.35f);

    public event Action OnDoorUsed;

    public Vector3 PromptWorldPosition => transform.position + (Vector3)promptOffset;
    public Vector2 InsideWorldPosition => (Vector2)transform.position + insideOffset;
    public Vector2 OutsideWorldPosition => (Vector2)transform.position + outsideOffset;

    public void Interact(GameObject interactor)
    {
        if (interactor == null || IsTransitioning || GameManager.isResetting || Time.timeScale <= 0f)
            return;

        StartCoroutine(TransitionRoutine(interactor));
    }

    private IEnumerator TransitionRoutine(GameObject interactor)
    {
        IsTransitioning = true;
        OnDoorUsed?.Invoke();

        bool isInside = interactor.transform.position.y > transform.position.y;
        Vector2 targetPos = (Vector2)transform.position + (isInside ? outsideOffset : insideOffset);

        PlayerInput playerInput = interactor.GetComponent<PlayerInput>();
        bool reenableInput = playerInput != null && playerInput.enabled;
        if (reenableInput)
            playerInput.enabled = false;

        Rigidbody2D rb = interactor.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        ScreenFader fader = ScreenFader.Instance != null
            ? ScreenFader.Instance
            : FindFirstObjectByType<ScreenFader>();

        if (fader != null)
            yield return fader.FadeOut(fadeDuration);

        if (interactor != null)
        {
            interactor.transform.position = new Vector3(targetPos.x, targetPos.y, interactor.transform.position.z);
            if (rb != null)
            {
                rb.position = targetPos;
                rb.linearVelocity = Vector2.zero;
            }
        }

        CameraFollow2D cam = FindFirstObjectByType<CameraFollow2D>();
        if (cam != null)
            cam.SnapToTarget();

        if (holdBlackDuration > 0f)
            yield return new WaitForSecondsRealtime(holdBlackDuration);

        if (fader != null)
            yield return fader.FadeIn(fadeDuration);

        if (reenableInput && playerInput != null)
            playerInput.enabled = true;

        IsTransitioning = false;
    }

    private void OnDisable()
    {
        IsTransitioning = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere((Vector2)transform.position + insideOffset, 0.25f);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere((Vector2)transform.position + outsideOffset, 0.25f);
    }
}
