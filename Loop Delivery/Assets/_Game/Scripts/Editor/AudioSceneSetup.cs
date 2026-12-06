using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class AudioSceneSetup
{
    private const string AudioRoot = "Assets/_Game/Audio";

    [MenuItem("Tools/Loop Delivery/Useful Scripts/Setup Audio in Current Scene")]
    public static void SetupInCurrentScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid())
        {
            Debug.LogError("Audio setup: no active scene open.");
            return;
        }

        GameObject[] roots = scene.GetRootGameObjects();
        GameAudioManager manager = roots
            .SelectMany(r => r.GetComponentsInChildren<GameAudioManager>(true))
            .FirstOrDefault();

        if (manager == null)
        {
            var go = new GameObject("GameAudioManager");
            SceneManager.MoveGameObjectToScene(go, scene);
            Undo.RegisterCreatedObjectUndo(go, "Add GameAudioManager");
            manager = go.AddComponent<GameAudioManager>();
        }

        var source = manager.GetComponent<AudioSource>();
        if (source != null)
        {
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            EditorUtility.SetDirty(source);
        }

        var so = new SerializedObject(manager);
        AssignClip(so, "parcelsReceivedClip", "handleSmallLeather.ogg");
        AssignClip(so, "deliveryConfirmedClip", "confirmation_003.ogg");
        AssignClip(so, "errorClip", "error_005.ogg");
        AssignClip(so, "clueDiscoveredClip", "maximize_006.ogg");
        AssignClip(so, "bookOpenClip", "bookOpen.ogg");
        AssignClip(so, "uiClickClip", "click_002.ogg");
        AssignClip(so, "dayMusicClip", "DayMusic.wav");
        AssignClip(so, "nightMusicClip", "NightMusic.mp3");
        so.FindProperty("dayMusicVolume").floatValue = 0.2f;
        so.FindProperty("nightMusicVolume").floatValue = 0.2f;
        so.FindProperty("musicCrossfadeSeconds").floatValue = 2.2f;
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(manager);

        AudioListener listener = roots
            .SelectMany(r => r.GetComponentsInChildren<AudioListener>(true))
            .FirstOrDefault();
        if (listener == null)
            Debug.LogWarning("Audio setup: no AudioListener found in the scene (add one to Main Camera so sounds can be heard).");

        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log($"Audio setup complete in '{scene.name}': GameAudioManager wired with SFX + Day/Night music from {AudioRoot}. Save the scene (Ctrl+S).");
    }

    private static void AssignClip(SerializedObject so, string fieldName, string fileName)
    {
        string path = $"{AudioRoot}/{fileName}";
        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        if (clip == null)
        {
            Debug.LogWarning($"Audio setup: clip not found at {path}.");
            return;
        }
        so.FindProperty(fieldName).objectReferenceValue = clip;
    }
}
