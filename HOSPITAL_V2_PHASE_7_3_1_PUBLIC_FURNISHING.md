# Hospital V2 · Phase 7.3.1 Public Area Furnishing

**Status** Project-lead approved. All 23 connected instances, the documented mounting and orientation corrections, F1 installation, both powered-on reception computers, and waste-bin facing are accepted. W3 stays unoccupied. Phase 7.3.2 is authorized after publication.

Phase 7.3.6 retains review of lobby sparseness, environmental visual richness, gameplay-distance signage, contact shadows and depth, manual door interaction, stair and elevator traversal, camera edge cases, NavMesh requirements, and standalone performance on the original 8 GB RAM target. These checks remain open.

[Visual gallery](HOSPITAL_V2_PHASE_7_3_1_VISUAL_REVIEW.html) · [13 review images ZIP](Captures/Hospital_V2_731_Review_Images.zip) · [Placement register](HOSPITAL_V2_PHASE_7_3_PLACEMENT_MAPPING.md)

## Published Phase 7.2 baseline

The interrupted execution had run starting-state reads only. The expected local and actual remote HEAD was `cefcb8a7b01babbe570f538797b5c609d771382b`. None of the four active import caps had been lowered, the index was empty, and the saved scene contained zero furnishing instances. After verification, Phase 7.2 was committed as `872e6026ba64d3ba01961a19b5706c8ae08b2921` on `ward13_ai_development` using **Complete Hospital V2 Phase 7.2 furnishing asset library and optimization**. A direct remote query returned the same commit, and the tree was clean before placement.

The four authorized shared textures use 2048 default and Standalone limits. The shared and clinical base colours and packed mask remain BC7. The normal map remains BC5. All import at 2048² with 12 mips, with the source PNG bytes, GUIDs, colour-space settings, alpha and mask settings intact. Estimated combined compressed mip payload is 21.33 MiB, down from 85.33 MiB. Actual GPU residency was not measured. Verified 70 reusable prefabs and 30 collider-bearing prefabs. The 25 definition-level shadow decisions were committed without further edits. [Final asset library review](HOSPITAL_V2_PHASE_7_2_6_7_FINAL_ASSET_LIBRARY_REVIEW.md) · [Texture inventory](HOSPITAL_V2_PHASE_7_2_6_7_TEXTURE_INVENTORY.tsv)

## Installed scope

**22 approved requirements, 23 expected and 23 actual connected prefab instances.** F1 consists of the extinguisher and its separate plaque. W3 is a clear reservation and contributes no instance. Only reception, the waiting area, the main lobby and overflow, the central junction and scheduled public approach signage were furnished. G7 and G9 signpost an approach and add no furnishings to the destination departments.

The scene uses `Furnishing/Public_Areas` with `Reception`, `Waiting_Area`, `Main_Lobby`, `Central_Junction` and `Public_Signage` groups, with neutral parent transforms and placement IDs on each linked prefab instance. Both R1 computers use their authored powered-on static variant. No reception patient file, lounge magazine or coffee table, staff dispenser, or extra public seat was added. Those belong to other mapped hosts.

## Placement and contact record

Positions are scene XYZ in metres. Initial standalone floor positions use verified finished-floor Y = 0. Both workstation stands resolve to the actual counter top at Y = 0.750 m. Only mounts changed in X/Z. G1 and G3–G10 moved along their facing axis toward the measured wall surface by 29–39 mm. F1 moved 79 mm to meet the wall projection cap. G2 moved 66 mm to meet the R1 fascia at Y = 0.92. These corrections left about 1 mm at the mounting plane. The F1 plaque's previously unspecified height was set to Y = 1.65 m above the extinguisher. Floor centres and published facing directions were retained. R4's unspecified yaw was set to 0°, with the pedal accessible from the staff side.

