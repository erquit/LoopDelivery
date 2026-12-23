using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using static Oakhaven.PaperUI;

namespace Oakhaven
{
    /// <summary>Three stable control positions. New or unremembered dialogue always waits for E.</summary>
    internal sealed class StreetDialogue
    {
        readonly TownSettings theme;
        readonly RectTransform root, paper;
        readonly TextMeshProUGUI title, words, count;
        readonly UnityEngine.UI.Image portrait;
        readonly TextMeshProUGUI cancel, alternate, next;
        readonly GameObject forecast;
        public string VisibleText => words.text;

        public StreetDialogue(RectTransform canvas, TownSettings settings, DialogueController controller)
        {
            theme = settings;
            var ui = new PaperUI(settings);
            root = Box(canvas, "Conversation", 0, 0, 0, 0, Mid);
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            Paint(root, new Color32(16, 29, 34, 41)).raycastTarget = true;
            paper = ui.Card(root, "Correspondence", 0, -25, 968, 207, Bottom);
            Strip(paper, "Header", 2, 2, 964, 42, Pine);
            Strip(paper, "Red edge", 2, 2, 7, 42, Red);
            title = ui.Label(paper, "Name", 25, 3, 560, 38, "", 34, Cream, true);
            count = ui.Label(paper, "Line", 831, 5, 116, 35, "", 18, Gold, false, TextAlignmentOptions.MidlineRight);
            var ribbon = Strip(paper, "From memory", 637, 10, 178, 26, Gold);
            ui.Label(ribbon, "Caption", 0, -1, 178, 26, "FROM MEMORY", 22, Ink, true, TextAlignmentOptions.Center);
            forecast = ribbon.gameObject;
            Strip(paper, "Portrait border", 20, 54, 91, 91, Rule);
            var inset = Strip(paper, "Portrait inset", 22, 56, 87, 87, new Color32(232,215,169,255));
            portrait = Paint(Box(inset, "Portrait", 0, 0, 81, 81, Mid), Color.white);
            portrait.preserveAspect = true;
            words = ui.Label(paper, "Letter", 134, 47, 810, 100, "", 23, Ink, false, TextAlignmentOptions.MidlineLeft, true);
            words.enableAutoSizing = true;
            words.fontSizeMin = 18;
            words.fontSizeMax = 23;
            Strip(paper, "Rule", 20, 154, 928, 1, Rule);
            cancel = Command(ui,22,"Esc",controller.Cancel,Ink,Cream);
            alternate = Command(ui,365,"Enter",controller.ChooseOptionalAction,Red,Cream);
            next = Command(ui,705,"E",controller.Continue,Pine,Cream);
            Hide();
        }

        TextMeshProUGUI Command(PaperUI ui, int x, string key, Action action, Color ink, Color text)
        {
            var bar = Strip(paper, key, x, 161, 240, 37, ink);
            bar.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;
            bar.gameObject.AddComponent<StreetPress>().click = action;
            var label = ui.Label(bar,"Key and action",4,0,232,36,"",19,text,false,TextAlignmentOptions.Center);
            label.enableAutoSizing = true;
            label.fontSizeMin = 14;
            label.fontSizeMax = 19;
            return label;
        }

        static void SetKey(TMP_Text t, string key, string command)
        {
            t.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(command));
            t.text = "<b>" + key + "</b>   " + command;
        }

        public void Show(DialogueSpeakerSO profile, string line, int index, int total,
            string go, string back, string other, bool prediction)
        {
            root.gameObject.SetActive(true);
            root.SetAsLastSibling();
            paper.localScale = Vector3.one * Mathf.Min(1f,(root.rect.width - 30) / 968f,root.rect.height / 290f);
            if (paper.localScale.x < .1f) paper.localScale = Vector3.one;
            title.text = profile.displayName;
            words.text = theme.Format(line);
            count.text = total > 1 ? $"{index} / {total}" : "";
            portrait.sprite = profile.portrait;
            // PreserveAspect fits the entire frame, including empty rows above NPCs.
            var rect = portrait.rectTransform;
            var size = portrait.sprite ? portrait.sprite.rect.size : Vector2.one;
            rect.anchoredPosition = profile.portraitOffset *
                Mathf.Min(rect.rect.width / size.x, rect.rect.height / size.y);
            forecast.SetActive(prediction);
            SetKey(cancel, "Esc",back);
            SetKey(alternate, "Enter",other);
            SetKey(next, "E",go);
        }

        public void Hide() => root.gameObject.SetActive(false);
    }

    // Receive deliberate clicks without stealing keyboard focus from the player's action map.
    internal sealed class StreetPress : MonoBehaviour, IPointerClickHandler
    {
        public Action click;
        public void OnPointerClick(PointerEventData e)
        {
            if (e.button == PointerEventData.InputButton.Left) click?.Invoke();
        }
    }
}
