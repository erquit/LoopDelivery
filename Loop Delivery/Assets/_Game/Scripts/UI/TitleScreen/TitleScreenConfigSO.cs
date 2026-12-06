using System;
using UnityEngine;

[CreateAssetMenu(fileName = "TitleScreenConfig", menuName = "Loop Delivery/Title Screen Config")]
public class TitleScreenConfigSO : ScriptableObject
{
    [Serializable]
    public struct CreditEntry
    {
        public string memberName;
        public string roleTag;
    }

    [Header("Branding")]
    public string gameTitle = "LOOP DELIVERY";
    public string subtitle = "OAKHAVEN EXPRESS  •  07:00 — 00:00";
    public string versionFooter = "PROTOTYPE BUILD  •  DISTRICT 01";

    [Header("Credits (editable in Inspector)")]
    public CreditEntry[] credits =
    {
        new CreditEntry { memberName = "Andrii Lushchan", roleTag = "Team Leader / Developer" },
        new CreditEntry { memberName = "Bogdan Prunescu", roleTag = "Developer" },
        new CreditEntry { memberName = "Elif Tellal", roleTag = "Designer" },
        new CreditEntry { memberName = "Gabriele Bovo", roleTag = "Developer" },
        new CreditEntry { memberName = "Xiangyu Zhang", roleTag = "Developer" }
    };
    public string creditsFooter = "Videogame Design and Programming  •  Politecnico di Milano";

    [Header("Navigation")]
    [Tooltip("Scene name in Build Settings to load when clicking Start Game.")]
    public string gameplaySceneName = "Main";

    [Header("Background Artwork (swap anytime)")]
    public Sprite backgroundSprite;
    public Color backgroundTint = Color.white;

    [Header("Audio — SFX")]
    public AudioClip hoverSfx;
    public AudioClip clickSfx;
    public AudioClip startGameSfx;
    [Range(0f, 1f)] public float sfxVolume = 0.7f;

    [Header("Audio — Background Music")]
    [Tooltip("Looping title screen soundtrack (continues seamlessly into daytime gameplay).")]
    public AudioClip titleMusicClip;
    [Range(0f, 1f)] public float musicVolume = 0.2f;
    [Tooltip("Volume multiplier while transitioning from Title Screen into Main scene.")]
    [Range(0.1f, 1f)] public float transitionDuckFactor = 0.4f;

    [Header("Transitions")]
    [Min(0f)] public float fadeInDuration = 0.45f;
    [Min(0f)] public float fadeOutDuration = 0.35f;
}
