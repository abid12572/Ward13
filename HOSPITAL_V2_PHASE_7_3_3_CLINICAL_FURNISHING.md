# Hospital V2 · Phase 7.3.3 Clinical Area Furnishing

**Status** Project-lead approved. All 33 clinical transforms, T8 gathered permanently, N1.PC1 ON, N1.PC2 OFF, C1.PC and X2.PC ON, F3 and its plaque, both trolley mounts and X4.D10 are accepted. Phase 7.3.4 is authorized after publication.

[Visual gallery](HOSPITAL_V2_PHASE_7_3_3_VISUAL_REVIEW.html) · [Review screenshots ZIP](Captures/Hospital_V2_733_Review_Images.zip) · [Placement register](HOSPITAL_V2_PHASE_7_3_PLACEMENT_MAPPING.md)

## Published checkpoint and hardware

Phase 7.3.2 was approved and published under `ee716c47406ea5de30c96bf31b38210758d52b6f` on `ward13_ai_development`, using **Complete Hospital V2 Phase 7.3.2 patient wing furnishing**. The direct GitHub query matched and the tree was clean before clinical placement. The approval includes all 29 patient-wing assets, permanent gathered P18, documented mounting corrections and hosted accessories, and the P1A/P25 standoffs. P25 wall alignment remains a Phase 7.3.6 trial.

The active development target is an eighth-generation Intel Core i5 with Intel UHD Graphics 620, **16 GB RAM**, and a nominal 256 GB SSD assuming storage is unchanged. Historical measurements retain their original descriptions. The updated target does not change the need to profile the integrated GPU.

## Clinical inventory and positioning

| Area | Expected | Actual |
| --- | ---: | ---: |
| Nurse Station | 6 | 6 |
| Treatment | 12 | 12 |
| Consultation | 6 | 6 |
| Examination | 9 | 9 |
| **New connected clinical instances** | **33** | **33** |
| Prior approved public and patient-wing instances | 52 | 52 |
| **Cumulative connected instances** | **85** | **85** |

The 33 roots represent 30 scheduled requirements because F3 comprises two prefabs and X4.D10 comprises three. Organizational transforms are neutral under `Furnishing/Clinical_Areas`. Floor anchors were retained. North and east denote +Z and +X. Beds use local −Z for head, so Treatment beds at yaw 180° face north at the head. The Examination couch uses local −Z and faces east at yaw −90°. T6/T7 use 55° so the existing hook points toward the assigned bed side. The desk modesty panels face the visitor side in Consultation and the side away from staff at X2.

