using Oakhaven;
using UnityEngine;

// Route conversations use the original line cursor, event hooks and CourierMemory.
// Choice results are consumed by the quest coroutine only after the presentation closes.
public partial class DialogueController
{
    StreetDialogue routeView;
    string actionLabel, cancelLabel, alternativeLabel;
    bool predictedReply, showingReturn;
    public Choice Result { get; private set; }
    public string Conversation => dialogue ? dialogue.name : "";
    public string VisibleText => routeView?.VisibleText;
    public bool CanPredictNow => IsOpen && CanPredict();
    public bool Predicting => showingPrediction || predictedReply;
    public int PredictionsUsed { get; private set; }
    public bool CanChooseAlternate => IsOpen && nextLineIndex >= dialogue.lines.Length &&
        !string.IsNullOrEmpty(alternativeLabel) && !showingPrediction && !predictedReply;

    public void BindRoute(TownSession game, TownStory story)
    {
        routeView = new StreetDialogue(game.canvas, game.settings, this);
        interactor = game.player.gameObject;
        courierMemory = interactor.GetComponent<CourierMemory>();
        courierSpeaker = story.courier;
    }

    public void BeginStreet(DialogueDataSO script, string action, string cancel, string alternate, int resumeAfter = 0)
    {
        if (IsOpen || routeView == null || !script || script.lines.Length == 0)
            throw new System.InvalidOperationException("The courier cannot open this conversation.");
        dialogue = script;
        // A reminder replaces the last line the player saw. Preserve all unseen reactions
        // and the original choice on the final line, even after several cancellations.
        showingReturn = resumeAfter > 0 && !string.IsNullOrWhiteSpace(script.returnText);
        lineIndex = showingReturn ? Mathf.Min(resumeAfter, script.lines.Length) - 1 : 0;
        static string Caption(string original, string custom) =>
            string.IsNullOrEmpty(original) || string.IsNullOrWhiteSpace(custom) ? original : custom;
        actionLabel = Caption(action,script.continueCaption);
        cancelLabel = Caption(cancel,script.cancelCaption);
        alternativeLabel = Caption(alternate,script.optionalActionLabel);
        openedFrame = Time.frameCount;
        Result = Choice.Cancel;
        ShowLine();
        OnDialogueStarted?.Invoke(script,interactor);
    }

    bool StreetPrediction()
    {
        if (showingPrediction || predictedReply || showingReturn || CanChooseAlternate ||
            string.IsNullOrWhiteSpace(dialogue.lines[lineIndex].predictionText)) return false;
        // A paraphrase may include both speakers. Every covered line must have been heard.
        for (int i = lineIndex; i <= GetPredictionEnd(); i++)
            if (!courierMemory.HeardOnEarlierMorning(dialogue,i)) return false;
        return true;
    }

    void ShowStreet()
    {
        var line = dialogue.lines[lineIndex];
        DialogueSpeakerSO speaker = showingReturn ? dialogue.defaultSpeaker : showingPrediction ? courierSpeaker : SpeakerOf(line);
        string text = showingReturn ? dialogue.returnText : showingPrediction ? line.predictionText : predictedReply ? line.predictionReply : line.text;
        bool last = nextLineIndex >= dialogue.lines.Length;
        bool answer = showingPrediction && !string.IsNullOrEmpty(line.predictionReply);
        routeView.Show(speaker, text, lineIndex + 1, dialogue.lines.Length,
            last && !answer ? actionLabel : "Continue", cancelLabel,
            CanPredict() ? "Predict" : CanChooseAlternate ? alternativeLabel : null, showingPrediction);
    }

    bool ContinueStreet()
    {
        if (!showingPrediction) return false;
        PredictionsUsed++;
        if (string.IsNullOrEmpty(dialogue.lines[lineIndex].predictionReply)) return false;
        showingPrediction = false;
        predictedReply = true;
        OnLineAdvanced?.Invoke();
        RefreshLine();
        return true;
    }

    void EndStreet(Choice choice)
    {
        var previous = dialogue;
        Result = choice;
        dialogue = null;
        predictedReply = showingPrediction = showingReturn = false;
        routeView.Hide();
        if (choice != Choice.Cancel) OnDialogueCompleted?.Invoke(previous, interactor);
    }
}
