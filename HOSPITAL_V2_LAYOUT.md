# Hospital V2 layout recovery

## Approved design controls

The handover specifies a 40 × 45 m hospital centered at Unity origin (0, 0, 0), with X from −20 to 20, Z from −22.5 to 22.5, finished floor Y = 0, and standard ceiling underside Y = 3.2. The live inactive blockout provides evidence of the older arrangement, adjacency, and openings. Its dimensions are recorded separately.

## Recovered D3 design

Centers and supplied sizes are confirmed inputs. Bounds are calculated as center ± half the supplied width or length. Whether the dimensions describe clear interiors or layout zones is unresolved.

| Area | Center (X, Z) | Width × length (m) | X range (m) | Z range (m) |
|---|---|---|---|---|
| Patient Room 1 | (-13.5, 17.75) | 13 × 9.5 | -20 to -7 | 13 to 22.5 |
| Patient Room 2 | (-13.5, 8.75) | 13 × 8.5 | -20 to -7 | 4.5 to 13 |
| Patient Lounge | (-15.25, 0.75) | 9.5 × 7.5 | -20 to -10.5 | -3 to 4.5 |
| Nurse Station | (-5.75, 0) | 6.5 × 6 | -9 to -2.5 | -3 to 3 |
| Treatment Room | (0.5, 17.75) | 15 × 9.5 | -7 to 8 | 13 to 22.5 |
| Elevator Lobby | (10.75, 17.75) | 5.5 × 9.5 | 8 to 13.5 | 13 to 22.5 |
| Stairwell | (16.75, 17.75) | 6.5 × 9.5 | 13.5 to 20 | 13 to 22.5 |
| Consultation Room | (15.25, 5) | 9.5 × 8 | 10.5 to 20 | 1 to 9 |
| Examination Room | (15.25, -3) | 9.5 × 8 | 10.5 to 20 | -7 to 1 |
| Emergency | (−13.5, −12) | Unconfirmed | Unresolved | Unresolved |
| Main Lobby | (1.25, −16.75) | Unconfirmed | Unresolved | Unresolved |

- The nine fully dimensioned rectangles remain within the footprint and have no positive-area overlaps. Patient Rooms 1 and 2 touch at Z = 13. Patient Room 2 and the Patient Lounge touch at Z = 4.5. Consultation and Examination touch at Z = 1.
- Patient Room 1, Treatment Room, Elevator Lobby, and Stairwell share consecutive north-row edges at X = −7, 8, and 13.5. The row uses the full 40 m width and reaches Z = 22.5. The west patient rooms and lounge and the east consultation and examination rooms also reach the envelope.
- The exterior walls use 0.20 m of space inside the footprint. Any D3 rectangle touching the footprint is reduced on that edge if interpreted as clear interior space. The shared edges also leave no separate width for partitions. Confirm wall ownership and clear-room dimensions before Phase 6.4.
- Emergency and Main Lobby fit as center points. Their missing extents prevent overlap checks and confirmation of their connection to the entrance and corridors. The inactive blockout entrance at Z = −23, X = −2 to 2 is historical evidence. Its placement is outside the current footprint and is unconfirmed for D3.

## Phase 6.1–6.3 implementation

The construction hierarchy has one 40 × 45 × 0.2 m floor at (0, −0.1, 0), using a box collider and the existing project hospital floor material. The old oversized floor is inactive and the older blockout remains inactive.

The exterior shell uses 86 linked `PF_Wall_2m` instances. North and south run the full 40 m at Z = ±22.4. East and west sit at X = ±19.9 and span Z = −22.3 to 22.3, butting into the north and south walls. Each side uses two 1.3 m end modules scaled on local X only to close the run. Wall tops reach Y = 3.2. The shell is continuous pending confirmation of entrance locations and widths.

## Approved Phases 6.4–6.6 floor plan

[Annotated top-down floor plan](HOSPITAL_V2_FLOOR_PLAN.svg). North is +Z and east is +X. Dimensions are in metres. The team approved the opening locations, circulation extents, and layout adjustments in this plan. The plan retains the 40 × 45 m shell, the Y = 0 floor, and the Y = 3.2 wall top.

### Room boundaries and departures from D3

Treat the recovered D3 rectangles as nominal layout zones. Interior walls are 0.20 m thick and centered on shared lines. Perimeter walls already take 0.20 m inward. A shared wall appears once, and perpendicular runs butt into it instead of passing through it. Room clear dimensions therefore differ from the nominal zones.

Patient Room 1 is boxed in by the shell, Treatment, and Patient Room 2. The plan proposes a **3.4 × 3.5 m notch** in the northeast corner of Patient Room 2, X [−10.4, −7], Z [9.5, 13]. It becomes an independent access spur from the north gallery to Patient Room 1. Patient Room 2 keeps its D3 nominal envelope and has an L-shaped enclosure with **98.6 m² nominal plan area** before wall allowances. Its own door opens onto the patient approach. All other fully dimensioned D3 rooms retain their nominal rectangles.

The older blockout established a south entry, reception and waiting on opposite sides, a central corridor, and side branches. Its entrance lobby was 18 × 16 m, Emergency was 16 × 14 m, and the main corridor was 7 m wide. The old Emergency placement was east of the spine. The D3 center on the west side governs this plan. The old lobby and Emergency dimensions cannot fit at their D3 centers within the footprint. No separate staff or storage dimensions were recovered.

| Proposed space | Center or anchor (X, Z) | X range | Z range | Nominal dimensions |
|---|---|---|---|---|
| Emergency | (−13.5, −12), D3 center | −20 to −7 | −17 to −7 | 13 × 10 |
| Main lobby core | (1.25, −16.75), D3 center | −5.5 to 8 | −22.5 to −11 | 13.5 × 11.5 |
| Lobby overflow | Open to lobby along west side | −20 to −5.5 | −22.5 to −17 | 14.5 × 5.5 |
| Reception zone | West side of lobby | −5.25 to −1.25 | −18 to −12 | 4 × 6 |
| Waiting zone | East side of lobby | 4.5 to 7.75 | −20 to −12 | 3.25 × 8 |
| Staff area | (11.75, −16.75) | 8 to 15.5 | −22.5 to −11 | 7.5 × 11.5 |
| Storage | (17.75, −16.75) | 15.5 to 20 | −22.5 to −11 | 4.5 × 11.5 |

Reception and waiting are open-use zones with an unobstructed path through the lobby. The southwest overflow and the space immediately east of Emergency remain connected to the lobby without a separating wall. The 1.5 m residual strip between the lounge and nurse station at X [−10.5, −9], Z [−3, 3] is a closed service chase, outside the public route.

### Circulation and widths

Clear widths below are conservative after deducting 0.10 m at each partition face or 0.20 m at an exterior face. Open boundaries can be wider. The cross-corridors open directly into the spine and clinical concourse.

| Route | Proposed X range | Proposed Z range | Nominal width | Minimum clear width along run |
|---|---|---|---|---|
| Main spine | −2.5 to 4.5 | −11 to 9 | 7.0 | 6.8 |
| Central junction at spine and patient/clinical approaches | −2.5 to 4.5 | 1 to 9 | 7.0 × 8.0 zone | Open intersections |
| North gallery | −7 to 20 | 9 to 13 | 4.0 | 3.8 |
| Patient approach | −7 to −2.5 | 3 to 9.5 | 4.5 | 4.3 |
| Patient Room 1 spur | −10.4 to −7 | 9.5 to 13 | 3.4 | 3.2 |
| West cross-corridor | −20 to −2.5 | −7 to −3 | 4.0 | 3.8 |
| Clinical concourse | 4.5 to 10.5 | −7 to 9 | 6.0 | 5.8 |
| South clinical cross-corridor | 4.5 to 20 | −11 to −7 | 4.0 | 3.8 |

The public route runs from the entrance through the lobby and central junction, then to the north gallery for Treatment, Elevator Lobby, and Stairwell. The clinical concourse connects the north gallery and south clinical cross-corridor back to the spine to provide a loop. The west branch provides independent access to Emergency and the lounge. The spawn remains at (0, 0.1, −4) inside the open spine. The current camera uses a 4 m follow distance, 0.8 m shoulder offset, and 0.25 m collision radius. The plan provides room to turn at junctions, with gameplay checks still needed at doorways and the access spur.

### Door and window schedule

This is the Phase 6.4–6.6 schedule. The Phase 6.12 as-built schedule below supersedes its door types and retains the same centers.

Centers are world (X, Z) at Y = 0. Bay axis identifies the direction of the opening along the wall. All door schedules use the 3 m nominal double bay with 1.90 m clear frame width and 2.5216 m clear height. The existing placeholder controllers have a 1.00 m diameter, so the 0.95 m single frame is unsuitable. Install linked assemblies with doors swinging into their served rooms, except the exterior entrance, which swings outward. Verify open leaf clearance and interaction from both sides. The entrance ends at the footprint edge. An exterior apron is outside this plan.

| ID | Connection | Center (X, Z) | Bay axis | Assembly |
|---|---|---|---|---|
| D01 | Main entrance | (0, -22.4) | X | Double door |
| D02 | Patient Room 1 | (-8.7, 13) | X | Double door |
| D03 | Patient Room 2 | (-7, 7) | Z | Double door |
| D04 | Patient lounge | (-15.25, -3) | X | Double door |
| D05 | Nurse station | (-2.5, 1.2) | Z | Open double frame |
| D06 | Treatment room | (0.5, 13) | X | Double door |
| D07 | Elevator lobby | (10.75, 13) | X | Open double frame |
| D08 | Stairwell reserve | (16.75, 13) | X | Double door |
| D09 | Consultation | (10.5, 5) | Z | Double door |
| D10 | Examination | (10.5, -3) | Z | Double door |
| D11 | Emergency | (-13.5, -7) | X | Double door |
| D12 | Staff area | (11.75, -11) | X | Double door |
| D13 | Storage | (17.75, -11) | X | Double door |

| ID | Serves | Center (X, Z) | Bay axis |
|---|---|---|---|
| W01 | Patient Room 1 north | (-15, 22.4) | X |
| W02 | Patient Room 1 north | (-11, 22.4) | X |
| W03 | Treatment north | (1, 22.4) | X |
| W04 | Treatment north | (5, 22.4) | X |
| W05 | Consultation east | (19.9, 5) | Z |
| W06 | Examination east | (19.9, -3) | Z |
| W07 | Nurse station observation | (-2.5, -1.75) | Z |

Each 2 m window is a solid glazing bay using `PF_Window_2m`. Keep the exterior face aligned to the shell, allowing for the 0.177 m window depth versus the 0.20 m wall depth. For doors and windows on the exterior, resegment only the affected shell spans and keep all unaffected spans and the floor. Keep the elevator and stairwell footprints reserved. Build only their enclosing partitions and scheduled access during this pass.

## As built in Phases 6.4–6.6

The saved scene contains 25 interior wall runs and 131 new linked wall instances, including replacement spans around exterior bays. Ten original exterior spans affected by approved bays were deactivated and retained. The approved floor, unaffected shell spans, and inactive reference hierarchy were preserved. The scene has 17 department anchors and eight circulation anchors for inspection and later integration. The lobby overflow and junction signage space remain open.

### Clear dimensions and openings

| Enclosed area | Clear width × length in metres |
|---|---|
| Patient Room 1 | 12.7 × 9.2 |
| Patient Room 2 | L-shaped, 12.7 lower width, 9.3 upper width, 8.3 overall length |
| Patient lounge | 9.2 × 7.3 |
| Nurse station | 6.3 × 5.8 between solid wall faces |
| Treatment | 14.8 × 9.2 |
| Elevator lobby reserve | 5.3 × 9.2 |
| Stairwell reserve | 6.2 × 9.2 |
| Consultation and Examination | 9.2 × 7.8 each |
| Emergency | 12.7 × 9.8 |
| Staff | 7.3 × 11.2 |
| Storage | 4.2 × 11.2 |

The assigned room anchors match the approved schedule. Reception, waiting, main lobby, lobby overflow, and junction remain open-use zones. Measured clear cross-sections were 3.8 m in the north gallery and both cross-corridors, 3.3 m along the Patient Room 1 spur at X = −9.9, and 12.8 m across the combined spine and clinical concourse at Z = 0. Where the corridors open into the junction, the named width represents an allocated route through a wider open space.

All 13 door or frame bays and seven glazing bays are installed. D05 and D07 are open frames at 1.90 m clear width. At full runtime swing, the double door leaves reduce the clear width of the 11 operable bays to about 1.8235 m. Exterior glazing pivots are shifted outward by 0.0115 m to align the thinner glazing with the exterior face. Interior glazing centers remain on the approved partitions.

### Verification

- Unity reported 275 linked, solid wall and opening colliders, excluding the floor. A collider-bounds scan found no positive-volume intersections at a 0.1 mm tolerance. All 25 interior runs and all four shell runs had continuous collider coverage at Y = 2.8 m, above the doorway openings. It confirmed wall tops at Y = 3.2 m.
- A 0.10 m grid test with a 0.51 m clearance radius, using the as-built obstacle bounds and ignoring operable leaves, reached every public department and route anchor from the spawn. The service chase was unreachable.
- In Play Mode, the existing spawner was invoked for the Abid placeholder and the existing door interaction method was exercised on all 11 assemblies. Each door opened in its planned direction and closed again. Sphere casts using the interaction system's radius and range detected each assembly from both sides. With the doors open, the 1.00 m wide, 2.00 m tall controller passed all 13 bays in both directions, including the south threshold. The test drove the controller through Unity's movement API. It did not replay keyboard input or drive the normal third-person view through the full route.
- The entrance crossing verified the threshold. A supported exterior approach still requires a future apron beyond the current floor. The elevator lobby and stairwell remain reserved for Phase 6.8.
- Unity Console reported zero errors. The scene was saved, and a comparison against the baseline found no removed serialized objects and changes to existing records limited to construction parent references and the affected original shell spans.

Captures from Unity include the [orthographic Top view](Captures/Hospital_V2_6466_Top.png), [lobby](Captures/Hospital_V2_6466_Lobby.png), [central junction](Captures/Hospital_V2_6466_Central_Junction.png), [patient wing](Captures/Hospital_V2_6466_Patient_Wing.png), and [clinical wing](Captures/Hospital_V2_6466_Clinical_Wing.png). The Top capture used a temporary camera pointing down from +Y and excludes editor selection overlays and gizmos.

