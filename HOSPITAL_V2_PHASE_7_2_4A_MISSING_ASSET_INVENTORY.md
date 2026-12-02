# Hospital V2 Phase 7.2.4A missing asset inventory

**Phase 7.2.4A complete and officially approved.** Phase 7.2.4B is next, authorized for external asset research and candidate identification only. The inventory covers every quantified D5 requirement. The diagnostic set is defined, with host fit, E16 support and the S1 seating trial still to verify.

[Coverage overlay](HOSPITAL_V2_PHASE_7_2_4A_COVERAGE.svg) · [Approved placement and mounting schedule](HOSPITAL_V2_FURNISHING_PLAN.md) · [Approved furnishing layout](HOSPITAL_V2_FURNISHING_LAYOUT.svg)

**Implementation cross-reference.** [Phase 7.2.5](HOSPITAL_V2_PHASE_7_2_5_CUSTOM_FURNITURE.md) supplies the custom D01, D03, D08 and E01–E19 families for review and the minor D10 refinements. The original audit counts below record the approved checkpoint. Later decisions accept the adapted D04 cart, keep X4 as the diagnostic host and retain X5 as a trolley. The original placement schedule continues to govern installation.

## Checkpoint and evidence

- `ward13_ai_development` started clean. HEAD, remote-tracking ref and directly queried GitHub branch all matched `7fab98c010c03cb49cd91f68a02133e5383ab324` (approved Phase 7.2.3).
- Unity MCP verified Hospital V2 clean, active and in Edit Mode, with 16 furnishing prefabs, eight materials and 19 textures. Scene contents match the checkpoint. The live asset scan returned 107 project model, prefab and non-TMP asset paths under Assets. Character/animation models, gameplay prefabs, blockout meshes and settings were screened separately from the furnishing library.
- Reviewed AGENTS.md, PROJECT_CONTEXT.md, Team_Notes.txt, DEVELOPMENT_PROGRESS.md, HOSPITAL_V2_LAYOUT.md, the architectural and furnishing SVGs, recovered D5, the Phase 7.2.1–7.2.3 reports and THIRD_PARTY_ASSETS.md. Compared local and retained branch history for design files. The recovered D3 table and later D-series geometry approvals are available. A complete original D2–D8 design set and the original Patient Room 2 quantity sheet were unavailable. The recovered D5 extract and the later approved single-bed layout govern those requirements.
- The authorized local source tree still contains 25 FBXs, the unpacked Blender project and standard/alternate texture trees. Phase 7.2.1 identified the original seven furnishing map families; Phase 7.2.2 prepared the runtime subset and fictional magazine cover. Source copies provide recovery insurance and no extra confirmed furnishing coverage.

## Counting and classification

An approved requirement here is a furnishing placement or explicitly scheduled mounted/tabletop item. The 104 mapped IDs include one clear reserve W3, yielding 103 mapped placements. Add six workstations, two Treatment monitors, one diagnostic set, two magazines, two mugs, eight cartons and four folded stacks for **128 scheduled requirements**. The D5 IV bag/stand pairs, curtain/rail and crash-cart/defibrillator count as placed assemblies. Mounting parts are tracked as child dependencies and excluded from the placement total. Local approved prefabs are visual-ready with collider and placement validation pending. Scores are procurement routes, not approval to source.

| Summary | Count |
|---|---:|
| Scheduled approved furnishing requirements including dressing quantities in the approved plan | 128 |
| Existing approved prefab types | 16 |
| Requirements covered by existing approved prefab types, including conditional S1 and two magazines | 51 |
| Standalone recoverable types that close an open requirement | 0 |
| Remaining scheduled furnishing requirements | 77 |
| Unique missing requirement families | 29 |
| External sourcing families, including D10 | 10 |
| Custom construction candidates by type | 19 |
| Undefined asset requirement families | 0 |
| Conditional fallback assets | 1 |
| Optional unscheduled enhancements | 4 |
| Pending physical and artwork validation topics listed below | 5 |

