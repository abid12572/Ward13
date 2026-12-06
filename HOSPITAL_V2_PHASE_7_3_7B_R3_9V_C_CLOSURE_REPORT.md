# Ward 13 R3.9V-C focused regression closure

**Outcome A.** The focused validation passed on the first attempt. Recommend B-R4 human acceptance subject to separate project-lead authorization.

C1 verified the accepted Git and Unity baseline, trial launcher, prior evidence and rollback manifests. C2 exercised one focused isolated Abid run. C3 changed only Abid's isolated HUD-07 row from Partial to Passed in the versioned matrix. C4 restored production Edit Mode and verified the review evidence and protected files. C5 recorded readiness in development progress. The 108 rows now total 88 Passed and 20 Not Tested, with zero Partial or Failed rows.

The trial used one initial diagnostic player placement at (-8.700, 1.050, 10.100). From that point onward all movement and camera turning used virtual keyboard and mouse input consumed by the production controllers. W acquired D02. S, D and S routed around the Patient Wing corner. A mouse delta turned the camera west to acquire D03. No transform, target or HUD state was set during that continuous sequence. The probe sampled the live nearby-door resolver and HUD state without altering them. Both doors began at their closed local rotations, (0, 0, 0).

| Sequence | Evidence |
|---|---|
| Settled D02 | By 1.144 s, grounded at (-8.700, 1.050, 11.684). D02 was selected and the HUD visible. No E input. |
| Target loss | D02 dropped at 2.142 s. The next logged settled sample showed no target and a hidden HUD. |
| Settled D03 | By 5.956 s, grounded at (-5.715, 1.050, 7.022), facing west with D03 selected and HUD visible. |
| Interaction | E moved D03 to 89.79493 degrees relative to its initial rotation. D02 remained at zero delta. The prompt stayed visible while D03 remained valid. |

The pre-update telemetry samples can show the resolver change one frame before the HUD reflects it. The settled samples and captures show the expected visibility in each state. The largest recorded single-frame player displacement was 0.21044 m in this Editor run. There were no invalid attempts or retries and no gameplay exception was observed. These results apply to Abid on this isolated route. Previously accepted representative door tests remain separate and no unexecuted variation was promoted.

- [Telemetry](HOSPITAL_V2_PHASE_7_3_7B_R3_9V_C_TARGET_SWITCH_TELEMETRY.csv)
- [108-case matrix](HOSPITAL_V2_PHASE_7_3_7B_R3_9V_C_REGRESSION_REGISTER.csv)
- [Evidence index](HOSPITAL_V2_PHASE_7_3_7B_R3_9V_C_EVIDENCE_INDEX.csv)
- [Integrity](HOSPITAL_V2_PHASE_7_3_7B_R3_9V_C_FINAL_INTEGRITY.md)
- [Proposed B-R4 plan](HOSPITAL_V2_PHASE_7_3_7B_R3_9V_C_R4_HUMAN_TEST_PLAN.md)
