# Hospital V2 Phase 7.3.6A furnishing and mounting audit

**Review status** Project-lead approved. Approval covers the static audit, final integrity verification, all 133 baseline placements, preservation of outstanding issues, publication and progression to Phase 7.3.6B after remote verification.

## Checkpoint and scope

Phase 7.3.5 was published at `49d9dd3863dcb2cd56876b9fc24112e0ff267a0a` on `ward13_ai_development`. The direct remote query matched and the worktree was clean before the audit. The four chairs use final X/Z pairs (11.20, −17.81), (12.34, −17.81), (11.20, −19.59) and (12.34, −19.59), all at Y = 0, with yaw 180°, 180°, 0° and 0°. Permanent placement measured 22.8 mm projected gaps to the table, 1.3272 m south chair-to-cabinet separation, and at least 2.1316 m lateral chair-to-locker span. Abid, Areeba and Haider traversed the installed Staff and Storage layouts without waypoint timeouts after using the revised corridor approach. The published Staff and Storage report records this final route separately from its earlier comparison.

Reviewed the approved [furnishing plan](HOSPITAL_V2_FURNISHING_PLAN.md), [layout](HOSPITAL_V2_FURNISHING_LAYOUT.svg), [recovered D5 requirements](HOSPITAL_V2_D5_RECOVERED_REQUIREMENTS.md), [placement mapping](HOSPITAL_V2_PHASE_7_3_PLACEMENT_MAPPING.md), [asset library](HOSPITAL_V2_PHASE_7_2_6_7_FINAL_ASSET_LIBRARY_REVIEW.md), [third-party record](THIRD_PARTY_ASSETS.md), [development progress](DEVELOPMENT_PROGRESS.md), Phase 7.3.1–7.3.5 installed reports and the [outstanding issues](HOSPITAL_V2_PHASE_7_3_6_OUTSTANDING_ISSUES.md). Where the design map still refers to a provisional hanger or trial, the published installation and approval records supply the operative variant and transform. For example, E16's offset brace is installed, and the 100 mm S2–S5 positions are the approved implementation override. No missing historical documents were reconstructed.

## Inventory and method

| Area | Expected | Active connected roots |
|---|---:|---:|
| Public | 23 | 23 |
| Patient Wing | 29 | 29 |
| Clinical | 33 | 33 |
| Emergency | 20 | 20 |
| Staff | 11 | 11 |
| Storage | 17 | 17 |
| Total | 133 | 133 |

The design table contains 123 unique rows totaling 128 quantity-counted requirements. Three extinguisher rows each contribute an extra plaque root. X4.D10 contributes two extra roots because one diagnostic set uses three independent props. The remaining multi-quantity lines are already counted in the 128. W3 is the zero-quantity reserve and was clear in the live overlap probe. Each unique live ID matched its scheduled prefab path or one of its documented alternatives. The four installed curtain states are gathered. Screen variants include two active Reception workstations, N1.PC1 on and N1.PC2 off, C1.PC and X2.PC on. All root scales were unit scale, and no remaining non-transform property overrides were detected by the root-instance scan. Object names, source paths, poses, active state, bounds, anchors, overrides, support and limits appear in the [133-row instance register](HOSPITAL_V2_PHASE_7_3_6A_AUDIT_REGISTER.csv).

The 77 floor roots all have renderer lower bounds at finished floor Y = 0 and floor collider evidence at the center probe. For readable meshes, sampled vertices within 1.5 mm of Y = 0 were tested against the actual floor collider. The remaining 49 imported floor roots have unavailable CPU mesh vertices, so exact foot and caster contacts remain partly visual. The 30 separately hosted props were probed against triangles of their named host meshes at their support anchors. The sample matched support Y to the recorded 0.1 mm precision. Point contact does not establish full footprint support or physical retention. The published Storage deck margins and visual evidence remain available. Wall backing depth uses live collider rays and directional projected renderer extent. Static overlapping collider candidates were checked with ComputePenetration above 5 mm after excluding intended floor contact. The door sweep tested 22 leaf colliders across 418 poses, with zero detected intersections above 2 mm and zero unexplained non-floor furnishing overlaps above 5 mm.

## Room and assembly findings

| Area | Findings and limits |
|---|---|
| Public | R1 hosts both workstation support samples at 0.7500 m. G2 backs onto its fascia with a 1 mm reveal. G1 and G3–G10 each showed nominal 1 mm reveals on their mapped backing. Waiting furniture and Overflow remain mapped with W3 empty. Reception knee clearance and signage readability remain follow-up checks. The existing EXIT and Floor 02 signage remain in the unchanged architecture. |
| Patient Room 1 | Both beds reach the floor bound. P1A rear reveal measured 66.5 mm and wall-hung P1B 2.5 mm. A1/A4 back reveals were 1 mm and A3 3 mm. A2 matched its P13 cabinet at 0.6310 m. P18 is gathered. Hook, bag, patient bay and support are visible in the stills. |
| Patient Room 2 and Lounge | P25 retains 456.5 mm behind its approved anchor. A5 backs with 1 mm nominal reveal. Both L3 magazines matched the measured 0.4280 m top. Benches and plant remain in their scheduled positions. |
| Nurse Station | Both workstations match N1 at 0.7500 m. N4 rear reveal is 126.5 mm. The earlier 1.28 m seated viewpoint limitation remains open, with glazing and desk unchanged. |
| Treatment | T3 and T4 monitor anchors match their trolley trays at 0.5720 m. Beds and IV poles remain on the floor. F3 is under the projection cap. T8 gathered remains installed. |
| Consultation | C1.PC matches its host at 0.7500 m. C5 rear gap is 556.5 mm. The recorded failed short route starts near furniture. A single tested capsule at the historic halt point is clear. |
| Examination | X2.PC matches its host at 0.7500 m. X4 has 376.5 mm rear gap and the three diagnostic pieces match its 0.7116 m tabletop. X5 is trolley-only. X1 is the examination couch, X3 is the chair relevant to the prior shortcut, and X2 is the desk and workstation host. Couch-step ergonomics and the continuous X3 route require movement testing. |
| Emergency west and east | Both stretchers, crash cart, carts, oxygen carriers, wheelchair and poles retain their scheduled roots and visible support. A6/A7 match E9/E4 at 0.5720 m. The E3/E5 projected throat is 651.7 mm. The alternate east-side sample is clear, and the earlier E4 shortcut still needs live review. Stretcher and crash-cart accessory retention was reviewed visually. No simulation was added. |
| Staff | Approved permanent arrangement remains in place. Both mugs match S7 at 0.7116 m. A8 faces north with backing at Z −22.300 and 1 mm nominal reveal. Noticeboard readability and complete D12 latch closure remain open. |
| Storage | Four racks, warm cabinet, eight cartons and four linen stacks account for all 17 roots. Host mesh samples match at 0.574, 0.952 and 1.330 m. Prior measured deck margins are 46.9–63.5 mm and the 3.050 m aisle is preserved. No supplies were moved. |

