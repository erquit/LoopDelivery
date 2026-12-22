using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Oakhaven.EditorTools
{
    /// <summary>
    /// One-time import of the street manifests and furnishing layers. After import the scenes
    /// are authoritative. Use MapBaker to refresh them without replacing hand-placed objects.
    /// </summary>
    public static class TownBuilder
    {
        public const string Data = "Assets/_Game/Data/Oakhaven/";
        public const string Scenes = "Assets/_Game/Scenes/";
        public const string Art = "Assets/_Game/Sprites/Oakhaven/";
        public static readonly string[] Ids =
        {
            "Main", "PostOfficeInterior", "CanalDocks", "GinoHouseInterior", "OldTown",
            "MeridianAtelierInterior", "ClockTowerHill", "ClockTowerWorkshop"
        };
        static readonly string[] Titles = { "Fountain Square", "Post Office", "Canal Docks", "Gino's Canal House",
            "Old Town", "Meridian Atelier", "Clock Tower Hill", "Tower Workshop" };
        static readonly string[] Rooms = { null, "Office", null, "Gino", null, "Atelier", null, "Workshop" };

        public static T Asset<T>(string file) where T : ScriptableObject
        {
            var item = AssetDatabase.LoadAssetAtPath<T>(file);
            if (!item)
            {
                item = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(item, file);
            }
            return item;
        }

        public static void CheckClean()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Exit Play mode before assembling the town.");
            for (int i = 0; i < SceneManager.sceneCount; i++)
                if (SceneManager.GetSceneAt(i).isDirty)
                    throw new InvalidOperationException("Save any open scene edits before assembling streets.");
        }

        public static string Prepare()
        {
            CheckClean();
            if (!AssetDatabase.IsValidFolder("Assets/_Game/Data/Oakhaven"))
                AssetDatabase.CreateFolder("Assets/_Game/Data", "Oakhaven");
            var settings = Asset<TownSettings>(Data + "Route.asset");
            settings.body = ArtLibrary.Body;
            settings.heading = ArtLibrary.Heading;
            settings.courier = ArtLibrary.Sprite("Icons/Courier");
            settings.paper = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Game/Scripts/UI/CourierPaper.png");
            settings.icons = Directory.GetFiles(Art + "Icons", "*.png").OrderBy(p => p)
                .Select(p => ArtLibrary.Sprite("Icons/" + Path.GetFileNameWithoutExtension(p))).ToArray();
            settings.pages = Ids.Select((id,i) => new TownMapPage
            {
                id = id, title = Titles[i],
                map = Asset<MinimapDataSO>(Data + id + "Map.asset")
            }).ToArray();
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssetIfDirty(settings);
            return $"{settings.icons.Length} icons, {settings.pages.Length} map assets, paper = {settings.paper}";
        }

        // Intentionally absent from the Tools menu. Reimport replaces the contents of ONE scene.
        public static string Import(int index)
        {
            CheckClean();
            // Opening an empty scene unloads unused assets, including maps only held on the stack.
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var settings = AssetDatabase.LoadAssetAtPath<TownSettings>(Data + "Route.asset");
            var page = settings.pages[index];
            var zone = new ZoneAssembly(page, Rooms[index]).Create();
            MapBaker.Bake(zone);
            if (index == 0) CreateHost(settings, zone);
            if (!EditorSceneManager.SaveScene(scene, Scenes + page.id + ".unity"))
                throw new IOException("Unable to save " + page.id);
            return $"{page.id} • {zone.Points.Length} points • {zone.map.stops.Length} stops • " +
                $"{zone.GetComponentsInChildren<SpriteRenderer>(true).Length} sprites";
        }

        public static string Register()
        {
            CheckClean();
            var list = new[] { "TitleScreen" }.Concat(Ids).Select(id => Scenes + id + ".unity").ToArray();
            foreach (string path in list)
                if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(path)) throw new FileNotFoundException(path);
            EditorBuildSettings.scenes = list.Select(p => new EditorBuildSettingsScene(p, true)).ToArray();
            EditorSceneManager.OpenScene(Scenes + "Main.unity");
            return string.Join(" / ", EditorBuildSettings.scenes.Select(scene => Path.GetFileNameWithoutExtension(scene.path)));
        }

        static GameObject Prefab(string key)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/" + key + ".prefab");
            if (!prefab) throw new FileNotFoundException(key);
            var root = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            // The Main scene itself now lives for the whole run, including returns from rooms.
            if (root.TryGetComponent(out PersistentObject singleton)) Object.DestroyImmediate(singleton);
            return root;
        }

        static void CreateHost(TownSettings settings, TownZone zone)
        {
            var host = new GameObject("Oakhaven • delivery route").AddComponent<TownSession>();
            host.square = zone;
            host.settings = settings;
            if (AssetDatabase.LoadAssetAtPath<TownStory>(Data + "Story.asset"))
            {
                StorySetup.Attach(host);
                SoundSetup.Attach(host);
            }
            var manager = Prefab("GameManager").GetComponent<GameManager>();
            manager.transform.SetParent(host.transform);
            host.clock = new GameObject("Tuesday clock").AddComponent<GlobalClockManager>();
            host.clock.transform.SetParent(host.transform);

            var player = Prefab("Player");
            player.transform.position = zone.Points.Single(p => p.id == "DepotArrival").Position;
            player.GetComponent<PauseInput>().enabled = false;
            player.GetComponent<InteractPromptDisplay>().enabled = true;
            player.AddComponent<PlayerLoopReset>();
            player.AddComponent<CourierMemory>();
            player.AddComponent<SortingGroup>();
            player.GetComponent<Rigidbody2D>().collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            host.player = player.GetComponent<PlayerController>();
            var board = new GameObject("Borrowed board").AddComponent<SpriteRenderer>();
            board.transform.SetParent(player.transform, false);
            board.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Game/Sprites/DistrictMorning/Nico Board.png");
            board.sortingOrder = -1;
            board.enabled = false;
            host.player.SetBoardArt(board, board.sprite,
                AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Game/Sprites/DistrictMorning/Nico Board Vertical.png"));
            foreach (var component in player.GetComponents<Component>())
                if (component && PrefabUtility.IsPartOfPrefabInstance(component))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(component);

            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener),
                typeof(UniversalAdditionalCameraData), typeof(PixelPerfectCamera)).GetComponent<Camera>();
            camera.tag = "MainCamera";
            camera.orthographic = true;
            camera.orthographicSize = settings.cameraReferenceHeight / 32f;
            camera.backgroundColor = new Color32(32, 46, 49, 255);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.allowHDR = camera.allowMSAA = camera.allowDynamicResolution = false;
            camera.transform.position = player.transform.position + Vector3.back * 12f;
            var pixel = camera.GetComponent<PixelPerfectCamera>();
            pixel.assetsPPU = 16;
            pixel.refResolutionY = settings.cameraReferenceHeight;
            pixel.refResolutionX = Mathf.RoundToInt(settings.cameraReferenceHeight * 16f / 9f);
            pixel.gridSnapping = PixelPerfectCamera.GridSnapping.PixelSnapping;
            pixel.cropFrame = PixelPerfectCamera.CropFrame.None;
            host.follow = camera.gameObject.AddComponent<CameraFollow2D>();
            host.follow.Configure(player.transform, zone.bounds);

            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            var hud = new GameObject("Courier desk", typeof(RectTransform), typeof(Canvas),
                typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
            hud.layer = 5;
            hud.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = hud.GetComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280,720);
            scaler.matchWidthOrHeight = .5f;
            host.canvas = (RectTransform)hud.transform;
            host.map = hud.AddComponent<TownMapUI>();
            host.pause = Prefab("UI/PauseMenuCanvas").GetComponent<PauseMenuController>();
            Prefab("UI/Fader");
        }
    }
}