## As built in Phases 6.7–6.8

### Structure and main entrance

- Two linked 0.50 × 3.2 × 0.50 m lobby piers stand at (−5.5, −20.95) and (6.8, −20.95), outside the main entry route. They have solid colliders and decorative head and base trims. The central junction remains open, with shallow decorative corner protection on the exposed nurse station corner.
- The south apron is a supported 6 × 3.5 m slab, X [−3, 3], Z [−26, −22.5], with a solid BoxCollider and top at Y = 0. It meets the existing floor flush at Z = −22.5 and leaves the enclosed 40 × 45 m shell unchanged.
- The existing south door pivots and colliders were retained. Thin non-colliding meeting and header seals were added to its leaves to reduce the visible daylight gap.

### Elevator

The single elevator is centered on X = 10.75 within the approved lobby. The open front bay is at Z = 17.75 and uses the linked 3 m double frame with a 1.90 m clear opening. The clear cabin is approximately 4.20 × 4.25 m with a ceiling underside at Y = 3.2. Its finish sits over the continuous load-bearing floor. Wall, roof, frame, and parked door leaves have solid colliders. The exterior call button and floor indicator, interior control panel, and reserved floor 13 button are visible. The leaves are parked open for free access. Door travel, button logic, and the Ward 13 transition are future work. The cabin uses the hospital kit with three new shared finishes for the elevator and metal details.

### Stairwell

The switchback stays inside the reserved stairwell. Both flights are 2.55 m wide, with eight 0.20 m risers and 0.40 m treads each. The lower flight climbs north from Z = 16 to 19.2. The return flight climbs south. The intermediate landing is 6.20 × 3.10 m at Y = 1.6. The terminal landing is at Y = 3.2 and ends at a solid barrier 2.7 m above it. The stairwell enclosure extends locally to Y = 5.9. There is no open upper-floor route. Each flight has handrails and guards, with linked kit walls enclosing the stairs. No general ceiling, lighting, or second hospital floor was installed.

### Verification

- Physics inspected 72 new solid colliders. At 1 mm tolerance, the only reported penetrations were six designed handrail joints. The landing was adjusted to butt against the existing wall faces. The enclosed floor collider still measures 40 × 45 m.
- In Play Mode, the original Abid controller traversed the cabin in both directions and was supported on the apron. It ascended and descended both flights, crossed the intermediate landing, and stopped against the upper terminal barrier. The three current character prefabs share the measured 1.00 m wide, 2.00 m tall controller dimensions. The other two characters were not individually driven.
- A virtual keyboard supplied W to the existing movement update, which moved the Abid character through the open south door and onto the apron. This is a simulated input check. Stair and cabin traversal used direct controller movement.
- The existing third-person camera was sampled near the pillar, door, stair landings, and cabin. A cabin ceiling clip found on the first pass was resolved by raising the local ceiling to Y = 3.2. The final sampled camera spheres did not intersect geometry. In the cabin, the collision camera still retracted to roughly 0.48–0.52 m at the default 15° pitch and closer at steeper pitches. A free-look gameplay pass and any cabin-specific camera behaviour remain open.
- Unity Console reported zero errors before saving. Captures include the [orthographic Top](Captures/Hospital_V2_6768_Top.png), [structural details](Captures/Hospital_V2_6768_Structure.png), [entrance apron](Captures/Hospital_V2_6768_Apron.png), [elevator lobby](Captures/Hospital_V2_6768_Elevator_Lobby.png), [elevator interior](Captures/Hospital_V2_6768_Elevator_Cabin.png), and [stairwell](Captures/Hospital_V2_6768_Stairwell.png).

## As built in Phases 6.9–6.11

### Roof, fixtures, and floor

- Added 130 linked ceiling modules in dedicated bay groups. The standard underside is Y = 3.2 m, and the stairwell roof underside is Y = 5.9 m, with 2.7 m over the upper landing. The four existing elevator cabin ceiling modules remain at Y = 3.2 m. The roof closes against the stairwell headwall without overlapping it.
- Installed 72 linked emissive fluorescent fixtures, each with a short-range, cool-neutral, unshadowed realtime spotlight. Flat cool-neutral ambient light fills the gaps between fixture cones. The existing directional light remains the sole realtime shadow caster. The PC URP asset was retained. A metre-grid floor sample found at most three spot cones overlapping one point. A central-junction render sample was about 6% brighter with the fixtures' spotlights enabled than with the spotlights disabled. This is a scene comparison, not a photometric or target-hardware benchmark.
- The original slab material had a white base color and no texture. The new slab material uses a repeatable crop from the existing hospital floor atlas, with approximately 0.45 m tiles. The original atlas, material, and slab collider were preserved.
- Solid temporary parapets close the three exposed edges of the south apron. The upper stair terminal landing now has a wall-supported slab with 3.0 m of clearance underneath, preserving its Y = 3.2 m walking surface and opening the approach beyond D08.

No lightmaps were baked. The scene uses realtime lights as saved. A build profile on the target laptop can determine whether to bake static fill and keep selected fixtures realtime for later horror lighting.

### Verification

- The 134 ceiling colliders, including the four retained cabin modules, cover approximately 1,800 m². A 0.25 m grid check found no holes or duplicate coverage. The final penetration check found no unintended overlaps greater than 1 mm in the ceilings, revised landing, or apron barriers. The inherited room boundaries, doors, windows, and pillar positions were retained. The script and serialized-reference scan found zero missing scripts or unresolved non-null component references. The four spawner references resolved.
- The existing Character Selection buttons were invoked in Play Mode. Each loaded Hospital_V2, spawned the correct Abid, Areeba, or Haider placeholder, and bound the camera. Virtual keyboard input tested W and W+Left Shift through each character's existing movement code. Simulated E input passed through the existing camera interaction cast and opened all 11 interactive door assemblies. Door tests used controlled aim positions.
- With the doors open, direct controller tests passed all 13 bays in both directions for all three characters. Separate controller probes tested cabin entry and exit, both stair flights, the intermediate and upper landings, the terminal barrier, and all three apron boundaries with each character. Those probes supplement the earlier room and circulation reachability check. They did not trace one uninterrupted manual gameplay route.
- Hospital_V2 enables a scene-local option on the existing third-person camera. It lowers the pivot under close ceilings and adjusts framing when the collision cast shortens the follow distance. Other scenes retain their previous configuration. A simulated mouse delta exercised free-look. Sixteen controlled camera poses produced no geometry-sphere intersections. At the cabin center and 15° pitch, the camera had about 1.8 m of horizontal offset and kept the sampled body point on screen. Tight positions against the cabin rear, pillar, entrance, and upper stairs can still crop the character.
- Unity reported zero Console errors and warnings at verification. An Editor Play Mode sample was approximately 16.5 ms per frame on the current machine. A standalone target-laptop performance test and manual keyboard-and-mouse playthrough remain open.

### Final captures

- [Orthographic Top, ceilings hidden](Captures/Hospital_V2_6911/01_Top.png) · [Exterior, ceilings installed](Captures/Hospital_V2_6911/02_Exterior.png)
- [Entrance and lobby](Captures/Hospital_V2_6911/03_Entrance_Lobby.png) · [Central junction](Captures/Hospital_V2_6911/04_Central_Junction.png) · [Patient corridor](Captures/Hospital_V2_6911/05_Patient_Wing.png) · [Clinical corridor](Captures/Hospital_V2_6911/06_Clinical_Wing.png)
- [Patient room](Captures/Hospital_V2_6911/07_Patient_Room.png) · [Treatment room](Captures/Hospital_V2_6911/08_Treatment_Room.png)
- [Elevator lobby](Captures/Hospital_V2_6911/09_Elevator_Lobby.png) · [Elevator cabin](Captures/Hospital_V2_6911/10_Elevator_Cabin.png) · [Stairwell](Captures/Hospital_V2_6911/11_Stairwell.png)
- [Ceiling fixtures](Captures/Hospital_V2_6911/12_Ceiling_Fixtures.png) · [Spawned-player third-person view](Captures/Hospital_V2_6911/13_Third_Person.png)

Ceiling, cabin roof, and lighting visibility was restored after the Top capture. The scene was saved in Edit Mode.

## Phase 6.12 compliance audit

| Discrepancy | Recovered requirement and correction |
|---|---|
| Two visually inconspicuous lobby piers | Both live instances are active, use the prepared 0.50 × 3.2 × 0.50 m pillar, and have solid matching colliders. Add a second lobby bay and integrate two piers against junction wall faces without crossing the main route. |
| One repeating floor finish | The original pack contains both surface colors in its floor atlas, and the inactive blockout contains both floor-module test objects. No room allocation schedule was found locally. The owner approved white for public circulation and clinical areas and green for patient, nurse, and staff spaces. |
| Double doors installed for small rooms | Keep D01, D04, D06, D08, and D11 as doubles and D05/D07 as open frames. Use linked wooden singles at D02, D03, D09, D10, D12, and D13. The 0.95 m frame requires clearance for the 1.00 m placeholder controller diameter. The owner approved testing a 0.40 m controller radius and 0.05 m skin width with height and meshes retained. |
| Dark fine lines at kit module junctions | Compare rendered seams with measured channels and collider coverage. Treat verified surface joints locally and retain the prepared wall and ceiling assets. |
| 72 fixtures and diffuse grey lighting | The owner supplied an approximately 81-fixture intent and 4000–4500 K specification. No position-by-position lighting sheet was found locally. Tune actual fixture output, ambient fill, and directional shadows, and add fixtures to sparse areas only. |
| Architectural services and wayfinding | The original pack has an exit-sign model. No dedicated ventilation, stair, or elevator model was found. Use compact kit-based ventilation and retain the existing wayfinding reserve. |
| Elevator and stairs lacked distinct finishes | Apply metals and high-contrast elevator controls with a legible 13. Refine stair finish and nosing without changing flight geometry, safety, or clearance. |

## Phase 6.12 as built

### Structure, floor zones, and doors

- The linked lobby piers are now in two rows at X = −5.50 and 6.80, Z = −20.95 and −13.20. Wall-integrated piers are at (−2.15, 3.35) by the nurse station and (10.15, 8.75) at the clinical concourse. All six reach Y = 3.2. The four added piers were tested with each character and the existing collision camera.
- White tile covers the lobby, reception, waiting, circulation, Emergency, Treatment, Consultation, Examination, and elevator lobby. Green tile covers Patient Rooms 1 and 2, the Patient Lounge, Nurse Station, Staff, and Storage. The Patient Room 1 access spur is white. The cabin and stair surfaces have dedicated finishes. The plan shows this approved allocation.
- Both floor finishes use samples from the original Hospital Pack floor atlas. The green finish retains the atlas color and has a subtle repeating grout detail matched to the approximately 0.45 m scale of the white tile. Twenty render sectors use consistent world-scale UVs, meet at Y = 0, and share the original slab collider. The measured surface areas are 1,311.80 m² white and 470.35 m² green, with 17.85 m² reserved for the dedicated cabin finish.

| Assembly | Final bays |
|---|---|
| Linked single wooden door, 0.95 m clear frame | D02 Patient Room 1, D03 Patient Room 2, D09 Consultation, D10 Examination, D12 Staff, D13 Storage |
| Linked hospital double door | D01 Main Entrance, D04 Patient Lounge, D06 Treatment, D08 Stairwell, D11 Emergency |
| Open double frame | D05 Nurse Station, D07 Elevator Lobby |
| Separate elevator cabin entrance | Parked metal sliding leaves and existing open cabin frame |

The six former double assemblies were retained under an inactive archive. The active wooden doors retain the bay IDs and original centers. Linked wall returns close the unused portions of the 3 m assembly bays around the 2 m wooden assemblies. The current placeholder controllers use radius 0.40 m, skin width 0.05 m, and height 2.00 m. Previous values were 0.50 m, 0.08 m, and 2.00 m. Visible capsule meshes and the movement and interaction scripts are unchanged.

### Finish joints, lighting, and ventilation

- Wall endpoints and colliders meet. The fine dashed marks around modular bays persisted in a shadow-off comparison and with slightly widened render endpoints. Local, non-colliding finish covers were fitted at the wooden and glazing bay joints, with bands aligned to the green strip and trim. Fine lines at other kit junctions and ceiling grid joints remain a visual review item. The original wall and roof geometry was retained.
- The normal hospital now has 81 fluorescent fixtures. Nine fill sparse portions of lobby overflow, the western connection, patient rooms, Emergency, Treatment, Storage, the cabin, and stairs. Forty-five existing or new fixtures were snapped to adjacent ceiling grid positions where room and grille clearances allowed it. Output and inner cone spread were increased from Phase 6.11. The final light color uses a nominal 4500 K setting with a white-point correction toward neutral. Downlights are realtime and unshadowed, the sun remains the only realtime shadow caster, and the sampled floor grid showed at most four fixture cones at a point.
- Mixed and baked lighting were considered for the static shell. This pass retains realtime lighting so it can be reviewed without a bake dependency and leaves selected-fixture control available. A future static-fill bake would need lightmap UVs and target-device checks. No lightmaps were baked.
- Fourteen ceiling grilles use one shared mesh and individual placements. Positions, grouped by area, are listed below. The south entrance uses the existing Hospital Pack exit-sign housing with readable EXIT text. Department wayfinding remains reserved at the central junction.

| Area | Grille centers (X, Z) in metres |
|---|---|
| Lobby and junction | (1, −17.57), (1, 2.15) |
| Patient Rooms 1 and 2, lounge, nurse station | (−13.73, 18.54), (−15, 8.07), (−15, 0.18), (−7, 2.15) |
| Treatment, Consultation, Examination, Emergency | (−2.99, 18.54), (15, 4.13), (15, −3.76), (−15, −11.65) |
| Staff, Storage, elevator lobby | (11, −17.57), (17, −21.51), (10.23, 16.03) |
| Stairwell | (15.88, 18.54), at Y = 5.9 |

### Elevator and stairs

