using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Scene-local integration, not a fork of the team's player/notebook controllers.
// Dialogue/map read their own keyboard input, so world actions can be disabled while
// they are open. Notebook's Tab stays available when the notebook itself owns the pause.
public class PauseInput : MonoBehaviour
{
    [SerializeField] private PlayerInput gameplayInput;
    [SerializeField] private PlayerInput notebookInput;
    [SerializeField] private DialogueController dialogue;
    [SerializeField] private MinimapController minimap;
    private PauseMenuController pauseMenu;

    private BlockedAction interact;
    private BlockedAction bike;
    private BlockedAction skateboard;
    private BlockedAction notebook;

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void Start()
    {
        ResolveReferences();
    }

    private void HandleSceneLoaded(Scene _, LoadSceneMode __)
    {
        notebook?.SetBlocked(false);
        notebook = null;
        notebookInput = null;
        dialogue = null;
        minimap = null;
        pauseMenu = null;
        ResolveReferences();
    }

    private void ResolveReferences()
    {
        if (dialogue == null) dialogue = FindFirstObjectByType<DialogueController>();
        if (minimap == null) minimap = FindFirstObjectByType<MinimapController>();
        if (pauseMenu == null) pauseMenu = FindFirstObjectByType<PauseMenuController>();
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

        if (interact == null && bike == null && skateboard == null && gameplayInput != null && gameplayInput.actions != null)
        {
            var interactAction = gameplayInput.actions.FindAction("Interact", false);
            var bikeAction = gameplayInput.actions.FindAction("ToggleBike", false);
            var skateAction = gameplayInput.actions.FindAction("ToggleSkateboard", false);
            if (interactAction != null) interact = new BlockedAction(interactAction);
            if (bikeAction != null) bike = new BlockedAction(bikeAction);
            if (skateAction != null) skateboard = new BlockedAction(skateAction);
        }
        if (notebook == null && notebookInput != null && notebookInput.actions != null)
        {
            var notebookAction = notebookInput.actions.FindAction("ToggleNotebook", false);
            if (notebookAction != null) notebook = new BlockedAction(notebookAction);
        }
    }

    private void Update()
    {
        if (dialogue == null || minimap == null || notebook == null || pauseMenu == null)
            ResolveReferences();

        bool paused = Time.timeScale <= 0f;
        interact?.SetBlocked(paused);
        bike?.SetBlocked(paused);
        skateboard?.SetBlocked(paused);
        bool modalOpen = (dialogue != null && dialogue.IsOpen) ||
                         (minimap != null && minimap.IsExpanded) ||
                         (pauseMenu != null && pauseMenu.IsOpen);
        notebook?.SetBlocked(modalOpen);
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        interact?.SetBlocked(false);
        bike?.SetBlocked(false);
        skateboard?.SetBlocked(false);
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
