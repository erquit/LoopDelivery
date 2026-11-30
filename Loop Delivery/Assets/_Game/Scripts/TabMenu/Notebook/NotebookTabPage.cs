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

    private PlayerController playerController;
    private ClueInventory clueInventory;

    void OnEnable()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("Player GameObject not found in the scene.");
            return;
        }

        playerController = player.GetComponent<PlayerController>();
        if (playerController != null) playerController.enabled = false;

        clueInventory = player.GetComponent<ClueInventory>();
        if (clueInventory == null)
        {
            Debug.LogWarning("ClueInventory component not found on the player.");
            return;
        }
        clueInventory.enabled = false;

        // true = also find inactive nodes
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

        Refresh();
    }

    void OnDisable()
    {
        if (playerController != null) playerController.enabled = true;
        if (clueInventory != null) clueInventory.enabled = true;
    }

    private void Refresh()
    {
        foreach (ClueNode node in nodes)
            node.Refresh(clueInventory);

        foreach (Transform child in linesParent)
            Destroy(child.gameObject);

        foreach (ClueNode node in nodes)
        {
            if (!clueInventory.IsDiscovered(node.clue)) continue;

            foreach (NotebookEntryDataSO target in node.clue.leadsTo)
            {
                if (clueInventory.IsDiscovered(target) &&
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