| ID | Linked prefab | Approved anchor or host | Installed XYZ (m) / yaw | Support or host-local transform |
| --- | --- | --- | --- | --- |
| N1 | `PF_HV2_NurseObservationDesk` | (-3.47, -1.72) X/Z | (-3.4700, 0.0000, -1.7200) / 90° | Finished floor Y 0 |
| N2 | `PF_Visitor_Chair` | (-4.46, -2.17) X/Z | (-4.4600, 0.0000, -2.1700) / 90° | Finished floor Y 0 |
| N3 | `PF_Visitor_Chair` | (-4.46, -1.27) X/Z | (-4.4600, 0.0000, -1.2700) / 90° | Finished floor Y 0 |
| N4 | `PF_Cabinet_01_Clinical` | (-7.37, -2.45) X/Z | (-7.3700, 0.0000, -2.4500) / 0° | Finished floor Y 0 |
| T1 | `PF_Hospital_Bed` | (-3.85, 19.10) X/Z | (-3.8500, 0.0000, 19.1000) / 180° | Finished floor Y 0 |
| T2 | `PF_Hospital_Bed` | (5.35, 19.10) X/Z | (5.3500, 0.0000, 19.1000) / 180° | Finished floor Y 0 |
| T3 | `PF_HV2_MedicalCart` | (-2.72, 20.20) X/Z | (-2.7200, 0.0000, 20.2000) / 180° | Finished floor Y 0 |
| T4 | `PF_HV2_MedicalCart` | (6.47, 20.20) X/Z | (6.4700, 0.0000, 20.2000) / 180° | Finished floor Y 0 |
| T5 | `PF_Cabinet_01_Clinical` | (-5.63, 21.65) X/Z | (-5.6300, 0.0000, 21.6500) / 180° | Finished floor Y 0 |
| T6 | `PF_IV_Pole_With_Bag` | (-4.85, 18.36) X/Z | (-4.8500, 0.0000, 18.3600) / 55° | Finished floor Y 0 |
| T7 | `PF_IV_Pole_With_Bag` | (4.29, 18.36) X/Z | (4.2900, 0.0000, 18.3600) / 55° | Finished floor Y 0 |
| C1 | `PF_HV2_ClinicalDesk` | (15.65, 7.10) X/Z | (15.6500, 0.0000, 7.1000) / 180° | Finished floor Y 0 |
| C2 | `PF_Visitor_Chair` | (15.65, 8.21) X/Z | (15.6500, 0.0000, 8.2100) / 180° | Finished floor Y 0 |
| C3 | `PF_Visitor_Chair` | (15.14, 5.99) X/Z | (15.1400, 0.0000, 5.9900) / 0° | Finished floor Y 0 |
| C4 | `PF_Visitor_Chair` | (16.14, 5.99) X/Z | (16.1400, 0.0000, 5.9900) / 0° | Finished floor Y 0 |
| C5 | `PF_Cabinet_01_Warm` | (18.55, 1.98) X/Z | (18.5500, 0.0000, 1.9800) / 0° | Finished floor Y 0 |
| X1 | `PF_HV2_ExaminationCouch` | (16.65, -0.86) X/Z | (16.6500, 0.0000, -0.8600) / -90° | Finished floor Y 0 |
| X2 | `PF_HV2_ClinicalDesk` | (15.70, -5.86) X/Z | (15.7000, 0.0000, -5.8600) / 180° | Finished floor Y 0 |
| X3 | `PF_Visitor_Chair` | (15.70, -4.72) X/Z | (15.7000, 0.0000, -4.7200) / 180° | Finished floor Y 0 |
| X4 | `PF_Cabinet_01_Clinical` | (18.56, -6.20) X/Z | (18.5600, 0.0000, -6.2000) / 0° | Finished floor Y 0 |
| X5 | `PF_HV2_MedicalCart` | (18.86, -1.66) X/Z | (18.8600, 0.0000, -1.6600) / -90° | Finished floor Y 0 |
| T8 | `PF_HV2_Curtain_T8_Gathered` | (3.48, 19.09) X/Z, rail Y≈2.63 | (3.4800, 2.6300, 19.0900) / -90° | Rail |
| F3 | `PF_HV2_FireExtinguisher` | (−5.95, 13.16) X/Z, Y 1.15 extinguisher | (-5.9500, 1.1500, 13.1010) / 0° | (-5.9500, 1.1500, 13.1000) |
| F3.Plaque | `PF_HV2_ExtinguisherPlaque` | F3 wall anchor, plaque above unit | (-5.9500, 1.6500, 13.1010) / 0° | (-5.9500, 1.6500, 13.1000) |
| N1.PC1 | `PF_HV2_Workstation_On` | near (−3.47, −2.14) X/Z · actual tabletop | (-3.4700, 0.7500, -2.1400) / -90° | N1 local (0.4200, 0.7500, 0.0000) yaw 180.0 |
| N1.PC2 | `PF_HV2_Workstation_Off` | near (−3.47, −1.31) X/Z · actual tabletop | (-3.4700, 0.7500, -1.3100) / -90° | N1 local (-0.4100, 0.7500, 0.0000) yaw 180.0 |
| C1.PC | `PF_HV2_Workstation_On` | near (15.65, 7.15) X/Z · actual tabletop | (15.6500, 0.7500, 7.1500) / 0° | C1 local (0.0000, 0.7500, -0.0500) yaw 180.0 |
| X2.PC | `PF_HV2_Workstation_On` | near (15.70, −5.86) X/Z · actual tabletop | (15.7000, 0.7500, -5.8600) / 0° | X2 local (0.0000, 0.7500, 0.0000) yaw 180.0 |
| T3.monitor | `PF_HV2_PatientMonitor_Trolley` | On T3 tray top | (-2.7200, 0.5720, 20.2000) / 180° | T3 local (0.0000, 0.5720, 0.0000) yaw 0.0 |
| T4.monitor | `PF_HV2_PatientMonitor_Trolley` | On T4 tray top | (6.4700, 0.5720, 20.2000) / 180° | T4 local (0.0000, 0.5720, 0.0000) yaw 0.0 |
| X4.D10.1 | `PF_HV2_BloodPressureMonitor` | On X4 tabletop | (18.2800, 0.7116, -6.1900) / 0° | X4 local (-0.2800, 0.7116, 0.0100) yaw 0.0 |
| X4.D10.2 | `PF_HV2_Stethoscope` | On X4 tabletop | (18.6500, 0.7116, -6.1500) / 12° | X4 local (0.0900, 0.7116, 0.0500) yaw 12.0 |
| X4.D10.3 | `PF_HV2_PulseOximeter` | On X4 tabletop | (18.8800, 0.7116, -6.2500) / 0° | X4 local (0.3200, 0.7116, -0.0500) yaw 0.0 |

