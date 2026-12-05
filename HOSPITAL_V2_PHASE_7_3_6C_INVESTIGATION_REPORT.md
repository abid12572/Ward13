# Hospital V2 Phase 7.3.6C investigation

**Later manual acceptance of C1–C7** The project lead confirmed all M1–M7 sessions passed before the C8 cabinet changes. Earlier pending labels below describe the state when this diagnostic report was written. See the [manual evidence](HOSPITAL_V2_PHASE_7_3_6C8_MANUAL_EVIDENCE.md) for granularity and the separate post-correction review gate.

**Review status** C1 is published. C2–C7 produced diagnostic evidence and proposals for project-lead review. C3 and C5 have outstanding coverage as documented below. C8 and Phase 7.3.6D have not started.

## Work-package record

| Package | Status | Evidence |
|---|---|---|
| C1 Publication | Complete | Phase 7.3.6B published as `93eca90975e141e40516ee6ce93324072847a284` on `ward13_ai_development`. Directly queried remote matched and the worktree was clean before C2. |
| C2 Camera and grounding | Automated investigation complete | Three independent production-input runs, one focused inside-door replay, camera and grounding samples, upper-landing and exit captures. Human viewing and free-look remain pending. |
| C3 Door and movement | Partial | 418 static poses across 22 leaf or pivot entries, C2 live double-leaf measurements on D04 and D08, D08 inside cycles and existing Phase B live coverage for all ten doors. The full inside/outside, near-leaf and prompt matrix was not repeated live for every door. |
| C4 Cabinet alignment | Complete within static trial | Four reversible A/B comparisons and exact transforms, with matched imagery and clearance measurements. Dynamic drawer use is not implemented and human approach testing remains pending. |
| C5 IV and visual quality | Partial | Three stationary viewpoints for each of five installed bag assemblies, Nurse Station visual comparison and representative support evidence. Continuous orbit/sorting and full hosted-asset visual inspection remain pending. |
| C6 Temporary navigation | Complete within tested scope | 80 temporary path queries across two profiles and two door states, plus coverage and representative path overlays. Temporary data removed. |
| C7 Consolidation | Complete | Registers, proposals, manual checklist, gallery, ZIP, backlog and integrity results. |

Read the approved [furnishing plan](HOSPITAL_V2_FURNISHING_PLAN.md), [layout](HOSPITAL_V2_FURNISHING_LAYOUT.svg), [placement map](HOSPITAL_V2_PHASE_7_3_PLACEMENT_MAPPING.md), [Phase A audit](HOSPITAL_V2_PHASE_7_3_6A_FURNISHING_AUDIT.md), [Phase B report](HOSPITAL_V2_PHASE_7_3_6B_GAMEPLAY_VALIDATION.md), both sets of issue and route records, and production camera, movement, interaction, door and selection scripts. The active hardware remains i5-8350U, Intel UHD 620, 16 GB RAM and nominal 256 GB SSD. No controlled performance comparison or production optimization was performed.

## Camera and grounding

Each run selected a character through the production Character Selection flow and drove movement and E interactions with Unity Input System events. The controller remained radius 0.40 m, height 2.00 m, step 0.30 m, skin 0.05 m, and the camera remained at desired 4 m, shoulder 0.8 m, vertical offset 0.2 m, radius 0.25 m, padding 0.15 m and configured pitch limits of −20° to 60°. Camera collision excludes the Player layer and ignores triggers. Scripted opposite yaw and pitch sweeps exercised both ends of the allowed range at the upper landing. Haider also sprinted on the lower-flight approach. No time or position manipulation was used.

| Player | Min over stair route | Min on upper landing | Lounge ungrounded samples | Longest observed Lounge interval |
|---|---:|---:|---:|---:|
| Abid | 0.4332 m | 1.1852 m | 7 | 0.068 s |
| Areeba | 0.4505 m | 1.1860 m | 3 | 0.028 s |
| Haider | 0.4310 m | 1.1890 m | 6 | 0.064 s |

