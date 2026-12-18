using UnityEngine;

namespace Oakhaven
{
    /// <summary>A place in the scene. The ID is stable across layout changes and dialogue edits.</summary>
    [DisallowMultipleComponent]
    public sealed class TownPoint : MonoBehaviour
    {
        [Tooltip("Permanent quest and map key. Name the GameObject freely, keep this key stable.")]
        public string id;
        public string label;
        public string verb;
        [Min(.25f)] public float radius = 1.65f;
        public bool interactable;
        [Tooltip("Height of the keycap above this point. Use zero for automatic placement.")]
        [Min(0)] public float promptHeight;
        [Header("Travel • leave empty for local activities")]
        [Tooltip("Name of destination scene in Build Settings.")]
        public string leadsTo;
        [Tooltip("Point ID in the destination scene, usually an arrival mat.")]
        public string arrival;
        [Header("Wayfinding")]
        public bool showOnMap;
        [Tooltip("Hide this stop until discovered.")]
        public bool hidden;

        public Vector2 Position => transform.position;
        public bool IsExit => !string.IsNullOrEmpty(leadsTo);

        public Vector2 KeyPosition(float gap)
        {
            float height = promptHeight;
            if (height <= 0f)
            {
                height = id switch
                {
                    "Counter" => 3.65f, "Gate" => 3.4f, "Fountain" => 3.6f,
                    "Bike" or "Parcel" or "Photo" or "Board" or "Thermos" => 1.45f,
                    "DocksRoad" => -.95f, "OldRoad" or "OldRoadWest" => 1.5f,
                    "BridgeEast" or "BridgeWest" => .7f,
                    _ => IsExit ? (id.EndsWith("Exit") ? .65f : 2.45f) : 2.1f
                };
            }
            return Position + Vector2.up * (height + gap);
        }

#if UNITY_EDITOR
        void OnDrawGizmos()
        {
            Gizmos.color = IsExit ? new Color(1f, .52f, .1f, .9f)
                : interactable ? new Color(.05f, .9f, .77f, .8f) : new Color(.48f, .62f, 1, .6f);
            Gizmos.DrawWireSphere(transform.position, .17f);
            if (UnityEditor.Selection.activeGameObject != gameObject) return;
            if (interactable) Gizmos.DrawWireSphere(transform.position, radius);
            UnityEditor.Handles.Label(transform.position + Vector3.up * .32f,
                IsExit ? $"{id}  →  {leadsTo} / {arrival}" : id);
        }
#endif
    }
}
