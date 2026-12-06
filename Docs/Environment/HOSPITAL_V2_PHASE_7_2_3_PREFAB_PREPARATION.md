# Hospital V2 Phase 7.2.3 prefab preparation

## Checkpoint

The project lead approved Phase 7.2.2. Local HEAD was `9ce2d24109e4cdd95be0fff598b0c16f2929aa44` on `ward13_ai_development`, with a clean starting tree. A direct GitHub ref query returned `483abbf14c3bc2cbef281d81dc1c77ac572b6f23` for the remote branch, matching the local remote-tracking ref. The local approved checkpoint is one commit ahead. No Git history or remote refs changed during this task. Unity 6000.6.2f1 reported Hospital V2 clean in Edit Mode before and after preparation.

## Prefab inventory

Prefab paths below are relative to `Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/`. Sources are under `Assets/_Ward13/HospitalPack/Models/`. Dimensions are X, Y, Z in metres, using imported standing orientation for raw bounds and final prefab axes for normalized bounds. Scale is the uniform multiplier on Visuals applied to the already-imported model. These measurements use renderer bounds in the preview scene.

| Prefab path | Source and approved material | Original bounds | Normalized bounds | Scale | Pivot |
|---|---|---|---|---:|---|
| `Prefabs/Clinical/PF_Hospital_Bed.prefab` | `bed.fbx` / `MAT_HV2_Bed` | (1.415, 1.182, 3.212) | (1.005, 0.839, 2.281) | 0.71 | floor |
| `Prefabs/Seating/PF_Waiting_Bench.prefab` | `bench.fbx` / `MAT_HV2_SharedFurniture` | (2.356, 1.268, 0.785) | (1.885, 1.015, 0.628) | 0.80 | floor |
| `Prefabs/Seating/PF_Visitor_Chair.prefab` | `chair.fbx` / `MAT_HV2_SharedFurniture` | (0.817, 1.398, 0.966) | (0.507, 0.867, 0.599) | 0.62 | floor |
| `Prefabs/Tables/PF_Table.prefab` | `table.fbx` / `MAT_HV2_SharedFurniture` | (2.415, 1.048, 1.622) | (1.690, 0.733, 1.136) | 0.70 | floor |
| `Prefabs/Cabinets/PF_Cabinet_01_Warm.prefab` | `cabinet_1.fbx` / `MAT_HV2_SharedFurniture` | (2.008, 0.857, 0.779) | (1.667, 0.712, 0.647) | 0.83 | floor |
| `Prefabs/Cabinets/PF_Cabinet_01_Clinical.prefab` | `cabinet_1.fbx` / `MAT_HV2_ClinicalCabinets` | (2.008, 0.857, 0.779) | (1.667, 0.712, 0.647) | 0.83 | floor |
| `Prefabs/Cabinets/PF_Cabinet_02_Warm.prefab` | `cabinet_2.fbx` / `MAT_HV2_SharedFurniture` | (1.014, 0.654, 0.489) | (0.984, 0.634, 0.475) | 0.97 | floor |
| `Prefabs/Cabinets/PF_Cabinet_02_Clinical.prefab` | `cabinet_2.fbx` / `MAT_HV2_ClinicalCabinets` | (1.014, 0.654, 0.489) | (0.984, 0.634, 0.475) | 0.97 | floor |
| `Prefabs/Cabinets/PF_Cabinet_03_Warm.prefab` | `cabinet_3.fbx` / `MAT_HV2_SharedFurniture` | (0.651, 0.789, 0.540) | (0.521, 0.631, 0.432) | 0.80 | floor |
| `Prefabs/Cabinets/PF_Cabinet_03_Clinical.prefab` | `cabinet_3.fbx` / `MAT_HV2_ClinicalCabinets` | (0.651, 0.789, 0.540) | (0.521, 0.631, 0.432) | 0.80 | floor |
| `Prefabs/Clinical/PF_IV_Pole.prefab` | `IV_Bag_holder.fbx` / `MAT_HV2_IVPole` | (0.722, 2.003, 0.721) | (0.642, 1.782, 0.641) | 0.89 | floor |
| `Prefabs/Clinical/PF_IV_Bag.prefab` | `IV_Bag.fbx` / `MAT_HV2_IVBag` | (0.471, 1.167, 0.482) | (0.364, 0.887, 0.162) | 0.76 | eye |
| `Prefabs/Clinical/PF_Wheelchair.prefab` | `wheel_chair.fbx` / `MAT_HV2_Wheelchair` | (1.007, 1.352, 1.487) | (0.725, 0.973, 1.071) | 0.72 | floor |
| `Prefabs/Accessories/PF_Magazine_QuietGarden.prefab` | `Magazine1.fbx` / `MAT_HV2_Magazine` | (0.192, 0.005, 0.265) | (0.192, 0.005, 0.265) | 1.00 | surface |
| `Prefabs/Signage/PF_Exit_Sign.prefab` | `Exit_sign.fbx` / `MAT_HV2_ExitSign` | (0.565, 0.377, 0.062) | (0.565, 0.377, 0.062) | 1.00 | wall |
| `Prefabs/Clinical/PF_IV_Pole_With_Bag.prefab` | Nested pole and bag prefabs | Component bounds above | (0.642, 1.782, 0.641) | 1.00 on each nested root | Floor |