The elevator now has metal wall liners and handrails. The cabin panel and buttons were reoriented toward the cabin, with an amber **13** label sized separately for legibility. The cabin footprint, doorway clearance, local ceiling, and collision camera configuration were retained. The controls and doors remain visual. The staircase uses a dedicated landing and tread finish with contrasting nosings. Shadow-only backing closes the raised roof and its south and east headwall joints against directional light without adding collision or changing the stair silhouette.

### Regression and performance results

- Live selection-button callbacks spawned Abid, Areeba, and Haider with the expected controller dimensions and bound camera target. Virtual E opened all 11 interactive bays from each side using the existing interaction code and controlled aim positions. Direct controller tests passed every bay in each direction for all three characters, including cabin entry and exit, stair ascent and descent, the blocked upper landing, and the supported apron boundaries.
- An open-door reachability scan at 0.10 m spacing reached all public department zones and circulation routes, including the actual stair-flight approach, cabin, and apron. The descriptive stairwell center lies between flights. The closed service chase remained unreachable. Floor transitions use the original collision surface with no raised thresholds.
- The final static scan counted 491 active architecture box colliders with no unexpected penetration over 1 mm. The six existing designed rail joins were retained. The script scan found zero missing scripts or unresolved assigned component references.
- Camera probes near the four added piers, the wooden doorway, elevator, and stairs found no geometry intersection in the sampled poses. The elevator center retained approximately 1.8 m horizontal follow offset at 15° pitch. Near its rear wall it falls below 1 m. The tests were automated virtual input, direct controller tests, and controlled camera probes. No manual gameplay playthrough was performed.
- The Console retained two test-session diagnostics. Direct entry into Hospital_V2 without a prior selection produced the existing PlayerSpawner warning. The virtual-input experiment produced an Input System settings assertion on exit from Play Mode. The normal selection-button path subsequently passed for all three characters. Scene visibility was restored before saving.
- Six warmed Editor camera render-and-readback samples per location at 800 × 450 gave median times of **28.6 → 27.5 ms** in the lobby, **35.6 → 32.4 ms** at the junction, and **35.6 → 42.7 ms** in the cabin. This includes readback and Editor overhead. The cabin regression warrants standalone profiling before deciding what to bake. Target-laptop performance is unmeasured.

### Phase 6.12 capture index

- [Labelled architecture](Captures/Hospital_V2_612/01_Annotated_Architecture.svg) · [Live orthographic Top](Captures/Hospital_V2_612/01_Actual_Top.png) · [Floor distribution](Captures/Hospital_V2_612/02_Floor_Material_Plan.svg)
- [Lobby piers](Captures/Hospital_V2_612/03_Lobby_Piers.png) · [Central junction](Captures/Hospital_V2_612/04_Central_Junction.png) · [White tile](Captures/Hospital_V2_612/05_White_Tile.png) · [Green tile](Captures/Hospital_V2_612/06_Green_Tile.png)
- [Wooden door closed](Captures/Hospital_V2_612/07_Wood_Door_Closed.png) · [Wooden door open](Captures/Hospital_V2_612/08_Wood_Door_Open.png) · [Hospital double door](Captures/Hospital_V2_612/09_Double_Door.png)
- [Patient wing](Captures/Hospital_V2_612/10_Patient_Wing.png) · [Clinical wing](Captures/Hospital_V2_612/11_Clinical_Wing.png) · [Patient room](Captures/Hospital_V2_612/12_Patient_Room.png) · [Treatment](Captures/Hospital_V2_612/13_Treatment_Room.png) · [Fixtures and grille](Captures/Hospital_V2_612/14_Fixtures_And_Grille.png)
- [Elevator lobby](Captures/Hospital_V2_612/15_Elevator_Lobby.png) · [Cabin](Captures/Hospital_V2_612/16_Elevator_Cabin.png) · [Floor 13 panel](Captures/Hospital_V2_612/16b_Floor_13_Panel.png) · [Stairwell](Captures/Hospital_V2_612/17_Stairwell.png)
- [Third-person lobby](Captures/Hospital_V2_612/18a_Third_Person_Lobby.png) · [Third-person patient wing](Captures/Hospital_V2_612/18b_Third_Person_Patient_Wing.png)

## Phase 6.13 final architectural polish

- Inspected all six piers. The first two freestanding piers used a doorway atlas on box-shaped trim, which sampled unrelated atlas regions. The four freestanding piers now share a smooth metal head and graphite base with consistent alignment. The two wall-integrated piers retain the wall band's profile. Pier positions and collider dimensions are unchanged.
- At the sampled door joint, wall and doorway bounds met exactly. A render comparison with the buried end faces removed changed the repeating black marks, confirming those faces contributed to the artifact. The new render-only mesh variants remove buried end caps at 230 verified straight joints and extend the adjacent surface edges slightly. Earlier finish covers remain inactive. The architectural mesh originals and collider geometry were retained. Some fine finish lines remain visible at close range.
- All five hospital double doors have matte meeting and header seals attached to their existing pivots. The original leaf collider gap was 23.3 mm and the seals reduce the visible meeting gap to about 9 mm. Closed alignment and 90° opening were verified on all five. The existing hinges, doors, and interaction logic remain in use.
- All 81 fixtures and 14 grilles retain their locations. The scene uses a more neutral fill and wider inner spotlight cones. The directional light still casts shadows. Fixtures, grilles, and selected enclosed cabin finishes were excluded from the directional caster pass. The nine cabin wall renderers share one combined renderer, while their linked instances and colliders are retained. The east handrail stops 0.30 m clear of the control panel. The 01, 02, and yellow 13 labels remain visible.
- The Hospital V2 camera uses short, collision-tested alternative angles when a normal rear view is blocked and reframes toward the character at close range. The capsule obscured the previous view when the camera collapsed toward its pivot. At the same cabin-rear pose and 15° pitch, horizontal offset improved from about 0.83 m to 1.33 m. All 24 final sampled poses kept the sampled body point on screen without a geometry-sphere intersection, including near the pier, doorway, and stair landing. Other scenes retain their existing camera mode. A hands-on test should check side-view transitions and camera-relative steering.

### Regression and performance

The three Character Selection callbacks each spawned the matching placeholder with its existing 0.40 m radius and bound the camera. Automated virtual E input opened all 11 operable doors from both sides through the existing interaction path. Direct controller tests passed all 13 circulation bays in both directions for each character, including elevator entry and exit, stair ascent and descent, the upper barrier, and the apron boundaries. The reachability scan found routes to all intended public departments, the actual stair approach, and the apron. The service chase and the descriptive point between stair flights were outside the walking network.

The final scene scan found 491 active architecture box colliders with no unexpected penetration above 1 mm. The six designed rail joins remain. Unity reported zero missing scripts, unresolved assigned references, or Console errors and warnings in the final check. The prior direct-entry warning is expected when the Editor starts Hospital V2 without a character selection. The prior Input System assertion came from the virtual-input harness replacing its settings object. This pass reused the temporary settings object and restored its flags, and the assertion did not recur. The Editor returned to Edit Mode with normal roof and lighting visibility and a clean saved scene.

Seven warmed 800 × 450 Editor camera render-and-readback samples per view were taken before and after the pass. Medians in milliseconds:

| View | Before | After | After, local spotlights off | After, sun shadows off |
|---|---:|---:|---:|---:|
| Lobby | 42.3 | 31.7 | 30.9 | 28.4 |
| Junction | 34.2 | 30.9 | 29.0 | 26.8 |
| Cabin | 39.7 | 33.7 | 30.1 | 28.5 |

These samples include Editor and readback overhead. The available Editor-wide draw-call counter did not track the individual capture cameras, so it was excluded. The cabin view used two fewer frustum-candidate materials and a single shared liner renderer. Shadow and local-light toggles were diagnostic and were restored. Global static batching and baked lighting were left for standalone profiling. Target-laptop performance remains unmeasured.

### Review captures

- [Lobby piers](Captures/Hospital_V2_613/01_Lobby_Piers.png) · [Wall junctions](Captures/Hospital_V2_613/02_Wall_Junctions.png) · [Closed double door](Captures/Hospital_V2_613/03_Closed_Double_Door.png)
- [Lobby lighting](Captures/Hospital_V2_613/04_Lobby_Lighting.png) · [Patient-wing lighting](Captures/Hospital_V2_613/05_Patient_Wing_Lighting.png) · [Elevator lobby](Captures/Hospital_V2_613/06_Elevator_Lobby.png) · [Elevator cabin](Captures/Hospital_V2_613/07_Elevator_Cabin.png) · [Control panel](Captures/Hospital_V2_613/07b_Control_Panel.png)
- [Third-person single doorway](Captures/Hospital_V2_613/08_Third_Person_Single_Door.png) · [Third-person elevator](Captures/Hospital_V2_613/09_Third_Person_Elevator.png) · [Third-person wall corner](Captures/Hospital_V2_613/10_Third_Person_Corner.png) · [Third-person stair traversal](Captures/Hospital_V2_613/11_Third_Person_Stairs.png)

### Manual playthrough checklist

1. Start from Main Menu and enter the hospital once with each character. Confirm correct spawning and camera binding.
2. Walk and sprint through both wings. Use E from each side of a wooden door and a hospital double. Check the view when approaching or turning away from the leaf.
3. Sweep the mouse near a lobby pillar, a wall corner, a doorway, the cabin rear, and both stair landings. Check character visibility and steering as the camera changes angle.
4. Walk the apron edges and climb and descend both flights. Push against the terminal barrier and check that the return route remains clear.
5. In a standalone build on the target laptop, compare the lobby, junction, and cabin using the same resolution and quality level. Record frame timing and any lighting or seam artifacts.

## Phase 6.15 architectural compliance audit

The review used the recovered D3 coordinates, the approved dimensioned plan, the Phase 6.12 door and floor revisions, Git history, and the live Hospital V2 scene. A separate complete original D2–D8 drawing or door schedule was not found in the workspace or available Git history. The table distinguishes documented approvals from details that could only be checked against the later reviewed implementation. The older inactive blockout has its own geometry and eight placeholder door pivots. Those are reference geometry from a different layout, and its pivots cannot be counted as the current D-series schedule.

The [labelled top view](Captures/Hospital_V2_615/02_Labelled_Architecture.svg) overlays the measured live positions on the [2,800 × 2,800 Unity capture](Captures/Hospital_V2_615/01_Orthographic_Top.png). The hospital slab is 40 × 45 m, with X [−20, 20], Z [−22.5, 22.5], and top Y = 0. The separate south apron extends to Z = −26 under its earlier approval.

| Area | Approved or recovered basis | Live comparison |
|---|---|---|
| South entrance and apron | D01 at (0, −22.4), later approved apron | D01 is centered on the south wall. The 6 × 3.5 m apron and protective boundaries are retained. |
| Main lobby | D3 center (1.25, −16.75), later approved 13.5 × 11.5 m core | Matching open lobby between the south façade and main spine. The overflow connects to the west. |
| Reception and waiting | Later approved west reception 4 × 6 m and east waiting 3.25 × 8 m | Both are visibly open-use zones with matching reserve anchors, pending furniture and signage. |
| Central junction and spine | Later approved 7 × 8 m junction and 7 m nominal spine | Matching open circulation with no new enclosures. The spine opens into the clinical concourse. |
| Patient Room 1 | D3 center (−13.5, 17.75), 13 × 9.5 m nominal | Matching enclosure, 12.7 × 9.2 m clear between faces. D02 opens to the independent spur. |
| Patient Room 2 | D3 center (−13.5, 8.75), 13 × 8.5 m nominal, with approved access notch | Matching L-shape with 12.7 m lower width, 9.3 m upper width, and 8.3 m overall clear length. D03 opens to the patient approach. |
| Patient lounge | D3 center (−15.25, 0.75), 9.5 × 7.5 m nominal | Matching enclosure, 9.2 × 7.3 m clear, served by D04 off the west cross-corridor. |
| Nurse station | D3 center (−5.75, 0), 6.5 × 6 m nominal | Matching enclosure, 6.3 × 5.8 m clear. Green floor, W07 observation glazing, and D05 open frame face the public spine. The service chase stays closed. |
| Treatment | D3 center (0.5, 17.75), 15 × 9.5 m nominal | Matching enclosure, 14.8 × 9.2 m clear, with D06 off the north gallery and W03/W04 on the façade. |
| Consultation | D3 center (15.25, 5), 9.5 × 8 m nominal | Matching 9.2 × 7.8 m clear enclosure with D09 and W05. |
| Examination | D3 center (15.25, −3), 9.5 × 8 m nominal | Matching 9.2 × 7.8 m clear enclosure with D10 and W06. |
| Emergency | D3 center (−13.5, −12), later approved 13 × 10 m nominal | Matching 12.7 × 9.8 m clear enclosure with D11 off the west cross-corridor. |
| Staff and storage | Later approved 7.5 × 11.5 m staff and 4.5 × 11.5 m storage | Matching adjoining southeast rooms, clear widths 7.3 m and 4.2 m, clear depth 11.2 m, served by D12/D13. |
| Elevator lobby and cabin | D3 lobby (10.75, 17.75), 5.5 × 9.5 m nominal, later approved cabin | Live lobby partition matches the reserve. The separately added cabin remains approximately 4.20 × 4.25 m clear with parked sliding leaves. |
| Stairwell | D3 center (16.75, 17.75), 6.5 × 9.5 m nominal, later approved switchback | Matching 6.2 × 9.2 m clear enclosure, 2.55 m flights, Y = 1.6/3.2 m landings, and blocked upper access. Phase 6.15 alters the collision surface only. |
| Corridors | Later approved north, west and south cross links, clinical concourse, and patient access spur | The enclosed cross-sections retain 3.8 m clear at the north gallery and both cross-corridors. The access spur retains about 3.3 m at its checked section. Open-route edges are nominal where no partition was planned. |
| Pillars and finishes | Later approved six pier locations and two-color floor allocation | Six piers retained. White public and clinical floor zones and green patient, nurse, staff, and storage zones match the approved distribution. Cabin and stair finishes remain separate. |
| Roof, lights, ventilation | 3.2 m standard ceiling and later approved local 5.9 m stair roof, 81 fixtures and 14 grilles | Heights, fixtures, and grilles retained. The original per-fixture D2–D8 placement sheet is unavailable. This comparison is against the reviewed 6.12–6.13 arrangement. |
| Windows | Later approved W01–W07 schedule | All seven installed. W01–W06 retain the documented 11.5 mm exterior-face alignment offset. W07 remains internal nurse-station glazing at (−2.5, −1.75). |

