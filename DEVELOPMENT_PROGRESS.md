# Ward 13 development progress

## Current checkpoint · Hospital V2 Phase 7.3.1

- Completed and published Phase 7.2 at `872e6026ba64d3ba01961a19b5706c8ae08b2921` on `ward13_ai_development`. The direct remote query matched and the starting placement tree was clean. All four approved shared atlas imports are 2048². Their 4K PNG sources were preserved.
- Installed 23 connected scene instances for 22 approved public-area requirements. W3 remains clear. No private departments were furnished. F1 measures 216.4 mm from the installed mounting plane.
- Tested 418 door-leaf poses with zero new-furnishing overlaps. Abid completed the automated public route through 12 checkpoints. Areeba and Haider passed separate spawn and movement checks. Full manual door, stairs, elevator and camera review remains pending.
- The project lead approved Phase 7.3.1, including all 23 instances, F1 mounting, both reception computer states, documented corrections and waste-bin facing. Keep W3 clear. Defer public visual enrichment, contact shadows, signage readability, manual door/stair/elevator/camera checks, NavMesh and 8 GB standalone profiling to Phase 7.3.6. Phase 7.3.2 is authorized after publication.
- [Technical report](HOSPITAL_V2_PHASE_7_3_1_PUBLIC_FURNISHING.md) · [Review gallery](HOSPITAL_V2_PHASE_7_3_1_VISUAL_REVIEW.html) · [Placement register](HOSPITAL_V2_PHASE_7_3_PLACEMENT_MAPPING.md)

## Current checkpoint · Hospital V2 Phase 7.2.6 and 7.2.7

- Phase 7.2.5 was approved and published as `cefcb8a7b01babbe570f538797b5c609d771382b`. Local HEAD and the actual GitHub branch matched before combined preparation began.
- The project lead approved combined Phase 7.2.6 and 7.2.7. All 70 prefabs reloaded with valid references. Thirty have primitive collision and 25 definitions received targeted shadow changes. Existing geometry and the four original 4K atlas PNGs remain intact. The four approved default and Standalone import caps are 2048.
- Measured isolated Play Mode counters and a controlled 4K versus 2K atlas trial. The 2K configuration is approved and implemented. The isolated trials establish no occupied-room performance claim.
- Mapped all 128 approved furnishing requirements and preserved W3 as an empty reserve. Room mounting, clearance, collision, navigation and runtime profiling remain Phase 7.3 checks. Phase 7.3.1 is authorized after publishing Phase 7.2.
- [Final library report](HOSPITAL_V2_PHASE_7_2_6_7_FINAL_ASSET_LIBRARY_REVIEW.md) · [Prefab inventory](HOSPITAL_V2_PHASE_7_2_6_7_PREFAB_INVENTORY.tsv) · [Placement mapping](HOSPITAL_V2_PHASE_7_3_PLACEMENT_MAPPING.md) · [Review gallery](HOSPITAL_V2_PHASE_7_2_6_7_VISUAL_REVIEW.html)

## Current checkpoint · Hospital V2 Phase 7.2.5

- Phase 7.2.4 is approved and published at `180f5b75ffc0a9e4b9fe8ee13460cd8b2d95bd04` on `ward13_ai_development`. Local and remote match. The earlier Blender workflow investigation remains blocked as recorded. The accepted preparation route is Unity with glTFast.
- The project lead approved Phase 7.2.5 on 3 December 2026, including 40 native visual prefabs, the three D10 refinements, the custom material direction, and the E16 offset support proposal for in-room implementation and validation. X4 remains the diagnostic host.
- The `Hospital_V2` scene remains saved in Edit Mode. Forty-three affected prefabs passed save/reload and reference checks, and all 11 original archived GLB hashes matched. The final Unity Console showed zero errors and warnings. No runtime profiling was conducted.
- Carry forward E16 support and fixture clearance, S1 chair clearance, X4's cabinet fit, IV sorting, equipment retention, door sweeps, player and camera clearance, final collision validation and the approved 4K atlas hold. The project lead authorized combined Phase 7.2.6 and 7.2.7 after publication of this checkpoint.
- [Technical report](HOSPITAL_V2_PHASE_7_2_5_CUSTOM_FURNITURE.md) · [Visual gallery](HOSPITAL_V2_PHASE_7_2_5_VISUAL_REVIEW.html) · [Review images ZIP](Captures/Hospital_V2_725_Review_Images.zip)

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