No sampled 0.08 m camera sphere overlapped solid geometry on the main stair runs. Target line hits did occur transiently along the routes. The upper stills visibly show the placeholder capsule filling much of the central frame, which obscures the intended route despite the absence of a sampled upper-landing collision. The extreme pitch trial kept the camera close on the wider return and did not establish neutral-pitch recovery time. The inside D08 replay separately reached a 0.284 m camera-to-target sample. No camera alternatives were applied. Repeat human free-look and turn recovery with the final character meshes before judging a permanent change.

Abid reproduced a brief ungrounded transition at (−17.070, 1.104, 0.338). All three also had momentary ungrounded samples near the same Lounge turn. Floor rays across X −17.30 to −16.98 and Z 0.10 to 1.90 all found the continuous hospital floor at Y = 0. Grounding recovered without intervention, and all three completed the route. Current evidence supports a **brief recoverable grounding transition**. The controlling contact or animation cause was not isolated.

## Doors and circulation

D04 and D08 were opened and traversed by all three characters. Abid's closed samples were 0.0° residual for both leaves, with reopening close to 89.6°. In the separate D08 inside replay Abid faced −Z at (16.693, 1.050, 14.340), cycled the door through closure and reopening twice, then exited the stairwell. The leaf readings were within roughly 0.1° symmetry at the inside check. No trapping was observed at that tested spot. It does not represent a near-leaf trapping grid. The full static trial found zero furnishing intersections above 2 mm. The [door register](HOSPITAL_V2_PHASE_7_3_6C_DOOR_CLEARANCE_REGISTER.csv) distinguishes current from historical live evidence. Physical latch, visible prompt targeting and all remaining door angles or swing boundaries require the manual checklist.

Phase B wider-route evidence remains the basis for the Staff corridor route via (5.90, −13.10), both Emergency bay approaches, the Consultation south/east desk approach and the aisle east of X3. E3/E5 is a service gap with about 652.5 mm collider clearance against the 800 mm controller. D01 and Floor 02 remain solid closures and D05/D07 remain open. All three completed stair ascent and descent and walked through the open elevator cabin frames. The existing visual elevator controls were preserved.

## Cabinet trial results

A and B used identical camera poses and lighting for each cabinet. Trial B used rays at backing heights and across the rear face. The rays found no closer colliding projection at those samples, so the wall face plus a **12 mm diagnostic allowance** defined the comparison, not an adopted installation requirement. Floor rays from +40 mm hit at the expected 40 mm at all four sample points on each pose. All A and B positions had zero nonfloor overlaps and zero door intersections above 2 mm in the 418-pose sweep. Front clearance is a capped ray check, and a reading of 4 m means no hit in range. Stationary cabinet fronts have no physical drawer operation, so a human reach and movement check must precede an approval. No intermediate C trial was necessary for the visual comparison.

| Cabinet | Approved A XYZ m | Temporary B XYZ m | Rear gap A → B | Closest sampled side A → B | Recommendation |
|---|---|---|---|---|---|
| C5 | (18.5500, 0, 1.9800) | (18.5500, 0, 1.4355) | 556.5 → 12 mm | 416.6 → 416.6 mm | Consider B for a more natural wall alignment after checking reach and room circulation. |
| P25 | (−16.6000, 0, 12.1200) | (−16.6000, 0, 12.5645) | 456.5 → 12 mm | 2366.6 → 2366.6 mm | Consider B for visual alignment after checking bedside circulation and trim. |
| X4 | (18.5600, 0, −6.2000) | (18.5600, 0, −6.5645) | 376.5 → 12 mm | 406.6 → 406.6 mm | Consider B only as an assembly. All three diagnostic accessories retained their host-local transforms and zero measured support delta. |
| N4 | (−7.3700, 0, −2.4500) | (−7.3700, 0, −2.5645) | 126.5 → 12 mm | 696.6 → 696.6 mm | Retain A. The small appearance change has limited value near the existing workstations, and moving N4 reduces the opposite-side ray from 3.9481 to 2.7581 m. |

All four front samples in A and B were clear to the 4 m cap. All cabinet and hosted accessory transforms were restored. These are proposals for separate approval.

## IV and Nurse Station

