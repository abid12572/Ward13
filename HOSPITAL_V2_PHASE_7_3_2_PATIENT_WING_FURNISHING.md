# Hospital V2 · Phase 7.3.2 Patient Wing Furnishing

**Status** Project-lead approved. All 29 placements and both magazines, gathered P18 as permanent default, P1B/A1/A3/A4/A5 mounts, A2 tabletop correction, and P1A/P25 standoffs are accepted. Phase 7.3.3 is authorized after publication.

[Visual gallery](HOSPITAL_V2_PHASE_7_3_2_VISUAL_REVIEW.html) · [20 review images ZIP](Captures/Hospital_V2_732_Review_Images.zip) · [Placement register](HOSPITAL_V2_PHASE_7_3_PLACEMENT_MAPPING.md)

## Published Phase 7.3.1 checkpoint

The project lead approved all 23 connected public furnishings, F1, both reception computer states, the documented mounting corrections and waste-bin facing. W3 remains reserved. The exact commit message was **Complete Hospital V2 Phase 7.3.1 public area furnishing**. Local HEAD and the directly queried GitHub branch `ward13_ai_development` matched at `9ba6af277e52d35b7df23cdc362480d20801642d` with a clean tree before patient-wing placement.

The Phase 7.3.1 aesthetic and gameplay follow-up remains scheduled for Phase 7.3.6. It includes lobby sparseness and environmental richness, sign readability at gameplay distance, contact shadows, manual door interaction, stairs and elevator, camera edge cases, navigation and standalone performance on the original 8 GB machine. [Public area approval](HOSPITAL_V2_PHASE_7_3_1_PUBLIC_FURNISHING.md)

## Installed scope

| Area | Expected | Actual, connected |
| --- | ---: | ---: |
| Patient Room 1 | 16 | 16 |
| Patient Room 2 | 6 | 6 |
| Patient Lounge | 7 | 7 |
| **New patient wing** | **29** | **29** |
| Previously approved public | 23 | 23 |
| **Permanent top-level furnishing instances** | **52** | **52** |

Patient Room 2 keeps its approved single bed. The lounge has exactly two magazines on L3. Only one P18 state is installed. Nested IV bag and pole components are included in the parent placement, as are curtain hardware and monitor brackets. The hierarchy extends `Furnishing/Patient_Wing` with `Patient_Room_01`, `Patient_Room_02` and `Patient_Lounge`. Parent transforms are neutral. Public hierarchy and instances are unchanged. [Approved D5 decisions](HOSPITAL_V2_D5_RECOVERED_REQUIREMENTS.md) · [Furnishing plan](HOSPITAL_V2_FURNISHING_PLAN.md)

## Placement record

Positions are scene metres. Floor furniture retains the approved X/Z anchors and resolves to finished-floor Y = 0. Yaw is Unity world Y rotation. Each bedside head uses prefab local −Z and faces west at yaw +90°. IV yaw −25° puts the existing local +Z hook toward the assigned bed side. The coffee table's local X long axis is rotated to north–south. L5 is set to yaw 0° at the scheduled interior corner.

