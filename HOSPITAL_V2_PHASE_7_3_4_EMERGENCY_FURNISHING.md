# Hospital V2 · Phase 7.3.4 Emergency Department Furnishing

**Status** Project-lead approved. All 20 roots, both gathered defaults, A6/A7 angles, F2 mount and plaque, and the permanent E16 brace are accepted.

[Visual gallery](HOSPITAL_V2_PHASE_7_3_4_VISUAL_REVIEW.html) · [Screenshot ZIP](Captures/Hospital_V2_734_Review_Images.zip) · [Approved placement register](HOSPITAL_V2_PHASE_7_3_PLACEMENT_MAPPING.md)

## Published clinical checkpoint

Phase 7.3.3 was approved and published at `1d60e0809339c858b1c36871f7ec48f2c7117b4c` with the exact commit message **Complete Hospital V2 Phase 7.3.3 clinical area furnishing**. Local HEAD matched a direct query of `origin/ward13_ai_development` and the tree was clean before Emergency placement. Unity MCP reconnected, confirmed saved Hospital V2 in Edit Mode, post-cleanup compilation idle, and zero errors with the two existing Hale setup CS0618 warnings. All 85 connected placements, 70 production prefabs, clear W3, four 2048 caps, four unchanged original 4K PNGs and all 11 original GLB hashes passed the gate. No temporary camera, trial harness or clinical comparison variant was present. [Clinical approval and Phase 7.3.6 backlog](HOSPITAL_V2_PHASE_7_3_3_CLINICAL_FURNISHING.md)

## Inventory and measured placement

Installed **20 of 20** connected Emergency roots, representing 19 scheduled requirements because F2 uses two separate roots. The expected cumulative count is **105**. Emergency is organized under `Furnishing/Emergency` with neutral `West_Bay`, `East_Bay`, `Shared_Equipment` and `Mounted_Accessories` group transforms. E8 and E16 each have one permanent prefab instance. Organizational and nested subcomponents do not add to the scheduled count.

| ID | Linked prefab | Approved anchor or host | Installed XYZ (m) / yaw | Support or host-local transform |
| --- | --- | --- | --- | --- |
| E1 | `PF_HV2_Stretcher` | (-17.24, -12.73) X/Z | (-17.2400, 0.0000, -12.7300) / 180° | Finished floor Y 0 |
| E2 | `PF_HV2_Stretcher` | (-10.12, -12.73) X/Z | (-10.1200, 0.0000, -12.7300) / 180° | Finished floor Y 0 |
| E3 | `PF_HV2_CrashCart` | (-16.40, -15.10) X/Z | (-16.4000, 0.0000, -15.1000) / 0° | Finished floor Y 0 |
| E4 | `PF_HV2_MedicalCart` | (-11.05, -14.73) X/Z | (-11.0500, 0.0000, -14.7300) / 0° | Finished floor Y 0 |
| E5 | `PF_Cabinet_01_Clinical` | (-17.24, -16.35) X/Z | (-17.2400, 0.0000, -16.3500) / 0° | Finished floor Y 0 |
| E6 | `PF_Cabinet_01_Clinical` | (-10.12, -16.35) X/Z | (-10.1200, 0.0000, -16.3500) / 0° | Finished floor Y 0 |
| E7 | `PF_Wheelchair` | (-18.78, -8.91) X/Z | (-18.7800, 0.0000, -8.9100) / 180° | Finished floor Y 0 |
| E9 | `PF_HV2_MedicalCart` | (-17.42, -14.60) X/Z | (-17.4200, 0.0000, -14.6000) / 0° | Finished floor Y 0 |
| E10 | `PF_IV_Pole` | (-18.07, -12.68) X/Z | (-18.0700, 0.0000, -12.6800) / 90° | Finished floor Y 0 |
| E11 | `PF_IV_Pole` | (-9.22, -12.68) X/Z | (-9.2200, 0.0000, -12.6800) / -90° | Finished floor Y 0 |
| E12 | `PF_HV2_OxygenCylinderCarrier` | (-18.55, -14.35) X/Z | (-18.5500, 0.0000, -14.3500) / 0° | Finished floor Y 0 |
| E13 | `PF_HV2_OxygenCylinderCarrier` | (-8.39, -14.35) X/Z | (-8.3900, 0.0000, -14.3500) / 0° | Finished floor Y 0 |
| E14 | `PF_HV2_WasteBin` | (-19.30, -15.45) X/Z | (-19.3000, 0.0000, -15.4500) / 0° | Finished floor Y 0 |
| E15 | `PF_HV2_WasteBin` | (-7.61, -15.45) X/Z | (-7.6100, 0.0000, -15.4500) / 0° | Finished floor Y 0 |
| E8 | `PF_HV2_Curtain_E8_Gathered` | (−16.06, −12.43) X/Z, rail Y≈2.63 | (-16.0600, 2.6300, -12.4300) / -90° | Rail |
| E16 | `PF_HV2_Curtain_E16_Gathered` | (−11.35, −12.43) X/Z, rail Y≈2.63 | (-11.3500, 2.6300, -12.4300) / -90° | Rail |
| F2 | `PF_HV2_FireExtinguisher` | (−9.65, −7.16) X/Z, Y 1.15 extinguisher | (-9.6500, 1.1500, -7.1010) / 180° | (-9.6500, 1.1500, -7.1000) |
| F2.Plaque | `PF_HV2_ExtinguisherPlaque` | F2 wall anchor and Y 1.65 | (-9.6500, 1.6500, -7.1010) / 180° | (-9.6500, 1.6500, -7.1000) |
| A6 | `PF_HV2_PatientMonitor_Trolley` | (−17.42, −14.60) X/Z on E9 | (-17.4200, 0.5720, -14.6000) / 5° | E9 local (0.0000, 0.5720, 0.0000) yaw 5.0 |
| A7 | `PF_HV2_PatientMonitor_Trolley` | (−11.05, −14.73) X/Z on E4 | (-11.0500, 0.5720, -14.7300) / 12° | E4 local (0.0000, 0.5720, 0.0000) yaw 12.0 |

