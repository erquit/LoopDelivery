using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class TitleScreenBuilder
{
    private const string ScenePath = "Assets/_Game/Scenes/TitleScreen.unity";
    private const string MainScenePath = "Assets/_Game/Scenes/Main.unity";
    private const string ConfigAssetPath = "Assets/_Game/Data/UI/DefaultTitleScreenConfig.asset";
    private const string ButtonPrefabPath = "Assets/_Game/Prefabs/UI/TitleScreen/TitleMenuButton.prefab";
    private const string SettingsPrefabPath = "Assets/_Game/Prefabs/UI/TitleScreen/SettingsPanel.prefab";
    private const string PauseMenuPrefabPath = "Assets/_Game/Prefabs/UI/PauseMenuCanvas.prefab";

    private const string TitleFontPath = "Assets/_Game/UI/Fonts/bytebounce/ByteBounce SDF.asset";
    private const string BodyFontPath = "Assets/_Game/UI/Fonts/lower-pixel/LowresPixel-Regular SDF.asset";
    private const string PaperSpritePath = "Assets/_Game/Scripts/UI/CourierPaper.png";
    private const string BackgroundSpritePath = "Assets/_Game/Sprites/UI/TitleScreen/TitleBackground.png";
    private const string ClickSfxPath = "Assets/_Game/Audio/click_002.ogg";
    private const string StartSfxPath = "Assets/_Game/Audio/confirmation_003.ogg";
    private const string DayMusicPath = "Assets/_Game/Audio/DayMusic.wav";

    private static readonly Color Ink = new Color32(49, 67, 55, 255);
    private static readonly Color Paper = new Color32(247, 235, 207, 245);
    private static readonly Color PaperSolid = new Color32(247, 235, 207, 255);
    private static readonly Color PaperCard = new Color32(236, 223, 190, 255);
    private static readonly Color Gold = new Color32(198, 162, 92, 255);
    private static readonly Color SubtitleGold = new Color32(236, 208, 144, 255);
    private static readonly Color SealRed = new Color32(170, 68, 51, 255);
    private static readonly Color ShadowTint = new Color32(14, 18, 28, 170);

    [MenuItem("Tools/Loop Delivery/Useful Scripts/Build Title Screen Scene")]
    public static void BuildTitleScreen()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        EnsureSharedAssets(out TMP_FontAsset titleFont, out TMP_FontAsset bodyFont, out Sprite paperSprite,
            out Sprite bgSprite, out GameObject buttonPrefab, out GameObject settingsPrefab);

        TitleScreenConfigSO config = CreateOrUpdateConfig(bgSprite);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Camera
        var camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        var cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(20, 24, 44, 255);
        camObj.AddComponent<AudioListener>();

        // EventSystem (Input System)
        var eventObj = new GameObject("EventSystem");
        eventObj.AddComponent<EventSystem>();
        eventObj.AddComponent<InputSystemUIInputModule>();

        // Canvas
        var canvasObj = new GameObject("TitleScreenCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        ConfigureScaler(canvasObj.GetComponent<CanvasScaler>());

        var audioSource = canvasObj.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        var controller = canvasObj.AddComponent<TitleScreenController>();

        // 1. Modular Background Layer
        var bgLayer = CreateUIObject("BackgroundLayer", canvasObj.transform);
        StretchFull(bgLayer);

        var bgObj = CreateUIObject("BackgroundImage", bgLayer.transform);
        StretchFull(bgObj);
        var bgImg = bgObj.AddComponent<Image>();
        bgImg.sprite = bgSprite;
        bgImg.color = Color.white;
        bgImg.preserveAspect = false;
        bgImg.raycastTarget = false;
        var fitter = bgObj.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = 16f / 9f;

        // 2. Title Header (top of screen)
        var header = CreateUIObject("TitleHeader", canvasObj.transform);
        var headerRect = (RectTransform)header.transform;
        headerRect.anchorMin = new Vector2(0.5f, 1f);
        headerRect.anchorMax = new Vector2(0.5f, 1f);
        headerRect.pivot = new Vector2(0.5f, 1f);
        headerRect.anchoredPosition = new Vector2(0f, -44f);
        headerRect.sizeDelta = new Vector2(900f, 165f);

        var titleShadow = CreateTMP("TitleShadow", header.transform, config.gameTitle, titleFont, 96f, new Color32(12, 16, 26, 225), TextAlignmentOptions.Center);
        var titleShadowRect = titleShadow.rectTransform;
        titleShadowRect.anchorMin = new Vector2(0f, 0.34f);
        titleShadowRect.anchorMax = new Vector2(1f, 1f);
        titleShadowRect.offsetMin = new Vector2(5f, -6f);
        titleShadowRect.offsetMax = new Vector2(5f, -6f);
        titleShadow.characterSpacing = 5f;

        var titleText = CreateTMP("TitleText", header.transform, config.gameTitle, titleFont, 96f, PaperSolid, TextAlignmentOptions.Center);
        var titleRect = titleText.rectTransform;
        titleRect.anchorMin = new Vector2(0f, 0.34f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.offsetMin = Vector2.zero;
        titleRect.offsetMax = Vector2.zero;
        titleText.characterSpacing = 5f;

        var rule = CreateUIObject("DividerRule", header.transform);
        var ruleRect = (RectTransform)rule.transform;
        ruleRect.anchorMin = new Vector2(0.24f, 0.28f);
        ruleRect.anchorMax = new Vector2(0.76f, 0.305f);
        ruleRect.offsetMin = Vector2.zero;
        ruleRect.offsetMax = Vector2.zero;
        var ruleImg = rule.AddComponent<Image>();
        ruleImg.color = Gold;
        ruleImg.raycastTarget = false;

        var subtitleText = CreateTMP("SubtitleText", header.transform, config.subtitle, bodyFont, 22f, SubtitleGold, TextAlignmentOptions.Center);
        var subRect = subtitleText.rectTransform;
        subRect.anchorMin = new Vector2(0f, 0f);
        subRect.anchorMax = new Vector2(1f, 0.25f);
        subRect.offsetMin = Vector2.zero;
        subRect.offsetMax = Vector2.zero;
        subtitleText.characterSpacing = 3f;

        // 3. Modular Main Menu Button Stack
        var mainMenuPanel = CreateUIObject("MainMenuPanel", canvasObj.transform);
        var menuRect = (RectTransform)mainMenuPanel.transform;
        menuRect.anchorMin = new Vector2(0.5f, 0.5f);
        menuRect.anchorMax = new Vector2(0.5f, 0.5f);
        menuRect.pivot = new Vector2(0.5f, 0.5f);
        menuRect.anchoredPosition = new Vector2(0f, -80f);
        menuRect.sizeDelta = new Vector2(310f, 280f);

        AddVerticalMenuLayout(mainMenuPanel, 14f);

        Button startBtn = InstantiateMenuButton(buttonPrefab, mainMenuPanel.transform, "StartGameButton", "START GAME");
        Button settingsBtn = InstantiateMenuButton(buttonPrefab, mainMenuPanel.transform, "SettingsButton", "SETTINGS");
        Button creditsBtn = InstantiateMenuButton(buttonPrefab, mainMenuPanel.transform, "CreditsButton", "CREDITS");
        Button exitBtn = InstantiateMenuButton(buttonPrefab, mainMenuPanel.transform, "ExitButton", "EXIT");

        // 4. Shared Modular Settings Overlay Prefab Instance
        var settingsInstance = (GameObject)PrefabUtility.InstantiatePrefab(settingsPrefab, canvasObj.transform);
        settingsInstance.name = "SettingsPanel";
        settingsInstance.SetActive(false);
        var settingsCtrl = settingsInstance.GetComponent<SettingsPanelController>();

        // 4b. Modular Credits Overlay Panel
        BuildCreditsPanel(canvasObj.transform, titleFont, bodyFont, paperSprite, buttonPrefab,
            out GameObject creditsPanel, out Button creditsBackBtn, out TMP_Text creditsBodyText, out TMP_Text creditsFooterText);

        // 5. Footer Text
        var footerText = CreateTMP("FooterText", canvasObj.transform, config.versionFooter, bodyFont, 15f, new Color32(232, 220, 195, 195), TextAlignmentOptions.Center);
        var footerRect = footerText.rectTransform;
        footerRect.anchorMin = new Vector2(0f, 0f);
        footerRect.anchorMax = new Vector2(1f, 0f);
        footerRect.pivot = new Vector2(0.5f, 0f);
        footerRect.anchoredPosition = new Vector2(0f, 14f);
        footerRect.sizeDelta = new Vector2(0f, 28f);
        footerText.characterSpacing = 2f;

        // 6. Fullscreen Fade Overlay
        var fadeObj = CreateUIObject("FadeOverlay", canvasObj.transform);
        StretchFull(fadeObj);
        var fadeImg = fadeObj.AddComponent<Image>();
        fadeImg.color = Color.black;
        fadeImg.raycastTarget = true;
        var fadeGroup = fadeObj.AddComponent<CanvasGroup>();
        fadeGroup.alpha = 0f;
        fadeGroup.blocksRaycasts = false;

        // Wire TitleScreenController
        var so = new SerializedObject(controller);
        so.FindProperty("config").objectReferenceValue = config;
        so.FindProperty("backgroundImage").objectReferenceValue = bgImg;
        so.FindProperty("titleText").objectReferenceValue = titleText;
        so.FindProperty("titleShadowText").objectReferenceValue = titleShadow;
        so.FindProperty("subtitleText").objectReferenceValue = subtitleText;
        so.FindProperty("footerText").objectReferenceValue = footerText;
        so.FindProperty("mainMenuPanel").objectReferenceValue = mainMenuPanel;
        so.FindProperty("startGameButton").objectReferenceValue = startBtn;
        so.FindProperty("settingsButton").objectReferenceValue = settingsBtn;
        so.FindProperty("creditsButton").objectReferenceValue = creditsBtn;
        so.FindProperty("exitButton").objectReferenceValue = exitBtn;
        so.FindProperty("settingsPanel").objectReferenceValue = settingsCtrl;
        so.FindProperty("creditsPanel").objectReferenceValue = creditsPanel;
        so.FindProperty("creditsBackButton").objectReferenceValue = creditsBackBtn;
        so.FindProperty("creditsBodyText").objectReferenceValue = creditsBodyText;
        so.FindProperty("creditsFooterText").objectReferenceValue = creditsFooterText;
        so.FindProperty("fadeOverlay").objectReferenceValue = fadeGroup;
        so.FindProperty("uiAudioSource").objectReferenceValue = audioSource;
        so.ApplyModifiedPropertiesWithoutUndo();
        controller.ApplyConfig();

        EditorSceneManager.SaveScene(scene, ScenePath);
        UpdateBuildSettings();
        AssetDatabase.SaveAssets();

        Debug.Log($"Built modular Title Screen at {ScenePath} with shared SettingsPanel prefab.");
    }

    [MenuItem("Tools/Loop Delivery/Useful Scripts/Setup Pause Menu in Current Scene")]
    public static void SetupPauseMenuInCurrentScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid())
        {
            Debug.LogError("TitleScreenBuilder: No active scene open.");
            return;
        }
        if (scene.name == "TitleScreen")
        {
            Debug.LogWarning("TitleScreenBuilder: Open Main.unity (not TitleScreen) before running Setup Pause Menu in Current Scene.");
            return;
        }

        EnsureSharedAssets(out TMP_FontAsset titleFont, out TMP_FontAsset bodyFont, out Sprite paperSprite,
            out _, out GameObject buttonPrefab, out GameObject settingsPrefab);

        GameObject pausePrefab = CreateOrUpdatePauseMenuPrefab(titleFont, bodyFont, paperSprite, buttonPrefab, settingsPrefab);

        PauseMenuController existing = Object.FindFirstObjectByType<PauseMenuController>(FindObjectsInactive.Include);
        if (existing != null)
            Object.DestroyImmediate(existing.gameObject);

        var instance = (GameObject)PrefabUtility.InstantiatePrefab(pausePrefab, scene);
        instance.name = "PauseMenuCanvas";
        EditorUtility.SetDirty(instance);

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log($"Added modular PauseMenuCanvas to '{scene.name}' (Esc to pause/resume). Save the scene (Ctrl+S).");
    }

    private static void EnsureSharedAssets(
        out TMP_FontAsset titleFont,
        out TMP_FontAsset bodyFont,
        out Sprite paperSprite,
        out Sprite bgSprite,
        out GameObject buttonPrefab,
        out GameObject settingsPrefab)
    {
        EnsureFolder("Assets/_Game/Data/UI");
        EnsureFolder("Assets/_Game/Prefabs/UI/TitleScreen");
        EnsureFolder("Assets/_Game/Scenes");

        titleFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(TitleFontPath);
        bodyFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(BodyFontPath);
        paperSprite = AssetDatabase.LoadAssetAtPath<Sprite>(PaperSpritePath);
        bgSprite = AssetDatabase.LoadAssetAtPath<Sprite>(BackgroundSpritePath);

        buttonPrefab = CreateOrUpdateButtonPrefab(bodyFont, paperSprite);
        settingsPrefab = CreateOrUpdateSettingsPrefab(titleFont, bodyFont, paperSprite, buttonPrefab);
    }

    private static TitleScreenConfigSO CreateOrUpdateConfig(Sprite bgSprite)
    {
        var config = AssetDatabase.LoadAssetAtPath<TitleScreenConfigSO>(ConfigAssetPath);
        if (config == null)
        {
            config = ScriptableObject.CreateInstance<TitleScreenConfigSO>();
            AssetDatabase.CreateAsset(config, ConfigAssetPath);
        }

        if (config.backgroundSprite == null)
            config.backgroundSprite = bgSprite;

        AudioClip click = AssetDatabase.LoadAssetAtPath<AudioClip>(ClickSfxPath);
        AudioClip start = AssetDatabase.LoadAssetAtPath<AudioClip>(StartSfxPath);
        AudioClip dayMusic = AssetDatabase.LoadAssetAtPath<AudioClip>(DayMusicPath);
        if (config.hoverSfx == null) config.hoverSfx = click;
        if (config.clickSfx == null) config.clickSfx = click;
        if (config.startGameSfx == null) config.startGameSfx = start;
        if (config.titleMusicClip == null) config.titleMusicClip = dayMusic;
        if (string.IsNullOrWhiteSpace(config.gameplaySceneName)) config.gameplaySceneName = "Main";
        if (config.credits == null || config.credits.Length == 0)
        {
            config.credits = new[]
            {
                new TitleScreenConfigSO.CreditEntry { memberName = "Andrii Lushchan", roleTag = "Team Leader / Developer" },
                new TitleScreenConfigSO.CreditEntry { memberName = "Bogdan Prunescu", roleTag = "Developer" },
                new TitleScreenConfigSO.CreditEntry { memberName = "Elif Tellal", roleTag = "Designer" },
                new TitleScreenConfigSO.CreditEntry { memberName = "Gabriele Bovo", roleTag = "Developer" },
                new TitleScreenConfigSO.CreditEntry { memberName = "Xiangyu Zhang", roleTag = "Developer" }
            };
        }
        if (string.IsNullOrWhiteSpace(config.creditsFooter))
            config.creditsFooter = "Videogame Design and Programming  •  Politecnico di Milano";

        EditorUtility.SetDirty(config);
        return config;
    }

    private static void BuildCreditsPanel(
        Transform canvasTransform,
        TMP_FontAsset titleFont,
        TMP_FontAsset bodyFont,
        Sprite paperSprite,
        GameObject buttonPrefab,
        out GameObject overlay,
        out Button backBtn,
        out TMP_Text bodyText,
        out TMP_Text footerText)
    {
        overlay = CreateUIObject("CreditsPanel", canvasTransform);
        StretchFull(overlay);
        overlay.AddComponent<Image>().color = new Color32(12, 16, 26, 175);

        var card = CreateUIObject("Card", overlay.transform);
        var cardRect = (RectTransform)card.transform;
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.pivot = new Vector2(0.5f, 0.5f);
        cardRect.sizeDelta = new Vector2(640f, 470f);

        var cardImg = card.AddComponent<Image>();
        cardImg.sprite = paperSprite;
        cardImg.type = paperSprite != null ? Image.Type.Tiled : Image.Type.Simple;
        cardImg.color = PaperSolid;
        AddOutline(card, Ink, new Vector2(3f, -3f));
        AddShadow(card, ShadowTint, new Vector2(6f, -8f));

        // Header bar
        var headerBar = CreateUIObject("HeaderBar", card.transform);
        var hbRect = (RectTransform)headerBar.transform;
        hbRect.anchorMin = new Vector2(0f, 1f);
        hbRect.anchorMax = new Vector2(1f, 1f);
        hbRect.pivot = new Vector2(0.5f, 1f);
        hbRect.sizeDelta = new Vector2(0f, 64f);
        headerBar.AddComponent<Image>().color = Ink;

        var headerLabel = CreateTMP("Heading", headerBar.transform, "CREDITS", titleFont, 42f, PaperSolid, TextAlignmentOptions.Center);
        StretchFull(headerLabel.gameObject);
        headerLabel.characterSpacing = 3f;

        // Team roster list
        bodyText = CreateTMP("TeamList", card.transform, "", bodyFont, 21f, Ink, TextAlignmentOptions.Center);
        var bodyRect = bodyText.rectTransform;
        bodyRect.anchorMin = new Vector2(0.06f, 0.30f);
        bodyRect.anchorMax = new Vector2(0.94f, 0.82f);
        bodyRect.offsetMin = Vector2.zero;
        bodyRect.offsetMax = Vector2.zero;
        bodyText.lineSpacing = 22f;

        // Divider
        var rule = CreateUIObject("CreditsDivider", card.transform);
        var rRect = (RectTransform)rule.transform;
        rRect.anchorMin = new Vector2(0.08f, 0.27f);
        rRect.anchorMax = new Vector2(0.92f, 0.275f);
        rRect.offsetMin = Vector2.zero;
        rRect.offsetMax = Vector2.zero;
        rule.AddComponent<Image>().color = Gold;

        // Course subtitle
        footerText = CreateTMP("CourseFooter", card.transform, "", bodyFont, 16f, Ink, TextAlignmentOptions.Center);
        var fRect = footerText.rectTransform;
        fRect.anchorMin = new Vector2(0.06f, 0.18f);
        fRect.anchorMax = new Vector2(0.94f, 0.26f);
        fRect.offsetMin = Vector2.zero;
        fRect.offsetMax = Vector2.zero;

        // Back button
        backBtn = InstantiateMenuButton(buttonPrefab, card.transform, "BackButton", "BACK");
        var backRect = (RectTransform)backBtn.transform;
        backRect.anchorMin = new Vector2(0.5f, 0f);
        backRect.anchorMax = new Vector2(0.5f, 0f);
        backRect.pivot = new Vector2(0.5f, 0f);
        backRect.anchoredPosition = new Vector2(0f, 22f);
        backRect.sizeDelta = new Vector2(220f, 52f);

        overlay.SetActive(false);
    }

    private static GameObject CreateOrUpdateButtonPrefab(TMP_FontAsset bodyFont, Sprite paperSprite)
    {
        var root = new GameObject("TitleMenuButton", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
        var rect = (RectTransform)root.transform;
        rect.sizeDelta = new Vector2(290f, 58f);

        var le = root.GetComponent<LayoutElement>();
        le.preferredHeight = 58f;
        le.minHeight = 52f;

        var bg = root.GetComponent<Image>();
        bg.sprite = paperSprite;
        bg.type = paperSprite != null ? Image.Type.Tiled : Image.Type.Simple;
        bg.color = Paper;

        var btn = root.GetComponent<Button>();
        btn.transition = Selectable.Transition.None;

        AddOutline(root, Ink, new Vector2(2.5f, -2.5f));
        AddShadow(root, ShadowTint, new Vector2(4f, -5f));

        var marker = CreateUIObject("AccentMarker", root.transform);
        var mRect = (RectTransform)marker.transform;
        mRect.anchorMin = new Vector2(0f, 0.14f);
        mRect.anchorMax = new Vector2(0f, 0.86f);
        mRect.pivot = new Vector2(0f, 0.5f);
        mRect.anchoredPosition = new Vector2(10f, 0f);
        mRect.sizeDelta = new Vector2(7f, 0f);
        var mImg = marker.AddComponent<Image>();
        mImg.color = SealRed;
        mImg.raycastTarget = false;
        marker.SetActive(false);

        var label = CreateTMP("Label", root.transform, "BUTTON", bodyFont, 26f, Ink, TextAlignmentOptions.Center);
        StretchFull(label.gameObject);
        label.fontStyle = FontStyles.Bold;
        label.characterSpacing = 2.5f;

        var visual = root.AddComponent<TitleMenuButtonVisual>();
        var vso = new SerializedObject(visual);
        vso.FindProperty("background").objectReferenceValue = bg;
        vso.FindProperty("label").objectReferenceValue = label;
        vso.FindProperty("accentMarker").objectReferenceValue = marker;
        vso.ApplyModifiedPropertiesWithoutUndo();

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, ButtonPrefabPath);
        Object.DestroyImmediate(root);
        return saved;
    }

    private static GameObject CreateOrUpdateSettingsPrefab(
        TMP_FontAsset titleFont,
        TMP_FontAsset bodyFont,
        Sprite paperSprite,
        GameObject buttonPrefab)
    {
        var overlay = new GameObject("SettingsPanel", typeof(RectTransform), typeof(Image));
        StretchFull(overlay);
        overlay.GetComponent<Image>().color = new Color32(12, 16, 26, 175);

        var card = CreateUIObject("Card", overlay.transform);
        var cardRect = (RectTransform)card.transform;
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.pivot = new Vector2(0.5f, 0.5f);
        cardRect.sizeDelta = new Vector2(620f, 490f);

        var cardImg = card.AddComponent<Image>();
        cardImg.sprite = paperSprite;
        cardImg.type = paperSprite != null ? Image.Type.Tiled : Image.Type.Simple;
        cardImg.color = PaperSolid;
        AddOutline(card, Ink, new Vector2(3f, -3f));
        AddShadow(card, ShadowTint, new Vector2(6f, -8f));

        // Header bar
        var headerBar = CreateUIObject("HeaderBar", card.transform);
        var hbRect = (RectTransform)headerBar.transform;
        hbRect.anchorMin = new Vector2(0f, 1f);
        hbRect.anchorMax = new Vector2(1f, 1f);
        hbRect.pivot = new Vector2(0.5f, 1f);
        hbRect.sizeDelta = new Vector2(0f, 64f);
        headerBar.AddComponent<Image>().color = Ink;

        var headerLabel = CreateTMP("Heading", headerBar.transform, "SETTINGS", titleFont, 42f, PaperSolid, TextAlignmentOptions.Center);
        StretchFull(headerLabel.gameObject);
        headerLabel.characterSpacing = 3f;

        // Row 1: Master Volume
        var volLabel = CreateTMP("VolumeLabel", card.transform, "MASTER VOLUME", bodyFont, 20f, Ink, TextAlignmentOptions.Left);
        SetAnchoredRect(volLabel.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(38f, -104f), new Vector2(215f, 34f));

        Slider volumeSlider = BuildSlider(card.transform, new Vector2(256f, -104f), new Vector2(226f, 28f));

        var volValue = CreateTMP("VolumeValue", card.transform, "100%", bodyFont, 20f, SealRed, TextAlignmentOptions.Right);
        SetAnchoredRect(volValue.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-38f, -104f), new Vector2(85f, 34f));

        // Row 2: Resolution (< 1920 x 1080 >)
        var resLabel = CreateTMP("ResolutionLabel", card.transform, "RESOLUTION", bodyFont, 20f, Ink, TextAlignmentOptions.Left);
        SetAnchoredRect(resLabel.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(38f, -164f), new Vector2(215f, 34f));

        Button prevResBtn = BuildSmallStepButton(card.transform, "PrevResolutionButton", "<", bodyFont, new Vector2(256f, -164f));

        var resBox = CreateUIObject("ResolutionBox", card.transform);
        SetAnchoredRect((RectTransform)resBox.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(302f, -164f), new Vector2(224f, 36f));
        resBox.AddComponent<Image>().color = PaperCard;
        AddOutline(resBox, Ink, new Vector2(1.5f, -1.5f));
        var resValue = CreateTMP("ResolutionValue", resBox.transform, "1920 x 1080", bodyFont, 19f, Ink, TextAlignmentOptions.Center);
        StretchFull(resValue.gameObject);
        resValue.fontStyle = FontStyles.Bold;

        Button nextResBtn = BuildSmallStepButton(card.transform, "NextResolutionButton", ">", bodyFont, new Vector2(534f, -164f));

        // Row 3: Fullscreen
        var fsLabel = CreateTMP("FullscreenLabel", card.transform, "FULLSCREEN", bodyFont, 20f, Ink, TextAlignmentOptions.Left);
        SetAnchoredRect(fsLabel.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(38f, -224f), new Vector2(215f, 34f));

        Toggle fsToggle = BuildToggle(card.transform, new Vector2(256f, -224f));

        // Divider
        var midRule = CreateUIObject("ControlsDivider", card.transform);
        var mrRect = (RectTransform)midRule.transform;
        mrRect.anchorMin = new Vector2(0.06f, 1f);
        mrRect.anchorMax = new Vector2(0.94f, 1f);
        mrRect.pivot = new Vector2(0.5f, 1f);
        mrRect.anchoredPosition = new Vector2(0f, -268f);
        mrRect.sizeDelta = new Vector2(0f, 2f);
        midRule.AddComponent<Image>().color = Gold;

        // Controls quick reference
        var ctrlHeading = CreateTMP("ControlsHeading", card.transform, "CONTROLS", bodyFont, 19f, SealRed, TextAlignmentOptions.Center);
        SetAnchoredRect(ctrlHeading.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -292f), new Vector2(540f, 26f));
        ctrlHeading.fontStyle = FontStyles.Bold;

        var ctrlBody = CreateTMP(
            "ControlsText",
            card.transform,
            "WASD / Arrows  Move   •   E  Interact   •   Enter  Predict\nC  Skateboard   •   Space  Bike\nTab  Notebook   •   M  Map   •   Esc  Pause",
            bodyFont,
            16.5f,
            Ink,
            TextAlignmentOptions.Center);
        SetAnchoredRect(ctrlBody.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -342f), new Vector2(560f, 62f));
        ctrlBody.lineSpacing = 8f;

        // Apply & Back buttons side-by-side at bottom
        Button applyBtn = InstantiateMenuButton(buttonPrefab, card.transform, "ApplyButton", "APPLY");
        var applyRect = (RectTransform)applyBtn.transform;
        applyRect.anchorMin = new Vector2(0.5f, 0f);
        applyRect.anchorMax = new Vector2(0.5f, 0f);
        applyRect.pivot = new Vector2(0.5f, 0f);
        applyRect.anchoredPosition = new Vector2(-122f, 24f);
        applyRect.sizeDelta = new Vector2(215f, 52f);
        applyBtn.interactable = false;
        var applyCg = applyBtn.gameObject.AddComponent<CanvasGroup>();
        applyCg.alpha = 0.45f;

        Button backBtn = InstantiateMenuButton(buttonPrefab, card.transform, "BackButton", "BACK");
        var backRect = (RectTransform)backBtn.transform;
        backRect.anchorMin = new Vector2(0.5f, 0f);
        backRect.anchorMax = new Vector2(0.5f, 0f);
        backRect.pivot = new Vector2(0.5f, 0f);
        backRect.anchoredPosition = new Vector2(122f, 24f);
        backRect.sizeDelta = new Vector2(215f, 52f);

        var settingsCtrl = overlay.AddComponent<SettingsPanelController>();
        var sso = new SerializedObject(settingsCtrl);
        sso.FindProperty("masterVolumeSlider").objectReferenceValue = volumeSlider;
        sso.FindProperty("volumeValueText").objectReferenceValue = volValue;
        sso.FindProperty("fullscreenToggle").objectReferenceValue = fsToggle;
        sso.FindProperty("prevResolutionButton").objectReferenceValue = prevResBtn;
        sso.FindProperty("nextResolutionButton").objectReferenceValue = nextResBtn;
        sso.FindProperty("resolutionValueText").objectReferenceValue = resValue;
        sso.FindProperty("applyButton").objectReferenceValue = applyBtn;
        sso.FindProperty("backButton").objectReferenceValue = backBtn;
        sso.ApplyModifiedPropertiesWithoutUndo();

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(overlay, SettingsPrefabPath);
        Object.DestroyImmediate(overlay);
        return saved;
    }

    private static GameObject CreateOrUpdatePauseMenuPrefab(
        TMP_FontAsset titleFont,
        TMP_FontAsset bodyFont,
        Sprite paperSprite,
        GameObject buttonPrefab,
        GameObject settingsPrefab)
    {
        var canvasObj = new GameObject("PauseMenuCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 40;
        ConfigureScaler(canvasObj.GetComponent<CanvasScaler>());

        var audioSource = canvasObj.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        var pauseOverlay = CreateUIObject("PauseOverlay", canvasObj.transform);
        StretchFull(pauseOverlay);
        pauseOverlay.AddComponent<Image>().color = new Color32(12, 16, 26, 170);

        // Main Pause Card
        var card = CreateUIObject("MenuCard", pauseOverlay.transform);
        var cardRect = (RectTransform)card.transform;
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.pivot = new Vector2(0.5f, 0.5f);
        cardRect.sizeDelta = new Vector2(400f, 355f);

        var cardImg = card.AddComponent<Image>();
        cardImg.sprite = paperSprite;
        cardImg.type = paperSprite != null ? Image.Type.Tiled : Image.Type.Simple;
        cardImg.color = PaperSolid;
        AddOutline(card, Ink, new Vector2(3f, -3f));
        AddShadow(card, ShadowTint, new Vector2(6f, -8f));

        // Header Bar
        var headerBar = CreateUIObject("HeaderBar", card.transform);
        var hbRect = (RectTransform)headerBar.transform;
        hbRect.anchorMin = new Vector2(0f, 1f);
        hbRect.anchorMax = new Vector2(1f, 1f);
        hbRect.pivot = new Vector2(0.5f, 1f);
        hbRect.sizeDelta = new Vector2(0f, 64f);
        headerBar.AddComponent<Image>().color = Ink;

        var headerLabel = CreateTMP("Heading", headerBar.transform, "PAUSED", titleFont, 44f, PaperSolid, TextAlignmentOptions.Center);
        StretchFull(headerLabel.gameObject);
        headerLabel.characterSpacing = 4f;

        // Button Stack
        var buttonStack = CreateUIObject("ButtonStack", card.transform);
        var stackRect = (RectTransform)buttonStack.transform;
        stackRect.anchorMin = new Vector2(0.5f, 0.5f);
        stackRect.anchorMax = new Vector2(0.5f, 0.5f);
        stackRect.pivot = new Vector2(0.5f, 0.5f);
        stackRect.anchoredPosition = new Vector2(0f, -26f);
        stackRect.sizeDelta = new Vector2(300f, 220f);
        AddVerticalMenuLayout(buttonStack, 16f);

        Button resumeBtn = InstantiateMenuButton(buttonPrefab, buttonStack.transform, "ResumeButton", "RESUME");
        Button settingsBtn = InstantiateMenuButton(buttonPrefab, buttonStack.transform, "SettingsButton", "SETTINGS");
        Button mainMenuBtn = InstantiateMenuButton(buttonPrefab, buttonStack.transform, "MainMenuButton", "MAIN MENU");

        // Shared Settings Panel inside PauseOverlay
        var settingsInstance = (GameObject)PrefabUtility.InstantiatePrefab(settingsPrefab, pauseOverlay.transform);
        settingsInstance.name = "SettingsPanel";
        settingsInstance.SetActive(false);
        var settingsCtrl = settingsInstance.GetComponent<SettingsPanelController>();

        pauseOverlay.SetActive(false);

        var controller = canvasObj.AddComponent<PauseMenuController>();
        AudioClip click = AssetDatabase.LoadAssetAtPath<AudioClip>(ClickSfxPath);
        var pso = new SerializedObject(controller);
        pso.FindProperty("mainMenuSceneName").stringValue = "TitleScreen";
        pso.FindProperty("pauseOverlay").objectReferenceValue = pauseOverlay;
        pso.FindProperty("menuCard").objectReferenceValue = card;
        pso.FindProperty("resumeButton").objectReferenceValue = resumeBtn;
        pso.FindProperty("settingsButton").objectReferenceValue = settingsBtn;
        pso.FindProperty("mainMenuButton").objectReferenceValue = mainMenuBtn;
        pso.FindProperty("settingsPanel").objectReferenceValue = settingsCtrl;
        pso.FindProperty("hoverSfx").objectReferenceValue = click;
        pso.FindProperty("clickSfx").objectReferenceValue = click;
        pso.ApplyModifiedPropertiesWithoutUndo();

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(canvasObj, PauseMenuPrefabPath);
        Object.DestroyImmediate(canvasObj);
        return saved;
    }

    private static Button InstantiateMenuButton(GameObject prefab, Transform parent, string objName, string text)
    {
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        instance.name = objName;
        var label = instance.GetComponentInChildren<TMP_Text>(true);
        if (label != null) label.text = text;
        return instance.GetComponent<Button>();
    }

    private static Button BuildSmallStepButton(Transform parent, string name, string symbol, TMP_FontAsset font, Vector2 anchoredPos)
    {
        var go = CreateUIObject(name, parent);
        SetAnchoredRect((RectTransform)go.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), anchoredPos, new Vector2(38f, 36f));

        var img = go.AddComponent<Image>();
        img.color = Ink;
        AddOutline(go, Gold, new Vector2(1.5f, -1.5f));

        var btn = go.AddComponent<Button>();
        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color32(235, 225, 200, 255);
        colors.pressedColor = new Color32(190, 175, 140, 255);
        btn.colors = colors;

        var txt = CreateTMP("Symbol", go.transform, symbol, font, 22f, PaperSolid, TextAlignmentOptions.Center);
        StretchFull(txt.gameObject);
        txt.fontStyle = FontStyles.Bold;
        return btn;
    }

    private static Slider BuildSlider(Transform parent, Vector2 anchoredPos, Vector2 size)
    {
        var root = CreateUIObject("MasterVolumeSlider", parent);
        var rect = (RectTransform)root.transform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 0.5f);
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = size;

        var bg = CreateUIObject("Background", root.transform);
        var bgRect = (RectTransform)bg.transform;
        bgRect.anchorMin = new Vector2(0f, 0.3f);
        bgRect.anchorMax = new Vector2(1f, 0.7f);
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;
        bg.AddComponent<Image>().color = new Color32(198, 184, 152, 255);
        AddOutline(bg, Ink, new Vector2(1.5f, -1.5f));

        var fillArea = CreateUIObject("Fill Area", root.transform);
        var faRect = (RectTransform)fillArea.transform;
        faRect.anchorMin = new Vector2(0f, 0.3f);
        faRect.anchorMax = new Vector2(1f, 0.7f);
        faRect.offsetMin = Vector2.zero;
        faRect.offsetMax = Vector2.zero;

        var fill = CreateUIObject("Fill", fillArea.transform);
        var fRect = (RectTransform)fill.transform;
        fRect.anchorMin = Vector2.zero;
        fRect.anchorMax = Vector2.one;
        fRect.offsetMin = Vector2.zero;
        fRect.offsetMax = Vector2.zero;
        fill.AddComponent<Image>().color = Gold;

        var handleArea = CreateUIObject("Handle Slide Area", root.transform);
        StretchFull(handleArea);

        var handle = CreateUIObject("Handle", handleArea.transform);
        var hRect = (RectTransform)handle.transform;
        hRect.sizeDelta = new Vector2(20f, 26f);
        var hImg = handle.AddComponent<Image>();
        hImg.color = Ink;
        AddOutline(handle, Gold, new Vector2(1.5f, -1.5f));

        var slider = root.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;
        slider.fillRect = fRect;
        slider.handleRect = hRect;
        slider.targetGraphic = hImg;
        return slider;
    }

    private static Toggle BuildToggle(Transform parent, Vector2 anchoredPos)
    {
        var root = CreateUIObject("FullscreenToggle", parent);
        var rect = (RectTransform)root.transform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 0.5f);
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = new Vector2(30f, 30f);

        var bgImg = root.AddComponent<Image>();
        bgImg.color = new Color32(232, 218, 185, 255);
        AddOutline(root, Ink, new Vector2(2f, -2f));

        var check = CreateUIObject("Checkmark", root.transform);
        var cRect = (RectTransform)check.transform;
        cRect.anchorMin = new Vector2(0.18f, 0.18f);
        cRect.anchorMax = new Vector2(0.82f, 0.82f);
        cRect.offsetMin = Vector2.zero;
        cRect.offsetMax = Vector2.zero;
        var cImg = check.AddComponent<Image>();
        cImg.color = SealRed;

        var toggle = root.AddComponent<Toggle>();
        toggle.targetGraphic = bgImg;
        toggle.graphic = cImg;
        toggle.isOn = true;
        return toggle;
    }

    private static void ConfigureScaler(CanvasScaler scaler)
    {
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
    }

    private static void AddVerticalMenuLayout(GameObject panel, float spacing)
    {
        var vlg = panel.AddComponent<VerticalLayoutGroup>();
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.spacing = spacing;
        vlg.padding = new RectOffset(8, 8, 8, 8);
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        var csf = panel.AddComponent<ContentSizeFitter>();
        csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
    }

    private static void UpdateBuildSettings()
    {
        var scenes = new List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        if (File.Exists(MainScenePath))
            scenes.Add(new EditorBuildSettingsScene(MainScenePath, true));

        foreach (var existing in EditorBuildSettings.scenes)
        {
            if (existing.path == ScenePath || existing.path == MainScenePath)
                continue;
            if (File.Exists(existing.path))
                scenes.Add(existing);
        }

        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static GameObject CreateUIObject(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static TMP_Text CreateTMP(
        string name,
        Transform parent,
        string text,
        TMP_FontAsset font,
        float fontSize,
        Color color,
        TextAlignmentOptions alignment)
    {
        var go = CreateUIObject(name, parent);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        if (font != null) tmp.font = font;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = alignment;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static void StretchFull(GameObject go)
    {
        var rect = (RectTransform)go.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void SetAnchoredRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(anchorMin.x, 0.5f);
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;
    }

    private static void AddOutline(GameObject go, Color color, Vector2 distance)
    {
        var outline = go.AddComponent<Outline>();
        outline.effectColor = color;
        outline.effectDistance = distance;
    }

    private static void AddShadow(GameObject go, Color color, Vector2 distance)
    {
        var shadow = go.AddComponent<Shadow>();
        shadow.effectColor = color;
        shadow.effectDistance = distance;
    }

    private static void EnsureFolder(string assetPath)
    {
        string[] parts = assetPath.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = $"{current}/{parts[i]}";
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }
}
