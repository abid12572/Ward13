# Hospital V2 Phase 7.3.5 Staff and Storage furnishing

**Project-lead approved. Final Unity verification passed.** Phase 7.3.4 was published at `af77c1d3a43d45c54e7d0428cdae7fbb5a8d422d`. The direct remote query returned that same hash after resumption.

## Emergency checkpoint

E8 and E16 are permanently gathered. The connected E16 prefab uses a shared 164-triangle offset brace with an 18 mm rod and a 75 mm flange. The alternate deployed prefab uses the same support geometry. The rail contact is at (-11.350, 2.648, -13.730), the elbow at (-11.670, 3.060, -13.730), and the upper face meets the ceiling at Y = 3.200 m. The remaining south overhang is 220 mm compared with 770 mm before the correction. Measured horizontal flange clearance to the fluorescent housing is 62.5 mm. The diagonal passes below the housing, and the measured brace bounds clear the return grille. The Emergency publication preflight reported zero Console errors, two existing Hale compiler warnings, unchanged earlier placements and 105 connected furnishing roots.

## Installation

| Area | Expected | Connected |
|---|---:|---:|
| Public | 23 | 23 |
| Patient wing | 29 | 29 |
| Clinical | 33 | 33 |
| Emergency | 20 | 20 |
| Staff | 11 | 11 |
| Storage | 17 | 17 |
| Total | 133 | 133 |

Neutral Staff and Storage groups preserve production prefab links. Hosted props are separately identifiable links in their area group. The table records their physical host and local transforms. The finished floor is Y = 0. Measurements below use metres and Unity yaw. S2–S5 use the approved 100 mm outward correction. Other floor anchors and all chair facings are unchanged. A8 moved 39 mm along its mount normal only. Its back sits at Z = −22.299 against backing at −22.300 with a nominal 1 mm reveal.

