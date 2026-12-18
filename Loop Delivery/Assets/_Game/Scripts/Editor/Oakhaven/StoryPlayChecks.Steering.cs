using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using static Oakhaven.EditorTools.RoutePlayChecks;

namespace Oakhaven.EditorTools
{
    /// <summary>
    /// Physical route driver. Only keyboard input goes to the character controller. The
    /// courier's Rigidbody2D and the game's own clock determine when each stop is reached.
    /// </summary>
    public static partial class StoryPlayChecks
    {
        static float runStart, readingRate, readSeconds, distance;
        static int wordsRead;
        static Vector2 Feet => Game.player.transform.position;
        static float Real => Time.realtimeSinceStartup;
        static string Elapsed => TimeSpan.FromSeconds(Real-runStart).ToString(@"mm\:ss");
        static float Pace => Game.player.Cycling ? Times.cycle : Game.player.Skating ? Times.skate : Times.walk;
        static void Trace(string message) => Mark(Elapsed + " elapsed   " + message);

        static Vector2[] Directions(TownPoint point)
        {
            var capsule = Game.player.GetComponent<CapsuleCollider2D>();
            var scale = (Vector2)capsule.transform.lossyScale;
            foreach (float margin in new[]{.38f,.16f,0f})
            {
                var map = new WalkGrid(Game.Zone,capsule.size*scale + Vector2.one*margin,capsule.offset*scale);
                map.Explore(Feet);
                var path = map.Path(point,true);
                if (path.Length > 0) return path;
            }
            return Array.Empty<Vector2>();
        }

        static void Steer(Vector2Int axes)
        {
            var horizontal = axes.x < 0 ? Key.A : Key.D;
            var vertical = axes.y < 0 ? Key.S : Key.W;
            var state = axes.x == 0 ? axes.y == 0 ? new KeyboardState() : new KeyboardState(vertical) :
                axes.y == 0 ? new KeyboardState(horizontal) : new KeyboardState(horizontal,vertical);
            InputSystem.QueueStateEvent(Keyboard.current,state);
        }

        static IEnumerator CrossWhenOpen()
        {
            if (Game.Target?.id is "BridgeWest" or "BridgeEast")
            {
                yield return KeyPress(Key.E);
                yield return Read();
            }
            Trace("Bridge raised. Wait in the notebook.");
            yield return KeyPress(Key.Tab);
            yield return KeyPress(Key.W);
            yield return KeyPress(Key.E);
            yield return null;
            Check(!d.BookOpen && !Game.Zone.raisedBridge.enabled,"Bridge still raised after waiting.");
        }

        static IEnumerator Walk(string id)
        {
            if (soundOnly)
            {
                Go(id);
                yield return null;
                Trace("Approach " + id);
                yield break;
            }
            TownPoint stop = Game.Zone.Find(id);
            Check(stop != null,"No point named " + id);
            float began = Real;
            var last = Feet;
            float leg = 0;
            for (int attempt=0; attempt<6 && Game.Target != stop; attempt++)
            {
                var path = Directions(stop);
                if (path.Length == 0 && Game.Zone.raisedBridge && Game.Zone.raisedBridge.enabled)
                {
                    yield return CrossWhenOpen();
                    continue;
                }
                Check(path.Length > 0,$"No path for {id} from {Feet}.");
                int waypoint = path.Length > 1 ? 1 : 0;
                var before = Vector2Int.zero;
                float progress = Real;
                bool bridge = Game.Zone.raisedBridge && Game.Zone.raisedBridge.enabled;
                while (Game.Target != stop && waypoint < path.Length)
                {
                    var current = Feet;
                    float moved = Vector2.Distance(last,current);
                    last = current;
                    if (moved < 1.5f) leg += moved;
                    if (Game.Zone.raisedBridge && bridge != Game.Zone.raisedBridge.enabled) break;
                    float radius = Mathf.Clamp(Pace * Mathf.Max(.024f, Time.unscaledDeltaTime) * 1.23f,.13f,.29f);
                    if (Vector2.Distance(path[waypoint],current) < radius)
                    {
                        waypoint++;
                        progress = Real;
                        continue;
                    }
                    if (Real-progress > 1.2f) break;
                    var aim = path[waypoint] - current;
                    var dir = new Vector2Int(Mathf.Abs(aim.x) < radius*.7f ? 0 : Math.Sign(aim.x),
                        Mathf.Abs(aim.y) < radius*.7f ? 0 : Math.Sign(aim.y));
                    if (dir != before) Steer(dir);
                    before = dir;
                    yield return null;
                }
                Steer(Vector2Int.zero);
                yield return null;
                yield return null;
                leg += Vector2.Distance(last,Feet);
                last = Feet;
            }
            Check(Game.Target == stop,$"Steering stopped at {Feet} en route to {id} {stop.Position} (target {Game.Target?.id}).");
            distance += leg;
            string mode = Game.player.Cycling ? "bike" : Game.player.Skating ? "skate" : "walk";
            Trace($"{mode} {leg:0.0} tiles in {Real-began:0.0} s → {id}");
        }

        static IEnumerator ReadLine()
        {
            int words = (Talk.VisibleText ?? "").Split(new[]{' ','\n','\t'},StringSplitOptions.RemoveEmptyEntries).Length;
            wordsRead += words;
            if (readingRate <= 0) yield break;
            float seconds = words * 60f / readingRate + .65f;
            readSeconds += seconds;
            yield return new WaitForSecondsRealtime(seconds);
        }

        static IEnumerator Read(string stopAt = null)
        {
            float timeout = Real + 22;
            while (Game.Travelling || d.Sequencing)
            {
                if (Real > timeout) throw new TimeoutException("Timed out in " + Talk.Conversation);
                if (Talk.IsOpen)
                {
                    if (Talk.Conversation == stopAt) yield break;
                    yield return ReadLine();
                    yield return KeyPress(Key.E);
                    timeout = Real + 22;
                }
                else yield return null;
            }
            yield return null;
            Check(string.IsNullOrEmpty(stopAt),"Missing dialogue " + stopAt);
            Check(!Game.Occupied && !Talk.IsOpen,"Control was not returned after a conversation.");
        }

        static IEnumerator Visit(string id, string first = null, string destination = null)
        {
            yield return Walk(id);
            yield return KeyPress(Key.E);
            if (first != null)
            {
                yield return Until(()=>Talk.IsOpen,first,3);
                Check(Talk.Conversation == first,$"Expected {first} on {id}. Found {Talk.Conversation}.");
            }
            yield return Read();
            if (destination == null) yield break;
            Check(Here==destination,"Could not travel via " + id);
            visits.Add(Here);
            CheckCourier();
            Check(sound.District.scene == Here && UnityEngine.Object.FindObjectsByType<AudioListener>(
                FindObjectsSortMode.None).Length == 1,"Missing or duplicate listener in " + Here);
        }

        static IEnumerator Street(string id,string scene) => Visit(id,null,scene);
    }
}