A = approved prefab. B = existing model needing preparation. C = recoverable source. D = external route. E = custom route. F = deferred optional addition. Historical G01 is now D10. D10 counts once as a scheduled requirement and contains three distinct instrument props. B and C provide supporting resources. D and E identify the primary route for each family. The register totals 84 delivery units including four curtain rails and three safety plaques integrated at existing positions. Subtract those seven dependencies to get 77 gaps. Locker and shelving rows count reusable design families and placed runs rather than repeated shelf parts.

## Complete relevant existing inventory

Paths relative to `Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/`. Source names are in `Assets/_Ward13/HospitalPack/Models/`. Bounds are normalized X × Y × Z in metres.

| Approved prefab | Source | Bounds |
|---|---|---|
| `Prefabs/Clinical/PF_Hospital_Bed.prefab` | bed | (1.005, 0.839, 2.281) |
| `Prefabs/Seating/PF_Waiting_Bench.prefab` | bench | (1.885, 1.015, 0.628) |
| `Prefabs/Seating/PF_Visitor_Chair.prefab` | chair | (0.507, 0.867, 0.599) |
| `Prefabs/Tables/PF_Table.prefab` | table | (1.690, 0.733, 1.136) |
| `Prefabs/Cabinets/PF_Cabinet_01_Warm.prefab` | cabinet_1 | (1.667, 0.712, 0.647) |
| `Prefabs/Cabinets/PF_Cabinet_01_Clinical.prefab` | cabinet_1 | (1.667, 0.712, 0.647) |
| `Prefabs/Cabinets/PF_Cabinet_02_Warm.prefab` | cabinet_2 | (0.984, 0.634, 0.475) |
| `Prefabs/Cabinets/PF_Cabinet_02_Clinical.prefab` | cabinet_2 | (0.984, 0.634, 0.475) |
| `Prefabs/Cabinets/PF_Cabinet_03_Warm.prefab` | cabinet_3 | (0.521, 0.631, 0.432) |
| `Prefabs/Cabinets/PF_Cabinet_03_Clinical.prefab` | cabinet_3 | (0.521, 0.631, 0.432) |
| `Prefabs/Clinical/PF_IV_Pole.prefab` | IV_Bag_holder | (0.642, 1.782, 0.641) |
| `Prefabs/Clinical/PF_IV_Bag.prefab` | IV_Bag | (0.364, 0.887, 0.162) |
| `Prefabs/Clinical/PF_Wheelchair.prefab` | wheel_chair | (0.725, 0.973, 1.071) |
| `Prefabs/Accessories/PF_Magazine_QuietGarden.prefab` | Magazine1 | (0.192, 0.005, 0.265) |
| `Prefabs/Signage/PF_Exit_Sign.prefab` | Exit_sign | (0.565, 0.377, 0.062) |
| `Prefabs/Clinical/PF_IV_Pole_With_Bag.prefab` | Nested pole and bag | (0.642, 1.782, 0.641) |

- **A and installed:** Approved furniture wrappers link raw FBXs and the eight verified materials, with 19 textures. The raw furnishing models are bed, bench, chair, table, three cabinets, IV pole, IV bag, wheelchair, magazine and EXIT. Prepared EXIT is spare coverage. Live scene objects already include south EXIT, Floor 02 plate and closure, elevator call button and indicator, stair guards, ventilation and apron protection. The cabin control/depth and rail records remain part of the approved architecture. Existing signs and architecture are independent from furnishing placements.
- **B supporting:** Architectural prefab families include wall/corner/pillar, single and double frame and door, window, ceiling and light. Project-authored scene meshes include return grilles, bay seals and floor zones. These support installation context. None supplies missing medical props. `Assets/_Ward13/Prefabs/Documents/DocumentReadable.prefab` provides a document precedent but carries gameplay behaviour. The furnishing file should be static and fictional. The local font `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset` and OFL notice support signage. Reuse material design from the satin steel, graphite, architectural joint white/green and approved cabinet/laminate palette on new assets through suitable separate variants.
- **C supporting:** The original local Blender and texture source can restore related source maps. The original magazine cover has unresolved artwork rights and the approved original Quiet Garden replaces it. The local FBX directory has the same 25 models already identified, with no extra monitor, exam couch, cart, curtain or cylinder. The inactive blockout supplies historical architecture and placeholders, not approved furnishing meshes.
- Character/animation assets and door/key/document/horror gameplay prefabs remain outside furnishing acquisition. No verified existing model fills the ten D-family gaps. The approved bed configuration remains reserved for its scheduled uses.

