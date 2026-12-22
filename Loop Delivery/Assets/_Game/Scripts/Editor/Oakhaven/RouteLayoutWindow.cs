using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Oakhaven.EditorTools
{
    public sealed class RouteLayoutWindow : EditorWindow
    {
        private enum Category { All, Exits, NPCs, Spawns, Other }
        private enum MoveMode { Point, Landmark }

        private static readonly string[] SnapNames = { "Off", "1/16 tile", "1/4 tile", "1 tile" };
        private static readonly float[] SnapSteps = { 0, 1f / 16f, .25f, 1f };
        private static readonly Vector2 CourierSize = new(.86f, .42f);
        private static readonly Vector2 CourierOffset = new(0, .21f);

        [SerializeField] private bool sceneHandles = true;
        [SerializeField] private int snapIndex = 1;
        [SerializeField] private MoveMode moveMode;
        [SerializeField] private Category category;
        [SerializeField] private string search = "";

        private readonly List<(TownPoint point, string message)> issues = new();
        private TownZone[] zones = Array.Empty<TownZone>();
        private TownZone zone;
        private TownPoint selected;
        private SerializedObject pointInspector;
        private Vector2 scroll;
        private bool validated;
        private int recordedControl;
        private GUIStyle sceneLabel;

        [MenuItem("Tools/Loop Delivery/Layout and travel")]
        private static void Open() => GetWindow<RouteLayoutWindow>("Layout and travel");

        private void OnEnable()
        {
            minSize = new Vector2(330, 300);
            EditorApplication.hierarchyChanged += UpdateZones;
            EditorSceneManager.activeSceneChangedInEditMode += ChangeScene;
            Undo.undoRedoPerformed += UpdateZones;
            SceneView.duringSceneGui += DrawSceneHandles;
            UpdateZones();
        }

        private void OnDisable()
        {
            EditorApplication.hierarchyChanged -= UpdateZones;
            EditorSceneManager.activeSceneChangedInEditMode -= ChangeScene;
            Undo.undoRedoPerformed -= UpdateZones;
            SceneView.duringSceneGui -= DrawSceneHandles;
            SceneView.RepaintAll();
        }

        private void ChangeScene(Scene previous, Scene next) => UpdateZones();

        private void UpdateZones()
        {
            Scene scene = SceneManager.GetActiveScene();
            zones = scene.IsValid() && scene.isLoaded
                ? scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<TownZone>(true)).ToArray()
                : Array.Empty<TownZone>();
            if (!zones.Contains(zone)) zone = zones.FirstOrDefault();
            OnSelectionChange();
            InvalidateValidation();
        }

        private void OnSelectionChange()
        {
            TownPoint point = Selection.activeGameObject
                ? Selection.activeGameObject.GetComponentInParent<TownPoint>(true) : null;
            if (point)
            {
                TownZone owner = point.GetComponentInParent<TownZone>(true);
                if (zones.Contains(owner))
                {
                    if (zone != owner) InvalidateValidation();
                    zone = owner;
                    selected = point;
                }
            }
            if (selected && selected.GetComponentInParent<TownZone>(true) != zone) selected = null;
            Repaint();
            SceneView.RepaintAll();
        }

        private void OnGUI()
        {
            if (!zone)
            {
                EditorGUILayout.HelpBox("Open a town or room scene with a TownZone and make it active.", MessageType.Info);
                return;
            }

            if (zones.Length > 1)
            {
                int current = Array.IndexOf(zones, zone);
                int choice = EditorGUILayout.Popup("Zone", current, zones.Select(ZoneName).ToArray());
                if (choice != current)
                {
                    zone = zones[choice];
                    selected = null;
                    InvalidateValidation();
                    SceneView.RepaintAll();
                }
            }
            else EditorGUILayout.LabelField(ZoneName(zone), EditorStyles.boldLabel);

            bool playing = EditorApplication.isPlayingOrWillChangePlaymode;
            using (new EditorGUI.DisabledScope(playing))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("Validate layout")) ValidateLayout();
                    using (new EditorGUI.DisabledScope(!zone.map))
                        if (GUILayout.Button("Refresh map")) RefreshMap();
                }

                EditorGUI.BeginChangeCheck();
                using (new EditorGUILayout.HorizontalScope())
                {
                    sceneHandles = EditorGUILayout.ToggleLeft(new GUIContent("Scene handles", "Show clickable, draggable route points in the Scene view."),
                        sceneHandles, GUILayout.Width(110));
                    GUILayout.Label(new GUIContent("Move", "Landmark moves the parent art, point, and attached collision together."), GUILayout.Width(36));
                    moveMode = (MoveMode)EditorGUILayout.EnumPopup(moveMode);
                    GUILayout.Label("Snap", GUILayout.Width(35));
                    snapIndex = EditorGUILayout.Popup(snapIndex, SnapNames);
                }
                using (new EditorGUILayout.HorizontalScope())
                {
                    category = (Category)EditorGUILayout.EnumPopup(category, GUILayout.Width(96));
                    search = EditorGUILayout.TextField(search, EditorStyles.toolbarSearchField);
                }
                if (EditorGUI.EndChangeCheck()) SceneView.RepaintAll();

                using (var view = new EditorGUILayout.ScrollViewScope(scroll))
                {
                    scroll = view.scrollPosition;
                    if (validated) DrawValidation();
                    DrawSelected();
                    DrawList();
                }
            }
        }

        private void DrawSelected()
        {
            if (!selected) return;
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.LabelField(PointName(selected), EditorStyles.boldLabel);
                Transform moving = MoveTarget(selected);
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField(moving.name);
                    if (GUILayout.Button("Select", GUILayout.Width(50))) Selection.activeGameObject = moving.gameObject;
                    if (GUILayout.Button("Frame", GUILayout.Width(50))) Frame(moving);
                }
                EditorGUI.BeginChangeCheck();
                Vector2 xy = EditorGUILayout.Vector2Field("World position", moving.position);
                if (EditorGUI.EndChangeCheck())
                {
                    Vector3 position = Snap(xy, moving.position.z);
                    if (position != moving.position)
                    {
                        Undo.RecordObject(moving, "Move " + moving.name);
                        Move(moving, position);
                    }
                }
                if (pointInspector == null || pointInspector.targetObject != selected)
                    pointInspector = new SerializedObject(selected);
                pointInspector.UpdateIfRequiredOrScript();
                SerializedProperty field = pointInspector.GetIterator();
                for (bool enter = true; field.NextVisible(enter); enter = false)
                    if (field.propertyPath != "m_Script") EditorGUILayout.PropertyField(field, true);
                if (pointInspector.ApplyModifiedProperties())
                {
                    InvalidateValidation();
                    SceneView.RepaintAll();
                }
            }
        }

        private void DrawList()
        {
            var groups = zone.Points.Where(Matches).GroupBy(Landmark)
                .OrderBy(group => group.Key ? group.Key.name : "Standalone points").ToArray();
            if (groups.Length == 0)
                EditorGUILayout.LabelField("No matching points", EditorStyles.miniLabel);
            foreach (var group in groups)
            {
                EditorGUILayout.Space(4);
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField(group.Key ? group.Key.name : "Standalone points", EditorStyles.boldLabel);
                    if (group.Key && GUILayout.Button("Frame landmark", EditorStyles.miniButton, GUILayout.Width(105)))
                    {
                        Selection.activeGameObject = group.Key.gameObject;
                        Frame(group.Key);
                    }
                }
                foreach (TownPoint point in group.OrderBy(PointName))
                {
                    Category type = PointCategory(point);
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        var icon = new GUIContent(Glyph(type), type.ToString());
                        GUILayout.Label(icon, GUILayout.Width(18));
                        string tooltip = point.IsExit ? $"{point.id} → {point.leadsTo} / {point.arrival}" : point.id;
                        bool active = point == selected;
                        if (GUILayout.Toggle(active, new GUIContent(PointName(point), tooltip), EditorStyles.miniButton) && !active)
                            Pick(point);
                        if (GUILayout.Button("Frame", EditorStyles.miniButton, GUILayout.Width(50)))
                        {
                            Pick(point);
                            Frame(point.transform);
                        }
                    }
                }
            }
        }

        private void DrawSceneHandles(SceneView view)
        {
            if (!sceneHandles || !zone || EditorApplication.isPlayingOrWillChangePlaymode) return;
            sceneLabel ??= new GUIStyle(EditorStyles.boldLabel) { fontSize = 11 };
            foreach (TownPoint point in zone.Points.Where(Matches))
            {
                Transform target = MoveTarget(point);
                Vector3 marker = point.transform.position;
                float size = HandleUtility.GetHandleSize(marker);
                Color color = PointColor(PointCategory(point));
                int control = GUIUtility.GetControlID(point.GetInstanceID(), FocusType.Passive);
                int previousControl = GUIUtility.hotControl;
                using (new Handles.DrawingScope(color))
                {
                    Vector3 dragged = Handles.Slider2D(control, marker, Vector3.forward, Vector3.right,
                        Vector3.up, size * (selected == point ? .075f : .052f), Handles.DotHandleCap, Vector2.zero, false);
                    if (previousControl != control && GUIUtility.hotControl == control) Pick(point);
                    if (dragged != marker)
                    {
                        Vector3 position = Snap(target.position + dragged - marker, target.position.z);
                        if (position != target.position)
                        {
                            if (recordedControl != control)
                            {
                                Undo.RegisterCompleteObjectUndo(target, "Move " + target.name);
                                recordedControl = control;
                            }
                            Move(target, position);
                            marker = point.transform.position;
                        }
                    }
                    sceneLabel.normal.textColor = color;
                    Handles.Label(marker + Vector3.right * size * .1f, PointName(point), sceneLabel);
                    if (selected == point && target != point.transform) Handles.DrawDottedLine(marker, target.position, 4);
                }
            }
            if (GUIUtility.hotControl != recordedControl) recordedControl = 0;
        }

        private bool Matches(TownPoint point)
        {
            if (!point || point.GetComponentInParent<TownZone>(true) != zone) return false;
            if (category != Category.All && PointCategory(point) != category) return false;
            return string.IsNullOrWhiteSpace(search) || Includes(point.id) || Includes(point.name) ||
                   Includes(point.label) || Includes(point.leadsTo) || Includes(point.arrival) || Includes(Landmark(point)?.name);
        }

        private bool Includes(string value) => value?.IndexOf(search.Trim(), StringComparison.OrdinalIgnoreCase) >= 0;

        private Transform Landmark(TownPoint point)
        {
            for (Transform parent = point.transform.parent; parent && parent != zone.transform; parent = parent.parent)
                if (parent.name.StartsWith("Site · ", StringComparison.Ordinal) || parent.TryGetComponent<SpriteRenderer>(out _))
                    return parent;
            return null;
        }

        private Transform MoveTarget(TownPoint point) => moveMode == MoveMode.Landmark ? Landmark(point) ?? point.transform : point.transform;

        private Vector3 Snap(Vector2 position, float z)
        {
            float step = SnapSteps[snapIndex];
            if (step > 0) position = new Vector2(Mathf.Round(position.x / step) * step, Mathf.Round(position.y / step) * step);
            return new Vector3(position.x, position.y, z);
        }

        private void Move(Transform target, Vector3 position)
        {
            target.position = position;
            PrefabUtility.RecordPrefabInstancePropertyModifications(target);
            EditorSceneManager.MarkSceneDirty(target.gameObject.scene);
            InvalidateValidation();
            Repaint();
            SceneView.RepaintAll();
        }

        private void Pick(TownPoint point)
        {
            selected = point;
            Selection.activeGameObject = point.gameObject;
            Repaint();
            SceneView.RepaintAll();
        }

        private static void Frame(Transform target)
        {
            Bounds bounds = new(target.position, new Vector3(3, 3, 0));
            foreach (var renderer in target.GetComponentsInChildren<SpriteRenderer>()) bounds.Encapsulate(renderer.bounds);
            SceneView view = SceneView.lastActiveSceneView;
            if (!view) view = GetWindow<SceneView>();
            view.Frame(bounds, false);
        }

        private void RefreshMap()
        {
            try
            {
                MapBaker.Bake(zone);
                ShowNotification(new GUIContent("Map refreshed. Save the scene to keep your layout."));
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, zone);
                ShowNotification(new GUIContent(exception.Message));
            }
        }

        private void InvalidateValidation()
        {
            validated = false;
            issues.Clear();
        }

        private void ValidateLayout()
        {
            issues.Clear();
            validated = true;
            scroll = Vector2.zero;
            Scene scene = zone.gameObject.scene;
            var loaded = Enumerable.Range(0, SceneManager.sceneCount).Select(SceneManager.GetSceneAt)
                .Where(candidate => candidate.isLoaded).ToArray();
            var destinations = EditorBuildSettings.scenes.Where(entry => entry.enabled)
                .ToLookup(entry => System.IO.Path.GetFileNameWithoutExtension(entry.path), StringComparer.Ordinal);
            var points = zone.Points.Where(point => point && point.GetComponentInParent<TownZone>(true) == zone).ToArray();
            var ids = points.ToLookup(point => point.id, StringComparer.Ordinal);
            var colliders = new List<Collider2D>();
            var filter = new ContactFilter2D { useTriggers = false };
            Physics2D.SyncTransforms();
            foreach (TownPoint point in points)
            {
                if (string.IsNullOrWhiteSpace(point.id)) issues.Add((point, "Give this point a stable ID."));
                else if (ids[point.id].Count() > 1) issues.Add((point, $"Point ID '{point.id}' is duplicated."));
                if (!zone.bounds.Contains(point.Position)) issues.Add((point, "The point is outside the zone bounds."));
                if (point.IsExit) ValidateExit(point, destinations, loaded);
                if (!IsSpawn(point)) continue;

                Vector2 center = point.Position + CourierOffset;
                if (!zone.bounds.Contains(center - CourierSize / 2) || !zone.bounds.Contains(center + CourierSize / 2))
                    issues.Add((point, "The courier footprint extends outside the zone bounds."));
                scene.GetPhysicsScene2D().OverlapBox(center, CourierSize, 0, filter, colliders);
                Collider2D obstacle = colliders.FirstOrDefault(hit => hit && hit.gameObject.scene == scene &&
                    (!hit.attachedRigidbody || hit.attachedRigidbody.bodyType != RigidbodyType2D.Dynamic));
                if (obstacle) issues.Add((point, $"The courier footprint overlaps '{obstacle.name}'."));
            }
        }

        private void ValidateExit(TownPoint point, ILookup<string, EditorBuildSettingsScene> destinations,
            Scene[] loaded)
        {
            if (string.IsNullOrWhiteSpace(point.arrival)) issues.Add((point, "Set a destination arrival ID."));
            var matches = destinations[point.leadsTo].ToArray();
            if (matches.Length != 1)
            {
                issues.Add((point, $"Expected one enabled build scene named '{point.leadsTo}'."));
                return;
            }
            Scene destination = loaded.FirstOrDefault(candidate => candidate.path == matches[0].path);
            if (destination.IsValid() && !string.IsNullOrWhiteSpace(point.arrival) &&
                !destination.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<TownPoint>(true))
                    .Any(arrival => arrival.id == point.arrival && arrival.GetComponentInParent<TownZone>(true)))
                issues.Add((point, $"'{point.arrival}' is missing in the open destination scene."));
        }

        private void DrawValidation()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Layout validation", EditorStyles.boldLabel);
            if (issues.Count == 0)
            {
                EditorGUILayout.HelpBox("No issues found. Arrival IDs were checked in open destination scenes.", MessageType.Info);
                return;
            }
            var issueStyle = new GUIStyle(EditorStyles.miniButton) { wordWrap = true, alignment = TextAnchor.MiddleLeft };
            foreach (var (point, message) in issues)
                if (point && GUILayout.Button($"{PointName(point)} · {message}", issueStyle))
                {
                    Pick(point);
                    Frame(point.transform);
                }
        }

        private static string ZoneName(TownZone target) => !target ? "Missing zone" :
            string.IsNullOrWhiteSpace(target.title) ? target.name : target.title;
        private static string PointName(TownPoint point) => string.IsNullOrWhiteSpace(point.label) ? point.name : point.label;

        private static bool IsSpawn(TownPoint point)
        {
            string id = point.id ?? "";
            return id.StartsWith("From", StringComparison.Ordinal) || id.EndsWith("Arrival", StringComparison.Ordinal) ||
                   id.EndsWith("Spawn", StringComparison.Ordinal) || id is "BridgeWest" or "BridgeEast";
        }

        private static Category PointCategory(TownPoint point)
        {
            if (point.IsExit) return Category.Exits;
            if (IsSpawn(point)) return Category.Spawns;
            return point.GetComponentInChildren<Resident>(true) ? Category.NPCs : Category.Other;
        }

        private static string Glyph(Category type) => type switch
        {
            Category.Exits => "→",
            Category.NPCs => "●",
            Category.Spawns => "◎",
            _ => "◇"
        };

        private static Color PointColor(Category type) => type switch
        {
            Category.Exits => new Color(1f, .68f, .36f),
            Category.NPCs => new Color(.53f, 1f, .66f),
            Category.Spawns => new Color(.58f, .84f, 1f),
            _ => new Color(.96f, .84f, 1f)
        };
    }
}