No new room boundary, bay location, door type, window location, ceiling height, or floor zone was changed in Phase 6.15. The reception and waiting areas remain unbuilt as furnished spaces by design. Early designs that conflict with the later approved notch, door mix, or extents are recorded above rather than inferred as current requirements.

### Reconciled door schedule

The Phase 6.4–6.6 plan numbered **13 circulation bays**, including two explicit open frames. The Phase 6.12 approval superseded the assembly types at six bays while retaining all centers and identifiers. The numbered bays contain **6 wooden singles, 5 hospital doubles, and 2 open frames**. Phase 6.17 makes D01 permanently closed and adds the separate, unnumbered Floor 02 closure. **Ten numbered doors remain operable.** Wooden singles use nominal 2 m assemblies and 0.95 m clear frames. The numbered doubles and open frames use nominal 3 m assemblies and 1.90 m clear frames. The Phase 6.15 collider measurements confirmed all thirteen gross and clear frame widths.

| ID | Center (X, Z) | Connects | Approved type | Installed and functional status |
|---|---|---|---|---|
| D01 | (0, −22.4) | South apron ↔ Lobby | Hospital double | Linked double, permanently closed from both sides. The existing EXIT sign remains. |
| D02 | (−8.7, 13) | Patient spur ↔ Patient Room 1 | Wooden single | Linked single, operable |
| D03 | (−7, 7) | Patient approach ↔ Patient Room 2 | Wooden single | Linked single, operable |
| D04 | (−15.25, −3) | West cross-corridor ↔ Patient Lounge | Hospital double | Linked double, operable |
| D05 | (−2.5, 1.2) | Spine ↔ Nurse Station | Open double frame | Linked open frame, intentionally no leaf |
| D06 | (0.5, 13) | North gallery ↔ Treatment | Hospital double | Linked double, operable |
| D07 | (10.75, 13) | North gallery ↔ Elevator Lobby | Open double frame | Linked open frame, intentionally no leaf |
| D08 | (16.75, 13) | North gallery ↔ Stairwell | Hospital double | Linked double, operable |
| D09 | (10.5, 5) | Clinical concourse ↔ Consultation | Wooden single | Linked single, operable |
| D10 | (10.5, −3) | Clinical concourse ↔ Examination | Wooden single | Linked single, operable |
| D11 | (−13.5, −7) | West cross-corridor ↔ Emergency | Hospital double | Linked double, operable |
| D12 | (11.75, −11) | South clinical cross-corridor ↔ Staff | Wooden single | Linked single, operable |
| D13 | (17.75, −11) | South clinical cross-corridor ↔ Storage | Wooden single | Linked single, operable |
| Unnumbered | (10.75, 17.75) | Elevator Lobby ↔ Cabin | Sliding metal leaves | Parked open. Elevator movement and button logic remain later work. |
| Unnumbered Floor 02 | (15.025, 14.15), landing Y = 3.2 | Upper stair landing ↔ unbuilt Floor 02 | Fitted hospital double | Linked double with solid leaves and a Floor 02 sign. Permanently closed and independent of keys. |

“Operable” records an installed door interaction component. The green room with the window and empty frame matches **D05 and W07 at the Nurse Station**. D05 and D07 are intentional open frames.

### Gameplay refinements and verification

- Door selection previously used a 0.35 m sphere cast from the camera with a 3 m range. A distant shoulder view or the confined-space camera reframing could miss the leaf while the player stood next to it. The door query now uses up to 2.1 m of player-relative reach, a broad facing check, a nearest-appropriate ranking, and direct line of sight. The query excludes the player layer. Other interactables retain camera aiming, and locked doors still use their existing unlock and inventory method.
- Each flight previously presented eight 0.20 m collision risers. The controllers have 0.30 m step offset, 45° slope limit, and 0.05 m skin width. The stair collision now uses two continuous 26.6° solid wedges that meet the original landings at Y = 0, 1.6, and 3.2. The visible treads, landings, handrails, and barriers keep their existing geometry. The tread boxes are retained disabled. Movement combines the horizontal displacement and gravity into one controller move per frame and keeps downhill contact at running speed. Capsule dimensions and gravity remain unchanged.
- The camera previously applied a newly selected collision arm and ceiling height immediately. Hospital V2 now eases arm changes and the recovery of pivot height when leaving a low ceiling. The interpolated arm is collision-tested, so an obstruction can still retract the camera immediately. Door targeting uses the intended aim heading separately from the visual collision framing.
- Native Play Mode regression selected Abid, Areeba, and Haider through the existing buttons. Each spawned once with the correct camera target, remained grounded for five seconds before moving, walked and sprinted on both finishes, entered and exited the cabin, opened D08 with virtual E, and ascended and descended both flights. There were no camera intersections at the sampled frames and no measured sustained loss of stair support. Four static lateral capsule casts confirmed that both sides of each flight were blocked by the rail colliders. Direct Hospital start still spawned zero players.
- Abid also used E at a deliberately off-center double-door approach, opened D02 from the corridor, closed and reopened it from inside Patient Room 1, and rejected an in-range E press through the Treatment partition. The harness checked that no other door changed state in those tests. No player position was assigned and gravity ran normally. The automated test steered with virtual keys and controlled camera heading. Locked-door and document interactions were code-reviewed in this pass. Their dedicated gameplay flows were outside the Hospital V2 run.
- The intended gameplay run recorded zero Console warnings or errors. Any no-selection warning from the separate direct-entry check is expected. The post-test scene serialization matched the saved scene, and Unity returned to Edit Mode with ceiling and lighting visibility restored.

### Review captures and manual checklist

- [Labelled architectural top view](Captures/Hospital_V2_615/02_Labelled_Architecture.svg) · [Raw orthographic capture](Captures/Hospital_V2_615/01_Orthographic_Top.png)
- [Wooden doorway gameplay](Captures/Hospital_V2_615/03_Wooden_Door_Gameplay.png) · [Cabin gameplay](Captures/Hospital_V2_615/04_Cabin_Gameplay.png) · [Intermediate landing](Captures/Hospital_V2_615/05_Stair_Landing_Gameplay.png) · [Upper landing](Captures/Hospital_V2_615/06_Upper_Stair_Gameplay.png)

1. Start from Main Menu, select each character, and let them settle at the hospital spawn. Start Hospital directly in a separate session to confirm the scene waits for a selection.
2. Walk toward a wooden door and a double door from both sides. Press E while looking generally toward the opening, then try E through the adjacent wall. Confirm the intended door responds and other doors stay put.
3. Walk and sprint both stair flights in both directions. Turn on each landing, hug the rail, and check stair-to-floor transitions. Try the upper barrier.
4. Free-look inside the elevator, near a pillar, at ceiling transitions, and on both flights. Confirm the camera returns to its normal distance in open areas and steering remains intuitive as the framing changes.
5. In the relevant existing prototype route, check document inspection and locked-door behaviour with and without the key.

Future visual work should use the intended dedicated-GPU laptop as the quality reference. This pass did not change the rendering pipeline, quality presets, or lighting arrangement.

## Phase 6.17 architectural corrections and visual quality

- The upper barrier was a primitive cube with generic UVs sampling the entire doorway atlas. The fitted **2.85 × 2.70 m** hospital double-door assembly uses the imported doorway and leaf meshes with their original UVs and materials. The original barrier is retained inactive. The new assembly sits on the original Y = 3.2 m landing. The existing flights, ramps, landings, guards, and camera setup remain in service.
- D01 retains its original linked models, frame, and EXIT sign. D01 and Floor 02 have no interaction component and use their solid leaf and frame colliders. Two-sided player-width capsule casts contacted the leaves at both closures.
- The previous white repeat sampled a different part of the atlas than the top UVs of the imported `floor_tile_2` model. The correct atlas region contains photographed wear of its own. A project-specific repeat uses the correct region with neutralized stains, subtle grout, and a restrained normal map. Tile pitch remains approximately 0.45 m, with trilinear mipmaps, 8× anisotropy, and smoothness 0.25. The floor remains at Y = 0 with the existing continuous collider. Green zones retain their material and the approved boundary layout.
- Hospital V2 uses a scene-local neutral tonemapping profile with +0.20 EV, +1.5 contrast, and −2 saturation. The scene camera uses HDR and high SMAA. The existing 81 fixture positions were retained and the lights made more neutral with a 6.5% intensity increase. Existing PC SSAO and directional soft shadows provide contact and depth. Two local box-projected baked cubemaps support the lobby and elevator. Seven window instances use a scene-specific glass material with a lighter tint and controlled highlights. Shared URP assets and quality presets remain available for development and gameplay.
- Added D01 jamb gaskets and a threshold sweep, plus recessed light seals inside the exterior wall joins around D01 and the six exterior glazing bays. The seals, and the Floor 02 landing-side handles, are render geometry without colliders.

### Phase 6.17 verification

- Each existing Character Selection button loaded Hospital V2 and spawned exactly one matching character with a bound camera. Abid, Areeba, and Haider each remained grounded for at least 15 seconds under normal gravity, then walked and sprinted on both floor finishes, traversed the elevator, and climbed and descended both stair flights. Abid opened all ten operable doors with E. Areeba and Haider also opened D08 with E.
- All three pressed E at both permanent doors and deliberately walked against their leaves. D01 held them on the interior side at Z ≈ −21.92. Floor 02 held them on the upper landing at Z ≈ 14.60 and controller Y = 4.25. Neither press toggled an adjacent door. The separate capsule casts covered both approach directions.
- The harness used native virtual keyboard input and controlled camera heading to steer. No test assigned player position or adjusted gravity. Sampled camera positions intersected no solid colliders, and the runs measured no sustained loss of stair support. The intended gameplay flow produced zero gameplay errors or warnings. A direct Hospital run produced zero players and the expected no-selection warning. During a repeat run, an editor mesh inspection logged that the imported `Door_swing` mesh is not CPU-readable. That diagnostic came from inspecting the mesh, and the import setting was preserved.
- Final static checks passed **20 capsule casts** across the two closures, including both sides and five horizontal offsets per door. Unity found zero missing scripts, one spawner, zero placed player controllers, a solid slab, and the inactive original blockout.
- Abid repeated the closure, elevator, camera, and stair route after the final cosmetic adjustments. The smoke test logged zero warnings or errors. Unity returned to Edit Mode with normal architecture and ceiling visibility, and the scene matched the saved version.
- Some fine seams remain visible under glancing light on imported modular edges and at the D01 threshold. The lighting pass reused the existing soft-shadow and SSAO settings. Dedicated-GPU standalone performance and manual free-look remain open.
- For hands-on review, use keyboard and mouse to approach both permanent doors, try E at several angles, and push against the leaves. Exercise single and double interior doors from both sides, then turn and free-look in the elevator and on the stair landings. Check white-to-green transitions and highlights at the shipped quality settings on the dedicated-GPU laptop.

### Phase 6.17 review captures

- White floor comparison · [Side by side](Captures/Hospital_V2_617/21_White_Floor_Comparison.png) · [Original imported model](Captures/Hospital_V2_617/01_Original_Imported_White.png) · [Previous white repeat](Captures/Hospital_V2_617/02_White_Before.png) · [Corrected white repeat](Captures/Hospital_V2_617/03_White_Corrected.png) · [Green-to-white transition](Captures/Hospital_V2_617/14_Green_Transition.png)
- Closures · [Upper barrier before](Captures/Hospital_V2_617/04_Upper_Before.png) · [Floor 02 door after](Captures/Hospital_V2_617/05_Upper_Floor_02.png) · [Closed main entrance from the lobby](Captures/Hospital_V2_617/08_Entrance_Closed.png) · [Apron side](Captures/Hospital_V2_617/20_Entrance_Exterior.png)
- Interior · [Lobby before](Captures/Hospital_V2_617/06_Lobby_Before.png) · [Lobby after](Captures/Hospital_V2_617/07_Lobby_After.png) · [Patient corridor](Captures/Hospital_V2_617/09_Patient_Corridor.png) · [Clinical corridor](Captures/Hospital_V2_617/10_Clinical_Corridor.png) · [Treatment](Captures/Hospital_V2_617/11_Treatment.png) · [Consultation](Captures/Hospital_V2_617/12_Consultation.png) · [Elevator lobby](Captures/Hospital_V2_617/19_Elevator_Lobby.png) · [Elevator cabin and panel](Captures/Hospital_V2_617/13_Elevator.png)
- Gameplay · [Elevator cabin](Captures/Hospital_V2_617/15_Cabin_Gameplay.png) · [Intermediate landing](Captures/Hospital_V2_617/16_Stair_Landing_Gameplay.png) · [Upper landing](Captures/Hospital_V2_617/17_Upper_Gameplay.png)

## Phase 6.18 architectural cleanup and D08 entrance

### Confirmed causes and corrections

- The four freestanding lobby piers used `MAT_Hospital_Graphite` on their lower base trim. The color reproduced with the imported pillar mesh and light settings held fixed. Only `Base_Trim` under West and East Lobby Pier and `Column_Base` under Lobby West and East Inner Pier received the existing green joint material. The two wall-integrated piers already used their native green skirting. Unity reported zero baked lightmaps in the scene.
- D08's doors hinge into the stairwell at ±90°. Its three frame colliders leave a 1.90 m opening. The floor stays flat through the threshold and the first stair flight starts farther inside. All three controllers retain height 2.00 m, radius 0.40 m, skin 0.05 m, step offset 0.30 m, and slope limit 45°. The instrumented baseline showed a constant input yaw while collision reframing turned the visible camera sideways. Movement used that visible forward vector, so keeping W held walked the capsule into the opposite leaf. The previous waypoint-based test steered around the collision with additional keys.
- `ThirdPersonMovement` now uses the orbit camera’s mouse-controlled heading for its horizontal basis. `ThirdPersonCamera` eases the pivot toward an approaching lintel, checks the full camera sphere against it, and waits to raise the pivot if that would obstruct the current arm. It also retains a usable close orbit, follows the orbit arc through a turn, and begins retracting when the player is about to bring the arm into an obstruction. Final collision clearance still comes from the current pose. Hospital V2’s near clip plane is 0.12 m to fit inside its 0.25 m collision probe. The D08 leaves, pivot, collision layers, opening direction, and opening dimensions remain as approved.
- The apparent upper-landing hover was a presentation offset. At the Y = 3.20 m landing the controller was grounded at Y = 4.25 m, and the visible capsule ended at Y = 3.25 m. The middle landing had the same 0.05 m gap. All three placeholder prefabs now share a copy of the same capsule mesh with its vertices 0.05 m lower. The existing upper landing downlight adds a soft contact shadow. Collider dimensions, player root and camera target transforms, stair meshes, and the collision ramps retain their existing settings.
- Directional-light comparisons isolated the diagonal spill near Consultation and the D08 gallery corner. Hospital V2’s directional light now uses local depth bias 0.016 and normal bias 0.055. The thin vertical marks behaved separately. A triangle probe at seven modular interfaces found solid render coverage in all 12,096 sampled rays and no near-coplanar front faces in that sampling grid. A single render-only mesh finishes 19 confirmed bay and trim joints and the seven glazing perimeters. The original wall and trim geometry, collisions, footprint, and aperture sizes are preserved. Small profile transitions remain visible at close range.

