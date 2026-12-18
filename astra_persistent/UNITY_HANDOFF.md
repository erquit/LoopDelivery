# Loop Delivery · Unity handoff

Working copy on `main`, 18 December 2026. Project root [Loop Delivery](../Loop%20Delivery/). Changes are in the shared working directory, with no branch or commit. Keep the existing design edits, local art packs and sandbox dependencies in place. The reference revision is `68b3bee`.

## Start here

**Play from TitleScreen or Main.** At 23:59, press E by parcel #0000. At dawn, collect the mail and walk out of the depot to start the street clock. The requested deliverables are the Unity project and [Play Mode gallery](../Loop%20Delivery/Screenshots/Index.html). There is no standalone build.

Use WASD or the arrow keys to move. E interacts or continues. Esc backs out or pauses. Enter predicts a familiar line or picks the middle action. C rides the borrowed skateboard and Space toggles the unlocked bike. Select a destination with Tab or M. Tab also offers W to wait and R to restart Tuesday. Review the preview and press E to confirm.

- [Design guide](Field_Guide.html), [GDD](MASTER_GDD.md), [writing](Writing.md), [accepted proposals](Idea_Checklist.md), [layout notes](MAP_HANDOFF.md) and [scene kit](Scene_Kit/). The Field Guide takes precedence. Guide four Tuesdays while rewarding early discoveries.
- Keep S1, Q1–Q3, O1–O3 and T1. Exclude S2. Teo and Ada exchange coffee and lemon gelato with no timer, swan or spill. Character heights and tower framing are reserved for the artist.
- Keep the original E keycap and Tab UI, including the `NotebookCanvas` Courier Ledger with Notebook, Packages and Tasks. Permanent notes sit under I Remember. Parcels, signatures and active favors sit under Today. Keep the map lock and confirmed time previews.

## Project map

Unity 6000.3.26f1, Unity CLI 1.3.0. Open `Assets/_Game/Scenes/Main.unity` for direct testing. `TitleScreen` is first in Build Settings. `Main` holds one TownSession and a separate Fountain Square root. It streams the other seven zones additively. Play from Main or TitleScreen, as district scenes contain no independent player.

| Exterior | Enterable interior |
| --- | --- |
| Main | PostOfficeInterior |
| CanalDocks | GinoHouseInterior |
| OldTown | MeridianAtelierInterior |
| ClockTowerHill | ClockTowerWorkshop |

- **Move a landmark** with **Tools → Loop Delivery → Layout and travel**. Move its Site parent to bring its art, interaction and collision along. Refresh the map from the open scene. See [Layout.md](../Loop%20Delivery/Tools/Oakhaven/Layout.md). Avoid full district regeneration after hand edits.
- **Edit conversations** with **Tools → Loop Delivery → Conversations**. The live assets are under `Assets/_Game/Data/Oakhaven/Story/Lines`. Search by speaker, phrase or event. Change lines, return reminders, Predict and captions. Check and Save. [Editing guide](../Loop%20Delivery/Tools/Oakhaven/Conversations.md). Avoid rerunning the one-time StorySetup.LoadScript importer over hand edits.
- **Tune the route** in `Assets/_Game/Data/Oakhaven/Route.asset`. Speeds, clock rate, cutoffs, codes and transition lengths are serialized. `Story.asset` holds dispatches, notes and dialogue references.
- **Runtime** lives in `Assets/_Game/Scripts/Oakhaven`. TownSession handles travel. DeliveryGame partials in Story handle the loop, districts, journal and interactions. RouteProgress owns today’s state and the persistent clue and parcel references. Presentation contains the HUD, dawn and dialogue. Existing player, clock, dialogue and Tab components are extended. Map code is in `Scripts/Minimap/Oakhaven`.
- **Art** uses local LimeZu assets including 14 Character Generator residents, local downloads and existing project art. Authoring utilities are in `Tools/Oakhaven`. Leave `_Sandbox` dependencies intact.

## Verification and evidence

