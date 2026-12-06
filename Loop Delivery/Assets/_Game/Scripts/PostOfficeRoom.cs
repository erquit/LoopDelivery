using UnityEngine;
using UnityEngine.Tilemaps;

public sealed class PostOfficeRoom : MonoBehaviour
{
    [SerializeField] private Transform spawn;
    [SerializeField] private Transform doorArrival;
    [SerializeField] private Vector2 viewSize = new(18f, 13f);
    [SerializeField] private Vector2Int referenceResolution = new(256, 192);
    [SerializeField] private Color backdrop = new Color32(35, 38, 55, 255);

    public Vector2 SpawnPosition => spawn.position;
    public Vector2 DoorArrival => doorArrival.position;
    public Rect CameraBounds => new((Vector2)transform.position - viewSize / 2f, viewSize);
    public Vector2Int ReferenceResolution => referenceResolution;
    public Color Backdrop => backdrop;

    private void Awake()
    {
        Transform collision = transform.Find("CollisionGrid/Collision");
        if (collision != null && collision.TryGetComponent(out TilemapRenderer renderer))
            renderer.enabled = false;
    }
}