### Files and scene objects

- `Hospital_V2.unity` records the material assignments on `West_Lobby_Pier/Base_Trim`, `East_Lobby_Pier/Base_Trim`, `Lobby_West_Inner_Pier/Column_Base`, and `Lobby_East_Inner_Pier/Column_Base`. Scene changes also cover `Local_Bay_Seals`, both D01 jamb gaskets, `Main Camera`, `Directional Light`, and the upper stair `Fluorescent_03/Downlight`.
- `ThirdPersonMovement.cs` and `ThirdPersonCamera.cs` handle steering and collision framing. `AbidPlaceholder.prefab`, `AreebaPlaceholder.prefab`, and `HaiderPlaceholder.prefab` reference the new `PlaceholderCapsulePresentation.asset`. `Hospital_V2_Local_Bay_Seals.asset` contains the render-only joint profiles and glazing gaskets.

### Regression and review evidence

The automated run started from the existing Character Selection buttons and drove the game with Unity Input System keyboard and mouse events. The player’s position and gravity were never overridden. Each D08 trial logged the actual W, Shift, and E state alongside player coordinates, displacement, controller collision flags, input yaw, view yaw, and camera arm length. The harness steered between trial starts. During each crossing W stayed down, with Shift or a scripted mouse movement where the case called for it. [D08 baseline telemetry](Captures/Hospital_V2_618/Before_D08.csv) · [Legacy stall reproduction](Captures/Hospital_V2_618/Legacy_Reproduction_D08.csv) · [Final crossing telemetry](Captures/Hospital_V2_618/After_D08.csv) · [Continuous-W comparison](Captures/Hospital_V2_618/D08_Continuous_W_Comparison.svg)

- Direct entry started with zero players. All three Character Selection runs spawned one correct prefab, bound the camera, and held normal grounding for 15 seconds. Each walked and sprinted on both floor finishes, entered and exited the cabin, and ascended and descended the stairs. Abid operated all ten doors with E. Each character tested E and pushed against both permanent closures. Twenty static capsule casts verified the closures from both sides.
- All 27 D08 crossings passed. Cases included straight and off-centre walking and sprinting, opening and immediately pressing forward from both sides, changing mouse angle at the threshold, and repeated entry and exit within the same Play Mode session. The existing leaves can make brief side contact while they swing. No sampled camera position intersected a solid collider. The intended gameplay flow logged zero errors or warnings.
- The legacy off-centre run stopped short of the far side after 2.31 s with W held and up to 105° between aim and rendered view. The corrected off-centre runs cleared in 0.66–0.68 s with up to 0.27° between aim and view. Reopening on the stair side and holding W cleared in 0.86–0.88 s. The lowest sampled boom length across all 27 cases was 1.24 m. Its largest frame-to-frame length change was 0.42 m during an exit with mouse rotation. The live Console retained only the expected no-selection warning from the direct-entry case.
- The controller was grounded at all sampled positions on both flights and at all landings. At the level landings, visible mesh minima matched the measured support at Y = 0.00, 1.60, and 3.20 m. On the sloped flights, the lowest mesh point was about 4.7 cm above the ray to the ramp directly beneath the capsule centre. The controller makes contact up-slope of that ray. [Landing measurements](Captures/Hospital_V2_618/After_Landings.csv)
- Manual acceptance should repeat the off-centre approach from the gallery, hold W as E opens D08, sprint through the same opening, then turn and reopen it from inside the stairs. Rotate the physical mouse while crossing in both directions. Check settled framing and visible grounding on the upper landing and in the elevator. Camera clearance depends on the angle and nearby geometry.
- The saved Hospital V2 scene was clean in Edit Mode after regression. Normal architecture and ceiling visibility were restored. The original blockout remained inactive. Unity found one spawner, zero placed playable characters, and zero missing scripts.

### Phase 6.18 screenshots

- [All four lobby pier bases before and after](Captures/Hospital_V2_618/Lobby_Pillar_Base_Comparison.png) · [Integrated junction pier](Captures/Hospital_V2_618/06_Central_Junction_After.png) · [Integrated clinical pier](Captures/Hospital_V2_618/13_Integrated_Clinical_Pier_After.png)
- [Entrance seams before](Captures/Hospital_V2_618/03_Entrance_Joints_Before.png) · [Entrance seams after](Captures/Hospital_V2_618/03_Entrance_Joints_After.png) · [Consultation window before](Captures/Hospital_V2_618/05_Consultation_Window_Before.png) · [Consultation window after](Captures/Hospital_V2_618/05_Consultation_Window_After.png) · [Treatment window](Captures/Hospital_V2_618/04_Treatment_Window_After.png) · [D08 gallery finish](Captures/Hospital_V2_618/10_Stair_Entrance_After.png)
- [D08 crossing during gameplay](Captures/Hospital_V2_618/After_D08_Crossing.png) · [Intermediate landing](Captures/Hospital_V2_618/16_Stair_Landing_Gameplay.png) · [Grounded at Floor 02](Captures/Hospital_V2_618/17_Upper_Gameplay.png) · [Elevator gameplay](Captures/Hospital_V2_618/15_Cabin_Gameplay.png)

## Pre-construction live measurements

Measured through Unity MCP in `Hospital_V2`. The inventory includes the inactive `Hospital_Structure` root and all 168 descendants, including 140 mesh objects and 138 colliders. Bounds use transformed mesh bounds and authored collider geometry, which can be measured while the parent is inactive. Reported extents are axis-aligned, in metres. For shaped meshes, they describe the envelope.

- `Hospital_Structure` has an identity transform. Its combined mesh extents are X [−30.125, 30.125], Y [−0.05, 6.55], Z [−23.125, 59.125]. Geometry extends beyond both approved X edges and both approved Z edges.
- `Hospital_Floor` is a separate active root at (0, −0.1, 0), with zero rotation and scale (80, 0.2, 100). Its mesh and enabled, solid BoxCollider share bounds X [−40, 40], Y [−0.2, 0], Z [−50, 50]. The 80 × 100 m footprint exceeds the approved dimensions by 40 m in width and 55 m in length. The top matches the approved floor datum.
- Typical blockout room floor tops are Y = 0.05. Typical walls rise to Y = 3.5 and ceiling undersides are Y = 3.45. Stairwell ceiling underside is Y = 6.45, with an upper landing at Y = 3.2. The approved stairwell exception and headroom details are still open.

## Approved centers versus recovered blockout centers

Centers are (X, Z). The blockout uses the named floor slab centers. The treatment and main lobby comparisons use Treatment Room 01 and Entrance Lobby as the closest named counterparts. Those mappings still need confirmation.

| Area | Approved center | Blockout center | Approved minus blockout |
|---|---|---|---|
| Patient Room 1 | (−13.5, 17.75) | (−13, 39) | (−0.5, −21.25) |
| Treatment Room | (0.5, 17.75) | (9.5, 39) | (−9, −21.25) |
| Elevator Lobby | (10.75, 17.75) | (0, 53) | (+10.75, −35.25) |
| Main Lobby | (1.25, −16.75) | (0, −15) | (+1.25, −1.75) |

The four centers do not share a translation. Even the patient and treatment centers that share a Z adjustment require different X adjustments. Use the approved anchors directly and retain the blockout as a reference for room relationships.

## Recovered footprints and connections

X and Z intervals are floor extents unless noted. Width × depth is derived from those intervals. These are historical blockout measurements. The recovered D3 dimensions are listed separately above.

| Blockout area | X | Z | Size | Center or relationship |
|---|---|---|---|---|
| Entrance lobby | −9 to 9 | −23 to −7 | 18 × 16 | (0, −15), entrance opening at Z = −23 across X −2 to 2 |
| Reception and waiting | Within entrance lobby | Within entrance lobby | Furniture only | Reception desk at (−4.8, −10), waiting bench row at X = 4.5 |
| Main corridor | −3.5 to 3.5 | 0 to 47 | 7 × 47 | (0, 23.5), wall segments at Z 0–4, 8–27 and 34.5–47 |
| Central junction | Rear wall X −12.5 to 7 | Rear wall Z = 47 | No separate floor | Rear wall opening X −3.5 to 3.5 leads toward elevator lobby |
| Patient wing | −28.5 to −3.5 | 27 to 34.5 | 25 × 7.5 | (−16, 30.75), branches west from main corridor |
| Patient Room 1 | −18 to −8 | 34.5 to 43.5 | 10 × 9 | (−13, 39), opening centered at (−13, 34.5) |
| Patient Room 2 | −29 to −19 | 34.5 to 43.5 | 10 × 9 | (−24, 39), opening centered at (−24, 34.5) |
| Clinical wing | 3.5 to 28.5 | 27 to 34.5 | 25 × 7.5 | (16, 30.75), branches east from main corridor |
| Treatment Room 01 | 6.5 to 12.5 | 34.5 to 43.5 | 6 × 9 | (9.5, 39), opening centered at (9.5, 34.5) |
| Treatment Room 02 | 19.5 to 25.5 | 34.5 to 43.5 | 6 × 9 | (22.5, 39), opening centered at (22.5, 34.5) |
| Nurse station | Desk bounds −10.2 to −5.8 | Desk bounds 28.4 to 31.4 | Furniture only | Inside patient wing near its main-corridor connection |
| Pharmacy | 14 to 26 | 17 to 27 | 12 × 10 | (20, 22), door at (20, 27) off the clinical wing |
| Admin and records | −26 to −14 | 17 to 27 | 12 × 10 | (−20, 22), door at (−20, 27) off the patient wing |
| Elevator lobby | −7 to 7 | 47 to 59 | 14 × 12 | (0, 53), two 3 m bank openings centered at X ±3 on north wall |
| Stairwell | 7 to 15 | 47 to 59 | 8 × 12 | (11, 53), front opening X 10 to 12, two flights and intermediate landing |
| Cafeteria | −30 to −14 | −1 to 13 | 16 × 14 | (−22, 6), side corridor X −14 to −3.5 and Z 4 to 8 |
| Emergency | 14 to 30 | −1 to 13 | 16 × 14 | (22, 6), side corridor X 3.5 to 14 and Z 4 to 8 |

The data does not establish approved footprints or anchors for the other spaces, including a separately identified main lobby, staff area, storage, and central junction. The blockout contains no dedicated staff or storage floor. It also leaves 7 m between the entrance lobby floor and the main corridor floor, bridged only by the separate oversized base floor. The elevator lobby and stairwell touch at X = 7. The lower shared-boundary wall is the elevator lobby's right wall.

### Intersections and clearances

- The blockout contains 247 positive-volume mesh-bounds intersections using more than 1 mm overlap on each axis. This includes intended contacts between connected furniture and wall corners, and between wall ends and thin floor or ceiling slabs. It is a screening count and does not represent 247 defects.
- Several wall junctions interpenetrate by roughly 0.125–0.25 m along a joining axis. Examples include the main corridor and cafeteria/emergency branch walls, the patient and clinical wing walls at admin/pharmacy, and the rear junction and elevator lobby. Verify seam ownership before placing adjacent modules.
- The oversized active base floor overlaps the lower 0.05 m of the inactive room floor slabs where they share a footprint. A room slab would stand 0.05 m proud of the base. The two test tiles rise to Y = 0.1. Establish a single finished surface at Y = 0 during floor planning.
- Cafeteria and emergency have 4 m wall gaps and centered 1.8 m placeholder door leaves. Each side leaves about 1.1 m unfilled. The entrance's two leaves also leave small gaps across a 4 m opening. Match assembly width to the intended opening before placing doors. A nominal 3 m double module has a 1.90 m clear collider opening.
- Stair 16 and the upper landing share approximately 0.30 m in Z at the same finished height. The upper-floor door placeholder is only 0.10 m high in the measured geometry. Shaft, landing, doorway, ceiling opening, and usable headroom require approved dimensions and a clearance check.

## Verified architectural prefab specifications

Assets were read directly through Unity's AssetDatabase over MCP. Dimensions are prefab-root-space mesh envelopes in X × Y × Z with the stored root translation removed. All ten roots have identity rotation and unit scale. Prefab root pivots are the root-space origins below. Actual open-door traversal and interactions still require gameplay testing.

