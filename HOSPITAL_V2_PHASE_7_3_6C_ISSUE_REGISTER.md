# Hospital V2 Phase 7.3.6C issue register

**R4 reconciliation.** R3 verified the saved C8 corrections and resolved the historical MCP post-cleanup blocker. Automated results cover the corrected layout. The [R5 acceptance record](HOSPITAL_V2_PHASE_7_3_6C8_HUMAN_ACCEPTANCE.md) records 17/17 consolidated checks passed. R6.3 publication awaits explicit authorization. Earlier issue rows retain their diagnostic context. [C8 implementation and recovery](HOSPITAL_V2_PHASE_7_3_6C8_IMPLEMENTATION.md)

**C8 decision update.** M1–M7 passed on the pre-correction configuration. The project lead accepted the stair camera compression, brief recoverable Lounge grounding transition, IV low contrast and seated visibility limitation as documented observations. Existing stairs, camera, controller, floor, doors, IV settings, Nurse Station and N4 remain preserved. C5, P25 and X4 were approved for correction, subject to new regression evidence. Final character models still require camera revalidation. Production navigation scope and later standalone profiling remain open. [Manual evidence](HOSPITAL_V2_PHASE_7_3_6C8_MANUAL_EVIDENCE.md)

The [Phase A findings](HOSPITAL_V2_PHASE_7_3_6A_ISSUE_REGISTER.md), [Phase B findings](HOSPITAL_V2_PHASE_7_3_6B_ISSUE_REGISTER.md) and [backlog](HOSPITAL_V2_PHASE_7_3_6_OUTSTANDING_ISSUES.md) remain intact.

| ID | Historical diagnostic severity and status | Evidence and effect on gameplay | Historical verification request |
|---|---|---|---|
| C2-01 | Medium · Visual improvement opportunity | Upper landing screenshots show the placeholder filling the center of frame. Three characters still traverse the stairs. Minimum stair samples are 0.431–0.451 m. No cast-sphere overlap in the sampled main runs, but some target line occlusions occurred during approach. | Manual free-look, neutral-pitch recovery and repeat with representative final character art. |
| C2-02 | Low · Reproduced, brief recoverable | B-14 reproduced around the Lounge turn. All three recovered and continued. Floor rays hit the continuous plan surface at Y = 0. No sustained progression failure identified. | Retain the exact replay route and check physically with all characters and both turn directions. |
| C3-01 | Informational · Manual verification pending | D04/D08 both leaves opened together under production E input. Abid operated D08 from inside. Across 418 static poses no furnishing interference exceeded 2 mm. Full manual swing-boundary, latch, prompt and all door angles remain pending. | Manual checklist, including clear distinction between open frames and fixed story closures. |
| C3-02 | Informational · Invalid test routes and intended restriction | Preserve the verified Staff corridor, wider Emergency bays and Clinical approaches. The Lobby pier intersects the old Staff target. E3/E5 is not a player through-route. Historical Consultation and X3 stalls remain documented. | Any claimed obstruction must reproduce on an intended approach. |
| C4-01 | Low · Visual improvement opportunity | C5, P25 and X4 stand farther off the wall than their diagnostic B poses. No static support, penetration or sweep failure found. N4 has less visual benefit. | Review each candidate separately. X4 must retain all three supported accessories. |
| C5-01 | Low · Manual verification pending | All five installed IV bag renderers use the existing transparent URP/Lit material at queue 3000. Background strongly affects label and tube visibility in stills. No repeated severe sorting artifact established. | Continuous close and far orbits against bed, wall and curtain backgrounds. |
| C5-02 | Low · Visual improvement opportunity | Nurse Station seated view mostly shows upper corridor, while the standing view reveals an opposite doorway. D05 remained usable. | Decide whether seated monitoring is required. Preserve glazing pending a design decision. |
| C6-01 | Informational · Insufficient for production bake | Temporary profiles connected public areas, double-door routes, stairs and cabin, but six open single-door room paths remained partial. No live AI requirement is established in Hospital V2. | Define AI route scope and explicit door policy, then isolate the single-door threshold behavior. |
| C7-01 | Medium · Deferred to final performance validation | Patient Wing timing regression, high public-area triangles, potential occluded/shadow drawing, texture memory and frame pacing remain open. | Controlled standalone profiling on approved scenarios. |

## Current dispositions after R5

| ID | Disposition |
|---|---|
| C2-01 | M1 accepted stair and camera usability for the placeholders. Preserve the measured compression and repeat camera review with final character models. R5 accepted camera usability around corrected cabinets. |
| C2-02 | M2 reported no practical Lounge grounding problem. Retain the automated brief recovery observations. Reopen only if sustained grounding trouble reproduces. |
| C3-01 | M3 consolidated operable-door review passed. R5 expressly confirmed D03, D09 and D10 open, close and reopen, with D05 clear. Other doors have no new individual latch, prompt-distance or swing-boundary results from R5. |
| C3-02 | M4 confirmed story closures and intended circulation. R5 accepted return circulation and access around corrected cabinets. Preserve the obsolete Staff waypoint and clinical shortcut stalls as historical diagnostic evidence. |
| C4-01 | C5, P25 and X4 corrected and accepted in R5. X4 accessory seating and orientation passed. N4 and Nurse Station retained. |
| C5-01 | M6 accepted appearance and moving-camera transparency for all five IV bags. Low contrast remains an accepted visual observation. |
| C5-02 | M7 accepted visibility, access and layout. Maintain the seated sightline finding as a documented limitation and retain the existing geometry and anchors. |
| C6-01 | Navigation scope and door policy remain open. Diagnostic results do not authorize a production bake. |
| C7-01 | Defer controlled standalone performance, frame pacing, shadows, occlusion and the Patient Wing timing investigation to the authorized performance phase. |
