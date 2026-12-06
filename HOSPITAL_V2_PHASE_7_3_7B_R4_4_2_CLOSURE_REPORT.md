# Phase 7.3.7B-R4.4.2 — Human acceptance closure

**Disposition: B-R4 formally complete.** The project lead reported all planned human checks passed. Read-only reconciliation and integrity checks passed. Recommend B-R5 publication review subject to separate authorization.

## Human gameplay evidence

Source: consolidated project-lead results supplied for R4.4.2. No new manual or automated gameplay was run here. R4.0.1 launcher preparation passed and is outside the gameplay denominator.

| Step | Character and area | Passed / planned |
|---|---|---:|
| R4.0.2 | Abid initial gameplay | 9/9 |
| R4.1.1 | Abid, South Lobby and Reception | 15/15 |
| R4.1.2 | Abid, Central Junction and Patient Wing | 18/18 |
| R4.1.3 | Abid, North Gallery, Treatment Wing, Elevator and Stairwell | 24/24 |
| R4.1.4 | Abid, Clinical Wing and Staff Area | 22/22 |
| R4.1.5 | Abid, Emergency and Public Spine | 15/15 |
| | **Abid subtotal** | **103/103** |
| R4.2.1 | Areeba initial gameplay and session switching | 10/10 |
| R4.2.2 | Areeba targeted walkthrough | 20/20 |
| | **Areeba subtotal** | **30/30** |
| R4.3.1 | Haider initial gameplay and session switching | 10/10 |
| R4.3.2 | Haider targeted walkthrough | 20/20 |
| | **Haider subtotal** | **30/30** |
| | **Gameplay total** | **163/163 (100%)** |

Abid's initial nine checks are included once. For all three characters the project lead reported zero minor issues, zero failures, zero untested planned manual checks and no additional observations. Abid's comprehensive walkthrough covered signage readability and mounting, environmental graphics, door operation, HUD, movement, grounding, sustained camera recovery, stairs, existing story restrictions and W3 clearance.

Areeba and Haider each passed the following 20 targeted checks:

1. G1 Hospital Directory visibility and readability.
2. G4 and G5 directional signage visibility.
3. D02, D03 and D08 entrance signage visibility.
4. Character body occlusion of signage within the accepted limit.
5. D02 single-door operation and traversal.
6. D03 single-door operation and traversal.
7. Continuous D02-to-D03 target switching.
8. Interaction HUD visibility and responsiveness.
9. D06 double-door operation and traversal.
10. Treatment Wing navigation clearance.
11. Elevator Lobby and Cabin accessibility.
12. Elevator signage visibility and existing restrictions.
13. D08 stairwell door operation and traversal.
14. Stairwell ascent and descent while walking.
15. Stairwell ascent and descent while running.
16. Intermediate and upper landing navigation.
17. Floor 02 story restriction.
18. Sustained camera collision and recovery.
19. Movement and grounding compatibility.
20. Public corridor and W3 passage clearance.

## Editor restoration and automated evidence

R4.4.1 is a separate **7/7 human-reported Editor restoration** result: Haider's session ended, Play Mode ended, production Hospital_V2 was active, the isolated trial was inactive, no save prompt or unsaved scene changes were observed, no red errors or yellow warnings were visible, and no manual asset, furnishing or scene edits were made. MCP independently confirmed one loaded saved production scene in Edit Mode, an unarmed launcher and no returned Console errors or warnings.

The [108-case automated matrix](HOSPITAL_V2_PHASE_7_3_7B_R3_9V_C_REGRESSION_REGISTER.csv) remains unchanged: **88 Passed, 20 Not Tested, 0 Partial, 0 Failed**. The accepted automated R3.9V-C D02-to-D03 closure remains the Abid isolated-trial case. Human acceptance is recorded separately and does not confer automated pass status.

## Environmental graphics

| Category | Human acceptance | Governing evidence |
|---|---:|---|
| Existing signs and indicators | 18/18 | [Existing sign register](HOSPITAL_V2_PHASE_7_3_7B_EXISTING_SIGN_REGISTER.csv) |
| Entrance identification signs | 13/13 | [Entrance register](HOSPITAL_V2_PHASE_7_3_7B_ENTRANCE_REGISTER.csv) |
| Health-awareness posters P1–P3 | 3/3 | [Artwork specification](HOSPITAL_V2_PHASE_7_3_7B_ARTWORK_SPECIFICATION.md) |
| Neutral workstation treatments | 5/5 | [Workstation register](HOSPITAL_V2_PHASE_7_3_7B_WORKSTATION_REGISTER.csv) |
| **Total** | **39/39** | |

