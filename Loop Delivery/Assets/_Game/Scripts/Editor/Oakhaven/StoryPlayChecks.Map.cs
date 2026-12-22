using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using static Oakhaven.EditorTools.RoutePlayChecks;

namespace Oakhaven.EditorTools
{
    /// <summary>
    /// Compare the visible courier to the actual image rect. Using screen transforms
    /// independently of the map projection catches anchoring errors in either chart.
    /// </summary>
    public static partial class StoryPlayChecks
    {
        static void CheckCourier()
        {
            Canvas.ForceUpdateCanvases();
            var markers = Game.canvas.GetComponentsInChildren<RectTransform>()
                .Where(item=>item.name=="CourierSprite").ToArray();
            Check(markers.Length==1,$"Expected one visible courier on {Here}, found {markers.Length}.");
            var marker = markers.Single();
            var art = (RectTransform)marker.parent.parent.parent.Find("Artwork");
            Check(art && art.GetComponent<Image>().sprite == Game.Zone.map.art,"Wrong map image in " + Here);
            Check(marker.GetComponent<Image>().sprite == Times.courier,"Courier portrait missing.");
            Vector2 actual = Rect.PointToNormalized(art.rect,art.InverseTransformPoint(marker.position));
            Vector2 expected = Rect.PointToNormalized(Game.Zone.bounds,Game.player.transform.position);
            float error = ((actual - expected) * Game.Zone.bounds.size).magnitude;
            Check(error<.065f,$"Courier offset by {error:0.000} tiles in {Here}.");
        }

        static void CheckBearing(string point)
        {
            var root = Game.canvas.Find("OakhavenMap");
            var needle = root.Find("CornerMap/CornerRoute/CompassNeedle");
            var edge = root.Find("OffscreenWaypoint/Needle");
            var route = root.Find("CornerMap/CornerChart/Plot/Route").GetComponent<CanvasRenderer>();
            Check(route && !route.cull && route.GetMesh() is { vertexCount: > 0 }, "Missing dashed route on the corner map.");
            Vector2 bearing = (Game.Zone.Find(point).Position-Feet).normalized;
            var distance = root.Find("CornerMap/CornerRoute/Distance").GetComponent<TMPro.TMP_Text>();
            Check(!string.IsNullOrWhiteSpace(distance.text) && distance.text.Contains(" m"),"Missing route distance.");
            Check(Game.map.PinnedId == point && needle.gameObject.activeInHierarchy &&
                edge.gameObject.activeInHierarchy,"Missing pin or waypoint arrow.");
            Check(Vector2.Dot(needle.right,bearing)>.999f && Vector2.Dot(edge.right,bearing)>.999f,
                "The two needles must point to the offscreen bakery.");
            Mark("Courier and artwork aligned. Mini and screen arrows point to " + point);
        }
    }
}
