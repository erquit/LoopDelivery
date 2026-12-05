using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public static class DialogueSceneSetup
{
    private const string DialogueCanvasPath = "Assets/_Game/Prefabs/Dialogue/DialogueCanvas.prefab";
    private const string MinimapCanvasPath = "Assets/_Game/Prefabs/Minimap/MinimapCanvas.prefab";
    private const string MainMapPath = "Assets/_Game/Data/Minimap/MainMap.asset";
    private const string BossDispatchPath = "Assets/_Game/Data/Dialogue/District01/Beppe/Delivery/BossDispatch.asset";
    private const string BossPendingPath = "Assets/_Game/Data/Dialogue/District01/Beppe/Delivery/BossPending.asset";
    private const string BossCompletePath = "Assets/_Game/Data/Dialogue/District01/Beppe/Delivery/BossComplete.asset";
    private const string DeliveryAcceptedPath = "Assets/_Game/Data/Dialogue/Shared/Delivery/DeliveryAccepted.asset";
    private const string WrongAddressPath = "Assets/_Game/Data/Dialogue/Shared/Delivery/WrongAddress.asset";
    private const string ClueDemoPath = "Assets/_Game/Data/Dialogue/District01/CanalWorker/Clues/ClueDemo.asset";

    [MenuItem("Tools/Loop Delivery/Useful Scripts/Setup Dialogue & Minimap in Current Scene")]
    public static void SetupInCurrentScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid())
        {
            Debug.LogError("Scene setup: no active scene open.");
            return;
        }

        GameObject[] roots = scene.GetRootGameObjects();

        DialogueController controller = roots
            .SelectMany(r => r.GetComponentsInChildren<DialogueController>(true))
            .FirstOrDefault();

        if (controller == null)
        {
            var dialoguePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(DialogueCanvasPath);
            if (dialoguePrefab == null)
            {
                Debug.LogError($"Scene setup: prefab not found at {DialogueCanvasPath}.");
                return;
            }
            var canvasInstance = (GameObject)PrefabUtility.InstantiatePrefab(dialoguePrefab, scene);
            Undo.RegisterCreatedObjectUndo(canvasInstance, "Add DialogueCanvas");
            controller = canvasInstance.GetComponent<DialogueController>();
            roots = scene.GetRootGameObjects();
        }

        MinimapController minimap = roots
            .SelectMany(r => r.GetComponentsInChildren<MinimapController>(true))
            .FirstOrDefault();

        if (minimap == null)
        {
            var minimapPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(MinimapCanvasPath);
            if (minimapPrefab != null)
            {
                var minimapInstance = (GameObject)PrefabUtility.InstantiatePrefab(minimapPrefab, scene);
                Undo.RegisterCreatedObjectUndo(minimapInstance, "Add MinimapCanvas");
                minimap = minimapInstance.GetComponent<MinimapController>();
                roots = scene.GetRootGameObjects();
            }
        }

        PlayerController player = roots
            .SelectMany(r => r.GetComponentsInChildren<PlayerController>(true))
            .FirstOrDefault();
        TabMenu tabMenu = roots
            .SelectMany(r => r.GetComponentsInChildren<TabMenu>(true))
            .FirstOrDefault();

        PauseInput pauseInput = roots
            .SelectMany(r => r.GetComponentsInChildren<PauseInput>(true))
            .FirstOrDefault();
        if (pauseInput == null)
            pauseInput = Undo.AddComponent<PauseInput>(controller.gameObject);

        var pauseSo = new SerializedObject(pauseInput);
        pauseSo.FindProperty("dialogue").objectReferenceValue = controller;
        if (player != null)
            pauseSo.FindProperty("gameplayInput").objectReferenceValue = player.GetComponent<PlayerInput>();
        if (tabMenu != null)
            pauseSo.FindProperty("notebookInput").objectReferenceValue = tabMenu.GetComponent<PlayerInput>();
        if (minimap != null)
            pauseSo.FindProperty("minimap").objectReferenceValue = minimap;
        pauseSo.ApplyModifiedProperties();
        EditorUtility.SetDirty(pauseInput);

        if (minimap != null)
        {
            var mainMap = AssetDatabase.LoadAssetAtPath<MinimapDataSO>(MainMapPath);
            MinimapLandmark[] landmarks = roots
                .SelectMany(r => r.GetComponentsInChildren<MinimapLandmark>(true))
                .ToArray();

            var mapSo = new SerializedObject(minimap);
            if (mainMap != null)
                mapSo.FindProperty("data").objectReferenceValue = mainMap;
            if (player != null)
                mapSo.FindProperty("player").objectReferenceValue = player.transform;

            SerializedProperty landmarksProp = mapSo.FindProperty("landmarks");
            landmarksProp.arraySize = landmarks.Length;
            for (int i = 0; i < landmarks.Length; i++)
                landmarksProp.GetArrayElementAtIndex(i).objectReferenceValue = landmarks[i];

            mapSo.ApplyModifiedProperties();
            EditorUtility.SetDirty(minimap);
        }

        var bossDispatch = AssetDatabase.LoadAssetAtPath<DialogueDataSO>(BossDispatchPath);
        var bossPending = AssetDatabase.LoadAssetAtPath<DialogueDataSO>(BossPendingPath);
        var bossComplete = AssetDatabase.LoadAssetAtPath<DialogueDataSO>(BossCompletePath);
        var deliveryAccepted = AssetDatabase.LoadAssetAtPath<DialogueDataSO>(DeliveryAcceptedPath);
        var wrongAddress = AssetDatabase.LoadAssetAtPath<DialogueDataSO>(WrongAddressPath);
        var clueDemo = AssetDatabase.LoadAssetAtPath<DialogueDataSO>(ClueDemoPath);

        int bossCount = 0;
        foreach (BossNPC boss in roots.SelectMany(r => r.GetComponentsInChildren<BossNPC>(true)))
        {
            DeliveryDialogue dd = boss.GetComponent<DeliveryDialogue>();
            if (dd == null)
                dd = Undo.AddComponent<DeliveryDialogue>(boss.gameObject);

            var so = new SerializedObject(dd);
            so.FindProperty("controller").objectReferenceValue = controller;
            so.FindProperty("parcelsGiven").objectReferenceValue = bossDispatch;
            so.FindProperty("deliveriesPending").objectReferenceValue = bossPending;
            so.FindProperty("shiftCompleted").objectReferenceValue = bossComplete;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(dd);
            bossCount++;
        }

        int doorCount = 0;
        foreach (BuildingDoor door in roots.SelectMany(r => r.GetComponentsInChildren<BuildingDoor>(true)))
        {
            DeliveryDialogue dd = door.GetComponent<DeliveryDialogue>();
            if (dd == null)
                dd = Undo.AddComponent<DeliveryDialogue>(door.gameObject);

            var so = new SerializedObject(dd);
            so.FindProperty("controller").objectReferenceValue = controller;
            so.FindProperty("deliveryAccepted").objectReferenceValue = deliveryAccepted;
            so.FindProperty("wrongAddress").objectReferenceValue = wrongAddress;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(dd);
            doorCount++;
        }

        int clueCount = 0;
        foreach (ClueGiverInteractible clueGiver in roots.SelectMany(r => r.GetComponentsInChildren<ClueGiverInteractible>(true)))
        {
            if (clueGiver.GetComponent<BossNPC>() != null)
                continue;

            MinimapLandmark clueLandmark = clueGiver.GetComponent<MinimapLandmark>();
            if (clueLandmark != null && clueLandmark.displayName == "Depot - Boss")
            {
                Undo.RecordObject(clueLandmark, "Rename Clue Landmark");
                clueLandmark.displayName = clueGiver.gameObject.name;
                EditorUtility.SetDirty(clueLandmark);
            }

            DialogueInteractable di = clueGiver.GetComponent<DialogueInteractable>();
            if (di == null)
                di = Undo.AddComponent<DialogueInteractable>(clueGiver.gameObject);

            var so = new SerializedObject(di);
            so.FindProperty("controller").objectReferenceValue = controller;
            if (so.FindProperty("dialogue").objectReferenceValue == null)
                so.FindProperty("dialogue").objectReferenceValue = clueDemo;

            MinimapLandmark bakeryLandmark = minimap != null
                ? minimap.Landmarks.FirstOrDefault(l => l != null &&
                    (l.gameObject.name.Contains("Backery") || l.gameObject.name.Contains("Bakery")))
                : null;
            if (bakeryLandmark != null)
            {
                so.FindProperty("optionalPinLandmark").objectReferenceValue = bakeryLandmark;
                if (di.OnOptionalActionEvent.GetPersistentEventCount() == 0)
                    UnityEventTools.AddObjectPersistentListener(di.OnOptionalActionEvent, minimap.PinLandmark, bakeryLandmark);
            }

            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(di);
            clueCount++;
        }

        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log($"Dialogue & Minimap setup complete in '{scene.name}': wired {bossCount} BossNPC, {doorCount} BuildingDoor(s), {clueCount} standalone ClueGiver(s). Save the scene (Ctrl+S).");
    }
}