E1 and E2 use the stretcher's local **+Z** head direction. Their 180° yaw places the raised backrests and heads south. All floor anchors remained unchanged, on Y 0. The renderer bounds of stretchers, crash cart, trolleys, wheelchair, poles and both oxygen carriers reach the floor plane. The reviewed views show wheels, rails, integrated drip poles and equipment mounts. They support visual grounding, not an engineering retention or physics claim. E3 preserves its built-in +26 mm visual correction and integrated defibrillator. E10 and E11 use standalone poles at +90° and −90° so their hooks face their respective bays. No IV bags were added. E12 and E13 stay upright with carriers, wheels, bands and regulators intact. Clinical cabinet drawer fronts remain accessible from the north in the reviewed layouts.

A6 and A7 each rest at the measured **0.572 m** upper shelf. Their host-local centers are (0, 0.5720, 0) and their host-local yaws are 5° and 12°, respectively. For the approximately 330 × 182 mm retention plates and 420 × 300 mm trays, the rotated half-width/half-depth give about **38/45 mm** edge margins for A6 and **30/27 mm** for A7 before handles and lips. Both screens face approximately north toward their assigned bay. The close-ups show seated plates and a clear handle region. They remain decorative static equipment.

F2 backs onto the actual **Z −7.100 m** wall. Both F2 roots shifted **59 mm north** along the wall normal from Z −7.160 to **−7.101 m**. Extinguisher Y is **1.150 m**, and plaque Y is provisionally **1.650 m**, aligned above the unit. Both remain south-facing, yaw 180°. Installed projection including bracket and standoff is **216.4 mm**, leaving **3.6 mm** under the 220 mm cap. Scale was unchanged. [F2 in-room profile](Captures/Hospital_V2_734/25_F2_Profile.png)

## Curtain arrangement and E16 support

Matched views compare both gathered, E8 deployed/E16 gathered, E8 gathered/E16 deployed, and both deployed. The deployed states add visible privacy. Either deployed state also screens a bay and puts cloth across the most direct visual approach to its inner stretcher side. Both deployed obscure the most equipment. **Both gathered are provisional defaults.** They expose both bays and preserve the clear north-end bypass. The states remain visual-only. Permanent installation uses no duplicate variants.

Both rails remained at Y **2.630 m**, oriented on world Z, with cloth hem approximately **255 mm** above the floor. All six scheduled hanger center probes reached the actual ceiling underside at **Y 3.200 m**. Sampled flange volumes did not intersect the fluorescent or return-grille bounds. E8's south rail end is Z −13.950 and its outer hanger is Z −13.780, leaving **170 mm**. The E16 south rail end is Z **−13.950** and its outer supported hanger is Z **−13.180**, confirming **770 mm** unsupported beyond the hanger. Its gathered cloth is around Z −13.790 and visibly loads that end. The other E16 hangers at Z −12.230 and −11.080 reach the ceiling. The nearby fluorescent bounds are X **−11.570 to −10.430**, Y **3.139 to 3.200**, Z **−13.925 to −13.325**. A direct vertical hanger over the rail near Z −13.730 would enter that housing.

