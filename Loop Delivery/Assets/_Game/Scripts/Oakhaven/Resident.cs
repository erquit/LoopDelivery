using UnityEngine;

namespace Oakhaven
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class Resident : MonoBehaviour
    {
        public enum Facing { South, West, East, North, Seated }
        public Facing facing;
        public Sprite[] frames;
        public float framesPerSecond = 5f;
        SpriteRenderer art;
        float offset;
        int previous = -1;

        void Awake()
        {
            art = GetComponent<SpriteRenderer>();
            offset = Mathf.Abs(transform.position.x * .27f + transform.position.y * .37f);
        }

        void LateUpdate()
        {
            if (!art.isVisible || frames == null || frames.Length < 54) return;
            int row = facing == Facing.Seated ? 8 : (int)facing;
            int index = row * 6 + (int)((Time.time + offset) * framesPerSecond) % 6;
            if (index == previous) return;
            art.sprite = frames[index];
            previous = index;
        }
    }
}
