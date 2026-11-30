# Ward 13 development progress

## Audit baseline

- Git branch `ward13_ai_development` tracks `origin/ward13_ai_development`. The working tree already had edits to `Packages/manifest.json` and `Packages/packages-lock.json` associated with Unity MCP.
- `Team_Notes.txt` is Abid's collaboration test. `Assets/Readme.asset` is the Unity URP Empty Template readme. No existing `AGENTS.md`, repository README, or standalone approved design document was found in the workspace audit. Existing documentation was preserved.
- Project content lives mainly under `Assets/_Ward13`, with separate folders for scenes, scripts, prefabs, hospital content, animations, audio, data, input, materials, models, UI, and VFX. `Assets/Haider_AITest.unity` is outside that directory. Prototype and backup scenes remain in the project.
- Live Unity MCP reported Unity 6000.6.2f1 and zero Console errors. The active scene was `Assets/_Ward13/Scenes/VerticalSlice/Hospital_V2.unity` at build index 5. The Editor already reported it as dirty at the start of the audit.

## Step 6.1.1 hierarchy inspection

| Root | Live observation |
|---|---|
| `Main Camera` | Active, includes `ThirdPersonCamera` |
| `Directional Light` | Active |
| `PlayerSpawnPoint` | Active |
| `PlayerSpawner` | Active |
| `Hospital_Floor` | Active, includes a BoxCollider |
| `Hospital_Structure` | Inactive, 23 direct children |
| `Architecture_Test` | Active, no children |

Direct children of `Hospital_Structure` include `Entrance_Lobby`, `Reception_Waiting`, `Main_Corridors`, `Patient_Wing`, `Clinical_Wing`, `Nurse_Station`, `Pharmacy`, `Admin_Records`, `Elevator_Area`, `Stairs`, `Cafeteria`, `Emergency_Area`, `Hospital_Doors` (empty), eight door pivots, and two floor-tile test roots. This existing inactive layout and its references need to be considered when reviewing the hierarchy plan.

## Existing work and verification limits

- Main menu and settings UI, character selection, spawner, player prefabs and character placeholders, movement, animation, and camera scripts exist. Both character selection and `SceneLoader.LoadHospital()` already target `Hospital_V2`. Selection uses an in-memory static string and the spawner has no default selection. End-to-end selection, spawning, animation, and persistence still need gameplay verification.
- The active camera has `ThirdPersonCamera`, whose implementation uses a sphere cast for collision. Runtime collision behaviour was outside this read-only audit.
- Existing interaction code covers `PlayerInteraction`, `IInteractable`, doors, locked doors, item pickup, inventory, document inspection, and inspection management. `DocumentPanel` appears in third-person prototype scenes, so UI wiring on the main route still needs verification. Horror trigger and effects scripts and a trigger prefab also exist.
- Hospital and Ward 13 blockouts and vertical-slice scenes exist. All ten Hospital V2 architecture prefabs are present under `Assets/_Ward13/Hospital_Assets/Hospital_V2/Prefabs/Architecture`. They cover walls, windows, a corner, a pillar, single and double doorways, single and double doors, a ceiling, and a ceiling fixture. The ceiling prefab has a BoxCollider. The fixture prefab has no Unity Light component, consistent with functional lighting being a later pass. The handover reports previous module tests, which this audit did not rerun.
- Dr. Hale AI is already prototyped. The project has enemy perception, patrol, alert, chase, search, and return states, player stealth code, a separate AI test scene, and an Editor setup script. Remaining work is to verify and integrate the prototype into the main route and test gameplay.

## Hospital V2 Phase 6 plan

Step 6.1.1 is complete as a read-only inspection, and the initial audit has been approved. The follow-up [Hospital V2 layout recovery](HOSPITAL_V2_LAYOUT.md) documents all 168 descendants of the inactive blockout, the separate floor, and all ten architectural prefabs. It records the approved 40 × 45 m footprint and four room centers, alongside the measured blockout. The existing floor is 80 × 100 m, the four center offsets differ, and the older standard ceiling underside is Y = 3.45 versus the approved Y = 3.2.

Before construction, Unity reported the scene as dirty and the test object was absent throughout the hierarchy. A temporary Unity serialization of the live scene matched the saved file byte-for-byte. The live scene stayed open and the original file was untouched during that check.

