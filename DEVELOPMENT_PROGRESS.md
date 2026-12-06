# Ward 13 development progress

## Current checkpoint · Hospital V2 Phase 7.3.7B

- The isolated signage and graphics prototypes are complete and accepted. B-R1 evidence review, B-R2 visual acceptance and B-R3 optimization and technical validation are complete. The R3.9 scene-owned interaction HUD and R3.9V launcher hardening are implemented and accepted. The R3.9V-C continuous input-driven target switch passed and is accepted.
- B-R4 human acceptance is formally complete and approved. Human gameplay passed 163/163, Editor restoration passed 7/7 separately, and 39/39 graphic treatments and all eight optimized textures were accepted. The independent automated matrix has 88 Passed, 20 Not Tested, zero Partial and zero Failed. [B-R4 closure](HOSPITAL_V2_PHASE_7_3_7B_R4_4_2_CLOSURE_REPORT.md)
- R6.3 remains the published checkpoint at `cbfbe283443e4a467c5b31ab64c760135c466267`. B-R5.1 preparation is complete and accepted. Its historical inventory was 457 proposed, eight local and five conditional paths. B-R5.1A.1–A.3 completed with 10/10 separate manual access checks. B-R5.1A.4 closed all five decisions and finalized 469 proposed paths, eight local paths and zero conditional or unexpected paths. B-R5.1A is complete and ready for formal acceptance. [Final manifest](HOSPITAL_V2_PHASE_7_3_7B_R5_1A_PUBLICATION_MANIFEST.csv). The verification hash is recorded externally to avoid self-reference. B-R5.2 and B-R5.3 require separate authorization. [Decision resolution](HOSPITAL_V2_PHASE_7_3_7B_R5_1A_RESOLUTION_REPORT.md). Permanent signage installation, functional elevator implementation and Phase 7.3.7C have not started. [Project-lead approval](HOSPITAL_V2_PHASE_7_3_7B_R5_1_APPROVAL.md) · [Preparation report](HOSPITAL_V2_PHASE_7_3_7B_R5_1_PREPARATION_REPORT.md)

## Historical checkpoint · Hospital V2 Phase 7.3.6C8

- The project lead confirmed M1–M7 on the original configuration. C8 applied and saved only the approved C5, P25 and X4 positions and three X4 accessory translations. N4 remains unchanged.
- All three production characters reached the 46 regression waypoints each. The saved alignment measured 12 mm rear clearance for each corrected cabinet. The full 418-pose door sweep passed, and the placement register preserves the original anchors alongside installed coordinates.
- The cleanup refresh was followed by MCP ping timeouts. Read-only connectivity recovered in R2.1, R3 passed the post-cleanup integrity gate, and R4 reconciled the documentation. R5 post-correction human acceptance passed 17/17 consolidated checks across Abid, Areeba and Haider. R6.1 and R6.2 verified the publication package. The project lead explicitly authorized R6.3 publication of the reviewed 239 paths and six position overrides in one atomic commit. [Implementation and recovery](HOSPITAL_V2_PHASE_7_3_6C8_IMPLEMENTATION.md) · [Pre-correction manual evidence](HOSPITAL_V2_PHASE_7_3_6C8_MANUAL_EVIDENCE.md) · [R5 checklist](HOSPITAL_V2_PHASE_7_3_6C8_HUMAN_ACCEPTANCE.md)
- The project lead accepted the Phase 7.3.7A and 7.3.7A2 audits and selected Alternative B — Balanced for controlled trials. Permanent environmental implementation requires separate authorization. [Environmental approval record](HOSPITAL_V2_PHASE_7_3_7A2_PROJECT_LEAD_APPROVAL.md)

### Approved phase sequence

1. C8-R4 — Documentation reconciliation, completed.
2. C8-R5 — Post-correction human acceptance, passed.
3. C8-R6 — Published and verified at `cbfbe283443e4a467c5b31ab64c760135c466267`.
4. Phase 7.3.7B — Isolated prototypes and B-R4 acceptance approved. B-R5.1 publication preparation authorized.
5. Phase 7.3.7C — Environmental placement trials.
6. Phase 7.3.7D — Isolated functional elevator implementation.
7. Phase 7.3.7E — Permanent environmental improvements and regression.
8. Phase 7.3.7F — Environmental acceptance and publication.
9. Phase 7.3.6D — Final visual and standalone performance validation.

## Historical checkpoint · Hospital V2 Phase 7.3.6C1–C7

- Phase 7.3.6B was approved and published at `93eca90975e141e40516ee6ce93324072847a284`. The directly queried remote matched and the working tree was clean before C2.
- C2–C7 gathered stair camera and Lounge grounding telemetry, focused door checks, four reversible cabinet comparisons, IV and Nurse Station views, and two temporary NavMesh profiles. The original layout was restored, temporary data and harnesses were removed, and the final Unity integrity checks passed.
- At the C1–C7 review gate, human free-look, door targeting and swing-boundary tests, moving IV sorting and hosted-equipment inspection were pending. The current C8 checkpoint above records subsequent manual testing and the remaining approval gates. No production AI navigation scope is approved. [Investigation report](HOSPITAL_V2_PHASE_7_3_6C_INVESTIGATION_REPORT.md) · [Issue register](HOSPITAL_V2_PHASE_7_3_6C_ISSUE_REGISTER.md) · [Visual review](HOSPITAL_V2_PHASE_7_3_6C_VISUAL_REVIEW.html)

The project lead approved publication of Phase 7.3.6B, its automated results and the preserved outstanding manual checks. Phase 7.3.6C packages C1–C7 are authorized, including temporary cabinet and navigation trials. Permanent corrections, C8 and Phase 7.3.6D require later approval.

