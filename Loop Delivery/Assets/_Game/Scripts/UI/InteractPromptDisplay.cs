using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerInteractor))]
public class InteractPromptDisplay : MonoBehaviour
{
    [Header("Key Sprite (swap with Kenney Input Prompts anytime)")]
    [SerializeField] private Sprite promptSprite;

    [Header("Detection")]
    [Tooltip("Radius around the player to show the floating E key above nearby interactables.")]
    [SerializeField, Min(0.5f)] private float proximityRadius = 4.5f;
    [Tooltip("When enabled, shows a floating E key above every nearby interactable (the active target highlights brighter).")]
    [SerializeField] private bool showAllNearby = true;

    [Header("Position & Animation")]
    [SerializeField] private float verticalOffset = 0.45f;
    [SerializeField, Min(0.1f)] private float promptScale = 0.72f;
    [SerializeField, Range(0.2f, 1f)] private float nearbyAlpha = 0.78f;
    [SerializeField, Range(0.5f, 1f)] private float nearbyScaleFactor = 0.88f;
    [SerializeField] private float bobAmplitude = 0.08f;
    [SerializeField] private float bobSpeed = 4.5f;
    [SerializeField] private int sortingOrder = 50;

    private PlayerInteractor interactor;
    private readonly List<SpriteRenderer> pool = new();
    private readonly List<Collider2D> targets = new();

    private void Awake()
    {
        interactor = GetComponent<PlayerInteractor>();
    }

    private void OnDisable()
    {
        HideAll();
    }

    private void OnDestroy()
    {
        foreach (SpriteRenderer sr in pool)
        {
            if (sr != null)
                Destroy(sr.gameObject);
        }
        pool.Clear();
    }

    private void LateUpdate()
    {
        if (promptSprite == null || interactor == null ||
            Time.timeScale <= 0f || DepotDoor.IsTransitioning ||
            GameManager.isResetting || PrototypeForcedNightEvent.IsSequenceActive)
        {
            HideAll();
            return;
        }

        var town = Oakhaven.TownSession.Current;
        if (town && town.player.gameObject == gameObject)
        {
            DisplayTownKeys(town);
            return;
        }

        Collider2D activeTarget = interactor.FindActiveTargetCollider();
        CollectTargets(activeTarget);

        float bobY = Mathf.Sin(Time.unscaledTime * bobSpeed) * bobAmplitude;

        for (int i = 0; i < targets.Count; i++)
        {
            Collider2D target = targets[i];
            bool isActive = target == activeTarget;
            SpriteRenderer indicator = GetOrCreateIndicator(i);
            indicator.sprite = promptSprite;
            indicator.sortingOrder = sortingOrder;
            indicator.color = isActive ? Color.white : new Color(1f, 1f, 1f, nearbyAlpha);
            float scale = promptScale * (isActive ? 1f : nearbyScaleFactor);
            indicator.transform.localScale = Vector3.one * scale;

            Vector3 basePos = GetPromptBasePosition(target);
            indicator.transform.position = new Vector3(basePos.x, basePos.y + bobY, 0f);
            if (!indicator.gameObject.activeSelf)
                indicator.gameObject.SetActive(true);
        }

        for (int i = targets.Count; i < pool.Count; i++)
        {
            if (pool[i] != null && pool[i].gameObject.activeSelf)
                pool[i].gameObject.SetActive(false);
        }
    }

