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
