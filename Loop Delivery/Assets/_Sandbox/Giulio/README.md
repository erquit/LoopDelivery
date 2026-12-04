# Dialogue and minimap

Clean dialogue/minimap work lives entirely in `Assets/_Sandbox/Giulio`. The previous prototype was moved to the sibling `Assets/_Sandbox/Slop`, preserving its asset GUIDs. **`_Game` is restored to commit `67d09e7`; it has no dependency on this sandbox.**

## Start here (teammates and agents)

- **Content:** `Data/Dialogue/` and `Data/Minimap/MainMap.asset` under this folder.
- **Layout/art:** `Prefabs/Dialogue/`, `Prefabs/Minimap/`, and `Sprites/UI/`. These are editable assets, not generated at runtime.
- **Behavior:** `Scripts/Dialogue/`, `Scripts/Minimap/`, and the small scene-only adapters in `Scripts/Integration/`.
- **Integration scene:** `Scenes/DialogueAndMinimapDemo.unity`. Leave `_Game/Scenes/Main.unity` and shared prefabs alone; they are the team's original game, not this demo.
- **Checks:** commands at the bottom of this guide. Use a fresh, **idle** Play session: real user input in the Game view can interfere with injected test keys. Exit Play afterwards; never save the test's runtime player positions or inventory as scene changes.
- **No regeneration needed:** normal authoring happens in the Inspector. `Documentation/History/*.cs.txt` are non-executable records of the original setup/art pass, from before sandbox isolation. Do not run their old `_Game` paths.

## Try the demo

Open `Assets/_Sandbox/Giulio/Scenes/DialogueAndMinimapDemo.unity` and press Play. Build Settings still point to the unchanged shared Main scene; this sandbox has not been added to the build.

- **WASD** move, **E** interact, **Space** toggle bike, **Tab** existing notebook.
- Talk to **Boss**: collect the existing three parcels and clue, and read Beppe's two-page dialogue.
- **E** advances/closes dialogue; **Esc** cancels. Buttons work with the mouse too.
- Deliver at the existing Bakery, Bookshop and Town Hall. The dialogue reflects the real delivery result. House demonstrates the wrong-address response. Return to Boss for the completion response.
- Interact with **Test Clue 2** for standalone dialogue alongside the existing clue giver. On its last page, **Enter / Pin Bakery** demonstrates an optional action wired in the Inspector.
- The bottom-right paper map tracks you (cream diamond) and landmarks (house icons). A pin is a red postal seal, with a compass bearing or “Here”.
- **M** opens/closes the expanded map. **Up/Down** select a landmark; **Enter** pins/unpins it. **Esc** also closes it.

Dialogue and the expanded map pause movement and the clock. They cannot open over one another or over the notebook. Closing restores the clock only if it was running beforehand. Disabling either UI also releases its pause.

This is a presentation demo, **not** a migration of the archived prototype's whole quest: no new schedules, waits, time-loop resets, saving, town geometry, or notebook replacement. The map lines are **schematic demo routes**, not roads or pathfinding.

## What to edit (no code required)

All paths below are relative to `Assets/_Sandbox/Giulio/`.

| Change | Edit |
| --- | --- |
| Dialogue text, speakers, page count | `Data/Dialogue/District01/…` or `Shared/…` → **Lines** |
| Character's default name and portrait | `Data/Dialogue/Speakers/*.asset` |
| Expression / speaker change for one line | Line → **Portrait Override** / **Speaker Profile** |
| Default face for characters without art | DialogueCanvas → **Default Portrait** |
| Optional action caption | Dialogue asset → **Optional Action Label** (empty hides it) |
| Dialogue layout, font size, colors | `Prefabs/Dialogue/DialogueCanvas.prefab` |
| Which boss/door response plays | Demo object → **DeliveryDialogue** asset slots |
| Standalone conversation and effects | Demo's Test Clue 2 → **DialogueInteractable** |
| Map bounds and schematic paths | `Data/Minimap/MainMap.asset` |
| Map size, colors, layout | `Prefabs/Minimap/MinimapCanvas.prefab` |
| Marker size, grid, road outlines, pin/ink colors | Each prefab **Map** child → **MinimapView** |
| Landmark name/color/clue prerequisite | Demo object → **MinimapLandmark** |
| Player and included landmarks | Demo's **MinimapCanvas** → **MinimapController** |