## Room and functional-area requirements

The quantity of a row is the number of listed IDs unless explicitly multiplied. The linked approved standing schedule gives exact coordinates, world-axis envelopes and orientation for all floor/mount footprints; its curtain and signs tables provide exact scheduled hangers, wall heights and deployed/gathered dimensions. The register below carries the acquisition maxima and recommendations for unresolved sizes.

| Area | Coverage, IDs and dependencies | Placement and clearance |
|---|---|---|
| Main entrance / apron | F1 → D09 + E11; retain installed EXIT, D01 closure and apron guards | Wall projection ≤0.22 m. Keep approach open. |
| Main lobby, reception, waiting and overflow | R1 → E01; R2/R3 → A chair; R4 → E07; 2 D01; W1/W2/O1/O2 → A benches; O3 → E13; G1–G3 → E11; G10 → E12. W3 is a clear bay | Maintain 2.10 m queue and 1.72 m staff route, 1.85 m waiting aisle, 2.84 m overflow lane and 4.15 m lobby route. Check chair withdrawal and pier turns. |
| Patient Room 1 | P11/P12 beds, P13/P14 clinical bedside, P15/P16 assembled IV, P17/P19 chairs, P1A clinical casework → A; P1B/E06, P1C/E07, P18/D08+E05, A1/D06, A2/E09, A3/E08, A4/E10 | Monitor wall mount; file on P13; basin/dispenser wall backing. Check D02 spur, 2.40 m approach, bed turns and cupboard standoff. |
| Patient Room 2 | P21 bed, P22 bedside cabinet, P23 IV assembly, P24 chair, P25 clinical cabinet → A; A5/E12 | Preserve D03 2.60 m approach and PR1 notch. Single-bed revised approval governs. |
| Patient Lounge | L1/L2 benches, L4 chair, two Quiet Garden magazines → A; L3/E04, L5/E13 | D04 and 3.45 m interior lane. Magazines require L3. Face benches as scheduled. |
| Nurse Station | N2/N3 chairs, N4 clinical casework → A; N1/E02 + 2 D01 | Low desk faces W07; preserve D05 and 2.10 m route. Paper trays optional. |
| Treatment | T1/T2 beds, T5 cabinet, T6/T7 assembled IV → A; T3/T4/D04 with two D06; T8/D08+E05; F3/D09+E11 | Preserve D06 and 3.25 m aisle in both curtain states. Verify north glazing, monitor brackets and ceiling hangers. |
| Consultation | C2–C4 chairs and C5 warm casework → A; C1/E03 + one D01 | D09 and 1.90 m turn lane. Chair pullback and cabinet depth need verification. |
| Examination | X3 chair and X4 clinical casework → A; X1/D03, X2/E03 + one D01, X5/D04, and D10 diagnostic set (historical G01) | Keep doorway D10, W06 and the 2.00 m turn lane. Prefer X5 for the diagnostic set, with X4 as fallback after usable surface verification. Verify couch step clearance. |
| Emergency | E1/E2/D02; E3/D05; E4/E9/D04; E5/E6 cabinets, E7 wheelchair and E10/E11 poles → A; E8/E16/D08+E05; E12/E13/D07; E14/E15/E07; A6/A7/D06 and F2/D09+E11 | Preserve 3.30 m centre and two 2 m turns. Mount monitors on trolleys. E16 overhang about 0.77 m and existing fluorescent above. |
| Staff | S1 table candidate, S2–S5 chairs and S7 warm cabinet → A; S6/E14; S8/E16; A8/E12; two E17 mugs on S7 | D12, 1.70 m bypass and locker operation. S1 remains conditional on chair trial. |
| Storage | K1–K4/E15; K5 warm stage cabinet → A; eight E18 cartons and four E19 folded stacks | Maintain 2.80 m centre and D13 swing. Dressing stays within shelf faces. |
| Main spine / central junction / north gallery | G4/G5 → E11. No floor placements. | Keep spawn, routes and sightlines clear. North gallery retains 3.80 m. |
| Patient wing, patient approach and PR1 spur | G6/E11. Rooms separately listed; no corridor props. | Preserve D02 and D03, 4.30 m patient approach and 3.20 m spur reserves. |
| Clinical wing and concourse / west and south cross-corridors | G7–G9/E11. Room plaques beyond the scheduled signs remain optional. | Protect 5.80 m concourse and both 3.80 m cross-corridors. |
| Stairwell | Installed Floor 02 sign, guardrails and upper closure. Optional D08 plaque only. | Keep 2.55 m flights, landings and camera clearance free. |
| Elevator lobby and cabin | Installed call panel, indicator, cabin panel, rails and parked leaves. Optional shallow directory. | Retain D07 and 1.90 m portal. Zero floor props. |
| Service chase | Closed strip. Zero assets. | Keep separated from public gameplay. |

