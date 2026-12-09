# Hospital V2 · Phase 7.2.5 Custom Furniture and Accessories

**Status** Approved by the project lead on 3 December 2026. All 40 custom prefabs, the three D10 refinements, and the custom visual and material direction are accepted. The E16 offset support is approved for future in-room implementation and validation. The project lead authorized a combined Phase 7.2.6 and 7.2.7 library preparation and review.

[Visual gallery](HOSPITAL_V2_PHASE_7_2_5_VISUAL_REVIEW.html) · [Combined review sheet](Captures/Hospital_V2_725/Complete_Custom_Library.png) · [Review images ZIP](Captures/Hospital_V2_725_Review_Images.zip)

## Approved baseline

Phase 7.2.4 was approved, committed and pushed before this phase began. The verified local and remote checkpoint is `180f5b75ffc0a9e4b9fe8ee13460cd8b2d95bd04` on `ward13_ai_development`. It records nine approved external candidates and 14 accepted prefabs, D04-C02 as the production cart, geometry retention for the stretcher and crash cart until profiling, and the accepted Unity-only glTFast workflow. The blocked Blender round-trip remains historical evidence. The existing patient monitor's nominal off state is standby. Phase 7.2.5 modifies only the three explicitly authorized diagnostic prefabs within that library.

The [approved furnishing plan](HOSPITAL_V2_FURNISHING_PLAN.md), [placement SVG](HOSPITAL_V2_FURNISHING_LAYOUT.svg), [recovered D5](HOSPITAL_V2_D5_RECOVERED_REQUIREMENTS.md), [requirements inventory](HOSPITAL_V2_PHASE_7_2_4A_MISSING_ASSET_INVENTORY.md), [selection register](HOSPITAL_V2_PHASE_7_2_4C_SELECTION_REGISTER.md) and [Batch 2 fit review](HOSPITAL_V2_PHASE_7_2_4D2_COMPATIBILITY_REVIEW.md) establish the scope. The original D2–D8 documents and historical Patient Room 2 quantity sheet remain unavailable. The approved single-bed PR2 arrangement and approved coordinates remain authoritative. The four unscheduled optional enhancements remain deferred.

## Scope and prefab use

The Unity asset root is `Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/`. The 40 new prefabs are in `Custom/Prefabs/`. BP monitor, stethoscope and pulse oximeter were refined in their existing `External/Prefabs/` paths. All filenames match their prefab names in the measured table. Unity-native mesh assets, materials and the fictional artwork atlas are in `Custom/Meshes/`, `Custom/Materials/` and `Custom/Textures/`. Roots use Unity metres, identity rotation/scale and local +Z as the reader or service face where relevant. Floor and tabletop items rest at Y = 0. Wall fixtures use the back plane as mounting reference. The couch head is local −Z and points east at X1. Curtain rail roots use local X along the span, centred at rail height. Static states use separate prefabs referencing shared geometry and materials. No runtime scripts, simulation, production colliders or extra package dependencies were added.