| ID | Prefab | Approved anchor / initial support | Installed root | Unity yaw | Support |
| --- | --- | --- | --- | ---: | --- |
| R1 | `PF_HV2_ReceptionCounter` | (-3.6500, 0.0000, -15.5000) | (-3.6500, 0.0000, -15.5000) | 90° | Floor Y 0 |
| R2 | `PF_Visitor_Chair` | (-4.8000, 0.0000, -16.2500) | (-4.8000, 0.0000, -16.2500) | 90° | Floor Y 0 |
| R3 | `PF_Visitor_Chair` | (-4.8000, 0.0000, -14.7500) | (-4.8000, 0.0000, -14.7500) | 90° | Floor Y 0 |
| R4 | `PF_HV2_WasteBin` | (-4.8800, 0.0000, -17.1200) | (-4.8800, 0.0000, -17.1200) | 0° | Floor Y 0 |
| W1 | `PF_Waiting_Bench` | (6.8500, 0.0000, -17.6500) | (6.8500, 0.0000, -17.6500) | -90° | Floor Y 0 |
| W2 | `PF_Waiting_Bench` | (6.8500, 0.0000, -15.1000) | (6.8500, 0.0000, -15.1000) | -90° | Floor Y 0 |
| O1 | `PF_Waiting_Bench` | (-16.3500, 0.0000, -21.4000) | (-16.3500, 0.0000, -21.4000) | 0° | Floor Y 0 |
| O2 | `PF_Waiting_Bench` | (-12.5500, 0.0000, -21.4000) | (-12.5500, 0.0000, -21.4000) | 0° | Floor Y 0 |
| O3 | `PF_HV2_LobbyPlant` | (-18.4800, 0.0000, -21.4000) | (-18.4800, 0.0000, -21.4000) | 0° | Floor Y 0 |
| G1 | `PF_HV2_LobbyDirectory` | (7.8600, 2.2000, -14.1000) | (7.8990, 2.2000, -14.1000) | -90° | Wall backing |
| G3 | `PF_HV2_WaitingMarker` | (7.8600, 2.2000, -16.7200) | (7.8990, 2.2000, -16.7200) | -90° | Wall backing |
| G4 | `PF_HV2_JunctionDirectory` | (-4.2000, 2.2500, 3.1300) | (-4.2000, 2.2500, 3.1010) | 0° | Wall backing |
| G5 | `PF_HV2_NorthDirections` | (4.6500, 2.3000, 12.8700) | (4.6500, 2.3000, 12.8990) | 180° | Wall backing |
| G6 | `PF_HV2_PatientWingSign` | (-10.0500, 2.3000, 12.8700) | (-10.0500, 2.3000, 12.8990) | 180° | Wall backing |
| G7 | `PF_HV2_EmergencySign` | (-9.6500, 2.3000, -6.8700) | (-9.6500, 2.3000, -6.8990) | 0° | Wall backing |
| G8 | `PF_HV2_ClinicalWingSign` | (10.3700, 2.3000, 1.7200) | (10.3990, 2.3000, 1.7200) | -90° | Wall backing |
| G9 | `PF_HV2_StaffStorageSign` | (14.5600, 2.3000, -10.8700) | (14.5600, 2.3000, -10.8990) | 0° | Wall backing |
| G10 | `PF_HV2_OverflowNoticeboard` | (-14.4000, 1.9000, -22.2600) | (-14.4000, 1.9000, -22.2990) | 0° | Wall backing |
| F1 | `PF_HV2_FireExtinguisher` | (-3.7000, 1.1500, -22.2200) | (-3.7000, 1.1500, -22.2990) | 0° | Wall backing |
| F1.Plaque | `PF_HV2_ExtinguisherPlaque` | Host X/Z from F1; Y from installed fit | (-3.7000, 1.6500, -22.2990) | 0° | Wall backing |
| R1.PC1 | `PF_HV2_Workstation_On` | (-3.7300; Y tabletop; -16.2500) | (-3.7300, 0.7500, -16.2500) | -90° | Counter support |
| R1.PC2 | `PF_HV2_Workstation_On` | (-3.7300; Y tabletop; -14.7500) | (-3.7300, 0.7500, -14.7500) | -90° | Counter support |
| G2 | `PF_HV2_ReceptionFascia` | (-3.1500, 0.9200, -15.5000) | (-3.2160, 0.9200, -15.5000) | 90° | Counter support |

## Clearance and visual verification

- Box contact analysis found no penetration over 5 mm between installed furniture colliders and other relevant non-floor colliders. W3's 1.00 × 1.35 m reserve was empty under an explicit 3D overlap test. The chair-front to counter-edge visual gap is approximately 0.40 m at the mapped positions. Staff circulation was exercised behind the chairs and around the existing north pillar.
- Used the configured single and double door hinge pivots, opening angles and leaf colliders to test 19 sampled poses per leaf. Across **22 collider leaves and 418 poses**, no new furnishing overlapped a sampled swept leaf by more than 2 mm. This was a geometry test. Manual interaction targeting and continuous opening/closing were not exercised. The existing entrance stays permanently closed.
- F1 reaches **216.4 mm** from the measured installed wall plane including bracket and mounting standoff, leaving **3.6 mm** under the cap. Wall backing and bracket alignment were checked. F2 and F3 remain deferred.
- Reviewed the actual scene lighting and the linked materials. Reception signage and screens are readable close up, cabinetry is sage/off-white and the benches retain their deliberately dark seating finish. No pink materials, conspicuous stretching, or visible tabletop floating was observed in the reviewed views. G4 is the approved schematic directory and G5–G9 use the existing department-label artwork. No arrows were created or reversed. Small sign text at approach distance remains a manual review item. Existing lights, baked settings, installed EXIT and Floor 02 signs, and floor zones were preserved. No bake was run.
- No active NavMesh Surface component or baked NavMesh triangulation was found for Hospital V2. Player movement is verified independently on the sampled route. Final occupied-hospital navigation remains a Phase 7.3.6 check.