## Approved requirement coverage matrix

### Recovered D5 completeness

| D5 area | Recovered requirement → approved positions |
|---|---|
| Patient Room 1 | 2 beds P11/P12; 2 bedside cabinets P13/P14; 2 IV stand/bag pairs P15/P16; 2 chairs P17/P19; 1 monitor A1; 1 curtain P18; 1 storage cabinet P1A; 1 basin P1B; 1 file A2; 1 clock A3; 1 bin P1C. |
| Reception and lobby | 1 two-station counter R1; 2 computers on R1; 2 staff chairs R2/R3; 4 benches W1/W2/O1/O2. |
| Emergency | 2 stretchers E1/E2; 2 monitors A6/A7; 2 stands E10/E11; 2 oxygen cylinders E12/E13; 2 curtains E8/E16; 1 crash cart E3; 1 wheelchair E7; 2 trolleys E4/E9; 2 cabinets E5/E6; 2 bins E14/E15. |
| Patient Room 2 | Exact historical quantities unrecovered. Retain approved single-bed plan P21–P25 and A5. |

### A coverage by prepared asset

| Prepared asset | Scheduled IDs and instances |
|---|---|
| PF_Visitor_Chair | 16 · R2, R3, P17, P19, P24, L4, N2, N3, C2, C3, C4, X3, S2, S3, S4, S5 |
| PF_Waiting_Bench | 6 · W1, W2, O1, O2, L1, L2 |
| PF_Cabinet_01_Clinical | 7 · P1A, P25, N4, T5, X4, E5, E6 |
| PF_Hospital_Bed | 5 · P11, P12, P21, T1, T2 |
| PF_Cabinet_03_Clinical | 3 · P13, P14, P22 |
| PF_IV_Pole_With_Bag | 5 · P15, P16, P23, T6, T7 |
| PF_Cabinet_01_Warm | 2 · C5, S7 |
| PF_Wheelchair | 1 · E7 |
| PF_IV_Pole | 2 · E10, E11 |
| PF_Table | 1 · S1 |
| PF_Cabinet_02_Warm | 1 · K5 |
| PF_Magazine_QuietGarden | 2 · on L3 after coffee table intake |
| PF_IV_Bag and PF_Exit_Sign | 0 separate placements. Bag used by five nested assemblies, and the approved installed EXIT remains. |

## Consolidated missing asset register

D = external research and licensed candidate identification during 7.2.4B. E = custom or modular in 7.2.5. Asset IDs in this register are separate from doorway IDs. Target sizes are width × height × depth in metres. Unless explicitly labelled approved, they are candidate dimensions. Floor maxima are approved world X × Z envelopes. Check host surfaces, mounts, footprints and assembly compatibility during candidate evaluation. Fixtures are visual static props at this stage. Priority P1 is essential, P2 room identity, P3 dressing and P4 optional. Each row carries the model family and instance count.

