using System;
using TMPro;
using UnityEngine;

public sealed class KioskTwinsQuest : MonoBehaviour
{
    [SerializeField] private DialogueController dialogue;
    [SerializeField] private NotebookEntryDataSO canalClue;
    [SerializeField] private DialogueSpeakerSO ada;
    [SerializeField] private DialogueSpeakerSO teo;
    [SerializeField, Min(1f)] private float freshnessSeconds = 60f;
    [SerializeField] private GameObject freshnessPanel;
    [SerializeField] private TMP_Text freshnessLabel;
    [SerializeField] private RectTransform freshnessFill;

    private enum Order { None, Espresso, Gelato }

    private Order carried;
    private Order expired;
    private bool espressoDelivered;
    private bool gelatoDelivered;
    private float remaining;
    private DialogueDataSO conversation;

    public bool Completed => espressoDelivered && gelatoDelivered;

    private void Awake()
    {
        conversation = ScriptableObject.CreateInstance<DialogueDataSO>();
        RefreshHud();
    }

    private void OnDestroy() => Destroy(conversation);

    private void Update()
    {
        if (carried == Order.None || GlobalClockManager.Instance == null || !GlobalClockManager.Instance.IsClockRunning)
            return;

        remaining = Mathf.Max(0f, remaining - Time.deltaTime);
        if (remaining <= 0f)
        {
            expired = carried;
            carried = Order.None;
        }
        RefreshHud();
    }

    public void TalkToTwin(bool isAda, GameObject courier)
    {
        if (courier == null || !courier.TryGetComponent(out ParcelInventory parcels))
            return;

        Order outgoing = isAda ? Order.Gelato : Order.Espresso;
        Order incoming = isAda ? Order.Espresso : Order.Gelato;

        if (carried == incoming)
        {
            string thanks = isAda ? "Still hot! You know, Teo used to bring me this before the square got busy."
                : "Still frozen! Tell Ada I wasn't staring at her stall. I was staring at the gelato.";
            bool lastLeg = isAda ? gelatoDelivered : espressoDelivered;
            if (lastLeg)
                thanks += "\n\nHere's our napkin sketch. Look for that sun-and-waves mark at the <b>canal crane at 10:00</b>.";
            Say(isAda, thanks, courier, () => Deliver(incoming, courier));
        }
        else if (carried == outgoing)
        {
            Say(isAda, isAda ? "Teo is at the espresso kiosk on the west side." : "Ada is at the gelato kiosk on the east side.", courier);
        }
        else if (Completed)
        {
            Say(isAda, "Thanks for crossing the square for us. The canal crew lifts that marked load at <b>10:00</b>.", courier);
        }
        else if (parcels.DeliveryCount == 0)
        {
            Say(isAda, "You're Beppe's new courier, right? Make a postal delivery first, then come see me. I have a tiny favour.", courier);
        }
        else if (isAda ? gelatoDelivered : espressoDelivered)
        {
            Say(isAda, isAda ? "Teo still has an espresso for me. He's over on the west side."
                : "Ada still has a gelato for me. She's over on the east side.", courier);
        }
        else
        {
            string offer = isAda ? "<b>Lemon gelato for Teo</b>. He's across the fountain at the espresso kiosk."
                : "My sister Ada never leaves her gelato stand. Would you run <b>this espresso across to her</b>?";
            if (expired == outgoing)
                offer = isAda ? "I scooped a fresh one. Let's give it another try."
                    : "I pulled a fresh espresso. Let's give it another try.";
            Say(isAda, offer, courier, optionalLabel: "Take " + NameOf(outgoing),
                onOptionalAction: () => AcceptOrder(outgoing));
        }
    }

    private void AcceptOrder(Order order)
    {
        carried = order;
        expired = Order.None;
        remaining = freshnessSeconds;
        RefreshHud();
    }

    private void Deliver(Order order, GameObject courier)
    {
        if (order == Order.Espresso) espressoDelivered = true;
        else gelatoDelivered = true;
        carried = Order.None;
        RefreshHud();
        if (Completed && courier.TryGetComponent(out ClueInventory notebook))
            notebook.Discover(canalClue);
    }

    private void Say(bool isAda, string message, GameObject courier, Action completed = null,
        string optionalLabel = null, Action onOptionalAction = null)
    {
        if (dialogue.IsOpen) return;
        DialogueSpeakerSO twin = isAda ? ada : teo;
        string speaker = isAda ? "Ada · Lemon Gelato" : "Teo · Espresso";
        conversation.lines = new[] { new DialogueDataSO.Line { speakerProfile = twin, speaker = speaker, text = message } };
        conversation.optionalActionLabel = optionalLabel;
        dialogue.TryStart(conversation, courier, completed, onOptionalAction);
    }

    private static string NameOf(Order order) => order == Order.Espresso ? "espresso" : "gelato";

    private void RefreshHud()
    {
        freshnessPanel.SetActive(carried != Order.None || expired != Order.None);
        if (carried != Order.None)
        {
            string recipient = carried == Order.Espresso ? "Ada" : "Teo";
            freshnessLabel.text = $"{NameOf(carried)} for {recipient} · {Mathf.CeilToInt(remaining)}s";
            freshnessFill.anchorMax = new Vector2(remaining / freshnessSeconds, 1f);
        }
        else if (expired != Order.None)
        {
            freshnessLabel.text = expired == Order.Espresso ? "Espresso cooled · return to Teo" : "Gelato melted · return to Ada";
            freshnessFill.anchorMax = new Vector2(0f, 1f);
        }
    }
}
