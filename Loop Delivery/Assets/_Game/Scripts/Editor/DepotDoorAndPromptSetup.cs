using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static class DepotDoorAndPromptSetup
{
    private const string District1PrefabPath = "Assets/_Game/Prefabs/World/District1.prefab";
    private const string PlayerPrefabPath = "Assets/_Game/Prefabs/Player.prefab";
    private const string KeySpritePath = "Assets/_Game/Sprites/UI/KeyPrompt_E.png";
    private const string NpcSpritePath = "Assets/_Game/Sprites/NPCs/NpcPlaceholder.png";
    private const string MysteryPortraitPath = "Assets/_Game/Sprites/UI/Portrait_MysteryQuestion.png";
    private const string CourierPortraitPath = "Assets/_Game/Scripts/UI/DefaultCourierPortrait.png";
    private const string MysterySpeakerPath = "Assets/_Game/Data/Dialogue/Speakers/MysteryStranger.asset";
    private const string CourierSpeakerPath = "Assets/_Game/Data/Dialogue/Speakers/Courier.asset";
    private const string MysteryDialoguePath = "Assets/_Game/Data/Dialogue/District01/MysteryStranger/MidnightTease.asset";
    private const string BlackoutDialoguePath = "Assets/_Game/Data/Dialogue/District01/Courier/MidnightFogBlackout.asset";
    private const string WakeUpDialoguePath = "Assets/_Game/Data/Dialogue/District01/Courier/LoopWakeUp.asset";
    private const string FirstDayIntroPath = "Assets/_Game/Data/Dialogue/District01/Courier/FirstDayIntro.asset";

    private static readonly Vector3 DepotDoorPosition = new Vector3(-2.5f, -20.0f, 0f);
    private static readonly Vector2 DepotDoorColliderSize = new Vector2(4.8f, 5.2f);
    private static readonly Vector3 NightStrangerPosition = new Vector3(-0.3f, -22.8f, 0f);
    private static readonly Color NightStrangerTint = new Color32(156, 92, 232, 255);

    [MenuItem("Tools/Loop Delivery/Useful Scripts/Setup Depot Door & Interact Prompts")]
    public static void SetupInCurrentScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid())
        {
            Debug.LogError("DepotDoorAndPromptSetup: No active scene open.");
            return;
        }

        SealDepotDoorwayInPrefab();
        SealDepotDoorwayInScene(scene);
        SetupDepotDoorObject(scene);
        SetupPlayerInteractPrompt();

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("DepotDoor & InteractPromptDisplay setup complete. Save the scene (Ctrl+S) and press Play.");
    }

    [MenuItem("Tools/Loop Delivery/Useful Scripts/Setup Forced Night Prototype Event")]
    public static void SetupForcedNightPrototypeEvent()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid())
        {
            Debug.LogError("DepotDoorAndPromptSetup: No active scene open.");
            return;
        }
        if (scene.name == "TitleScreen")
        {
            Debug.LogWarning("DepotDoorAndPromptSetup: Open Main.unity (not TitleScreen) before running Setup Forced Night Prototype Event.");
            return;
        }

        DialogueSpeakerSO speaker = CreateOrUpdateMysterySpeaker();
        DialogueDataSO dialogue = CreateOrGetMysteryDialogue(speaker);
        DialogueSpeakerSO courierSpeaker = CreateOrUpdateCourierSpeaker();
        DialogueDataSO firstDayIntro = CreateOrGetFirstDayIntroDialogue(courierSpeaker);
        DialogueDataSO blackoutDialogue = CreateOrGetBlackoutDialogue(courierSpeaker);
        DialogueDataSO wakeUpDialogue = CreateOrGetWakeUpDialogue(courierSpeaker);
        GameObject strangerObj = SetupNightStrangerInScene(scene, dialogue);

        PrototypeForcedNightEvent existing = Object.FindFirstObjectByType<PrototypeForcedNightEvent>(FindObjectsInactive.Include);
        GameObject eventObj = existing != null ? existing.gameObject : new GameObject("ForcedEventForPrototype");
        if (existing == null)
        {
            SceneManager.MoveGameObjectToScene(eventObj, scene);
            existing = eventObj.AddComponent<PrototypeForcedNightEvent>();
        }

        var so = new SerializedObject(existing);
        so.FindProperty("hideDaytimeNpcsAtNight").boolValue = true;
        so.FindProperty("nightStrangerObject").objectReferenceValue = strangerObj;
        so.FindProperty("firstDayIntroMonologue").objectReferenceValue = firstDayIntro;
        so.FindProperty("blackoutMonologue").objectReferenceValue = blackoutDialogue;
        so.FindProperty("wakeUpMonologue").objectReferenceValue = wakeUpDialogue;
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(eventObj);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log($"ForcedEventForPrototype ready with NightStranger, midnight fog, and editable dialogues in Assets/_Game/Data/Dialogue/District01/. Save the scene (Ctrl+S).");
    }

    private static DialogueSpeakerSO CreateOrUpdateCourierSpeaker()
    {
        EnsureFolder("Assets/_Game/Data/Dialogue/Speakers");
        var speaker = AssetDatabase.LoadAssetAtPath<DialogueSpeakerSO>(CourierSpeakerPath);
        if (speaker == null)
        {
            speaker = ScriptableObject.CreateInstance<DialogueSpeakerSO>();
            speaker.displayName = "Courier";
            AssetDatabase.CreateAsset(speaker, CourierSpeakerPath);
        }

        Sprite portrait = AssetDatabase.LoadAssetAtPath<Sprite>(CourierPortraitPath);
        if (portrait != null)
            speaker.portrait = portrait;

        EditorUtility.SetDirty(speaker);
        return speaker;
    }

    private static DialogueDataSO CreateOrGetFirstDayIntroDialogue(DialogueSpeakerSO courier)
    {
        EnsureFolder("Assets/_Game/Data/Dialogue/District01/Courier");
        var data = AssetDatabase.LoadAssetAtPath<DialogueDataSO>(FirstDayIntroPath);
        if (data == null)
        {
            data = ScriptableObject.CreateInstance<DialogueDataSO>();
            data.defaultSpeaker = courier;
            data.hidePortrait = true;
            data.lines = new[]
            {
                new DialogueDataSO.Line
                {
                    speaker = "Courier",
                    text = "Finally... my first day on the job at Oakhaven Express!"
                },
                new DialogueDataSO.Line
                {
                    speaker = "Courier",
                    text = "Alright, take a breath. Just deliver everything on time and don't mess it up."
                },
                new DialogueDataSO.Line
                {
                    speaker = "Courier",
                    text = "Better go talk to the boss over at the counter before he gets mad at me for being late."
                }
            };
            AssetDatabase.CreateAsset(data, FirstDayIntroPath);
            EditorUtility.SetDirty(data);
        }
        else if (data.defaultSpeaker == null && courier != null)
        {
            data.defaultSpeaker = courier;
            EditorUtility.SetDirty(data);
        }
        return data;
    }

    private static DialogueDataSO CreateOrGetBlackoutDialogue(DialogueSpeakerSO courier)
    {
        EnsureFolder("Assets/_Game/Data/Dialogue/District01/Courier");
        var data = AssetDatabase.LoadAssetAtPath<DialogueDataSO>(BlackoutDialoguePath);
        if (data == null)
        {
            data = ScriptableObject.CreateInstance<DialogueDataSO>();
            data.defaultSpeaker = courier;
            data.hidePortrait = true;
            data.lines = new[]
            {
                new DialogueDataSO.Line
                {
                    speaker = "Courier",
                    text = "Wait... what is that?! A black fog—I can't see anything—I can't breathe!"
                },
                new DialogueDataSO.Line
                {
                    speaker = "Courier",
                    text = "..."
                },
                new DialogueDataSO.Line
                {
                    speaker = "Courier",
                    text = "Oh my god... what just happened? Did I... did I just die?"
                },
                new DialogueDataSO.Line
                {
                    speaker = "Courier",
                    text = "Wait... why can I still hear the clock? Why is everything pulling me back—?!"
                }
            };
            AssetDatabase.CreateAsset(data, BlackoutDialoguePath);
            EditorUtility.SetDirty(data);
        }
        else if (data.defaultSpeaker == null && courier != null)
        {
            data.defaultSpeaker = courier;
            EditorUtility.SetDirty(data);
        }
        return data;
    }

    private static DialogueDataSO CreateOrGetWakeUpDialogue(DialogueSpeakerSO courier)
    {
        EnsureFolder("Assets/_Game/Data/Dialogue/District01/Courier");
        var data = AssetDatabase.LoadAssetAtPath<DialogueDataSO>(WakeUpDialoguePath);
        if (data == null)
        {
            data = ScriptableObject.CreateInstance<DialogueDataSO>();
            data.defaultSpeaker = courier;
            data.hidePortrait = true;
            data.lines = new[]
            {
                new DialogueDataSO.Line
                {
                    speaker = "Courier",
                    text = "*gasp* ...07:00?! I'm back inside the depot?! Everything's... back to how the morning started!"
                },
                new DialogueDataSO.Line
                {
                    speaker = "Courier",
                    text = "Hold on—my notebook! All my clues and memories are still here. The whole day just reset... I need to figure out what's causing this."
                }
            };
            AssetDatabase.CreateAsset(data, WakeUpDialoguePath);
            EditorUtility.SetDirty(data);
        }
        else if (data.defaultSpeaker == null && courier != null)
        {
            data.defaultSpeaker = courier;
            EditorUtility.SetDirty(data);
        }
        return data;
    }

    private static DialogueSpeakerSO CreateOrUpdateMysterySpeaker()
    {
        EnsureFolder("Assets/_Game/Data/Dialogue/Speakers");
        var speaker = AssetDatabase.LoadAssetAtPath<DialogueSpeakerSO>(MysterySpeakerPath);
        if (speaker == null)
        {
            speaker = ScriptableObject.CreateInstance<DialogueSpeakerSO>();
            speaker.displayName = "???";
            AssetDatabase.CreateAsset(speaker, MysterySpeakerPath);
        }

        Sprite portrait = AssetDatabase.LoadAssetAtPath<Sprite>(MysteryPortraitPath);
        if (portrait != null)
            speaker.portrait = portrait;

        EditorUtility.SetDirty(speaker);
        return speaker;
    }

    private static DialogueDataSO CreateOrGetMysteryDialogue(DialogueSpeakerSO speaker)
    {
        EnsureFolder("Assets/_Game/Data/Dialogue/District01/MysteryStranger");
        var data = AssetDatabase.LoadAssetAtPath<DialogueDataSO>(MysteryDialoguePath);
        if (data == null)
        {
            data = ScriptableObject.CreateInstance<DialogueDataSO>();
            data.defaultSpeaker = speaker;
            data.lines = new[]
            {
                new DialogueDataSO.Line
                {
                    speaker = "???",
                    text = "Still wandering Oakhaven at 23:00, courier? Funny... everyone else locked their doors hours ago."
                },
                new DialogueDataSO.Line
                {
                    speaker = "???",
                    text = "Feel that chill rolling down from the Hilltop Observatory? When the clock strikes 00:00, a black fog swallows the whole town."
                },
                new DialogueDataSO.Line
                {
                    speaker = "???",
                    text = "Nobody survives it... yet somehow, come 07:00, you'll wake right back up inside that depot."
                },
                new DialogueDataSO.Line
                {
                    speaker = "???",
                    text = "You'll see what awaits you soon enough. I hope you're smart enough to figure out what's really going on... hahahah."
                }
            };
            AssetDatabase.CreateAsset(data, MysteryDialoguePath);
            EditorUtility.SetDirty(data);
        }
        else if (data.defaultSpeaker == null && speaker != null)
        {
            data.defaultSpeaker = speaker;
            EditorUtility.SetDirty(data);
        }
        return data;
    }

    private static GameObject SetupNightStrangerInScene(Scene scene, DialogueDataSO dialogue)
    {
        GameObject stranger = null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == "NightStranger")
            {
                stranger = root;
                break;
            }
        }

        if (stranger == null)
        {
            stranger = new GameObject("NightStranger");
            SceneManager.MoveGameObjectToScene(stranger, scene);
        }

        int interactableLayer = LayerMask.NameToLayer("Interactable");
        stranger.layer = interactableLayer >= 0 ? interactableLayer : 3;
        stranger.transform.position = NightStrangerPosition;
        stranger.transform.rotation = Quaternion.identity;
        stranger.transform.localScale = Vector3.one;

        var sr = stranger.GetComponent<SpriteRenderer>();
        if (sr == null) sr = stranger.AddComponent<SpriteRenderer>();
        Sprite npcSprite = AssetDatabase.LoadAllAssetsAtPath(NpcSpritePath).OfType<Sprite>().FirstOrDefault();
        if (npcSprite != null) sr.sprite = npcSprite;
        sr.color = NightStrangerTint;
        sr.sortingOrder = 0;
        sr.spriteSortPoint = SpriteSortPoint.Pivot;

        var col = stranger.GetComponent<BoxCollider2D>();
        if (col == null) col = stranger.AddComponent<BoxCollider2D>();
        col.isTrigger = false;
        col.offset = new Vector2(0f, 0.68f);
        col.size = new Vector2(1.15f, 1.35f);

        var interactable = stranger.GetComponent<DialogueInteractable>();
        if (interactable == null) interactable = stranger.AddComponent<DialogueInteractable>();

        DialogueController controller = Object.FindFirstObjectByType<DialogueController>(FindObjectsInactive.Include);
        var dso = new SerializedObject(interactable);
        if (controller != null)
            dso.FindProperty("controller").objectReferenceValue = controller;
        dso.FindProperty("dialogue").objectReferenceValue = dialogue;
        dso.ApplyModifiedPropertiesWithoutUndo();

        // Hidden during daytime; activated by PrototypeForcedNightEvent at 23:00.
        stranger.SetActive(false);
        EditorUtility.SetDirty(stranger);
        return stranger;
    }

    private static void SealDepotDoorwayInPrefab()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(District1PrefabPath);
        if (root == null)
        {
            Debug.LogWarning($"DepotDoorAndPromptSetup: Could not load {District1PrefabPath}.");
            return;
        }

        try
        {
            Transform colTransform = root.transform.Find("Collision");
            if (colTransform != null && colTransform.TryGetComponent(out Tilemap collision))
            {
                if (SealDoorwayCells(collision))
                    PrefabUtility.SaveAsPrefabAsset(root, District1PrefabPath);
            }
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static void SealDepotDoorwayInScene(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            Transform district = root.name == "District1" ? root.transform : root.transform.Find("District1");
            if (district == null) continue;
            Transform colTransform = district.Find("Collision");
            if (colTransform != null && colTransform.TryGetComponent(out Tilemap collision))
            {
                if (SealDoorwayCells(collision))
                    EditorUtility.SetDirty(collision);
            }
        }
    }

    private static bool SealDoorwayCells(Tilemap collision)
    {
        TileBase solidTile = collision.GetTile(new Vector3Int(29, 8, 0));
        if (solidTile == null)
            solidTile = collision.GetTile(new Vector3Int(35, 8, 0));

        if (solidTile == null)
        {
            Debug.LogWarning("DepotDoorAndPromptSetup: Could not sample a solid wall tile from District1/Collision.");
            return false;
        }

        bool changed = false;
        for (int y = 7; y <= 10; y++)
        {
            for (int x = 30; x <= 34; x++)
            {
                var cell = new Vector3Int(x, y, 0);
                if (collision.GetTile(cell) != solidTile)
                {
                    collision.SetTile(cell, solidTile);
                    changed = true;
                }
            }
        }

        if (changed)
        {
            collision.RefreshAllTiles();
            if (collision.TryGetComponent(out CompositeCollider2D composite))
                composite.GenerateGeometry();
        }

        return changed;
    }

    private static void SetupDepotDoorObject(Scene scene)
    {
        DepotDoor existing = Object.FindFirstObjectByType<DepotDoor>();
        GameObject doorObj = existing != null ? existing.gameObject : new GameObject("DepotDoor");

        if (existing == null)
            SceneManager.MoveGameObjectToScene(doorObj, scene);

        int interactableLayer = LayerMask.NameToLayer("Interactable");
        doorObj.layer = interactableLayer >= 0 ? interactableLayer : 3;
        doorObj.transform.position = DepotDoorPosition;
        doorObj.transform.rotation = Quaternion.identity;
        doorObj.transform.localScale = Vector3.one;

        BoxCollider2D col = doorObj.GetComponent<BoxCollider2D>();
        if (col == null) col = doorObj.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.offset = Vector2.zero;
        col.size = DepotDoorColliderSize;

        if (doorObj.GetComponent<DepotDoor>() == null)
            doorObj.AddComponent<DepotDoor>();

        EditorUtility.SetDirty(doorObj);
    }

    private static void SetupPlayerInteractPrompt()
    {
        Sprite keySprite = AssetDatabase.LoadAssetAtPath<Sprite>(KeySpritePath);
        if (keySprite == null)
        {
            Debug.LogWarning($"DepotDoorAndPromptSetup: Key sprite not found at {KeySpritePath}. Reimport assets and re-run.");
            return;
        }

        GameObject root = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
        if (root == null)
        {
            Debug.LogWarning($"DepotDoorAndPromptSetup: Could not load {PlayerPrefabPath}.");
            return;
        }

        try
        {
            InteractPromptDisplay prompt = root.GetComponent<InteractPromptDisplay>();
            if (prompt == null)
                prompt = root.AddComponent<InteractPromptDisplay>();

            var so = new SerializedObject(prompt);
            so.FindProperty("promptSprite").objectReferenceValue = keySprite;
            so.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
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
