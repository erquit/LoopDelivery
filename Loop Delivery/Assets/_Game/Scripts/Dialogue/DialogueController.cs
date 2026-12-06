using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// One scene-owned presenter. It never gives items or stores quest progress.
public class DialogueController : MonoBehaviour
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
    private int predictionChosenFrame;
    private bool resumeClock;
    private Playback playback;
    private Action completed;
    private Action optionalAction;
    private GameObject portraitFrame;
    private float defaultSpeakerMinX = 0.24f;
    private float defaultBodyMinX = 0.24f;
    private const float NoPortraitLeftAnchorX = 0.04f;

    private enum Playback { Listen, Choose, Predict }

    public bool IsOpen => dialogue != null;
    public int LineIndex => lineIndex;
    public event Action<DialogueDataSO, GameObject> OnDialogueStarted;
    public event Action<DialogueDataSO, GameObject> OnDialogueCompleted;
    public event Action OnLineAdvanced;

    private void Awake()
    {
        portraitFrame = panel.transform.Find("PortraitFrame")?.gameObject;
        if (speakerText != null) defaultSpeakerMinX = speakerText.rectTransform.anchorMin.x;
        if (bodyText != null) defaultBodyMinX = bodyText.rectTransform.anchorMin.x;
        panel.SetActive(false);
        continueButton.onClick.AddListener(Continue);
        optionalButton.onClick.AddListener(ChooseOptionalAction);
    }

    private void OnDestroy()
    {
        continueButton.onClick.RemoveListener(Continue);
        optionalButton.onClick.RemoveListener(ChooseOptionalAction);
    }

    private void OnDisable()
    {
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
        playback = courierSpeaker != null && interactor != null &&
            interactor.TryGetComponent(out CourierMemory memory) && memory.Morning > 0 &&
            Array.Exists(data.lines, IsNpcLine) ? Playback.Choose : Playback.Listen;
        openedFrame = Time.frameCount;
        predictionChosenFrame = -1;
        completed = onCompleted;
        optionalAction = onOptionalAction;
        resumeClock = GlobalClockManager.Instance != null && GlobalClockManager.Instance.IsClockRunning;
        if (resumeClock) GlobalClockManager.Instance.StopClock(false);
        if (GameManager.Instance != null) GameManager.Instance.PauseGame();
        else Time.timeScale = 0f;
        panel.SetActive(true);
        RefreshLine();
        OnDialogueStarted?.Invoke(data, interactor);
        return true;
    }

    private void Update()
    {
        // The E that opened the conversation must not also dismiss its first line.
        if (!IsOpen || Time.frameCount == openedFrame || Keyboard.current == null) return;
        Keyboard keyboard = Keyboard.current;
        if (keyboard.escapeKey.wasPressedThisFrame) Cancel();
        else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
        {
            if (playback == Playback.Choose || HasOptionalAction) ChooseOptionalAction();
            else Continue();
        }
        else if (keyboard.eKey.wasPressedThisFrame) Continue();
    }

    private bool HasOptionalAction => lineIndex == dialogue.lines.Length - 1 &&
        !string.IsNullOrWhiteSpace(dialogue.optionalActionLabel) && optionalAction != null;

    private DialogueSpeakerSO SpeakerOf(DialogueDataSO.Line line) =>
        line.speakerProfile != null ? line.speakerProfile : dialogue.defaultSpeaker;

    private bool IsNpcLine(DialogueDataSO.Line line)
    {
        DialogueSpeakerSO speaker = SpeakerOf(line);
        return speaker != null && speaker != courierSpeaker;
    }

    private void RefreshLine()
    {
        if (playback == Playback.Choose)
        {
            speakerText.text = courierSpeaker.displayName;
            SetPortrait(courierSpeaker.portrait);
            bodyText.text = "I bet I know how this conversation goes.";
            continueText.text = "E  Listen";
            optionalButton.gameObject.SetActive(true);
            optionalText.text = "Enter  Predict";
            return;
        }

        DialogueDataSO.Line line = dialogue.lines[lineIndex];
        DialogueSpeakerSO speaker = SpeakerOf(line);
        string speakerName = !string.IsNullOrWhiteSpace(line.speaker) ? line.speaker :
            speaker != null ? speaker.displayName : "";
        bool predictingNpc = playback == Playback.Predict && IsNpcLine(line);
        speakerText.text = predictingNpc ? $"{courierSpeaker.displayName} · predicting {speakerName}" : speakerName;
        Sprite portrait = predictingNpc ? courierSpeaker.portrait :
            line.portraitOverride != null ? line.portraitOverride : speaker != null ? speaker.portrait : null;
        SetPortrait(portrait, dialogue.hidePortrait);
        bodyText.text = predictingNpc ? $"“{line.text}”" : line.text;
        continueText.text = lineIndex == dialogue.lines.Length - 1 ? "E  Close" : "E  Continue";
        optionalButton.gameObject.SetActive(HasOptionalAction);
        optionalText.text = "Enter  " + dialogue.optionalActionLabel;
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
        if (playback == Playback.Choose)
        {
            playback = Playback.Listen;
            RefreshLine();
            return;
        }
        OnLineAdvanced?.Invoke();
        if (++lineIndex >= dialogue.lines.Length) Close(true);
        else RefreshLine();
    }

    public void ChooseOptionalAction()
    {
        if (!IsOpen) return;
        if (playback == Playback.Choose)
        {
            playback = Playback.Predict;
            predictionChosenFrame = Time.frameCount;
            RefreshLine();
            return;
        }
        if (!HasOptionalAction || Time.frameCount == predictionChosenFrame) return;
        Action action = optionalAction;
        Close(true);
        action.Invoke();
    }

    public void Cancel()
    {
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