[Top-down overview](Captures/Hospital_V2_731/01_PublicTopDown.png) · [Reception staff side](Captures/Hospital_V2_731/04_ReceptionStaff.png) · [Entrance safety fixture](Captures/Hospital_V2_731/10_EntranceSafety.png) · [Collision and W3](Captures/Hospital_V2_731/12_CollidersAndW3.png)

## Play Mode route and performance

The first automated run left the Game View unfocused and could not advance the player. Its timings were excluded. The focused rerun used the saved furnished scene, the real Character Selection methods and normal spawned controllers and camera. It supplied keyboard inputs through the Input System. No player teleports or alternate physics were used.

- **Abid** reached all 12 checkpoints, grounded at each. The route went from spawn to the entrance approach, along the waiting area and up to W3, behind reception, back around the existing pillar, through the central route, then east along the North Gallery. The minimum sampled camera-to-target distance was **1.877 m**. The normal follow camera captured the waiting-area gameplay still.
- **Areeba and Haider** each spawned as the sole selected controller with a camera target. Both settled to Y = 1.050 m grounded and moved south on normal input. Their short test did not repeat the full route.
- Dedicated hands-on tests of door interaction, elevator boarding, stairs and camera edge cases remain pending. This automated gallery and route test supports functional public circulation and does not establish completed manual acceptance.

| Focused Editor Play Mode metric | Measured |
| --- | ---: |
| Hardware | Intel UHD Graphics 620, detected RAM 16,191 MB |
| Resolution and quality | 944 × 414, PC |
| Route samples | 711 |
| Editor update interval median / 95th percentile | 23.83 / 37.40 ms |
| Main thread median | 23.88 ms |
| GPU Frame Time counter median | 20.21 ms |
| SetPass median | 77 |
| Profiler triangles median | 298,278 |
| Editor Profiler Texture Memory median | 319.60 MiB |
| Batches Count | Unavailable |

The interval reciprocal is approximately 42 updates/s at the median. This is a furnished-scene Editor sample with the actual camera and a limited route. There was no matched pre-furnishing gameplay run, standalone build, 8 GB memory run or whole-hospital performance claim. Profiler Texture Memory is a Unity counter, not a measurement of isolated atlas GPU residency. The Phase 7.2 isolated shadow benchmark remains unchanged and showed no frame-time improvement.

[Third-person Play Mode capture](Captures/Hospital_V2_731/11_ThirdPerson.png)

## Deferred and integrity checks

- E16 Emergency east bay still has approximately **0.77 m unsupported south rail overhang** and fluorescent fixture clearance to validate. The offset ceiling support proposal is approved for future implementation. The track route remains unchanged. Patient and clinical room furnishings, F2–F3, S1 seating, X4 diagnostic and cabinet fit, X2 equipment, nurse-station sightlines, equipment retention, IV transparency, curtain mounts, final door sweeps, player/camera clearance, NavMesh and furnished-hospital profiling remain in their scheduled phases.
- Hospital V2 is saved in Edit Mode. Its serialized diff adds the furnishing hierarchy and linked instances. Other scenes, architecture, gameplay, original approved layout files and packages are untouched. Temporary cameras were destroyed after capture. The temporary Editor-only trial was moved to `Library/Ward13_731/Editor_Trial_Source` and cannot enter a player build.
- Verified all 11 original GLB archive hashes and all four exact 4096² PNG sources against the Phase 7.2.5 Git blobs. The active Standalone caps still read 2048. The 70-prefab library remains intact. Unity finished compiling with zero errors and the same two existing CS0618 warnings from `Ward13HaleTestSetup.cs`. Checked all 38 review links and all 13 ZIP entries. `git diff --check` passed.
- Phase 7.3.1 remains unstaged, uncommitted and unpushed.