`DialoguePanel` and `ExpandedMap` are saved inactive. Enable them temporarily in Prefab Mode to edit their layout, then disable them again. Controllers live on the **canvas roots**, not on the panels they hide.

Landmarks follow their scene Transforms. Moving a building updates its marker automatically; schematic **path points** are world coordinates and must be edited separately. Bounds should cover the playable area. Out-of-bounds markers clamp to the edge, and both views preserve the world's aspect ratio.

## Add a speaker

1. Create/reuse a character profile via **Create → Dialogue → Speaker**. Give it a name and optional portrait.
2. Create an asset via **Create → Dialogue → Dialogue Data**, assign its **Default Speaker** and fill its Lines. Leave each line's **Speaker** string empty to use the profile name; set it for a title such as “Beppe · dispatch”.
3. Give the scene object a collider on the existing **Interactable** layer.
4. Add **DialogueInteractable**, assign its asset and scene DialogueController. An unassigned controller is looked up when interacting.
5. Optionally add **ClueGiverInteractible** alongside it. The player interactor already calls every `IInteractable` on the hit collider's GameObject.

### Portrait rules (important when changing speakers)

For **every page**, the presenter resolves a portrait in this order:

1. The line's **Portrait Override** (e.g. a happy/angry expression).
2. The line's **Speaker Profile**, or the conversation's **Default Speaker**, and that profile's portrait.
3. The UI prefab's **Default Portrait**.
4. If all are missing, hide the Image rather than displaying a broken/previous face.

A missing line-speaker portrait does not borrow the previous/default speaker's face; it goes to the neutral placeholder. This prevents accidental identity leaks in multi-character conversations. Existing dialogues with only a speaker string continue to work.

`Sprites/UI/DefaultCourierPortrait.png` is an original 32×32 pixel placeholder, **not final Beppe artwork**. Beppe currently uses it to demonstrate a shared profile; the Canal worker and Resident demonstrate fallback. Replace a profile portrait once, not hundreds of conversation assets. Portraits use a normal aspect-preserving Image with point-filtered sprites; no runtime texture generation.

## Organizing hundreds / thousands of conversations

**One asset per conversation, not per sentence. One profile per character, not per conversation.** The current six examples already follow the start of this layout:

```
Data/Dialogue/
  Speakers/                        shared character profiles
    Beppe.asset
    CanalWorker.asset
    Resident.asset                 generic counter placeholder
  District01/
    Beppe/
      Delivery/                    one story thread / responsibility
        BossDispatch.asset
        BossPending.asset
        BossComplete.asset
    CanalWorker/
      Clues/ClueDemo.asset
  Shared/
    Delivery/                      genuinely reusable responses
      DeliveryAccepted.asset
      WrongAddress.asset
```

- **Ownership:** one writer owns a character/story-thread folder at a time. Small assets avoid multiple writers editing one giant dialogue file or shared scene. Keep presentation edits in UI prefabs, not every conversation.
- **Naming:** for new content use clear purpose/state names (`D01_Beppe_MissingParcel_FirstMeeting`, `…_LeadKnown`, `…_Complete`). Number only meaningful sequence beats; don't use `Dialogue1234` or put the actual prose in the filename. The demo retains its original names so existing links/tests stay readable.
- **Identity:** Unity's asset GUID in the `.meta` is the current stable identity. NPCs/quest components hold direct asset references. Move/rename via the Project window / `AssetDatabase.MoveAsset`, never by deleting/recreating assets or their `.meta` files. This integration moved the demo with GUID-preserving Unity APIs; its scene references survived.
- **Discovery:** scope the Project window to a character folder and filter `t:DialogueDataSO` or `t:DialogueSpeakerSO`. The existing asset verifier checks content/dependencies across the library. Don't build a runtime string-search of every file to find a conversation.
- **Conditions:** gameplay/quest components choose from the conversations they actually need. Inventories, discovered clues, and runtime state stay outside dialogue assets. If rules grow, add a small character/quest-specific selector, not thousands of `if`s in DialogueController.
- **Loading:** folders organize authoring; they do **not** make assets lazy-loaded. Direct references are fine for the current scene. If measured memory/loading demands it, introduce district-level Addressables or content bundles later; don't add one giant registry with direct references to every portrait/conversation now.
- **Writing/localization later:** when hand-editing assets becomes the bottleneck, add an editor-only CSV/narrative-tool importer and localization tables. Give imported conversations/lines stable authoring keys, update assets in place, and validate duplicate keys/missing text/speakers. Translations should refer to line keys, not duplicate whole conversations per language. No importer, localization dependency, or parallel string-ID database has been added prematurely.

