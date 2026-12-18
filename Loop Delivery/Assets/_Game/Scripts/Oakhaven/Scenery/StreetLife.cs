using System.Collections.Generic;
using UnityEngine;

namespace Oakhaven
{
    // One instance per exterior. Refresh is the only source of story time.
    public sealed class StreetLife : MonoBehaviour
    {
        [SerializeField] Sprite[] water, hours, minutes, fire, smoke;
        [SerializeField] Sprite cargo;
        SpriteRenderer fountain, bakery, tower, hour, minute;
        GameObject rolls, cloth, openGate, shutGate;
        SpriteRenderer[] flames, plumes;
        readonly List<Motion> motions = new List<Motion>();
        readonly List<SpriteRenderer> pollen = new List<SpriteRenderer>();
        CanalLift canal;
        Sprite pixel;
        bool ready, burning, smoking;
        public bool OvenSmoking => smoking;
        float elapsed, nextFrame;
        int intensity;

        public void Setup(Sprite[] fountainFrames, Sprite[] hourHands, Sprite[] minuteHands,
            Sprite[] flameFrames, Sprite[] smokeFrames, Sprite barge)
        {
            water = fountainFrames;
            hours = hourHands;
            minutes = minuteHands;
            fire = flameFrames;
            smoke = smokeFrames;
            cargo = barge;
        }

        public void Refresh(int gameMinutes, bool bakerySaved, bool bridgeClosed, bool gateOpen,
            bool wednesday, bool helpedTwins, bool helpedBrothers, bool bloom, TownSettings times = null)
        {
            if (!ready) Initialize();
            if (openGate) openGate.SetActive(gateOpen);
            if (shutGate) shutGate.SetActive(!gateOpen);
            if (bakery)
            {
                int since = gameMinutes - (times ? times.fire : 450);
                bool accident = !wednesday && !bakerySaved && since >= 0;
                burning = accident && since < 3;
                smoking = accident && since < 10;
                if (rolls) rolls.SetActive(bakerySaved);
                if (cloth) cloth.SetActive(accident && !burning);
                AnimateOven();
            }
            if (hour)
            {
                SetHand(hour, hours, gameMinutes / 60f);
                SetHand(minute, minutes, gameMinutes / 5f);
            }
            canal?.Refresh(gameMinutes, bridgeClosed, times ? times.bridgeUp : 495, times ? times.bridgeDown : 525);
            intensity = wednesday || bloom ? pollen.Count : pollen.Count * 2 / 3;
        }

        // The first cell is one o'clock. Rotate the nearest cell only for the
        // small residual angle so the pixel-art hands tick every game minute.
        static void SetHand(SpriteRenderer hand, Sprite[] frames, float ticks)
        {
            if (frames == null || frames.Length < 12) return;
            int nearest = Mathf.RoundToInt(ticks);
            hand.sprite = frames[(nearest + 11) % 12];
            hand.transform.localRotation = Quaternion.Euler(0, 0, (nearest - ticks) * 30);
        }