| ID | Prefab | Design anchor XYZ | Installed XYZ | Yaw | Floor, backing, or host-local XYZ/yaw |
|---|---|---|---|---:|---|
| S1 | PF_Table | (11.7700, 0.0000, -18.7000) | (11.7700, 0.0000, -18.7000) | 0° | Hospital_Floor_40x45 |
| S2 | PF_Visitor_Chair | (11.2000, 0.0000, -17.9100) | (11.2000, 0.0000, -17.8100) | 180° | Hospital_Floor_40x45 |
| S3 | PF_Visitor_Chair | (12.3400, 0.0000, -17.9100) | (12.3400, 0.0000, -17.8100) | 180° | Hospital_Floor_40x45 |
| S4 | PF_Visitor_Chair | (11.2000, 0.0000, -19.4900) | (11.2000, 0.0000, -19.5900) | 0° | Hospital_Floor_40x45 |
| S5 | PF_Visitor_Chair | (12.3400, 0.0000, -19.4900) | (12.3400, 0.0000, -19.5900) | 0° | Hospital_Floor_40x45 |
| S6 | PF_HV2_StaffLockers | (15.0000, 0.0000, -18.8700) | (15.0000, 0.0000, -18.8700) | -90° | Hospital_Floor_40x45 |
| S7 | PF_Cabinet_01_Warm | (11.7700, 0.0000, -21.5400) | (11.7700, 0.0000, -21.5400) | 0° | Hospital_Floor_40x45 |
| S8 | PF_HV2_WaterDispenser | (14.6000, 0.0000, -21.5100) | (14.6000, 0.0000, -21.5100) | 0° | Hospital_Floor_40x45 |
| K1 | PF_HV2_SupplyShelving | (16.0200, 0.0000, -16.0900) | (16.0200, 0.0000, -16.0900) | 90° | Hospital_Floor_40x45 |
| K2 | PF_HV2_SupplyShelving | (16.0200, 0.0000, -19.4800) | (16.0200, 0.0000, -19.4800) | 90° | Hospital_Floor_40x45 |
| K3 | PF_HV2_SupplyShelving | (19.4700, 0.0000, -16.0900) | (19.4700, 0.0000, -16.0900) | -90° | Hospital_Floor_40x45 |
| K4 | PF_HV2_SupplyShelving | (19.4700, 0.0000, -19.4800) | (19.4700, 0.0000, -19.4800) | -90° | Hospital_Floor_40x45 |
| K5 | PF_Cabinet_02_Warm | (17.7500, 0.0000, -21.8500) | (17.7500, 0.0000, -21.8500) | 0° | Hospital_Floor_40x45 |
| A8 | PF_HV2_StaffNoticeboard | (13.1800, 1.8200, -22.2600) | (13.1800, 1.8200, -22.2990) | 0° | (13.1800, 1.8200, -22.3000) |
| S7.mugs.1 | PF_HV2_StaffMug | See host | (11.5300, 0.7116, -21.5050) | 18° | S7 local (-0.2400, 0.7116, 0.0350) yaw 18 |
| S7.mugs.2 | PF_HV2_StaffMug | See host | (11.9700, 0.7116, -21.5650) | -24° | S7 local (0.2000, 0.7116, -0.0250) yaw -24 |
| K1.cartons.1 | PF_HV2_SupplyCarton | See host | (16.0260, 0.9520, -15.5000) | 90° | K1 local (-0.5900, 0.9520, 0.0060) yaw 0 |
| K1.cartons.2 | PF_HV2_SupplyCarton | See host | (16.0070, 0.9520, -16.5500) | 90° | K1 local (0.4600, 0.9520, -0.0130) yaw 0 |
| K1.linen.1 | PF_HV2_FoldedLinen | See host | (16.0380, 0.5740, -16.1100) | 92° | K1 local (0.0200, 0.5740, 0.0180) yaw 2 |
| K2.cartons.1 | PF_HV2_SupplyCarton | See host | (16.0260, 0.9520, -18.8900) | 90° | K2 local (-0.5900, 0.9520, 0.0060) yaw 0 |
| K2.cartons.2 | PF_HV2_SupplyCarton | See host | (16.0070, 0.5740, -19.9400) | 90° | K2 local (0.4600, 0.5740, -0.0130) yaw 0 |
| K2.linen.1 | PF_HV2_FoldedLinen | See host | (16.0380, 1.3300, -19.5000) | 87° | K2 local (0.0200, 1.3300, 0.0180) yaw -3 |
| K3.cartons.1 | PF_HV2_SupplyCarton | See host | (19.4640, 0.9520, -16.6800) | 270° | K3 local (-0.5900, 0.9520, 0.0060) yaw 0 |
| K3.cartons.2 | PF_HV2_SupplyCarton | See host | (19.4830, 0.9520, -15.6300) | 274° | K3 local (0.4600, 0.9520, -0.0130) yaw 4 |
| K3.linen.1 | PF_HV2_FoldedLinen | See host | (19.4520, 1.3300, -16.0700) | 272° | K3 local (0.0200, 1.3300, 0.0180) yaw 2 |
| K4.cartons.1 | PF_HV2_SupplyCarton | See host | (19.4640, 0.9520, -20.0700) | 270° | K4 local (-0.5900, 0.9520, 0.0060) yaw 0 |
| K4.cartons.2 | PF_HV2_SupplyCarton | See host | (19.4830, 0.5740, -19.0200) | 270° | K4 local (0.4600, 0.5740, -0.0130) yaw 0 |
| K4.linen.1 | PF_HV2_FoldedLinen | See host | (19.4520, 0.5740, -19.4600) | 272° | K4 local (0.0200, 0.5740, 0.0180) yaw 2 |

## Staff seating trials

### Final installed arrangement

The project lead approved all 28 Staff and Storage placements, the 100 mm chair adjustment, A8's 39 mm mounting correction, the complete Storage arrangement and the six gated 7.3.6 subphases. Environmental enrichment is deferred to 7.3.6D.

Live geometry measured 22.8 mm projected front gap on each chair, 1.3272 m from either south chair to the cabinet along Z, and at least 2.1316 m lateral span from the chairs to the lockers. All four floor rays hit at the finished floor and the renderer bottoms are at Y = 0. The full regression sweep covered 22 leaves and 418 poses with zero door intersections exceeding 2 mm and zero unexplained non-floor collider penetrations exceeding 5 mm. W3 remained clear.

### Historical seating comparison