## Historical checkpoint · Hospital V2 Phase 7.3.6B

- Phase 7.3.6A is published at `fdd73ac47ee0506192224dda264787bde493b201`. Local and directly queried remote HEAD matched, with a clean tree before gameplay validation.
- Phase 7.3.6B automated production-input trials and focused retries are ready for review. All three characters traversed the principal routes, ascended and descended the stairs and entered and exited the cabin. Abid cycled all ten operable doors. Haider reproduced the Consultation and Examination shortcut stalls and recovered on wider approaches. Hospital V2 has no baked NavMesh data.
- Manual door, camera, IV and equipment checks remain pending. Controlled standalone profiling remains deferred. The temporary harness was removed, Hospital_V2 is saved in Edit Mode, and all production paths are unchanged. Phase 7.3.6B remains unstaged, uncommitted and unpushed. Phases 7.3.6C and 7.3.6D have not started. [Gameplay report](HOSPITAL_V2_PHASE_7_3_6B_GAMEPLAY_VALIDATION.md) · [Issue register](HOSPITAL_V2_PHASE_7_3_6B_ISSUE_REGISTER.md) · [Visual review](HOSPITAL_V2_PHASE_7_3_6B_VISUAL_REVIEW.html)

## Historical checkpoint · Hospital V2 Phase 7.3.6A

- Phase 7.3.5 was published at `49d9dd3863dcb2cd56876b9fc24112e0ff267a0a`. The direct remote query matched before audit work. The permanent 100 mm Staff seating and A8 mounting passed the publication gate.
- Phase 7.3.6A audited 133 connected roots across the published room layouts, preserved 70 library prefabs, and repeated the 22-leaf, 418-pose door sweep. Review the documented static findings and verification limits before advancing. [Audit report](HOSPITAL_V2_PHASE_7_3_6A_FURNISHING_AUDIT.md) · [Issue register](HOSPITAL_V2_PHASE_7_3_6A_ISSUE_REGISTER.md) · [Visual gallery](HOSPITAL_V2_PHASE_7_3_6A_VISUAL_REVIEW.html)
- Final post-reconnection integrity verification passed on 4 December 2026. Hospital_V2 was saved in Edit Mode with all 133 registered roots, 70 valid production prefabs and W3 clear. Unity was idle with zero errors, two existing Hale CS0618 warnings and two WebSocket disconnect warnings. No production paths changed, source hashes and atlas caps verified, and local and remote HEAD matched the published Phase 7.3.5 checkpoint.
- The project lead approved the completed Phase 7.3.6A audit and integrity verification, all 133 baseline placements, preservation of outstanding issues, and publication. Phase 7.3.6B is authorized after verifying the published checkpoint.

## Historical checkpoint · Hospital V2 Phase 7.3.5

- Published the approved Phase 7.3.4 Emergency checkpoint at `af77c1d3a43d45c54e7d0428cdae7fbb5a8d422d`. A direct remote query returned the same hash. The permanent E16 offset brace leaves 220 mm of overhang. Both Emergency curtains are gathered.
- Installed 11 Staff and 17 Storage furnishings for 133 connected roots. The approved permanent 100 mm outward chair arrangement is installed. W3 remains clear.
- Phase 7.3.5 is approved. Final Unity verification passed after refresh and compilation. The next authorized work is the Phase 7.3.6A furnishing and mounting audit after publication. [Technical report](HOSPITAL_V2_PHASE_7_3_5_STAFF_STORAGE_FURNISHING.md) · [Visual gallery](HOSPITAL_V2_PHASE_7_3_5_VISUAL_REVIEW.html) · [Outstanding issues](HOSPITAL_V2_PHASE_7_3_6_OUTSTANDING_ISSUES.md)

## Historical checkpoint · Hospital V2 Phase 7.3.4

- Phase 7.3.3 passed the recovered Unity preflight and was published at `1d60e0809339c858b1c36871f7ec48f2c7117b4c`. Local HEAD and the direct GitHub ref matched before Emergency placement.
- Installed 20 linked Emergency instances for 105 cumulative. E8 and E16 permanently gathered are approved. The installed E16 offset brace leaves 220 mm overhang.
- D11 was exercised using actual Character Selection and live input. The report covers both bays, tight equipment shortcuts, camera samples and Editor performance replays on the 16 GB development target.
- Emergency is approved for publication. Staff and Storage, Phase 7.3.5 and Phase 7.3.6 have not started. [Technical report](HOSPITAL_V2_PHASE_7_3_4_EMERGENCY_FURNISHING.md) · [Visual gallery](HOSPITAL_V2_PHASE_7_3_4_VISUAL_REVIEW.html)

## Historical checkpoint · Hospital V2 Phase 7.3.3

- Published approved Phase 7.3.2 at `ee716c47406ea5de30c96bf31b38210758d52b6f`. The verified GitHub branch matched before new scene work. Gathered P18 is approved. P25 wall alignment remains a Phase 7.3.6 trial.
- Active development hardware is eighth-generation Core i5, Intel UHD Graphics 620, 16 GB RAM and nominal 256 GB SSD. Historical measurements retain their original hardware records.
- Installed 33 connected clinical furnishings across Nurse Station, Treatment, Consultation and Examination. Abid reached all four rooms using existing input and an alternate route around two tight desk and chair shortcuts. The project lead approved all 33 placements, permanent T8 gathered, N1 PC1 ON and PC2 OFF, C1 and X2 ON, F3 and plaque, both monitors and X4.D10. The seated observation limit, patient-route timing increase and remaining manual checks carry forward.
- Clinical implementation passed publication preflight. Phase 7.3.4 is authorized after publication. Phase 7.3.6 retains room ergonomics and enrichment, camera, IV, navigation, standalone profiling and the 51.7% patient-route timing regression investigation. [Technical report](HOSPITAL_V2_PHASE_7_3_3_CLINICAL_FURNISHING.md) · [Visual review](HOSPITAL_V2_PHASE_7_3_3_VISUAL_REVIEW.html)