There is deliberately no runtime dependency on folder paths, a global conversation singleton/catalog, or mutable quest progress stored in shared ScriptableObjects. Speaker profiles are the only new runtime content type needed for the portrait request.

## Interaction events

The trigger exposes three Inspector events. Their dynamic `GameObject` argument is the interacting player:

- **On Started**: only when opening succeeds.
- **On Completed**: after the last page, including when choosing the optional action. Not on Esc/disable.
- **On Optional Action**: after normal completion, only when that option is chosen. Runs after gameplay resumes.

Use the existing clue giver for an immediate clue, or connect a separate gameplay component to **On Completed** if the player must finish reading first. Don't grant the same item both ways. Canceling dialogue does **not** undo anything the boss, door, or clue giver already did.

The demo's optional event calls `MinimapController.PinLandmark` with the Bakery landmark. You can replace that listener in the Inspector. An optional caption should have a corresponding event listener.

## Add a landmark / reuse in another scene

1. Add **MinimapLandmark** to the building/NPC/empty marker object. Set its name and optional **Required Clue** (`NotebookEntryDataSO`).
2. Add it to the scene MinimapController's **Landmarks** array. Array order is the expanded map's selection order.
3. Assign the player's Transform; its existing **ClueInventory** determines clue visibility.
4. For another scene, instantiate both UI prefabs, create/assign its map data, and assign that scene's player and landmarks. Use one controller of each type per scene, not persistent singleton UI.
5. Keep exactly one **EventSystem** with **InputSystemUIInputModule**. The demo already has one; the UI prefabs deliberately don't add another.

The reusable map prefab intentionally has no scene player/landmark references. The demo supplies these as prefab instance overrides. Its boss/buildings use **DemoBossNPC / DemoBuildingDoor instead of** the shared BossNPC / BuildingDoor components. Do not attach both implementations to the same collider: that would grant/deliver twice. Shared prefab assets and the other teammates' sandboxes are unchanged.

This is a consumer of the team's shared interfaces, player, inventories, clock, notebook and art, not a fully duplicated game. Dependencies may go **Giulio → `_Game`**, never **`_Game` → Giulio/Slop**. The new demo does not depend on Slop. Moving scripts to a sandbox does not exclude them from compilation; Editor-only verification stays under `Editor/`, and the old generator's paths/menu now target Slop rather than overwriting this folder.

## Code map

```
PlayerInteractor → all IInteractable components on one target
  ├─ DemoBossNPC / DemoBuildingDoor → inventory change → outcome event
  │                                              ↓
  │                                       DeliveryDialogue
  │                                              ↓
  ├─ DialogueInteractable ───────────────→ DialogueController → Canvas/TMP
  └─ ClueGiverInteractible → ClueInventory

MinimapDataSO + player + MinimapLandmarks → MinimapController → two MinimapViews
                                                ↑
                                  optional dialogue action can pin a landmark
```

- **DialogueDataSO**: conversation text, speaker references, expression overrides and optional caption; no mutable progress or inventory effects.
- **DialogueSpeakerSO**: one shared character name/portrait. Optional line overrides keep expressions and speaker changes local.
- **DialogueController**: page navigation, optional callback, UI and its pause lifecycle. `TryStart(...)` returns false for invalid data, a disabled controller, or a busy/paused game.
  Its C# `OnDialogueStarted` / `OnDialogueCompleted` events include both the dialogue asset and interacting player for other systems to subscribe to.
