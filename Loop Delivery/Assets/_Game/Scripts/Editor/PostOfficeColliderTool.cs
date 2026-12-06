using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static class PostOfficeColliderTool
{
    private const string InteriorScenePath = "Assets/_Game/Scenes/PostOfficeInterior.unity";
    private const string CollisionTilePath = "Assets/_Game/Tiles/District1/Town_Collision.asset";
    private const string GridObjectName = "CollisionGrid";
    private const string TilemapObjectName = "Collision";
    private const float CellScale = 0.5f;
    private static readonly Color OverlayTint = new(1f, 0.25f, 0.25f, 0.55f);

    [MenuItem("Tools/Loop Delivery/Useful Scripts/Setup Post Office Collision Tilemap")]
    public static void SetupCollisionTilemap()
    {
        PostOfficeRoom room = FindOpenPostOfficeRoom();
        if (room == null)
        {
            if (EditorUtility.DisplayDialog(
                "PostOfficeInterior Not Open",
                "Open Assets/_Game/Scenes/PostOfficeInterior.unity first to add the paintable collision tilemap?",
                "Open Scene",
                "Cancel"))
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                    return;

                EditorSceneManager.OpenScene(InteriorScenePath, OpenSceneMode.Single);
                room = FindOpenPostOfficeRoom();
            }

            if (room == null)
            {
                Debug.LogWarning("Post Office collider tool: could not find PostOfficeRoom in the loaded scenes.");
                return;
            }
        }

        Transform gridTransform = room.transform.Find(GridObjectName);
        GameObject gridObject;
        if (gridTransform == null)
        {
            gridObject = new GameObject(GridObjectName);
            Undo.RegisterCreatedObjectUndo(gridObject, "Create Post Office Collision Grid");
            gridObject.transform.SetParent(room.transform, false);
        }
        else
        {
            gridObject = gridTransform.gameObject;
            Undo.RecordObject(gridObject.transform, "Update Post Office Collision Grid");
        }

        gridObject.transform.localPosition = Vector3.zero;
        gridObject.transform.localRotation = Quaternion.identity;
        gridObject.transform.localScale = new Vector3(CellScale, CellScale, 1f);

        Grid grid = gridObject.GetComponent<Grid>();
        if (grid == null)
            grid = Undo.AddComponent<Grid>(gridObject);
        grid.cellSize = new Vector3(1f, 1f, 0f);
        grid.cellGap = Vector3.zero;
        grid.cellLayout = GridLayout.CellLayout.Rectangle;

        Transform tilemapTransform = gridObject.transform.Find(TilemapObjectName);
        GameObject tilemapObject;
        if (tilemapTransform == null)
        {
            tilemapObject = new GameObject(TilemapObjectName);
            Undo.RegisterCreatedObjectUndo(tilemapObject, "Create Post Office Collision Tilemap");
            tilemapObject.transform.SetParent(gridObject.transform, false);
        }
        else
        {
            tilemapObject = tilemapTransform.gameObject;
        }

        tilemapObject.transform.localPosition = Vector3.zero;
        tilemapObject.transform.localRotation = Quaternion.identity;
        tilemapObject.transform.localScale = Vector3.one;

        Tilemap tilemap = tilemapObject.GetComponent<Tilemap>();
        if (tilemap == null)
            tilemap = Undo.AddComponent<Tilemap>(tilemapObject);
        tilemap.color = OverlayTint;

        TilemapRenderer renderer = tilemapObject.GetComponent<TilemapRenderer>();
        if (renderer == null)
            renderer = Undo.AddComponent<TilemapRenderer>(tilemapObject);
        renderer.enabled = true;
        renderer.sortingOrder = 50;

        Rigidbody2D body = tilemapObject.GetComponent<Rigidbody2D>();
        if (body == null)
            body = Undo.AddComponent<Rigidbody2D>(tilemapObject);
        body.bodyType = RigidbodyType2D.Static;

        TilemapCollider2D tilemapCollider = tilemapObject.GetComponent<TilemapCollider2D>();
        if (tilemapCollider == null)
            tilemapCollider = Undo.AddComponent<TilemapCollider2D>(tilemapObject);
        tilemapCollider.compositeOperation = Collider2D.CompositeOperation.Merge;

        CompositeCollider2D composite = tilemapObject.GetComponent<CompositeCollider2D>();
        if (composite == null)
            composite = Undo.AddComponent<CompositeCollider2D>(tilemapObject);
        composite.geometryType = CompositeCollider2D.GeometryType.Polygons;

        EditorUtility.SetDirty(tilemapObject);
        EditorSceneManager.MarkSceneDirty(room.gameObject.scene);

        Selection.activeGameObject = tilemapObject;
        TileBase collisionTile = AssetDatabase.LoadAssetAtPath<TileBase>(CollisionTilePath);
        if (collisionTile != null)
            EditorGUIUtility.PingObject(collisionTile);

        SceneView.RepaintAll();
        Debug.Log("Post Office collision tilemap ready (0.5-unit grid). Open Window > 2D > Tile Palette, select 'Collision' as Active Tilemap, paint with Town_Collision, then save PostOfficeInterior.unity.");
    }

    [MenuItem("Tools/Loop Delivery/Useful Scripts/Toggle Post Office Collision Visibility")]
    public static void ToggleCollisionVisibility()
    {
        PostOfficeRoom room = FindOpenPostOfficeRoom();
        if (room == null)
        {
            Debug.LogWarning("Post Office collider tool: open PostOfficeInterior.unity to toggle collision overlay visibility.");
            return;
        }

        Transform tilemapTransform = room.transform.Find($"{GridObjectName}/{TilemapObjectName}");
        if (tilemapTransform == null || !tilemapTransform.TryGetComponent(out TilemapRenderer renderer))
        {
            Debug.LogWarning("Post Office collider tool: run 'Setup Post Office Collision Tilemap' first.");
            return;
        }

        Undo.RecordObject(renderer, "Toggle Post Office Collision Visibility");
        renderer.enabled = !renderer.enabled;
        renderer.sortingOrder = renderer.enabled ? 50 : 0;
        EditorUtility.SetDirty(renderer);
        EditorSceneManager.MarkSceneDirty(room.gameObject.scene);
        SceneView.RepaintAll();

        Debug.Log($"Post Office collision overlay: {(renderer.enabled ? "VISIBLE" : "HIDDEN")}.");
    }

    private static PostOfficeRoom FindOpenPostOfficeRoom()
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (!scene.isLoaded) continue;

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                PostOfficeRoom room = root.GetComponentInChildren<PostOfficeRoom>(true);
                if (room != null)
                    return room;
            }
        }

        return null;
    }
}