| Trial | Front-to-table projection gap on both sides | Rear chair Z, north / south | South chair to cabinet, renderer estimate | Chair/table collider penetrations |
|---|---:|---|---:|---:|
| Original | −77 mm | −17.611 / −19.789 | 1.427 m | 0 |
| 100 mm outward | +23 mm | −17.511 / −19.889 | 1.327 m | 0 |
| 150 mm outward | +73 mm | −17.461 / −19.939 | 1.277 m | 0 |

The table slab collider underside is 0.663 m and the seat collider top is 0.518 m, leaving 145 mm vertically. The tabletop renderer reaches 0.733 m. Four 134 × 145 mm leg colliders sit under the corners, and the measured chair-to-chair renderer gap is 0.633 m. The original arrangement tucks the chairs under the table without collider overlap. The 100 mm trial gives a small positive front gap while preserving 50 mm more rear clearance than the 150 mm trial. Recommend 100 mm outward if the project lead wants visible separation. Manual seated reach, knee and foot ergonomics, and playthroughs in the temporary chair layouts remain unverified. The original coordinates were restored after the matched camera trials.

The lockers face west with 166 mm backing clearance and a 2.110 m renderer span to the table. The warm cabinet supports both mugs at 0.7116 m. Their minimum conservative footprint margin is 236 mm. The dispenser faces north, rests on the finished floor, and has 1.817 m of lateral separation from the cabinet. Dimensions quoted from rendered bounds are geometric estimates. Dynamic access was exercised on the installed original arrangement.

## Storage support and access

Eight cartons and four linen stacks use the actual upward-facing shelf triangles at 0.574, 0.952 and 1.330 m. World and host-local transforms and exact levels are in the installation table. All 12 prop bottoms match their support heights within the recorded 0.1 mm precision. Their conservative margins from the usable deck edges are 46.9–63.5 mm, based on renderer bounds projected into shelf-local axes. The cartons and linen stay within the racks and do not narrow the aisle. Carton fronts face the aisle with a 4° variation on K3's second carton.

Opposing rack renderer bounds leave 3.050 m clear at both rack pairs. The north landing to the doorway plane is 3.990 m from the first rack ends. The south cabinet front lies 1.033 m beyond the south rack ends, with a wider lateral turn available between the opposing racks. Both doorway frames have a nominal 0.950 m clear opening, inferred from the live frame colliders, against a 0.800 m player controller diameter. Live entry and exit verified threshold passage with all three characters. Abid reached both aisle sides at each shelf pair, approached K5 and returned through the threshold. No shelving or cabinet anchors were moved.

## Collision, gameplay and camera

On the installed 100 mm layout, Abid, Areeba and Haider independently completed Staff and Storage with no waypoint timeouts. Each spawned grounded through Character Selection, opened D12 using E, navigated the table and approach points for the lockers, cabinet and dispenser, and returned to the corridor. D12 opening measured 85.1°, 84.9° and 85.1° respectively. Minimum sampled Staff camera distances were 1.224, 1.093 and 1.145 m. Abid reopened D12 to 85.5° after a sampled 5.4° close residual. Complete latch closure remains open for manual review. The revised corridor waypoint was reachable on foot. The route in the following historical results used the original chair anchors.

The full-hospital collider sweep covered 22 leaves and 418 poses. No furnishing-to-door penetration exceeded 2 mm and no unexplained non-floor furnishing collider intersection exceeded 5 mm. W3 returned zero overlaps. Small hosted props did not gain player-blocking colliders. Assembly support observations and live route samples complement the static sweep.

Abid, Areeba and Haider independently spawned through the production Character Selection flow, grounded and walked using the existing Input System. A shortcut at X ≈ 6.10 near Z ≈ −13.0 timed out for each. All three subsequently reached the alternate approach and completed Staff and Storage, including return to the corridor. D12_Staff and D13_Storage opened with E. Abid's D12 live close/reopen sequence showed 5.5° residual at the sampled close time and 85.2° on reopening. Complete shut-latch confirmation and a D13 close/reopen cycle remain pending. No character was repositioned directly.

