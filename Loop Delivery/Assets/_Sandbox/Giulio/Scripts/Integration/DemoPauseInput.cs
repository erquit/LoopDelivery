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
        if (dialogue == null) dialogue = FindFirstObjectByType<DialogueController>();
        if (minimap == null) minimap = FindFirstObjectByType<MinimapController>();
        if (gameplayInput == null)
        {
            var player = FindFirstObjectByType<PlayerController>();
            if (player != null) gameplayInput = player.GetComponent<PlayerInput>();
        }
        if (notebookInput == null)
        {
            var tabMenu = FindFirstObjectByType<TabMenu>();
            if (tabMenu != null) notebookInput = tabMenu.GetComponent<PlayerInput>();
        }

        if (gameplayInput != null && gameplayInput.actions != null)
        {
            var interactAction = gameplayInput.actions.FindAction("Interact", false);
            var bikeAction = gameplayInput.actions.FindAction("ToggleBike", false);
            if (interactAction != null) interact = new BlockedAction(interactAction);
            if (bikeAction != null) bike = new BlockedAction(bikeAction);
        }
        if (notebookInput != null && notebookInput.actions != null)
        {
            var notebookAction = notebookInput.actions.FindAction("ToggleNotebook", false);
            if (notebookAction != null) notebook = new BlockedAction(notebookAction);
        }
    }

    private void Update()
    {
        bool paused = Time.timeScale <= 0f;
        interact?.SetBlocked(paused);
        bike?.SetBlocked(paused);
        bool modalOpen = (dialogue != null && dialogue.IsOpen) || (minimap != null && minimap.IsExpanded);
        notebook?.SetBlocked(modalOpen);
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
