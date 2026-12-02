# Hospital V2 furnishing plan

**Phase 7.1 · D5 revision approved by the project lead · 2 December 2026**

[Annotated top view and placement IDs](HOSPITAL_V2_FURNISHING_LAYOUT.svg) · [Recovered D5 requirements](HOSPITAL_V2_D5_RECOVERED_REQUIREMENTS.md) · [Approved architectural floor plan](HOSPITAL_V2_FLOOR_PLAN.svg) · [As-built dimensions and door schedule](HOSPITAL_V2_LAYOUT.md#phase-615-architectural-compliance-audit)

## Design record and approval status

The approved foundation is the 40 × 45 m footprint at X [−20, 20], Z [−22.5, 22.5], finished floor Y = 0 and standard ceiling underside Y = 3.2 m. The approved room boundaries, green and white floor allocations, doorway positions and types, lobby reserves, six piers, lighting, circulation network, stair ramps, elevator access and Character Selection flow govern this plan. The main exit and Floor 02 remain closed. Phase 6.18 gameplay has manual approval.

**Recovered D5 requirements** cover Patient Room 1, reception and waiting, and Emergency. The project lead supplied them from the 26 November 2026 redesign discussion. The original drawing and exact historical Patient Room 2 quantities remain unavailable. The [D5 record](HOSPITAL_V2_D5_RECOVERED_REQUIREMENTS.md) preserves the supplied requirements and their provenance.

On 2 December 2026 the project lead approved the revised design, including all 78 furnishing footprints and the clear companion bay, the single-bed Patient Room 2 layout, two-station reception counter, two Treatment beds, two Emergency stretchers and four straight-track privacy curtains. The straight tracks are subject to final mounting verification. Fictional branding, wayfinding, department IDs and the environmental details shown in the plan are approved. The schedules below preserve the geometry of that proposal as the approved placement reference. Individual acquisitions and implementation checkpoints have separate approval.

| Evidence | Reconciliation for current Hospital V2 |
|---|---|
| Approved Phase 6.4–6.6 plan and later as-built checks | Retain the 4 × 6 m west reception and 3.25 × 8 m east waiting reserves, open lobby overflow, independent patient access, circulation widths, room boundaries and signs reserve. Use the Phase 6.12 door mix and Phase 6.17 closures. |
| Inactive original blockout | Historical reception desk at (−4.8, −10), waiting seats around X = 4.5 and a three-piece nurse desk in the old patient wing. These were blockout cues. Their world positions and quantities belong to the older geometry. |
| Earlier unused departments | Pharmacy, Admin Records, and Cafeteria occur in the inactive reference. The active approved layout does not allocate dedicated rooms for them. Keep those functions outside this furnishing proposal unless separately approved. |
| Recovered D5 | Carry forward the specified quantities in Patient Room 1, reception and waiting, and Emergency. Patient Room 2 reuses the kit with its own arrangement. |
| Approved Phase 7.1 revision | Placement, orientation, the two Treatment beds, single-bed Patient Room 2, environmental details and signage are approved. Final technical fitting, source selection and individual acquisitions are implementation decisions. |

## Local asset inventory

The [approved Phase 7.2.3 prefab inventory](HOSPITAL_V2_PHASE_7_2_3_PREFAB_PREPARATION.md) records all 16 approved prefabs and their measured fit. Preserve the eight approved materials and 19 textures. Carry minor footprint and wall standoff checks into placement, collision and camera checks into placement and collider validation, IV transparency checks into furnished-scene review, and E16 curtain rail support and clearance checks into mounting verification. The approved Hospital V2 architecture, lighting, gameplay and existing scene content govern this work.

Scanned the Unity AssetDatabase, project files and current scene. The audit found 25 MadDuck FBXs, including 12 models relevant to furnishings, medical details or signs. The other 13 are architecture, openings, floors, ceiling parts or lighting. The wider scan found 79 model, prefab and standalone mesh paths including animation FBXs, character assets and the prepared Hospital V2 architecture. There is no dedicated furniture prefab in the project.

**Model condition.** Every row below is an imported FBX model prefab. Unity reports **URP/Lit** material slots with empty base texture assignments. Prepared furnishing prefabs and colliders await later checkpoints. The installed hospital textures cover architecture. The publisher’s loose furniture textures and Blender project were located outside Unity in Phase 7.2.1. The [recovery report](HOSPITAL_V2_PHASE_7_2_1_ASSET_RECOVERY.md) documents the exact model-to-map assignments and import plan. [MadDuck source and license](https://madduck.itch.io/modular-3d-hospital-environment)

Imported bounds are approximate world **X × Y × Z** at the asset’s saved transform, in metres. The FBX root scale of 100 is already included in these measurements. Minimum Y shows the grounding offset before normalization. Triangle counts are from the imported mesh indexes. Phase 7.2 can apply pivots, consistent scale and colliders on project variants.

| Exact Unity model path | Imported size X × Y × Z (m) | Minimum Y (m) | Triangles | URP/Lit slot with empty base map | Suitability and material work |
|---|---:|---:|---:|---|---|
| `Assets/_Ward13/HospitalPack/Models/bed.fbx` | 1.415 × 1.182 × 3.212 | -0.504 | 18,472 | `Bed` | Inpatient and treatment beds. Normalize toward 1.02 × 2.30 m footprint and about 0.9 m overall height. Pilot against the controller. Keep as a bed. |
| `Assets/_Ward13/HospitalPack/Models/bench.fbx` | 2.356 × 1.268 × 0.785 | -0.739 | 2,540 | `Chairs_tables_1` | Waiting, lounge and overflow seating. Target 2.12 × 0.63 m footprint. Check seat height and back orientation after grounding. |
| `Assets/_Ward13/HospitalPack/Models/chair.fbx` | 0.817 × 1.398 × 0.966 | -0.817 | 1,048 | `Chairs_tables_1` | Visitors and staff fallback. Target 0.54–0.56 × 0.55–0.58 m footprint. Use a neutral upholstered chair finish. A rolling staff chair can come from the workstation source if proportionally suitable. |
| `Assets/_Ward13/HospitalPack/Models/table.fbx` | 2.415 × 1.048 × 1.622 | -0.765 | 620 | `Chairs_tables_1` | Lounge and staff tables. Use as two proportioned variants. Design envelopes are 1.45 × 0.76 m for the low table and 1.57 × 0.84 m for the break table. |
| `Assets/_Ward13/HospitalPack/Models/cabinet_1.fbx` | 2.008 × 0.857 × 0.779 | -0.453 | 4,540 | `Chairs_tables_1` | Low supply casework. Use for nurse, treatment, examination, consultation, Emergency and staff. Keep door faces accessible and clear observation glazing. |
| `Assets/_Ward13/HospitalPack/Models/cabinet_2.fbx` | 1.014 × 0.654 × 0.489 | -0.323 | 1,858 | `Chairs_tables_1` | Low storage staging cabinet. Use on the south storage wall. It is low casework and has no full-height locker or shelf function. |
| `Assets/_Ward13/HospitalPack/Models/cabinet_3.fbx` | 0.651 × 0.789 × 0.540 | -0.506 | 2,708 | `Chairs_tables_1` | Bedside pedestal. Use near beds with a shelving or bedside top treatment. Plan footprint approximately 0.52 × 0.50 m. |
| `Assets/_Ward13/HospitalPack/Models/IV_Bag_holder.fbx` | 0.722 × 2.003 × 0.721 | -1.152 | 3,380 | `IV_Pole` | IV stand. Use floor support with a compact base envelope. Group with the bag only after checking hook, tube and pivot. |
| `Assets/_Ward13/HospitalPack/Models/IV_Bag.fbx` | 0.471 × 1.167 × 0.482 | -0.908 | 1,326 | `IV_bag` | IV bag and hanging detail. Use at measured hooks on the stand. Inspect individual tubing geometry and remap bag material before setting its size. |
| `Assets/_Ward13/HospitalPack/Models/wheel_chair.fbx` | 1.007 × 1.352 × 1.487 | -0.430 | 12,160 | `Wheel_chair` | Parked wheelchair. Normalize to a 0.73 × 1.08 m footprint after checking wheels and seat. Park in Emergency's interior side zone. |
| `Assets/_Ward13/HospitalPack/Models/Magazine1.fbx` | 0.192 × 0.005 × 0.265 | -0.003 | 12 | `Magazine` | Light lounge dressing. One or two copies on L3. Replace any unavailable cover with an original fictional print surface. |
| `Assets/_Ward13/HospitalPack/Models/Exit_sign.fbx` | 0.565 × 0.377 × 0.062 | -0.130 | 32 | `Exit_sign` | Sign mesh reference. Potential template for future signage. Keep the already installed south EXIT and Floor 02 signs. |

### Finishes and relevant scene assets

- Available URP/Lit palette at `Assets/_Ward13/Hospital_Assets/Hospital_V2/Materials/Glass_And_Metal/MAT_Hospital_Satin_Steel.mat`, `Assets/_Ward13/Hospital_Assets/Hospital_V2/Materials/Glass_And_Metal/MAT_Hospital_Graphite.mat` and `Assets/_Ward13/Hospital_Assets/Hospital_V2/Materials/Glass_And_Metal/MAT_Elevator_Brushed_Liner.mat`. These are installed tint-driven materials without bound base or normal maps. Use scene-specific prop material variants to preserve shared finishes. Steel and graphite suit frame hardware and monitor housings. Brushed liner is a reference finish for clean equipment trim.
- `Assets/_Ward13/Hospital_Assets/Hospital_V2/Materials/Walls/MAT_Architectural_Joint_White.mat` and `Assets/_Ward13/Hospital_Assets/Hospital_V2/Materials/Walls/MAT_Architectural_Joint_Green.mat` are tint-driven URP/Lit palette references for casework and sign accents. The approved floors stay on `Assets/_Ward13/Hospital_Assets/Hospital_V2/Materials/Floors/MAT_Hospital_White_Tile_Zones.mat` and `Assets/_Ward13/Hospital_Assets/Hospital_V2/Materials/Floors/MAT_Hospital_Green_Tile_Zones.mat`. White has its assigned albedo and normal; green has its assigned albedo.
- The approved south EXIT, Floor 02 closure sign, and elevator call button, indicator and 01/02/13 controls already live in `Assets/_Ward13/Scenes/VerticalSlice/Hospital_V2.unity`. These are scene fixtures. A reusable department sign family and public lobby directory are missing. Build those from original typography and the measured wall planes. Keep the appearance and semantics of the existing safety signs.
- `Assets/_Ward13/Prefabs/Documents/DocumentReadable.prefab` is an existing gameplay document, independent of the magazine mesh. Dressing papers and labels should use original non-interactive surfaces as a separate asset decision. The old reception and nurse desks in the scene reference hierarchy are blockout geometry.

### Missing asset report

| Priority | Missing from the local library | First requirement in this proposal |
|---|---|---|
| P1 · Reception and workstations | Two-station reception counter, nurse worktop, clinical desks, workstation displays and peripherals, directories and wayfinding | 1 reception counter and 2 computers required by D5. Six workstation sets in the full revision. Kit chairs and benches cover the recovered seating counts. |
| P1 · Patient Room 1 | Clinical patient monitor, privacy curtain and track, washbasin, fictional patient file, wall clock and waste bin | One of each. The kit covers both beds, both bedside cabinets, both IV stand-and-bag pairs, both chairs and the storage cabinet. |
| P1 · Emergency | Stretchers, patient monitors, oxygen cylinders, privacy curtain assemblies, crash cart, medical trolleys and waste bins | 2 stretchers, 2 monitors, 2 cylinders, 2 curtains, 1 crash cart, 2 trolleys and 2 bins. The kit covers the 2 IV stands, 2 cabinets and 1 wheelchair. |
| P2 · Other clinical rooms and supplies | Exam couch, generic clinic carts and patient monitor, Treatment curtain, compact diagnostics, staff lockers, open shelves, folded linens and labeled stock | 1 couch, 3 general carts outside Emergency, 2 additional clinical monitors, 1 proposed Treatment curtain, 1 exam diagnostic set, 1 locker bank and 4 shelf envelopes. |
| P3 · Materials and environmental details | Original furniture maps, clock and file variants, dispenser, wall notices, staff water cooler and mugs, plant models and wall extinguishers | Reuse one coherent set across the proposed mounting points. Use fictional labels and retain the kit magazine geometry. |

Existing local meshes cover beds, IV stands and bags, wheelchairs, benches, chairs, tables, low cabinets and one magazine. A low cabinet can fill base-casework roles after finishing. A separate functional stretcher, exam couch, tall locker and open shelf still require their own models.

## Placement controls

- Coordinates below are furniture footprint centres at the floor datum, **(X, Z)** in metres. Size is the proposed envelope in **world X × Z** after scale and yaw. “Head”, “faces” and long axis describe the required placement of the final mesh. Imported root axes vary. Align the physical fronts, wheels and feet when building variants. Furniture facing indicators in the SVG are schematic.
- Phase 6 clear frame widths remain 0.95 m for D02/D03/D09/D10/D12/D13 and 1.90 m for the active doubles, open frames and cabin threshold. The planned approach and swing reserve extends 1.5 m each side of every numbered bay, with 1.15 m half-width along single bays and 1.55 m along doubles and open frames. D01 is part of the visual arrival path and stays sealed. Stand items outside both the clear route and the door sweep during implementation.
- Current controllers are 2.00 m tall with radius 0.40 m and skin 0.05 m. The camera has a 4 m follow distance, 0.80 m shoulder offset and 0.25 m collision radius. Retain the full confirmed public corridor cross-sections. Reserve at least 1.70 m for the proposed secondary circulation lanes except where existing fixed door openings govern. Allow a targeted 2 m or larger area to turn in clinical work zones. Test views at shoulder height and while turning through doors, around drawer handles, at parked screens and near existing piers, on the stairs and inside the elevator.
- The layout contains **78 floor-footprint furnishings and one clear companion bay**. This includes the projecting wall-hung basin. Fifty of the furnishings use local models after preparation and 28 require sourced or project-authored props. Four curtain assemblies, wall accessories and tabletop items use separate schedules. See [clearance verification](#clearance-verification) for the measured limits.

## Department plan

Rows marked **D5** include recovered quantities. The project lead approved the additional Phase 7.1 placements and accessories identified as proposals in this schedule. The bounds and route widths derive from the approved layout and live anchors. “Clear” describes a reserved gameplay path measured between the drawn envelopes.

| Department and design basis | Purpose and furnishing proposal | Access and camera priorities |
|---|---|---|
| Main entrance and apron · D01 (0, −22.4), apron 6 × 3.5 m | Preserve the closed doors, EXIT sign and apron protection. Zero new floor props. | Preserve the closed exit, protected apron and open interior approach. Keep wall information inside the lobby. |
| Main lobby · (1.25, −16.75), 13.5 × 11.5 m nominal core | Arrival and orientation. G1 wall directory, zero standing lobby-centre props. | 4.15 m proposal band through the lobby, X [−0.50, 3.65]. All existing piers and their turning space remain clear. |
| Reception · (−3.25, −15), 4 × 6 m open reserve | **D5** R1 professional counter, R2/R3 staff chairs and two computers on R1. Proposed R4 staff bin and G2 fascia. | East-facing intake. Reserve a 2.10 m queue band, separate from the lobby route, plus a 1.72 m staff route behind the chairs in the open lobby. |
| Waiting · (6.125, −16), 3.25 × 8 m open reserve | **D5** two west-facing benches W1/W2. Proposed W3 companion bay and G3 marker. | Keep a 1.85 m aisle and the bay clear. Approach benches away from the nearby piers. |
| Lobby overflow · (−12.75, −19.75), 14.5 × 5.5 m | **D5** two additional benches O1/O2 along the south edge. Proposed O3 plant and G10 wall noticeboard. | Keep a 2.84 m east–west lane along Emergency and room to turn around the west pier. |
| Patient Room 1 · (−13.5, 17.75), 12.7 × 9.2 m clear | **D5** two beds, two bedside cabinets, two IV stand-and-bag pairs, two visitor chairs, one monitor, one privacy curtain, one storage cabinet, one washbasin, one fictional patient file, one clock and one bin. P11–P1C and A1–A3 identify them. Proposed A4 dispenser. | Preserve D02’s independent spur and 2.40 m approach lane. Bed heads face west, the curtain divides the bays beside the beds, and the windows and east-side turning area stay clear. |
| Patient Room 2 · (−13.5, 8.75), L-shaped, 12.7 m lower width / 9.3 m upper width by 8.3 m | **Phase 7.1 approval** P21–P25. One west-head bed in the south part of the room, one bedside cabinet, one IV pair, one visitor chair, and north-wall casework. A5 gives the room a distinct notice or print. | 2.60 m patient-room approach from D03. Keep the approved northeast notch within the separate PR1 access spur. |
| Patient lounge · (−15.25, 0.75), 9.2 × 7.3 m clear | L1–L5. Two benches, one chair, one low table, a pair of magazines on L3 and one optional corner plant. | Keep the D04 approach and 3.45 m east-side interior lane clear. Keep table edges outside the seating approach. |
| Nurse station · (−5.75, 0), 6.3 × 5.8 m clear | N1–N4. Low two-position desk with two workstations, two staff chairs, one low supply cabinet and optional paper trays on it. | Keep the 2.10 m route across D05. Low counter faces W07 and keeps patient sightlines open. Preserve the observation glass and service chase wall. |
| Treatment · (0.5, 17.75), 14.8 × 9.2 m clear | T1–T8. Two beds, two IV pairs, two clinical carts with monitors, one supply cabinet and one proposed curtain for the east bay. F3 marks a safety unit. | 3.25 m aisle from D06 in both curtain states. Keep north glazing accessible and reserve headboard space for later equipment detail. |
| Consultation · (15.25, 5), 9.2 × 7.8 m clear | C1–C5. One clinician desk with monitor, one clinician chair, two visitors' chairs and one low cabinet. | D09 remains clear. Reserve a 1.90 m turn lane along the west side and open sightlines toward W05. |
| Examination · (15.25, −3), 9.2 × 7.8 m clear | X1–X5. One exam couch, one desk with workstation, one chair, one low casework unit, one trolley and one diagnostic set. | Retain a 2.00 m west-side turn lane and clear D10. Keep floor and glass approach open at W06. |
| Emergency · (−13.5, −12), 12.7 × 9.8 m clear | **D5** E1–E16 and A6/A7. Two stretchers, two patient monitors on two medical trolleys, two IV stands, two secured oxygen cylinders, two curtains, one dedicated crash cart, one wheelchair, two cabinets and two bins. F2 marks a proposed safety unit. | Maintain 3.30 m centre access and a 2 m square turning area at each bay’s north end. Keep D11 clear. The lower rails divide the beds from the centre aisle, with access around their north ends. |
| Staff area · (11.75, −16.75), 7.3 × 11.2 m clear | S1–S8 and A8. Break table, four seats, locker bank, break cabinet, and proposed water dispenser, staff noticeboard and two mugs. | 1.70 m west bypass. Lobby access through D12 retains leaf sweep and approach. Allow locker use in its interior side zone. |
| Storage · (17.75, −16.75), 4.2 × 11.2 m clear | K1–K5. Two shelf envelopes per side, one low staging cabinet. Each 2.30 m shelf envelope can be assembled from multiple matched shelf modules. Proposed dress with 8 cartons and 4 folded linen stacks within shelves. | 2.80 m clear centre aisle and unobstructed D13 swing. Keep bulk at or below shelf faces and reserve camera turning at the doorway and aisle end. |
| Elevator lobby · (10.75, 17.75), 5.5 × 9.5 m nominal including cabin reserve | Clear floor. Keep the existing call panel and indicator. One optional shallow wall directory after signage review. | Keep D07 and the 1.90 m cabin portal in line. No seating, queuing ropes or carts here. |
| Elevator cabin · around (10.75, 19.9), 4.20 × 4.25 m clear | Clear floor, existing panels and rails. | Preserve door clearance, parked leaves, reflection probe and camera space against the rear wall. |
| Stairwell · (16.75, 17.75), 6.2 × 9.2 m clear at grade | Clear floor, stairs and landings. Reuse the Floor 02 sign. A shallow identification plaque outside D08 can join the signage review. | Preserve D08 and both flights, 2.55 m flight widths, ramps, guards, camera clearance and closed upper landing. |
| Main spine and central junction · 6.8 m spine target, 7 × 8 m open junction zone | Clear floor. G4 and adjacent G5 direct movement, with the central sign reserve kept open. | Preserve the spawn at (0, 1.10, −4) and keep the whole through route and sightline to major branches free. |
| North gallery · 3.8 m clear | G5, with short direction cues for Treatment, Elevator and Stairs. Zero standing props. | Preserve D06/D07/D08 approach space and original route across the gallery. |
| Patient approach · 4.3 m clear target, and PR1 spur · 3.2 m conservative plan width | G6 patient-wing marker. Zero standing props. | Preserve independence of D02 and D03. No carts, linen bins or screens staged in either route. |
| West cross-corridor · 3.8 m clear | G7 and optional room plaques. Zero standing props. | Keep D04 and D11 accessible from both corridor directions. |
| Clinical concourse · 5.8 m clear target | G8 and room number plaques. Zero standing props. | Preserve Consultation and Examination approaches and the north-to-south loop. |
| South clinical cross-corridor · 3.8 m clear | G9 Staff / Storage direction. Zero standing props. | Keep every D12 and D13 approach and the clinical concourse connection open. |
| Service chase · X [−10.5, −9], Z [−3, 3] | Closed service strip, zero props. | Preserve its separation from public gameplay. |

### Coordinate schedule for standing props

| ID | Department | Proposed item | Centre (X, Z) | Envelope X × Z (m) | Orientation | Source status |
|---|---|---|---|---|---|---|
| R1 | Reception | Two-station reception counter | (-3.65, -15.50) | 0.90 × 3.20 | east | Source or make |
| R2 | Reception | Staff chair A | (-4.80, -16.25) | 0.54 × 0.55 | east | Kit mesh |
| R3 | Reception | Staff chair B | (-4.80, -14.75) | 0.54 × 0.55 | east | Kit mesh |
| R4 | Reception | Waste bin | (-4.88, -17.12) | 0.34 × 0.34 | staff side | Source or make |
| W1 | Waiting | Bench A | (6.85, -17.65) | 0.63 × 2.12 | west | Kit mesh |
| W2 | Waiting | Bench B | (6.85, -15.10) | 0.63 × 2.12 | west | Kit mesh |
| W3 | Waiting | Wheelchair companion bay | (6.92, -19.55) | 1.00 × 1.35 | west | Keep clear |
| O1 | Lobby overflow | Bench A | (-16.35, -21.40) | 2.12 × 0.63 | north | Kit mesh |
| O2 | Lobby overflow | Bench B | (-12.55, -21.40) | 2.12 × 0.63 | north | Kit mesh |
| O3 | Lobby Overflow | Potted plant | (-18.48, -21.40) | 0.50 × 0.50 | public corner | Source or make |
| P1A | Patient Room 1 | Storage cabinet | (-11.90, 13.49) | 1.80 × 0.60 | north | Kit mesh |
| P1B | Patient Room 1 | Washbasin | (-13.72, 13.37) | 0.66 × 0.52 | north | Source or make |
| P1C | Patient Room 1 | Waste bin | (-14.56, 13.55) | 0.35 × 0.35 | north | Source or make |
| P11 | Patient Room 1 | Bed A | (-18.35, 20.15) | 2.30 × 1.02 | head west | Kit mesh |
| P12 | Patient Room 1 | Bed B | (-18.35, 16.40) | 2.30 × 1.02 | head west | Kit mesh |
| P13 | Patient Room 1 | Bedside cabinet A | (-19.10, 21.30) | 0.52 × 0.50 | east | Kit mesh |
| P14 | Patient Room 1 | Bedside cabinet B | (-19.10, 17.56) | 0.52 × 0.50 | east | Kit mesh |
| P15 | Patient Room 1 | IV pole and bag A | (-17.15, 19.18) | 0.65 × 0.65 | hook over bay | Kit mesh |
| P16 | Patient Room 1 | IV pole and bag B | (-17.15, 15.43) | 0.65 × 0.65 | hook over bay | Kit mesh |
| P17 | Patient Room 1 | Visitor chair A | (-12.50, 19.70) | 0.56 × 0.58 | west | Kit mesh |
| P19 | Patient Room 1 | Visitor chair B | (-12.50, 16.25) | 0.56 × 0.58 | west | Kit mesh |
| P21 | Patient Room 2 | Bed | (-18.35, 7.55) | 2.30 × 1.02 | head west | Kit mesh |
| P22 | Patient Room 2 | Bedside cabinet | (-19.05, 8.68) | 0.52 × 0.50 | east | Kit mesh |
| P23 | Patient Room 2 | IV pole and bag | (-17.13, 6.62) | 0.65 × 0.65 | hook over bay | Kit mesh |
| P24 | Patient Room 2 | Visitor chair | (-13.75, 10.85) | 0.56 × 0.58 | west | Kit mesh |
| P25 | Patient Room 2 | Low cabinet | (-16.60, 12.12) | 1.80 × 0.62 | south | Kit mesh |
| L1 | Patient Lounge | Bench A | (-19.06, 0.20) | 0.63 × 2.12 | east | Kit mesh |
| L2 | Patient Lounge | Bench B | (-19.06, 2.92) | 0.63 × 2.12 | east | Kit mesh |
| L3 | Patient Lounge | Separate low coffee table | (-16.42, 1.22) | 0.76 × 1.45 | long axis north–south | Acquire or create after authorization. Target 1.20–1.40 m wide, 0.55–0.70 m deep, 0.40–0.45 m high. |
| L4 | Patient Lounge | Chair | (-16.90, 3.68) | 0.56 × 0.58 | south | Kit mesh |
| L5 | Patient Lounge | Potted plant | (-17.95, -2.12) | 0.46 × 0.46 | interior corner | Source or make |
| N1 | Nurse Station | Two-position observation desk | (-3.47, -1.72) | 0.72 × 1.90 | faces east glazing | Source or make |
| N2 | Nurse Station | Staff chair A | (-4.46, -2.17) | 0.54 × 0.55 | east | Kit mesh |
| N3 | Nurse Station | Staff chair B | (-4.46, -1.27) | 0.54 × 0.55 | east | Kit mesh |
| N4 | Nurse Station | Supply base cabinet | (-7.37, -2.45) | 1.85 × 0.65 | north | Kit mesh |
| T1 | Treatment | Bed A | (-3.85, 19.10) | 1.02 × 2.30 | head north | Kit mesh |
| T2 | Treatment | Bed B | (5.35, 19.10) | 1.02 × 2.30 | head north | Kit mesh |
| T3 | Treatment | Clinical cart A | (-2.72, 20.20) | 0.68 × 0.55 | south | Source or make |
| T4 | Treatment | Clinical cart B | (6.47, 20.20) | 0.68 × 0.55 | south | Source or make |
| T5 | Treatment | Supply casework | (-5.63, 21.65) | 1.85 × 0.65 | south | Kit mesh |
| T6 | Treatment | IV pole and bag A | (-4.85, 18.36) | 0.65 × 0.65 | hook over bay | Kit mesh |
| T7 | Treatment | IV pole and bag B | (4.29, 18.36) | 0.65 × 0.65 | hook over bay | Kit mesh |
| C1 | Consultation | Consultation desk | (15.65, 7.10) | 1.70 × 0.82 | clinician on north | Source or make |
| C2 | Consultation | Clinician chair | (15.65, 8.21) | 0.55 × 0.55 | south | Kit mesh |
| C3 | Consultation | Visitor chair A | (15.14, 5.99) | 0.55 × 0.55 | north | Kit mesh |
| C4 | Consultation | Visitor chair B | (16.14, 5.99) | 0.55 × 0.55 | north | Kit mesh |
| C5 | Consultation | Low storage cabinet | (18.55, 1.98) | 1.75 × 0.64 | north | Kit mesh |
| X1 | Examination | Exam couch | (16.65, -0.86) | 2.05 × 0.78 | head east | Source or make |
| X2 | Examination | Clinical desk | (15.70, -5.86) | 1.50 × 0.70 | staff side north | Source or make |
| X3 | Examination | Chair or clinician stool | (15.70, -4.72) | 0.54 × 0.55 | south | Kit mesh |
| X4 | Examination | Low casework | (18.56, -6.20) | 1.75 × 0.64 | north | Kit mesh |
| X5 | Examination | Instrument trolley | (18.86, -1.66) | 0.63 × 0.55 | west | Source or make |
| E1 | Emergency | Stretcher A | (-17.24, -12.73) | 0.90 × 2.20 | head south | Source or make |
| E2 | Emergency | Stretcher B | (-10.12, -12.73) | 0.90 × 2.20 | head south | Source or make |
| E3 | Emergency | Crash cart and defibrillator | (-16.40, -15.10) | 0.90 × 0.57 | north | Source or make |
| E4 | Emergency | Medical trolley A | (-11.05, -14.73) | 0.72 × 0.57 | north | Source or make |
| E5 | Emergency | Cabinet A | (-17.24, -16.35) | 1.85 × 0.65 | north | Kit mesh |
| E6 | Emergency | Cabinet B | (-10.12, -16.35) | 1.85 × 0.65 | north | Kit mesh |
| E7 | Emergency | Parked wheelchair | (-18.78, -8.91) | 0.73 × 1.08 | south | Kit mesh |
| E9 | Emergency | Medical trolley B | (-17.42, -14.60) | 0.72 × 0.57 | north | Source or make |
| E10 | Emergency | IV stand A | (-18.07, -12.68) | 0.65 × 0.65 | hook over bay | Kit mesh |
| E11 | Emergency | IV stand B | (-9.22, -12.68) | 0.65 × 0.65 | hook over bay | Kit mesh |
| E12 | Emergency | Secured oxygen cylinder A | (-18.55, -14.35) | 0.45 × 0.45 | upright, south bay | Source or make |
| E13 | Emergency | Secured oxygen cylinder B | (-8.39, -14.35) | 0.45 × 0.45 | upright, south bay | Source or make |
| E14 | Emergency | Waste bin A | (-19.30, -15.45) | 0.38 × 0.38 | north | Source or make |
| E15 | Emergency | Waste bin B | (-7.61, -15.45) | 0.38 × 0.38 | north | Source or make |
| S1 | Staff | Break table | (11.77, -18.70) | 1.57 × 0.84 | long axis east–west | Existing table is the first candidate. Test 0.10–0.15 m outward chair adjustments during placement. Validate clearance and obtain approval for final coordinates. Use a smaller table if the trial fails. |
| S2 | Staff | Chair A | (11.20, -17.91) | 0.54 × 0.55 | south | Kit mesh |
| S3 | Staff | Chair B | (12.34, -17.91) | 0.54 × 0.55 | south | Kit mesh |
| S4 | Staff | Chair C | (11.20, -19.49) | 0.54 × 0.55 | north | Kit mesh |
| S5 | Staff | Chair D | (12.34, -19.49) | 0.54 × 0.55 | north | Kit mesh |
| S6 | Staff | Locker bank | (15.00, -18.87) | 0.56 × 2.42 | west | Source or make |
| S7 | Staff | Break cabinet | (11.77, -21.54) | 1.85 × 0.65 | north | Kit mesh |
| S8 | Staff | Water dispenser | (14.60, -21.51) | 0.42 × 0.45 | north | Source or make |
| K1 | Storage | West shelving A | (16.02, -16.09) | 0.45 × 2.30 | east | Source or make |
| K2 | Storage | West shelving B | (16.02, -19.48) | 0.45 × 2.30 | east | Source or make |
| K3 | Storage | East shelving A | (19.47, -16.09) | 0.45 × 2.30 | west | Source or make |
| K4 | Storage | East shelving B | (19.47, -19.48) | 0.45 × 2.30 | west | Source or make |
| K5 | Storage | Low staging cabinet | (17.75, -21.85) | 1.00 × 0.49 | north | Kit mesh |

### Two-station reception counter

R1 proposes one 3.20 m long × 0.90 m deep counter with two staffed positions. The public face is on the east, with chairs and staff access to the west. Place compact computers at (−3.73, −16.25) and (−3.73, −14.75), with the screens facing west toward R2/R3. Use a continuous work surface around Y = 0.75 m, a 1.08 m public fascia with concealed cable routing and a 0.76 m high lower service section about 1.05 m wide at the south end. Leave open knee space under the service point. Keep pedestal storage within the existing outer envelope and away from staff leg space.

Use smooth white solid-surface tops, satin green fascia, satin stainless accents and an understated fictional hospital wordmark. Round exposed corners and leave the public queue and staff aisle free of floor markings. During implementation, test chair pullback, screen sightlines and the staff route west around the existing pier.

### Curtain layout

The plan uses scene-local furnishing tracks and wipeable cloth. The full deployed footprint and gathered cloth are shown in the SVG. These are visual privacy fixtures. Reserve the rails at about Y = 2.63 m with short hangers to the existing ceiling. Keep the clinical floor, ceiling modules, grilles, door swings and lighting fixtures in place.

| ID | Department and status | Deployed centre (X, Z) | Deployed X × Z (m) | Gathered centre (X, Z) | Gathered X × Z (m) | Hanger coordinates (X, Z) |
|---|---|---|---|---|---|---|
| P18 | Patient Room 1 · D5 | (−17.575, 18.45) | 4.15 × 0.12 | (−19.44, 18.45) | 0.37 × 0.25 | (−19.40, 18.45), (−17.58, 18.45), (−15.75, 18.45) |
| E8 | Emergency west bay · D5 | (−16.06, −12.43) | 0.12 × 3.04 | (−16.06, −13.79) | 0.25 × 0.36 | X = −16.06, Z = −13.78, −12.43, −11.08 |
| E16 | Emergency east bay · D5 | (−11.35, −12.43) | 0.12 × 3.04 | (−11.35, −13.79) | 0.25 × 0.36 | X = −11.35, Z = −13.18, −12.23, −11.08 |
| T8 | Treatment east bay · Phase 7.1 approval | (3.48, 19.09) | 0.12 × 3.25 | (3.48, 20.54) | 0.25 × 0.36 | X = 3.48, Z = 20.51, 19.09, 17.65 |

One existing fluorescent fixture is directly above part of E16. The rail sits below it, with tested hangers clear of the fixture and grilles. E16’s south end extends 0.77 m beyond its final hanger. Confirm a suitable rail mesh and supported overhang during intake. If the selected kit needs a closer attachment, seek approval for a furnishing support detail or different track before placement.

### Signs, safety fixtures and work surfaces

Wall-marker backing points were checked against live wall colliders. G2 attaches to the proposed reception fascia. Wall plaques project approximately 0.05 m or less from the wall. Face directions indicate the intended reader side.

| ID | Sign | (X, Z) | Centre Y | Faces |
|---|---|---|---:|---|
| G1 | Lobby directory | (7.86, -14.10) | 2.20 | west |
| G2 | Reception fascia | (-3.15, -15.50) | 0.92 | east |
| G3 | Waiting marker | (7.86, -16.72) | 2.20 | west |
| G4 | Central junction map | (-4.20, 3.13) | 2.25 | north |
| G5 | North gallery directions | (4.65, 12.87) | 2.30 | south |
| G6 | Patient wing marker | (-10.05, 12.87) | 2.30 | south |
| G7 | Emergency direction | (-9.65, -6.87) | 2.30 | north |
| G8 | Clinical direction | (10.37, 1.72) | 2.30 | west |
| G9 | Staff / Storage direction | (14.56, -10.87) | 2.30 | north |
| G10 | Overflow noticeboard | (-14.40, -22.26) | 1.90 | north |

| ID | Item | Mount or surface | Status |
|---|---|---|---|
| A1 | Patient monitor | West headwall in Patient Room 1 at (−19.76, 20.15), Y 1.55 m, facing east | D5 |
| A2 | Patient file | On P13 at (−18.93, 21.49), facing bed approach. Use fictional readable artwork with no interaction component. | D5 |
| A3 | Wall clock | Patient Room 1 south wall at (−16.60, 13.18), Y 2.32 m, facing north | D5 |
| A4 | Hand-cleaning dispenser | Beside the Patient Room 1 basin at (−15.15, 13.18), Y 1.36 m, facing north | Proposal |
| A5 | Patient Room 2 notice or print | West wall at (−19.76, 9.70), Y 1.95 m, facing east | Proposal |
| A6 | Emergency monitor A | E9 west medical trolley at (−17.42, −14.60), facing the west bed | D5 |
| A7 | Emergency monitor B | E4 east medical trolley at (−11.05, −14.73), facing the east bed | D5 |
| A8 | Staff noticeboard | South staff wall at (13.18, −22.26), Y 1.82 m, facing north | Proposal |
| F1 | Extinguisher with wall ID plaque | Inside main entrance, south wall at (−3.70, −22.22), Y 1.15 m, facing north | Proposal |
| F2 | Extinguisher with wall ID plaque | Inside Emergency, north wall at (−9.65, −7.16), Y 1.15 m, facing south | Proposal |
| F3 | Extinguisher with wall ID plaque | Inside Treatment, south wall at (−5.95, 13.16), Y 1.15 m, facing north | Proposal |

- Keep wall safety units within 0.22 m of their wall surfaces, with slim brackets and readable signage above. The planned wall segments sit outside the doorway and aisle envelopes. These locations are set dressing for an in-game hospital. Retain the existing EXIT and Floor 02 signs and use separate fictional wayfinding graphics.
- In addition to R1’s two computers, place two on N1 around (−3.47, −2.14) and (−3.47, −1.31), one on C1 around (15.65, 7.15), and one on X2 around (15.70, −5.86). Use quiet status UI and local screen emission. Put the 2 Treatment monitors on T3/T4. E3’s cart carries its own defibrillator. Set the small exam diagnostic set on X4 or X5, mugs on S7, magazines on L3 and sterile supplies on existing cabinet and shelf footprints.

## Clearance verification

- The read-only Unity MCP check found no solid collider intersections across 91 samples. These cover 79 floor envelopes including the companion bay, plus deployed cloth, gathered cloth and rail volumes for four curtains. Tall selected props used their planned heights. Ten new or shifted wall backing points resolved to solid wall colliders. All 12 proposed hanger envelopes cleared the sampled fluorescent and ventilation meshes.
- The 2D check found zero furnishing overlaps with the 13 door reserves, 18 internal circulation areas or 8 primary circulation route reserves. Unity separately found the four added reservations clear of solid colliders, including the 1.72 m rear reception aisle and three 2 m turning zones. Preserve Patient Room 1’s 2.40 m approach, Emergency’s 3.30 m spine and the 1.85 m waiting aisle with its clear companion bay.
- Final mesh extents, drawer pulls, chair pullback, monitor mounting, E16’s supported end, cloth drape, actual door sweeps and third-person camera clearance are Phase 7.2 acceptance checks. The active scene stayed in Edit Mode and clean during the live checks. Gameplay and architecture remain at the Phase 6.18 checkpoint.

## Acquisition shortlist and licensing

Use existing project assets first. Recover original MadDuck furniture textures from the team’s archive when available. For equipment gaps, prefer high-quality free models with verified permissions, then author simple furnishings and accessories in house. The reception counter is a targeted custom piece sized for two staff. Paid content is a last resort subject to explicit approval. Select clinical models with believable rails, casters and controls. Each external candidate is subject to approval and intake verification.

| Need | First candidate and license | Technical and visual fit |
|---|---|---|
| Original prop texture recovery | MadDuck's `blend_file+textures.zip` through the author's pay-what-you-want page. Author permits game use and modification, restricts redistribution as assets and permits private team sharing. [Publisher and terms](https://madduck.itch.io/modular-3d-hospital-environment) | Best material match to the kit. Identify the matching UV atlas and texture channels from the original source archive if available before seeking a fresh download. The exact prop map coverage of the archive has not been verified. |
| Clean neutral fabric for linens or privacy panels | ambientCG Fabric 048, CC0. [Fabric 048](https://ambientcg.com/view?id=Fabric048) | White polyester-like PBR reference. Tint toward warm white or muted sage; use roughness-to-smoothness conversion and restrained normal strength. It supplies a surface finish rather than the privacy screen mesh. |
| Two Emergency stretchers | Hospital Stretcher Trolley by UsmanAzhar2256, listed as free CC Attribution. [Creator listing](https://sketchfab.com/3d-models/hospital-stretcher-trolley-edfeb93b201b4c8da2c7a4fb5dea090c) | Listed at 2.2k tris with base-centred pivot and PNG texture. Verify E1/E2 fit. Vinish.Dev’s 23.5k-tri CC BY 4.0 stretcher provides a more detailed 0.75 × 2.09 × 1.61 m alternative within the tested envelope. [Alternative creator listing](https://vinish.dev/free-3d-models/hospital-room#all-12-models) |
| Exam couch | Examination Couch by Vinish.Dev, CC BY 4.0. [Creator listing](https://vinish.dev/free-3d-models/medical-equipment#all-12-models) | 5.3k tris and 1.87 × 0.80 × 1.14 m. Its listed width exceeds the planned X1 envelope by 2 cm. Check whether the side step can be repositioned in the source before choosing it. The free CC Attribution INGSOC1984 couch is a fallback pending dimensions. [Alternative creator listing](https://sketchfab.com/3d-models/medical-examination-bed-game-ready-asset-6e27dde82d9c4af5b0b3fd03ce01ae58) |
| Five general clinical trolleys and carts | Medical Cart by NicolasVB, listed as free CC Attribution. [Creator listing](https://sketchfab.com/3d-models/medical-cart-2a0a574f9e374702af8c415fce296f45) | Listed at 17.8k tris. Check fit, tabletop capacity, map separation and caster scale. Keep a distinct dedicated crash cart at E3 and use lightweight variants for repeated general trolleys. |
| Six workstations | Computer Desk by CR!STALLL, listed as free CC Attribution. [Creator listing](https://sketchfab.com/3d-models/computer-desk-ff0674f66e11462e8b3417dee2b58ac9) | Listing describes a 12.5k-tri PBR set with separately usable monitor, keyboard and mouse assets. Use selected parts and unbranded screens. Two sets are required at reception. |
| Open shelves | Metal shelf rack by Logan S., listed as free CC Attribution. [Creator listing](https://sketchfab.com/3d-models/metal-shelf-rack-fb263bf1610848a29e3a53fc443b7f6a) | Listed at 2.5k tris with 1k maps. Fit modules into K1–K4. Use a clean painted-metal finish. Confirm rights to any third-party texture inputs referenced by the uploader before sharing. |
| Five patient monitors and dedicated crash cart | Patient Monitor and Crash Cart by Vinish.Dev, CC BY 4.0. [Creator listing](https://vinish.dev/free-3d-models/hospital-room#all-12-models) | Each assembly is about 30k tris. Use the monitor as a named submesh on trolleys and headwall. The 0.87 × 0.55 × 1.63 m crash cart fits the expanded 0.90 × 0.57 m E3 floor envelope. Keep its integrated defibrillator and evaluate the extra attached oxygen bottle separately from the two required standalone cylinders. |
| Two standalone oxygen cylinders | Innerscene small E cylinder on a cart, CC0. [Creator listing](https://www.innerscene.com/tools/library/3d-parts/oxygen-cylinder-small-e-size-on-a-cart-c24c078e) | Listed at 0.198 × 0.216 × 0.909 m, generic finish and GLB materials. Verify pivot and mesh condition. Park secured and upright within E12/E13. |
| Four clinical privacy curtains | Privacy Curtain by Vinish.Dev, CC BY 4.0. [Creator listing](https://vinish.dev/free-3d-models/hospital-room#all-12-models) | 23.4k tris with a 2.40 × 2.00 m L-track. Evaluate the cloth component and build simple straight rails for the four measured layouts. Check cloth folds, light clearance and gathered versus deployed bounds. |
| Washbasin | Wall Mounted Basin by Vinish.Dev, CC BY 4.0. [Creator listing](https://vinish.dev/free-3d-models/bathroom-fixtures#all-12-models) | About 20k tris, 0.50 × 0.45 × 0.58 m. Fits P1B’s footprint. Use clean ceramic and satin hardware. Review clinical suitability of the domestic tap style and towel bar before selecting. |
| Wall fire extinguishers | Korean Fire Extinguisher 01 by UM JOORIN on Poly Haven, CC0. [Publisher listing](https://polyhaven.com/a/korean_fire_extinguisher_01) | Detailed hose and gauge. Clean wear and localize labels with fictional safety graphics. Validate bracket, dimensional fit and texture resolution. |
| Simple furniture, accessories and supply sets | Team-author with project-owned art or reuse an approved free model. For signs, `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset` provides an existing font with its OFL text at `Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt`. | Build the measured reception counter and simple desks. Reuse existing cabinets and magazine. Make bins, clocks, notices, files, dispensers, staff mugs, packaging and small accessories in one style. Use a clean, detailed free model for plants, lockers or water dispenser if it fits and saves work. |
| Paid fallback for lockers, carts and clean clinical props | Hospital Clean/Horror Props Pack by ML MM Craft Lab, paid under the store’s standard EULA. [Publisher’s Unity listing](https://assetstore.unity.com/packages/3d/props/interior/hospital-clean-horror-props-pack-modular-environment-urp-hdrp-400764) · [Unity Asset Store terms](https://unity.com/legal/as-terms) | Publisher lists Unity 6000.4 URP and suitable clinical props. Consider only remaining gaps and only with explicit approval. Review license coverage, actual prefab bounds and shader dependencies. |

For CC Attribution candidates, record author, asset URL, license version and changes in the asset record and game credits when acquired. Some listings expose only the license family, so verify the specific version and any bundled materials on intake. For approved GLB candidates, prefer offline conversion to FBX and validate the URP materials, scale and pivots.

### Repository visibility and redistribution

On 2 December 2026, the authenticated GitHub repository API for `abid12572/Ward13` returned `private: true` and `visibility: private`. The Git index already contains 70 paths under `Assets/_Ward13/HospitalPack`, including Unity metadata and imported source files. MadDuck allows private sharing within the development team and restricts redistribution of the asset files, including modified versions. Review collaborator scope and obtain permission or supply a game build or source-free project copy for academic review if editable files would leave the team. A public repo, archive, fork, or release containing raw assets would raise the same issue. [GitHub repository](https://github.com/abid12572/Ward13) · [MadDuck license](https://madduck.itch.io/modular-3d-hospital-environment)

For any future Asset Store content, check the applicable grant, team entitlements and source sharing before acquisition. For CC BY content, include attribution and changes when sharing. CC0 reduces source redistribution constraints when the publisher controls all included content. Keep accessible credit and source records for each acquisition. [Unity licensing FAQ](https://assetstore.unity.com/browse/eula-faq) · [Creative Commons attribution guidance](https://creativecommons.org/licenses/by/4.0/)

## Visual quality and implementation order

Model a functioning normal hospital with warm-white solids, muted green, limited neutral upholstery, clean stainless hardware, folded fabric and legible, fictional wayfinding. Use patient monitors, linens and organized stock to distinguish the clinical rooms. Keep surfaces professionally maintained and preserve the existing hospital-versus-Ward 13 distinction. A few designed items with readable proportions carry more of the environment than dense decoration.

| Checkpoint | Scope |
|---|---|
| 7.2.1 | Existing asset and texture recovery. Verify maps and source rights, document the assignments and proposed folders. |
| 7.2.2 | Furniture materials and visual quality. Import the approved map subset and validate clean URP materials in isolation after approval. |
| 7.2.3 | Reusable furniture prefab preparation. Complete and approved, including the final review. |
| 7.2.4 | Missing Asset Acquisition. Next checkpoint, pending implementation authorization. |
| 7.2.5 | Custom furniture and accessories. Build the reception counter, signs and other approved in-house pieces. |
| 7.2.6 | Asset optimization and collision setup. Check shared materials, appropriate LODs and conservative prop collision. |
| 7.2.7 | Final asset library review before furnishing scene placement. |

Later placement should follow the public route, then patient and clinical rooms, with measured door, curtain, and camera clearance. Use the existing Character Selection flow for all three characters, exercise the ten operable doors, verify the EXIT and Floor 02 closures, cross D08, and check the stairs and elevator. Judge visual quality and performance on the dedicated-GPU laptop.

## Decisions for project lead approval

1. Approve Phase 7.2.2 and the recommended local import subset before Unity asset preparation begins.
2. Verify E16’s mounting and 0.77 m end overhang against the selected track. Review a revised hanger detail if the selected kit requires it.
3. Approve missing-asset sources and downloads individually. Review any paid fallback separately. Confirm editable-file permissions for academic submission before sharing third-party source assets outside the development team.