| Requirement | Scheduled use | Implementation and limits |
| --- | --- | --- |
| D01 modular workstation | R1 ×2, N1 ×2, C1 ×1, X2 ×1 | Workstation On and Off. Approx. 19 in visible LCD diagonal, bezel, weighted base and stand, full-size keyboard, optical mouse and separate static leads. Selectable child groups share geometry across states where possible. The powered-off workstation has a dark screen. No tower is scheduled. Two actual dual-host and one shared single-desk previews check support and spacing. Final cable termination and sightlines need placement review. |
| D03 examination couch | X1 ×1 | Original native mesh assembly with padded deck, fixed raised backrest, steel frame, grounded glides and supported nonslip step. The referenced Vinish GLB remains archival. Rotated outline is 1.893 × 0.712 m against X1's 2.05 × 0.78 m envelope. The fixed deck reaches 0.842 m and the raised head reaches 1.050 m. Usable tread is 0.313 × 0.456 m at about 0.267 m high. Patient approach, door sweep and camera clearance remain placement checks. |
| D08 cloth / E05 rail | P18 ×1, E8 ×1, E16 ×1, T8 ×1 | Eight prefab states for four installations, one state selected at placement. Two-sided opaque sage folds, rail slot, visual runners and pins, and three scheduled ceiling hangers per rail. There is no cloth simulation. |
| E01 reception | R1 ×1 | Width 3.190 m, public fascia 1.08 m, 0.75 m worktop, approximately 1.05 m lower south service section at 0.76 m, two knee bays and cable ports. World envelope 0.90 × 3.20 m. G2 was isolated against the fascia. Its final installed projection from the fascia is still a placement check. |
| E02 nurse observation desk | N1 ×1 | 1.860 m across the east-facing host and 0.690 m deep versus 1.90 × 0.72 m. Low top intended to retain the glazing sightline. Verify the actual view with two monitors placed. |
| E03 clinical desk | C1 ×1, X2 ×1 | One 1.450 × 0.680 m design for both 1.70 × 0.82 m and 1.50 × 0.70 m footprints. Staff north. X2 nominal total depth margin is 20 mm. |
| E04 coffee table | L3 ×1 | 1.320 × 0.640 × 0.428 m in width, depth and height, within the approved low-table range. Long axis north–south. Retain two existing magazine props as separate placements. |
| E06 washbasin | P1B ×1 | Porcelain rim and bowl, satin tap and trap. Faces north. Plan footprint 0.66 × 0.52 m. Overall vertical extent includes the plumbing trap. Mount and rim height require placement confirmation. |
| E07 waste bin | R4, P1C, E14, E15 | One lidded pedal bin fits the smallest 0.34 × 0.34 m floor envelope. |
| E08 wall clock | A3 ×1 | Approved north-facing reference at Y = 2.32 m. Shared original static dial. |
| E09 patient file | A2 ×1 on P13 | Fictional blank clinical form and folder, no interaction. Host contact and facing remain placement checks. |
| E10 hand-cleaning dispenser | A4 ×1 | Window, actuator and nozzle. North facing at Y = 1.36 m. |
| E11 wayfinding and safety | G1–G9 and F1/F2/F3 plaques | Ten variants reused across 12 locations. Sage and off-white wayfinding, schematic junction directory, emergency red and separate red extinguisher plaque. Existing EXIT and Floor 02 signs remain untouched. Review sign copy, navigation/pictogram detail, readability and wall brackets in context. |
| E12 noticeboards | G10, A5, A8 | Three location-specific fictional graphics on a shared board profile. Preserve wall orientations from approved schedule. |
| E13 plant | O3, L5 | Clean taper planter, stems and broad leaves. 0.385 × 0.429 m full ground projection including foliage within the smaller 0.46 × 0.46 m envelope. |
| E14 lockers | S6 ×1 | Five powder-coated doors, vents and static latches. Local 2.300 × 0.510 m footprint rotates to fit 0.56 × 2.42 m. Front faces west. |
| E15 storage shelving | K1–K4 | Four installations of a single five-deck shelf. Local 2.200 × 0.400 m footprint rotates into 0.45 × 2.30 m. Aisle-facing side follows the approved shelf schedule. |
| E16 water dispenser | S8 ×1 | White appliance, opaque tinted bottle, two controls and drip tray. Front faces north. 0.360 × 0.416 m fits 0.42 × 0.45 m. This requirement is separate from Emergency curtain placement E16. |
| E17 mug | S7 ×2 | Hollow ceramic cup with modelled handle and flat contact plane. Final tabletop layout pending. |
| E18 carton | K1–K4 ×8 total | Two per shelving installation. Fictional labels face the aisle. |
| E19 linen | K1–K4 ×4 total | One static folded linen stack per shelving installation. |
| D10 diagnostic set | X4 ×1, three individual accessories | Refined cuff and hose, curved stethoscope tubes and soft eartips, rounded oximeter jaws. The original BP and SpO₂ displays remain. The cuff and monitor feet meet the tabletop reference. All three were trialled on the approved clinical cabinet. X5 stays a trolley. The 7 mm X4 cabinet-depth discrepancy remains open. |

## Curtain mounting evidence

| Placement | Rail span and deployment axis | Gathered cloth width × depth, local | Rail and cloth |
| --- | --- | --- | --- |
| P18 | 4.15 m, world X | ~0.36 × 0.21 m, west end | Y 2.63 m rail, about 0.255 m minimum floor clearance |
| E8 | 3.04 m, world Z | ~0.30 × 0.21 m, south end | Same rail and hem elevations |
| E16 | 3.04 m, world Z | ~0.30 × 0.21 m, south end | Same elevations. The fourth support was evaluated as a proposal only. |
| T8 | 3.25 m, world Z | ~0.33 × 0.21 m, north end | Same rail and hem elevations |

The deployed models are about 103 mm deep including folds. The ceiling underside measured Y = 3.200 m at all 12 scheduled supports. The standard hanger mesh now spans from the rail to that plane. A read-only check found that a proposed straight extra E16 hanger at (−11.35, −13.73) intersects the fluorescent housing at Y 3.139–3.200 m. Moving the trial ceiling flange west to X = −11.67 m gives approximately 62 mm of horizontal bounds separation. A diagonal brace could reach the unchanged rail below the housing and leave about 0.22 m of end overhang. The model retains the approved route, original three hanger positions and 0.77 m unsupported south overhang. The offset support is a schematic feasibility trial. Actual structural support, fixture/grille clearance and placement approval remain pending. [E16 trial diagram](Captures/Hospital_V2_725/E16_OffsetSupport_Diagram.png)