## Historical checkpoint · Hospital V2 Phase 7.3.2

- Phase 7.3.1 was approved, committed and pushed at `9ba6af277e52d35b7df23cdc362480d20801642d`. GitHub matched local HEAD and the tree was clean before placement.
- Installed 29 linked patient-wing assets across two patient rooms and the lounge, for 52 total with the public area. P18 gathered is provisional pending review. Floor anchors stayed unchanged. The report records mounting and tabletop offsets without replacing approved coordinates.
- Abid opened D02, D03 and D04 through real input and passed 12 public and 35 patient-route checkpoints. Areeba and Haider also opened D02 and walked into PR1. The camera compressed to 0.593 m at its closest sample. Public replay median Editor update time was 29.92 ms against the 23.83 ms prior reference. Cause and final standalone performance remain unverified.
- Hospital V2 is saved in Edit Mode. Phase 7.3.2 awaits approval. Phase 7.3.3 has not started.
- [Technical report](HOSPITAL_V2_PHASE_7_3_2_PATIENT_WING_FURNISHING.md) · [Visual gallery](HOSPITAL_V2_PHASE_7_3_2_VISUAL_REVIEW.html) · [Screenshot ZIP](Captures/Hospital_V2_732_Review_Images.zip)

## Historical checkpoint · Hospital V2 Phase 7.3.1

- Completed and published Phase 7.2 at `872e6026ba64d3ba01961a19b5706c8ae08b2921` on `ward13_ai_development`. The direct remote query matched and the starting placement tree was clean. All four approved shared atlas imports are 2048². Their 4K PNG sources were preserved.
- Installed 23 connected scene instances for 22 approved public-area requirements. W3 remains clear. No private departments were furnished. F1 measures 216.4 mm from the installed mounting plane.
- Tested 418 door-leaf poses with zero new-furnishing overlaps. Abid completed the automated public route through 12 checkpoints. Areeba and Haider passed separate spawn and movement checks. Full manual door, stairs, elevator and camera review remains pending.
- The project lead approved Phase 7.3.1, including all 23 instances, F1 mounting, both reception computer states, documented corrections and waste-bin facing. Keep W3 clear. Defer public visual enrichment, contact shadows, signage readability, manual door/stair/elevator/camera checks, NavMesh and 8 GB standalone profiling to Phase 7.3.6. Phase 7.3.2 is authorized after publication.
- [Technical report](HOSPITAL_V2_PHASE_7_3_1_PUBLIC_FURNISHING.md) · [Review gallery](HOSPITAL_V2_PHASE_7_3_1_VISUAL_REVIEW.html) · [Placement register](HOSPITAL_V2_PHASE_7_3_PLACEMENT_MAPPING.md)

## Historical checkpoint · Hospital V2 Phase 7.2.6 and 7.2.7

- Phase 7.2.5 was approved and published as `cefcb8a7b01babbe570f538797b5c609d771382b`. Local HEAD and the actual GitHub branch matched before combined preparation began.
- The project lead approved combined Phase 7.2.6 and 7.2.7. All 70 prefabs reloaded with valid references. Thirty have primitive collision and 25 definitions received targeted shadow changes. Existing geometry and the four original 4K atlas PNGs remain intact. The four approved default and Standalone import caps are 2048.
- Measured isolated Play Mode counters and a controlled 4K versus 2K atlas trial. The 2K configuration is approved and implemented. The isolated trials establish no occupied-room performance claim.
- Mapped all 128 approved furnishing requirements and preserved W3 as an empty reserve. Room mounting, clearance, collision, navigation and runtime profiling remain Phase 7.3 checks. Phase 7.3.1 is authorized after publishing Phase 7.2.
- [Final library report](HOSPITAL_V2_PHASE_7_2_6_7_FINAL_ASSET_LIBRARY_REVIEW.md) · [Prefab inventory](HOSPITAL_V2_PHASE_7_2_6_7_PREFAB_INVENTORY.tsv) · [Placement mapping](HOSPITAL_V2_PHASE_7_3_PLACEMENT_MAPPING.md) · [Review gallery](HOSPITAL_V2_PHASE_7_2_6_7_VISUAL_REVIEW.html)

## Historical checkpoint · Hospital V2 Phase 7.2.5

- Phase 7.2.4 is approved and published at `180f5b75ffc0a9e4b9fe8ee13460cd8b2d95bd04` on `ward13_ai_development`. Local and remote match. The earlier Blender workflow investigation remains blocked as recorded. The accepted preparation route is Unity with glTFast.
- The project lead approved Phase 7.2.5 on 3 December 2026, including 40 native visual prefabs, the three D10 refinements, the custom material direction, and the E16 offset support proposal for in-room implementation and validation. X4 remains the diagnostic host.
- The `Hospital_V2` scene remains saved in Edit Mode. Forty-three affected prefabs passed save/reload and reference checks, and all 11 original archived GLB hashes matched. The final Unity Console showed zero errors and warnings. No runtime profiling was conducted.
- Carry forward E16 support and fixture clearance, S1 chair clearance, X4's cabinet fit, IV sorting, equipment retention, door sweeps, player and camera clearance, final collision validation and the approved 4K atlas hold. The project lead authorized combined Phase 7.2.6 and 7.2.7 after publication of this checkpoint.
- [Technical report](HOSPITAL_V2_PHASE_7_2_5_CUSTOM_FURNITURE.md) · [Visual gallery](HOSPITAL_V2_PHASE_7_2_5_VISUAL_REVIEW.html) · [Review images ZIP](Captures/Hospital_V2_725_Review_Images.zip)