| ID | Linked production prefab | Approved anchor or host | Installed XYZ / yaw | Measured support |
| --- | --- | --- | --- | --- |
| P1A | `PF_Cabinet_01_Clinical` | (-11.90, 13.49) X/Z | (-11.9000, 0.0000, 13.4900) / 0° | Finished floor Y 0 |
| P1B | `PF_HV2_Washbasin` | (-13.72, 13.37) X/Z · wall-mounted at rim reference Y 0.86 | (-13.7200, 0.8600, 13.1010) / 0° | (-13.7200, 0.8600, 13.1000) |
| P1C | `PF_HV2_WasteBin` | (-14.56, 13.55) X/Z | (-14.5600, 0.0000, 13.5500) / 0° | Finished floor Y 0 |
| P11 | `PF_Hospital_Bed` | (-18.35, 20.15) X/Z | (-18.3500, 0.0000, 20.1500) / 90° | Finished floor Y 0 |
| P12 | `PF_Hospital_Bed` | (-18.35, 16.40) X/Z | (-18.3500, 0.0000, 16.4000) / 90° | Finished floor Y 0 |
| P13 | `PF_Cabinet_03_Clinical` | (-19.10, 21.30) X/Z | (-19.1000, 0.0000, 21.3000) / 90° | Finished floor Y 0 |
| P14 | `PF_Cabinet_03_Clinical` | (-19.10, 17.56) X/Z | (-19.1000, 0.0000, 17.5600) / 90° | Finished floor Y 0 |
| P15 | `PF_IV_Pole_With_Bag` | (-17.15, 19.18) X/Z | (-17.1500, 0.0000, 19.1800) / -25° | Finished floor Y 0 |
| P16 | `PF_IV_Pole_With_Bag` | (-17.15, 15.43) X/Z | (-17.1500, 0.0000, 15.4300) / -25° | Finished floor Y 0 |
| P17 | `PF_Visitor_Chair` | (-12.50, 19.70) X/Z | (-12.5000, 0.0000, 19.7000) / -90° | Finished floor Y 0 |
| P19 | `PF_Visitor_Chair` | (-12.50, 16.25) X/Z | (-12.5000, 0.0000, 16.2500) / -90° | Finished floor Y 0 |
| P21 | `PF_Hospital_Bed` | (-18.35, 7.55) X/Z | (-18.3500, 0.0000, 7.5500) / 90° | Finished floor Y 0 |
| P22 | `PF_Cabinet_03_Clinical` | (-19.05, 8.68) X/Z | (-19.0500, 0.0000, 8.6800) / 90° | Finished floor Y 0 |
| P23 | `PF_IV_Pole_With_Bag` | (-17.13, 6.62) X/Z | (-17.1300, 0.0000, 6.6200) / -25° | Finished floor Y 0 |
| P24 | `PF_Visitor_Chair` | (-13.75, 10.85) X/Z | (-13.7500, 0.0000, 10.8500) / -90° | Finished floor Y 0 |
| P25 | `PF_Cabinet_01_Clinical` | (-16.60, 12.12) X/Z | (-16.6000, 0.0000, 12.1200) / 180° | Finished floor Y 0 |
| L1 | `PF_Waiting_Bench` | (-19.06, 0.20) X/Z | (-19.0600, 0.0000, 0.2000) / 90° | Finished floor Y 0 |
| L2 | `PF_Waiting_Bench` | (-19.06, 2.92) X/Z | (-19.0600, 0.0000, 2.9200) / 90° | Finished floor Y 0 |
| L3 | `PF_HV2_LoungeCoffeeTable` | (-16.42, 1.22) X/Z | (-16.4200, 0.0000, 1.2200) / 90° | Finished floor Y 0 |
| L4 | `PF_Visitor_Chair` | (-16.90, 3.68) X/Z | (-16.9000, 0.0000, 3.6800) / 180° | Finished floor Y 0 |
| L5 | `PF_HV2_LobbyPlant` | (-17.95, -2.12) X/Z | (-17.9500, 0.0000, -2.1200) / 0° | Finished floor Y 0 |
| P18 | `PF_HV2_Curtain_P18_Gathered` | (−17.575, 18.45) X/Z, rail Y≈2.63 | (-17.5750, 2.6300, 18.4500) / 0° | 3 ceiling hangers |
| A1 | `PF_HV2_PatientMonitor_Wall` | (−19.76, 20.15) X/Z, Y 1.55 | (-19.7990, 1.5500, 20.1500) / 90° | (-19.8000, 1.5500, 20.1500) |
| A3 | `PF_HV2_WallClock` | (−16.60, 13.18) X/Z, Y 2.32 | (-16.6000, 2.3200, 13.1010) / 0° | (-16.6000, 2.3200, 13.1000) |
| A4 | `PF_HV2_WallDispenser` | (−15.15, 13.18) X/Z, Y 1.36 | (-15.1500, 1.3600, 13.1010) / 0° | (-15.1500, 1.3600, 13.1000) |
| A5 | `PF_HV2_PatientRoomNoticeboard` | (−19.76, 9.70) X/Z, Y 1.95 | (-19.7990, 1.9500, 9.7000) / 90° | (-19.8000, 1.9500, 9.7000) |
| A2 | `PF_HV2_PatientFile` | (−18.93, 21.49) X/Z, on P13 | (-19.1000, 0.6310, 21.4250) / 90° | P13 local=(-0.1250, 0.6310, 0.0000) localYaw=0.0 |
| L3.magazines.1 | `PF_Magazine_QuietGarden` | On L3 | (-16.4450, 0.4280, 1.4900) / -73° | L3 local=(-0.2700, 0.4280, -0.0250) localYaw=-163.0 |
| L3.magazines.2 | `PF_Magazine_QuietGarden` | On L3 | (-16.3950, 0.4280, 0.9700) / -104° | L3 local=(0.2500, 0.4280, 0.0250) localYaw=-194.0 |

