# Loop Delivery — Codebase Guide

This guide covers the shared systems before the District 1 morning integration. For the current scene flow, clock, and feature ownership, see [District 1 morning](Loop%20Delivery/README.md#district-1-morning).

Written for a teammate who wants to change things on purpose instead of guessing.
Scope: everything except `Assets/_Sandbox/Giulio`. Unity 6000.3.26f1, URP 2D.

---

## 1. The 60-second model

The game is **one scene, a handful of prefabs, and ~1,000 lines of C#**.

- **One playable scene:** `Assets/_Game/Scenes/Main.unity` (the only scene in Build Settings).
- **Eight prefab instances** dropped into it: Player, GameManager, Global Clock Manager,
  NotebookCanvas, Boss ×2, House, TownHall, TheBakery, TheBookshop.
- **20 scripts, ~1,000 lines**, all compiled into `Assembly-CSharp` (there are no `.asmdef` files).
- **No networking, no save system, no events bus.** Two global singletons and a few C# events.

There is no "engine layer" to learn. If you can read five files you can read the whole game.

---

## 2. Folder map

```
Assets/
  _Game/
    Scenes/Main.unity          the game
    Scripts/                   20 .cs files, ~1,000 lines  <- the whole codebase
    Data/                      ScriptableObject instances (.asset) + GameTime.cs
      Buildings/  4 building definitions
      Parcels/    3 parcel definitions
      Clues/      2 notebook entries
    Prefabs/
      Player.prefab            the playable courier
      GameManager.prefab       singleton
      Global Clock Manager.prefab  singleton + clock UI
      Boss.prefab, TheBakery.prefab, TheBookshop.prefab, TownHall.prefab, House.prefab
      TabMenu/NotebookCanvas.prefab   the notebook UI
      TabMenu/Notebook/ClueNode.prefab, ClueLine.prefab
      TabMenu/Packages/PackageItem.prefab
      Art/FigmaImports/        19 sprite-only art prefabs (no logic)
    Animations/
      PlayerAnimator.controller
      FigmaImports/CourierRide_*.anim (8) + PlayerAnimator_FigmaCourier.overrideController
    Input/                     PlayerControls.inputactions, UI.inputactions
    Sprites/FigmaImports/      5 sprite sheets (16x16 families) + README
    Sprites/Tiles/             canal + bridge tiles
    Audio/                     EMPTY
    Resources/                 EMPTY
  _Sandbox/
    Andrii/     empty scene (1 object: Main Camera)
    Bogdan/     scene with 5 _Game prefabs + 2 clock test scripts
    Elif/       empty scene (1 object: Main Camera); her art lives in _Game/Sprites
    Gabriele/   8 animation clips + 2 sprites; _Game depends on these (see 3.6)
    Giulio/     Route Lab (out of scope for this guide)
  Settings/, TextMesh Pro/     URP + TMP boilerplate
```

---

## 3. The five systems

### 3.1 Clock — `Scripts/ClockManager/Global Clock Manager.cs` (164 lines)

A singleton (`GlobalClockManager.Instance`), `[DefaultExecutionOrder(-100)]`, `DontDestroyOnLoad`.

| Setting | Default |
|---|---|
| `gameClockStartHour` | 7 |
| `gameClockEndHour` | 24 |
| `realLoopTimeInMinutes` | 10 |

`ConversionRate = (24 - 7) * 3600 / (10 * 60)` = **102 game seconds per real second**.
So one 10-minute real loop = one 17-hour game day, and **1 real second ≈ 1m42s in game**.

It does **not** use `Time.deltaTime`. `FixedUpdate` accumulates `realTime` and walks a
second-by-second cursor, firing per-time subscribers. Because it is tied to `FixedUpdate`,
setting `Time.timeScale = 0` freezes the clock too.

Public surface:

- `StartClock()`, `StopClock()`, `StopClock(bool roundToMinute)`
- `TryAdvanceTo(uint gameTimeInSeconds)` — teleport the clock (returns false if backwards or past end)
- `GetCurrentGameTimeInSeconds()`, `GetCurrentTimeOfDay()`, `IsClockRunning`
- `ResetClock()`
- Events: `OnClockStarted`, `OnClockStopped`, `OnTimeOfDayChanged`
- `SubscribeToGameTime(GameTime, Action)` / `UnsubscribeFromGameTime`

`TimeOfDay` thresholds: Morning at `gameClockStartHour` (7), Midday 11:00, Afternoon 13:00,
Dusk 18:30, Night 20:00.

`Scripts/ClockManager/ClockTextUpdate.cs` (47 lines) renders `HH:MM` into two TMP labels and
greys them when the clock is stopped.

`Data/GameTime.cs` is the `hour/minute/second` struct used as the subscription key.
Note it lives in `Data/`, not `Scripts/`.

### 3.2 Player movement — `Scripts/Player/PlayerController.cs` (132 lines)

Uses the **new Input System message-based API**: `OnMove(InputValue)` and
`OnToggleBike(InputValue)` are called automatically by the `PlayerInput` component
(`PlayerControls.inputactions`, default action map `Gameplay`).

| Action | Key |
|---|---|
| Move | WASD |
| ToggleBike | Space |
| Interact | E |
| ToggleNotebook | Tab (in `UI.inputactions`) |

Movement is `Rigidbody2D.MovePosition` in `FixedUpdate` (not velocity), so it ignores collisions
as a force but still respects them as a position sweep. Speeds: walking 5, bike 10.

It exposes `Vector2 Facing` — the last non-zero input direction — which `PlayerInteractor` uses.

Animator parameters: `HorizontalMovement`, `VerticalMovement`, `PreviousHorizontalMovement`,
`PreviousVerticalMovement`, `Moving`, `OnBike` → four blend trees
(Walk, Idle, BikeIdle, BikeRide).

### 3.3 Interaction — `Scripts/Player/PlayerInteractor.cs` (38 lines)

On `Interact` (E) it does one `Physics2D.OverlapCircle` at
`transform.position + Facing * probeDistance` (default 1.0, radius 0.3) against
`interactableLayer` (serialised as `m_Bits: 8`, i.e. **layer 3 = `Interactable`**).
It then calls `Interact(gameObject)` on every `IInteractable` found on the hit collider.

`IInteractable` is a one-method interface:

```csharp
public interface IInteractable { void Interact(GameObject interactor); }
```

Implementations today: `BuildingDoor`, `BossNPC`, `ClueGiverInteractible`.

To make anything interactable: collider + layer `Interactable` + a component implementing
`IInteractable`. Nothing else. Select the player in Play mode with Gizmos on to see the probe.

### 3.4 Delivery loop — `BossNPC` / `BuildingDoor` / `ParcelInventory`

```
BossNPC.Interact(player)        -> ParcelInventory.Add(parcel)  x3
BuildingDoor.Interact(player)   -> ParcelInventory.DeliverTo(building)
                                -> removes every parcel whose .destination == building
ParcelInventory.AllDelivered    -> parcels.Count == 0
```

`BossNPC` gives its `parcelsToGive` array **once** (`alreadyGave`), then only comments on
whether everything is delivered. All feedback is `Debug.Log`.

Data: `ParcelDataSO { int parcelID; string description; BuildingDataSO destination; }`
and `BuildingDataSO { string displayName; }`.

`BuildingDoor` sits on a child of each building prefab, on layer `Interactable`, and holds a
reference to that building's `BuildingDataSO`.

### 3.5 Notebook / clues — `Scripts/TabMenu/`

```
TabMenu (on NotebookCanvas)      Tab toggles the panel
                                 -> GameManager.PauseGame()      (timeScale = 0)
                                 -> GlobalClockManager.StopClock()
                                 -> wires each tab button's onClick

NotebookTabPage                  builds the clue graph
                                 -> disables PlayerController + ClueInventory while open
                                 -> ClueNode.Refresh() shows only discovered entries
                                 -> draws a line for each clue.leadsTo that is also discovered

PackagesTabPage                  lists ParcelInventory.Parcels via PackageItem rows

ClueInventory (on Player)        HashSet<NotebookEntryDataSO> discovered
ClueGiverInteractible            IInteractable that grants an array of entries
```

`NotebookEntryDataSO { entryID, entryTitle, entryDescription, Clue[] clues,
List<NotebookEntryDataSO> leadsTo }` — `leadsTo` is the graph edge, and it is what the
notebook draws as a line.

### 3.6 Who owns what: `_Game` vs `_Sandbox`

The sandboxes are mostly **consumers** of `_Game`, not staging areas for it. Measured by reverse
dependency (which files outside `_Sandbox` reference each sandbox asset):

| Sandbox | Contents | Referenced from `_Game`? |
|---|---|---|
| `Andrii/` | one scene, 1 object (Main Camera) | no |
| `Elif/` | one scene, 1 object (Main Camera) | no — her art went straight into `_Game/Sprites/FigmaImports` and `_Game/Sprites/Tiles` |
| `Bogdan/` | one scene instancing 5 `_Game` prefabs, plus `TestClockSubscribe.cs` and `TestPauseClock.cs` | no — his real work is in `_Game/Scripts/ClueGivingSystem/`, `_Game/Scripts/Player/ClueInventory.cs` and `_Game/Scripts/TabMenu/Notebook/` |
| `Gabriele/` | one scene instancing 6 `_Game` prefabs, 8 `.anim`, `player.png`, `player_mirrored.png` | **yes — see below** |

For Gabriele the dependency runs **backwards**:

```
_Game/Prefabs/Player.prefab                 -> _Sandbox/Gabriele/Sprites/player.png
_Game/Animations/PlayerAnimator.controller  -> all 8 _Sandbox/Gabriele/Animations/*.anim
```

`player_mirrored.png` is used by `IdleLeft.anim` and `WalkLeft.anim`, so it is not orphaned.

Consequences:

- **`_Sandbox/Gabriele` is load-bearing.** Deleting or "tidying" it breaks the playable courier in
  `Main.unity`. It is the only sandbox with that property.
- The other sandboxes add nothing `_Game` lacks. Elif's and Bogdan's actual contributions live in
  `_Game` proper; their sandbox scenes are scratch.
- Bogdan's two scripts are self-contained (`TestClockSubscribe`, `TestPauseClock`) and used only by
  his own scene. No class-name collision with `_Game`.

---

## 4. Where to change what

| I want to… | Touch |
|---|---|
| Change loop length or day length | `Global Clock Manager.prefab` → `realLoopTimeInMinutes`, `gameClockStartHour/EndHour` |
| Change when it gets dark / time-of-day names | `GlobalClockManager.gameMiddayStartTime` etc. |
| React to a specific in-game time | `GlobalClockManager.Instance.SubscribeToGameTime(new GameTime(h,m,s), cb)` |
| Change walk/bike speed, 4-dir vs 8-dir | `PlayerController` fields on `Player.prefab` |
| Change interact key or distance | `PlayerControls.inputactions`; `probeDistance`/`probeRadius` on `PlayerInteractor` |
| Add a new interactable | Component implementing `IInteractable` + collider on layer `Interactable` |
| Add a building | New `BuildingDataSO` asset + prefab with a `BuildingDoor` child |
| Add a parcel | New `ParcelDataSO` asset + add it to `BossNPC.parcelsToGive` |
| Add a clue | New `NotebookEntryDataSO` + a `ClueNode` under `NotebookClueSpace` + a `ClueGiverInteractible` |
| Add a notebook tab | `TabMenu.tabs` array + a page component with `OnEnable/OnDisable` |
| Change the clock's on-screen format | `ClockTextUpdate.HandleClockTimeChanged` |
| Change what the pause menu does | `TabMenu.OnToggleNotebook`, `GameManager.PauseGame/ResumeGame` |

---

## 5. Traps — things that are quietly wrong right now

These are all real, verified against the current tree. None of them are your folder.

### 5.1 The parcels all have ID 0

`Data/Parcels/*.asset` were authored against an older class:

```yaml
m_EditorClassIdentifier: Assembly-CSharp::PackageDataSO
packageID: 1
```

but `ParcelDataSO` declares `parcelID`. `PackageDataSO` no longer exists. Unity matches YAML
fields by name, so `parcelID` stays `0` and the Packages tab renders `#0` for all three parcels.
Fix: rename `packageID` → `parcelID` in the three assets (or add
`[FormerlySerializedAs("packageID")]`).

### 5.2 The notebook adds its button listeners again on every open

`TabMenu.OnToggleNotebook` calls `tab.tabButton.onClick.AddListener(...)` inside the "opened"
branch. Every time you open the notebook, another listener is added. After N opens a tab click
fires N times. Fix: wire listeners once in `Start()`, or `RemoveAllListeners()` first.

### 5.3 Interaction assumes the target has the inventory

`BuildingDoor.Interact` and `BossNPC.Interact` do:

```csharp
interactor.TryGetComponent(out ParcelInventory inventory);
inventory.DeliverTo(building);   // inventory can be null
```

`TryGetComponent` returns a bool that is ignored. If anything other than the player walks into
range (or the component is removed), this throws. Same pattern in `ClueGiverInteractible`
with `ClueInventory`.

### 5.4 The Figma courier art is not used by the game

This is the big one.

- `Player.prefab` → `PlayerAnimator.controller`
- `PlayerAnimator.controller` → 8 clips in `Assets/_Sandbox/Gabriele/Animations/`
- those clips animate `_Sandbox/Gabriele/Sprites/player.png` (288×480)
- `Player.prefab`'s `SpriteRenderer.m_Sprite` is that same `player.png`

So the playable courier in `Main.unity` is **Gabriele's sprite**. The Figma pipeline exists and is
complete, but nothing in `Main.unity` points at it.

The bridge is `_Game/Animations/FigmaImports/PlayerAnimator_FigmaCourier.overrideController`. It
maps all eight base clips to the Figma ones:

```
IdleRight -> CourierRide_IdleRight      WalkRight -> CourierRide_WalkRight
IdleLeft  -> CourierRide_IdleLeft       WalkLeft  -> CourierRide_WalkLeft
IdleDown  -> CourierRide_IdleDown       WalkDown  -> CourierRide_WalkDown
IdleUp    -> CourierRide_IdleUp         WalkUp    -> CourierRide_WalkUp
```

It is referenced only by `Player_Figma_Courier.prefab` (which no scene uses) and by the Route Lab
scene in `_Sandbox/Giulio`. `Player.prefab` still points at the base controller, so the override
never takes effect in the real game.

Consequence: editing `Courier_SpriteSheet.png` or `CourierRide_*.anim` changes nothing you can see
in Play mode.

To switch `Main.unity` over: assign that override controller to `Player.prefab`'s Animator and set
`SpriteRenderer.m_Sprite` to a frame from `Courier_SpriteSheet.png`. Do that **before** touching
`_Sandbox/Gabriele` — the base controller still needs it until the switch is made.

### 5.5 Only one sorting layer exists

`ProjectSettings/TagManager.asset` defines exactly one sorting layer, `Default`. Sprite
draw order is therefore decided by `Sorting Order` numbers and by Y-up position only.
The courier will render in front of or behind props depending on hard-coded order values.
Adding `Ground / Props / Characters / Overlay` is the prerequisite for any depth sorting.

### 5.6 Everything is one assembly

No `.asmdef` anywhere. Any compile error blocks the entire project, and every type is global.
That is fine at 1,000 lines and painful at 10,000. Also: `Assembly-CSharp` means editor-only
code (`#if UNITY_EDITOR`) is the only way to keep editor tooling out of builds.

### 5.7 Singletons own the scene

`GameManager` and `GlobalClockManager` both `DontDestroyOnLoad` and destroy duplicates. If two
scenes each contain one, the survivor is whichever ran `Awake` first, and the other scene's
references are destroyed objects. Right now only `Main.unity` is in the build, so it is fine —
but adding a second build scene will bite.

### 5.8 Empty folders that look meaningful

`_Game/Audio/` and `_Game/Resources/` contain zero files. Nothing loads from `Resources`;
`Resources.Load` is not used anywhere.

### 5.9 The clock rounds when it stops

`StopClock()` floors `realTime` to the displayed minute. That is why opening the notebook at
10:37 shows 10:37 and not 10:38 when you close it. `StopClock(false)` skips the rounding.

---

## 6. How to read the code in 20 minutes

1. `GameManager.cs` — 41 lines, proves there is no hidden architecture.
2. `Global Clock Manager.cs` — the only "system" with real logic.
3. `PlayerController.cs` + `PlayerInteractor.cs` — input and the interaction contract.
4. `BossNPC.cs` → `ParcelInventory.cs` → `BuildingDoor.cs` — the whole delivery loop, 80 lines.
5. `TabMenu.cs` → `NotebookTabPage.cs` → `PackagesTabPage.cs` — the whole UI, 200 lines.

Then open `Main.unity` and expand the eight roots. Everything you can see in the game is one
of those eight prefabs.

---

## 7. Verify it yourself (5 minutes in Play mode)

1. Open `Main.unity`, press Play.
2. Walk with WASD. Space toggles the bike (speed 5 → 10). Watch the clock at the top.
3. Walk to the Boss, press **E**. Console should print
   `Boss: Here are 3 parcels to deliver! Good luck!`
4. Press **Tab**. The clock and time-of-day text turn grey, the game freezes,
   the Packages tab lists three parcels — **each showing `#0`**, which is trap 5.1.
5. Close the notebook, walk to a building door, press **E**. Correct building prints
   `Thank you for the delivery!`, wrong one prints `Wrong address!`.
6. Select the Player, enable Gizmos, and watch the yellow probe circle follow `Facing`.

If step 3 or 5 does nothing, the collider is not on layer `Interactable` (index 3) or the
`PlayerInteractor` mask was changed.

---

## 8. Git hygiene specific to this project

- Every asset has a `.meta` with a GUID. **Commit `.meta` files with their asset**, always.
  Deleting or regenerating a `.meta` silently breaks every prefab that referenced it.
- Scenes and prefabs are YAML. Two people editing one scene = guaranteed conflict.
  Prefer editing prefabs; scenes should mostly be containers.
- The repo has no `.gitattributes` for Unity, so line endings and YAML merges are on you.
- `_Sandbox/` is per-person. `Main.unity` and `_Game/` are shared.
- **Exception: `_Sandbox/Gabriele/` is not scratch.** `Player.prefab` and `PlayerAnimator.controller`
  reference it, so deleting or moving it breaks the player in `Main.unity`. See 3.6.
- Large binary art goes through the `Assets/_Game/Sprites/` sheets, not loose PNGs.
