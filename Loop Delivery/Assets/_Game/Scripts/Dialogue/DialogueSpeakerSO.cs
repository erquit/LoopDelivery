using UnityEngine;

// Reuse one profile across a character's conversations. Changing their portrait here
// updates every line that hasn't explicitly overridden it (for expressions, disguises, etc.).
[CreateAssetMenu(fileName = "NewSpeaker", menuName = "Dialogue/Speaker")]
public class DialogueSpeakerSO : ScriptableObject
{
    public string displayName;
    public Sprite portrait;
    [Tooltip("Offset in sprite pixels that centers the visible artwork inside the dialogue frame.")]
    public Vector2 portraitOffset;
}
