# Hospital V2 Phase 7.3.6B gameplay issue register

This register supplements the [approved static issue register](HOSPITAL_V2_PHASE_7_3_6A_ISSUE_REGISTER.md) and [outstanding-issues backlog](HOSPITAL_V2_PHASE_7_3_6_OUTSTANDING_ISSUES.md). Those records retain their earlier observations and unresolved conditions.

| ID | Severity | Classification | Evidence, impact and next check |
|---|---|---|---|
| B-01 | Informational | Invalid test route | The old Staff shortcut destination was inside the inner lobby pier clearance volume. The existing corridor approach remains the intended route; no furnishing or architectural adjustment is proposed. |
| B-02 | Medium | Intended environmental restriction | E3 and E5 have 652.5 mm projected collider clearance over the common X interval at lower heights, against an 800 mm nominal player diameter. The narrow service gap should not be treated as a through-route. Use the central and bay-end approaches. |
| B-03 | Medium | Manual verification pending | Historical Consultation and Examination short routes stalled near the desk and X3. The path via the room aisle is the normal approach used in this phase. A direct shortcut failure does not establish a required-route obstruction. |
| B-04 | Low | Visual quality concern | P25, C5, X4 and N4 keep their measured backing gaps, and X4 diagnostics remain hosted. Compare cabinet alignment only under the later visual approval gate. |
| B-05 | Low | Visual quality concern | The Nurse Station's seated observation is limited by the sill and glazing. D05 remains a functional open access frame. Confirm intended seated sightline expectations before proposing architectural work. |
| B-06 | Informational | Intended environmental restriction | D01 and Floor 02 are permanent story closures. D05 and D07 are intentionally open frames. The elevator controls are visual in the Hospital V2 scene. Gameplay route sampling does not authorize or establish a transition from this cabin. |
| B-07 | Informational | Manual verification pending | Door settled angle and automated traversal are independent from human E targeting, near-leaf motion and full right-leaf symmetry checks. Preserve the door configurations. |
| B-08 | Medium | Manual verification pending | Camera compression, participant visibility, moving IV transparency sorting and label legibility require manual checks in the remaining edge cases. A briefly short arm and sampled line obstruction are observations, not proof of a sustained failure. |
| B-09 | Informational | Manual verification pending | Hospital V2 has no usable baked NavMesh data. Future navigation design and pad/door policies belong to Phase 7.3.6C. |
| B-10 | Medium | Performance concern | The earlier patient-route regression and public rendered-triangle count remain open. The focused Editor measurements cannot establish standalone performance. |
| B-11 | Informational | Invalid test route | The original scripted Emergency return targeted the Nurse Station through its south partition. A route correction returning to the spine first recovered without any production change. |
| B-12 | Medium | Invalid test route | Haider reproduced the Consultation shortcut stop at (14.986, 7.845) while aiming toward (16.980, 7.900). Turning directly south from there stalled. Retracing to the west waypoint and then using the door approach restored circulation. Abid and Areeba reached the east side via the normal south approach. This evidence supports preserving the desk and chairs. |
| B-13 | Medium | Invalid test route | Haider reproduced the Examination shortcut stop beside X3 at (16.349, −4.706) while aiming toward (16.020, −4.550). He backed toward the east aisle and exited through D10. The approved desk, cabinet and trolley stayed intact. |
| B-14 | Low | Manual verification pending | Abid was briefly ungrounded in one Patient Lounge checkpoint sample at approximately (−16.979, 1.074, 0.175) before reaching the return route. The run did not establish a sustained grounding defect. |

[Correction proposals](HOSPITAL_V2_PHASE_7_3_6B_CORRECTION_PROPOSALS.md) · [Gameplay validation](HOSPITAL_V2_PHASE_7_3_6B_GAMEPLAY_VALIDATION.md)