At F1/F2/F3, full installed projection measured **216.4 mm** including bracket and reveal. All three have **3.6 mm** to the 220 mm cap. Each plaque is mounted at Y = 1.650 m and has a measured 1 mm backing reveal.

Four gathered curtains have sampled hem height 0.2551 m and support bounds up to Y = 3.200 m. Thirteen ceiling probes at hanger locations, including the brace, reached the 3.200 m ceiling. The E16 brace joins the rail at Z −13.730, with the rail ending at Z −13.950. The flange minimum separation to the nearby fluorescent bound is **62.5 mm** and the remaining overhang is **220 mm**. The diagonal is below the fixture housing. The unchanged return grille clearance recorded in the Emergency publication remains supported by the scene comparison and representative view.

## Circulation and integrity

The 0.40 m radius capsule test overlapped the lobby inner pier's solid Default-layer collider at the abandoned waypoint (6.60, −13.10). Its alternate (5.90, −13.10) was clear and was traversed in the published Phase 7.3.5 trial. The narrow E3/E5 dimension is a projected renderer result. No continuous clearance finding is inferred from isolated clear capsule poses. Manual door cycles, player movement, camera, stairs, elevator and navigation remain in later phases.

The audit uses the eighth-generation Core i5, Intel UHD 620 and 16 GB RAM target. The 256 GB SSD is previously reported. No profiling or optimization was introduced. Preserve the earlier patient-route timing regression and higher public rendered-triangle count for controlled testing in 7.3.6E.

All 70 prefabs loaded in the integrity check. No missing meshes, renderer materials or scripts were detected. All 11 archived originals and four original PNG hashes match, and the four shared atlas import caps remain 2048. No production scene, prefab, settings, gameplay or architecture changes were made in the audit. Diagnostic cameras were created in memory and destroyed after capture. No inspection harness was installed during the audit. Remaining limits include pixel-accurate readability, every visible contact edge on unreadable meshes, dynamic equipment behavior, full camera transparency sorting, and a new end-to-end manual route. These limits do not authorize production corrections.

[Instance register](HOSPITAL_V2_PHASE_7_3_6A_AUDIT_REGISTER.csv) · [Issue register](HOSPITAL_V2_PHASE_7_3_6A_ISSUE_REGISTER.md) · [Visual review](HOSPITAL_V2_PHASE_7_3_6A_VISUAL_REVIEW.html) · [Screenshot ZIP](Captures/Hospital_V2_736A_Review_Images.zip) · [Outstanding issues](HOSPITAL_V2_PHASE_7_3_6_OUTSTANDING_ISSUES.md)

## Final verification after MCP reconnection

On 4 December 2026, after the manual MCP reconnect, Unity 6000.6.2f1 returned fresh Editor, scene and Console data. Hospital_V2 was active, saved and in Edit Mode. Unity was idle with no compilation, asset update, refresh or domain reload pending. The Console returned zero errors, two existing Hale CS0618 deprecation warnings and two WebSocket disconnect warnings from the earlier transport interruption. No new production warning was identified. This verification used read-only Unity calls without an asset refresh or a fresh compilation.

All 133 live roots matched the CSV register by unique ID, name, area, prefab path, connection, active state, position, orientation and scale. All 70 production prefabs passed the reference scan. No missing meshes, renderer materials or scripts were detected, and W3 remained clear. The four Staff chair overrides, A8 mount, all Storage poses, four gathered curtain variants, E16 brace and F1–F3 mounts were confirmed in the live scene. The observed brace and mounting transforms match the earlier measurements of 220 mm E16 overhang, 62.5 mm fixture clearance and 216.4 mm extinguisher projection per mount. Those distances were carried forward from the audit.

No temporary scene objects or audit harnesses were found in production. The three scene names matching “diagnostic” are approved X4 accessory details from Phase 7.2.5. The shared atlas caps and live imports were 2048 for all four maps, including Standalone overrides. All four 4K source PNGs matched their pre-optimization Git blobs, and all 11 archived GLB SHA-256 hashes matched.

Local and directly queried remote HEAD both matched `49d9dd3863dcb2cd56876b9fc24112e0ff267a0a` on `ward13_ai_development`. The saved scene and production asset, package and project-setting paths have zero diff from that checkpoint. Git whitespace validation passed. The issue register, backlog, instance CSV, visual gallery and SHA-256-verified 25-image ZIP were preserved. The audit changes remain unstaged, uncommitted and unpushed. No integrity checks remain blocked. The documented traversal, visual and performance questions remain open in their assigned subphases.