The 15 single-model wrappers use Root → Visuals → linked FBX. Roots have zero translation, identity rotation and unit scale. Floor pivots are centred in X/Z at the lowest rendered point. The seating and cabinets face +Z. The bed uses +Z at the foot, so use local −Z when interpreting the plan’s head direction. The table’s long axis is local X. The pole’s +Z indicates the selected hook. The magazine lies Y-up with its reading edge toward +Z. The EXIT model rotates 180° so the reference face is +Z, with the back plane at Z = 0 and the pivot vertically centred. The bag has −45° yaw correction, an attachment pivot inside the eye and an explicit HangingEye transform. Bag and sign bounds legitimately extend below their non-floor pivots.

Cabinet finish pairs use identical wrapper transforms and the same linked FBX. Their material reference is the only visual difference. Clinical is intended for Patient Rooms 1 and 2, Emergency, Treatment, Examination and Nurse Station. Warm laminate is intended for Consultation, Patient Lounge, Staff and Storage. This approach keeps shared mesh identity without adding a dependency from one cabinet finish to another.

The IV assembly contains nested instances of PF_IV_Pole and PF_IV_Bag. The bag’s eye root is seated at the pole’s BagHook at (−0.0090, 1.6856, 0.2490) m. The wheels remain at Y = 0. Both components retain their source geometry, visual materials and independent reuse. The tube hangs to the side within the pole’s overall floor envelope. Close and orbit views support visual inspection of the hook and tubing; final overlaps with room objects and transparency sorting under gameplay movement remain placement checks.

## Approved footprint compatibility

The current controller is 2.00 m high and 0.80 m wide before skin considerations. Approved fixed door, camera and circulation reserves still govern placement. Uniform scale retains source proportions rather than flattening or stretching furniture to suit every envelope.

| Model | Fit against approved furnishing plan |
|---|---|
| Bed | 1.005 × 2.281 fits 1.02 × 2.30 with scheduled orientation. |
| Bench | 1.885 × 0.628 fits the 2.12 × 0.63 envelope when rotated to the scheduled axis. Depth margin is about 2 mm across the model; verify against final wall and collision standoff. |
| Chair | Depth 0.599 exceeds the scheduled 0.55–0.58 m depths by about 19–49 mm. Keep the proportional 0.867 m height and resolve chair approach space before placement. |
| Table | 1.690 × 1.136 exceeds L3’s 1.45 × 0.76 and S1’s 1.57 × 0.84. The 0.733 m height suits a break table. L3 calls for a lower table and needs a separately reviewed fit. |
| Cabinet 1 | Width 1.667 fits the assigned casework. Depth 0.647 fits 0.65 m positions and exceeds P1A, P25, C5 and X4 by about 47, 27, 7 and 7 mm respectively. |
| Cabinet 2 | 0.984 × 0.475 fits K5’s 1.00 × 0.49. |
| Cabinet 3 | Width 0.521 exceeds the 0.52 bedside allowance by about 1–2 mm. Depth 0.432 fits 0.50. Verify tight fits with actual wall and collision standoff. |
| Pole, bag and assembly | Pole and full assembly fit 0.65 × 0.65. The bag consumes no separate planned floor footprint. |
| Wheelchair | 0.725 × 1.071 fits E7’s 0.73 × 1.08. |
| Magazine and EXIT | Tabletop and wall attachment assets. Verify a clear contact surface, sign mounting and reader orientation when placement is authorized. |

## Phase 7.2.6 collision recommendations

