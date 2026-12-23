using UnityEngine;

namespace Oakhaven
{
    // Only the artwork lifts. The district owns the crossing and its schedule.
    internal sealed class CanalLift
    {
        readonly SpriteRenderer west, east, boat;
        readonly SpriteRenderer[] glints = new SpriteRenderer[58];
        bool closed, receivedTime;
        float lift, targetY, boatY;
        // River position and length, taken from the bridge and the district bounds.
        readonly float centre, south, north, entry, exit;

        public CanalLift(Transform root, SpriteRenderer deck, Sprite barge, Sprite pixel)
        {
            Vector3 bridge = root.InverseTransformPoint(deck.bounds.center);
            Rect area = root.GetComponent<TownZone>().bounds;
            centre = Mathf.Round(bridge.x);
            south = area.yMin;
            north = area.yMax;
            entry = south - bridge.y - 5;
            exit = north - bridge.y + 5;
            west = Leaf(deck, false);
            east = Leaf(deck, true);
            deck.enabled = false;
            if (barge)
            {
                boat = StreetLife.Layer(deck.transform, "Morning barge", -1003, barge);
                boat.transform.localRotation = Quaternion.Euler(0, 0, 90);
            }
            for (int i = 0; i < glints.Length; i++)
                glints[i] = StreetLife.Layer(root, "Canal ripple", -1100, pixel);
        }

        // Tilt the projection plane, then rotate each leaf around its bank.
        // Compensating for foreshortening keeps the rails fixed at the hinges.
        static SpriteRenderer Leaf(SpriteRenderer deck, bool right)
        {
            var art = deck.sprite;
            var rect = art.rect;
            rect.width *= .5f;
            if (right) rect.x += rect.width;
            var slice = Sprite.Create(art.texture, rect, new Vector2(right ? 1 : 0, .5f),
                art.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            var hinge = new GameObject(right ? "East hinge" : "West hinge").transform;
            hinge.SetParent(deck.transform, false);
            hinge.position = deck.bounds.center + Vector3.right * deck.bounds.extents.x * (right ? 1 : -1);
            const float tilt = 35;
            hinge.localRotation = Quaternion.Euler(-tilt, 0, 0);
            var leaf = StreetLife.Layer(hinge, "Drawbridge", deck.sortingOrder, slice);
            leaf.transform.localScale = new Vector3(1, 1 / Mathf.Cos(tilt * Mathf.Deg2Rad), 1);
            return leaf;
        }

        public void Refresh(int gameMinutes, bool bridgeClosed, int up, int down)
        {
            closed = bridgeClosed;
            // Keep the passage in sync even after an indoor visit or time skip.
            targetY = Mathf.Lerp(entry, exit, Mathf.InverseLerp(up, down, gameMinutes));
            if (!receivedTime || Mathf.Abs(targetY - boatY) > 5) boatY = targetY;
            if (!receivedTime) lift = closed ? 1 : 0;
            receivedTime = true;
            if (boat) boat.enabled = closed;
            Pose();
        }

        public void Animate(float time)
        {
            if (lift != (closed ? 1 : 0) || (closed && boatY != targetY))
            {
                lift = Mathf.MoveTowards(lift, closed ? 1 : 0, Time.deltaTime * (closed ? .85f : 1.8f));
                boatY = Mathf.Lerp(boatY, targetY, 1 - Mathf.Exp(-Time.deltaTime * 2));
                Pose();
            }
            if (boat && closed)
            {
                // Thread between the two tenders, the fishing boat and the south skiff.
                float x = Mathf.SmoothStep(.6f, -1.9f, Mathf.InverseLerp(6, -7, boatY));
                x = Mathf.SmoothStep(x, 2f, Mathf.InverseLerp(-14, -21, boatY));
                boat.transform.localPosition = StreetLife.Grid(x, boatY + .07f * Mathf.Sin(time * 3));
            }
            for (int i = 0; i < glints.Length; i++)
            {
                float phase = Mathf.Repeat(time * .35f + .618f * i, 1);
                float light = Mathf.Sin(phase * Mathf.PI);
                float x = centre + Mathf.Repeat(i * 5.79f, 11) - 5.5f + phase * .51f;
                float y = south + Mathf.Repeat(i * 13.23f, north - south);
                var line = glints[i];
                line.transform.localPosition = StreetLife.Grid(x, y);
                line.transform.localScale = new Vector3(1 + Mathf.Round(light * (4 + i % 8)), 1, 1);
                line.color = new Color(.8f, .98f, 1, .52f * light);
            }
        }

        public float BuoyDrift(Vector3 home)
        {
            if (!boat || !closed) return 0;
            Vector3 offset = home - boat.transform.position;
            float wake = Mathf.InverseLerp(6, 2, Mathf.Abs(offset.y));
            return Mathf.Sign(offset.x) * wake * Mathf.Max(0, 2 - Mathf.Abs(offset.x));
        }

        void Pose()
        {
            float angle = Mathf.SmoothStep(0, 78, lift);
            west.transform.localRotation = Quaternion.Euler(0, -angle, 0);
            east.transform.localRotation = Quaternion.Euler(0, angle, 0);
            west.color = east.color = Color.Lerp(Color.white, new Color(.74f, .69f, .79f), lift);
        }

        public void Dispose()
        {
            if (west) Object.Destroy(west.sprite);
            if (east) Object.Destroy(east.sprite);
        }
    }
}