| Prefab | Envelope (m) | Pivot and intended placement | Collision or interaction |
|---|---|---|---|
| `PF_Wall_2m` | 2 × 3.2 × 0.20 | Bottom center, runs along X. Standard wall bay. | One BoxCollider |
| `PF_Window_2m` | 2 × 3.2 × 0.177 | Bottom center, runs along X. Full-height window wall bay. | One BoxCollider |
| `PF_Corner_90deg` | 1.9885 × 3.2 × 1.9885 | At floor level, centered on X leg. Mesh X −0.9885 to 1 and Z −1.90 to 0.0885. Use for a 90° wall return. | Two leg colliders, X leg 2.00 × 3.2 × 0.177 and Z leg 0.177 × 3.2 × 1.90 |
| `PF_Pillar_05m` | 0.50 × 3.2 × 0.50 | Bottom center. Square structural pillar. | One BoxCollider |
| `PF_Doorway_Single_2m` | 2 × 3.2 × 0.20 | Bottom center, runs along X. Single opening. | Two jambs and lintel. Clear collider opening 0.95 × 2.5216 |
| `PF_Doorway_Double_3m` | 3 × 3.2 × 0.20 | Bottom center, runs along X. Double opening. | Two jambs and lintel. Clear collider opening 1.90 × 2.5216 |
| `PF_Door_Single_Wood_2m` | 2 × 3.2 × 0.20 | Same frame pivot, nested hinge at (0.465, 0.01, 0). Wood door for single opening. | Three frame colliders and one leaf collider. Leaf mesh about 0.93 × 2.49 × 0.057. `DoorInteractable` on hinge |
| `PF_Door_Double_Clinical_3m` | 3 × 3.2 × 0.20 | Same frame pivot, nested hinges at (±0.94, 0.01, 0). Clinical double door. | Three frame colliders and two leaf colliders. Each leaf about 0.93 × 2.49 × 0.057. Root `DoubleDoorInteractable` |
| `PF_Ceiling_2x2m` | 2 × 0.10 × 2 | Floor-level root centered below tile. Mesh Y = 3.20–3.30. | One BoxCollider |
| `PF_CeilingLight_06m` | 0.60 × 0.061 × 0.60 | Floor-level root under fixture center. Mesh Y = 3.139–3.20. Fluorescent fixture geometry. | No collider or Unity Light component |

The four doorway or door roots carry stored X translations of +4 m for the single variants and +6.5 m for the double variants. Set intended instance positions explicitly during placement. Each complete door assembly already includes its frame. Allow for the corner's asymmetric pivot and use a shared placement datum when pairing ceilings and fixtures.

## Editor scene status

The scene was clean before the earlier connection-test creation, became dirty after creation, and remained dirty after the test object was deleted. During this inspection Unity MCP still reported the seven original roots, and the current Undo group name was `Create GameObject 'MCP_Connection_Test'`. Git showed no disk diff for `Hospital_V2.unity` against HEAD. The test edit history is consistent with the dirty flag. These checks do not establish complete equivalence between live scene state and the saved scene. No save, reload, undo, or discard was performed.

## Approach for subsequent phases

1. Preserve the inactive source hierarchy and its references. Confirm the missing approved room extents, department anchors, corridor widths and junction footprint, wall boundary convention, openings, and elevator and staircase dimensions from the original design or team review.
2. Use the recovered D3 centers and extents to plan interior construction after review. Use the older blockout connections to cross-check circulation. Resolve which side of each grid line owns partition thickness and where the lobby joins the corridor before laying interior walls.
3. Follow the Phase 6 sequence using existing modules. Assign doorways according to their clear openings, stop standard ceiling modules at stairwell and elevator openings, and place fixtures from the same floor datum. Validate seams, collision, doorway swings, headroom, camera clearances, and the main route before moving to furnishing.

## Live hierarchy measurement inventory

Paths are relative to `Hospital_Structure` except the root row. The active column shows each object's local active flag. Every descendant is effectively inactive under the root. Position and Euler rotation columns show world and local values. Scale is local. Mesh and collider bounds are world minimum and maximum in XYZ order. The floor and prefab measurements are given above.