| ID / priority | Asset family | Placement IDs | Unique / placed | Target W × H × D | Approved maximum or dependency | Orientation and mounting | Reason, finish and reuse path |
|---|---|---|---:|---|---|---|---|
| D01 / P1 | Workstation set | R1.work×2, N1.work×2, C1.work, X2.work | 1 / 6 | Suggested .50 × .42 × .32 each; verify surfaces | No standalone approved footprint; verify host surface | Tabletop; face staff, leave desk work area | Neutral monitor, keyboard and mouse; reusable modular set |
| D02 / P1 | Stretcher | E1, E2 | 1 / 2 | Suggested .82 × 1.35 × 2.10 | E1 0.90 × 2.20; E2 0.90 × 2.20 | Floor; head south; verify rails and wheel base | Clean mattress, rails and caster silhouettes; staffed bay spacing |
| D03 / P1 | Exam couch | X1 | 1 / 1 | Suggested .74 × .85 × 1.95 | X1 2.05 × 0.78 | Floor; head east; verify step clearance | Clean upholstered couch with distinct raised section |
| D04 / P1 | Medical trolley family | T3, T4, X5, E4, E9 | 1 / 5 | Suggested .53 × .90 × .50; measure attachments | T3 0.68 × 0.55; T4 0.68 × 0.55; X5 0.63 × 0.55; E4 0.72 × 0.57; E9 0.72 × 0.57 | Floor; T south, X5 west, E north; monitor or diagnostic support | Stainless or powder-coated trolley with casters; reuse one narrow base |
| D05 / P1 | Crash cart and defibrillator | E3 | 1 / 1 | Suggested .85 × 1.55 × .53 incl equipment | E3 0.90 × 0.57 | Floor; north; dedicated crash-cart assembly | Clean cart with drawer fronts and visible defibrillator; integrated or separate submesh; one placed assembly |
| D06 / P1 | Patient monitor | A1, A6, A7, T3.monitor, T4.monitor | 1 / 5 | Suggested .33 × .26 × .18 head unit; verify | No standalone approved footprint; verify host surface | A1 wall east at Y 1.55; others on trolleys toward beds | Clean housing, subdued fictional display; one head with two mounts |
| D07 / P1 | Medical oxygen cylinder | E12, E13 | 1 / 2 | Suggested .28 × .95 × .28 incl secure base | E12 0.45 × 0.45; E13 0.45 × 0.45 | Floor upright; south of bays | Clean painted tank, regulator and stable holder; static prop |
| D08 / P1 | Privacy curtain cloth | P18, E8, E16, T8 | 1 / 4 | Width per track; suggested drop 2.20–2.38; verify hem and thickness | P18 4.15 × 0.12 deployed; .37 × .25 gathered; E8 .12 × 3.04 deployed; .25 × .36 gathered; E16 .12 × 3.04 deployed; .25 × .36 gathered; T8 .12 × 3.25 deployed; .25 × .36 gathered | Hang on E05 rails; gather as scheduled; deploy along X in P18 and Z for others | Wipeable muted textile, lightweight folds, mostly opaque; reuse modular cloth sections |
| D09 / P2 | Extinguisher and bracket | F1, F2, F3 | 1 / 3 | Suggested .22 × .50 × .18; ≤.22 from wall | Projection ≤0.22 m; width and height verify | Wall at Y 1.15; north/south/north; E11 ID plaque | Maintained red steel, hose and bracket; visual safety accessory |
| E01 / P1 | Reception counter | R1 | 1 / 1 | Target local 3.20 × 1.08 × .90; documented worktop Y .75 and service section .76 | R1 0.90 × 3.20 | Floor; east public face, west staff side; supports two D01 and G2 | Author to match two-station millwork, cable routing, knee clearance and rounded edges |
| E02 / P1 | Nurse observation desk | N1 | 1 / 1 | Suggested local 1.85 × .75 × .68; verify glazing sightline | N1 0.72 × 1.90 | Floor facing east glazing; supports two D01 | Adapt counter materials and modules to low observation profile; separate envelope |
| E03 / P2 | Clinical desk family | C1, X2 | 1 / 2 | Suggested 1.45 × .74 × .68; verify chair knee room | C1 1.70 × 0.82; X2 1.50 × 0.70 | Floor; staff north on both; D01 on work surface | Author shared plain casework and two fitting widths if needed |
| E04 / P1 | Lounge coffee table | L3 | 1 / 1 | Approved recommendation 1.20–1.40 × .40–.45 × .55–.70 | L3 0.76 × 1.45 | Floor; long axis north–south; holds two magazines | Light wood laminate, rounded edges and simple legs; small custom mesh is efficient |
| E05 / P1 | Straight curtain rail and hangers | P18.rail, E8.rail, E16.rail, T8.rail | 1 / 4 | Lengths 4.15, 3.04, 3.04, 3.25; suggested section .04 × .04 | P18 4.15 × 0.12 deployed; .37 × .25 gathered; E8 .12 × 3.04 deployed; .25 × .36 gathered; E16 .12 × 3.04 deployed; .25 × .36 gathered; T8 .12 × 3.25 deployed; .25 × .36 gathered | Ceiling hangers; rail Y≈2.63; E16 support hold | Modular satin metal rail and repeated hangers; paired with D08 |
| E06 / P1 | Wall washbasin | P1B | 1 / 1 | Suggested .58 × .33 × .46; verify rim height and trap | P1B 0.66 × 0.52 | Wall projecting north; use existing backing | Simple rounded white basin and compact satin tap; no plumbing interaction |
| E07 / P1 | Waste bin family | R4, P1C, E14, E15 | 1 / 4 | Suggested .30 × .53 × .30; fit smallest .34 square | R4 0.34 × 0.34; P1C 0.35 × 0.35; E14 0.38 × 0.38; E15 0.38 × 0.38 | Floor; R4 staff side, others north | Clean polymer with lid, size or label variants; reuse one mesh |
| E08 / P1 | Wall clock | A3 | 1 / 1 | Suggested .30 × .30 × .045; verify projection | No standalone approved footprint; verify host surface | Wall south PR1 facing north, centre Y 2.32 | Custom readable dial and simple hand mesh; static |
| E09 / P1 | Patient file | A2 | 1 / 1 | Suggested .23 × .018 × .31 | No standalone approved footprint; verify host surface | On P13 top; face bed approach | Original fictional file texture and low-poly folder. Existing readable document is a gameplay prefab; do not put its interaction on this prop |
| E10 / P2 | Hand-cleaning dispenser | A4 | 1 / 1 | Suggested .12 × .25 × .10; verify wall | No standalone approved footprint; verify host surface | Wall next to P1B, Y 1.36, faces north | White polymer, labelled window and simple nozzle |
| E11 / P2 | Wayfinding and safety graphic kit | G1, G2, G3, G4, G5, G6, G7, G8, G9, F1.plaque, F2.plaque, F3.plaque | 1 / 12 | Suggested .25–.80 × .12–.55 × .02–.05; sizes vary; verify | Projection ≈0.05 m per wall plaques; plan width and height verify | Wall per sign schedule; G2 on fascia; plaques above D09 units | One reusable board/profile with fictional graphics atlas; reuse local Liberation Sans SDF or project-owned art |
| E12 / P3 | Noticeboard or print family | G10, A5, A8 | 1 / 3 | Suggested .55 × .40 × .03; verify | No standalone approved footprint; verify host surface | Wall; G10 and A8 north, A5 east | Thin framed print or board with original graphics; reuse one backing profile |
| E13 / P3 | Potted plant | O3, L5 | 1 / 2 | Suggested .40 × .95 × .40 incl foliage | O3 0.50 × 0.50; L5 0.46 × 0.46 | Floor corners; align foliage within full footprint | Clean matte planter and simple broad leaves; optional dressing in earlier prose, placements approved |
| E14 / P2 | Staff locker bank | S6 | 1 / 1 | Suggested local 2.30 × 1.85 × .50 | S6 0.56 × 2.42 | Floor against wall; faces west; reserve access | Reusable locker bay modules and muted powder-coated finish; static doors |
| E15 / P2 | Storage shelf assembly | K1, K2, K3, K4 | 1 / 4 | Suggested local 2.20 × 1.85 × .40 per run | K1 0.45 × 2.30; K2 0.45 × 2.30; K3 0.45 × 2.30; K4 0.45 × 2.30 | Floor; west units face east, east units face west | Bolt-together metal profile and shared shelf module; shelves must support dressing |
| E16 / P3 | Staff water dispenser | S8 | 1 / 1 | Suggested .36 × 1.13 × .39 | S8 0.42 × 0.45 | Floor; faces north | Simple white appliance shell and blue/neutral tap. Keep water surface opaque or restrained |
| E17 / P3 | Mug | S7.mug×2 | 1 / 2 | Suggested .10 × .10 × .08 | No standalone approved footprint; verify host surface | On S7 cabinet; stable base | Simple ceramic mesh shared between mugs |
| E18 / P3 | Supply carton | K1–K4.carton×8 | 1 / 8 | Suggested .30 × .20 × .25; verify shelf pitch | No standalone approved footprint; verify host surface | Shelf interior; labels face aisle; avoid overhang | One carton mesh and fictional label variants |
| E19 / P3 | Folded linen stack | K1–K4.linen×4 | 1 / 4 | Suggested .32 × .18 × .25; verify shelf pitch | No standalone approved footprint; verify host surface | Shelf interior; stable footprint | Few muted cloth layers with shared plaster-neutral fabric palette |
| D10 / P2 (formerly G01) | General examination diagnostic set | X5.diagnostic preferred; X4.diagnostic fallback | 3 instruments / 1 set | Verify candidate bounds | No standalone approved footprint; verify usable host surface and full assembled footprint | Tabletop on X5 if usable; X4 fallback. Check cuff and tubing against trolley edge and access. | Digital blood pressure monitor with cuff, stethoscope and fingertip pulse oximeter. Static, decorative props. |