## Room findings

- **Nurse Station.** Both workstation roots rest on N1 at Y 0.750 m and face west toward seated staff. The workstation pairs are laterally aligned with the staff chairs within 30–40 mm. There is roughly 0.35 m between chair front and desk edge in plan, so pullback and seated knee clearance should be checked manually. Both monitors sit below the glazed opening. From the Y 1.28 m seated views, the existing sill and glazing height limit the view primarily to the upper corridor. The furniture itself does not intersect the glazing or cover its opening. Leave the anchors intact. Standing view and the existing open D05 frame provide broader awareness. N1.PC1 is provisionally on, N1.PC2 off to keep one active staff display without adding another bright screen. Physical monitor height is identical in either state. The static cables remain within the worktop area in the reviewed views. N4's rear gap is 126.5 mm.
- **Treatment.** Both monitor retention plates sit at Y 0.572 m on the measured upper shelves, centered on the 0.420 × 0.300 m tray footprints. Plates measure 0.330 × 0.182 m and face the bay side. Nominal plan margins are 45 mm at the side edges and 59 mm end-to-end per edge before the lip. The rear push grip is clear of the centered base. Grounded beds and poles retain original rails and hook/bag relationships. The IV tubing is fine at a distance, with no severe sorting defect visible in the sampled stills. Full orbit and retention verification remain open.
- **T8.** Both states were captured from the same position in the furnished room. The deployed state adds privacy but screens the east bay and places visual cloth across the approach. The **gathered** state is provisionally installed to preserve access and visibility. The center remains (3.480, 2.630, 19.090) with local X turned onto world Z. All three scheduled hanger probes reached the actual ceiling at Y 3.200 m. Runner and rail alignment and hem clearance were visible in the comparison. No support or fixture intersection was visible in the reviewed frames. The previously approved E16 offset-support proposal, its approximately 0.77 m unsupported south rail overhang and fluorescent fixture clearance remain Phase 7.3.4 items.
- **F3.** Measured wall Z 13.100 m. Moved the extinguisher and plaque **59 mm toward backing** to Z 13.101 m with original north facing. The extinguisher uses Y 1.150 m. The plaque uses Y 1.650 m, matching the F1 precedent. Measured complete installed projection **216.4 mm** leaves **3.6 mm** under the limit. No sweep intersection detected.
- **Consultation.** C1.PC on, with clinician and visitor chairs facing the table. It sits at Y 0.750 m, local Z −0.050 m from the desk center. Desk knee space and the two visitor positions are retained. The center monitor partially interrupts the direct clinician-to-visitor sightline. Neither chair was moved. C5 retains warm laminate and its 7 mm nominal depth excess. The measured 556.5 mm rear gap shows that it does not touch the backing wall at the approved anchor.
- **Examination.** Couch step and supports are intact. The fixed geometry check found no doorway or wall conflict. X2 retains its 20 mm nominal depth margin and clinical desk at the approved anchor. Its workstation rests at Y 0.750 m, facing north. X4 retains its ~7 mm nominal depth excess and has 376.5 mm measured rear gap. The BP monitor, stethoscope and oximeter all remain connected and rest at Y 0.7116 m on the X4 cabinet with separate footprints. Their support and recognizable detail are visible in the close-up. X5 is trolley-only.
- **Collision.** Geometric testing found no non-floor furnishing penetration over 5 mm and no furnishing intersection over 2 mm in 418 sampled poses across 22 existing door leaf colliders. W3 was empty. Floor anchors, collider files, lights, room geometry and navigation configuration are unchanged. These sampled sweeps do not replace live door checks.

