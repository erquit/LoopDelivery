using UnityEngine;

namespace Oakhaven
{
    /// <summary>Keep sprite order anchored at the feet when furniture is rearranged in the scene.</summary>
    [ExecuteAlways, RequireComponent(typeof(SpriteRenderer))]
    public sealed class StreetDepth : MonoBehaviour
    {
        public float footOffset;
        public int bias;
        SpriteRenderer art;

        public static int Order(float y) => Mathf.RoundToInt(512f - y * 16f);

        void OnEnable() => Sort();
#if UNITY_EDITOR
        void Update()
        {
            if (!Application.isPlaying) Sort();
        }
#endif
        public void Sort()
        {
            if (!art) art = GetComponent<SpriteRenderer>();
            int order = Order(transform.position.y + footOffset) + bias;
            if (art.sortingOrder != order) art.sortingOrder = order;
        }
    }
}
