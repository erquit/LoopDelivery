# Loop Delivery · Phase 4 Play Mode report

18 December 2026 · Unity 6000.3.26f1 · [Gallery and audio](../Index.html)

## Time to the fountain credits

**18:47 elapsed, 720 assertions passed.** The [continuous run](Playthrough.txt) used a paired keyboard to cover 1,952.2 tiles across eight scenes. It followed four Tuesdays through Wednesday and returned to free walk. It used the real clock, the Notebook’s wait and restart choices, and no position or time injection.

This is a pacing estimate for a player who knows the route. The driver read 1,320 words at 150 words per minute plus 0.65 seconds per line, for 598.2 seconds of modeled reading. It took optional trips for the board, the flask, the photograph and a first look at the tower. Choosing different errands or exploring unfamiliar streets changes the duration.

| Elapsed | Milestone | What happened |
| --- | --- | --- |
| 00:00 | 23:59 at the depot | Examined the label and woke at 07:00. |
| 04:32 | First sign-off | Four signatures and the twins’ exchange were complete. |
| 05:01 | Tuesday two briefing complete | Saved Rosa’s oven at 07:10 and used Tab when the bridge rose at 08:15. |
| 09:24 | Tuesday three briefing complete | Learned the sender, recipient and code. Reached Arthur without the parcel at 08:31. |
| 13:05 | Tuesday four briefing complete | Collected #0000, saved the oven at 07:08, crossed by 07:30 and reached the tower at 08:00. |
| 15:47 | Wednesday free walk | Received the permanent staff pass, then visited the residents. |
| 18:47 | Fountain credits | Sat at the fountain and returned to the square. |

The direct trip on foot reached Arthur at **08:45**, with about 13 real seconds to spare. The bike reached Arthur at **08:00** via Rosa with about 53 real seconds left. The clock advances at 1.14 game minutes per real second outdoors. [Movement settings and timing](../../Tools/Oakhaven/Audio.md) · [Route distances](Pacing.txt)

## Sound

All 60 imported clips use Decompress On Load. [The listener log](Audio.txt) shows one listener and no footsteps while riding. The delivery sequence was bearings, maps, wheel, valve, at 0.000, 0.465, 0.955 and 1.406 seconds. The extra chord landed at 2.020 seconds. The staff pass appeared within 17 ms of that cue in this run.

The [eight samples](../Index.html#audio) were recorded at the game listener. Compare stone and wood, board and bike, the barge and midnight, then the four signatures and their Wednesday resolution. The gallery WAVs are mono at 24 kHz. The Editor used 48 kHz output and the existing master volume control.

## What each run covers

| Evidence | Result | Method |
| --- | --- | --- |
| [Story and clock boundaries](Story.txt) | 730 checks passed, eight scenes | Input System actions, reachable approach positions, clock jumps around deadlines |
| [Early discoveries](Early.txt) | 257 checks passed, seven scenes | Solved the address on Tuesday one, finished on Tuesday two without the optional favors |
| [Direct walk](Foot.txt) | 202 checks passed | Discovery accelerated first, then keyboard travel from the depot to the tower with no vehicle |
| [Dialogue advanced immediately](Keyboard.txt) | 507 checks passed in 7:44 | Continuous keyboard travel, all four Tuesdays and the Wednesday tour |
| [Sound triggers](SoundRun.txt) | 384 checks passed | Accelerated route with real motion samples, a scheduled barge and listener capture |
| [Scene links](SceneTravel.txt) | 14 passages passed | Door circuit from the scene phase, before adding quest locks |
| [Map and layout](Layout.txt) | 40 map stops, zero route issues | Checked accessible approaches from each arrival and moved the bakery with its map, window and collision |
| [Title and pause](Title.txt) | Two fresh starts | Checked credits, Escape, settings, menu return and a single player, clock, camera, listener, music player and event system |
| [Conversations](Conversations.txt) | 171 conversations, 215 lines | Validated 28 return lines and 19 Predict shortcuts, then edited, saved, reimported, reordered and undid changes on an isolated copy |

### Clock and interactions

- The bakery kept its ordinary window before 07:30. Without the valve it caught fire at 07:30 and displayed the late window. Early delivery showed the saved window. A previous promise earned a warm roll on the last morning.
- The crossing was walkable at 08:14, blocked at 08:15 and 08:44, and walkable again at 08:45. The 09:00 porch notice replaced the 08:59 delivery prompt. Dialogue, map, Notebook and interiors paused the street clock.
- The story test mounted, moved and parked with C and Space. It interrupted Marta, returned to the unread lines, collected her signature and checked her follow-up. At the pier it interrupted the angler and recovered the unseen Old Town clue. Standard Predict worked on a later Tuesday. The twins exchanged coffee and lemon gelato without a timer or spill.
- The map checks compared the on-screen courier against the active map image and player coordinates with a tolerance of 0.065 tiles. The screen arrow and corner compass both pointed toward the locked bakery. Tests also checked distance after closing M, the Notebook pin across the depot threshold and the Enter selection on M.
- The workshop took the mainspring, the switch stabilized the graph and midnight advanced to 00:01. The two routes exercised both Wednesday choices. The long route visited the twins, the brothers, Elia and Arthur, then the fountain credits and the return to free walk.

## Editor and evidence files

[Open the gallery](../Index.html) for the controls, the M map, the street arrow and every district and interior. The gallery links and media files passed local checks. The in-app browser blocks local file URLs, so its optional arrow-key viewer was not tested interactively. Clicking an image also links to its original PNG. The Phase 2 archive predates the story HUD. Character scale and the upper tower framing remain with the artist.

[Build Settings](BuildSettings.txt) contain the title followed by Main and seven streamed scenes. The local delivery consists of the project and Play Mode captures. No standalone executable was built. The reopened Unity session reported zero compile or runtime errors. Unity AI Toolkit separately warned of an account API timeout.

## Repeat a check

Use Unity 6000.3.26f1 with the project’s Pipeline package, Unity CLI and PowerShell 7.3 or later. Open the saved Main scene by itself in Edit Mode. From the project directory, select one command. Entering a test starts a new Play Mode session. Leave input to the test until it returns to Edit Mode.

```powershell
./Tools/Oakhaven/VerifyRoute.ps1 -CheckOnly
./Tools/Oakhaven/VerifyRoute.ps1 Story -Capture
./Tools/Oakhaven/VerifyRoute.ps1 Early
./Tools/Oakhaven/VerifyRoute.ps1 Foot
./Tools/Oakhaven/VerifyRoute.ps1 Keyboard
./Tools/Oakhaven/VerifyRoute.ps1 Playthrough -WordsPerMinute 150 -Capture
```

[VerifyRoute.ps1](../../Tools/Oakhaven/VerifyRoute.ps1) watches the selected report for success or a failed assertion. The Play Mode checks use a temporary keyboard paired to the player and a copy of the input settings in memory. The script restores the Editor's background tick setting. Each test replaces its own text log. Capture replaces the associated screenshots. Foot, Keyboard, Playthrough and SoundRun also update listener recordings. Preserve a copy of the gallery first if comparing two versions.

The measurements in this report come from the Editor checks under [Scripts/Editor/Oakhaven](../../Assets/_Game/Scripts/Editor/Oakhaven/) invoked directly via Unity CLI. The PowerShell helper groups the same CLI steps for future runs. Its syntax was checked separately. It did not drive this recorded session.