Phase 6.12 corrected the reviewed design deviations. The hospital now has six linked structural piers, approved white and green floor zones, six wooden single doors, five hospital doubles, two open frames, 81 fluorescent fixtures, 14 ventilation grilles, and a south EXIT sign. The elevator has metallic liners and a legible floor 13 button, and the stairs have a dedicated finish and directional shadow backing. The owner approved the narrower placeholder controllers. All three selection and spawn checks passed, and each controller traversed every door bay in both directions. Virtual E input operated all 11 doors from both sides. See the [as-built compliance report and capture index](HOSPITAL_V2_LAYOUT.md#phase-612-as-built).

Phase 6.13 is implemented, verified, and saved. It unified freestanding pier finishes, corrected straight wall joints, fitted double-door seals, tuned existing lighting, cleared the elevator panel from its handrail, and improved close-camera framing. All three controller regressions and 24 final camera probes passed. The final Console check was clear. See the [Phase 6.13 report and captures](HOSPITAL_V2_LAYOUT.md#phase-613-final-architectural-polish) for the before-and-after Editor measurements and manual checklist.

Phase 6.18 gameplay has manual approval. Checkpoint `483abbf` contains the Hospital V2 architecture through Phase 6.18 and the approved gameplay corrections. Standalone target-hardware profiling remains open. Phase 7.2.3 is approved and published at `7fab98c`. Phase 7.2.4A is approved at `7b93398`. Phase 7.2.4B research, Phase 7.2.4C selection and both Phase 7.2.4D acquisition reviews are complete and approved. The approved Phase 7.2.4D.3.1 audit is published at `d8b756d`. Phase 7.2.4D.3.2A awaits review of the source baselines and tooling blocker.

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
| 7.2.2 Furniture materials and visual quality | Officially approved. Local checkpoint `9ce2d24` contains the nineteen textures and eight URP/Lit materials. |
| 7.2.3 Reusable furniture prefab preparation | Complete and approved. All 16 prefabs and the final visual review are approved. The eight materials and 19 textures are retained. |
| 7.2.4A Missing asset requirements audit | Complete and officially approved. All nine decisions recorded. |
| 7.2.4B External asset sourcing | Complete and officially approved. Ten approved first-evaluation families and 24 research records. |
| 7.2.4C Candidate selection | Complete and officially approved. 24 records, ten families and 30 placements. |
| 7.2.4D.1 Limited acquisition and technical trials | Completed and approved by project lead. Seven GLBs verified and backed up. Batch 2 awaits independent authorization. |
| 7.2.4D.2 Batch 2 technical trials | Completed and approved. Four assets approved with refinements. Approved custom D01 transfers to Phase 7.2.5. |
| 7.2.4D.3.1 Production preparation audit | Approved by project lead. Eleven sources verified and planning budgets approved. |
| 7.2.4D.3.2A Mesh workflow verification | Source baselines and neutral previews complete. Production export and reimport blocked by the installed tool inventory. Awaiting lead review. D.3.2B–F await separate authorization. |
| 7.2.4 accelerated external asset preparation | Complete and approved. Nine candidates and 14 reusable prefabs accepted. C02 accepted, Unity glTFast workflow approved, placement and runtime validation pending. D10 minor refinements move to 7.2.5. |
| 7.2.4D.4 Final external library review | Pending separate authorization and final library approval. |
| 7.2.5 Custom furniture and accessories | Pending. |
| 7.2.6 Asset optimization and collision setup | Pending. |
| 7.2.7 Final asset library review | Pending. |

- The authorized local directory contained the unpacked Blender 4.00 project and both publisher texture sets. All 25 source FBXs are byte-identical to the project models. The [Phase 7.2.1 report](HOSPITAL_V2_PHASE_7_2_1_ASSET_RECOVERY.md) verifies seven texture families for all twelve relevant models, including packed AO and the IV bag’s opacity. It records exact proposed Unity destinations and the URP channel conversion.
- The [Phase 7.2.2 material review](HOSPITAL_V2_PHASE_7_2_2_MATERIAL_REVIEW.md) records the imported subset, seven separate materials, model assignments, finish decisions, before-and-after views and close-ups. **The Quiet Garden** is the project-authored magazine. The [third-party asset record](THIRD_PARTY_ASSETS.md) identifies MadDuck texture derivatives and future intake fields.
- The shared furniture atlas remains at 4K. The 2K preview was nearly identical at 4 m but reduced close-up upholstery detail. The full compressed mip payload estimates are 122 MiB for the library and 64 MiB for the shared atlas at 4K. The prefab, placement and dedicated-GPU checks remain later work.
- A clean Unity script compilation and domain reload completed with zero errors. The four existing obsolete API warnings remain in `HorrorAtmosphere.cs` and `Ward13HaleTestSetup.cs`. The final import and material checks reported no issues.
- E16’s 0.77 m rail overhang and mounting below the existing fluorescent fixture remain pending. Hospital V2 stayed clean in Edit Mode. The approved scene, gameplay, shared URP configuration, source FBXs and earlier furnishing layout match their starting state.

- The final Phase 7.2.2 refinement retains warm laminate and adds a shared clinical cabinet finish. The saline bag, visitor chair and EXIT housing were refined and reviewed in isolation. [Final material review and galleries](HOSPITAL_V2_PHASE_7_2_2_MATERIAL_REVIEW.md#final-material-refinement-after-review)

- The [Phase 7.2.3 approval record](HOSPITAL_V2_PHASE_7_2_3_PREFAB_PREPARATION.md#project-lead-approval) carries forward the separate L3 coffee table, the S1 table and chair trial, and the outstanding placement, collision, camera, IV transparency and curtain mounting checks. The approved coordinates, architecture, lighting, gameplay and scene content are preserved.

- The [approved Phase 7.2.4A inventory](HOSPITAL_V2_PHASE_7_2_4A_MISSING_ASSET_INVENTORY.md) and [coverage overlay](HOSPITAL_V2_PHASE_7_2_4A_COVERAGE.svg) reconcile 128 scheduled requirements, 51 covered including conditional S1, and 77 remaining. There are 29 missing families, with ten external, 19 custom and zero undefined families. The diagnostic set is D10, formerly G01. Host fit, E16 support, the S1 placement trial, final signage artwork and performance checks remain pending. The recovered D5 quantities and all earlier approvals are preserved.

- Phase 7.2.4B has [ten approved decisions](HOSPITAL_V2_PHASE_7_2_4B_ASSET_SOURCING.md#project-lead-approval), including zero-cost sourcing and first-evaluation candidates for D01–D10. The [linked candidate catalog](HOSPITAL_V2_PHASE_7_2_4B_CANDIDATE_GALLERY.html) defers image-based comparisons to Phase 7.2.4C. The [license register](HOSPITAL_V2_PHASE_7_2_4B_LICENSE_REGISTER.md) retains unresolved gates and excludes the CGTrader no-AI candidate from the current Codex-assisted workflow unless clarified. Physical measurements, host and mounting checks, optimization, acquisition and installation remain pending.

- Phase 7.2.4C has [twelve approved decisions](HOSPITAL_V2_PHASE_7_2_4C_SELECTION_REGISTER.md#project-lead-approval). The [evaluation](HOSPITAL_V2_PHASE_7_2_4C_CANDIDATE_EVALUATION.md), [visual comparison](HOSPITAL_V2_PHASE_7_2_4C_VISUAL_COMPARISON.html), [license verification](HOSPITAL_V2_PHASE_7_2_4C_LICENSE_VERIFICATION.md) and [USD 0 acquisition manifest](HOSPITAL_V2_PHASE_7_2_4C_ACQUISITION_MANIFEST.md) record the seven-model trial batch, five-model remaining batch and four-subphase roadmap. D08 stays custom in 7.2.5. X5/X4 usable surface, E16 support and S1 chair clearance remain open. Physical fit, production readiness and installation remain pending. Permanent furnishing placement belongs to Phase 7.3.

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