    // Keep the prefab's original floating key, scale, proximity, bob and active highlight.
    // Street interactions use named points, so they don't need extra physics triggers.
    private void DisplayTownKeys(Oakhaven.TownSession town)
    {
        int used = 0;
        var active = town.Target;
        var feet = (Vector2)transform.position;
        float bob = Mathf.Sin(Time.unscaledTime * bobSpeed) * bobAmplitude;
        foreach (var point in town.Zone.Points)
        {
            if (!point.interactable || !point.isActiveAndEnabled) continue;
            bool selected = point == active;
            if (!selected && (!showAllNearby || (point.Position - feet).sqrMagnitude > proximityRadius * proximityRadius))
                continue;
            if (town.Prompt != null && string.IsNullOrEmpty(town.Prompt(point))) continue;
            var sr = GetOrCreateIndicator(used++);
            sr.sprite = promptSprite;
            sr.sortingOrder = 3000 + sortingOrder;
            sr.color = selected ? Color.white : new Color(1f, 1f, 1f, nearbyAlpha);
            sr.transform.localScale = Vector3.one * promptScale * (selected ? 1f : nearbyScaleFactor);
            var position = point.KeyPosition(verticalOffset + bob);
            if (Mathf.Abs(feet.x - position.x) < .75f && position.y >= feet.y - .15f && position.y < feet.y + 2.6f)
                position.y = feet.y + 2.7f + bob;
            sr.transform.position = position;
            if (!sr.gameObject.activeSelf) sr.gameObject.SetActive(true);
            if (selected) town.PositionKeyCaption(position);
        }
        for (int i = used; i < pool.Count; i++)
            if (pool[i] && pool[i].gameObject.activeSelf) pool[i].gameObject.SetActive(false);
    }

    private void CollectTargets(Collider2D probed)
    {
        targets.Clear();

        if (!showAllNearby)
        {
            if (IsValidInteractable(probed))
            {
                targets.Add(probed);
                return;
            }
        }
        else if (IsValidInteractable(probed))
        {
            targets.Add(probed);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, proximityRadius, interactor.InteractableLayer);
        if (hits == null || hits.Length == 0)
            return;

        if (showAllNearby)
        {
            foreach (Collider2D col in hits)
            {
                if (IsValidInteractable(col) && !targets.Contains(col))
                    targets.Add(col);
            }
            return;
        }

        Collider2D closest = null;
        float bestDistSq = float.MaxValue;
        Vector2 origin = transform.position;

        foreach (Collider2D col in hits)
        {
            if (!IsValidInteractable(col)) continue;
            Vector2 nearestPt = col.ClosestPoint(origin);
            float distSq = (nearestPt - origin).sqrMagnitude;
            if (distSq < bestDistSq)
            {
                bestDistSq = distSq;
                closest = col;
            }
        }

        if (closest != null)
            targets.Add(closest);
    }

    private static bool IsValidInteractable(Collider2D col)
    {
        if (col == null || !col.enabled || !col.gameObject.activeInHierarchy)
            return false;

        IInteractable[] interactables = col.GetComponents<IInteractable>();
        for (int i = 0; i < interactables.Length; i++)
        {
            if (interactables[i] is Behaviour b && !b.enabled)
                continue;
            return true;
        }
        return false;
    }

    private Vector3 GetPromptBasePosition(Collider2D col)
    {
        if (col.TryGetComponent(out IInteractPromptPoint custom))
            return custom.PromptWorldPosition;

        SpriteRenderer sr = col.GetComponent<SpriteRenderer>();
        if (sr != null && sr.enabled && sr.sprite != null)
            return new Vector3(sr.bounds.center.x, sr.bounds.max.y + verticalOffset, 0f);

        return new Vector3(col.bounds.center.x, col.bounds.max.y + verticalOffset, 0f);
    }

    private SpriteRenderer GetOrCreateIndicator(int index)
    {
        while (pool.Count <= index)
        {
            var go = new GameObject($"InteractKeyPrompt_{pool.Count}");
            DontDestroyOnLoad(go);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = sortingOrder;
            go.SetActive(false);
            pool.Add(sr);
        }
        return pool[index];
    }

    private void HideAll()
    {
        for (int i = 0; i < pool.Count; i++)
        {
            if (pool[i] != null && pool[i].gameObject.activeSelf)
                pool[i].gameObject.SetActive(false);
        }
    }
}
