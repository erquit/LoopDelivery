using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using static Oakhaven.EditorTools.TownBuilder;

namespace Oakhaven.EditorTools
{
    /// <summary>Checks the assets actually loaded by Play Mode, including edits made after authoring.</summary>
    public static class ConversationChecks
    {
        static void Check(bool ok,string message)
        {
            if (!ok) throw new InvalidDataException(message);
        }

        public static string Inspect(bool exerciseEditor = false)
        {
            var library = AssetDatabase.LoadAssetAtPath<TownStory>(Data + "Story.asset");
            var route = AssetDatabase.LoadAssetAtPath<TownSettings>(Data + "Route.asset");
            Check(library && route,"Missing route or story asset.");
            var keys = new HashSet<string>();
            int lines = 0, reminders = 0, predictions = 0;
            void Prose(string text, string id)
            {
                if (string.IsNullOrEmpty(text)) return;
                Check(!Regex.IsMatch(route.Format(text), @"\{[^}]*\}"),id + " has an unknown placeholder.");
                Check(Regex.Matches(text,"<b>").Count == Regex.Matches(text,"</b>").Count,id + " has an unbalanced bold tag.");
            }
            foreach (var scene in library.conversations)
            {
                Check(!string.IsNullOrEmpty(scene.key) && keys.Add(scene.key),"Duplicate or empty key " + scene.key);
                var clip = scene.dialogue;
                Check(clip && clip.defaultSpeaker && clip.lines.Length > 0,"No text or default speaker in " + scene.key);
                if (!string.IsNullOrEmpty(clip.returnText)) reminders++;
                Prose(clip.returnText,scene.key);
                for (int i = 0; i < clip.lines.Length; i++)
                {
                    var line = clip.lines[i];
                    string name = scene.key + " #" + (i+1);
                    var speaker = line.speakerProfile ? line.speakerProfile : clip.defaultSpeaker;
                    Check(speaker && !string.IsNullOrEmpty(speaker.displayName) && speaker.portrait, name + " needs a speaker and portrait.");
                    Check(!string.IsNullOrWhiteSpace(line.text),name + " is blank.");
                    Prose(line.text,name);
                    Prose(line.predictionText,name);
                    Prose(line.predictionReply,name);
                    lines++;
                    if (!string.IsNullOrWhiteSpace(line.predictionText)) predictions++;
                    else Check(line.predictionSkipLines == 0 && string.IsNullOrEmpty(line.predictionReply),name + " needs a Predict paraphrase.");
                    Check(line.predictionSkipLines >= 0 && i + line.predictionSkipLines < clip.lines.Length,name + " skips past the end.");
                }
            }
            foreach (var fact in library.memories)
            {
                Check(fact.entry && route.Icon(fact.icon),"Missing discovery or icon " + fact.id);
                Prose(fact.entry.entryTitle,fact.id.ToString());
                Prose(fact.entry.entryDescription,fact.id.ToString());
            }
            foreach (var parcel in library.shipments)
                Check(parcel.parcel && parcel.parcel.destination && route.Icon(parcel.item.ToString()),"Missing parcel " + parcel.item);
            if (exerciseEditor) ExerciseEdit(library.Talk("rosa.early"));
            string result = $"PASS   {keys.Count} conversations, {lines} lines, {reminders} return lines, {predictions} Predict shortcuts. " +
                $"{library.memories.Length} discoveries and {library.shipments.Length} parcels." +
                (exerciseEditor ? "\nPASS   Unity menu, edit, save, reimport, reorder and undo on an isolated copy. The source asset stayed unchanged." : "");
            if (exerciseEditor)
            {
                Directory.CreateDirectory(RouteAudit.Evidence);
                File.WriteAllText(RouteAudit.Evidence + "Conversations.txt",result);
            }
            return result;
        }

        // Exercise the same SerializedObject bindings as the window without touching a writer's changes.
        static void ExerciseEdit(DialogueDataSO source)
        {
            CheckClean();
            Check(EditorApplication.ExecuteMenuItem("Tools/Loop Delivery/Conversations"),"Conversations menu unavailable.");
            string path = AssetDatabase.GenerateUniqueAssetPath(Data + "ConversationCheck.asset");
            string original = EditorJsonUtility.ToJson(source);
            var copy = UnityEngine.Object.Instantiate(source);
            AssetDatabase.CreateAsset(copy,path);
            Undo.IncrementCurrentGroup();
            int ownGroup = Undo.GetCurrentGroup();
            try
            {
                using (var serialized = new SerializedObject(copy))
                {
                    var array = serialized.FindProperty("lines");
                    array.GetArrayElementAtIndex(0).FindPropertyRelative("text").stringValue = "An edited line";
                    array.GetArrayElementAtIndex(0).FindPropertyRelative("predictionReply").stringValue = "A fresh reply";
                    serialized.FindProperty("returnText").stringValue = "A different reminder";
                    serialized.ApplyModifiedProperties();
                }
                AssetDatabase.SaveAssetIfDirty(copy);
                AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);
                var reading = AssetDatabase.LoadAssetAtPath<DialogueDataSO>(path);
                Check(reading.lines[0].text == "An edited line" && reading.returnText == "A different reminder" &&
                    reading.lines[0].predictionReply == "A fresh reply","Edited text was not retained.");
                Undo.IncrementCurrentGroup();
                int reorder = Undo.GetCurrentGroup();
                using (var serialized = new SerializedObject(reading))
                {
                    var array = serialized.FindProperty("lines");
                    array.MoveArrayElement(0,1);
                    array.arraySize++;
                    array.GetArrayElementAtIndex(array.arraySize-1).boxedValue =
                        new DialogueDataSO.Line { text = "New line", speakerProfile = reading.defaultSpeaker };
                    serialized.ApplyModifiedProperties();
                }
                Check(reading.lines[1].text == "An edited line" && reading.lines[^1].text == "New line","Reorder or add failed.");
                Undo.FlushUndoRecordObjects();
                Undo.RevertAllDownToGroup(reorder);
                Check(reading.lines[0].text == "An edited line" && reading.lines.Length == source.lines.Length,"Undo failed.");
                Check(original == EditorJsonUtility.ToJson(source),"The original changed during testing.");
            }
            finally
            {
                Undo.RevertAllDownToGroup(ownGroup);
                AssetDatabase.DeleteAsset(path);
            }
        }
    }
}