- **DialogueInteractable**: reusable interaction-to-dialogue bridge and Inspector effects.
- **DeliveryDialogue**: subscribes/unsubscribes to the sandbox boss/door's result events. It does not implement `IInteractable`, give parcels, or deliver anything itself. Shared BossNPC/BuildingDoor do not expose these new events.
- **MinimapDataSO**: world bounds, editable paths, common world-to-UI projection.
- **MinimapLandmark**: a scene position, display settings and optional clue prerequisite.
- **MinimapController**: input, visible landmark selection, pin/bearing and expanded-map pause.
- **MinimapView**: draws a subdued grid, outlined roads, house glyphs, red pins and the player diamond as a Canvas mesh; no second camera or RenderTexture. Its tiny Editor script exposes the usual serialized fields that Graphic's built-in Inspector hides. Grid density is capped so a large world/small spacing cannot create an unbounded decoration mesh.

### Sandbox integration (no shared-file edits)

- **DemoBossNPC / DemoBuildingDoor** implement the same `IInteractable` and use the real shared `ParcelInventory`. They raise result events after changing the inventory. They are small demo implementations, not changes/subclasses of shared NPC classes.
- **DemoPauseInput** temporarily disables Interact/ToggleBike actions during a pause, and the notebook's ToggleNotebook action while dialogue/map owns the screen. It restores only actions that were previously enabled. This keeps the original player/interactor/notebook scripts intact. The notebook's own Tab remains available to close it.
- **PlayerInteractor** still calls every interactable component on the hit collider, so DemoBossNPC and the existing clue giver both run during one interaction.
- Shared clocks, inventories and notebook data are read/used as normal. No player saves or clock tuning are migrated from Slop.

If the team later adopts these systems into `_Game`, deliberately port the three adapters/event integration rather than assuming the shared NPCs already have sandbox events. Copy/reassign the scene references and keep the reusable dialogue/map data separate from quest rules.

## Verification

From the Unity project directory, with this project connected to Unity CLI:

```powershell
unity command script eval 'return VerifyDialogueAndMinimap.Assets();'
unity command editor.playmode start
unity command script eval 'return await VerifyDialogueAndMinimap.PlayMode();'
unity command editor.playmode stop
unity command console status
```

Run the integration check in a **fresh, idle sandbox demo** Play session, without manually interacting first or during the check. It changes runtime inventory/player positions, so exit Play mode afterwards. It injects real Input System keys, exercises the multi-component interactions, delivery outcomes, completion/cancellation, pause exclusion/restoration, clue visibility and pinning, and checks map geometry/layout. It also checks portrait precedence, speaker changes, fallback resets, legacy text-only compatibility, and dialogue text fitting beside the face. It creates no save data or scene edits. Asset checks validate content, profiles, placeholder import, projection, and independence from the archived Slop prototype.

Checks live in `Editor/VerifyDialogueAndMinimap.cs`, compiled for the Editor only. Counts grow with authored content and are not a performance/load test of a thousand-conversation library. The isolation audit also checks the demo's dependencies and preserved relocation GUIDs; Git verifies that `_Game` matches the restore commit.

After sandbox isolation: **37 asset checks + 69 Play-mode checks passed**, zero missing scripts, and all **105 moved asset GUIDs** matched the pre-move backup. Build Settings still contain only `_Game/Scenes/Main.unity`. From the Unity project directory, confirm shared-game restoration with:

```powershell
git diff --exit-code 67d09e7 -- Assets/_Game
git ls-files --others --exclude-standard -- Assets/_Game
```

Both should produce no output. The first checks tracked content; the second catches accidentally reintroduced sandbox assets under `_Game`. Future intentional team changes after `67d09e7` will naturally change that baseline check.

Unity may serialize its dynamic TMP fallback font cache while rendering up/down arrows. It is not authored dialogue content or a replacement font design; don't bundle generated atlas changes with this sandbox. The system does not depend on a prewarmed cache.

The new UI explicitly uses **Truncate**, not Ellipsis: the bundled font does not guarantee an ellipsis glyph on first render. Keep dialogue pages short enough to fit beside the portrait, or split them into more Lines. The integration check asserts that the demo text fits; truncation is a safety boundary, not a way to hide unfinished content/layout work.

**Do not regenerate to edit the demo**: edit its assets, prefabs, and scene components directly. The sprites/prefabs/assets are the source of truth. The text files in `Documentation/History/` explain provenance only; their old commands and `_Game` paths are obsolete and must not be executed against the current project.

Initial repository restore point: `67d09e7`. No changes were committed automatically. Use `git diff` to review only this integration; keep the accompanying new `.meta` files with every asset.
