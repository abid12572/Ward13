# Phase 7.3.7B-R1 — Proposed human acceptance plan

This R1 plan records the historical spawn blocker. The [R4 plan](HOSPITAL_V2_PHASE_7_3_7B_R3_R4_HUMAN_TEST_PLAN.md) supersedes its setup instructions and uses the verified R3 launcher. Human acceptance remains Not Tested.

**Status of every check: Not Tested.** This is a plan for the separately authorized human test session.

## Safe scene and character setup

1. Save unrelated Editor work, confirm Edit Mode, then double-click `Assets/_Ward13/Prototypes/Phase_7_3_7B/Scenes/Hospital_V2_Signage_Trial.unity` in Project. Confirm that exact path is active. Inspect in Edit Mode first.
2. **Manual spawn blocker.** The saved trial scene has the production spawner. Its Start reads `CharacterSelectionManager.SelectedCharacter`. The normal selection buttons route to production `Hospital_V2`, and opening the trial directly with no selection produces `No character was selected.` There is no verified built-in manual trial selection workflow. Do not enter Play directly or use the production selection buttons as a workaround.
3. For the later authorized test, use a separately approved, trial-path-guarded Editor-only launcher. It should choose exactly one of Abid, Areeba or Haider before the copied spawner's Start (including domain reload), use the original spawn point, verify one production prefab instance and its camera binding, and clear its temporary selection on exit. Verify the active scene is still the isolated copy before each run. If startup cannot reliably seed before Start, stop and record the blocker. Keep Build Profiles, Character Selection, SceneLoader and production PlayerSpawner unchanged. No launcher was created or tested in R1.
4. After each test stop Play Mode, discard runtime-only changes, and keep the saved trial unmodified. When finished reopen `Assets/_Ward13/Scenes/VerticalSlice/Hospital_V2.unity`. Confirm active, saved, Edit Mode. Report Console messages without clearing them.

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
