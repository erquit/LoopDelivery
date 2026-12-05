using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public static class DialogueSceneSetup
{
    private const string DialogueCanvasPath = "Assets/_Sandbox/Giulio/Prefabs/Dialogue/DialogueCanvas.prefab";
    private const string BossDispatchPath = "Assets/_Sandbox/Giulio/Data/Dialogue/District01/Beppe/Delivery/BossDispatch.asset";
    private const string BossPendingPath = "Assets/_Sandbox/Giulio/Data/Dialogue/District01/Beppe/Delivery/BossPending.asset";
    private const string BossCompletePath = "Assets/_Sandbox/Giulio/Data/Dialogue/District01/Beppe/Delivery/BossComplete.asset";
    private const string DeliveryAcceptedPath = "Assets/_Sandbox/Giulio/Data/Dialogue/Shared/Delivery/DeliveryAccepted.asset";
    private const string WrongAddressPath = "Assets/_Sandbox/Giulio/Data/Dialogue/Shared/Delivery/WrongAddress.asset";
    private const string ClueDemoPath = "Assets/_Sandbox/Giulio/Data/Dialogue/District01/CanalWorker/Clues/ClueDemo.asset";

    [MenuItem("Tools/Loop Delivery/Setup Dialogue in Current Scene")]
    public static void SetupInCurrentScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid())
        {
            Debug.LogError("Dialogue setup: no active scene open.");
            return;
        }

        var dialoguePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(DialogueCanvasPath);
        if (dialoguePrefab == null)
        {
            Debug.LogError($"Dialogue setup: prefab not found at {DialogueCanvasPath}.");
            return;
        }

        GameObject[] roots = scene.GetRootGameObjects();
        DialogueController controller = roots
            .SelectMany(r => r.GetComponentsInChildren<DialogueController>(true))
            .FirstOrDefault();

        if (controller == null)
        {
            var canvasInstance = (GameObject)PrefabUtility.InstantiatePrefab(dialoguePrefab, scene);
            Undo.RegisterCreatedObjectUndo(canvasInstance, "Add DialogueCanvas");
            controller = canvasInstance.GetComponent<DialogueController>();
            roots = scene.GetRootGameObjects();
        }

        DemoPauseInput pauseInput = roots
            .SelectMany(r => r.GetComponentsInChildren<DemoPauseInput>(true))
            .FirstOrDefault();
        if (pauseInput == null)
            pauseInput = Undo.AddComponent<DemoPauseInput>(controller.gameObject);

        PlayerController player = roots
            .SelectMany(r => r.GetComponentsInChildren<PlayerController>(true))
            .FirstOrDefault();
        TabMenu tabMenu = roots
            .SelectMany(r => r.GetComponentsInChildren<TabMenu>(true))
            .FirstOrDefault();
        MinimapController minimap = roots
            .SelectMany(r => r.GetComponentsInChildren<MinimapController>(true))
            .FirstOrDefault();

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

            DialogueInteractable di = clueGiver.GetComponent<DialogueInteractable>();
            if (di == null)
                di = Undo.AddComponent<DialogueInteractable>(clueGiver.gameObject);

            var so = new SerializedObject(di);
            so.FindProperty("controller").objectReferenceValue = controller;
            if (so.FindProperty("dialogue").objectReferenceValue == null)
                so.FindProperty("dialogue").objectReferenceValue = clueDemo;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(di);
            clueCount++;
        }

        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log($"Dialogue setup complete in '{scene.name}': DialogueCanvas + DemoPauseInput ready; wired {bossCount} BossNPC, {doorCount} BuildingDoor(s), {clueCount} standalone ClueGiver(s). Save the scene (Ctrl+S).");
    }
}
