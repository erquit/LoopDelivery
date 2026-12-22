using System.Collections;
using UnityEngine;

namespace Oakhaven
{
    public static class WednesdayVisits
    {
        public static void Apply(TownZone zone, RouteProgress run, Sprite[] ginoFrames, Sprite[] blossoms)
        {
            switch (zone.id)
            {
                case "PostOfficeInterior":
                    zone.SetProp("Rolls", run.SavedLastMorning);
                    zone.SetProp("Parcel", false);
                    zone.SetProp("Board", false);
                    break;
                case "Main":
                    Bookshop(zone, run.game);
                    if (run.HelpedTwins) CoffeeBreak(zone, run);
                    break;
                case "CanalDocks" when run.HelpedBrothers:
                    AtTheRail(zone, run, ginoFrames);
                    break;
                case "GinoHouseInterior" when run.HelpedBrothers:
                    zone.Find("Gino").gameObject.SetActive(false);
                    break;
                case "OldTown":
                    Garden(zone.Find("Bloom").transform, blossoms);
                    break;
            }
        }

        static void Pose(TownPoint point, Vector2 feet, Resident.Facing facing)
        {
            // Art and foot shadow both belong to the interaction point.
            point.transform.position = feet;
            var actor = point.GetComponentInChildren<Resident>();
            actor.facing = facing;
            actor.GetComponent<SpriteRenderer>().sprite = actor.frames[6 * (int)facing];
            actor.GetComponent<StreetDepth>().Sort();
        }

        static void CoffeeBreak(TownZone zone, RouteProgress run)
        {
            var teo = zone.Find("Teo");
            var ada = zone.Find("Ada");
            Pose(teo, teo.Position, Resident.Facing.East);
            Pose(ada, teo.Position + Vector2.right * 1.625f, Resident.Facing.West);
            run.game.map.MoveStop(ada.id, ada.Position);
            if (teo.transform.Find("Coffee")) return;
            var coffee = run.game.settings.Icon("Coffee");
            Cup(teo, coffee, .5f);
            Cup(ada, coffee, -.5f);
        }

        static void Cup(TownPoint owner, Sprite coffee, float x)
        {
            var cup = StreetLife.Layer(owner.transform, "Coffee", StreetDepth.Order(owner.Position.y) + 4, coffee);
            cup.transform.localPosition = new Vector3(x, .8125f);
            cup.transform.localScale = Vector3.one * .25f;
            cup.flipX = x > 0;
        }

        static void AtTheRail(TownZone zone, RouteProgress run, Sprite[] frames)
        {
            var simo = zone.Find("Simo");
            var bridge = zone.Find("Bridge");
            var gino = zone.Find("RailGino");
            if (!gino)
            {
                // Use the existing resident rig so the shadow, scale and prompt match.
                gino = Object.Instantiate(simo, bridge.transform, true);
                gino.name = gino.id = "RailGino";
                gino.label = "Gino";
                gino.verb = "Talk to Gino";
                gino.showOnMap = false;
                var actor = gino.GetComponentInChildren<Resident>();
                actor.name = "Gino";
                actor.frames = frames;
                zone.Register(gino);
            }
            // The walkable deck extends 2.1 units north of its centre.
            var rail = bridge.Position + Vector2.up * 1.8125f;
            Pose(gino, rail + Vector2.left * .8125f, Resident.Facing.East);
            Pose(simo, rail + Vector2.right * .8125f, Resident.Facing.West);
            run.game.map.MoveStop(simo.id, simo.Position);
        }

        static void Bookshop(TownZone zone, TownSession session)
        {
            var window = zone.Find("WindowMap").transform.Find("Window map");
            window.localRotation = Quaternion.identity;
            SpriteRenderer bird = null;
            float nearest = float.PositiveInfinity;
            foreach (var art in zone.GetComponentsInChildren<SpriteRenderer>())
            {
                if (art.name != "Pigeon") continue;
                if (art.transform.Find("Head")) return;
                float distance = (art.transform.position - window.position).sqrMagnitude;
                if (distance >= nearest) continue;
                nearest = distance;
                bird = art;
            }
            if (!bird) return;

            // Both 16px pigeon stamps face down. Keep the wings on StreetLife's
            // pecking transform and pivot just the centre feathers and beak.
            var source = bird.sprite;
            Transform Slice(string name, int x, int y, int width, int height, int bias = 0)
            {
                var origin = new Vector2(x, y);
                var rect = new Rect(source.rect.position + origin, new Vector2(width, height));
                var sprite = Sprite.Create(source.texture, rect, Vector2.one * .5f,
                    source.pixelsPerUnit, 0, SpriteMeshType.FullRect);
                zone.destroyCancellationToken.Register(() => Object.Destroy(sprite));
                var layer = StreetLife.Layer(bird.transform, name, bird.sortingOrder + bias, sprite);
                layer.transform.localPosition = (origin + rect.size * .5f - source.pivot) / source.pixelsPerUnit;
                return layer.transform;
            }
            Slice("Back", 0, 8, 16, 8);
            Slice("Left wing", 0, 0, 4, 8);
            Slice("Right wing", 11, 0, 5, 8);
            var head = Slice("Head", 4, 0, 7, 8, 1);
            bird.enabled = false;
            // The square is deactivated during travel. The session survives visits.
            session.StartCoroutine(Tilt(head));
        }

        static IEnumerator Tilt(Transform head)
        {
            var pause = new WaitForSeconds(.1f);
            while (head)
            {
                float t = Mathf.Repeat(Time.time, 4.7f);
                float angle = t < .2f ? t * 175 : t < 1.6f ? 35 : Mathf.Max(0, (1.8f - t) * 175);
                head.localRotation = Quaternion.Euler(0, 0, angle);
                yield return pause;
            }
        }

        static void Garden(Transform bloom, Sprite[] blossoms)
        {
            if (blossoms == null || blossoms.Length == 0 || bloom.Find("Blossoms")) return;
            // Follow the three beds around the garden path, leaving Elia's gate clear.
            Vector2[] beds = {
                new(-9.9f, 3f), new(-6.95f, 3f), new(2.5f, 3f), new(5.45f, 3f),
                new(-7.9f, -.85f), new(-4.95f, -.85f), new(-2f, -.85f),
                new(.95f, -.85f), new(3.9f, -.85f)
            };
            for (int i = 0; i < beds.Length; i++)
            {
                int order = StreetDepth.Order(bloom.position.y + beds[i].y - .5f) + 1;
                for (int j = -1; j <= 1; j++)
                {
                    var sprite = blossoms[(i + j + 1) % blossoms.Length];
                    if (!sprite) continue;
                    var art = StreetLife.Layer(bloom, "Blossoms", order, sprite);
                    art.transform.localPosition = (Vector3)beds[i] + StreetLife.Grid(j * .9375f, j == 0 ? .25f : 0);
                    if (sprite.rect.width > 24)
                    {
                        art.transform.localPosition = beds[i] + Vector2.up * .25f;
                        break;
                    }
                }
            }
        }
    }
}