### Mount and host corrections

- **P1B** is a wall-hung basin with plumbing below the rim, so placing its root at the floor would bury the plumbing and leave its backing unsupported. Its X and north-facing orientation are unchanged. The root moved from Z 13.370 to **13.101 m**, toward the wall plane at Z 13.100. Rim reference Y is **0.860 m**. The 269 mm move is a wall-mount correction from the scheduled envelope's centre. It does not move a floor-standing anchor. Review the mount height and correction together.
- **A1 and A5** moved **39 mm west** to X −19.799. **A3 and A4** moved **79 mm south** to Z 13.101. Their heights, other horizontal axis and facing are unchanged. A1 retains its approved static display. A3's prefab has a small existing rear inset, as seen in the placement view.
- **A2** moved from X/Z (−18.93, 21.49) to **(−19.10, 21.425)**. With its east-facing cover, the approved point would overhang the east and north edges of P13. The installed file rests at measured Y **0.631 m**. Whole-book extents fit the tabletop, and the remaining edge margin is about 20 mm on the north side. It remains decorative.
- **L3 magazines** rest at measured Y **0.428 m**, with relative positions (−0.270, 0.428, −0.025) and (0.250, 0.428, 0.025), and relative yaw −163° and −194° respectively. They fit the tabletop with separate readable covers.
- **P1A and P25** exceed their nominal depth envelopes by about 47 and 27 mm. At the unchanged anchors, collider-back to measured wall-face gaps are **66.5 mm** and **456.5 mm**, respectively. Neither penetrates architecture. Front approach is open and the prefab drawer faces remain accessible visually. Drawers are static. P25's larger standoff is part of the approved anchor and remains available for aesthetic review.

## P18, clinical support and appearance

P18 sits at (−17.575, 2.630, 18.450), with its track along world X. The scheduled three hanger locations meet the measured ceiling plane at **Y = 3.200 m**. The gathered cloth clears the finished floor by approximately **0.255 m**. The nearest relevant fluorescent fixture edges start at Z 19.825 or end at Z 15.675, outside the track and hanger line at Z 18.45. Reviewed rail, runners and ceiling backing under existing lights. Both deployed faces were captured with an isolated temporary prefab instance in the actual room. The deployed curtain visually separates the bays. The **gathered** state preserves sightlines, does not place visual cloth across the bed-bay walking line and remains provisionally installed. Confirm this default during review.

All three beds use clinical bedding and face west at the head. Wheels, pole bases and cabinet feet meet the finished floor. A 0.40 m capsule sweep toward each bed foot hit its own blocking collider after 0.461 m from the sample start. The three IV bag origins coincide with their hook anchors. Their transparent bags, caps and tubing appear attached in close and opposite gameplay-distance views. Tubing is fine and becomes difficult to read against some backgrounds. No severe transparency sorting or apparent bed/cabinet penetration was observed in the sampled views. A dedicated orbit sweep around every bag remains open. [Rail and hangers](Captures/Hospital_V2_732/08_P18_Rail.png) · [IV close-up](Captures/Hospital_V2_732/10_IV_Close.png) · [IV opposite view](Captures/Hospital_V2_732/20_IV_Bay_Gameplay_Distance.png)

The clinical cabinets retain sage fronts, the lounge uses the approved warm table finish, and the monitor and magazine artwork is unchanged. Reviewed the furnishings on the existing green floor and white walls under the hospital lighting. No pink assets or obvious z-fighting were observed. Contact shadows and realism remain Phase 7.3.6 review items.

## Collision and gameplay

- Detected zero furnishing penetrations above **5 mm** in the collider-overlap checks. Finished-floor support and intended mount contact were excluded. Rechecked W3 with no occupied volume. No necessary collider was disabled.
- Sampled **418 poses across 22 leaf colliders** for the existing door inventory, including the 10 operable doors in the production construction hierarchy. Each sampled collider had 19 poses across its configured rotation. There were **zero intersections above 2 mm** with new-wing colliders. D02 and D03 are wooden singles. D04 is the hospital double. Pose tests cover the same sweep on opening and closing. A separate live close/reopen cycle was not exercised.
- Abid used the actual Character Selection flow and normal keyboard and mouse events. He reached **12 public replay checkpoints and 35 patient-route checkpoints**, grounded at each reached checkpoint. Actual E input opened **D02, D03 and D04** with measured leaf deltas near 85°. He crossed into each room, walked both PR1 bays near the bedside equipment and curtain, walked the single-bed room, circled the lounge table and returned through the west corridor. No controller positions were assigned.
- Areeba and Haider each spawned as the sole controller, followed the North Gallery approach, opened D02 with E, entered PR1 and reached the bed approach grounded. Their shorter runs did not repeat PR2 and the lounge.
- The existing camera followed the live route and retained visible player framing in both captured rooms. The lowest sampled camera-to-target distance was **0.593 m** during the patient route, so the route passed but a focused doorway and bed-side camera review remains open. Manual wall-clipping, edge-of-rail framing and all-angle IV sorting are unverified.
- No NavMesh bake or navigation configuration change was made. Retain final occupied-room route and NavMesh validation for Phase 7.3.6.

