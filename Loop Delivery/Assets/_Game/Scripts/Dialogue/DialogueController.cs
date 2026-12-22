using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// One scene-owned presenter. It never gives items or stores quest progress.
public partial class DialogueController : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private TMP_Text continueText;
    [SerializeField] private UnityEngine.UI.Button continueButton;
    [SerializeField] private UnityEngine.UI.Button optionalButton;
    [SerializeField] private TMP_Text optionalText;
    [SerializeField] private DialogueSpeakerSO courierSpeaker;
    [Header("Portrait")]
    [SerializeField] private UnityEngine.UI.Image portraitImage;
    [Tooltip("Used until a character portrait has been authored. Kept in the prefab, not copied into every dialogue.")]
    [SerializeField] private Sprite defaultPortrait;

    private DialogueDataSO dialogue;
    private GameObject interactor;
    private int lineIndex;
    private int openedFrame;
    private bool resumeClock;
    private CourierMemory courierMemory;
    private bool tracksPrediction;
    private bool showingPrediction;
    private int nextLineIndex;
    private Action completed;
    private Action optionalAction;
    private GameObject portraitFrame;
    private float defaultSpeakerMinX = 0.24f;
    private float defaultBodyMinX = 0.24f;
    private const float NoPortraitLeftAnchorX = 0.04f;

    public bool IsOpen => dialogue != null;
    public int LineIndex => lineIndex;
    public event Action<DialogueDataSO, GameObject> OnDialogueStarted;
    public event Action<DialogueDataSO, GameObject> OnDialogueCompleted;
    public event Action OnLineAdvanced;

    private void Awake()
    {
        // The street presentation is constructed once from the route's paper and font settings.
        if (panel == null) return;
        portraitFrame = panel.transform.Find("PortraitFrame")?.gameObject;
        if (speakerText != null) defaultSpeakerMinX = speakerText.rectTransform.anchorMin.x;
        if (bodyText != null) defaultBodyMinX = bodyText.rectTransform.anchorMin.x;
        panel.SetActive(false);
        continueButton.onClick.AddListener(Continue);
        optionalButton.onClick.AddListener(ChooseOptionalAction);
    }

    private void OnDestroy()
    {
        if (panel == null) return;
        continueButton.onClick.RemoveListener(Continue);
        optionalButton.onClick.RemoveListener(ChooseOptionalAction);
    }

    private void OnDisable()
    {
        if (routeView != null) { if (IsOpen) EndStreet(Oakhaven.Choice.Cancel); return; }
        // Disabling/unloading the UI cancels without awarding completion effects.
        if (IsOpen) Close(false);
    }

    public bool TryStart(DialogueDataSO data, GameObject interactor,
        Action onCompleted = null, Action onOptionalAction = null)
    {
        if (!isActiveAndEnabled || IsOpen || Time.timeScale <= 0f || data == null ||
            data.lines == null || data.lines.Length == 0)
            return false;

        dialogue = data;
        this.interactor = interactor;
        lineIndex = 0;
        courierMemory = interactor != null && interactor.TryGetComponent(out CourierMemory memory) ? memory : null;
        tracksPrediction = courierSpeaker != null && courierMemory != null &&
            Array.Exists(data.lines, line => !string.IsNullOrWhiteSpace(line.predictionText));
        openedFrame = Time.frameCount;
        completed = onCompleted;
        optionalAction = onOptionalAction;
        resumeClock = GlobalClockManager.Instance != null && GlobalClockManager.Instance.IsClockRunning;
        if (resumeClock) GlobalClockManager.Instance.StopClock(false);
        if (GameManager.Instance != null) GameManager.Instance.PauseGame();
        else Time.timeScale = 0f;
        panel.SetActive(true);
        ShowLine();
        OnDialogueStarted?.Invoke(data, interactor);
        return true;
    }

    private void Update()
    {
        // The E that opened the conversation must not also dismiss its first line.
        if (!IsOpen || Time.frameCount == openedFrame || Keyboard.current == null) return;
        Keyboard keyboard = Keyboard.current;
        if (keyboard.escapeKey.wasPressedThisFrame) Cancel();
        else if (keyboard.eKey.wasPressedThisFrame) Continue();
        else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
        {
            if (routeView != null) ChooseOptionalAction();
            else if (CanPredict() || HasOptionalAction) ChooseOptionalAction();
            else Continue();
        }
    }

    private bool HasOptionalAction => nextLineIndex >= dialogue.lines.Length &&
        !string.IsNullOrWhiteSpace(dialogue.optionalActionLabel) && optionalAction != null;

    private DialogueSpeakerSO SpeakerOf(DialogueDataSO.Line line) =>
        line.speakerProfile != null ? line.speakerProfile : dialogue.defaultSpeaker;

    private bool IsNpcLine(DialogueDataSO.Line line)
    {
        DialogueSpeakerSO speaker = SpeakerOf(line);
        return speaker != null && speaker != courierSpeaker;
    }

    private int GetPredictionEnd() =>
        lineIndex + Mathf.Clamp(dialogue.lines[lineIndex].predictionSkipLines, 0,
            dialogue.lines.Length - lineIndex - 1);

    private bool CanPredict()
    {
        if (routeView != null) return StreetPrediction();
        if (!tracksPrediction || showingPrediction || HasOptionalAction ||
            string.IsNullOrWhiteSpace(dialogue.lines[lineIndex].predictionText))
            return false;

        int end = GetPredictionEnd();
        for (int i = lineIndex; i <= end; i++)
        {
            if (!IsNpcLine(dialogue.lines[i]) || !courierMemory.HeardOnEarlierMorning(dialogue, i))
                return false;
        }
        return true;
    }

    private void ShowLine()
    {
        showingPrediction = false;
        predictedReply = false;
        nextLineIndex = lineIndex + 1;
        RefreshLine();
    }

    private void RefreshLine()
    {
        if (routeView != null) { ShowStreet(); return; }
        DialogueDataSO.Line line = dialogue.lines[lineIndex];
        DialogueSpeakerSO speaker = showingPrediction ? courierSpeaker : SpeakerOf(line);
        speakerText.text = !showingPrediction && !string.IsNullOrWhiteSpace(line.speaker)
            ? line.speaker : speaker != null ? speaker.displayName : "";
        Sprite portrait = !showingPrediction && line.portraitOverride != null
            ? line.portraitOverride : speaker != null ? speaker.portrait : null;
        SetPortrait(portrait, dialogue.hidePortrait);
        bodyText.text = showingPrediction ? line.predictionText : line.text;
        continueText.text = nextLineIndex >= dialogue.lines.Length ? "E  Close" : "E  Continue";
        bool canPredict = CanPredict();
        optionalButton.gameObject.SetActive(canPredict || HasOptionalAction);
        optionalText.text = canPredict ? "Enter  Predict" : "Enter  " + dialogue.optionalActionLabel;
    }

    private void RememberCurrentLine()
    {
        if (routeView != null)
        {
            if (!showingPrediction && !predictedReply && !showingReturn) courierMemory.RememberDialogueLine(dialogue, lineIndex);
            showingReturn = false;
            return;
        }
        if (tracksPrediction && !showingPrediction && IsNpcLine(dialogue.lines[lineIndex]))
            courierMemory.RememberDialogueLine(dialogue, lineIndex);
    }

    private void SetPortrait(Sprite portrait, bool hidden = false)
    {
        if (portraitFrame != null) portraitFrame.SetActive(!hidden);
        SetTextLeftAnchor(hidden ? NoPortraitLeftAnchorX : defaultSpeakerMinX,
            hidden ? NoPortraitLeftAnchorX : defaultBodyMinX);
        if (portraitImage == null) return;
        portraitImage.sprite = hidden ? null : portrait != null ? portrait : defaultPortrait;
        portraitImage.enabled = portraitImage.sprite != null;
    }

    private void SetTextLeftAnchor(float speakerMinX, float bodyMinX)
    {
        if (speakerText != null)
        {
            RectTransform rt = speakerText.rectTransform;
            rt.anchorMin = new Vector2(speakerMinX, rt.anchorMin.y);
            rt.offsetMin = Vector2.zero;
        }
        if (bodyText != null)
        {
            RectTransform rt = bodyText.rectTransform;
            rt.anchorMin = new Vector2(bodyMinX, rt.anchorMin.y);
            rt.offsetMin = Vector2.zero;
        }
    }

    public void Continue()
    {
        if (!IsOpen) return;
        if (routeView != null && ContinueStreet()) return;
        RememberCurrentLine();
        OnLineAdvanced?.Invoke();
        lineIndex = nextLineIndex;
        if (lineIndex >= dialogue.lines.Length && routeView != null) EndStreet(Oakhaven.Choice.Continue);
        else if (lineIndex >= dialogue.lines.Length) Close(true);
        else ShowLine();
    }

    public void ChooseOptionalAction()
    {
        if (!IsOpen) return;
        if (routeView != null && CanChooseAlternate)
        {
            RememberCurrentLine();
            EndStreet(Oakhaven.Choice.Alternative);
            return;
        }
        if (CanPredict())
        {
            showingPrediction = true;
            nextLineIndex = GetPredictionEnd() + 1;
            RefreshLine();
            return;
        }
        if (!HasOptionalAction) return;
        RememberCurrentLine();
        Action action = optionalAction;
        Close(true);
        action.Invoke();
    }

    public void Cancel()
    {
        if (routeView != null)
        {
            if (IsOpen && !string.IsNullOrEmpty(cancelLabel))
            {
                // This line was visible even if the player declined the action. Unseen lines
                // are still required before a Predict shortcut may cover the whole exchange.
                RememberCurrentLine();
                EndStreet(Oakhaven.Choice.Cancel);
            }
            return;
        }
        if (IsOpen) Close(false);
    }

    private void Close(bool finished)
    {
        DialogueDataSO previous = dialogue;
        GameObject previousInteractor = interactor;
        Action callback = completed;
        dialogue = null;
        interactor = null;
        completed = null;
        optionalAction = null;
        courierMemory = null;
        panel.SetActive(false);
        if (GameManager.Instance != null) GameManager.Instance.ResumeGame();
        else Time.timeScale = 1f;
        if (resumeClock && GlobalClockManager.Instance != null) GlobalClockManager.Instance.StartClock();
        resumeClock = false;
        if (!finished) return;
        callback?.Invoke();
        OnDialogueCompleted?.Invoke(previous, previousInteractor);
    }
}