## Measured prefab inventory

Dimensions are enabled-renderer bounds in local width × height × depth in metres. Mesh and material columns count distinct assets per prefab. Triangle counts include enabled renderers and all their submeshes. Curtain height includes the hangers and floor gap is measured from the scheduled rail root. Gathered overall widths include the full rail. Zero missing references or missing scripts were found in all 43 reloaded prefabs.

| Prefab filename stem | W × H × D (m) | Triangles | Meshes | Materials | Textures |
| --- | --- | ---: | ---: | ---: | ---: |
| PF_HV2_ClinicalDesk | 1.450 × 0.753 × 0.680 | 1,104 | 5 | 5 | 0 |
| PF_HV2_ClinicalWingSign | 0.650 × 0.250 × 0.029 | 94 | 2 | 2 | 1 |
| PF_HV2_Curtain_E16_Deployed | 3.040 × 2.945 × 0.103 | 5,752 | 6 | 4 | 0 |
| PF_HV2_Curtain_E16_Gathered | 3.040 × 2.945 × 0.208 | 2,856 | 6 | 4 | 0 |
| PF_HV2_Curtain_E8_Deployed | 3.040 × 2.945 × 0.103 | 5,752 | 6 | 4 | 0 |
| PF_HV2_Curtain_E8_Gathered | 3.040 × 2.945 × 0.208 | 2,856 | 6 | 4 | 0 |
| PF_HV2_Curtain_P18_Deployed | 4.150 × 2.945 × 0.103 | 7,336 | 6 | 4 | 0 |
| PF_HV2_Curtain_P18_Gathered | 4.150 × 2.945 × 0.208 | 2,856 | 6 | 4 | 0 |
| PF_HV2_Curtain_T8_Deployed | 3.250 × 2.945 × 0.103 | 5,920 | 6 | 4 | 0 |
| PF_HV2_Curtain_T8_Gathered | 3.250 × 2.945 × 0.208 | 2,856 | 6 | 4 | 0 |
| PF_HV2_EmergencySign | 0.680 × 0.250 × 0.029 | 94 | 2 | 2 | 1 |
| PF_HV2_ExaminationCouch | 0.712 × 1.050 × 1.893 | 2,160 | 3 | 3 | 0 |
| PF_HV2_ExtinguisherPlaque | 0.270 × 0.145 × 0.029 | 94 | 2 | 2 | 1 |
| PF_HV2_FoldedLinen | 0.320 × 0.151 × 0.242 | 736 | 2 | 2 | 0 |
| PF_HV2_JunctionDirectory | 0.750 × 0.410 × 0.029 | 94 | 2 | 2 | 1 |
| PF_HV2_LobbyDirectory | 0.660 × 0.250 × 0.029 | 94 | 2 | 2 | 1 |
| PF_HV2_LobbyPlant | 0.385 × 0.945 × 0.429 | 1,026 | 4 | 4 | 0 |
| PF_HV2_LoungeCoffeeTable | 1.320 × 0.428 × 0.640 | 728 | 2 | 2 | 0 |
| PF_HV2_NorthDirections | 0.660 × 0.250 × 0.029 | 94 | 2 | 2 | 1 |
| PF_HV2_NurseObservationDesk | 1.860 × 0.753 × 0.690 | 1,104 | 5 | 5 | 0 |
| PF_HV2_OverflowNoticeboard | 0.550 × 0.390 × 0.037 | 646 | 4 | 4 | 1 |
| PF_HV2_PatientFile | 0.230 × 0.016 × 0.305 | 186 | 3 | 3 | 1 |
| PF_HV2_PatientRoomNoticeboard | 0.550 × 0.390 × 0.037 | 646 | 4 | 4 | 1 |
| PF_HV2_PatientWingSign | 0.650 × 0.250 × 0.029 | 94 | 2 | 2 | 1 |
| PF_HV2_ReceptionCounter | 3.190 × 1.080 × 0.892 | 1,012 | 3 | 3 | 0 |
| PF_HV2_ReceptionFascia | 0.660 × 0.150 × 0.029 | 94 | 2 | 2 | 1 |
| PF_HV2_StaffLockers | 2.300 × 1.820 × 0.509 | 3,164 | 4 | 4 | 0 |
| PF_HV2_StaffMug | 0.106 × 0.091 × 0.076 | 392 | 1 | 1 | 0 |
| PF_HV2_StaffNoticeboard | 0.550 × 0.390 × 0.037 | 646 | 4 | 4 | 1 |
| PF_HV2_StaffStorageSign | 0.620 × 0.250 × 0.029 | 94 | 2 | 2 | 1 |
| PF_HV2_SupplyCarton | 0.298 × 0.195 × 0.251 | 186 | 3 | 3 | 1 |
| PF_HV2_SupplyShelving | 2.200 × 1.839 × 0.400 | 2,116 | 3 | 3 | 0 |
| PF_HV2_WaitingMarker | 0.530 × 0.250 × 0.029 | 94 | 2 | 2 | 1 |
| PF_HV2_WallClock | 0.298 × 0.298 × 0.032 | 192 | 3 | 3 | 1 |
| PF_HV2_WallDispenser | 0.122 × 0.245 × 0.098 | 412 | 5 | 5 | 0 |
| PF_HV2_Washbasin | 0.570 × 0.426 × 0.447 | 1,316 | 2 | 2 | 0 |
| PF_HV2_WasteBin | 0.302 × 0.498 × 0.328 | 460 | 4 | 4 | 0 |
| PF_HV2_WaterDispenser | 0.360 × 1.131 × 0.415 | 884 | 5 | 5 | 0 |
| PF_HV2_Workstation_Off | 0.473 × 0.425 × 0.302 | 1,886 | 9 | 3 | 0 |
| PF_HV2_Workstation_On | 0.473 × 0.425 × 0.302 | 1,888 | 10 | 5 | 1 |
| PF_HV2_BloodPressureMonitor | 0.187 × 0.096 × 0.217 | 6,206 | 11 | 6 | 1 |
| PF_HV2_PulseOximeter | 0.092 × 0.070 × 0.050 | 2,230 | 8 | 5 | 1 |
| PF_HV2_Stethoscope | 0.143 × 0.022 × 0.199 | 3,452 | 9 | 4 | 0 |