A temporary offset-brace comparison placed its rail connection at (−11.350, 2.648, −13.730), sloped to (−11.670, 3.060, −13.730), and rose vertically to Y 3.200. The 18 mm rod and 75 mm flange leave approximately **62.5 mm minimum horizontal separation at the flange** from the fixture bound. The diagonal reaches its offset point below the fixture. That position would reduce the rail end beyond the support from **770 to 220 mm** without changing the track or fixture. The original hangers look plausible individually, but the gathered cloth's location makes the long cantilever less convincing. Recommend reviewing the trial as the production-detail solution. The temporary brace was removed. **The E16 overhang remains unresolved in the installed scene.** This is in-game visual and geometric validation only.

[Both gathered](Captures/Hospital_V2_734/19A_BothGathered.png) · [West deployed](Captures/Hospital_V2_734/19B_WestDeployed.png) · [East deployed](Captures/Hospital_V2_734/19C_EastDeployed.png) · [Both deployed](Captures/Hospital_V2_734/19D_BothDeployed.png) · [Existing E16 south end](Captures/Hospital_V2_734/22_E16_SouthOverhang.png) · [Temporary offset-brace comparison](Captures/Hospital_V2_734/35_E16_OffsetTrial.png)

## Collision and operational space

No unexplained non-floor furnishing penetration over **5 mm** was detected. Across **22 leaf colliders and 418 sampled poses**, no Emergency furnishings intersected a door leaf by more than **2 mm**. W3 remained empty. The incoming D11 Emergency door is a double door centered at (−13.50, −7.00). Static sweeps cover the rotation in both directions. They do not establish live input behavior.

At the gathered cloth cross-section, the facing Emergency curtain bounds leave approximately **4.50 m** between them, exceeding the **3.30 m** central access reserve. The closest stretches from the gathered cloth envelope to the stretcher render bounds on the inner approach are approximately **0.70 m west** and **0.75 m east**. These are visual bounds, so neither strip should be treated as a clear route for an 0.80 m diameter controller without a live check. Use the clear bay ends for circulation. E3 and E9 have approximately 376 mm separation along X between their outer render bounds. Floor, support, lighting and architecture were not changed to obtain clearance.

The static red cart, white/clinical furnishing finishes and preserved fluorescent lighting establish a clean operational look. The center aisle stays visibly open. Any visual enrichment or contact-shadow work remains in Phase 7.3.6.

## Live gameplay and performance

The existing Character Selection scene spawned the selected production controller and follow camera. The harness drove the existing Input System. It issued keyboard and mouse events and did not reposition any player.

- **Abid** opened D11 through E with 84.9° sampled leaf rotation, closed to 5.6° residual after the sampled settling interval, and reopened to 85.4°. He reached both curtain and stretcher approaches, the wheelchair, crash cart front, east oxygen approach and central aisle exit. The first attempt stalled around **(−16.088, −15.784)** X/Z when trying to cross from behind E3 toward the west oxygen carrier. At overlapping X the E3 rear and E5 front render bounds leave only about **652 mm**, less than the 0.80 m controller diameter. A second direct shortcut toward the central aisle stalled at **(−10.454, −14.994)** near E4. A targeted retest reached the west oxygen carrier via the west wall at (−19.163, −14.226), passed behind E4 near Z −15.50, and exited D11. No permanent anchor or collider edits were made. The repeat also opened, closed and reopened D11.
- **Areeba and Haider** independently spawned through Character Selection, remained grounded along their reached checkpoints, opened D11 through E to about 84.9°, reached both bays and exited. Their representative routes did not duplicate all equipment bypass waypoints.
- Minimum Emergency camera-to-target distances were **0.884 m** for Abid primary, **0.819 m** for the focused alternate, **0.863 m** for Areeba and **0.812 m** for Haider. The gameplay screenshots show the real follow camera. Compression was sampled near furnishing and thresholds. The routes cannot establish that all manual orbits, narrow equipment-side views and lighting-dependent visual sorting are clear. No camera or player code changed.

[Abid west](Captures/Hospital_V2_734/28_Abid_West.png) · [Abid east](Captures/Hospital_V2_734/29_Abid_East.png) · [Areeba east](Captures/Hospital_V2_734/30_Areeba_East.png) · [Haider west](Captures/Hospital_V2_734/31_Haider_West.png)

Measurements used the production scene, PC quality, 944 × 414, Direct3D11, Intel UHD Graphics 620 and **16,191 MB detected RAM**. The public and patient replay waypoint sequences are comparable to the previous phase. The clinical test uses its own sequence including the revised approaches and a different start, so is directional evidence only. The West/East Emergency samples are separate workloads. CPU model remains the documented eighth-generation Core i5. SSD capacity was not remeasured.