The source models and saved prefabs have zero colliders. Consider simple compound boxes for the bed, bench, chair, table and wheelchair. Preserve leg space or accessible underneath areas where useful. Use one conservative box for most cabinet bodies, with additional shapes only when necessary. Review a compact base box and thin upright shape for the IV pole, avoiding a large invisible volume around the hook and tubing. The bag, magazine and wall EXIT prop should generally have no gameplay collision. No physics, scripts or production collider placeholders were added. E16’s unsupported rail overhang and mounting clearance remain pending for the curtain placement review.

## Validation and review sheets

Unity instantiated all 16 saved assets in isolated previews. Root transform, linked FBX/mesh, approved URP/Lit material texture, missing component, ground datum and collider checks reported zero failures. All eight approved materials and 19 textures remain unchanged. The approved scene and other tracked Unity content match the starting checkpoint. The preview scene returned to its previous count on cleanup. The grid spacing is one metre; the dark vertical bar marks the current 2 m controller height. Ground contact was checked numerically at the pivot; the grid sits behind the model in the images.

- [Floor furniture and proportions](Captures/Hospital_V2_723/01_Floor_Furniture.jpg)
- [All cabinet finishes](Captures/Hospital_V2_723/02_Cabinet_Finishes.jpg)
- [Individual IV parts and assembled IV](Captures/Hospital_V2_723/03_IV_Assembly.jpg)
- [EXIT and magazine attachment pivots](Captures/Hospital_V2_723/04_Attachment_Pivots.jpg)
- [IV assembly orbit](Captures/Hospital_V2_723/05_IV_Assembly_Orbit.jpg)
- [IV hook details and gameplay-distance perspective](Captures/Hospital_V2_723/06_IV_Details.jpg)

## Working tree

The Console started with four existing CS0618 warnings, three MCP disconnect messages and two Unity Services token-exchange exceptions. The final check showed the same four script warnings, five MCP disconnect messages and five Unity Services exceptions. No prefab validation or script compilation errors were reported. Unity was idle after the checks. The prior clean compile remains the latest script compile.

This checkpoint includes the sixteen prefabs and their metadata, the Prefabs folder and category metadata, the review sheets and this report. It updates DEVELOPMENT_PROGRESS.md and the furnishing inventory. Phase 7.2.3 is complete and approved. Phase 7.2.4 is next, pending implementation authorization.
## Final review verification

### Appearance under isolated lighting

Unity verified all sixteen saved prefab material assignments against the Phase 7.2.2 mapping, including the clinical variants and both nested IV materials. Git found no changes to the approved materials, textures, source FBXs or Hospital V2. The comparison varies the light direction and fill on the same prefabs at a fixed view, then shows the final approved 7.2.2 references at their original angles. The hospital-like rig uses a warm-neutral key and cool fill as an approximation. It does not simulate installed room lighting.

With unchanged materials, the clinical cabinet fronts, bed end panels and EXIT housing shift from light to darker grey as the key and fill move, while their upward-facing surfaces remain bright. The seating remains dark relative to the housing under all rigs, consistent with its approved upholstery. The translucent saline bag and its small label are sensitive to lighting and background. The captures support direction and surface orientation as causes of the contrast. Camera exposure and cast shadows were not varied independently, so the images do not establish their contribution in the actual rooms. No material correction is indicated by this check.

- [Matched lighting comparison and final Phase 7.2.2 references](Captures/Hospital_V2_723/08_Lighting_Comparison.jpg)
- [All 16 prefabs on one scale with a 2.00 m controller-height reference](Captures/Hospital_V2_723/07_Complete_Library_Scale.jpg)

### Placement conflict register

Measurements use the scheduled world X/Z orientation at each planned centre. Differences are actual minus approved in millimetres, rounded from bounds recorded to 1 mm. Width and depth trade axes for east- or west-facing assets. Read-only Unity box probes at the listed positions found no solid scene collider intersections. The 2D check compared actual envelopes against planned neighboring objects, reserved paths and doorway approach pads. No affected envelope entered the documented door reserves or circulation lanes. S1 intersected the four scheduled chair envelopes. These checks do not exercise moving doors, future prop collision, seated access, or the third-person camera.