The 40 new and three refined prefabs reference 165 distinct visible meshes, 23 assigned materials, and three textures across this review set. Production Unity project content adds 13 shared custom materials and one new texture, `T_HV2_CustomGraphics.png` at 1024 × 1024. The atlas is sRGB, mipmapped, runtime read/write disabled, clamp-wrapped and BC7 in the Windows Editor. Estimated compressed mip payload is 1.33 MiB. Unity reported 2.67 MiB for the Editor texture object including overhead. The two other textures are the existing diagnostic displays. Shared paper and signage artwork uses a single native atlas. The approved 4K furnishing atlas stays unchanged.

D10 visible triangles changed from 5,070 to 6,206 for the BP monitor, 4,068 to 3,452 for the stethoscope, and 2,070 to 2,230 for the oximeter. The BP monitor kept the detailed original housing and gained curved cuff and hose geometry. Curtains carry two-sided folds and explicit track hardware so deployed totals exceed the cloth-only intake target. Both are profiling items for 7.2.6. No runtime timing or frame rate was measured.

## Validation and remaining work

- AssetDatabase reloaded all affected prefabs and confirmed normalized roots, valid persistent meshes, material and texture references, and zero missing scripts. Captures use isolated previews. The development Editor was Unity 6000.6.2f1, with no Console errors or warnings at the final check. An in-memory Editor procedure compiled and executed. No full build, player session, or performance run was performed.
- The 16 previously approved furniture prefabs, eight materials and 19 textures are still present. All 14 external prefabs remain present. The three D10 prefab refinements retain the original licensed references and fictional displays. All 11 external original GLB hashes matched the archive manifests.
- The saved `Hospital_V2` scene was the sole loaded scene in Edit Mode. Git showed no scene, lighting, layout, gameplay, project settings or package changes during 7.2.5. No furnishing instances or diagnostic Unity scenes were saved. Unreferenced procedural work meshes were removed.
- Isolated fits support continuing with R1, N1, C1/X2, X1, X4 and K1–K4. Remaining in-room checks include G2 standoff, original sign and extinguisher mounts, cabinet and seat standoffs, S1 chair outward trial of 0.10–0.15 m, E16 overhang/fixture support, IV transparency sorting under hospital lighting, monitor attachment, stretcher continuity and equipment retention, crash-cart drawer access and centering, oxygen-cylinder stability, X4 clearance, couch access, door sweeps, third-person camera and player clearance. Final collision setup, NavMesh assessment where applicable, 4K atlas evaluation and runtime profiling remain later work.
- This checkpoint records isolated asset approval. Occupied-room fit, mounting, collisions and runtime performance remain pending.