| Route | Samples | Editor median / p95, ms | Main, ms | GPU, ms | SetPass | Profiler triangles | Texture Memory, MiB |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 7.3.3 public reference | 593 | 30.47 / 41.21 | 30.37 | 26.47 | 97 | 1,105,116 | 438.79 |
| 7.3.4 public replay | 1,083 | 15.96 / 25.60 | 15.97 | 16.57 | 95 | 1,133,690 | 474.37 |
| 7.3.3 patient reference | 1,577 | 22.47 / 32.91 | 22.39 | 19.62 | 71 | 591,148 | 436.78 |
| 7.3.4 patient replay | 2,972 | 11.44 / 18.04 | 11.43 | 12.21 | 74 | 661,130 | 472.37 |
| 7.3.3 clinical primary | 3,244 | 15.48 / 32.03 | 15.47 | 13.05 | 61 | 135,032 | 438.79 |
| 7.3.4 clinical route | 3,150 | 11.38 / 17.95 | 11.36 | 11.66 | 69 | 378,702 | 474.37 |
| Abid Emergency primary | 3,839 | 10.76 / 16.95 | 10.74 | 11.81 | 63 | 262,257 | 472.37 |
| Abid Emergency alternate | 1,386 | 12.65 / 19.53 | 12.65 | 11.92 | 74 | 487,801 | 472.38 |
| Areeba Emergency | 831 | 12.81 / 19.29 | 12.77 | 12.76 | 77 | 513,455 | 472.37 |
| Haider Emergency | 815 | 12.73 / 22.28 | 12.72 | 13.76 | 76 | 515,065 | 472.37 |

Batch counters were unavailable. Lower sampled times do not establish a furnishing-driven improvement. The prior **51.7% patient-route regression** remains open because this is another Editor session and the rendered counts and memory grew even as measured timing fell. Public and patient replay texture counters rose approximately **35.6 MiB**. Static prefab counts already show the two stretchers plus crash cart total **77,511 source triangles** before other new props or render passes. Camera coverage, Editor scheduling and shadow eligibility can change submissions. No matched visibility or shadow ablation was performed and no permanent optimization settings changed. Retain standalone profiling, occlusion and shadow diagnosis for Phase 7.3.6.

## Decisions and integrity

Review both gathered defaults, the E16 offset-brace detail and retention near the gathered weight, F2 plaque height and the hosted monitor angles. Carry forward complete manual camera and equipment checks, dynamic clearance around tight bay-side geometry, Stage 7.3.6 visual enrichment and performance work, and the recorded Phase 7.3.3 issues. Emergency is the only room added by this phase. Staff and Storage are untouched.

Final live verification reconciled **23 public + 29 patient + 33 clinical + 20 Emergency** connected roots, Hospital V2 saved in Edit Mode, W3 clear, 70 production prefabs and all four 2048 caps. Only the existing Furnishing parent gained a child when scene YAML was compared by file ID. All other published scene records were preserved. Temporary cameras, deployed curtain comparisons and the offset brace are absent. The gameplay harness was moved out of Assets into the ignored Library. Staff and Storage received no furnishings. This records the approved Emergency checkpoint.

`git diff --check` passed. Verified exact hashes for all 11 archived GLBs and four original 4K PNGs, 90 local review links, and byte identity plus 1280 × 800 decode for all 36 ZIP entries. Unity compiled and ran the Editor-only trial harness. After removing the harness from Assets, Unity reported that refresh had triggered compilation, then MCP failed to answer its state and Console checks. The final post-cleanup compilation and Console status remain unverified. The verified preflight baseline was zero errors and two existing CS0618 warnings in the unchanged Hale test setup.

## Permanent E16 support and publication gate

Rechecked the rail and live fluorescent bounds. Both E16 variants share the same new 164-triangle satin-steel brace mesh without changing root GUIDs or the existing curtain geometry. Rail contact is (−11.350, 2.648, −13.730), elbow (−11.670, 3.060, −13.730), and flange top Y 3.200. The 18 mm rod and 75 mm flange retain 62.5 mm lateral separation at the nearest fixture edge. The diagonal is below the fixture's Y 3.139 lower face and the return grille is outside the brace bounds. The residual overhang is 220 mm instead of 770 mm. This is an in-game visual and geometric check.

[Before](Captures/Hospital_V2_734/36_E16_BeforePermanent.png) · [After close-up](Captures/Hospital_V2_734/37_E16_PermanentClose.png) · [Flange clearance](Captures/Hospital_V2_734/38_E16_InstalledFlange.png) · [Wider assembly](Captures/Hospital_V2_734/39_E16_InstalledWide.png)

Unity finished compilation with zero errors and only the two existing CS0618 Hale setup warnings. All 105 roots, 70 prefab reference checks, empty W3, 11 archive hashes, all four original PNG blobs and 2048 caps passed. The Emergency sweep still found zero overlaps across 418 samples. Continue the E3/E5 narrow gap, E4 shortcut, manual camera and equipment clearance, visual enrichment and controlled performance investigation in Phase 7.3.6. Keep asset quality unchanged.
