using System.Collections.Generic;
using UnityEngine;

public class NotebookTabPage : MonoBehaviour
{
    [SerializeField] private RectTransform nodesParent;
    [SerializeField] private RectTransform linesParent;
    [SerializeField] private RectTransform linePrefab;
    [SerializeField] private float lineThickness = 4f;

    private ClueNode[] nodes;
    private readonly Dictionary<NotebookEntryDataSO, ClueNode> nodeByClue = new Dictionary<NotebookEntryDataSO, ClueNode>();

    private ClueInventory clueInventory;
    internal RectTransform Board => nodesParent;
    internal bool RouteManaged { get; set; }

    internal void DrawConnections(ClueNode[] visible)
    {
        ClearLines();
        linesParent.gameObject.SetActive(true);
        foreach (var node in visible)
        {
            if (!node.gameObject.activeSelf || node.clue == null || node.clue.leadsTo == null) continue;
            foreach (var other in visible)
                if (other.gameObject.activeSelf && node.clue.leadsTo.Contains(other.clue))
                    DrawLine(node.Rect,other.Rect);
        }
    }

    void OnEnable()
    {
        if (RouteManaged) return;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("Player GameObject not found in the scene.");
            return;
        }

        clueInventory = player.GetComponent<ClueInventory>();
        if (clueInventory == null)
        {
            Debug.LogWarning("ClueInventory component not found on the player.");
            return;
        }

        if (nodesParent == null) return;

        nodeByClue.Clear();
        nodes = nodesParent.GetComponentsInChildren<ClueNode>(true);
        foreach (ClueNode node in nodes)
        {
            if (node.clue == null)
            {
                Debug.LogWarning($"ClueNode '{node.name}' has no clue assigned.");
                continue;
            }
            nodeByClue[node.clue] = node;
        }

        if (linesParent != null)
            linesParent.gameObject.SetActive(true);

        Refresh();
    }

    private void OnDisable()
    {
        ClearLines();
        if (linesParent != null)
            linesParent.gameObject.SetActive(false);
    }

    private void ClearLines()
    {
        if (linesParent == null) return;
        for (int i = linesParent.childCount - 1; i >= 0; i--)
        {
            Transform child = linesParent.GetChild(i);
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
    }

    private void Refresh()
    {
        if (nodes == null || clueInventory == null) return;

        foreach (ClueNode node in nodes)
            node.Refresh(clueInventory);

        if (linesParent == null) return;

        ClearLines();

        foreach (ClueNode node in nodes)
        {
            if (node.clue == null || !clueInventory.IsDiscovered(node.clue) || node.clue.leadsTo == null)
                continue;

            foreach (NotebookEntryDataSO target in node.clue.leadsTo)
            {
                if (target != null &&
                    clueInventory.IsDiscovered(target) &&
                    nodeByClue.TryGetValue(target, out ClueNode targetNode))
                {
                    DrawLine(node.Rect, targetNode.Rect);
                }
            }
        }
    }
    
    private Vector2 GetPinPoint(RectTransform node)
    {

        float pinInsetFromTop = 10f;

        Rect r = node.rect;
        Vector3 localPin = new Vector3(r.center.x, r.yMax - pinInsetFromTop, 0f);
        return linesParent.InverseTransformPoint(node.TransformPoint(localPin));
    }

    private void DrawLine(RectTransform from, RectTransform to)
    {
        if (linePrefab == null)
        {
            Debug.LogWarning("Line prefab is not assigned.");
            return;
        }

        // Convert both node positions into the lines container's space
        Vector2 start = GetPinPoint(from);
        Vector2 end = GetPinPoint(to);
        Vector2 dir = end - start;

        RectTransform line = Instantiate(linePrefab, linesParent);
        line.localPosition = start;
        line.sizeDelta = new Vector2(dir.magnitude, lineThickness);
        line.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
    }

}