[Door and footprint evidence](Captures/Hospital_V2_732/18_PatientWing_Clearance.png) · [Patient room gameplay](Captures/Hospital_V2_732/16_PatientWing_Play.png) · [Lounge gameplay](Captures/Hospital_V2_732/17_Lounge_Play.png)

## Focused Editor Play Mode performance

Both new samples used the actual furnished scene, **PC quality**, **944 × 414**, Intel UHD Graphics 620 and **16,191 MB RAM detected**. The public replay used the recorded 12 public waypoints with equivalent settings. Path and timing differ slightly because keyboard events drive the controller at variable frame intervals. The patient route is a separate workload.

| Metric | Phase 7.3.1 public reference | Phase 7.3.2 public replay | Phase 7.3.2 patient route |
| --- | ---: | ---: | ---: |
| Samples | 711 | 628 | 2,098 |
| Median Editor update interval | 23.83 ms | 29.92 ms | 14.81 ms |
| 95th-percentile interval | 37.40 ms | 39.74 ms | 30.46 ms |
| Median main thread | 23.88 ms | 29.97 ms | 14.82 ms |
| Median GPU frame counter | 20.21 ms | 26.11 ms | 12.61 ms |
| Median SetPass | 77 | 87 | 68 |
| Median rendered triangles | 298,278 | 711,990 | 412,940 |
| Median Profiler Texture Memory | 319.60 MiB | 438.68 MiB | 436.68 MiB |
| Batches count | Unavailable | Unavailable | Unavailable |

The comparable public replay was about **6.09 ms slower at the median update interval**. Increased render submissions and loaded texture memory coincide with adding three bed assemblies, IV equipment, cabinets and the curtain. The higher triangle counter includes rendering passes. Shared scene visibility and shadow submissions are candidates for follow-up. The sample does not isolate a specific cause or indicate whether occlusion or asset-level changes would help. The patient route's lower time is a different camera workload. No global optimization changes, standalone FPS or 8 GB performance claims were made.

## Remaining decisions and integrity

Review acceptance of the gathered P18 default, the wall-hung basin mount, A2 host offset and cabinet standoffs. E16 Emergency east bay retains approximately **0.77 m unsupported south rail overhang** and fluorescent fixture clearance to validate. Its approved offset-support proposal remains for future implementation. F2–F3, S1, X4, X2, nurse station sightlines, further retention, other curtain states, final sweeps, camera, navigation and occupied-hospital profiling remain scheduled. Phase 7.3.3 has not started.

The scene change is limited to the 29 linked placements and their organizational hierarchy. Other scenes, original architecture, lighting, layout coordinates, production asset definitions, gameplay and packages remain unchanged. The temporary comparison and camera objects were removed. The test harness was moved into the ignored Library outside Unity Assets. This report records the approved patient-wing checkpoint.

Final Unity verification found Hospital V2 saved in Edit Mode, 52 connected placements, all 70 production prefabs, an empty W3 query and four 2048² atlas imports. The 11 archived GLB hashes and all four original 4K PNG blobs match. Compilation finished with zero errors and two existing CS0618 warnings in `Ward13HaleTestSetup.cs` at lines 100 and 167. `git diff --check` passed. The 55 review links resolve and all 20 ZIP entries match the original capture bytes.

## Approved carry-forward

Phase 7.3.6 retains PR1 visual richness, PR2 sparseness, lounge atmosphere and density, the P25 wall-alignment trial, public visual enrichment, contact shadows, sign readability, manual camera edge cases, all-angle IV transparency, live door closing and reopening, full routes for all three characters, stairs and elevator, occupied NavMesh and standalone performance. The development target is now the eighth-generation Core i5, UHD 620, 16 GB RAM and nominal 256 GB SSD. The SSD specification was assumed unchanged. Historical benchmark configurations are preserved.