## Live trial and performance

Abid completed the separate public and patient replays using Character Selection, normal spawned controller, Input System keyboard/mouse events and the actual follow camera. On the clinical run, a revised approach entered the intentionally open D05 Nurse Station frame and exercised desk circulation. Live E opened D06, D09 and D10 with approximately 85° measured leaf rotations. Abid reached both treatment bays and T8, the clinician and visitor approaches, the examination couch and X4. A direct Consultation shortcut stalled near (14.475, 7.427) X/Z at the desk/seat approach. A direct Examination shortcut stalled at (16.349, −4.699) near X3. A separate live retry traversed the south and east sides of the consultation desk and left Examination via the aisle east of the chair, returning through D10 to the concourse. No furniture anchors moved. Areeba and Haider each spawned as the sole controller, opened D06 and reached the west treatment bay grounded. They did not repeat every room. Live close/reopen cycles and manual camera edge cases remain pending.

The minimum camera-to-target sample was 0.672 m on the first clinical run and 0.967 m on the alternate route. All four clinical gameplay views were captured from the real follow camera. These are automated samples; they do not establish that every orbit, wall corner or IV crossing is free of camera compression.

Unity Editor Play Mode used 944 × 414 Game View, PC quality, Direct3D11, Intel UHD Graphics 620 and 16,191 MB detected RAM. Public and patient replays used the previous route definitions. The clinical metrics include the primary run's stalled direct shortcuts, so the alternate route is shown separately. The first clinical approach following the patient run was abandoned at the Nurse Station south wall, and excluded from the clinical measurements. Public and patient samples preceding it were complete.

| Metric | 7.3.2 Public | 7.3.3 Public | 7.3.2 Patient | 7.3.3 Patient | Clinical primary | Clinical alternate |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Samples | 628 | 593 | 2,098 | 1,577 | 3,244 | 1,015 |
| Editor median interval (ms) | 29.92 | 30.47 | 14.81 | 22.47 | 15.48 | 17.01 |
| Editor 95th percentile (ms) | 39.74 | 41.21 | 30.46 | 32.91 | 32.03 | 29.76 |
| Main thread median (ms) | 29.97 | 30.37 | 14.82 | 22.39 | 15.47 | 16.98 |
| GPU counter median (ms) | 26.11 | 26.47 | 12.61 | 19.62 | 13.05 | 14.38 |
| SetPass median | 87 | 97 | 68 | 71 | 61 | 65 |
| Rendered triangles median | 711,990 | 1,105,116 | 412,940 | 591,148 | 135,032 | 202,280 |
| Profiler texture memory median (MiB) | 438.68 | 438.79 | 436.68 | 436.78 | 438.79 | 432.80 |