D-class furnishings use detailed but economical silhouettes that would take more modelling time than the small custom variants. Compare a licensed source against mesh bounds, separate parts and compatibility before accepting it. E classes favor modular or simple bespoke geometry to match approved footprints. Use the D and E descriptions as the appearance test. For D05 the defibrillator may be a separate included mesh; one crash cart assembly is the intake unit. For E05, a matching rail, hanger and end support can share one modular authored set. For E15, four placed shelf runs can share one configurable shelving model. Verify tabletop depths and lighting where source dimensions are unavailable.

## Intake and optimization criteria

These are preliminary per-family targets for 8 GB RAM / Intel UHD 620 development hardware. The vertical slice remains clean, maintained, and URP compatible. Preserve the approved 4K shared furniture atlas. Verify target laptop performance when Phase 7.2.6 can profile the occupied scene.

| Category | Triangle and texture targets | Slots, alpha, collider and LOD |
|---|---|---|
| Clinical furniture and rolling equipment | 2k–12k tris for couch, stretcher and cart; up to about 18k for detailed crash assembly if justified. Shared 1K–2K. | 1–2 opaque slots, optional monitor screen detail shared. Simple box/compound bounds later. Consider LOD for repeated complex rails/casters only after profiling. |
| Monitor, workstation, cylinder, extinguisher | 0.6k–4k tris per set or unit, shared 512–1K where legible, 2K only for multiple baked units. | 1–2 slots. Prefer opaque/emissive display. Small wall/desk items usually have no gameplay collider; secure cylinder can use one compact primitive. |
| Curtains and rails | About 0.8k–4k cloth per bay and 0.2k–1k reusable hardware. Shared 1K textile. | 1 cloth and 1 shared hardware slot. Prefer opaque double-sided cloth or cutout only if visible benefit. Avoid large blended sheets. Check camera and physical test before adding collision. |
| Millwork, basin, coffee table and storage | 0.5k–5k tris per item, 1K shared satin, laminate or casework atlases. | 1–2 opaque slots. Simple boxes or compound supports later. Instancing and repeating shelf bays preferred; review LOD only if repetition costs justify it. |
| Signs, files, dressing, plants and safety plaques | 20–600 tris for simple pieces; 0.5k–2k for plants. Shared 512–1K artwork atlas. | 1 slot where possible. Opaque graphics or clipped foliage. Small wall/tabletop accessories generally collider-free. Reuse carton, mugs, frame and plant variants. |

