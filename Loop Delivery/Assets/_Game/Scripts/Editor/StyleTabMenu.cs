using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class StyleTabMenu
{
    private static readonly Color Ink = new Color32(49, 67, 55, 255);
    private static readonly Color InkDark = new Color32(38, 53, 43, 255);
    private static readonly Color Paper = new Color32(247, 235, 207, 255);
    private static readonly Color PaperCard = new Color32(236, 223, 190, 255);
    private static readonly Color PaperBoard = new Color32(226, 213, 178, 255);
    private static readonly Color Gold = new Color32(179, 146, 83, 255);
    private static readonly Color SealRed = new Color32(170, 68, 51, 255);
    private static readonly Color ShadowTint = new Color32(21, 32, 24, 100);

    private const string PaperSpritePath = "Assets/_Game/Scripts/UI/CourierPaper.png";
    private const string NotebookCanvasPath = "Assets/_Game/Prefabs/TabMenu/NotebookCanvas.prefab";
    private const string PackageItemPath = "Assets/_Game/Prefabs/TabMenu/Packages/PackageItem.prefab";
    private const string ClueNodePath = "Assets/_Game/Prefabs/TabMenu/Notebook/ClueNode.prefab";
    private const string ClueLinePath = "Assets/_Game/Prefabs/TabMenu/Notebook/ClueLine.prefab";

    [MenuItem("Tools/Loop Delivery/Style Tab Menu (Courier Theme)")]
    public static void ApplyCourierTheme()
    {
        Sprite paper = AssetDatabase.LoadAssetAtPath<Sprite>(PaperSpritePath);
        if (paper == null)
        {
            Debug.LogError($"StyleTabMenu: CourierPaper sprite not found at {PaperSpritePath}.");
            return;
        }

        EditPrefab(NotebookCanvasPath, root => StyleNotebookCanvas(root, paper));
        EditPrefab(PackageItemPath, root => StylePackageItem(root, paper));
        EditPrefab(ClueNodePath, root => StyleClueNode(root, paper));
        EditPrefab(ClueLinePath, StyleClueLine);

        AssetDatabase.SaveAssets();
        Debug.Log("Styled NotebookCanvas, PackageItem, ClueNode, and ClueLine with the Courier Paper & Ink theme.");
    }

    private static void StyleNotebookCanvas(GameObject root, Sprite paper)
    {
        var canvas = root.GetComponent<Canvas>();
        if (canvas != null)
            canvas.sortingOrder = 25;

        Transform notebookPanel = root.transform.Find("Notebook");
        if (notebookPanel == null)
        {
            Debug.LogError("StyleTabMenu: 'Notebook' panel not found in NotebookCanvas.");
            return;
        }

        // Framed ledger container matching ExpandedMap and DialogueCanvas
        var panelRect = (RectTransform)notebookPanel;
        panelRect.anchorMin = new Vector2(0.08f, 0.08f);
        panelRect.anchorMax = new Vector2(0.92f, 0.92f);
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        var panelImg = notebookPanel.GetComponent<Image>() ?? notebookPanel.gameObject.AddComponent<Image>();
        panelImg.sprite = null;
        panelImg.color = Ink;
        Border(notebookPanel.gameObject, Gold, 2f);
        DropShadow(notebookPanel.gameObject);

        const float sidebarWidth = 170f;

        // Left ledger spine (ContentMenu)
        Transform contentMenu = notebookPanel.Find("ContentMenu");
        if (contentMenu != null)
        {
            var menuRect = (RectTransform)contentMenu;
            menuRect.anchorMin = new Vector2(0f, 0f);
            menuRect.anchorMax = new Vector2(0f, 1f);
            menuRect.pivot = new Vector2(0f, 0.5f);
            menuRect.anchoredPosition = Vector2.zero;
            menuRect.sizeDelta = new Vector2(sidebarWidth, 0f);

            var menuImg = contentMenu.GetComponent<Image>();
            if (menuImg != null)
            {
                menuImg.sprite = null;
                menuImg.color = Ink;
            }

            // Gold vertical rule separating spine from paper pages
            Transform divider = contentMenu.Find("SpineRule");
            GameObject dividerGo = divider != null ? divider.gameObject : new GameObject("SpineRule", typeof(RectTransform), typeof(Image));
            dividerGo.transform.SetParent(contentMenu, false);
            var divRect = (RectTransform)dividerGo.transform;
            divRect.anchorMin = new Vector2(1f, 0.02f);
            divRect.anchorMax = new Vector2(1f, 0.98f);
            divRect.pivot = new Vector2(1f, 0.5f);
            divRect.anchoredPosition = Vector2.zero;
            divRect.sizeDelta = new Vector2(2f, 0f);
            var divImg = dividerGo.GetComponent<Image>();
            divImg.color = Gold;
            divImg.raycastTarget = false;

            // Header label on spine
            EnsureLabel(contentMenu, "SpineHeader", "COURIER\nLEDGER", 13, Gold, FontStyles.Bold,
                new Vector2(0.08f, 0.88f), new Vector2(0.92f, 0.97f), TextAlignmentOptions.Center, 2f);

            // Footer hint on spine
            EnsureLabel(contentMenu, "CloseHint", "Tab / Esc\nClose", 12, new Color(Paper.r, Paper.g, Paper.b, 0.8f),
                FontStyles.Normal, new Vector2(0.08f, 0.03f), new Vector2(0.92f, 0.11f), TextAlignmentOptions.Center, 0f);

            StyleTabButton(contentMenu.Find("NotebookButton"), -108f, true);
            StyleTabButton(contentMenu.Find("PackagesButton"), -178f, false);
        }

        // Right paper page area (ContentPanel)
        Transform contentPanel = notebookPanel.Find("ContentPanel");
        if (contentPanel != null)
        {
            var cpRect = (RectTransform)contentPanel;
            cpRect.anchorMin = new Vector2(0f, 0f);
            cpRect.anchorMax = new Vector2(1f, 1f);
            cpRect.offsetMin = new Vector2(sidebarWidth + 12f, 12f);
            cpRect.offsetMax = new Vector2(-12f, -12f);

            var cpImg = contentPanel.GetComponent<Image>();
            if (cpImg != null)
                ApplyPaper(cpImg, paper, Color.white);
            Border(contentPanel.gameObject, Gold, 1.5f);

            // Packages page
            Transform packagesPage = contentPanel.Find("Packages");
            if (packagesPage != null)
            {
                var pRect = (RectTransform)packagesPage;
                pRect.anchorMin = Vector2.zero;
                pRect.anchorMax = Vector2.one;
                pRect.offsetMin = new Vector2(20f, 20f);
                pRect.offsetMax = new Vector2(-20f, -20f);

                var pImg = packagesPage.GetComponent<Image>();
                if (pImg != null)
                {
                    pImg.sprite = null;
                    pImg.color = new Color(0f, 0f, 0f, 0f);
                }

                Transform list = packagesPage.Find("PackagesList");
                if (list != null)
                {
                    var listRect = (RectTransform)list;
                    listRect.anchorMin = Vector2.zero;
                    listRect.anchorMax = Vector2.one;
                    listRect.offsetMin = new Vector2(8f, 8f);
                    listRect.offsetMax = new Vector2(-8f, -8f);

                    var vlg = list.GetComponent<VerticalLayoutGroup>();
                    if (vlg != null)
                    {
                        vlg.padding = new RectOffset(8, 8, 8, 8);
                        vlg.spacing = 12f;
                        vlg.childAlignment = TextAnchor.UpperCenter;
                        vlg.childControlWidth = true;
                        vlg.childControlHeight = false;
                        vlg.childForceExpandWidth = true;
                        vlg.childForceExpandHeight = false;
                    }
                }
            }

            // Clue Notebook page
            Transform cluePage = contentPanel.Find("Notebook");
            if (cluePage != null)
            {
                var cRect = (RectTransform)cluePage;
                cRect.anchorMin = Vector2.zero;
                cRect.anchorMax = Vector2.one;
                cRect.offsetMin = new Vector2(18f, 18f);
                cRect.offsetMax = new Vector2(-18f, -18f);

                var cImg = cluePage.GetComponent<Image>();
                if (cImg != null)
                    ApplyPaper(cImg, paper, PaperBoard);
                Border(cluePage.gameObject, Gold, 1f);
            }
        }
    }

    private static void StyleTabButton(Transform buttonTransform, float topY, bool activeByDefault)
    {
        if (buttonTransform == null) return;

        var rect = (RectTransform)buttonTransform;
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, topY);
        rect.sizeDelta = new Vector2(138f, 54f);

        var img = buttonTransform.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = null;
            img.color = activeByDefault ? Paper : InkDark;
        }
        Border(buttonTransform.gameObject, Gold, 1.5f);

        var button = buttonTransform.GetComponent<Button>();
        if (button != null)
        {
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color32(238, 228, 200, 255);
            colors.pressedColor = new Color32(215, 202, 168, 255);
            colors.selectedColor = Color.white;
            button.colors = colors;
        }

        TMP_Text label = buttonTransform.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
        {
            var lRect = (RectTransform)label.transform;
            lRect.anchorMin = Vector2.zero;
            lRect.anchorMax = Vector2.one;
            lRect.offsetMin = new Vector2(8f, 4f);
            lRect.offsetMax = new Vector2(-8f, -4f);

            label.text = label.text.Trim();
            label.fontSize = 18;
            label.fontStyle = activeByDefault ? FontStyles.Bold : FontStyles.Normal;
            label.color = activeByDefault ? Ink : Paper;
            label.alignment = TextAlignmentOptions.Center;
            label.overflowMode = TextOverflowModes.Truncate;
        }
    }

    private static void StylePackageItem(GameObject root, Sprite paper)
    {
        var rect = (RectTransform)root.transform;
        rect.sizeDelta = new Vector2(rect.sizeDelta.x, 66f);

        var le = root.GetComponent<LayoutElement>() ?? root.AddComponent<LayoutElement>();
        le.minHeight = 66f;
        le.preferredHeight = 66f;

        var img = root.GetComponent<Image>();
        if (img != null)
            ApplyPaper(img, paper, PaperCard);
        Border(root, Gold, 1.5f);
        DropShadow(root);

        Transform idTransform = root.transform.Find("IdText");
        if (idTransform != null)
        {
            var r = (RectTransform)idTransform;
            r.anchorMin = new Vector2(0f, 0f);
            r.anchorMax = new Vector2(0.16f, 1f);
            r.offsetMin = new Vector2(14f, 6f);
            r.offsetMax = new Vector2(-6f, -6f);

            var tmp = idTransform.GetComponent<TMP_Text>();
            if (tmp != null)
            {
                tmp.fontSize = 24;
                tmp.fontStyle = FontStyles.Bold;
                tmp.color = SealRed;
                tmp.alignment = TextAlignmentOptions.Midline;
                tmp.overflowMode = TextOverflowModes.Truncate;
            }
        }

        Transform destTransform = root.transform.Find("DesinationText");
        if (destTransform != null)
        {
            var r = (RectTransform)destTransform;
            r.anchorMin = new Vector2(0.17f, 0f);
            r.anchorMax = new Vector2(0.98f, 1f);
            r.offsetMin = new Vector2(8f, 6f);
            r.offsetMax = new Vector2(-14f, -6f);

            var tmp = destTransform.GetComponent<TMP_Text>();
            if (tmp != null)
            {
                tmp.fontSize = 22;
                tmp.fontStyle = FontStyles.Normal;
                tmp.color = Ink;
                tmp.alignment = TextAlignmentOptions.MidlineLeft;
                tmp.overflowMode = TextOverflowModes.Truncate;
            }
        }
    }

    private static void StyleClueNode(GameObject root, Sprite paper)
    {
        var img = root.GetComponent<Image>();
        if (img != null)
            ApplyPaper(img, paper, Color.white);
        Border(root, Ink, 2f);
        DropShadow(root);

        TMP_Text title = root.GetComponentInChildren<TMP_Text>(true);
        if (title != null)
        {
            title.color = Ink;
            title.fontStyle = FontStyles.Bold;
            title.enableAutoSizing = true;
            title.fontSizeMin = 14;
            title.fontSizeMax = 24;
            title.alignment = TextAlignmentOptions.Center;
            title.overflowMode = TextOverflowModes.Truncate;
        }
    }

    private static void StyleClueLine(GameObject root)
    {
        var img = root.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = null;
            img.color = SealRed;
        }
    }

    private static void ApplyPaper(Image img, Sprite paper, Color tint)
    {
        img.sprite = paper;
        img.type = Image.Type.Tiled;
        img.color = tint;
    }

    private static void Border(GameObject go, Color tint, float width)
    {
        var outline = go.GetComponent<Outline>() ?? go.AddComponent<Outline>();
        outline.effectColor = tint;
        outline.effectDistance = new Vector2(width, -width);
    }

    private static void DropShadow(GameObject go)
    {
        var shadow = go.GetComponents<Shadow>().FirstOrDefault(s => !(s is Outline))
            ?? go.AddComponent<Shadow>();
        shadow.effectColor = ShadowTint;
        shadow.effectDistance = new Vector2(4f, -5f);
    }

    private static void EnsureLabel(Transform parent, string name, string text, float size, Color color,
        FontStyles style, Vector2 anchorMin, Vector2 anchorMax, TextAlignmentOptions align, float charSpacing)
    {
        Transform existing = parent.Find(name);
        GameObject go = existing != null ? existing.gameObject : new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var rect = (RectTransform)go.transform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        tmp.text = text;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = align;
        tmp.characterSpacing = charSpacing;
        tmp.raycastTarget = false;
        tmp.overflowMode = TextOverflowModes.Truncate;
    }

    private static void EditPrefab(string path, Action<GameObject> edit)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            edit(root);
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }
}