| Character | D12 opening | D13 opening | Min camera-to-target, Staff / Storage | Outcome |
|---|---:|---:|---|---|
| Abid | 85.0° | 84.9° | 1.095 / 1.008 m | Staff fixtures and table, all shelf approaches, K5, and corridor return reached |
| Areeba | 84.9° | 85.0° | 1.090 / 1.009 m | Both rooms, storage aisle and corridor return reached |
| Haider | 85.0° | 84.9° | 1.228 / 1.009 m | Both rooms, storage aisle and corridor return reached |

Camera distances are sampled automation evidence. Manual camera sweeps, near-wall framing, the full public return route after exiting the two rooms, and edge cases remain in the final hospital backlog.

## Editor performance

PC quality, 944 × 414, Intel UHD Graphics 620, 16,191 MB detected RAM. Development target is eighth-generation Core i5 and 16 GB RAM. The nominal 256 GB SSD is a previously reported specification. Timing in ms. Render counters and texture memory are medians, with texture memory in MiB. The public capture is a representative segment. Patient, Clinical and Emergency were not replayed in this phase. Earlier measurements retain their original route definitions and hardware notes. No standalone or causal performance conclusion is supported.

| Route | Samples | Update median / p95 | Main | GPU | SetPass | Triangles | Texture |
|---|---:|---|---:|---:|---:|---:|---:|
| Public, Abid | 627 | 15.83 / 25.27 | 15.86 | 15.20 | 110 | 1,440,017 | 474.40 |
| Staff, Abid | 625 | 9.53 / 14.76 | 9.54 | 9.93 | 58 | 127,132 | 472.40 |
| Storage, Abid | 638 | 9.28 / 14.85 | 9.29 | 9.51 | 61 | 114,736 | 472.40 |
| Staff, Areeba | 629 | 9.55 / 15.03 | 9.56 | 9.78 | 59 | 127,880 | 472.40 |
| Storage, Areeba | 643 | 9.36 / 14.16 | 9.35 | 9.28 | 61 | 115,280 | 472.40 |
| Staff, Haider | 658 | 9.49 / 14.07 | 9.48 | unavailable | 58 | 127,652 | 472.40 |
| Storage, Haider | 644 | 9.32 / 14.81 | 9.33 | 9.77 | 61 | 114,684 | 472.40 |

Batch counters were unavailable. GPU timing was unavailable for Haider's Staff segment. Camera capture and door operations occurred during these sampled routes. No texture, renderer, shadow, occlusion, LOD, quality or lighting changes were made.

## Integrity and review

The last responsive Unity audit confirmed Hospital V2 was saved in Edit Mode. All 70 production prefabs were loaded, and the audit found zero missing scripts, mesh references or renderer material references. All 11 original GLBs and four 4K source PNGs passed integrity checks. Four shared atlas maps are imported at 2048 × 2048 with 2048 caps. Earlier scene records match the published checkpoint except for the organizational Furnishing transform gaining two group children. Production prefab asset files, architecture, lighting, other scenes and gameplay files have no Phase 7.3.5 diff. The temporary Editor harness is stored under Library outside Assets. Before the final refresh, the live Console returned no error entries and showed MCP WebSocket reconnect warnings. Unity acknowledged the refresh and reported compilation had started. The MCP connection stopped answering after that refresh. Re-pinning the live instance and retrying did not restore Editor state or Console access, so post-refresh script reload and Console status remain unverified. Historical Hale warnings remain documented in the prior phase. Git whitespace validation passed. The refresh and compiler domain reload completed on resumption. The scene was saved in Edit Mode, the temporary harness type was absent, and the Console contained zero errors and only the two historical Hale CS0618 warnings.

The project lead approved the 28 installed roots, A8's mount-normal correction and the permanent 100 mm outward layout. Door close/reopen, complete manual traversal and camera checks, previous route regression investigation, navigation, visual depth and standalone profiling remain in the backlog.

[Placement register](HOSPITAL_V2_PHASE_7_3_PLACEMENT_MAPPING.md) · [Visual review](HOSPITAL_V2_PHASE_7_3_5_VISUAL_REVIEW.html) · [Review images ZIP](Captures/Hospital_V2_735_Review_Images.zip) · [Outstanding issues](HOSPITAL_V2_PHASE_7_3_6_OUTSTANDING_ISSUES.md)