| Position | Approved X × Z (m) | Actual X × Z (m) | ΔX / ΔZ (mm) | Review |
|---|---:|---:|---:|---|
| R2 | 0.540 × 0.550 | 0.599 × 0.507 | +59 / -43 | Chair access |
| R3 | 0.540 × 0.550 | 0.599 × 0.507 | +59 / -43 | Chair access |
| W1 | 0.630 × 2.120 | 0.628 × 1.885 | -2 / -235 | Tight fit check |
| W2 | 0.630 × 2.120 | 0.628 × 1.885 | -2 / -235 | Tight fit check |
| O1 | 2.120 × 0.630 | 1.885 × 0.628 | -235 / -2 | Tight fit check |
| O2 | 2.120 × 0.630 | 1.885 × 0.628 | -235 / -2 | Tight fit check |
| P1A | 1.800 × 0.600 | 1.667 × 0.647 | -133 / +47 | Casework standoff |
| P13 | 0.520 × 0.500 | 0.432 × 0.521 | -88 / +21 | Bedside fit |
| P14 | 0.520 × 0.500 | 0.432 × 0.521 | -88 / +21 | Bedside fit |
| P15 | 0.650 × 0.650 | 0.642 × 0.641 | -8 / -9 | Tight fit check |
| P16 | 0.650 × 0.650 | 0.642 × 0.641 | -8 / -9 | Tight fit check |
| P17 | 0.560 × 0.580 | 0.599 × 0.507 | +39 / -73 | Chair access |
| P19 | 0.560 × 0.580 | 0.599 × 0.507 | +39 / -73 | Chair access |
| P22 | 0.520 × 0.500 | 0.432 × 0.521 | -88 / +21 | Bedside fit |
| P23 | 0.650 × 0.650 | 0.642 × 0.641 | -8 / -9 | Tight fit check |
| P24 | 0.560 × 0.580 | 0.599 × 0.507 | +39 / -73 | Chair access |
| P25 | 1.800 × 0.620 | 1.667 × 0.647 | -133 / +27 | Casework standoff |
| L1 | 0.630 × 2.120 | 0.628 × 1.885 | -2 / -235 | Tight fit check |
| L2 | 0.630 × 2.120 | 0.628 × 1.885 | -2 / -235 | Tight fit check |
| L3 | 0.760 × 1.450 | 1.136 × 1.690 | +376 / +240 | Table review |
| L4 | 0.560 × 0.580 | 0.507 × 0.599 | -53 / +19 | Chair access |
| N2 | 0.540 × 0.550 | 0.599 × 0.507 | +59 / -43 | Chair access |
| N3 | 0.540 × 0.550 | 0.599 × 0.507 | +59 / -43 | Chair access |
| N4 | 1.850 × 0.650 | 1.667 × 0.647 | -183 / -3 | Tight fit check |
| T5 | 1.850 × 0.650 | 1.667 × 0.647 | -183 / -3 | Tight fit check |
| T6 | 0.650 × 0.650 | 0.642 × 0.641 | -8 / -9 | Tight fit check |
| T7 | 0.650 × 0.650 | 0.642 × 0.641 | -8 / -9 | Tight fit check |
| C2 | 0.550 × 0.550 | 0.507 × 0.599 | -43 / +49 | Chair access |
| C3 | 0.550 × 0.550 | 0.507 × 0.599 | -43 / +49 | Chair access |
| C4 | 0.550 × 0.550 | 0.507 × 0.599 | -43 / +49 | Chair access |
| C5 | 1.750 × 0.640 | 1.667 × 0.647 | -83 / +7 | Casework standoff |
| X3 | 0.540 × 0.550 | 0.507 × 0.599 | -33 / +49 | Chair access |
| X4 | 1.750 × 0.640 | 1.667 × 0.647 | -83 / +7 | Casework standoff |
| E5 | 1.850 × 0.650 | 1.667 × 0.647 | -183 / -3 | Tight fit check |
| E6 | 1.850 × 0.650 | 1.667 × 0.647 | -183 / -3 | Tight fit check |
| E7 | 0.730 × 1.080 | 0.725 × 1.071 | -5 / -9 | Tight fit check |
| S1 | 1.570 × 0.840 | 1.690 × 1.136 | +120 / +296 | Table review |
| S2 | 0.540 × 0.550 | 0.507 × 0.599 | -33 / +49 | Chair access |
| S3 | 0.540 × 0.550 | 0.507 × 0.599 | -33 / +49 | Chair access |
| S4 | 0.540 × 0.550 | 0.507 × 0.599 | -33 / +49 | Chair access |
| S5 | 0.540 × 0.550 | 0.507 × 0.599 | -33 / +49 | Chair access |
| S7 | 1.850 × 0.650 | 1.667 × 0.647 | -183 / -3 | Tight fit check |
| K5 | 1.000 × 0.490 | 0.984 × 0.475 | -16 / -15 | Tight fit check |
| E10, E11 | 0.650 × 0.650 | 0.642 × 0.641 | −8 / −9 | Tight fit check |

