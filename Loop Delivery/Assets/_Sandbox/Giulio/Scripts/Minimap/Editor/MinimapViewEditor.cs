using UnityEditor;

// Graphic's built-in Inspector doesn't show fields added by subclasses.
[CustomEditor(typeof(MinimapView))]
public class MinimapViewEditor : Editor
{
    // The default Inspector exposes all serialized fields, including inherited Graphic settings.
}