```text
Path | Active self | World position | Local position | World Euler | Local Euler | Local scale | Mesh min~max | Colliders
Hospital_Structure | off | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Entrance_Lobby | on | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Entrance_Lobby/EntranceWall_Left | on | -5.5,1.75,-23 | -5.5,1.75,-23 | 0,0,0 | 0,0,0 | 7,3.5,0.25 | -9,0,-23.125~-2,3.5,-22.875 | BoxCollider = mesh
Entrance_Lobby/EntranceWall_Right | on | 5.5,1.75,-23 | 5.5,1.75,-23 | 0,0,0 | 0,0,0 | 7,3.5,0.25 | 2,0,-23.125~9,3.5,-22.875 | BoxCollider = mesh
Entrance_Lobby/LobbyWall_Left | on | -9,1.75,-15 | -9,1.75,-15 | 0,0,0 | 0,0,0 | 0.25,3.5,16 | -9.125,0,-23~-8.875,3.5,-7 | BoxCollider = mesh
Entrance_Lobby/LobbyWall_Right | on | 9,1.75,-15 | 9,1.75,-15 | 0,0,0 | 0,0,0 | 0.25,3.5,16 | 8.875,0,-23~9.125,3.5,-7 | BoxCollider = mesh
Entrance_Lobby/MainEntranceDoors | on | 0,0,-23 | 0,0,-23 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Entrance_Lobby/MainEntranceDoors/EntranceDoor_Left | on | -1,1.25,-23 | -1,1.25,0 | 0,0,0 | 0,0,0 | 1.9,2.5,0.08 | -1.95,0,-23.04~-0.05,2.5,-22.96 | BoxCollider = mesh
Entrance_Lobby/MainEntranceDoors/EntranceDoor_Right | on | 1,1.25,-23 | 1,1.25,0 | 0,0,0 | 0,0,0 | 1.9,2.5,0.08 | 0.05,0,-23.04~1.95,2.5,-22.96 | BoxCollider = mesh
Entrance_Lobby/Lobby_Floor | on | 0,0,-15 | 0,0,-15 | 0,0,0 | 0,0,0 | 18,0.1,16 | -9,-0.05,-23~9,0.05,-7 | BoxCollider = mesh
Entrance_Lobby/Lobby_Ceiling | on | 0,3.5,-15 | 0,3.5,-15 | 0,0,0 | 0,0,0 | 18,0.1,16 | -9,3.45,-23~9,3.55,-7 | BoxCollider = mesh
Reception_Waiting | on | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Reception_Waiting/ReceptionDesk_Main | on | -4.8,0.6,-10 | -4.8,0.6,-10 | 0,0,0 | 0,0,0 | 5.5,1.2,1.2 | -7.55,0,-10.6~-2.05,1.2,-9.4 | BoxCollider = mesh
Reception_Waiting/ReceptionDesk_LeftSide | on | -7,0.6,-8.8 | -7,0.6,-8.8 | 0,0,0 | 0,0,0 | 1.2,1.2,2.4 | -7.6,0,-10~-6.4,1.2,-7.6 | BoxCollider = mesh
Reception_Waiting/ReceptionDesk_RightSide | on | -2.6,0.6,-8.8 | -2.6,0.6,-8.8 | 0,0,0 | 0,0,0 | 1.2,1.2,2.4 | -3.2,0,-10~-2,1.2,-7.6 | BoxCollider = mesh
Reception_Waiting/WaitingArea | on | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Reception_Waiting/WaitingArea/WaitingBench_01 | on | 4.5,0.45,-13.5 | 4.5,0.45,-13.5 | 0,0,0 | 0,0,0 | 3.2,0.9,0.08 | 2.9,0,-13.54~6.1,0.9,-13.46 | BoxCollider = mesh
Reception_Waiting/WaitingArea/WaitingBench_02 | on | 4.5,0.45,-10.5 | 4.5,0.45,-10.5 | 0,0,0 | 0,0,0 | 3.2,0.9,0.08 | 2.9,0,-10.54~6.1,0.9,-10.46 | BoxCollider = mesh
Reception_Waiting/WaitingArea/WaitingBench_03 | on | 4.5,0.45,-7.5 | 4.5,0.45,-7.5 | 0,0,0 | 0,0,0 | 3.2,0.9,0.08 | 2.9,0,-7.54~6.1,0.9,-7.46 | BoxCollider = mesh
Main_Corridors | on | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Main_Corridors/Central_Junction | on | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Main_Corridors/Central_Junction/Junction_BackWall_Left | on | -8,1.75,47 | -8,1.75,47 | 0,0,0 | 0,0,0 | 9,3.5,0.25 | -12.5,0,46.875~-3.5,3.5,47.125 | BoxCollider = mesh
Main_Corridors/Central_Junction/Junction_BackWall_Right | on | 5.25,1.75,47 | 5.25,1.75,47 | 0,0,0 | 0,0,0 | 3.5,3.5,0.25 | 3.5,0,46.875~7,3.5,47.125 | BoxCollider = mesh
Main_Corridors/MainCorridor_LeftWall_Back | on | -3.5,1.75,40.75 | -3.5,1.75,40.75 | 0,0,0 | 0,0,0 | 0.25,3.5,12.5 | -3.625,0,34.5~-3.375,3.5,47 | BoxCollider = mesh
Main_Corridors/MainCorridor_RightWall_Back | on | 3.5,1.75,40.75 | 3.5,1.75,40.75 | 0,0,0 | 0,0,0 | 0.25,3.5,12.5 | 3.375,0,34.5~3.625,3.5,47 | BoxCollider = mesh
Main_Corridors/MainCorridor_LeftWall_Front_A | on | -3.5,1.75,2 | -3.5,1.75,2 | 0,0,0 | 0,0,0 | 0.25,3.5,4 | -3.625,0,0~-3.375,3.5,4 | BoxCollider = mesh
Main_Corridors/MainCorridor_LeftWall_Front_B | on | -3.5,1.75,17.5 | -3.5,1.75,17.5 | 0,0,0 | 0,0,0 | 0.25,3.5,19 | -3.625,0,8~-3.375,3.5,27 | BoxCollider = mesh
Main_Corridors/MainCorridor_RightWall_Front_A | on | 3.5,1.75,2 | 3.5,1.75,2 | 0,0,0 | 0,0,0 | 0.25,3.5,4 | 3.375,0,0~3.625,3.5,4 | BoxCollider = mesh
Main_Corridors/MainCorridor_RightWall_Front_B | on | 3.5,1.75,17.5 | 3.5,1.75,17.5 | 0,0,0 | 0,0,0 | 0.25,3.5,19 | 3.375,0,8~3.625,3.5,27 | BoxCollider = mesh
Main_Corridors/MainCorridor_Floor | on | 0,0,23.5 | 0,0,23.5 | 0,0,0 | 0,0,0 | 7,0.1,47 | -3.5,-0.05,0~3.5,0.05,47 | BoxCollider = mesh
Main_Corridors/MainCorridor_Ceiling | on | 0,3.5,23.5 | 0,3.5,23.5 | 0,0,0 | 0,0,0 | 7,0.1,47 | -3.5,3.45,0~3.5,3.55,47 | BoxCollider = mesh
Patient_Wing | on | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Patient_Wing/PatientRoom01_WallA | on | -10,1.75,34.5 | -10,1.75,34.5 | 0,0,0 | 0,0,0 | 4,3.5,0.25 | -12,0,34.375~-8,3.5,34.625 | BoxCollider = mesh
Patient_Wing/PatientRoom01_WallB | on | -16,1.75,34.5 | -16,1.75,34.5 | 0,0,0 | 0,0,0 | 4,3.5,0.25 | -18,0,34.375~-14,3.5,34.625 | BoxCollider = mesh
Patient_Wing/PatientRoom02_WallA | on | -21,1.75,34.5 | -21,1.75,34.5 | 0,0,0 | 0,0,0 | 4,3.5,0.25 | -23,0,34.375~-19,3.5,34.625 | BoxCollider = mesh
Patient_Wing/PatientRoom02_WallB | on | -27,1.75,34.5 | -27,1.75,34.5 | 0,0,0 | 0,0,0 | 4,3.5,0.25 | -29,0,34.375~-25,3.5,34.625 | BoxCollider = mesh
Patient_Wing/PatientRoom01_LeftWall | on | -8,1.75,39 | -8,1.75,39 | 0,0,0 | 0,0,0 | 0.25,3.5,9 | -8.125,0,34.5~-7.875,3.5,43.5 | BoxCollider = mesh
Patient_Wing/PatientRoom01_RightWall | on | -18,1.75,39 | -18,1.75,39 | 0,0,0 | 0,0,0 | 0.25,3.5,9 | -18.125,0,34.5~-17.875,3.5,43.5 | BoxCollider = mesh
Patient_Wing/PatientRoom01_BackWall | on | -13,1.75,43.5 | -13,1.75,43.5 | 0,0,0 | 0,0,0 | 10,3.5,0.25 | -18,0,43.375~-8,3.5,43.625 | BoxCollider = mesh
Patient_Wing/PatientRoom02_BackWall | on | -24,1.75,43.5 | -24,1.75,43.5 | 0,0,0 | 0,0,0 | 10,3.5,0.25 | -29,0,43.375~-19,3.5,43.625 | BoxCollider = mesh
Patient_Wing/PatientRoom02_LeftWall | on | -19,1.75,39 | -19,1.75,39 | 0,0,0 | 0,0,0 | 0.25,3.5,9 | -19.125,0,34.5~-18.875,3.5,43.5 | BoxCollider = mesh
Patient_Wing/PatientRoom02_RightWall | on | -29,1.75,39 | -29,1.75,39 | 0,0,0 | 0,0,0 | 0.25,3.5,9 | -29.125,0,34.5~-28.875,3.5,43.5 | BoxCollider = mesh
Patient_Wing/PatientLowerWall_Left | on | -24.75,1.75,27 | -24.75,1.75,27 | 0,0,0 | 0,0,0 | 7.5,3.5,0.25 | -28.5,0,26.875~-21,3.5,27.125 | BoxCollider = mesh
Patient_Wing/PatientLowerWall_Right | on | -11.25,1.75,27 | -11.25,1.75,27 | 0,0,0 | 0,0,0 | 15.5,3.5,0.25 | -19,0,26.875~-3.5,3.5,27.125 | BoxCollider = mesh
Patient_Wing/PatientWing_Floor | on | -16,0,30.75 | -16,0,30.75 | 0,0,0 | 0,0,0 | 25,0.1,7.5 | -28.5,-0.05,27~-3.5,0.05,34.5 | BoxCollider = mesh
Patient_Wing/PatientRoom01_Floor | on | -13,0,39 | -13,0,39 | 0,0,0 | 0,0,0 | 10,0.1,9 | -18,-0.05,34.5~-8,0.05,43.5 | BoxCollider = mesh
Patient_Wing/PatientRoom02_Floor | on | -24,0,39 | -24,0,39 | 0,0,0 | 0,0,0 | 10,0.1,9 | -29,-0.05,34.5~-19,0.05,43.5 | BoxCollider = mesh
Patient_Wing/PatientWing_Ceiling | on | -16,3.5,30.75 | -16,3.5,30.75 | 0,0,0 | 0,0,0 | 25,0.1,7.5 | -28.5,3.45,27~-3.5,3.55,34.5 | BoxCollider = mesh
Patient_Wing/PatientRoom01_Ceiling | on | -13,3.5,39 | -13,3.5,39 | 0,0,0 | 0,0,0 | 10,0.1,9 | -18,3.45,34.5~-8,3.55,43.5 | BoxCollider = mesh
Patient_Wing/PatientRoom02_Ceiling | on | -24,3.5,39 | -24,3.5,39 | 0,0,0 | 0,0,0 | 10,0.1,9 | -29,3.45,34.5~-19,3.55,43.5 | BoxCollider = mesh
Clinical_Wing | on | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Clinical_Wing/ClinicalUpperWall_Left | on | 6,1.75,34.5 | 6,1.75,34.5 | 0,0,0 | 0,0,0 | 5,3.5,0.25 | 3.5,0,34.375~8.5,3.5,34.625 | BoxCollider = mesh
Clinical_Wing/ClinicalUpperWall_Middle | on | 16,1.75,34.5 | 16,1.75,34.5 | 0,0,0 | 0,0,0 | 11,3.5,0.25 | 10.5,0,34.375~21.5,3.5,34.625 | BoxCollider = mesh
Clinical_Wing/ClinicalUpperWall_Right | on | 26,1.75,34.5 | 26,1.75,34.5 | 0,0,0 | 0,0,0 | 5,3.5,0.25 | 23.5,0,34.375~28.5,3.5,34.625 | BoxCollider = mesh
Clinical_Wing/TreatmentRoom01_LeftWall | on | 6.5,1.75,39 | 6.5,1.75,39 | 0,0,0 | 0,0,0 | 0.25,3.5,9 | 6.375,0,34.5~6.625,3.5,43.5 | BoxCollider = mesh
Clinical_Wing/TreatmentRoom01_RightWall | on | 12.5,1.75,39 | 12.5,1.75,39 | 0,0,0 | 0,0,0 | 0.25,3.5,9 | 12.375,0,34.5~12.625,3.5,43.5 | BoxCollider = mesh
Clinical_Wing/TreatmentRoom01_BackWall | on | 9.5,1.75,43.5 | 9.5,1.75,43.5 | 0,0,0 | 0,0,0 | 6,3.5,0.25 | 6.5,0,43.375~12.5,3.5,43.625 | BoxCollider = mesh
Clinical_Wing/TreatmentRoom02_BackWall | on | 22.5,1.75,43.5 | 22.5,1.75,43.5 | 0,0,0 | 0,0,0 | 6,3.5,0.25 | 19.5,0,43.375~25.5,3.5,43.625 | BoxCollider = mesh
Clinical_Wing/TreatmentRoom02_LeftWall | on | 19.5,1.75,39 | 19.5,1.75,39 | 0,0,0 | 0,0,0 | 0.25,3.5,9 | 19.375,0,34.5~19.625,3.5,43.5 | BoxCollider = mesh
Clinical_Wing/TreatmentRoom02_RightWall | on | 25.5,1.75,39 | 25.5,1.75,39 | 0,0,0 | 0,0,0 | 0.25,3.5,9 | 25.375,0,34.5~25.625,3.5,43.5 | BoxCollider = mesh
Clinical_Wing/ClinicalLowerWall_Left | on | 11.25,1.75,27 | 11.25,1.75,27 | 0,0,0 | 0,0,0 | 15.5,3.5,0.25 | 3.5,0,26.875~19,3.5,27.125 | BoxCollider = mesh
Clinical_Wing/ClinicalLowerWall_Right | on | 24.75,1.75,27 | 24.75,1.75,27 | 0,0,0 | 0,0,0 | 7.5,3.5,0.25 | 21,0,26.875~28.5,3.5,27.125 | BoxCollider = mesh
Clinical_Wing/ClinicalWing_Floor | on | 16,0,30.75 | 16,0,30.75 | 0,0,0 | 0,0,0 | 25,0.1,7.5 | 3.5,-0.05,27~28.5,0.05,34.5 | BoxCollider = mesh
Clinical_Wing/TreatmentRoom01_Floor | on | 9.5,0,39 | 9.5,0,39 | 0,0,0 | 0,0,0 | 6,0.1,9 | 6.5,-0.05,34.5~12.5,0.05,43.5 | BoxCollider = mesh
Clinical_Wing/TreatmentRoom02_Floor | on | 22.5,0,39 | 22.5,0,39 | 0,0,0 | 0,0,0 | 6,0.1,9 | 19.5,-0.05,34.5~25.5,0.05,43.5 | BoxCollider = mesh
Clinical_Wing/ClinicalWing_Ceiling | on | 16,3.5,30.75 | 16,3.5,30.75 | 0,0,0 | 0,0,0 | 25,0.1,7.5 | 3.5,3.45,27~28.5,3.55,34.5 | BoxCollider = mesh
Clinical_Wing/TreatmentRoom01_Ceiling | on | 9.5,3.5,39 | 9.5,3.5,39 | 0,0,0 | 0,0,0 | 6,0.1,9 | 6.5,3.45,34.5~12.5,3.55,43.5 | BoxCollider = mesh
Clinical_Wing/TreatmentRoom02_Ceiling | on | 22.5,3.5,39 | 22.5,3.5,39 | 0,0,0 | 0,0,0 | 6,0.1,9 | 19.5,3.45,34.5~25.5,3.55,43.5 | BoxCollider = mesh
Nurse_Station | on | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Nurse_Station/NurseDesk_Main | on | -8,0.6,29 | -8,0.6,29 | 0,0,0 | 0,0,0 | 4,1.2,1.2 | -10,0,28.4~-6,1.2,29.6 | BoxCollider = mesh
Nurse_Station/NurseDesk_LeftSide | on | -9.6,0.6,30.2 | -9.6,0.6,30.2 | 0,0,0 | 0,0,0 | 1.2,1.2,2.4 | -10.2,0,29~-9,1.2,31.4 | BoxCollider = mesh
Nurse_Station/NurseDesk_RightSide | on | -6.4,0.6,30.2 | -6.4,0.6,30.2 | 0,0,0 | 0,0,0 | 1.2,1.2,2.4 | -7,0,29~-5.8,1.2,31.4 | BoxCollider = mesh
Pharmacy | on | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Pharmacy/Pharmacy_LeftWall | on | 14,1.75,22 | 14,1.75,22 | 0,0,0 | 0,0,0 | 0.25,3.5,10 | 13.875,0,17~14.125,3.5,27 | BoxCollider = mesh
Pharmacy/Pharmacy_RightWall | on | 26,1.75,22 | 26,1.75,22 | 0,0,0 | 0,0,0 | 0.25,3.5,10 | 25.875,0,17~26.125,3.5,27 | BoxCollider = mesh
Pharmacy/Pharmacy_BackWall | on | 20,1.75,17 | 20,1.75,17 | 0,0,0 | 0,0,0 | 12,3.5,0.25 | 14,0,16.875~26,3.5,17.125 | BoxCollider = mesh
Pharmacy/Pharmacy_MainFloor | on | 20,0,22 | 20,0,22 | 0,0,0 | 0,0,0 | 12,0.1,10 | 14,-0.05,17~26,0.05,27 | BoxCollider = mesh
Pharmacy/Pharmacy_Ceiling | on | 20,3.5,22 | 20,3.5,22 | 0,0,0 | 0,0,0 | 12,0.1,10 | 14,3.45,17~26,3.55,27 | BoxCollider = mesh
Admin_Records | on | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Admin_Records/AdminRecords_LeftWall | on | -26,1.75,22 | -26,1.75,22 | 0,0,0 | 0,0,0 | 0.25,3.5,10 | -26.125,0,17~-25.875,3.5,27 | BoxCollider = mesh
Admin_Records/AdminRecords_RightWall | on | -14,1.75,22 | -14,1.75,22 | 0,0,0 | 0,0,0 | 0.25,3.5,10 | -14.125,0,17~-13.875,3.5,27 | BoxCollider = mesh
Admin_Records/AdminRecords_BackWall | on | -20,1.75,17 | -20,1.75,17 | 0,0,0 | 0,0,0 | 12,3.5,0.25 | -26,0,16.875~-14,3.5,17.125 | BoxCollider = mesh
Admin_Records/AdminRecords_MainFloor | on | -20,0,22 | -20,0,22 | 0,0,0 | 0,0,0 | 12,0.1,10 | -26,-0.05,17~-14,0.05,27 | BoxCollider = mesh
Admin_Records/AdminRecords_Ceiling | on | -20,3.5,22 | -20,3.5,22 | 0,0,0 | 0,0,0 | 12,0.1,10 | -26,3.45,17~-14,3.55,27 | BoxCollider = mesh
Elevator_Area | on | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Elevator_Area/ElevatorLobby_MainFloor | on | 0,0,53 | 0,0,53 | 0,0,0 | 0,0,0 | 14,0.1,12 | -7,-0.05,47~7,0.05,59 | BoxCollider = mesh
Elevator_Area/ElevatorLobby_LeftWall | on | -7,1.75,53 | -7,1.75,53 | 0,0,0 | 0,0,0 | 0.25,3.5,12 | -7.125,0,47~-6.875,3.5,59 | BoxCollider = mesh
Elevator_Area/ElevatorLobby_RightWall | on | 7,1.75,53 | 7,1.75,53 | 0,0,0 | 0,0,0 | 0.25,3.5,12 | 6.875,0,47~7.125,3.5,59 | BoxCollider = mesh
Elevator_Area/Elevator_Bank | on | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Elevator_Area/Elevator_Bank/ElevatorBackWall_Left | on | -5.75,1.75,59 | -5.75,1.75,59 | 0,0,0 | 0,0,0 | 2.5,3.5,0.25 | -7,0,58.875~-4.5,3.5,59.125 | BoxCollider = mesh
Elevator_Area/Elevator_Bank/ElevatorBackWall_Right | on | 5.75,1.75,59 | 5.75,1.75,59 | 0,0,0 | 0,0,0 | 2.5,3.5,0.25 | 4.5,0,58.875~7,3.5,59.125 | BoxCollider = mesh
Elevator_Area/Elevator_Bank/ElevatorBackWall_Middle | on | 0,1.75,59 | 0,1.75,59 | 0,0,0 | 0,0,0 | 3,3.5,0.25 | -1.5,0,58.875~1.5,3.5,59.125 | BoxCollider = mesh
Elevator_Area/Elevator_Bank/Elevator1_DoorLeft | on | -3.75,1.5,58.9 | -3.75,1.5,58.9 | 0,0,0 | 0,0,0 | 1.5,3,0.08 | -4.5,0,58.86~-3,3,58.94 | BoxCollider = mesh
Elevator_Area/Elevator_Bank/Elevator2_DoorLeft | on | 2.25,1.5,58.9 | 2.25,1.5,58.9 | 0,0,0 | 0,0,0 | 1.5,3,0.08 | 1.5,0,58.86~3,3,58.94 | BoxCollider = mesh
Elevator_Area/Elevator_Bank/Elevator2_DoorRight | on | 3.75,1.5,58.9 | 3.75,1.5,58.9 | 0,0,0 | 0,0,0 | 1.5,3,0.08 | 3,0,58.86~4.5,3,58.94 | BoxCollider = mesh
Elevator_Area/Elevator_Bank/Elevator1_DoorRight | on | -2.25,1.5,58.9 | -2.25,1.5,58.9 | 0,0,0 | 0,0,0 | 1.5,3,0.08 | -3,0,58.86~-1.5,3,58.94 | BoxCollider = mesh
Elevator_Area/Elevator_Bank/Elevator1_Indicator | on | -3,3.25,58.85 | -3,3.25,58.85 | 0,0,0 | 0,0,0 | 1.2,0.3,0.08 | -3.6,3.1,58.81~-2.4,3.4,58.89 | BoxCollider = mesh
Elevator_Area/Elevator_Bank/Elevator2_Indicator | on | 3,3.25,58.85 | 3,3.25,58.85 | 0,0,0 | 0,0,0 | 1.2,0.3,0.08 | 2.4,3.1,58.81~3.6,3.4,58.89 | BoxCollider = mesh
Elevator_Area/Elevator_Bank/Elevator_CallPanel | on | 0,1.2,58.85 | 0,1.2,58.85 | 0,0,0 | 0,0,0 | 0.4,1,0.08 | -0.2,0.7,58.81~0.2,1.7,58.89 | BoxCollider = mesh
Elevator_Area/ElevatorLobby_Ceiling | on | 0,3.5,53 | 0,3.5,53 | 0,0,0 | 0,0,0 | 14,0.1,12 | -7,3.45,47~7,3.55,59 | BoxCollider = mesh
Stairs | on | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Stairs/Stairwell_Floor | on | 11,0,53 | 11,0,53 | 0,0,0 | 0,0,0 | 8,0.1,12 | 7,-0.05,47~15,0.05,59 | BoxCollider = mesh
Stairs/Stairwell_RightWall | on | 15,3.25,53 | 15,3.25,53 | 0,0,0 | 0,0,0 | 0.25,6.5,12 | 14.875,0,47~15.125,6.5,59 | BoxCollider = mesh
Stairs/Stairwell_BackWall | on | 11,3.25,59 | 11,3.25,59 | 0,0,0 | 0,0,0 | 8,6.5,0.25 | 7,0,58.875~15,6.5,59.125 | BoxCollider = mesh
Stairs/Stairwell_FrontWall_Left | on | 8.5,3.25,47 | 8.5,3.25,47 | 0,0,0 | 0,0,0 | 3,6.5,0.25 | 7,0,46.875~10,6.5,47.125 | BoxCollider = mesh
Stairs/Stairwell_FrontWall_Right | on | 13.5,3.25,47 | 13.5,3.25,47 | 0,0,0 | 0,0,0 | 3,6.5,0.25 | 12,0,46.875~15,6.5,47.125 | BoxCollider = mesh
Stairs/Staircase_Blockout | on | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Stairs/Staircase_Blockout/Stair_01 | on | 12.5,0.1,49.5 | 12.5,0.1,49.5 | 0,0,0 | 0,0,0 | 2.5,0.2,0.6 | 11.25,0,49.2~13.75,0.2,49.8 | BoxCollider = mesh
Stairs/Staircase_Blockout/Stair_02 | on | 12.5,0.2,50.1 | 12.5,0.2,50.1 | 0,0,0 | 0,0,0 | 2.5,0.4,0.6 | 11.25,0,49.8~13.75,0.4,50.4 | BoxCollider = mesh
Stairs/Staircase_Blockout/Stair_03 | on | 12.5,0.3,50.7 | 12.5,0.3,50.7 | 0,0,0 | 0,0,0 | 2.5,0.6,0.6 | 11.25,0,50.4~13.75,0.6,51 | BoxCollider = mesh
Stairs/Staircase_Blockout/Stair_04 | on | 12.5,0.4,51.3 | 12.5,0.4,51.3 | 0,0,0 | 0,0,0 | 2.5,0.8,0.6 | 11.25,0,51~13.75,0.8,51.6 | BoxCollider = mesh
Stairs/Staircase_Blockout/Stair_05 | on | 12.5,0.5,51.9 | 12.5,0.5,51.9 | 0,0,0 | 0,0,0 | 2.5,1,0.6 | 11.25,0,51.6~13.75,1,52.2 | BoxCollider = mesh
Stairs/Staircase_Blockout/Stair_06 | on | 12.5,0.6,52.5 | 12.5,0.6,52.5 | 0,0,0 | 0,0,0 | 2.5,1.2,0.6 | 11.25,0,52.2~13.75,1.2,52.8 | BoxCollider = mesh
Stairs/Staircase_Blockout/Stair_07 | on | 12.5,0.7,53.1 | 12.5,0.7,53.1 | 0,0,0 | 0,0,0 | 2.5,1.4,0.6 | 11.25,0,52.8~13.75,1.4,53.4 | BoxCollider = mesh
Stairs/Staircase_Blockout/Stair_08 | on | 12.5,0.8,53.7 | 12.5,0.8,53.7 | 0,0,0 | 0,0,0 | 2.5,1.6,0.6 | 11.25,0,53.4~13.75,1.6,54 | BoxCollider = mesh
Stairs/Staircase_Blockout/Stair_MidLanding | on | 11,1.5,55 | 11,1.5,55 | 0,0,0 | 0,0,0 | 5.5,0.2,2 | 8.25,1.4,54~13.75,1.6,56 | BoxCollider = mesh
Stairs/Staircase_Blockout/Stair_09 | on | 9.5,1.7,53.7 | 9.5,1.7,53.7 | 0,0,0 | 0,0,0 | 2.5,0.2,0.6 | 8.25,1.6,53.4~10.75,1.8,54 | BoxCollider = mesh
Stairs/Staircase_Blockout/Stair_10 | on | 9.5,1.8,53.1 | 9.5,1.8,53.1 | 0,0,0 | 0,0,0 | 2.5,0.4,0.6 | 8.25,1.6,52.8~10.75,2,53.4 | BoxCollider = mesh
Stairs/Staircase_Blockout/Stair_11 | on | 9.5,1.9,52.5 | 9.5,1.9,52.5 | 0,0,0 | 0,0,0 | 2.5,0.6,0.6 | 8.25,1.6,52.2~10.75,2.2,52.8 | BoxCollider = mesh
Stairs/Staircase_Blockout/Stair_12 | on | 9.5,2,51.9 | 9.5,2,51.9 | 0,0,0 | 0,0,0 | 2.5,0.8,0.6 | 8.25,1.6,51.6~10.75,2.4,52.2 | BoxCollider = mesh
Stairs/Staircase_Blockout/Stair_13 | on | 9.5,2.1,51.3 | 9.5,2.1,51.3 | 0,0,0 | 0,0,0 | 2.5,1,0.6 | 8.25,1.6,51~10.75,2.6,51.6 | BoxCollider = mesh
Stairs/Staircase_Blockout/Stair_14 | on | 9.5,2.2,50.7 | 9.5,2.2,50.7 | 0,0,0 | 0,0,0 | 2.5,1.2,0.6 | 8.25,1.6,50.4~10.75,2.8,51 | BoxCollider = mesh
Stairs/Staircase_Blockout/Stair_15 | on | 9.5,2.3,50.1 | 9.5,2.3,50.1 | 0,0,0 | 0,0,0 | 2.5,1.4,0.6 | 8.25,1.6,49.8~10.75,3,50.4 | BoxCollider = mesh
Stairs/Staircase_Blockout/Stair_16 | on | 9.5,2.4,49.5 | 9.5,2.4,49.5 | 0,0,0 | 0,0,0 | 2.5,1.6,0.6 | 8.25,1.6,49.2~10.75,3.2,49.8 | BoxCollider = mesh
Stairs/Staircase_Blockout/Stair_UpperLanding | on | 9.5,3.1,48.5 | 9.5,3.1,48.5 | 0,0,0 | 0,0,0 | 2.5,0.2,2 | 8.25,3,47.5~10.75,3.2,49.5 | BoxCollider = mesh
Stairs/Staircase_Blockout/UpperFloorDoor_Placeholder | on | 9.5,4.25,47.45 | 9.5,4.25,47.45 | 0,0,0 | 0,0,0 | 2.2,0.1,0.12 | 8.4,4.2,47.39~10.6,4.3,47.51 | BoxCollider = mesh
Stairs/Stairwell_LeftWall_Upper | on | 7,5,53 | 7,5,53 | 0,0,0 | 0,0,0 | 0.25,3,12 | 6.875,3.5,47~7.125,6.5,59 | BoxCollider = mesh
Stairs/Stairwell_Ceiling | on | 11,6.5,53 | 11,6.5,53 | 0,0,0 | 0,0,0 | 8,0.1,12 | 7,6.45,47~15,6.55,59 | BoxCollider = mesh
Cafeteria | on | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Cafeteria/Cafeteria_MainFloor | on | -22,0,6 | -22,0,6 | 0,0,0 | 0,0,0 | 16,0.1,14 | -30,-0.05,-1~-14,0.05,13 | BoxCollider = mesh
Cafeteria/CafeteriaCorridor_UpperWall | on | -8.75,1.75,8 | -8.75,1.75,8 | 0,0,0 | 0,0,0 | 10.5,3.5,0.25 | -14,0,7.875~-3.5,3.5,8.125 | BoxCollider = mesh
Cafeteria/CafeteriaCorridor_LowerWall | on | -8.75,1.75,4 | -8.75,1.75,4 | 0,0,0 | 0,0,0 | 10.5,3.5,0.25 | -14,0,3.875~-3.5,3.5,4.125 | BoxCollider = mesh
Cafeteria/Cafeteria_LeftWall | on | -30,1.75,6 | -30,1.75,6 | 0,0,0 | 0,0,0 | 0.25,3.5,14 | -30.125,0,-1~-29.875,3.5,13 | BoxCollider = mesh
Cafeteria/Cafeteria_BackWall | on | -22,1.75,13 | -22,1.75,13 | 0,0,0 | 0,0,0 | 16,3.5,0.25 | -30,0,12.875~-14,3.5,13.125 | BoxCollider = mesh
Cafeteria/Cafeteria_FrontWall | on | -22,1.75,-1 | -22,1.75,-1 | 0,0,0 | 0,0,0 | 16,3.5,0.25 | -30,0,-1.125~-14,3.5,-0.875 | BoxCollider = mesh
Cafeteria/Cafeteria_RightWall_Lower | on | -14,1.75,1.5 | -14,1.75,1.5 | 0,0,0 | 0,0,0 | 0.25,3.5,5 | -14.125,0,-1~-13.875,3.5,4 | BoxCollider = mesh
Cafeteria/Cafeteria_RightWall_Upper | on | -14,1.75,10.5 | -14,1.75,10.5 | 0,0,0 | 0,0,0 | 0.25,3.5,5 | -14.125,0,8~-13.875,3.5,13 | BoxCollider = mesh
Cafeteria/Cafeteria_Ceiling | on | -22,3.5,6 | -22,3.5,6 | 0,0,0 | 0,0,0 | 16,0.1,14 | -30,3.45,-1~-14,3.55,13 | BoxCollider = mesh
Emergency_Area | on | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Emergency_Area/Emergency_MainFloor | on | 22,0,6 | 22,0,6 | 0,0,0 | 0,0,0 | 16,0.1,14 | 14,-0.05,-1~30,0.05,13 | BoxCollider = mesh
Emergency_Area/EmergencyCorridor_UpperWall | on | 8.75,1.75,8 | 8.75,1.75,8 | 0,0,0 | 0,0,0 | 10.5,3.5,0.25 | 3.5,0,7.875~14,3.5,8.125 | BoxCollider = mesh
Emergency_Area/EmergencyCorridor_LowerWall | on | 8.75,1.75,4 | 8.75,1.75,4 | 0,0,0 | 0,0,0 | 10.5,3.5,0.25 | 3.5,0,3.875~14,3.5,4.125 | BoxCollider = mesh
Emergency_Area/Emergency_RightWall | on | 30,1.75,6 | 30,1.75,6 | 0,0,0 | 0,0,0 | 0.25,3.5,14 | 29.875,0,-1~30.125,3.5,13 | BoxCollider = mesh
Emergency_Area/Emergency_BackWall | on | 22,1.75,13 | 22,1.75,13 | 0,0,0 | 0,0,0 | 16,3.5,0.25 | 14,0,12.875~30,3.5,13.125 | BoxCollider = mesh
Emergency_Area/Emergency_FrontWall | on | 22,1.75,-1 | 22,1.75,-1 | 0,0,0 | 0,0,0 | 16,3.5,0.25 | 14,0,-1.125~30,3.5,-0.875 | BoxCollider = mesh
Emergency_Area/Emergency_LeftWall_Lower | on | 14,1.75,1.5 | 14,1.75,1.5 | 0,0,0 | 0,0,0 | 0.25,3.5,5 | 13.875,0,-1~14.125,3.5,4 | BoxCollider = mesh
Emergency_Area/Emergency_LeftWall_Upper | on | 14,1.75,10.5 | 14,1.75,10.5 | 0,0,0 | 0,0,0 | 0.25,3.5,5 | 13.875,0,8~14.125,3.5,13 | BoxCollider = mesh
Emergency_Area/Emergency_Ceiling | on | 22,3.5,6 | 22,3.5,6 | 0,0,0 | 0,0,0 | 16,0.1,14 | 14,3.45,-1~30,3.55,13 | BoxCollider = mesh
Hospital_Doors | on | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
PatientRoom01_DoorPivot | on | -13.9,0,34.5 | -13.9,0,34.5 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
PatientRoom01_DoorPivot/PatientRoom01_Door | on | -13,1.1,34.5 | 0.9,1.1,0 | 0,0,0 | 0,0,0 | 1.8,2.2,0.12 | -13.9,0,34.44~-12.1,2.2,34.56 | BoxCollider = mesh
PatientRoom02_DoorPivot | on | -24.9,0,34.5 | -24.9,0,34.5 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
PatientRoom02_DoorPivot/PatientRoom02_Door | on | -24,1.1,34.5 | 0.9,1.1,0 | 0,0,0 | 0,0,0 | 1.8,2.2,0.12 | -24.9,0,34.44~-23.1,2.2,34.56 | BoxCollider = mesh
TreatmentRoom01_DoorPivot | on | 8.6,0,34.5 | 8.6,0,34.5 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
TreatmentRoom01_DoorPivot/TreatmentRoom01_Door | on | 9.5,1.1,34.5 | 0.9,1.1,0 | 0,0,0 | 0,0,0 | 1.8,2.2,0.12 | 8.6,0,34.44~10.4,2.2,34.56 | BoxCollider = mesh
TreatmentRoom02_DoorPivot | on | 21.6,0,34.5 | 21.6,0,34.5 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
TreatmentRoom02_DoorPivot/TreatmentRoom02_Door | on | 22.5,1.1,34.5 | 0.9,1.1,0 | 0,0,0 | 0,0,0 | 1.8,2.2,0.12 | 21.6,0,34.44~23.4,2.2,34.56 | BoxCollider = mesh
Pharmacy_DoorPivot | on | 19.1,0,27 | 19.1,0,27 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Pharmacy_DoorPivot/Pharmacy_Door | on | 20,1.1,27 | 0.9,1.1,0 | 0,0,0 | 0,0,0 | 1.8,2.2,0.12 | 19.1,0,26.94~20.9,2.2,27.06 | BoxCollider = mesh
AdminRecords_DoorPivot | on | -20.9,0,27 | -20.9,0,27 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
AdminRecords_DoorPivot/AdminRecords_Door | on | -20,1.1,27 | 0.9,1.1,0 | 0,0,0 | 0,0,0 | 1.8,2.2,0.12 | -20.9,0,26.94~-19.1,2.2,27.06 | BoxCollider = mesh
Cafeteria_DoorPivot | on | -14,0,5.1 | -14,0,5.1 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Cafeteria_DoorPivot/Cafeteria_Door | on | -14,1.1,6 | 0,1.1,0.9 | 0,90,0 | 0,90,0 | 1.8,2.2,0.12 | -14.06,0,5.1~-13.94,2.2,6.9 | BoxCollider = mesh
Emergency_DoorPivot | on | 14,0,5.1 | 14,0,5.1 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
Emergency_DoorPivot/Emergency_Door | on | 14,1.1,6 | 0,1.1,0.9 | 0,90,0 | 0,90,0 | 1.8,2.2,0.12 | 13.94,0,5.1~14.06,2.2,6.9 | BoxCollider = mesh
TEST_FloorTile_Root | on | 0,0,0 | 0,0,0 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
TEST_FloorTile_Root/floor_tile_1 | on | 1.57,0,-1.9617 | 1.57,0,-1.9617 | 270.0198,0,0 | 270.0198,0,0 | 100,100,100 | 0.57,0,-2.9617~2.57,0.1,-0.9617 | -
TEST_FloorTile2_Root | on | 4,0,-0.29 | 4,0,-0.29 | 0,0,0 | 0,0,0 | 1,1,1 | - | -
TEST_FloorTile2_Root/floor_tile_2 | on | 4.113,0,-1.9604 | 0.113,0,-1.6704 | 270.0198,0,0 | 270.0198,0,0 | 100,100,100 | 3.113,0,-2.9604~5.113,0.1,-0.9604 | -
```
