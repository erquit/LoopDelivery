using UnityEngine;
using UnityEngine.InputSystem;

// Scene-local integration, not a fork of the team's player/notebook controllers.
// Dialogue/map read their own keyboard input, so world actions can be disabled while
// they are open. Notebook's Tab stays available when the notebook itself owns the pause.
public class DemoPauseInput : MonoBehaviour
{
    [SerializeField] private PlayerInput gameplayInput;
    [SerializeField] private PlayerInput notebookInput;
    [SerializeField] private DialogueController dialogue;
    [SerializeField] private MinimapController minimap;

    private BlockedAction interact;
    private BlockedAction bike;
    private BlockedAction notebook;

    private void Start()
    {
        interact = new BlockedAction(gameplayInput.actions.FindAction("Interact", true));
        bike = new BlockedAction(gameplayInput.actions.FindAction("ToggleBike", true));
        notebook = new BlockedAction(notebookInput.actions.FindAction("ToggleNotebook", true));
    }

    private void Update()
    {
        bool paused = Time.timeScale <= 0f;
        interact?.SetBlocked(paused);
        bike?.SetBlocked(paused);
        notebook?.SetBlocked(dialogue.IsOpen || minimap.IsExpanded);
    }

    private void OnDisable()
    {
        interact?.SetBlocked(false);
        bike?.SetBlocked(false);
        notebook?.SetBlocked(false);
    }

    private class BlockedAction
    {
        private readonly InputAction action;
        private bool blocked;
        private bool wasEnabled;

        public BlockedAction(InputAction action) { this.action = action; }

        public void SetBlocked(bool value)
        {
            if (blocked == value) return;
            blocked = value;
            if (value)
            {
                wasEnabled = action.enabled;
                action.Disable();
            }
            else if (wasEnabled) action.Enable();
        }
    }
}
