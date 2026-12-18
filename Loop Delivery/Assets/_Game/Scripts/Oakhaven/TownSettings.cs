using TMPro;
using UnityEngine;

namespace Oakhaven
{
    [CreateAssetMenu(menuName = "Loop Delivery/Route settings")]
    public sealed class TownSettings : ScriptableObject
    {
        [Header("Street speeds in tiles per second")]
        [Min(.1f)] public float walk = 2.85f;
        [Min(.1f)] public float skate = 4f;
        [Min(.1f)] public float cycle = 5.25f;
        [Header("Tuesday clock • minutes since midnight")]
        [Min(.1f)] public float gameMinutesPerSecond = 1.14f;
        [Range(0, 1439)] public int start = 420;
        [Range(0, 1439)] public int fire = 450;
        [Range(0, 1439)] public int bridgeUp = 495;
        [Range(0, 1439)] public int bridgeDown = 525;
        [Range(0, 1439)] public int towerCutoff = 540;
        [Range(1, 120)] public int waitMinutes = 30;
        [Header("Notebook codes")]
        [Range(1000,9999)] public int bikeCode = 1956;
        [Range(1000,9999)] public int gateCode = 2417;
        [Header("Travel")]
        [Range(0f, 1f)] public float fadeSeconds = .16f;
        [Range(.5f,5f)] public float rewindSeconds = 1.65f;
        [Range(1f,6f)] public float midnightSeconds = 2.8f;
        [Range(.35f,4f)] public float sunriseSeconds = 1.25f;
        [Min(128)] public int cameraReferenceHeight = 250;
        [Header("Typography and paper")]
        public TMP_FontAsset body, heading;
        public Sprite paper, courier;
        public TownMapPage[] pages;
        public Sprite[] icons;

        public Sprite Icon(string key)
        {
            foreach (var icon in icons)
                if (icon && icon.name == key) return icon;
            return null;
        }

        public bool BridgeRaised(int minute) => minute >= bridgeUp && minute < bridgeDown;
        public string Format(string line) => string.IsNullOrEmpty(line) ? "" :
            line.Replace("{fire}", TimeText(fire)).Replace("{up}", TimeText(bridgeUp))
                .Replace("{down}", TimeText(bridgeDown)).Replace("{cutoff}", TimeText(towerCutoff))
                .Replace("{gate}", gateCode.ToString("0000")).Replace("{bike}", bikeCode.ToString("0000"));
        public static string TimeText(int minute) => $"{(minute / 60) % 24:00}:{minute % 60:00}";
    }
}
