using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Unity.Pipeline.Scripting;

// Editor-only checks for the sandbox demo; never compiled into a player build.
// CLI: unity command script eval 'return VerifyDialogueAndMinimap.Assets();'
// Play: unity command script eval 'return await VerifyDialogueAndMinimap.PlayMode();'
public static class VerifyDialogueAndMinimap
{
    private static readonly List<string> checks = new();

    public static object Assets()
    {
        checks.Clear();
        string[] sharedDependencies = AssetDatabase.FindAssets("", new[] { "Assets/_Game" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => !AssetDatabase.IsValidFolder(p))
            .SelectMany(p => AssetDatabase.GetDependencies(p))
            .Where(p => p.StartsWith("Assets/_Sandbox/Giulio/", StringComparison.Ordinal) ||
                p.StartsWith("Assets/_Sandbox/Slop/", StringComparison.Ordinal)).Distinct().ToArray();
        Check(sharedDependencies.Length == 0, "Restored _Game has no Giulio/Slop dependencies: " + string.Join(", ", sharedDependencies));
        Check(!AssetDatabase.GetDependencies("Assets/_Sandbox/Giulio/Scenes/DialogueAndMinimapDemo.unity")
            .Any(p => p.StartsWith("Assets/_Sandbox/Slop/", StringComparison.Ordinal)),
            "Demo scene has no archived prototype dependencies");
        foreach (string folder in new[] { "Assets/_Sandbox/Giulio/Data/Dialogue", "Assets/_Sandbox/Giulio/Data/Minimap",
            "Assets/_Sandbox/Giulio/Prefabs/Dialogue", "Assets/_Sandbox/Giulio/Prefabs/Minimap" })
        {
            foreach (string guid in AssetDatabase.FindAssets("", new[] { folder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Check(!AssetDatabase.GetDependencies(path).Any(p => p.StartsWith("Assets/_Sandbox/Slop/", StringComparison.Ordinal)),
                    path + " has no archived prototype dependencies");
            }
        }
        foreach (DialogueDataSO data in AssetDatabase.FindAssets("t:DialogueDataSO")
            .Select(g => AssetDatabase.LoadAssetAtPath<DialogueDataSO>(AssetDatabase.GUIDToAssetPath(g))))
            Check(data.lines.Length > 0 && data.lines.All(l => !string.IsNullOrWhiteSpace(l.text)), data.name + " has text");

        foreach (string guid in AssetDatabase.FindAssets("t:DialogueSpeakerSO"))
        {
            DialogueSpeakerSO speaker = AssetDatabase.LoadAssetAtPath<DialogueSpeakerSO>(AssetDatabase.GUIDToAssetPath(guid));
            Check(!string.IsNullOrWhiteSpace(speaker.displayName), speaker.name + " has a shared display name");
        }
        Sprite placeholder = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Sandbox/Giulio/Sprites/UI/DefaultCourierPortrait.png");
        Check(placeholder != null && placeholder.rect.width == 32 && placeholder.rect.height == 32,
            "Default pixel portrait exists");
        Check(placeholder.texture.filterMode == FilterMode.Point, "Default portrait is point-filtered");

        MinimapDataSO map = AssetDatabase.LoadAssetAtPath<MinimapDataSO>("Assets/_Sandbox/Giulio/Data/Minimap/MainMap.asset");
        Rect area = new Rect(-100, -50, 200, 100);
        Check(Vector2.Distance(map.Project(map.worldBounds.center, area), area.center) < .001f, "Projection centers the world");
        Vector2 origin = map.worldBounds.center;
        Check(map.Project(origin + Vector2.up, area).y > area.center.y, "Map north is up");
        Check(Mathf.Abs((map.Project(origin + Vector2.right, area) - area.center).magnitude -
            (map.Project(origin + Vector2.up, area) - area.center).magnitude) < .001f, "Map preserves aspect ratio");
        Check(area.Contains(map.Project(new Vector2(10000, 10000), area) - Vector2.one * .001f), "Off-map markers are clamped");
        return new { passed = checks.Count, checks = checks.ToArray() };
    }

    public static async Task<object> PlayMode()
    {
        checks.Clear();
        Check(Application.isPlaying && SceneManager.GetActiveScene().path == "Assets/_Sandbox/Giulio/Scenes/DialogueAndMinimapDemo.unity", "Running sandbox demo in Play mode");
        int frame = Time.frameCount;
        await Wait.Until(() => Time.frameCount > frame + 3, timeoutMs: 5000);
        Check(Time.frameCount > frame + 3, "Player loop advances");

        PlayerController player = UnityEngine.Object.FindFirstObjectByType<PlayerController>();
        ParcelInventory inventory = player.GetComponent<ParcelInventory>();
        ClueInventory clues = player.GetComponent<ClueInventory>();
        DemoBossNPC boss = UnityEngine.Object.FindFirstObjectByType<DemoBossNPC>();
        DialogueController dialogue = UnityEngine.Object.FindFirstObjectByType<DialogueController>();
        MinimapController map = UnityEngine.Object.FindFirstObjectByType<MinimapController>();
        GlobalClockManager clock = GlobalClockManager.Instance;
        Check(inventory.Parcels.Count == 0 && !dialogue.IsOpen && !map.IsExpanded, "Fresh demo starts closed with an empty bag");

        await InteractWith(player, boss.GetComponent<Collider2D>());
        Check(inventory.Parcels.Count == 3 && dialogue.IsOpen && dialogue.LineIndex == 0, "One E gives parcels and opens first dialogue line");
        Check(Field<UnityEngine.UI.Image>(dialogue, "portraitImage").sprite != null, "Demo dialogue shows a face");
        CheckDialogueLayout(dialogue);
        foreach (NotebookEntryDataSO clue in Field<NotebookEntryDataSO[]>(boss.GetComponent<ClueGiverInteractible>(), "clues"))
            Check(clues.IsDiscovered(clue), "Boss also gives its clue in the same interaction");
        Check(Time.timeScale == 0 && !clock.IsClockRunning, "Dialogue pauses movement and clock");
        map.OpenMap();
        Check(!map.IsExpanded, "Map cannot open over dialogue");
        TabMenu notebook = UnityEngine.Object.FindFirstObjectByType<TabMenu>();
        await Press(Key.Tab);
        Check(!notebook.NotebookPanel.activeSelf, "Notebook cannot open over dialogue");
        Check(!player.GetComponent<PlayerInput>().actions.FindAction("Interact").enabled,
            "Sandbox input guard blocks world interaction while paused");
        bool onBike = player.GetComponent<Animator>().GetBool("OnBike");
        await Press(Key.Space);
        Check(player.GetComponent<Animator>().GetBool("OnBike") == onBike, "Sandbox input guard blocks bike toggle while paused");
        int completed = 0;
        GameObject completedActor = null;
        dialogue.OnDialogueCompleted += (data, actor) => { completed++; completedActor = actor; };
        await Press(Key.E);
        Check(dialogue.LineIndex == 1, "Dialogue advances page by page");
        CheckDialogueLayout(dialogue);
        await Press(Key.E);
        Check(!dialogue.IsOpen && completed == 1 && completedActor == player.gameObject && Time.timeScale == 1 && clock.IsClockRunning,
            "Completion fires once and resumes gameplay");

        clock.StopClock(false);
        boss.Interact(player.gameObject);
        Check(Field<DialogueDataSO>(dialogue, "dialogue").name == "BossPending" && inventory.Parcels.Count == 3,
            "Repeat boss interaction selects pending response without duplicate parcels");
        dialogue.Cancel();
        Check(!clock.IsClockRunning && completed == 1, "Cancel preserves an already-stopped clock and does not complete");
        clock.StartClock();

        DemoBuildingDoor[] doors = UnityEngine.Object.FindObjectsByType<DemoBuildingDoor>(FindObjectsSortMode.None);
        DemoBuildingDoor wrong = doors.First(d => !inventory.Parcels.Any(p => p.destination == Field<BuildingDataSO>(d, "building")));
        wrong.Interact(player.gameObject);
        Check(inventory.Parcels.Count == 3 && Field<DialogueDataSO>(dialogue, "dialogue").name == "WrongAddress", "Wrong address shows its own response and keeps parcels");
        dialogue.Continue();
        foreach (DemoBuildingDoor door in doors.Where(d => d != wrong))
        {
            int before = inventory.Parcels.Count;
            door.Interact(player.gameObject);
            Check(inventory.Parcels.Count < before && Field<DialogueDataSO>(dialogue, "dialogue").name == "DeliveryAccepted",
                door.name + " delivers through the existing inventory");
            dialogue.Continue();
        }
        boss.Interact(player.gameObject);
        Check(inventory.AllDelivered && Field<DialogueDataSO>(dialogue, "dialogue").name == "BossComplete", "Boss recognizes completed shift");
        dialogue.Continue();

        DialogueInteractable clueNpc = UnityEngine.Object.FindFirstObjectByType<DialogueInteractable>();
        await InteractWith(player, clueNpc.GetComponent<Collider2D>());
        Check(dialogue.IsOpen, "Standalone dialogue also uses the player interactor");
        CheckDialogueLayout(dialogue);
        foreach (NotebookEntryDataSO clue in Field<NotebookEntryDataSO[]>(clueNpc.GetComponent<ClueGiverInteractible>(), "clues"))
            Check(clues.IsDiscovered(clue), "Standalone speaker also gives its existing clue");
        dialogue.Continue();
        CheckDialogueLayout(dialogue);
        await Press(Key.Enter);
        Check(!dialogue.IsOpen && map.PinnedLandmark != null && map.PinnedLandmark.name == "TheBackery",
            "Optional dialogue UnityEvent pins the Bakery");

        await Press(Key.M);
        Check(map.IsExpanded && Time.timeScale == 0 && !clock.IsClockRunning, "Expanded map pauses gameplay");
        Check(!dialogue.TryStart(Field<DialogueDataSO>(clueNpc, "dialogue"), player.gameObject), "Dialogue cannot open over map");
        map.ClearPin();
        await Press(Key.Enter);
        Check(map.PinnedLandmark != null, "Expanded map pins selected landmark");
        await Press(Key.Enter);
        Check(map.PinnedLandmark == null, "Expanded map unpins selected landmark");
        await Press(Key.M);
        Check(Time.timeScale == 1 && clock.IsClockRunning, "Closing map restores gameplay");
        CheckPortraitFallbacks(dialogue, player.gameObject);

        MinimapLandmark bakery = map.Landmarks.First(l => l.name == "TheBackery");
        player.transform.position = bakery.transform.position;
        map.PinLandmark(bakery);
        Check(map.GetBearing() == "Here", "Pin bearing detects arrival");
        player.transform.position = bakery.transform.position - Vector3.right * 5;
        Check(map.GetBearing() == "East", "Pin bearing follows player position");
        var hidden = new GameObject("Verification-only landmark").AddComponent<MinimapLandmark>();
        NotebookEntryDataSO unknown = ScriptableObject.CreateInstance<NotebookEntryDataSO>();
        hidden.requiredClue = unknown;
        Check(!hidden.IsVisible(clues), "Undiscovered clue hides a landmark");
        clues.Discover(unknown);
        Check(hidden.IsVisible(clues), "Discovering a clue reveals a landmark");
        UnityEngine.Object.Destroy(hidden.gameObject);
        UnityEngine.Object.Destroy(unknown);

        map.OpenMap();
        Canvas.ForceUpdateCanvases();
        foreach (MinimapView view in UnityEngine.Object.FindObjectsByType<MinimapView>(FindObjectsSortMode.None))
        {
            Check(view.rectTransform.rect.width > 0 && view.rectTransform.rect.height > 0, view.name + " has positive layout size");
            Mesh mesh = view.canvasRenderer.GetMesh();
            Check(mesh != null && mesh.vertexCount > 0, view.name + " renders map geometry");
        }
        foreach (TMP_Text text in Field<GameObject>(map, "expandedPanel").GetComponentsInChildren<TMP_Text>())
        {
            text.ForceMeshUpdate();
            Check(!text.isTextOverflowing, text.name + " text fits");
        }
        map.enabled = false;
        Check(Time.timeScale == 1 && clock.IsClockRunning, "Disabling map releases its pause");
        map.enabled = true;
        clueNpc.Interact(player.gameObject);
        dialogue.enabled = false;
        Check(Time.timeScale == 1 && !dialogue.IsOpen, "Disabling dialogue releases its pause");
        dialogue.enabled = true;
        return new { passed = checks.Count, checks = checks.ToArray() };
    }

    private static void CheckDialogueLayout(DialogueController dialogue)
    {
        Canvas.ForceUpdateCanvases();
        foreach (TMP_Text text in Field<GameObject>(dialogue, "panel").GetComponentsInChildren<TMP_Text>())
        {
            text.ForceMeshUpdate();
            Check(!text.isTextOverflowing, "Dialogue " + text.name + " text fits beside portrait");
        }
    }

    private static void CheckPortraitFallbacks(DialogueController controller, GameObject player)
    {
        var first = ScriptableObject.CreateInstance<DialogueSpeakerSO>();
        var second = ScriptableObject.CreateInstance<DialogueSpeakerSO>();
        var conversation = ScriptableObject.CreateInstance<DialogueDataSO>();
        try
        {
            Sprite placeholder = Field<Sprite>(controller, "defaultPortrait");
            first.displayName = "First speaker";
            first.portrait = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Sandbox/Giulio/Sprites/UI/CourierPaper.png");
            second.displayName = "Second speaker";
            conversation.defaultSpeaker = first;
            conversation.lines = new[] {
                new DialogueDataSO.Line { speaker = "Legacy title", text = "Profile portrait." },
                new DialogueDataSO.Line { speakerProfile = second, portraitOverride = first.portrait, text = "Expression override." },
                new DialogueDataSO.Line { speakerProfile = second, text = "No portrait authored yet." },
                new DialogueDataSO.Line { speaker = "Legacy only", text = "No profile." }
            };
            Check(controller.TryStart(conversation, player), "Multi-speaker portrait test starts");
            var image = Field<UnityEngine.UI.Image>(controller, "portraitImage");
            var name = Field<TMP_Text>(controller, "speakerText");
            Check(image.sprite == first.portrait && name.text == "Legacy title", "Shared portrait with explicit speaker title");
            controller.Continue();
            Check(image.sprite == first.portrait && name.text == second.displayName, "Line expression overrides speaker portrait");
            controller.Continue();
            Check(image.sprite == placeholder && name.text == second.displayName, "Missing portrait resets to placeholder, not previous speaker");
            conversation.defaultSpeaker = null;
            controller.Continue();
            Check(image.sprite == placeholder && name.text == "Legacy only", "Old text-only lines still show default face");
        }
        finally
        {
            controller.Cancel();
            UnityEngine.Object.Destroy(conversation);
            UnityEngine.Object.Destroy(first);
            UnityEngine.Object.Destroy(second);
        }
    }

    private static async Task InteractWith(PlayerController player, Collider2D target)
    {
        Vector3 position = target.bounds.center - (Vector3)player.Facing;
        position.z = player.transform.position.z;
        player.transform.position = position;
        player.GetComponent<Rigidbody2D>().position = position;
        Physics2D.SyncTransforms();
        await Press(Key.E);
    }

    private static async Task Press(Key key)
    {
        int frame = Time.frameCount;
        InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(key));
        await Wait.Until(() => Time.frameCount > frame + 1, timeoutMs: 5000);
        frame = Time.frameCount;
        InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
        await Wait.Until(() => Time.frameCount > frame + 1, timeoutMs: 5000);
    }

    private static T Field<T>(object target, string name)
    {
        return (T)target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(target);
    }

    private static void Check(bool success, string message)
    {
        if (!success) throw new InvalidOperationException("Verification failed: " + message);
        checks.Add(message);
    }
}