Batch counts were unavailable. The public median interval increased 1.8%. The patient replay interval increased 51.7%, with GPU counter up 7.01 ms and triangles up about 43% despite only 0.10 MiB change in the sampled texture counter. The focused investigation counted 206 enabled clinical renderers and 119,292 asset triangles, with 190 renderers and 117,408 triangles eligible for shadows. Treatment contributes 69,618 asset triangles, including two beds and IV assemblies. The examination set adds 27,484. Simple center rays from two patient-route viewpoints found walls or doors before all 116 and 120 nearby tested renderer centers, and 171 of 196 at a North Gallery point. This confirms substantial architectural occlusion in those samples. Ray tests cannot determine actual render or shadow submissions behind those barriers. Additional view and shadow work is a plausible contributor given the GPU and triangle increase. There was no standalone frame capture or matched pass-level ablation, so exact contributors and repeatability of the patient regression remain open. No global or production-asset settings were changed.

## Open decisions and integrity

Review approval of the T8 gathered default, the workstation static states, F3 plaque height, diagnostics arrangement and the seated Nurse Station sightline limitation. Deferred items include aesthetic enrichment, P25 wall alignment, lighting/contact shadow polish, sign readability, remaining camera/IV orbit checks, comprehensive live door cycles, stairs/elevator, NavMesh and 16 GB standalone profiling. Emergency, Staff and Storage were not furnished.

The final integrity checks found Hospital V2 saved in Edit Mode and all 85 connected roots. Comparing Unity YAML by local record ID against the published checkpoint found only the existing Furnishing transform gained a child. All other existing serialized scene records stayed byte-equivalent after newline normalization. All 70 prefabs, both approved earlier groups, clear W3, four active 2048 caps and the exact four original 4K PNG blobs remain intact. All 11 original GLB archive hashes match. The test harness was removed from Assets and saved in ignored Library. Temporary cameras and the deployed comparison object were destroyed. Only authorized scene, documentation and captures remain in the unstaged working tree. This record describes the approved clinical checkpoint.

`git diff --check` passed, 62 review links resolved, and all 28 PNGs decoded at 1280 × 800 and matched the ZIP entries byte for byte. The Editor compiled the trial harness and ran the tests. Unity MCP verified the saved scene in Edit Mode and then stopped responding during the post-cleanup refresh. The final post-cleanup compilation and Console message count could not be confirmed through MCP. The harness source is absent from Assets and used an Editor-only location during the tests. The prior baseline includes two CS0618 warnings in the unchanged Hale test setup.

## Publication verification and Phase 7.3.6 backlog

Unity MCP reconnected after the earlier refresh. Hospital V2 was saved in Edit Mode, compilation was idle, and the Console had zero errors and only the same two CS0618 warnings from the unchanged Hale test setup. The trial harness was absent from Assets and the loaded assemblies. All 85 connections, 70 prefabs, four 2048 imports, four original 4K PNGs, 11 archived GLBs and clear W3 were verified. The named Temporary_Apron_Boundary is existing architecture from the published baseline.

- Nurse Station: seated observation, desk and chair ergonomics and approximately 0.35 m clearance, environmental richness, N4 alignment.
- Treatment: visual emptiness, equipment distribution, IV transparency orbit and retention.
- Consultation: C5 alignment at the measured 556.5 mm rear gap, workstation offset trial, stalled shortcut and room detail.
- Examination: X4 alignment at 376.5 mm, X3 clearance, preserve X2 nominal margin, improve detail around couch and trolley.
- Global: P25 wall alignment, environmental storytelling and accessories, contact shadows, sign readability, manual camera edge cases, all-angle IV review, live door cycles, stairs and elevator, NavMesh, occlusion and shadow submission investigation, matched ablation, justified LOD/renderer optimization and standalone profiling on the 16 GB target.

The patient-route median rose from 14.81 to 22.47 ms, about 51.7%. Occlusion and shadow work remain hypotheses. Preserve asset quality.
