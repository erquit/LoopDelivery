# Scenes and route checks

The scene pass uses the saved Unity project on 6000.3.26f1, the player's Input System bindings, a 16-pixel grid and Play Mode Game View captures. See [the gallery](../Index.html), [layout checks](Layout.txt) and [the 14 passages](SceneTravel.txt).

- In Edit Mode, `Oakhaven.EditorTools.RouteAudit.Inspect(false)` opens each saved scene, projects the player's capsule bounds on a quarter-tile grid, and checks whether every interaction has a reachable approach. It also checks the map projection, stop IDs and exit destinations.
- `RouteAudit.MoveProof()` moves the entire bakery site, refreshes the map, checks Rosa, the oven window, the building footprint and map marker, then restores the site. It checks that the original PNG is reproduced byte for byte.
- The Phase 2 Play Mode circuit selects and locks a stop with M, Down, Enter and M. It positions the courier on a reachable tile near each entrance and sends E through Unity's Input System. At every arrival it checks the landing offset, pin, camera, event system and player count. This isolates the scene links before adding story locks. The gameplay pass exercises those locks separately.
- A virtual keyboard and a temporary in-memory copy of Unity's input settings keep the Play Mode probes independent of Editor focus. They are discarded on leaving Play Mode. There is no need to change input settings for normal play.
- The CLI's historical log includes temporary compilation errors while the map's partial class was being added. The completed scene pass reported zero current compiler errors and zero Play Mode errors. Unity AI Toolkit separately reported a warning about account API availability.

Only the map and active objects are shown in the Phase 2 captures. The clock, story prompts and notebook are added during the gameplay pass.