        void Initialize()
        {
            ready = true;
            pixel = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1),
                Vector2.one * .5f, 16, 0, SpriteMeshType.FullRect);
            Transform face = null;
            SpriteRenderer deck = null;
            foreach (Transform child in GetComponentsInChildren<Transform>(true))
                if (child.name == "ClockHands") { face = child; break; }
            foreach (var art in GetComponentsInChildren<SpriteRenderer>(true))
            {
                switch (art.name)
                {
                    case "Clock tower": tower ??= art; break;
                    case "Fountain": fountain ??= art; break;
                    case "Deck": deck ??= art; break;
                    case "GateClosed": shutGate ??= art.gameObject; break;
                    case "GateOpen": openGate ??= art.gameObject; break;
                    case "Rosa's bakery": bakery ??= art; break;
                    case "BakeryGood": rolls ??= art.gameObject; break;
                    case "BakeryLate": cloth ??= art.gameObject; break;
                    case "Pigeon":
                    case "Moored tender":
                    case "Freighter tender":
                    case "Fishing boat":
                    case "Skiff":
                    case "Red buoy":
                        motions.Add(new Motion(art.transform));
                        break;
                }
            }
            if (deck) canal = new CanalLift(transform, deck, cargo, pixel);
            if (face)
            {
                int order = tower ? tower.sortingOrder : 334;
                hour = Layer(face, "Hour", order + 1);
                minute = Layer(face, "Minute", order + 2);
            }
            if (bakery)
            {
                flames = new SpriteRenderer[3];
                plumes = new SpriteRenderer[4];
                Vector3 sill = bakery.bounds.min + new Vector3(3.35f, 1.5f);
                for (int i = 0; i < flames.Length; i++)
                {
                    var flame = Layer(transform, "Oven flare", bakery.sortingOrder + 3);
                    flame.transform.position = sill + Vector3.right * (i - 1) * .81f;
                    flame.transform.localScale = Vector3.one * (i == 1 ? 2 : 1.5f);
                    flames[i] = flame;
                }
                for (int i = 0; i < plumes.Length; i++)
                {
                    plumes[i] = Layer(transform, "Oven smoke", bakery.sortingOrder + 4);
                }
            }
            for (int i = 0; i < 60; i++)
            {
                var mote = Layer(transform, "Pollen", 1550, pixel);
                pollen.Add(mote);
            }
        }

        internal static SpriteRenderer Layer(Transform parent, string label, int order, Sprite sprite = null)
        {
            var layer = new GameObject(label).AddComponent<SpriteRenderer>();
            layer.transform.SetParent(parent, false);
            layer.sprite = sprite;
            layer.sortingOrder = order;
            return layer;
        }

        void Update()
        {
            if (!ready) return;
            elapsed += Time.deltaTime;
            canal?.Animate(elapsed);
            if (elapsed < nextFrame) return;
            nextFrame = elapsed + .05f;
            if (fountain && water != null && water.Length > 0)
                fountain.sprite = water[(int)(elapsed * 7) % water.Length];
            if (smoking) AnimateOven();
            foreach (var motion in motions) motion.Animate(elapsed, canal);
            for (int i = 0; i < pollen.Count; i++)
            {
                var mote = pollen[i];
                mote.enabled = i < intensity;
                if (!mote.enabled) continue;
                float age = Mathf.Repeat(elapsed * .09f + i * .38197f, 1);
                float x = Mathf.Repeat(i * 19.47f, 64) - 32 + age * 3;
                float y = Mathf.Repeat(i * 31.27f, 52) - 26 + Mathf.Sin(age * 5 + i) * .52f - age;
                mote.transform.localPosition = Grid(x, y);
                mote.color = new Color(1, .95f, .68f, .65f * Mathf.Sin(age * Mathf.PI));
            }
        }

        internal static Vector3 Grid(float x, float y) =>
            new Vector3(Mathf.Round(x * 16) / 16, Mathf.Round(y * 16) / 16);

        void AnimateOven()
        {
            for (int i = 0; i < flames.Length; i++)
            {
                var flame = flames[i];
                flame.enabled = burning && fire != null && fire.Length > 0;
                if (flame.enabled) flame.sprite = fire[((int)(elapsed * 10) + i * 2) % fire.Length];
            }
            for (int i = 0; i < plumes.Length; i++)
            {
                var puff = plumes[i];
                puff.enabled = smoking && smoke != null && smoke.Length > 0;
                if (!puff.enabled) continue;
                float age = Mathf.Repeat(elapsed * .38f + i * .25f, 1);
                puff.sprite = smoke[(int)(age * smoke.Length)];
                puff.transform.position = flames[1].transform.position +
                    Grid(age * 2 + Mathf.Sin(i * 4 + age * 5) * .38f, .6f + age * 5);
                puff.transform.localScale = Vector3.one * (1.4f + age);
                puff.color = new Color(1, 1, 1, (burning ? .88f : .52f) * (1 - age * age));
            }
        }

        readonly struct Motion
        {
            readonly Transform item;
            readonly Vector3 home, size;
            readonly bool pigeon, buoy;
            readonly float phase;

            public Motion(Transform target)
            {
                item = target;
                home = target.localPosition;
                size = target.localScale;
                pigeon = target.name == "Pigeon";
                buoy = target.name == "Red buoy";
                phase = home.x * 2.71f + home.y;
            }

            public void Animate(float time, CanalLift canal)
            {
                if (!pigeon)
                {
                    float drift = buoy && canal != null ? canal.BuoyDrift(home) : 0;
                    item.localPosition = home + Grid(drift, .085f * Mathf.Sin(time * 1.75f + phase));
                    return;
                }
                float beat = Mathf.Repeat(time + phase, 4.7f);
                float peck = beat < .6f ? Mathf.Abs(Mathf.Sin(beat * 10.472f)) : 0;
                item.localScale = new Vector3(size.x, size.y * (1 - .24f * peck), size.z);
                item.localPosition = home + Grid(0, -.12f * peck);
                item.localRotation = Quaternion.Euler(0, 0, peck * Mathf.Sin(phase) * 12);
            }
        }

        void OnDestroy()
        {
            canal?.Dispose();
            if (pixel) Destroy(pixel);
        }
    }
}
