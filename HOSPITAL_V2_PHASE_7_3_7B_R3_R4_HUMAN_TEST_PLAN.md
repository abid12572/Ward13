# Phase 7.3.7B-R4 — Proposed human acceptance

**Every check: Not Tested.** Start only with separate project-lead authorization.

1. Resolve unsaved scenes. In Unity Edit Mode open **Ward13 > Testing > Hospital V2 Signage Trial**.
2. Select **Abid** and choose **Launch isolated trial**. Confirm the active scene is the copied `Hospital_V2_Signage_Trial` and the Game View follows one player. Never use the production Character Selection buttons for this trial.
3. Use normal walking, mouse look and E. Check the selected BC1 poster and workstation treatments for sharpness and artifacts. Keep all original and trial assets unchanged while evaluating.
4. Use the comprehensive route below for Abid. Stop Play Mode using the launcher **Exit trial Play Mode** button. Wait for Edit Mode, then repeat the targeted tests with **Areeba** and **Haider** in separate launches.
5. After the last run, click **Open production Hospital_V2 in Edit Mode**. Confirm the actual production scene path, saved status and Console. Do not save runtime transforms.

Score Pass only when text can be read at its expected distance and angle in the actual camera, the displayed destination is correct, the player can pass and operate intended doors, and camera visibility recovers without a sustained obstruction. Score Fail and record evidence for reproducible issues. Use Blocked for inaccessible or unexecutable checks. For mounting review, pay particular attention to the cabin fascia, ceiling fixtures, signs with extremely small secondary copy and prompt visibility during actual operation. These human tests are separate from the R3 automated samples.

## Abid continuous walkthrough

Follow existing connectors and wider approved circulation routes. The sequence is proposed for manual verification. An unexpectedly inaccessible stop is a blocked checkpoint, with no teleport or lock bypass.

| Stop | Entrances, existing displays and artwork | Status |
|---|---|---|
| Spawn → south lobby → reception → waiting and Overflow → return to spine | D01 retained EXIT on the closed entrance; G1, G2, G3, G10, F1; P1 and both R1 screens. Preserve W3. | Not Tested |
| Central Junction → Nurse Station → west routes to Patient Lounge and Patient Rooms 1 and 2 → junction | G4 and G6; D05, D04, D02, D03; A5 in Patient Room 2; N1.PC1. Confirm D05 is an open frame. | Not Tested |
| North Gallery → Treatment → elevator lobby and cabin → stairwell and upper landing → gallery | G5; D06 and F3; P2; D07, A2-ID-E01 and retained 01; D08 and retained Floor 02. Keep Floor 02 closed and use the elevator's existing open access only. | Not Tested |
| Clinical concourse → Consultation → Examination → south clinical cross → Staff and Storage → return | G8 and G9; D09, D10, D12, D13; P3 and A8; C1.PC and X2.PC. Use the wider intended approaches. | Not Tested |
| West cross → Emergency → public circulation | G7; D11 and F2. Avoid treating the E3/E5 gap as a required route. Return to the public spine. | Not Tested |

## Conditions and character coverage

- For sign acceptance, log character, route, sign ID, camera-to-panel distance, angle, wording read and result. Use the actual gameplay camera. Estimate distances from a verified reference or measure read-only camera and panel world positions. Record estimates as such. Check room titles at 2–4 m and directional/directory text at 4–8 m where space permits. Mark inaccessible distances separately. Include frontal and oblique views, settled and moving views, changes in height and camera recovery.
- Check both primary and secondary copy, sign facing, ceiling and fixture clearance, believable backing and the cabin plate beside retained 01. Check each poster close and on approach, and screen appearance from legitimate public/staff approaches. Confirm no premature story text on the five neutral displays.
- For Abid cycle the operable D02–D04, D06, D08–D13 doors using E where supported. Observe prompt and correct target, opening, passage, closing and reopening. Inspect both leaves on double doors. Treat D05/D07 as open frames, the cabin as parked open and D01/Floor 02 as closures. Check W3 and the return route.
- **Every character:** verify ordinary spawning, camera binding, grounding, movement and camera recovery; approach and cycle a representative single door (D02 or D03) and double door (D08 or D06); check prompt visibility and doorway framing; check Treatment, Stairwell and elevator/cabin sign separation; verify viewing angle and character occlusion at G1 and at least one room sign.
- **Areeba and Haider targeted regression:** repeat the public G1 → junction → patient single door → North Gallery/Treatment → D08 and elevator approach sequence. Repeat any visible occlusion, narrow transition or sign failure found with Abid. Abid's comprehensive artwork and signage review can stand unless character-specific framing changes the result.

Record Pass, Fail or Blocked only after an actual attempt. Leave untouched rows Not Tested. Use [B1–B7 prototype checklist](HOSPITAL_V2_PHASE_7_3_7B_REVIEW_CHECKLIST.md) and [visual review guide](HOSPITAL_V2_PHASE_7_3_7B_R1_VISUAL_REVIEW_GUIDE.md) for review context.

[Launcher report](HOSPITAL_V2_PHASE_7_3_7B_R3_LAUNCHER_REPORT.md) · [R3 gallery](HOSPITAL_V2_PHASE_7_3_7B_R3_VISUAL_REVIEW.html)
