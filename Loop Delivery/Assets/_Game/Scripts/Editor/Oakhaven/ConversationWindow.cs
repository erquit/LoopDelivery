using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Oakhaven.EditorTools
{
    public sealed class ConversationWindow : EditorWindow
    {
        const string Root = "Assets/_Game/Data/Oakhaven/";
        const string ExportPath = "Tools/Oakhaven/Story.export.tsv";

        [SerializeField] string selectedKey, search = "";
        [SerializeField] DialogueSpeakerSO filter;
        TownStory story;
        TownSettings settings;
        DialogueSpeakerSO[] cast;
        string[] names;
        SerializedObject editor;
        Vector2 listScroll, pageScroll;
        GUIStyle textStyle;
        bool tips, captions;

        [MenuItem("Tools/Loop Delivery/Conversations")]
        static void Open() => GetWindow<ConversationWindow>("Conversations");

        void OnEnable()
        {
            minSize = new Vector2(740, 410);
            Undo.undoRedoPerformed += Repaint;
            OnProjectChange();
        }

        void OnDisable()
        {
            Undo.undoRedoPerformed -= Repaint;
            editor?.Dispose();
            editor = null;
        }

        void OnProjectChange()
        {
            story = AssetDatabase.LoadAssetAtPath<TownStory>(Root + "Story.asset");
            settings = AssetDatabase.LoadAssetAtPath<TownSettings>(Root + "Route.asset");
            cast = AssetDatabase.FindAssets("t:DialogueSpeakerSO", new[] { Root + "Story/Cast" })
                .Select(id => AssetDatabase.LoadAssetAtPath<DialogueSpeakerSO>(AssetDatabase.GUIDToAssetPath(id)))
                .Where(s => s).OrderBy(s => s.displayName).ToArray();
            names = new[] { "All speakers" }.Concat(cast.Select(s => s.displayName)).ToArray();
            Repaint();
        }

        static DialogueSpeakerSO Speaker(DialogueDataSO data, DialogueDataSO.Line line) =>
            line.speakerProfile ? line.speakerProfile : data.defaultSpeaker;

        static string NameOf(DialogueSpeakerSO speaker) => speaker ? speaker.displayName : "(no speaker)";

        bool Matches(TownStory.SceneText scene)
        {
            var data = scene.dialogue;
            if (filter && (!data || !data.lines.Any(line => Speaker(data, line) == filter))) return false;
            if (string.IsNullOrWhiteSpace(search)) return true;
            bool Has(string value) => value != null && value.IndexOf(search.Trim(), StringComparison.OrdinalIgnoreCase) >= 0;
            return Has(scene.key) || Has(Title(scene.key)) || Has(Context(scene.key)) ||
                (data && (Has(data.returnText) || Has(data.continueCaption) || Has(data.cancelCaption) ||
                    Has(data.optionalActionLabel) || data.lines.Any(line => Has(NameOf(Speaker(data, line))) ||
                    Has(line.text) || Has(line.predictionText) || Has(line.predictionReply))));
        }

        void OnGUI()
        {
            if (!story || story.conversations == null || story.conversations.Length == 0)
            {
                EditorGUILayout.HelpBox("No conversations found in " + Root + "Story.asset", MessageType.Warning);
                if (GUILayout.Button("Reload")) OnProjectChange();
                return;
            }

            bool locked = EditorApplication.isPlayingOrWillChangePlaymode;
            if (locked) EditorGUILayout.HelpBox("Read only during Play Mode. Stop to edit or save.", MessageType.Info);

            var scenes = story.conversations;
            var current = scenes.FirstOrDefault(s => s.key == selectedKey) ?? scenes[0];
            selectedKey = current.key;
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUILayout.VerticalScope(GUILayout.Width(258)))
                {
                    EditorGUI.BeginChangeCheck();
                    GUILayout.Label("Find by speaker, ID or phrase", EditorStyles.boldLabel);
                    search = EditorGUILayout.TextField(search, EditorStyles.toolbarSearchField);
                    int index = EditorGUILayout.Popup(Array.IndexOf(cast, filter) + 1, names);
                    filter = index > 0 ? cast[index - 1] : null;
                    if (EditorGUI.EndChangeCheck()) listScroll = Vector2.zero;
                    var found = scenes.Where(Matches).ToArray();
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        GUILayout.Label($"{found.Length} of {scenes.Length} conversations", EditorStyles.miniLabel);
                        if (GUILayout.Button("Clear", EditorStyles.miniButton, GUILayout.Width(50)))
                        {
                            GUI.FocusControl(null);
                            search = "";
                            filter = null;
                            listScroll = Vector2.zero;
                        }
                    }

                    listScroll = EditorGUILayout.BeginScrollView(listScroll);
                    foreach (var scene in found)
                    {
                        string marker = !scene.dialogue ? "! " : EditorUtility.IsDirty(scene.dialogue) ? "* " : "";
                        var rect = EditorGUILayout.GetControlRect(false, 39);
                        if (current == scene) EditorGUI.DrawRect(rect, new Color(.15f,.52f,.85f,.36f));
                        if (GUI.Button(rect, new GUIContent("", Context(scene.key)), GUIStyle.none) && current != scene)
                        {
                            GUI.FocusControl(null);
                            if (!locked && current.dialogue) AssetDatabase.SaveAssetIfDirty(current.dialogue);
                            selectedKey = scene.key;
                            pageScroll = Vector2.zero;
                            GUIUtility.ExitGUI();
                        }
                        rect.xMin += 6;
                        rect.height = 19;
                        GUI.Label(rect, marker + Title(scene.key), current == scene ? EditorStyles.boldLabel : EditorStyles.label);
                        rect.y += 17;
                        GUI.Label(rect, scene.key, EditorStyles.miniLabel);
                    }
                    EditorGUILayout.EndScrollView();
                }

                using (new EditorGUILayout.VerticalScope())
                {
                    var data = current.dialogue;
                    if (!data)
                    {
                        EditorGUILayout.HelpBox("Missing dialogue for " + current.key, MessageType.Error);
                        return;
                    }
                    using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
                    {
                        GUILayout.Label(current.key, EditorStyles.boldLabel);
                        GUILayout.FlexibleSpace();
                        if (GUILayout.Button("Locate", EditorStyles.toolbarButton))
                        {
                            Selection.activeObject = data;
                            EditorGUIUtility.PingObject(data);
                        }
                        using (new EditorGUI.DisabledScope(locked))
                        {
                            if (GUILayout.Button(new GUIContent("Check", "Check every conversation for missing text, portraits, tokens and Predict ranges"), EditorStyles.toolbarButton))
                            {
                                try { EditorUtility.DisplayDialog("Conversation check",ConversationChecks.Inspect(),"Done"); }
                                catch (Exception ex) { EditorUtility.DisplayDialog("Check this conversation",ex.Message,"Back"); }
                            }
                            if (GUILayout.Button(new GUIContent("Export TSV", "All conversation text to " + ExportPath), EditorStyles.toolbarButton))
                                Export();
                            if (GUILayout.Button("Save", EditorStyles.toolbarButton))
                            {
                                GUI.FocusControl(null);
                                AssetDatabase.SaveAssetIfDirty(data);
                            }
                        }
                    }
                    GUILayout.Label(EditorUtility.IsDirty(data) ? "Unsaved changes  •  Switching conversations saves this asset." :
                        "Saved  •  Editing the dialogue asset directly.", EditorStyles.miniLabel);

                    if (editor == null || editor.targetObject != data)
                    {
                        editor?.Dispose();
                        editor = new SerializedObject(data);
                    }
                    editor.Update();
                    pageScroll = EditorGUILayout.BeginScrollView(pageScroll);
                    GUILayout.Label(Title(current.key), EditorStyles.boldLabel);
                    EditorGUILayout.HelpBox(Context(current.key), MessageType.None);
                    tips = EditorGUILayout.Foldout(tips, "Times, codes and Predict", true);
                    if (tips)
                    {
                        const string tokens = "Fire {fire}   Bridge {up} to {down}   Clock test {cutoff}   Bike {bike}   Gate {gate}";
                        EditorGUILayout.HelpBox(tokens + (settings ? "\n" + settings.Format(tokens) : "") +
                            "\nKeep the braces. The game fills in times and codes. Predict requires every covered line to have been heard on an earlier morning. Check coverage after moving lines.", MessageType.Info);
                    }

                    using (new EditorGUI.DisabledScope(locked))
                    {
                        captions = EditorGUILayout.Foldout(captions,"Button wording and default speaker",true);
                        if (captions)
                        {
                            EditorGUILayout.HelpBox("Leave a caption empty to use the normal action. A caption cannot add a choice to the scene.",MessageType.None);
                            EditorGUILayout.PropertyField(editor.FindProperty("defaultSpeaker"));
                            EditorGUILayout.PropertyField(editor.FindProperty("continueCaption"),new GUIContent("E   Last action"));
                            EditorGUILayout.PropertyField(editor.FindProperty("cancelCaption"),new GUIContent("Esc   Back"));
                            EditorGUILayout.PropertyField(editor.FindProperty("optionalActionLabel"),new GUIContent("Enter   Alternative"));
                        }
                        var reminder = editor.FindProperty("returnText");
                        string caption = string.IsNullOrEmpty(reminder.stringValue) ?
                            "Return line (optional)" : "Return line   /   " + NameOf(data.defaultSpeaker);
                        reminder.isExpanded = EditorGUILayout.Foldout(reminder.isExpanded,caption,true);
                        if (reminder.isExpanded)
                        {
                            EditorGUILayout.HelpBox("When this same offer is reopened, the reminder replaces the last line the player saw. Unread lines follow. A new quest state uses its own conversation.",MessageType.None);
                            TextArea(reminder);
                        }
                        var lines = editor.FindProperty("lines");
                        for (int i = 0; i < lines.arraySize; i++)
                            DrawLine(lines, i, data.defaultSpeaker);
                        if (GUILayout.Button("+ Add line", GUILayout.Height(26)))
                        {
                            lines.arraySize++;
                            // Unity duplicates the last element when growing a serialized array.
                            var added = lines.GetArrayElementAtIndex(lines.arraySize - 1);
                            added.boxedValue = new DialogueDataSO.Line { speakerProfile = data.defaultSpeaker };
                            added.isExpanded = false;
                            ApplyStructure();
                        }
                    }
                    EditorGUILayout.EndScrollView();
                    if (!locked) editor.ApplyModifiedProperties();
                }
            }
        }

        void ApplyStructure()
        {
            GUI.FocusControl(null);
            editor.ApplyModifiedProperties();
            GUIUtility.ExitGUI();
        }

        void DrawLine(SerializedProperty lines, int i, DialogueSpeakerSO fallback)
        {
            var line = lines.GetArrayElementAtIndex(i);
            var speaker = line.FindPropertyRelative("speakerProfile");
            var profile = speaker.objectReferenceValue as DialogueSpeakerSO;
            int remaining = lines.arraySize - i - 1;

            using var card = new EditorGUILayout.VerticalScope(EditorStyles.helpBox);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label((i + 1).ToString("00"), EditorStyles.boldLabel, GUILayout.Width(24));
                names[0] = "Default (" + NameOf(fallback) + ")";
                int index = profile ? Array.IndexOf(cast, profile) + 1 : 0;
                if (profile && index == 0)
                    EditorGUILayout.PropertyField(speaker, GUIContent.none);
                else
                {
                    int choice = EditorGUILayout.Popup(index, names);
                    if (choice != index) speaker.objectReferenceValue = choice == 0 ? null : cast[choice - 1];
                }
                names[0] = "All speakers";
                using (new EditorGUI.DisabledScope(i == 0))
                    if (GUILayout.Button("Up", EditorStyles.miniButton, GUILayout.Width(36)))
                    {
                        lines.MoveArrayElement(i, i - 1);
                        ApplyStructure();
                    }
                using (new EditorGUI.DisabledScope(remaining == 0))
                    if (GUILayout.Button("Down", EditorStyles.miniButton, GUILayout.Width(48)))
                    {
                        lines.MoveArrayElement(i, i + 1);
                        ApplyStructure();
                    }
                using (new EditorGUI.DisabledScope(lines.arraySize == 1))
                    if (GUILayout.Button("Remove", EditorStyles.miniButton, GUILayout.Width(62)))
                    {
                        lines.DeleteArrayElementAtIndex(i);
                        ApplyStructure();
                    }
            }
            var body = line.FindPropertyRelative("text");
            TextArea(body);
            if (string.IsNullOrWhiteSpace(body.stringValue))
                EditorGUILayout.HelpBox("This line has no text.", MessageType.Warning);
            var predict = line.FindPropertyRelative("predictionText");
            var reply = line.FindPropertyRelative("predictionReply");
            var skip = line.FindPropertyRelative("predictionSkipLines");
            line.isExpanded = EditorGUILayout.Foldout(line.isExpanded,
                string.IsNullOrWhiteSpace(predict.stringValue) ? "Predict" : $"Predict  •  {1L + skip.intValue} line(s)", true);
            if (line.isExpanded)
            {
                GUILayout.Label("Courier paraphrase (leave empty to disable)", EditorStyles.miniLabel);
                TextArea(predict);
                GUILayout.Label("Speaker's reply (optional)", EditorStyles.miniLabel);
                TextArea(reply);
                EditorGUILayout.PropertyField(skip, new GUIContent("Additional lines"));
                for (int j = 0; j <= Math.Min(remaining, skip.intValue); j++)
                {
                    var text = lines.GetArrayElementAtIndex(i + j).FindPropertyRelative("text").stringValue;
                    GUILayout.Label($"{i + j + 1}. " + (settings ? settings.Format(text) : text), EditorStyles.wordWrappedMiniLabel);
                }
            }
            if (skip.intValue < 0 || skip.intValue > remaining)
                EditorGUILayout.HelpBox($"Predict can cover 0 to {remaining} additional lines here.", MessageType.Warning);
            else if (string.IsNullOrWhiteSpace(predict.stringValue) && (skip.intValue != 0 || !string.IsNullOrEmpty(reply.stringValue)))
                EditorGUILayout.HelpBox("Add a paraphrase to use this reply or skip count.", MessageType.Warning);
        }

        void TextArea(SerializedProperty field)
        {
            textStyle ??= new GUIStyle(EditorStyles.textArea) { wordWrap = true };
            EditorGUI.BeginChangeCheck();
            string value = EditorGUILayout.TextArea(field.stringValue, textStyle, GUILayout.MinHeight(42));
            if (EditorGUI.EndChangeCheck()) field.stringValue = value;
            if (settings && value.Contains("{")) GUILayout.Label(settings.Format(value), EditorStyles.wordWrappedMiniLabel);
        }

        void Export()
        {
            static string Escape(string value) => (value ?? "").Replace("\\", "\\\\").Replace("\r", "\\r")
                .Replace("\n", "\\n").Replace("\t", "\\t");
            var output = new StringBuilder("id\tspeaker\ttext\tprediction\treply\tskip\treturn\tcontinue\tcancel\talternative\tdefaultSpeaker\n");
            foreach (var scene in story.conversations)
            {
                if (!scene.dialogue)
                {
                    ShowNotification(new GUIContent("Export cancelled. Missing " + scene.key));
                    return;
                }
                var clip = scene.dialogue;
                foreach (var line in clip.lines)
                    output.AppendLine(string.Join("\t", Escape(scene.key), Escape(NameOf(Speaker(scene.dialogue, line))),
                        Escape(line.text), Escape(line.predictionText), Escape(line.predictionReply), line.predictionSkipLines.ToString(),
                        Escape(clip.returnText), Escape(clip.continueCaption), Escape(clip.cancelCaption), Escape(clip.optionalActionLabel),
                        Escape(NameOf(clip.defaultSpeaker))));
            }
            try
            {
                File.WriteAllText(ExportPath, output.ToString(), new UTF8Encoding(false));
                ShowNotification(new GUIContent("Exported " + ExportPath));
            }
            catch (Exception ex) { EditorUtility.DisplayDialog("Export failed", ex.Message, "OK"); }
        }

        static string Title(string key) => string.Join(" / ", key.Split('.').Select(part => part switch
        {
            "wed" => "Wednesday",
            "wake" => "Waking up",
            "again" => "Return visit",
            "none" => "No parcel",
            "noneAgain" => "Still no parcel",
            "office" => "Post office",
            "parcel" => "Parcel #0000",
            "board" => "Skateboard",
            "lastchance" => "Final warning",
            "sit" => "Take a break",
            "console" => "Signed receipt",
            _ => ObjectNames.NicifyVariableName(part)
        }));

        static string Context(string key) => key switch
        {
            "opening" => "At closing time, the courier examines the torn label.",
            "briefing" => "Beppe hands out the morning deliveries.",
            "office.wall" => "Read the Wall of Shame at the right side of the post office counter after dawn.",
            "wake.first" => "The first morning after closing up.",
            "wake.fire" => "At dawn after the bakery fire.",
            "wake.roll" => "At dawn after saving the oven.",
            "wake.docks" => "At dawn with a lead about the cargo boxes.",
            "wake.vera" => "At dawn with a lead about Meridian House.",
            "wake.tower" => "At dawn once Arthur's address is known.",
            "wake.loop" => "On waking to another Tuesday.",
            "office.done" or "office.doneAgain" => "At Beppe's counter with four signatures. The repeat follows a postponed finish.",
            "office.light" or "office.lightAgain" => "Beppe offers the other parcels on the run to Arthur.",
            "office.last" or "office.empty" => "Checking back with Beppe after collecting the parcels.",
            "office.again" or "office.repeat" => "Checking in with Beppe on another Tuesday or returning to the counter.",
            "board.held" or "board.returned" => "Checking Lost & Found after borrowing or returning Nico's board.",
            "board.borrow" or "board.retry" => "Asking to borrow the board after learning its description, including a second offer.",
            "board.unknown" or "board.hint" => "At Lost & Found before identifying the owner.",
            "parcel.look" or "parcel.again" => "Examining the mystery parcel while its destination is unknown.",
            "parcel.claim" or "parcel.held" => "At the depot to claim Arthur's parcel or check that it is in the bag.",
            "bike.locked" or "bike.hint" => "Checking the bike before learning Gino's code.",
            "bike.unlock" or "bike.taken" => "Using the saved code or checking the bike after unlocking it.",
            "rosa.early" or "rosa.safe" => "At the bakery for an on-time delivery or a visit after saving the oven.",
            "rosa.late" or "rosa.after" => "Delivering or checking back after the fire.",
            "rosa.none" => "Visiting the bakery without the valve.",
            "rosa.offer" or "rosa.roll" or "rosa.retry" or "rosa.ate" => "Returning for the promised roll, asking again or checking back after eating it.",
            "ivo.nico" => "At the bookshop after Nico delivers the maps.",
            "ivo" or "ivo.again" or "ivo.none" => "At the bookshop for the maps delivery, a repeat visit or a visit without maps.",
            "marta" or "marta.again" or "marta.none" => "At Town Hall for the date wheel, a repeat visit or a visit without the wheel.",
            "nico.intro" or "nico.again" => "Talking to Nico about the missing board.",
            "nico.bearings" or "nico.fixed" or "nico.back" => "Giving Nico the bearings or checking on the repaired board.",
            "nico.return" or "nico.returnAgain" or "nico.keep" => "Talking to Nico while carrying his board, including another chance to hand it over.",
            "nico.offer" or "nico.offerAgain" => "Nico offers to deliver Ivo's maps, including a second offer.",
            "nico.signed" or "nico.sent" => "Nico reports on the bookshop delivery.",
            "fountain" or "fountain.again" => "Examining the fountain on Tuesday, first look or repeat.",
            "bridge.closed" => "Trying to cross while the bridge is raised.",
            "bridge" or "bridge.again" or "fisherman" or "fisherman.again" => "Learning or checking the drawbridge timetable.",
            "gino.none" or "gino.noneAgain" => "Visiting Gino without the fishing reel.",
            "gino.reel" => "Giving Gino his reel and learning about his brother.",
            "gino.wait" or "gino.photo" or "gino.again" => "Checking back with Gino before, during or after returning the signed photo.",
            "photo" or "photo.old" => "Examining the brothers' photograph before or after it is signed.",
            "thermos" => "Inspecting the lunch thermos.",
            "clipboard" or "clipboard.again" => "Reading the shipping clipboard for the Meridian House clue.",
            "gate.locked" or "gate.hint" => "At the ivy gate without the code.",
            "gate.open" or "gate.ready" => "Entering the code or returning to the unlocked gate.",
            "tower.late" or "tower.again" => "At the clock tower after the delivery deadline.",
            "tower.hours" or "tower.no" => "Checking the tower notice or arriving without the parcel.",
            "arthur.wait" or "arthur.hint" => "Visiting Arthur without the mainspring.",
            "arthur.deliver" or "arthur.spring" or "arthur.switch" => "In the workshop during delivery, repair or the reminder to use the switch.",
            "console" => "Reading Arthur's signed receipt at the console.",
            "lastchance" => "A reminder about Arthur's clock test.",
            "night" or "sit" => "Waiting for midnight.",
            "wed.midnight" => "The clock reaches Wednesday.",
            "wed.choice" or "wed.predict" or "wed.normal" or "wed.offer" => "Wednesday's briefing with Beppe and the choice to anticipate his instructions.",
            "wed.street" or "wed.board" or "wed.ledger" or "wed.clock" or "parcel.wed" or "photo.wed" =>
                "Wednesday exploration after the loop ends.",
            _ when key.StartsWith("wed.") => key.EndsWith(".again")
                ? "Returning to this person or place on Wednesday." : "First visit to this person or place on Wednesday.",
            _ when key.StartsWith("teo.") || key.StartsWith("ada.") =>
                "The twins' errand. Early visits lead to coffee for Ada, gelato for Teo and thanks on return.",
            _ when key.StartsWith("simo.") =>
                "At the truck. Simo asks about Gino, signs the photo over lunch and points to the clipboard.",
            _ when key.StartsWith("vera.") || key.StartsWith("elia.") || key.StartsWith("marco.") =>
                "The Old Town exchange. Bring seeds to Elia, paint to Marco and tools to Vera to see the ledger.",
            _ => "Check the route for this conversation's trigger."
        };
    }
}
