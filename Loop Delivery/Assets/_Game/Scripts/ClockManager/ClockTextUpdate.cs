using TMPro;
using UnityEngine;

public class ClockTextUpdate : MonoBehaviour
{
    [SerializeField]
    private Color RunningInk = new Color32(49, 67, 55, 255);
    [SerializeField]
    private Color RunningPhase = new Color32(132, 92, 42, 255);
    [SerializeField]
    private Color PausedTint = new Color32(130, 124, 108, 255);

    [SerializeField]
    private TextMeshProUGUI clockTextMesh;
    [SerializeField]
    private TextMeshProUGUI clockTimeOfDayTextMesh;

    void Update()
    {
        if (GlobalClockManager.Instance == null) return;
        HandleClockTimeChanged(GlobalClockManager.Instance.GetCurrentGameTimeInSeconds());
    }

    private void OnEnable()
    {
        if (GlobalClockManager.Instance == null) return;
        GlobalClockManager.Instance.OnTimeOfDayChanged += HandleTimeOfDayChanged;
        GlobalClockManager.Instance.OnClockStarted += HandleClockStarted;
        GlobalClockManager.Instance.OnClockStopped += HandleClockStopped;

        HandleTimeOfDayChanged(GlobalClockManager.Instance.GetCurrentTimeOfDay());
        if (GlobalClockManager.Instance.IsClockRunning) HandleClockStarted();
        else HandleClockStopped();
    }

    private void OnDisable()
    {
        if (GlobalClockManager.Instance == null) return;
        // GlobalClockManager.Instance.OnTimeOfDayChanged -= HandleTimeOfDayChanged;
        GlobalClockManager.Instance.OnClockStarted -= HandleClockStarted;
        GlobalClockManager.Instance.OnClockStopped -= HandleClockStopped;
    }

    private void HandleTimeOfDayChanged(GlobalClockManager.TimeOfDay timeOfDay)
    {
        if (clockTimeOfDayTextMesh == null) return;
        clockTimeOfDayTextMesh.text = timeOfDay.ToString().ToUpperInvariant();
        clockTimeOfDayTextMesh.color = GlobalClockManager.Instance != null && GlobalClockManager.Instance.IsClockRunning
            ? RunningPhase
            : PausedTint;
    }

    private void HandleClockStopped()
    {
        if (clockTextMesh != null) clockTextMesh.color = PausedTint;
        if (clockTimeOfDayTextMesh != null) clockTimeOfDayTextMesh.color = PausedTint;
    }

    private void HandleClockStarted()
    {
        if (clockTextMesh != null) clockTextMesh.color = RunningInk;
        if (clockTimeOfDayTextMesh != null) clockTimeOfDayTextMesh.color = RunningPhase;
    }

    private void HandleClockTimeChanged(uint totalSeconds)
    {
        uint hours = totalSeconds / 3600;
        uint minutes = (totalSeconds % 3600) / 60;

        string formattedTime = string.Format("{0:D2}:{1:D2}", hours, minutes);
        if (clockTextMesh != null) clockTextMesh.text = formattedTime;
    }
}