All eight selected BC1 textures passed human visual inspection: three poster textures at 1024 × 1024 and five workstation textures at 1024 × 512. The [historical optimization results](HOSPITAL_V2_PHASE_7_3_7B_R3_OPTIMIZATION_REPORT.md) record an Editor texture-object allocation reduction of **82.07%**, from **21,482,828** to **3,852,336 bytes**. The sampled comparison remained **83 SetPass calls** and **337,404 rendered triangles**. Standalone residency, CPU and GPU frame time and FPS were outside that measurement.

Human side-angle mounting inspection passed, including G2 Reception and E01 beside the retained 01 indicator. The historical mounting offsets are retained as measured. Exact scene hashes confirm the inspection introduced no geometry changes.

## Read-only production and isolated trial integrity

| Asset | Accepted baseline | Current result |
|---|---|---|
| Published pre-HUD production scene | Git blob 922b7dd36269aed3cc48ddd0c55971eee6407f6e | Verified in published HEAD |
| Authorized production scene | Git blob a25c6a3498ce337bffc8808189eca9e3db269dc8 | Exact match |
| Isolated signage trial | R3.9V-C SHA-256 737AB66DC7AE675A8A82B8C505D068E8C9F20C6B170FE5C6EF5F54090B72581E | Exact match. Current Git blob 9797c2cb53d8349c533da77b6daaca32f570e43f |
| HUD runtime scripts and Editor launcher | Accepted R3.9V-C fingerprints | All three exact matches |

Unity 6000.6.2f1 was responsive with production Hospital_V2 saved and active, one scene loaded, Edit Mode stable, compilation and importing idle and the trial launcher unarmed. The production HUD label was bound, correctly worded and initially hidden. The production scene's dependencies include no Phase 7.3.7B prototype path. The isolated trial was inspected through saved file hashes and was never reopened.

Fresh MCP verified **133 connected furnishing roots, 70 valid production furnishing prefabs, W3 clear, zero missing scripts and zero active NavMesh triangles**. The production scene serialization has no assigned NavMesh data. The accepted scene hash preserves **128 scheduled furnishing requirements and 127 unaffected furnishing poses**, using the established exact-scene comparison. The four cabinet roots and three X4 accessories also matched live:

| Placement | Live accepted position or cabinet-relative pose |
|---|---|
| C5 | (18.5500, 0, 1.4355) |
| P25 | (-16.6000, 0, 12.5645) |
| X4 | (18.5600, 0, -6.5645) |
| N4 | (-7.3700, 0, -2.4500), unchanged |
| X4 blood pressure monitor | (-0.2800, 0.7116, 0.0100), yaw 0° |
| X4 stethoscope | (0.0900, 0.7116, 0.0500), yaw 12° |
| X4 pulse oximeter | (0.3200, 0.7116, -0.0500), yaw 0° |

All **180** protected fingerprints matched the established definitions, including character prefabs and the accepted isolated assets. All **11 original GLBs** and **four original 4K PNGs** matched, and all four shared atlas import caps remained **2048**. The 149 older rollback copies, 13 R3.9 backups and the R3.9V launcher rollback matched their recorded hashes. Current live reference inspection covered the scene scripts, furnishing prefab roots and production dependencies. No additional dynamic reference or gameplay test was run.

## Git and deferred work

Branch ward13_ai_development. Local and directly queried remote HEAD cbfbe283443e4a467c5b31ab64c760135c466267. The index is empty. The worktree retains the authorized unpublished prototype work, production HUD scene and scripts, launcher correction, and prior reports and evidence. R4.4.2 adds this closure record and updates DEVELOPMENT_PROGRESS.md. B-R5 awaits explicit publication authorization.

Deferred: final-character camera and collision testing, standalone performance and rendering, texture residency and frame pacing, shadow/occlusion and contact-depth review, permanent AI navigation and door policy, outstanding equipment checks, Patient Wing timing, full document inspection, functional elevator work, permanent signage installation and Phase 7.3.7C furnishing trials. Preserve the existing issue backlog and evidence through publication review.