P15, P16, P23, T6 and T7 use URP/Lit transparent queue 3000. E10 and E11 are bare poles. The captured near, reverse and wider views show visibly subtle bags against pale backgrounds, with low contrast on parts of the tubing and labels. The views examined did not establish a severe sorting fault or detached hook. They do not settle moving-camera sorting, legibility at gameplay distance or liquid rendering from all angles. X4 support, a Treatment monitor, Storage supplies, E16 and F1 were recorded as representative support checks. Architectural backing and all hosts stayed at the published baseline.

At Y 1.28 m, the Nurse Station aperture mostly shows the ceiling and upper corridor. At Y 1.65 m, the opposite wall and doorway are more visible. This confirms the seated visual limitation independently of the glazing collider. D05 remains usable. Preserve the sill, glazing and workstation positions while reviewing whether seated observation is a required design goal.

## Temporary navigation

No assigned or active production navigation data existed. Two in-memory collider bakes used the same 837 collected non-trigger sources, walkable area 0, the default physics mask excluding Player, a 40 × 7 × 45 m region, 2 m height, 45° slope and 256 tile size. The baseline profile used radius 0.50 m, climb 0.75 m and 0.1667 m voxel size. The diagnostic profile used radius 0.40 m, climb 0.30 m and 0.08 m voxels. Door-state snapshots were taken with operable leaves closed and open. Permanent closures stayed solid, and the production scene pivots were restored before running each query. No agent or NavMeshSurface was installed.

With doors open, both profiles reached the spine, Reception and Waiting approaches, Patient Wing approach, Lounge, Nurse Station, Treatment, both Emergency bays, both stair landings and the elevator cabin. The open 0.50 m upper-stair route was 15.360 m over eight corners. Six single-door room paths remained partial in both profiles, including Staff and Storage. Because radius, climb and voxel size changed together, that comparison does not isolate one cause. Closed doors interrupted relevant room approaches. The two closure destinations outside the supported geometry could not be sampled. The stair and corridor coverage and selected successful paths are shown in the gallery. Coverage holes around objects are visible, but exhaustive surface leakage and per-path bottleneck widths were not measured. All temporary data and overlays were removed and production triangulation returned zero triangles.

No approved Hospital V2 AI navigation requirement was found. Keep production unbaked until the lead identifies actual AI routes. If needed, test door-state policy and single-door thresholds in isolation before proposing a production bake. No Dr. Hale, NPC, agent or elevator connection was introduced.

## Final integrity

After harness removal Unity responded in Edit Mode with Hospital_V2 active and saved, compilation and asset updating idle, zero errors and two existing Hale CS0618 warnings. All 133 live roots matched the published register by ID, prefab, activity, pose and connection, including curtains, E16, Staff chairs, cabinet anchors and X4 accessories. All 70 production prefabs passed the reference scan. W3 remained clear. The four original 4K PNG hashes, four 2048 caps and eleven original GLB hashes matched. No production files, packages or settings changed. The 81 screenshot links and corresponding ZIP entries were checked. All ZIP bytes matched the individual PNG files by SHA-256. C2–C7 evidence remains unstaged, uncommitted and unpushed.

[Issue register](HOSPITAL_V2_PHASE_7_3_6C_ISSUE_REGISTER.md) · [Correction proposals](HOSPITAL_V2_PHASE_7_3_6C_CORRECTION_PROPOSALS.md) · [Camera and grounding](HOSPITAL_V2_PHASE_7_3_6C_CAMERA_GROUNDING_REGISTER.csv) · [Door clearance](HOSPITAL_V2_PHASE_7_3_6C_DOOR_CLEARANCE_REGISTER.csv) · [Cabinet trials](HOSPITAL_V2_PHASE_7_3_6C_CABINET_TRIAL_REGISTER.csv) · [Navigation paths](HOSPITAL_V2_PHASE_7_3_6C_NAVMESH_TRIAL_REGISTER.csv) · [Manual checklist](HOSPITAL_V2_PHASE_7_3_6C_MANUAL_TEST_CHECKLIST.md) · [Visual review](HOSPITAL_V2_PHASE_7_3_6C_VISUAL_REVIEW.html) · [Screenshot ZIP](Captures/Hospital_V2_736C_Review_Images.zip)