Use checkable game-use and distribution rights, preferably free with explicit terms. Record provenance, credits and sharing restrictions in THIRD_PARTY_ASSETS.md. Prefer FBX or clean GLB/glTF that can be converted offline without Unity dependency changes. Require metric bounds, credible pivots, named meshes and original/supplied source maps. Exclude ripped assets and ambiguous commercial derivatives. Check neutral color, visible roughness, correct alpha and URP lighting in isolation before any later approval to import.

## Project lead approval

1. The inventory is approved at 128 scheduled requirements, with 51 covered and 77 remaining.
2. The original nine external sourcing families and 19 custom construction families are approved.
3. Diagnostic set G01 is defined as external sourcing family D10. It consists of a digital blood pressure monitor with cuff, stethoscope and fingertip pulse oximeter, all static decorative instruments. Prefer X5 subject to usable surface verification, with X4 as fallback.
4. Preserve the full approved E16 curtain route. Investigate an additional ceiling hanger or suitable end support in Phase 7.2.5 while clearing the existing fluorescent fixture.
5. Retain the existing S1 table as first candidate. Test 0.10–0.15 m outward chair adjustments during placement. Keep approved coordinates until the trial is reviewed. Construct a smaller table only if the existing table fails.
6. Require host-surface, mounting, footprint and assembly compatibility checks during candidate evaluation.
7. Use coordinated fictional hospital signage in muted green, white and neutrals with appropriate red accents for Emergency and safety graphics. Preserve the installed EXIT and Floor 02 signs. Final artwork requires review.
8. Defer the four unscheduled optional enhancements until the approved furnishing scope is complete.
9. The latest approved layout and recovered D5 requirements govern where the original D2–D8 documentation and Patient Room 2 historical quantity sheet are unavailable. Retain the approved single-bed Patient Room 2 arrangement.

