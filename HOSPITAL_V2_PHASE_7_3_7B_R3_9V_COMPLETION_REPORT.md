# R3.9V automated regression and evidence correction

**Partial completion.** The HUD integration and gameplay checks below are verified. B-R4 remains pending. The original 108 rows reconcile from 29 passed, 2 partial and 77 not tested to 87 passed, 1 partial and 20 not tested. Supplemental statuses are tracked independently.

| Subphase | Result |
|---|---|
| V1 Preflight | Branch, matching directly queried remote, index, immediate R3.9 scene blob, Ward13 Editor and rollback fingerprints verified. |
| V2 HUD regression | Range, obstruction, loss and reacquisition verified. Positioned target switch dispatch verified. A continuous input-driven target-switch sample remains open. |
| V3 Gameplay | All three characters used actual E and W to cross D02 and D06 in each configuration. Production lifecycle cases validated for all three. |
| V4 Launcher | Stale-state defect reproduced and corrected. Normal production and trial flows and representative safety guards retested. Some injected failure paths remain source-reviewed. |
| V5 Display | Visible and hidden HUD validated at 944 × 414, 736 × 414 and 662 × 414 in the trial. Structural parity establishes the same layout in production. |
| V6 Evidence | D02 replaced with a visibly valid capture. Original rejected evidence and earlier archive preserved. |
| V7 Integrity | Production and trial scenes match immediate preflight hashes. Live production, source assets, working tree and preserved evidence verified. |

The test harness used Editor-only MCP callback code and temporary runtime input devices. Actual production Character Selection UI callbacks were used for all three characters. Door approach positions were diagnostic. Actual movement and E were used during the door tests. No human acceptance was performed.

The only corrective implementation path is SignageTrialLauncher.cs. The stale-state reproduction, verified rollback and corrective hashes are recorded in the change register and launcher report. The approved HUD design remains unchanged.

Readiness remains **not ready for unconditional B-R4** while the continuous switch case remains partial. Additional untested character/scene duplicates, locked-story routes, reflection throw injection, D08-specific behavior and continuous movement/camera review are enumerated in the registers. No performance benchmark or broader implementation was undertaken.

- [108-case matrix](HOSPITAL_V2_PHASE_7_3_7B_R3_9V_REGRESSION_REGISTER.csv)
- [Supplemental checks](HOSPITAL_V2_PHASE_7_3_7B_R3_9V_SUPPLEMENTAL_TESTS.csv)
- [Actual gameplay and targeting telemetry](HOSPITAL_V2_PHASE_7_3_7B_R3_9V_GAMEPLAY_REGRESSION.md)
- [Launcher safety](HOSPITAL_V2_PHASE_7_3_7B_R3_9V_LAUNCHER_SAFETY.md)
- [Visual gallery](HOSPITAL_V2_PHASE_7_3_7B_R3_9V_VISUAL_REVIEW.html)
- [Final integrity](HOSPITAL_V2_PHASE_7_3_7B_R3_9V_FINAL_INTEGRITY.md)

## Official project-lead authorization

1. Provisionally accept the R3.9 interaction HUD implementation.
2. Retain the current HUD appearance, wording and placement.
3. Accept the narrow PlayerSpawner and PlayerInteraction changes provisionally.
4. Accept the launcher hardening implementation pending failure-path validation.
5. Accept the reported production integrity results.
6. Preserve the existing implementation and rollback backups.
7. Reject the D02 screenshot as valid canonical visual evidence and require a replacement.
8. Accept the D06 visible-prompt and hidden-prompt screenshots.
9. Authorize completion of the outstanding automated regression tests.
10. Require representative single-door and double-door tests for all three characters.
11. Require independent range, obstruction and target-switch validation.
12. Require launcher failure-path and stale-session validation.
13. Require alternate-resolution HUD validation.
14. Permit only narrowly scoped corrections for confirmed defects within the existing authorized implementation surface.
15. Require separate approval for any broader gameplay changes.
16. Preserve all signage, artwork, optimized textures, furnishings and cabinet corrections.
17. Require an updated verified review package and reconciled regression register.
18. Prohibit permanent signage installation, elevator work and Git publication.
19. Defer B-R4 until regression completion is reviewed.
20. Authorize Phase 7.3.7B-R3.9V.
