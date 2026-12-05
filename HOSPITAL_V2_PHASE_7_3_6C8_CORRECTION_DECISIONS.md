# Hospital V2 Phase 7.3.6C8 correction decision record

| Decision | Authorized disposition | Acceptance gate |
|---|---|---|
| C8-01 C5 | Translate Z from 1.9800 to 1.4355 m, preserve all other properties. | Static and automated checks on target. Human review of front access and visual alignment. |
| C8-02 P25 | Translate Z from 12.1200 to 12.5645 m, preserve all other properties. | Static and automated checks on target. Human review of bedside circulation and D03. |
| C8-03 X4 | Translate Z from −6.2000 to −6.5645 m. Translate the three independent X4 accessory roots by the same −0.3645 m in Z. | Static support and local-pose checks, automated approach, and human review of D10 and all three props. |
| N4 | Preserve (−7.3700, 0, −2.4500). | Cross-check with M7 and the post-change Nurse Station route. |
| Other production | Preserve approved stairs, camera, controllers, floor, doors, circulation, closures, IV settings and Nurse Station. | Retest the camera after final character meshes. Defer performance, lighting and rendering investigations to their later approval gate. |

The [C1–C7 proposal history](HOSPITAL_V2_PHASE_7_3_6C_CORRECTION_PROPOSALS.md) is preserved. The [implementation report](HOSPITAL_V2_PHASE_7_3_6C8_IMPLEMENTATION.md) records the saved corrections, 12.0 mm measured rear clearances and N4's unchanged 126.5 mm clearance. R3 passed and resolved the post-cleanup blocker. The [R5 human acceptance checklist](HOSPITAL_V2_PHASE_7_3_6C8_HUMAN_ACCEPTANCE.md) records the 17/17 consolidated pass. R6.3 publication awaits separate authorization.