Phases 6.1–6.3 were built and saved in `Hospital_V2` on `ward13_ai_development`. The construction root includes organized architecture and environment parents, a single 40 × 45 m floor at Y = 0, and 86 linked exterior wall modules extending to Y = 3.2. The older floor was deactivated, and the inactive `Hospital_Structure` was preserved. The saved scene comparison found no removed serialized objects. The only changes to existing records were the new root reference and older floor activation.

Unity MCP confirmed 87 enabled colliders on active objects, one per wall module and one on the floor. Wall seam and overlap measurements were within 0.001 mm of zero. The Unity Console reported zero errors. Captures are available in [top-down](Captures/Hospital_V2_Phase6_Top_1.png) and [perspective](Captures/Hospital_V2_Phase6_Perspective_1.png) views. Gameplay was outside this pass.

The approved [annotated floor plan](HOSPITAL_V2_FLOOR_PLAN.svg) is implemented in the saved `Hospital_V2` scene. Phases 6.4–6.6 added shared partitions, department and circulation anchors, 13 door or frame bays, seven window bays, and the open circulation network. D05 and D07 remain open. The construction retains the lobby overflow and reserves the junction, elevator lobby, and stairwell for future work. See the [as-built layout and verification](HOSPITAL_V2_LAYOUT.md#as-built-in-phases-6466) for clear dimensions, static and Play Mode test results, and five Unity screenshots.

The 1.00 m wide Abid controller passed all 13 bays in both directions in Play Mode, and all 11 door assemblies opened and closed through their interaction method. The service chase is outside the accessible circulation network.

Phases 6.7–6.8 were approved. Two lobby piers, corner and door trims, a flush apron, a modular elevator cabin, and a guarded switchback stair are installed. Elevator doors remain parked open and floor controls are visual pending gameplay integration. See the [as-built Phase 6.7–6.8 notes and captures](HOSPITAL_V2_LAYOUT.md#as-built-in-phases-6768).

Phases 6.9–6.11 are built, verified, and saved. Complete modular ceiling coverage, 72 fluorescent fixtures, a tiled slab finish, and apron parapets are installed. The stair approach and close camera framing were refined. All three selection buttons and player spawns passed automated Play Mode checks. Each controller passed every doorway in both directions, and simulated W, Shift, E, and mouse input exercised the existing systems. Unity reported zero errors and warnings. See the [final architectural verification and thirteen captures](HOSPITAL_V2_LAYOUT.md#as-built-in-phases-69611).

The architectural milestone is ready for review. Remaining follow-up includes a hands-on gameplay and target-hardware performance pass, close camera checks in tight corners, and the later furnishing, medical equipment, signage, and story work. The realtime lighting is usable without a bake. Baking static fill can be assessed after performance profiling.

| Step | Planned work |
|---|---|
| 6.1 | Complete. Organized construction parents and preserved existing references. |
| 6.2 | Complete. Installed and verified the floor and boundaries. |
| 6.3 | Complete. Exterior shell installed and verified. Approved openings added in 6.5. |
| 6.4 | Complete. Shared walls and department layout installed. |
| 6.5 | Complete. Thirteen door or frame bays and seven glazing bays installed. |
| 6.6 | Complete. Corridor and junction layout verified. |
| 6.7 | Complete. Installed lobby piers, structural trims, and entrance apron. |
| 6.8 | Complete for architecture. Installed elevator cabin and staircase, with future elevator logic and camera review recorded. |
| 6.9 | Complete. Linked ceiling modules cover the hospital, including the retained cabin ceiling and raised stairwell roof. |
| 6.10 | Complete. Emissive fixtures, realtime interior lighting, and basic floor finish are installed. |
| 6.11 | Complete for this architectural pass. Scene saved after geometry, controller, input, camera, and Console checks. |

After architecture, add furniture, medical equipment, signage, functional lighting, environmental details, and story integration.

## Remaining game development

1. Finish the normal hospital and verify character persistence and scene transitions. Integrate hospital objectives, the story lead-in, and the elevator transition into Ward 13.
2. Complete Ward 13 and its main puzzle route, including fuse and generator, keypad and locker, X-ray and medical records, and CCTV progression. Integrate story documents, environmental clues, and Patient 27.
3. Integrate and test Dr. Hale patrol, detection, chase, and search. Build practical hiding interactions and develop the Burned Section and its Burned Nurse and Crawling Patient concepts according to main-route priorities.
4. Complete the final exit puzzle and ending. Add audio and horror atmosphere, playtest from the menu to escape, optimize for target hardware, and produce a final playable build.
