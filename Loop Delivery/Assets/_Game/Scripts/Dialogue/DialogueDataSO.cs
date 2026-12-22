using System;
using UnityEngine;

// Conversation content only: giving parcels, discovering clues and other effects belong to components.
[CreateAssetMenu(fileName = "NewDialogue", menuName = "Dialogue/Dialogue Data")]
public class DialogueDataSO : ScriptableObject
{
    [Serializable]
    public struct Line
    {
        [Tooltip("Optional character change for this line. Otherwise uses the conversation's Default Speaker.")]
        public DialogueSpeakerSO speakerProfile;
        [Tooltip("Optional title/name override. Empty uses the speaker profile's display name.")]
        public string speaker;
        [Tooltip("Optional expression portrait for this line. Otherwise uses the speaker/default portrait.")]
        public Sprite portraitOverride;
        [TextArea(3, 8)] public string text;
        [Tooltip("Short courier paraphrase shown when predicting a line heard on an earlier morning. Leave empty to use the original line.")]
        [TextArea(1, 3)] public string predictionText;
        [Tooltip("Additional following lines covered by this prediction. Use only when the paraphrase includes their information.")]
        [Min(0)] public int predictionSkipLines;
        [Tooltip("Fresh reply to a successful prediction, shown after the courier's paraphrase.")]
        [TextArea(1, 3)] public string predictionReply;
    }

    public DialogueSpeakerSO defaultSpeaker;
    public Line[] lines = Array.Empty<Line>();

    [Header("Returning to an interrupted conversation")]
    [Tooltip("Spoken by the default speaker on a return visit. Remaining lines continue from where the player left off.")]
    [TextArea(2, 5)] public string returnText;

    [Header("Route button captions")]
    [Tooltip("Leave blank for the usual quest action. This changes only the wording.")]
    public string continueCaption;
    [Tooltip("Overrides the back button on cancellable conversations only.")]
    public string cancelCaption;

    [Tooltip("Optional button on the last line. Leave empty for a normal conversation.")]
    public string optionalActionLabel;

    [Tooltip("Hide the character portrait box completely (useful for pitch-black inner monologues).")]
    public bool hidePortrait;
}