[Play Mode gallery](../Loop%20Delivery/Screenshots/Index.html) · [Final report](../Loop%20Delivery/Screenshots/Verification/Phase4.md) · [Build Settings](../Loop%20Delivery/Screenshots/Verification/BuildSettings.txt)

- [Room and street checks](../Loop%20Delivery/Screenshots/Verification/Layout.txt) found 40 map stops, 14 exits and no disconnected interactions in the eight gameplay scenes. The bakery edit moved Rosa, the oven window, the footprint and the map together. Restoring it produced the original map PNG byte for byte.
- [Four Tuesdays](../Loop%20Delivery/Screenshots/Verification/Story.txt) passed 730 assertions through the Wednesday staff pass, credits and return to free walk. This accelerated route uses reachable approach cells and advances to exact clock boundaries. Both map views check the portrait against the active map image and the courier’s world position. Both direction arrows are checked against the bearing to Rosa.
- [Early discoveries](../Loop%20Delivery/Screenshots/Verification/Early.txt) passed 257 assertions on an alternate two-Tuesday route. It covers the automatic midnight reset, skipped optional favors, collecting the parcel at Beppe's counter and the ordinary E ending.
- [Editing dialogue](../Loop%20Delivery/Screenshots/Verification/Conversations.txt) checked 171 conversations, 215 lines, 28 return lines and 19 Predict shortcuts. The editing test used an isolated copy for save, reimport, reorder and undo. The live route also verifies interruptions and follow-ups for Marta and the angler.
- [Title and pause](../Loop%20Delivery/Screenshots/Verification/Title.txt) checked both menu returns and fresh starts. The 23:59 opening had a single courier, clock, camera, listener, event system and music player. No previous pass survived.

## Sound and pacing

The shared StreetAudio component and [Soundtrack.asset](../Loop%20Delivery/Assets/_Game/Data/Oakhaven/Soundtrack.asset) cover eight locations, the door and movement sounds, tactile delivery cues, the drawbridge bell and barge horn, the rewind, the midnight pause and the Wednesday chord. The user chose **Decompress On Load** for all 60 clips. Keep the existing master volume control. See [Audio and pacing](../Loop%20Delivery/Tools/Oakhaven/Audio.md).

The [route survey](../Loop%20Delivery/Screenshots/Verification/Pacing.txt) uses 2.85, 4 and 5.25 tiles per second and 1.14 game minutes per second outdoors. The [on-foot test](../Loop%20Delivery/Screenshots/Verification/Foot.txt) crossed at 07:51 and reached Arthur at 08:45. This leaves about 13 real seconds to spare. Discovery was accelerated before timing the final morning. The [immediate-dialogue run](../Loop%20Delivery/Screenshots/Verification/Keyboard.txt) took 7 minutes 44 seconds across 1,733 tiles with ordinary keyboard movement through all four Tuesdays and Wednesday.

[Audio events](../Loop%20Delivery/Screenshots/Verification/Audio.txt) show the four signature sounds followed by the fifth at 2.020 seconds. The order in this playthrough was bearings, maps, date wheel, valve. The game stores the order of the last completed card. The [accelerated sound check](../Loop%20Delivery/Screenshots/Verification/SoundRun.txt) also exercised the barge horn and the full receipt. No footsteps played while riding.

**Timed completion.** [The reading-paced run](../Loop%20Delivery/Screenshots/Verification/Playthrough.txt) passed 720 checks. It reached Wednesday free walk at 15:47 and the fountain credits at 18:47. The driver used a keyboard, modeled 150 words per minute plus 0.65 seconds per line, and took the board and bike detours. Actual player times will vary. Arthur was reached at 08:00 by bike after the bakery stop.

## Continuing work

See [the report](../Loop%20Delivery/Screenshots/Verification/Phase4.md) for run types and [VerifyRoute.ps1](../Loop%20Delivery/Tools/Oakhaven/VerifyRoute.ps1) for the corresponding CLI commands. The Unity Console reported no compilation or runtime errors. The Unity AI Toolkit separately logged an account API timeout warning. The gallery’s file links and media were checked locally. Its optional keyboard viewer could not be exercised in the in-app browser, which blocks file URLs.