## Audit baseline

- Git branch `ward13_ai_development` tracks `origin/ward13_ai_development`. The working tree already had edits to `Packages/manifest.json` and `Packages/packages-lock.json` associated with Unity MCP.
- `Team_Notes.txt` is Abid's collaboration test. `Assets/Readme.asset` is the Unity URh Empty Template readme. No existing `AGENTS.md`, repository README, or standalone approved design document was found in the workspace audit. Existing documentation was preserved.
- project content lives mainly under `Assets/_Ward13`, with separate folders for scenes, scripts, prefabs, hospital content, animations, audio, data, input, materials, models, UI, and VFX. `Assets/Haider_AITest.unity` is outside that directory. prototype and backup scenes remain in the project.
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
- Hospital and Ward 13 blockouts and vertical-slice scenes exist. All ten Hospital V2 architecture prefabs are present under `Assets/_Ward13/Hospital_Assets/Hospital_V2/prefabs/Architecture`. They cover walls, windows, a corner, a pillar, single and double doorways, single and double doors, a ceiling, and a ceiling fixture. The ceiling prefab has a BoxCollider. The fixture prefab has no Unity Light component, consistent with functional lighting being a later pass. The handover reports previous module tests, which this audit did not rerun.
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

Phase 6.12 corrected the reviewed design deviations. The hospital now has six linked structural piers, approved white and green floor zones, six wooden single doors, five hospital doubles, two open frames, 81 fluorescent fixtures, 14 ventilation grilles, and a south EXIT sign. The elevator has metallic liners and a legible floor 13 button, and the stairs have a dedicated finish and directional shadow backing. The owner approved the narrower placeholder controllers. All three selection and spawn checks passed, and each controller traversed every door bay in both directions. Virtual E input operated all 11 doors from both sides. See the [as-built compliance report and capture index](HOSPITAL_V2_LAYOUT.md#phase-612-as-built).

Phase 6.13 is implemented, verified, and saved. It unified freestanding pier finishes, corrected straight wall joints, fitted double-door seals, tuned existing lighting, cleared the elevator panel from its handrail, and improved close-camera framing. All three controller regressions and 24 final camera probes passed. The final Console check was clear. See the [Phase 6.13 report and captures](HOSPITAL_V2_LAYOUT.md#phase-613-final-architectural-polish) for the before-and-after Editor measurements and manual checklist.

Phase 6.18 gameplay has manual approval. Checkpoint `483abbf` contains the Hospital V2 architecture through Phase 6.18 and the approved gameplay corrections. Standalone target-hardware profiling remains open. Phase 7.2.3 is approved and published at `7fab98c`. Phase 7.2.4A is approved at `7b93398`. Phase 7.2.4B research, Phase 7.2.4C selection and both Phase 7.2.4D acquisition reviews are complete and approved. The approved Phase 7.2.4D.3.1 audit is published at `d8b756d`. Phase 7.2.4D.3.2A awaits review of the source baselines and tooling blocker.

| Step | planned work |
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
| 6.12 | Compliance corrections reviewed and conditionally approved. |
| 6.13 | Complete. Saved polish, automated regression results, and review captures. Final architectural approval pending. |
| 6.14 | Corrected spawn clearance and stale selection between Play Mode sessions. Automated regression passed. Manual approval pending. |
| 6.15 | Completed live compliance audit, door targeting, stair collision, and camera refinement. Automated gameplay passed. Manual approval pending. |
| 6.17 | Fitted the Floor 02 closure, sealed D01, corrected the white tile atlas repeat, and refined scene lighting and materials. Automated regression passed. Manual approval pending. |
| 6.18 | Corrected lobby pier bases, D08 steering and camera framing, local joints and shadow spill, and placeholder landing contact. Manual gameplay approved. |

### Phase 6.14 gameplay validation

- The existing flow remains Main Menu → Character Selection → Hospital V2 → one selected prefab spawned and bound to the camera. Git history showed the existing selection, scene loader, and spawner paths. Live inspection found one spawner and zero placed players. With Domain Reload and Scene Reload disabled, the static selection could outlive Play Mode. Before the fix, a direct Hospital start used a retained Haider selection and spawned him. `CharacterSelectionManager.cs` now clears the selection at Unity subsystem registration. It sets no default.
- The original floor collider was already enabled, solid, and continuous beneath both finishes, with its top at Y = 0. The layer matrix allows collision with the player, and gameplay gravity is −9.81 m/s². The old spawn marker at Y = 0.10 put the bottom of every 2.00 m centered controller at Y = −0.90, below the slab. `Hospital_V2.unity` now places the same spawn marker at Y = 1.10, with 0.10 m clearance under the controller. No changes were made to the slab, controller dimensions, physics settings, or approved architecture.
- Historical placement at Y = 0.10 predates the recent controller radius and skin changes. Earlier selection checks verified prefab identity and camera binding near spawn, while traversal checks placed controllers at a known standing height before driving them directly. The combined test results therefore missed whether the gameplay spawn could settle and remain supported under its own gravity.
- Each existing selection button spawned exactly one matching character and bound the camera. Abid, Areeba, and Haider remained grounded under normal gravity for 15.00 s, 15.00 s, and 15.01 s respectively. Virtual W and Shift exercised walking and running on both floor finishes for each character. From his natural spawn, Abid also crossed the nurse station frame and north circulation route, entered and exited the cabin, and ascended and descended both stair flights. The stairwell door was opened through its existing interaction method. No player position or gravity was overridden. The separate public reachability scan confirmed the open-door routes and floor support at all department and circulation anchors.
- Direct Hospital entry produced zero players both from a clean session and after the previous session left Haider selected. The intended selection and movement run recorded no warnings or errors. Direct entry still emits the existing no-selection warning. The harness detached its callbacks and removed its virtual keyboard. Unity returned to Edit Mode with zero placed players and one spawner. A post-test scene comparison matched the saved scene before clearing the dirty flag.

### Phase 6.15 compliance and gameplay refinement

The [Phase 6.15 audit, full door schedule, captures, and manual checklist](HOSPITAL_V2_LAYOUT.md#phase-615-architectural-compliance-audit) compare the live scene with the recovered approved design. A separate complete D2–D8 package was unavailable. All 13 numbered bays match the later approved schedule. The empty metal frame in the green Nurse Station is the approved open D05 beside W07. D07 at the elevator lobby also remains open.

Door interaction now uses player-relative reach and line of sight. The visible stair geometry is preserved over continuous slope colliders, and camera recovery is damped while collision protection remains active. The actual Character Selection routes passed for all three characters through native virtual input at their natural spawns. The route exercised normal gravity, walking, sprinting, E, elevator traversal, and both stair flights. The saved scene is clean in Edit Mode. Hands-on keyboard-and-mouse approval remains pending.

Future visual refinement should prioritize realistic quality for the intended dedicated-GPU laptop. The current development laptop is useful for optimization checks. The rendering pipeline and quality presets were unchanged in this pass.

### Phase 6.17 architectural corrections and visual quality

- Replaced the atlas-covered upper barrier with a linked hospital double door, metal handles, and readable Floor 02 identification. D01 keeps its linked door models, frame, and EXIT sign. Both permanently closed doors retain solid colliders and have no interaction component. The standard stairwell access at D08 remains operable.
- Rebuilt the approved white-floor finish from the imported white variant’s own atlas region. The older repeat used a different region, and the source white chart already contained wear and staining. The corrected finish retains a subtle tile texture and grout. The approved green allocation and continuous 40 × 45 m collision slab at Y = 0 remain.
- Refined the 81 existing fixtures, scene grading, camera anti-aliasing, window glass, and local reflections. The [layout report, door schedule, and comparison captures](HOSPITAL_V2_LAYOUT.md#phase-617-architectural-corrections-and-visual-quality) record the scene and asset changes. The project retains its shared pipeline and quality presets. Standalone performance on the dedicated-GPU laptop remains unmeasured.
- The automated Character Selection run used the existing buttons and virtual keyboard input. All three characters spawned once, bound to the camera, and stayed grounded for at least 15 seconds. Each walked and sprinted over both finishes, entered and exited the elevator, climbed and descended both stair flights, and was stopped by both closed doors after pressing E. Abid operated all ten remaining doors. No camera intersections were detected in the sampled frames, and the intended flow reported zero gameplay warnings or errors. A separate direct Hospital start produced the expected no-selection warning and zero players. An editor diagnostic during a later mesh inspection reported that the imported door mesh was not CPU-readable.

### Phase 6.18 architectural cleanup and D08 regression

- The four lobby pier bases used the graphite trim material. They now match the wall skirting. Inspection confirmed the other two piers already had the correct green base treatment. Local bay seals, window gaskets, and a Hospital V2–only directional shadow adjustment reduced bright seams and diagonal spill in the checked views.
- With W held, D08’s collision camera could yaw away from the aim and steer the controller into the opposite leaf. Movement uses the mouse-controlled heading now. The camera anticipates low lintels, retains usable close angles, and recovers without letting the rising pivot force a sudden change of arm. The approved D08 hardware, controller dimensions, layout, and player flow are preserved.
- The controller’s 0.05 m skin offset made the original mesh appear high on level landings. A presentation-only change aligns each placeholder to the measured support. The existing upper landing downlight now casts a soft shadow to make contact clearer.
- All three Character Selection runs passed. The final test recorded 27 successful continuous-W crossings, all ten operable doors exercised, both permanent closures blocking movement, and grounding on both flights and every landing sampled. Unity returned to Edit Mode with the saved scene clean. The [Phase 6.18 implementation record and capture index](HOSPITAL_V2_LAYOUT.md#phase-618-architectural-cleanup-and-d08-entrance) contains the input and camera data and the manual acceptance checklist.
- On 2 December 2026, the project lead confirmed that door interactions, staircase entry and traversal, player movement, and camera behaviour worked correctly in manual gameplay and approved the Phase 6.18 gameplay corrections. This is the pre-Phase 7 checkpoint on `ward13_ai_development`. Phase 7 requires a separate approval.
- A clean script compilation in Unity 6000.6.2f1 rebuilt the gameplay and Editor assemblies with zero errors. Four existing obsolete API warnings remain in `HorrorAtmosphere.cs` and `Ward13HaleTestSetup.cs`. The Hospital V2 scene is saved in Edit Mode.

## Phase 7.1 asset inventory and furnishing planning

- The project lead supplied the approved Patient Room 1, reception and Emergency quantities from the 26 November 2026 design discussion and approved the full Phase 7.1 revision on 2 December 2026. The approval covers all 78 footprints, the companion bay, the single-bed Patient Room 2, two Treatment beds, two Emergency stretchers, the two-station reception counter, four straight-track curtains subject to mounting verification, fictional branding, wayfinding and environmental details. The [recovered D5 record](HOSPITAL_V2_D5_RECOVERED_REQUIREMENTS.md) preserves the original requirements.
- The revised [furnishing plan](HOSPITAL_V2_FURNISHING_PLAN.md) retains every recovered quantity and specifies a two-station reception counter, four waiting and overflow benches, three required privacy curtains and the complete two-bay Emergency set. It records the missing equipment, sourcing order and licenses. Twelve existing MadDuck furnishing, detail and sign models are available with unassigned base texture slots.
- The [annotated top view](HOSPITAL_V2_FURNISHING_LAYOUT.svg) covers 78 floor-footprint furnishings, one clear companion bay and four curtain assemblies including the proposed Treatment curtain. Read-only Unity checks found no intersections in 91 object and curtain envelope samples. Separate checks cleared all four new aisle or turning reservations, all ten wall backing probes and all twelve hanger envelopes. The east Emergency curtain rail passes below a fluorescent fixture. Its final support and in-game clearance need verification after asset selection.
- On 2 December 2026, GitHub’s authenticated API confirmed that the Ward13 repository is private. The plan records MadDuck’s private team-sharing permission and the editable-asset redistribution considerations for academic review and future acquisitions.
- Hospital V2 remained in Edit Mode with a clean scene. The approved architecture and gameplay remain at the Phase 6.18 checkpoint. Design approval and implementation checkpoints are tracked separately.

## Phase 7.2 furniture asset preparation

| Checkpoint | Status |
|---|---|
| 7.2.1 Existing asset and texture recovery | Approved. Local source, maps, FBX identity, UV fit, import proposals and rights recorded. |
| 7.2.2 Furniture materials and visual quality | Officially approved. Local checkpoint `9ce2d24` contains the nineteen textures and eight URh/Lit materials. |
| 7.2.3 Reusable furniture prefab preparation | Complete and approved. All 16 prefabs and the final visual review are approved. The eight materials and 19 textures are retained. |
| 7.2.4A Missing asset requirements audit | Complete and officially approved. All nine decisions recorded. |
| 7.2.4B External asset sourcing | Complete and officially approved. Ten approved first-evaluation families and 24 research records. |
| 7.2.4C Candidate selection | Complete and officially approved. 24 records, ten families and 30 placements. |
| 7.2.4D.1 Limited acquisition and technical trials | Completed and approved by project lead. Seven GLBs verified and backed up. Batch 2 awaits independent authorization. |
| 7.2.4D.2 Batch 2 technical trials | Completed and approved. Four assets approved with refinements. Approved custom D01 transfers to Phase 7.2.5. |
| 7.2.4D.3.1 production preparation audit | Approved by project lead. Eleven sources verified and planning budgets approved. |
| 7.2.4D.3.2A Mesh workflow verification | Source baselines and neutral previews complete. production export and reimport blocked by the installed tool inventory. Awaiting lead review. D.3.2B–F await separate authorization. |
| 7.2.4 accelerated external asset preparation | Complete and approved. Nine candidates and 14 reusable prefabs accepted. C02 accepted, Unity glTFast workflow approved, placement and runtime validation pending. D10 minor refinements move to 7.2.5. |
| 7.2.4D.4 Final external library review | pending separate authorization and final library approval. |
| 7.2.5 Custom furniture and accessories | pending. |
| 7.2.6 Asset optimization and collision setup | pending. |
| 7.2.7 Final asset library review | pending. |

- The authorized local directory contained the unpacked Blender 4.00 project and both publisher texture sets. All 25 source FBXs are byte-identical to the project models. The [Phase 7.2.1 report](HOSPITAL_V2_PHASE_7_2_1_ASSET_RECOVERY.md) verifies seven texture families for all twelve relevant models, including packed AO and the IV bag’s opacity. It records exact proposed Unity destinations and the URh channel conversion.
- The [Phase 7.2.2 material review](HOSPITAL_V2_PHASE_7_2_2_MATERIAL_REVIEW.md) records the imported subset, seven separate materials, model assignments, finish decisions, before-and-after views and close-ups. **The Quiet Garden** is the project-authored magazine. The [third-party asset record](THIRD_PARTY_ASSETS.md) identifies MadDuck texture derivatives and future intake fields.
- The shared furniture atlas remains at 4K. The 2K preview was nearly identical at 4 m but reduced close-up upholstery detail. The full compressed mip payload estimates are 122 MiB for the library and 64 MiB for the shared atlas at 4K. The prefab, placement and dedicated-GPU checks remain later work.
- A clean Unity script compilation and domain reload completed with zero errors. The four existing obsolete API warnings remain in `HorrorAtmosphere.cs` and `Ward13HaleTestSetup.cs`. The final import and material checks reported no issues.
- E16’s 0.77 m rail overhang and mounting below the existing fluorescent fixture remain pending. Hospital V2 stayed clean in Edit Mode. The approved scene, gameplay, shared URh configuration, source FBXs and earlier furnishing layout match their starting state.

- The final Phase 7.2.2 refinement retains warm laminate and adds a shared clinical cabinet finish. The saline bag, visitor chair and EXIT housing were refined and reviewed in isolation. [Final material review and galleries](HOSPITAL_V2_PHASE_7_2_2_MATERIAL_REVIEW.md#final-material-refinement-after-review)

- The [Phase 7.2.3 approval record](HOSPITAL_V2_PHASE_7_2_3_PREFAB_PREPARATION.md#project-lead-approval) carries forward the separate L3 coffee table, the S1 table and chair trial, and the outstanding placement, collision, camera, IV transparency and curtain mounting checks. The approved coordinates, architecture, lighting, gameplay and scene content are preserved.

- The [approved Phase 7.2.4A inventory](HOSPITAL_V2_PHASE_7_2_4A_MISSING_ASSET_INVENTORY.md) and [coverage overlay](HOSPITAL_V2_PHASE_7_2_4A_COVERAGE.svg) reconcile 128 scheduled requirements, 51 covered including conditional S1, and 77 remaining. There are 29 missing families, with ten external, 19 custom and zero undefined families. The diagnostic set is D10, formerly G01. Host fit, E16 support, the S1 placement trial, final signage artwork and performance checks remain pending. The recovered D5 quantities and all earlier approvals are preserved.

- Phase 7.2.4B has [ten approved decisions](HOSPITAL_V2_PHASE_7_2_4B_ASSET_SOURCING.md#project-lead-approval), including zero-cost sourcing and first-evaluation candidates for D01–D10. The [linked candidate catalog](HOSPITAL_V2_PHASE_7_2_4B_CANDIDATE_GALLERY.html) defers image-based comparisons to Phase 7.2.4C. The [license register](HOSPITAL_V2_PHASE_7_2_4B_LICENSE_REGISTER.md) retains unresolved gates and excludes the CGTrader no-AI candidate from the current Codex-assisted workflow unless clarified. physical measurements, host and mounting checks, optimization, acquisition and installation remain pending.

- Phase 7.2.4C has [twelve approved decisions](HOSPITAL_V2_PHASE_7_2_4C_SELECTION_REGISTER.md#project-lead-approval). The [evaluation](HOSPITAL_V2_PHASE_7_2_4C_CANDIDATE_EVALUATION.md), [visual comparison](HOSPITAL_V2_PHASE_7_2_4C_VISUAL_COMPARISON.html), [license verification](HOSPITAL_V2_PHASE_7_2_4C_LICENSE_VERIFICATION.md) and [USD 0 acquisition manifest](HOSPITAL_V2_PHASE_7_2_4C_ACQUISITION_MANIFEST.md) record the seven-model trial batch, five-model remaining batch and four-subphase roadmap. D08 stays custom in 7.2.5. X5/X4 usable surface, E16 support and S1 chair clearance remain open. physical fit, production readiness and installation remain pending. permanent furnishing placement belongs to Phase 7.3.

- Phase 7.2.4D.1 verified all seven GLBs for USD 0 after the manual kernelCAD handoff and confirmed permanent SHA-256 backups. The [acquisition register](HOSPITAL_V2_PHASE_7_2_4D1_ACQUISITION_REGISTER.md), [technical measurements](HOSPITAL_V2_PHASE_7_2_4D1_TECHNICAL_TRIALS.md), [fit review](HOSPITAL_V2_PHASE_7_2_4D1_COMPATIBILITY_REVIEW.md) and [visual evidence](HOSPITAL_V2_PHASE_7_2_4D1_VISUAL_REVIEW.html) record the conditional C02 trolley and monitor, recommended X4 diagnostic host, and fitted custom couch recommendation. Batch 2 remains gated. E16, S1, D08 custom curtains, the 4K atlas hold, source-material fidelity and runtime performance carry forward.

- Phase 7.2.4D.1 [approval](HOSPITAL_V2_PHASE_7_2_4D1_COMPATIBILITY_REVIEW.md#project-lead-approval) rejects C01, conditionally approves C02 adaptation and D06 reuse, prefers a custom X1 couch, and approves X4 for the three independently reusable D10 instruments. Preserve X5 for the trolley. E16 mounting, S1 chair clearance, D08 static states, the 4K atlas hold, texture fidelity, monitor retention, diagnostic contact, couch access and step use, door sweeps, player and camera clearances, collisions and runtime profiling remain open. No production preparation or placement is authorized by this checkpoint.

- Phase 7.2.4D.2 [approval](HOSPITAL_V2_PHASE_7_2_4D2_COMPATIBILITY_REVIEW.md#project-lead-approval) covers the four acquired assets and the custom D01 fallback. The [acquisition register](HOSPITAL_V2_PHASE_7_2_4D2_ACQUISITION_REGISTER.md), [measurements](HOSPITAL_V2_PHASE_7_2_4D2_TECHNICAL_TRIALS.md) and [visual evidence](HOSPITAL_V2_PHASE_7_2_4D2_VISUAL_REVIEW.html) preserve hashes, licenses and trial history. Workstation host fit, production preparation and placement verification remain pending. Batch 1 decisions and unresolved requirements carry forward.

- Phase 7.2.4D.3.1 verified the eleven archived sources and prepared the [source audit](HOSPITAL_V2_PHASE_7_2_4D3_1_PRODUCTION_AUDIT.md), [geometry plan](HOSPITAL_V2_PHASE_7_2_4D3_1_GEOMETRY_PLAN.md), [material plan](HOSPITAL_V2_PHASE_7_2_4D3_1_MATERIAL_PLAN.md) and [prefab, sequence and issue register](HOSPITAL_V2_PHASE_7_2_4D3_1_PREFAB_AND_IMPLEMENTATION_PLAN.md). No preparation was executed. Old D01-C02 download instructions are superseded by the approved custom D01 workstation in 7.2.5. Batch decisions, placement coordinates, licensing and open technical checks remain in force.

- The approved D.3.1 audit checkpoint is `d8b756d`, verified on origin. D.3.2A measured the unchanged stretcher, patient monitor and conditional cart using isolated copies. The [workflow result](HOSPITAL_V2_PHASE_7_2_4D3_2A_WORKFLOW_VERIFICATION.md), [technical comparison](HOSPITAL_V2_PHASE_7_2_4D3_2A_TECHNICAL_COMPARISON.md) and [source-only gallery](HOSPITAL_V2_PHASE_7_2_4D3_2A_VISUAL_REVIEW.html) document why production export/reimport remains blocked. Review a portable mesh-authoring and verified Unity output route before another round-trip test. D.3.2B has not begun.

- The project lead superseded the Blender-based round trip with the accelerated direct GLB Editor workflow. [Consolidated preparation results](HOSPITAL_V2_PHASE_7_2_4_ACCELERATED_PREPARATION_REPORT.md) and [visual gallery](HOSPITAL_V2_PHASE_7_2_4_ACCELERATED_VISUAL_REVIEW.html) record glTFast 6.21.0 compatibility, nine prepared candidates, 14 reloaded prefabs, added artist-authored markings and isolated fits. Approved architecture, gameplay, existing furnishing assets and positions remain unchanged. Final collisions, player/camera and NavMesh clearance, runtime profiling, E16, S1, D08, IV sorting, X4 fit and the 4K atlas hold carry forward. No Phase 7.2.5 or permanent placement work has begun.

## Remaining game development

1. Finish the normal hospital and verify character persistence and scene transitions. Integrate hospital objectives, the story lead-in, and the elevator transition into Ward 13.
2. Complete Ward 13 and its main puzzle route, including fuse and generator, keypad and locker, X-ray and medical records, and CCTV progression. Integrate story documents, environmental clues, and Patient 27.
3. Integrate and test Dr. Hale patrol, detection, chase, and search. Build practical hiding interactions and develop the Burned Section and its Burned Nurse and Crawling Patient concepts according to main-route priorities.
4. Complete the final exit puzzle and ending. Add audio and horror atmosphere, playtest from the menu to escape, optimize for target hardware, and produce a final playable build.

### Phase 7.3.7B-R3.9 interaction HUD and isolated launcher

The project lead accepted the R3.7/R3.8 review and authorized the scene-owned interaction prompt and isolated launcher hardening. [Implementation report and 18 decisions](HOSPITAL_V2_PHASE_7_3_7B_R3_9_IMPLEMENTATION_REPORT.md). Both scenes use the same optional passive prompt binding. The three production selection buttons and the corresponding isolated launcher selections were exercised. See the [regression register](HOSPITAL_V2_PHASE_7_3_7B_R3_9_REGRESSION_REGISTER.csv) for the remaining coverage. B-R4 human acceptance awaits separate authorization.

### Phase 7.3.7B-R3.9V automated regression and evidence correction

The project lead provisionally accepted the interaction HUD. Automated verification and the replacement D02 screenshot are documented in the [R3.9V completion report](HOSPITAL_V2_PHASE_7_3_7B_R3_9V_COMPLETION_REPORT.md) and [108-case regression register](HOSPITAL_V2_PHASE_7_3_7B_R3_9V_REGRESSION_REGISTER.csv). The Editor launcher received a narrow fix for stale session state interrupting ordinary Play Mode; the synthetic reproduction was repeated successfully after the fix. B-R4 human acceptance and B-R5 publication remain pending separate authorization.

#### Project-lead decisions
1. Provisionally accept the R3.9 interaction HUD implementation.
2. Retain the current HUD appearance, wording and placement.
3. Accept the narrow PlayerSpawner and PlayerInteraction changes provisionally.
4. Accept the launcher hardening implementation pending failure-path validation.
5. Accept the reported production integrity results.
6. Preserve the existing implementation and rollback backups.
7. Reject the D02 screenshot as valid canonical visual evidence and require a replacement.
8. Accept the D06 visible-prompt and hidden-prompt screenshots.
9. Authorize completion of the outstanding automated regression tests.
10. Require representative single-door and double-door tests for all three characters.
11. Require independent range, obstruction and target-switch validation.
12. Require launcher failure-path and stale-session validation.
13. Require alternate-resolution HUD validation.
14. Permit only narrowly scoped corrections for confirmed defects within the existing authorized implementation surface.
15. Require separate approval for any broader gameplay changes.
16. Preserve all signage, artwork, optimized textures, furnishings and cabinet corrections.
17. Require an updated verified review package and reconciled regression register.
18. Prohibit permanent signage installation, elevator work and Git publication.
19. Defer B-R4 until regression completion is reviewed.
20. Authorize Phase 7.3.7B-R3.9V.


### Phase 7.3.7B-R3.9V-C focused closure

Abid completed continuous D02-to-D03 switching using gameplay input in the isolated trial. E opened only D03. HUD-07 passed for this configuration. The 108-case matrix now has 88 passed and 20 not tested. [Focused closure report](HOSPITAL_V2_PHASE_7_3_7B_R3_9V_C_CLOSURE_REPORT.md). B-R4 awaits separate authorization.


### Phase 7.3.7B-R4.4.2 human acceptance closure

B-R4 is formally complete. The project lead reported 163/163 gameplay checks, 7/7 Editor restoration checks and 39/39 accepted graphic treatments. The separate automated matrix remains 88 passed and 20 not tested. Read-only checks matched the authorized production and trial fingerprints. [Formal closure and integrity report](HOSPITAL_V2_PHASE_7_3_7B_R4_4_2_CLOSURE_REPORT.md). B-R5 publication awaits separate authorization.