## Pending validation and fallback

1. **D10 host fit:** measure the selected diagnostic instruments against usable X5 surface area, then check the X4 fallback if needed.
2. **E16 rail:** the approximately 0.77 m unsupported end remains pending. Verify hanger backing, support, fixture interference and final clearance during Phase 7.2.5. Retain the full run and all four curtains.
3. **S1 trial:** verify the existing table and outward chair shifts against pullback, bypass and camera clearance. A smaller table within 1.57 × 0.84 m is a conditional in-house fallback and excluded from missing totals.
4. **Workstation and medical support interfaces:** verify selected workstation and monitor bases against the approved counter and trolley geometry, plus A1 wall bracket registration. Check trolley and crash-cart exact dimensions before allocation.
5. **Sign size and placement review:** verify final legibility, projection, and exact sizes at the approved G/A/F anchors. Additional unpositioned plaques need separate approval.

Four unscheduled F/P4 enhancements are deferred until the approved furnishing scope is complete and excluded from counts: nurse station paper trays, extra doorway plaques, shallow elevator directory and D08 identification plaque. Storage cartons, linens and staff mugs are scheduled dressing quantities from the approved revision. For L3, the approved separate low coffee table in E04 supersedes the old generic table proposal.

Carry forward all six 7.2.3 decisions. Keep all 16 prefabs, eight materials and 19 textures. Preserve layout coordinates and Hospital V2 architecture, lighting, gameplay and installed scene contents. Check visitor chair depth and pullback, affected Cabinet 1 standoffs, Cabinet 3 bedside frontage, tight bench, wheelchair and IV pole margins, final door and camera clearance, IV transparency sorting and actual hospital lighting at placement. Optimization and collider work belong to Phase 7.2.6. E16 stands open as above.

## Authorized 7.2.4B research order

1. Identify candidates for stretchers, couch, general trolley and crash-cart assemblies. Check licensing, clinical bay fit and host compatibility. Screen the defined D10 set against the candidate X5 trolley and fallback X4.
2. Source monitor head, cylinder and workstation sets against accepted trolley tops, desk envelope and wall mounts. Develop the rail acceptance dimensions alongside the privacy cloth search.
3. Review suitable extinguisher types and reuse the existing local font and finish palette. Reserve simple desks, lockers, shelving, coffee table and small items for custom production. Revisit S1 only if the placement trial fails.
4. Gate the selected candidates on rights, metric fit, clean finish and reuse. Add no furniture outside approved vertical slice requirements.

## Final scope check

The final Console query returned four existing CS0618 warnings, five MCP disconnect warnings and five Unity Services token-exchange exceptions. There were no reported script compilation or audit validation errors.

Hospital V2 stayed clean in Edit Mode, with 16 approved prefabs, eight materials and 19 textures. The coverage map uses a separate copy of the approved SVG. This checkpoint records approval and does not start Phase 7.2.4B research. Downloads and Unity imports require separate authorization.
