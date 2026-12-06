using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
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
    private const string ClockManagerPath = "Assets/_Game/Prefabs/ClockManager/Global Clock Manager.prefab";
    private const string MinimapCanvasPath = "Assets/_Game/Prefabs/Minimap/MinimapCanvas.prefab";
    private const string MinimapArtPath = "Assets/_Game/Sprites/UI/District1Minimap.png";
    private const string TabKeySpritePath = "Assets/_Game/Sprites/UI/Tab.png";
    private const string MapKeySpritePath = "Assets/_Game/Sprites/UI/M.png";
    private const string PixelFontPath = "Assets/_Game/UI/Fonts/lower-pixel/LowresPixel-Regular SDF.asset";

    [MenuItem("Tools/Loop Delivery/Useful Scripts/Style Tab Menu (Courier Theme)")]
    public static void ApplyCourierTheme()
    {
        Sprite paper = AssetDatabase.LoadAssetAtPath<Sprite>(PaperSpritePath);
        if (paper == null)
        {
            Debug.LogError($"StyleTabMenu: CourierPaper sprite not found at {PaperSpritePath}.");
            return;
        }

        EditPrefab(ClueNodePath, root => StyleClueNode(root, paper));
        EditPrefab(ClueLinePath, StyleClueLine);
        EditPrefab(PackageItemPath, root => StylePackageItem(root, paper));
        EditPrefab(NotebookCanvasPath, root => StyleNotebookCanvas(root, paper));

        AssetDatabase.SaveAssets();
        RefreshSceneNotebookCanvas();

        Debug.Log("Styled NotebookCanvas (ScaleWithScreenSize 1280x720), PackageItem, ClueNode, and ClueLine with large readable Courier theme.");
    }

    [MenuItem("Tools/Loop Delivery/Useful Scripts/Style Clock HUD (Courier Theme)")]
    public static void ApplyClockTheme()
    {
        Sprite paper = AssetDatabase.LoadAssetAtPath<Sprite>(PaperSpritePath);
        if (paper == null)
        {
            Debug.LogError($"StyleTabMenu: CourierPaper sprite not found at {PaperSpritePath}.");
            return;
        }

        EditPrefab(ClockManagerPath, root => StyleClockHud(root, paper));
        AssetDatabase.SaveAssets();
        RefreshSceneClockHud();

        Debug.Log("Styled Global Clock Manager HUD (ScaleWithScreenSize 1280x720) with semi-translucent Courier Paper & Ink theme.");
    }

    [MenuItem("Tools/Loop Delivery/Useful Scripts/Update Minimap & Keycap HUD Hints")]
    public static void UpdateMinimapAndKeyHints()
    {
        Sprite mapArt = LoadFirstSprite(MinimapArtPath);
        Sprite tabSprite = LoadFirstSprite(TabKeySpritePath);
        Sprite mapKeySprite = LoadFirstSprite(MapKeySpritePath);
        Sprite spaceSprite = LoadFirstSprite("Assets/_Game/Sprites/UI/Space.png");
        Sprite cKeySprite = LoadFirstSprite("Assets/_Game/Sprites/UI/C.png");
        TMP_FontAsset pixelFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(PixelFontPath);

        if (mapArt == null)
        {
            Debug.LogError($"StyleTabMenu: District1Minimap sprite not found at {MinimapArtPath}.");
            return;
        }

        EditPrefab(MinimapCanvasPath, root => StyleMinimapAndHints(root, mapArt, tabSprite, mapKeySprite, spaceSprite, cKeySprite, pixelFont));
        AssetDatabase.SaveAssets();

        Scene scene = SceneManager.GetActiveScene();
        if (scene.IsValid())
            EditorSceneManager.MarkSceneDirty(scene);

        Debug.Log("Updated MinimapCanvas with simplified District 1 map art and bottom-right Tab / M keycap HUD hints.");
    }

    private static Sprite LoadFirstSprite(string path)
    {
        Sprite direct = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (direct != null) return direct;
        return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
    }

    private static void StyleMinimapAndHints(
        GameObject root,
        Sprite mapArt,
        Sprite tabSprite,
        Sprite mapKeySprite,
        Sprite spaceSprite,
        Sprite cKeySprite,
        TMP_FontAsset pixelFont)
    {
        var controller = root.GetComponent<MinimapController>();
        if (controller == null)
        {
            Debug.LogError("StyleTabMenu: MinimapController not found on MinimapCanvas.prefab.");
            return;
        }

        var cso = new SerializedObject(controller);
        var smallView = cso.FindProperty("smallView")?.objectReferenceValue as MinimapView;
        var expandedView = cso.FindProperty("expandedView")?.objectReferenceValue as MinimapView;
        var pinText = cso.FindProperty("pinText")?.objectReferenceValue as TMP_Text;

        if (smallView != null)
        {
            var sr = smallView.rectTransform;
            sr.anchorMin = Vector2.zero;
            sr.anchorMax = Vector2.one;
            sr.offsetMin = new Vector2(-5.5f, -5.5f);
            sr.offsetMax = new Vector2(5.5f, 5.5f);
            AttachMapArtBehindView(smallView, mapArt);
        }

        if (expandedView != null)
            AttachMapArtBehindView(expandedView, mapArt);

        if (pinText != null)
            pinText.text = string.Empty;

        BuildBottomRightKeyHints(root.transform, tabSprite, mapKeySprite, spaceSprite, cKeySprite, pixelFont);
    }

    private static void AttachMapArtBehindView(MinimapView view, Sprite mapArt)
    {
        var vso = new SerializedObject(view);
        float markerSize = vso.FindProperty("markerSize")?.floatValue ?? 5f;

        Transform parent = view.transform.parent;
        if (parent == null) return;

        Transform existing = parent.Find("MapArtFrame");
        GameObject frameObj = existing != null
            ? existing.gameObject
            : new GameObject("MapArtFrame", typeof(RectTransform));
        frameObj.transform.SetParent(parent, false);
        int viewIndex = view.transform.GetSiblingIndex();
        int frameIndex = frameObj.transform.GetSiblingIndex();
        if (frameIndex > viewIndex)
            frameObj.transform.SetSiblingIndex(viewIndex);
        else if (frameIndex < viewIndex - 1)
            frameObj.transform.SetSiblingIndex(viewIndex - 1);

        var viewRect = view.rectTransform;
        var frameRect = (RectTransform)frameObj.transform;
        frameRect.anchorMin = viewRect.anchorMin;
        frameRect.anchorMax = viewRect.anchorMax;
        frameRect.pivot = viewRect.pivot;
        frameRect.anchoredPosition = viewRect.anchoredPosition;
        frameRect.sizeDelta = viewRect.sizeDelta;

        // Match MinimapView.GetMapArea() exact padding (markerSize * 1.4f on all 4 sides)
        float inset = markerSize * 1.4f;
        frameRect.offsetMin = viewRect.offsetMin + Vector2.one * inset;
        frameRect.offsetMax = viewRect.offsetMax - Vector2.one * inset;

        Transform artChild = frameObj.transform.Find("MapArtImage");
        GameObject artObj = artChild != null
            ? artChild.gameObject
            : new GameObject("MapArtImage", typeof(RectTransform), typeof(Image), typeof(AspectRatioFitter));
        artObj.transform.SetParent(frameObj.transform, false);

        var artRect = (RectTransform)artObj.transform;
        artRect.anchorMin = Vector2.zero;
        artRect.anchorMax = Vector2.one;
        artRect.offsetMin = Vector2.zero;
        artRect.offsetMax = Vector2.zero;

        var img = artObj.GetComponent<Image>();
        img.sprite = mapArt;
        img.enabled = true;
        img.color = Color.white;
        img.type = Image.Type.Simple;
        img.preserveAspect = true;
        img.raycastTarget = false;
        vso.FindProperty("mapArtwork").objectReferenceValue = img;
        vso.ApplyModifiedPropertiesWithoutUndo();

        var fitter = artObj.GetComponent<AspectRatioFitter>();
        if (fitter == null) fitter = artObj.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        fitter.aspectRatio = 71f / 58f;
    }

    private static void BuildBottomRightKeyHints(
        Transform canvasRoot,
        Sprite tabSprite,
        Sprite mapKeySprite,
        Sprite spaceSprite,
        Sprite cKeySprite,
        TMP_FontAsset pixelFont)
    {
        Transform existing = canvasRoot.Find("HudKeyHints");
        if (existing != null)
            UnityEngine.Object.DestroyImmediate(existing.gameObject);

        var container = new GameObject("HudKeyHints", typeof(RectTransform), typeof(CanvasGroup), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter), typeof(BikeKeyHintController));
        container.transform.SetParent(canvasRoot, false);

        // Place behind ExpandedMap so the expanded map cleanly covers the corner hints when open
        Transform expanded = canvasRoot.Find("ExpandedMap");
        if (expanded != null)
            container.transform.SetSiblingIndex(expanded.GetSiblingIndex());

        var rect = (RectTransform)container.transform;
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(1f, 0f);
        rect.anchoredPosition = new Vector2(-12f, 12f);

        var cg = container.GetComponent<CanvasGroup>();
        cg.alpha = 0.72f;
        cg.blocksRaycasts = false;
        cg.interactable = false;

        var vlg = container.GetComponent<VerticalLayoutGroup>();
        vlg.childAlignment = TextAnchor.LowerRight;
        vlg.spacing = 5f;
        vlg.childControlWidth = false;
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = false;
        vlg.childForceExpandHeight = false;

        var csf = container.GetComponent<ContentSizeFitter>();
        csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        GameObject skateBadge = CreateKeyHintBadge(container.transform, "SkateKeyHint", cKeySprite, new Vector2(20f, 20f), "Use Skate", pixelFont);
        skateBadge.SetActive(false);
        GameObject bikeBadge = CreateKeyHintBadge(container.transform, "BikeKeyHint", spaceSprite, new Vector2(42f, 20f), "Use Bike", pixelFont);
        bikeBadge.SetActive(false);
        var bikeHintSo = new SerializedObject(container.GetComponent<BikeKeyHintController>());
        bikeHintSo.FindProperty("bikeKeyHint").objectReferenceValue = bikeBadge;
        bikeHintSo.FindProperty("skateKeyHint").objectReferenceValue = skateBadge;
        bikeHintSo.ApplyModifiedPropertiesWithoutUndo();

        CreateKeyHintBadge(container.transform, "MapKeyHint", mapKeySprite, new Vector2(20f, 20f), "Open Map", pixelFont);
        CreateKeyHintBadge(container.transform, "TabKeyHint", tabSprite, new Vector2(34f, 20f), "Open Courier Stash", pixelFont);
    }

    private static GameObject CreateKeyHintBadge(
        Transform parent,
        string name,
        Sprite keySprite,
        Vector2 iconSize,
        string labelText,
        TMP_FontAsset font)
    {
        var pill = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
        pill.transform.SetParent(parent, false);

        var bg = pill.GetComponent<Image>();
        bg.color = new Color32(28, 38, 33, 195);
        bg.raycastTarget = false;
        Border(pill, Gold, 1.25f);

        var hlg = pill.GetComponent<HorizontalLayoutGroup>();
        hlg.childAlignment = TextAnchor.MiddleLeft;
        hlg.spacing = 6f;
        hlg.padding = new RectOffset(6, 9, 4, 4);
        hlg.childControlWidth = false;
        hlg.childControlHeight = false;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;

        var csf = pill.GetComponent<ContentSizeFitter>();
        csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var iconObj = new GameObject("KeyIcon", typeof(RectTransform), typeof(Image));
        iconObj.transform.SetParent(pill.transform, false);
        ((RectTransform)iconObj.transform).sizeDelta = iconSize;
        var iconImg = iconObj.GetComponent<Image>();
        iconImg.sprite = keySprite;
        iconImg.color = Color.white;
        iconImg.preserveAspect = true;
        iconImg.raycastTarget = false;

        var textObj = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(ContentSizeFitter));
        textObj.transform.SetParent(pill.transform, false);
        var tmp = textObj.GetComponent<TextMeshProUGUI>();
        tmp.text = labelText;
        if (font != null) tmp.font = font;
        tmp.fontSize = 11.5f;
        tmp.color = Paper;
        tmp.alignment = TextAlignmentOptions.MidlineLeft;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.raycastTarget = false;

        var tcsf = textObj.GetComponent<ContentSizeFitter>();
        tcsf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        tcsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        return pill;
    }

    private static void StyleClockHud(GameObject root, Sprite paper)
    {
        Transform canvasTransform = root.transform.Find("TestClock");
        if (canvasTransform == null)
        {
            Debug.LogError("StyleTabMenu: 'TestClock' canvas not found in Global Clock Manager.prefab.");
            return;
        }

        var canvas = canvasTransform.GetComponent<Canvas>();
        if (canvas != null)
            canvas.sortingOrder = 15;

        var scaler = canvasTransform.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        Transform clockPanel = canvasTransform.Find("Clock");
        if (clockPanel == null)
        {
            Debug.LogError("StyleTabMenu: 'Clock' panel not found under TestClock.");
            return;
        }

        var rect = (RectTransform)clockPanel;
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(-18f, -18f);
        rect.sizeDelta = new Vector2(204f, 102f);

        // Semi-translucent warm Courier parchment card with Ink & Gold accents
        var bg = clockPanel.GetComponent<Image>();
        if (bg != null)
        {
            ApplyPaper(bg, paper, new Color(1f, 1f, 1f, 0.86f));
            bg.raycastTarget = false;
        }
        var existingCg = clockPanel.GetComponent<CanvasGroup>();
        if (existingCg != null)
            UnityEngine.Object.DestroyImmediate(existingCg);
        Border(clockPanel.gameObject, Ink, 2.5f);
        DropShadow(clockPanel.gameObject);

        // Top Ink binding bar (matches DialogueCanvas TopBinding)
        EnsureAccentBar(clockPanel, "TopBinding", Ink, new Vector2(0f, 0.92f), Vector2.one);

        // Thin Gold rule separating time digits from time-of-day label
        EnsureAccentBar(clockPanel, "MidRule", Gold, new Vector2(0.10f, 0.36f), new Vector2(0.90f, 0.385f));

        Transform timeTransform = clockPanel.Find("Time");
        if (timeTransform != null)
        {
            var tr = (RectTransform)timeTransform;
            tr.anchorMin = new Vector2(0.06f, 0.40f);
            tr.anchorMax = new Vector2(0.94f, 0.89f);
            tr.offsetMin = Vector2.zero;
            tr.offsetMax = Vector2.zero;

            var tmp = timeTransform.GetComponent<TMP_Text>();
            if (tmp != null)
            {
                tmp.enableAutoSizing = false;
                tmp.fontSize = 40;
                tmp.fontStyle = FontStyles.Bold;
                tmp.color = Ink;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.characterSpacing = 2f;
                tmp.raycastTarget = false;
                tmp.overflowMode = TextOverflowModes.Truncate;
            }
        }

        Transform todTransform = clockPanel.Find("TimeOfDay");
        if (todTransform != null)
        {
            var tr = (RectTransform)todTransform;
            tr.anchorMin = new Vector2(0.06f, 0.06f);
            tr.anchorMax = new Vector2(0.94f, 0.34f);
            tr.offsetMin = Vector2.zero;
            tr.offsetMax = Vector2.zero;

            var tmp = todTransform.GetComponent<TMP_Text>();
            if (tmp != null)
            {
                tmp.enableAutoSizing = true;
                tmp.fontSizeMin = 14;
                tmp.fontSizeMax = 19;
                tmp.fontSize = 18;
                tmp.fontStyle = FontStyles.Bold;
                tmp.color = new Color32(132, 92, 42, 255);
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.characterSpacing = 2.5f;
                tmp.raycastTarget = false;
                tmp.overflowMode = TextOverflowModes.Truncate;
            }
        }
    }

    private static void EnsureAccentBar(Transform parent, string name, Color tint, Vector2 anchorMin, Vector2 anchorMax)
    {
        Transform existing = parent.Find(name);
        GameObject go = existing != null ? existing.gameObject : new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rect = (RectTransform)go.transform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        var img = go.GetComponent<Image>();
        img.sprite = null;
        img.color = tint;
        img.raycastTarget = false;
    }

    private static void RefreshSceneClockHud()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid()) return;

        var clockPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ClockManagerPath);
        if (clockPrefab == null) return;

        bool touched = false;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (GlobalClockManager cm in root.GetComponentsInChildren<GlobalClockManager>(true))
            {
                if (PrefabUtility.GetCorrespondingObjectFromSource(cm.gameObject) != clockPrefab)
                    continue;

                foreach (TMP_Text tmp in cm.GetComponentsInChildren<TMP_Text>(true))
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(tmp))
                        PrefabUtility.RevertObjectOverride(tmp, InteractionMode.AutomatedAction);
                }
                foreach (CanvasScaler scaler in cm.GetComponentsInChildren<CanvasScaler>(true))
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(scaler))
                        PrefabUtility.RevertObjectOverride(scaler, InteractionMode.AutomatedAction);
                }
                EditorUtility.SetDirty(cm.gameObject);
                touched = true;
            }
        }

        if (touched)
            EditorSceneManager.MarkSceneDirty(scene);
    }

    private static void RefreshSceneNotebookCanvas()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid()) return;

        var notebookPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(NotebookCanvasPath);
        if (notebookPrefab == null) return;

        bool touched = false;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (TabMenu tabMenu in root.GetComponentsInChildren<TabMenu>(true))
            {
                if (PrefabUtility.GetCorrespondingObjectFromSource(tabMenu.gameObject) != notebookPrefab)
                    continue;

                // Clear stale TMP_Text and CanvasScaler scene overrides so prefab sizes apply immediately
                foreach (TMP_Text tmp in tabMenu.GetComponentsInChildren<TMP_Text>(true))
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(tmp))
                        PrefabUtility.RevertObjectOverride(tmp, InteractionMode.AutomatedAction);
                }
                var scaler = tabMenu.GetComponent<CanvasScaler>();
                if (scaler != null && PrefabUtility.IsPartOfPrefabInstance(scaler))
                    PrefabUtility.RevertObjectOverride(scaler, InteractionMode.AutomatedAction);

                EditorUtility.SetDirty(tabMenu.gameObject);
                touched = true;
            }
        }

        if (touched)
            EditorSceneManager.MarkSceneDirty(scene);
    }

    private static void StyleNotebookCanvas(GameObject root, Sprite paper)
    {
        var canvas = root.GetComponent<Canvas>();
        if (canvas != null)
            canvas.sortingOrder = 25;

        var scaler = root.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        Transform notebookPanel = root.transform.Find("Notebook");
        if (notebookPanel == null)
        {
            Debug.LogError("StyleTabMenu: 'Notebook' panel not found in NotebookCanvas.");
            return;
        }

        // Framed ledger container matching ExpandedMap and DialogueCanvas
        var panelRect = (RectTransform)notebookPanel;
        panelRect.anchorMin = new Vector2(0.06f, 0.07f);
        panelRect.anchorMax = new Vector2(0.94f, 0.93f);
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        var panelImg = notebookPanel.GetComponent<Image>() ?? notebookPanel.gameObject.AddComponent<Image>();
        panelImg.sprite = null;
        panelImg.color = Ink;
        Border(notebookPanel.gameObject, Gold, 2.5f);
        DropShadow(notebookPanel.gameObject);

        const float sidebarWidth = 240f;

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
            divRect.sizeDelta = new Vector2(3f, 0f);
            var divImg = dividerGo.GetComponent<Image>();
            divImg.color = Gold;
            divImg.raycastTarget = false;

            // Header label on spine
            EnsureLabel(contentMenu, "SpineHeader", "COURIER\nLEDGER", 22, Gold, FontStyles.Bold,
                new Vector2(0.06f, 0.83f), new Vector2(0.94f, 0.97f), TextAlignmentOptions.Center, 3f);

            // Footer hint on spine
            EnsureLabel(contentMenu, "CloseHint", "Tab / Esc\nClose", 20, Paper,
                FontStyles.Bold, new Vector2(0.06f, 0.03f), new Vector2(0.94f, 0.16f), TextAlignmentOptions.Center, 0f);

            StyleTabButton(contentMenu.Find("NotebookButton"), -125f, true);
            StyleTabButton(contentMenu.Find("PackagesButton"), -208f, false);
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
                pRect.offsetMin = new Vector2(18f, 18f);
                pRect.offsetMax = new Vector2(-18f, -18f);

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
                    listRect.offsetMin = new Vector2(6f, 6f);
                    listRect.offsetMax = new Vector2(-6f, -6f);

                    var vlg = list.GetComponent<VerticalLayoutGroup>();
                    if (vlg != null)
                    {
                        vlg.padding = new RectOffset(10, 10, 10, 10);
                        vlg.spacing = 14f;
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
                cRect.offsetMin = new Vector2(16f, 16f);
                cRect.offsetMax = new Vector2(-16f, -16f);

                var cImg = cluePage.GetComponent<Image>();
                if (cImg != null)
                    ApplyPaper(cImg, paper, PaperBoard);
                Border(cluePage.gameObject, Gold, 1f);

                // Keep NotebookLineSpace inside the Notebook tab page so clue lines always hide with the tab
                Transform strayLineSpace = contentPanel.Find("NotebookLineSpace");
                if (strayLineSpace != null)
                {
                    strayLineSpace.SetParent(cluePage, false);
                    strayLineSpace.SetAsFirstSibling();
                }

                // Ensure ClueNodes fit cleanly inside the 1280x720 scaled clue board
                Transform clueSpace = cluePage.Find("NotebookClueSpace");
                if (clueSpace != null)
                {
                    ClueNode[] nodes = clueSpace.GetComponentsInChildren<ClueNode>(true);
                    Vector2[] defaultPositions = { new(-180f, 70f), new(180f, -40f), new(-180f, -120f), new(180f, 110f) };
                    for (int i = 0; i < nodes.Length; i++)
                    {
                        var nr = (RectTransform)nodes[i].transform;
                        nr.anchorMin = new Vector2(0.5f, 0.5f);
                        nr.anchorMax = new Vector2(0.5f, 0.5f);
                        nr.pivot = new Vector2(0.5f, 0.5f);
                        nr.sizeDelta = new Vector2(230f, 96f);
                        nr.anchoredPosition = defaultPositions[i % defaultPositions.Length];
                    }
                }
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
        rect.sizeDelta = new Vector2(204f, 66f);

        var img = buttonTransform.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = null;
            img.color = activeByDefault ? Paper : InkDark;
        }
        Border(buttonTransform.gameObject, Gold, 2f);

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
            lRect.offsetMin = new Vector2(10f, 6f);
            lRect.offsetMax = new Vector2(-10f, -6f);

            label.enableAutoSizing = false;
            label.text = label.text.Trim();
            label.fontSize = 26;
            label.fontStyle = activeByDefault ? FontStyles.Bold : FontStyles.Normal;
            label.color = activeByDefault ? Ink : Paper;
            label.alignment = TextAlignmentOptions.Center;
            label.overflowMode = TextOverflowModes.Truncate;
        }
    }

    private static void StylePackageItem(GameObject root, Sprite paper)
    {
        var rect = (RectTransform)root.transform;
        rect.sizeDelta = new Vector2(rect.sizeDelta.x, 84f);

        var le = root.GetComponent<LayoutElement>() ?? root.AddComponent<LayoutElement>();
        le.minHeight = 84f;
        le.preferredHeight = 84f;

        var img = root.GetComponent<Image>();
        if (img != null)
            ApplyPaper(img, paper, PaperCard);
        Border(root, Gold, 2f);
        DropShadow(root);

        Transform idTransform = root.transform.Find("IdText");
        if (idTransform != null)
        {
            var r = (RectTransform)idTransform;
            r.anchorMin = new Vector2(0f, 0f);
            r.anchorMax = new Vector2(0.16f, 1f);
            r.offsetMin = new Vector2(16f, 8f);
            r.offsetMax = new Vector2(-6f, -8f);

            var tmp = idTransform.GetComponent<TMP_Text>();
            if (tmp != null)
            {
                tmp.enableAutoSizing = false;
                tmp.fontSize = 32;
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
            r.anchorMin = new Vector2(0.16f, 0f);
            r.anchorMax = new Vector2(0.71f, 1f);
            r.offsetMin = new Vector2(8f, 8f);
            r.offsetMax = new Vector2(-8f, -8f);

            var tmp = destTransform.GetComponent<TMP_Text>();
            if (tmp != null)
            {
                tmp.enableAutoSizing = true;
                tmp.fontSizeMin = 18;
                tmp.fontSizeMax = 28;
                tmp.fontSize = 26;
                tmp.fontStyle = FontStyles.Normal;
                tmp.color = Ink;
                tmp.alignment = TextAlignmentOptions.MidlineLeft;
                tmp.overflowMode = TextOverflowModes.Truncate;
            }
        }

        // Pin Location button on the right side of each parcel row
        Transform pinTransform = root.transform.Find("PinButton");
        GameObject pinGo = pinTransform != null
            ? pinTransform.gameObject
            : new GameObject("PinButton", typeof(RectTransform), typeof(Image), typeof(Button));
        pinGo.transform.SetParent(root.transform, false);

        var pinRect = (RectTransform)pinGo.transform;
        pinRect.anchorMin = new Vector2(0.73f, 0.16f);
        pinRect.anchorMax = new Vector2(0.98f, 0.84f);
        pinRect.offsetMin = Vector2.zero;
        pinRect.offsetMax = Vector2.zero;

        var pinImg = pinGo.GetComponent<Image>();
        pinImg.sprite = null;
        pinImg.color = Ink;
        Border(pinGo, Gold, 1.5f);

        var pinBtn = pinGo.GetComponent<Button>();
        ColorBlock pinColors = pinBtn.colors;
        pinColors.normalColor = Color.white;
        pinColors.highlightedColor = new Color32(235, 225, 200, 255);
        pinColors.pressedColor = new Color32(205, 192, 162, 255);
        pinColors.selectedColor = Color.white;
        pinBtn.colors = pinColors;

        Transform pinLabelTransform = pinGo.transform.Find("Label");
        GameObject pinLabelGo = pinLabelTransform != null
            ? pinLabelTransform.gameObject
            : new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        pinLabelGo.transform.SetParent(pinGo.transform, false);

        var labelRect = (RectTransform)pinLabelGo.transform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(8f, 4f);
        labelRect.offsetMax = new Vector2(-8f, -4f);

        var pinLabel = pinLabelGo.GetComponent<TextMeshProUGUI>();
        pinLabel.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        pinLabel.text = "Pin Location";
        pinLabel.enableAutoSizing = true;
        pinLabel.fontSizeMin = 16;
        pinLabel.fontSizeMax = 22;
        pinLabel.fontSize = 20;
        pinLabel.fontStyle = FontStyles.Bold;
        pinLabel.color = Paper;
        pinLabel.alignment = TextAlignmentOptions.Center;
        pinLabel.raycastTarget = false;
        pinLabel.overflowMode = TextOverflowModes.Truncate;

        var item = root.GetComponent<PackageListItem>();
        if (item != null)
        {
            var so = new SerializedObject(item);
            so.FindProperty("pinButton").objectReferenceValue = pinBtn;
            so.FindProperty("pinButtonText").objectReferenceValue = pinLabel;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    private static void StyleClueNode(GameObject root, Sprite paper)
    {
        var rect = (RectTransform)root.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(230f, 96f);

        var img = root.GetComponent<Image>();
        if (img != null)
            ApplyPaper(img, paper, Color.white);
        Border(root, Ink, 2f);
        DropShadow(root);

        TMP_Text title = root.GetComponentInChildren<TMP_Text>(true);
        if (title != null)
        {
            var tr = (RectTransform)title.transform;
            tr.anchorMin = Vector2.zero;
            tr.anchorMax = Vector2.one;
            tr.offsetMin = new Vector2(12f, 10f);
            tr.offsetMax = new Vector2(-12f, -10f);

            title.color = Ink;
            title.fontStyle = FontStyles.Bold;
            title.enableAutoSizing = true;
            title.fontSizeMin = 16;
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
        tmp.enableAutoSizing = false;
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