- **Chair access.** The overrun projects along each chair’s front-to-back axis. A centered north/south chair at a 0.55 m bay extends about 25 mm farther in each direction; east/west chairs can extend about 30 mm each side at the 0.54 m schedules. Current fixed walls and door approaches clear at the checked poses. Verify under-desk insertion, pullback, player turns and shoulder-camera space with the final assigned desks and colliders. Reserved staff workstation chairs need the same review if this visitor chair is used there.
- **L3.** The table’s short dimension exceeds the lounge envelope by 376 mm and its long dimension by 240 mm. The checked pose leaves about 0.60 m between its east edge and the reserved interior lane and stays clear of D04’s pad. The extra width still reduces the informal seating approach, and the 0.733 m tabletop is a break-table height. Recommend a separate low coffee table within 0.76 × 1.45 m for consideration in Phase 7.2.4 or 7.2.5.
- **S1.** The actual table fits the fixed room, clears D12’s approach and leaves about 0.73 m between its west edge and the reserved west bypass. Its rectangular envelope overlaps each scheduled chair by about 53 mm front-to-back when the neighboring chair is evaluated at its scheduled size, or 78 mm with the prepared chair. The 0.733 m height suits the staff use. It is a viable candidate if a revised seating layout is approved and checked for visual leg overlap, chair access, circulation and camera turns. Trial roughly 0.10–0.15 m outward chair shifts during placement. If the approved chair centres must be retained, select a table that fits 1.57 × 0.84 m.
- **Casework standoff.** P1A, P25, C5 and X4 exceed approved depth by 47, 27, 7 and 7 mm respectively. At a fixed centre that is about 24, 14, 4 and 4 mm added toward each side. None hit fixed walls or door reserves in the samples. Keep the casework proportional, verify the installed wall gap and drawer-side approach, and approve any needed offset rather than assuming spare clearance.
- **Bedside fit.** P13, P14 and P22 face east, so their sideways overrun is on world Z. The 0.521 m cabinet frontage also nominally exceeds the 0.520 m frontage used in the earlier generic comparison. No planned object or door reserve intersected these poses. Confirm the bed-side access, selected yaw and collider standoff before placing the cabinet.
- **Tight fit checks.** Benches have only 2 mm total depth allowance, the wheelchair has 5 mm width and 9 mm depth allowance, and pole assemblies have 8 mm and 9 mm. Narrow nominal margins are especially sensitive to trim, wheel or pole collider shape and the finalized placement yaw. Keep doorway approaches clear and verify physical support, circulation and camera clearance during placement and Phase 7.2.6 collider work.

### Decisions and scope

This review found no defect that requires changing the prepared prefab assets. L3 source selection and S1 seating or table selection must be resolved before committing those placements. Chair pullback, casework standoff, and tight fixture margins can be checked against final meshes and colliders during placement. The approved coordinates, furnishings and Hospital V2 scene were preserved. Unity remained in Edit Mode.

## Project lead approval

Phase 7.2.3 is complete and approved, including the final visual review and verification.

1. All 16 prepared furniture prefabs are approved.
2. The eight approved materials and 19 textures are to remain unchanged.
3. Provide a separate low coffee table for Patient Lounge L3 through later acquisition or in-house creation. The recommended dimensions are 1.20–1.40 m wide, 0.55–0.70 m deep and 0.40–0.45 m high, within the approved envelope and orientation.
4. Retain the existing table as the first S1 candidate. Test approximately 0.10–0.15 m outward chair adjustments during placement. Final coordinates require clearance validation and approval. Select a smaller table if the trial is unsuccessful.
5. Carry forward the minor footprint and wall standoff checks to placement. Verify collision and player and camera clearance with the final collider setup. Recheck IV transparency in the furnished scene and verify E16 curtain rail support and mounting clearance before mounting.
6. Preserve the approved Hospital V2 architecture, lighting, gameplay and existing scene content. The approved furnishing coordinates remain the placement baseline.

Phase 7.2.4 — Missing Asset Acquisition is the next checkpoint, pending implementation authorization.

