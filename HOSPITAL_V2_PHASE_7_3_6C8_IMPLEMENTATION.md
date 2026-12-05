# Hospital V2 Phase 7.3.6C8 implementation

**Review gate** Automated and static regression passed for the three authorized cabinet corrections. R3 passed and resolved the post-cleanup integrity blocker. The corrected scene is saved in Edit Mode. R4 reconciles the records below. R5 human acceptance passed. R6.1 and R6.2 record acceptance and prepare publication. R6.3 remains pending.

## Baseline and rollback

Repository `D:/Study/6th Semester/Game/Ward13`, branch `ward13_ai_development`, HEAD `93eca90975e141e40516ee6ce93324072847a284`. Both published checkpoints exist in history. Preflight found only the expected C1–C7 documentation and evidence. Unity MCP confirmed saved Hospital_V2 in Edit Mode, with no compilation or asset update, 133 connected roots, 70 valid prefabs, W3 clear, no active harness and zero NavMesh triangles. No Console entries were returned at preflight. The prior Hale CS0618 and WebSocket warnings remain documented.

A byte-identical pre-C8 scene copy is stored at `Library/Ward13_736C8/Hospital_V2.pre-C8.unity`. The implementation used one named Undo group and recorded original poses and parents in `Library/Ward13_736C8/original-transforms.txt`. Validation failures inside the application operation revert that group. The saved scene diff was inspected against the published checkpoint and contains only six Z overrides.

## Manual evidence

The project lead's [M1–M7 evidence](HOSPITAL_V2_PHASE_7_3_6C8_MANUAL_EVIDENCE.md) confirms zero reported failures on the original configuration. It preserves the distinction between Abid's 57 detailed stair observations, consolidated confirmations for other characters and sessions, and the 12/12, 9/9, 9/9 and 10/10 checks for M4–M7. M5 does not establish human acceptance of the corrected scene.

## Applied changes and measured clearance

C5, P25 and X4 were checked sequentially in reversible matched views at the verified C4 coordinates. Automated production-input testing then used the same coordinates in Play Mode copies. After testing, the authorized position overrides were applied in the saved Editor scene. All four cabinets retained rotation, unit scale, prefab connection, components and hierarchy.

| Cabinet | Original XYZ m | Final XYZ m | Rear clearance old → final |
|---|---|---|---|
| C5 | (18.5500, 0, 1.9800) | (18.5500, 0, 1.4355) | 556.5 → 12.0 mm |
| P25 | (−16.6000, 0, 12.1200) | (−16.6000, 0, 12.5645) | 456.5 → 12.0 mm |
| X4 | (18.5600, 0, −6.2000) | (18.5600, 0, −6.5645) | 376.5 → 12.0 mm |
| N4 | (−7.3700, 0, −2.4500) | Unchanged | 126.5 → 126.5 mm |

X4.D10.1, X4.D10.2 and X4.D10.3 are independent prefab roots under the Examination Room group. Each moved once by −0.3645 m in world Z without reparenting.

| Accessory | Cabinet-relative XYZ before and after (m) | Relative yaw | Support |
|---|---|---:|---|
| X4.D10.1 blood pressure monitor | (−0.2800, 0.7116, 0.0100) | 0° | On top at 0.7116 m |
| X4.D10.2 stethoscope | (0.0900, 0.7116, 0.0500) | 12° | On top at 0.7116 m |
| X4.D10.3 pulse oximeter | (0.3200, 0.7116, −0.0500) | 0° | On top at 0.7116 m |

Cabinet-relative deltas were zero to recorded precision for position, rotation and scale. The original presentation and historical placement records remain in the [placement register](HOSPITAL_V2_PHASE_7_3_PLACEMENT_MAPPING.md).

## Regression counts

| Static category | Executed | Passed | Failed | Skipped | Blocked |
|---|---:|---:|---:|---:|---:|
| Final door poses across 22 leaves, 2 mm threshold | 418 | 418 | 0 | 0 | 0 |
| Final rear-gap checks | 3 | 3 | 0 | 0 | 0 |
| Final +40 mm floor probes | 12 | 12 | 0 | 0 | 0 |
| Final cabinet overlap checks | 3 | 3 | 0 | 0 | 0 |
| Final X4 accessory pose and support | 3 | 3 | 0 | 0 | 0 |
| Exact-target front-ray sets from the matched trial | 3 | 3 | 0 | 0 | 0 |

Each front-ray set found no obstruction within its 4 m cap. Side-ray minima at the targets were 416.6 mm for C5, 2366.6 mm for P25 and 406.6 mm for X4. Static front rays show free space along the sampled paths. They do not simulate opening drawers.

| Automated gameplay category | Executed | Passed | Failed | Skipped | Blocked |
|---|---:|---:|---:|---:|---:|
| Character routes | 3 | 3 | 0 | 0 | 0 |
| Grounded checkpoints, 46 per character | 138 | 138 | 0 | 0 | 0 |
| D03, D09 and D10 opening via E, three characters | 9 | 9 | 0 | 0 | 0 |

Abid, Areeba and Haider each spawned through Character Selection and reached the front-side waypoint of P25, N4, C5 and X4, with return through D03, D05, D09, D10 and the public circulation route. The operable leaves opened to about 89.6°. Abid sampled open, close and reopen from the approach. There were no waypoint timeouts or sampled grounding failures. Still captures and completed routes support navigation at the tested angles. Exhaustive camera collision and handle-reach coverage were outside these automated samples. R5 later confirmed practical usability on the corrected routes. This phase did not run performance trials.

## Review evidence and integrity

The [C8 visual index](HOSPITAL_V2_PHASE_7_3_6C8_VISUAL_REVIEW.html) links 47 separate screenshots under `Captures/Hospital_V2_736C8/`, including matched A/B trials, in-game approaches and saved placement views. The previous 81-image diagnostic archive and captures were preserved. Final production verification and any tooling limitations are recorded below.

The saved scene was captured in Edit Mode. Its serialized changes are exactly the six authorized Z overrides. The other 127 furnishing roots, N4, prefab sources, materials, packages, scripts and project settings are unchanged in Git. The final file checks verified all 11 GLB hashes, four original PNG hashes and unchanged atlas metadata. The production scene has no harness or navigation changes in its diff. The temporary harness and metadata were moved to `Library/Ward13_736C8/Editor_Trial_Source`. All 47 PNGs decoded and review links resolved. `git diff --check` passed, with nothing staged.

The cleanup refresh started compilation. Subsequent live checks failed because Unity MCP did not answer the ping, including after selecting the known instance again. At that point the post-refresh Editor and Console checks were unverified. The earlier static and gameplay results did not establish post-cleanup integrity.

### Recovery R1–R3 and reconciliation R4

R1 retained the corrected saved scene, rollback copy, trial source and completed regression evidence while the live verification was blocked. R2.1 restored read-only MCP communication and confirmed Hospital_V2 in Edit Mode after compilation and asset importing completed. R3 then passed the read-only post-cleanup integrity gate, resolving the blocker. The temporary diagnostic harness had been removed from production. No temporary trial objects, diagnostic cameras, lights or components remained, and no missing scene scripts were found.

| Item | Evidence and outcome |
|---|---|
| Saved production | Hospital_V2 saved in Edit Mode. Exactly six authorized Z overrides remain. C5, P25 and X4 are at their approved coordinates, N4 is unchanged, and X4 accessory positions, yaw, unit scale, hierarchy, prefab connections and support relationships are preserved. No unrelated production changes were introduced. |
| Coverage and references | 133 connected furnishing roots, 127 unaffected roots retaining their approved poses, all 128 scheduled requirements covered and all 70 production furnishing prefabs passing reference validation. W3 remains clear. |
| Navigation | Zero active NavMesh triangles, no diagnostic navigation left running and no permanent NavMesh data assigned. |
| Sources | All 11 original GLB and four original 4K PNG hashes match. The four shared atlases remain capped at 2048. |
| Editor and Console | R3 found no compilation or asset refresh in progress and zero Console errors. Hale CS0618 warnings are compiler deprecations. MCP WebSocket warnings are transport diagnostics. The later A2 and R4 reads recorded two Hale warnings and four transport warnings, with zero errors. |
| Evidence and rollback | The pre-C8 backup is preserved at Git blob `fd4847330dbb183e0f07df68aa9716d0ca204afc`. The 81 C1–C7 archive screenshots and 47 C8 screenshots were preserved. |

The 12.0 mm corrected rear gaps, N4's 126.5 mm gap, accessory support and the regression counts above are measurements from the completed C8 work. R3 and the later read-only [A1](HOSPITAL_V2_PHASE_7_3_7A_ENVIRONMENTAL_AUDIT.md) and [A2](HOSPITAL_V2_PHASE_7_3_7A2_SUPPLEMENTARY_AUDIT.md) checks establish persistence. R4 verified the Git baseline, saved scene blob `922b7dd36269aed3cc48ddd0c55971eee6407f6e`, responsive MCP, idle Edit Mode, Console and evidence preservation. No regression test or clearance measurement was rerun for R4. M1–M7 remain pre-correction human evidence. R5 subsequently passed all 17 consolidated checks across Abid, Areeba and Haider, with no additional observations. See the [R5 acceptance record](HOSPITAL_V2_PHASE_7_3_6C8_HUMAN_ACCEPTANCE.md) and [R6 integrity and publication manifest](HOSPITAL_V2_PHASE_7_3_6C8_R6_PUBLICATION_REVIEW.md).

[Correction decision register](HOSPITAL_V2_PHASE_7_3_6C8_CORRECTION_DECISIONS.md) · [Human acceptance checklist](HOSPITAL_V2_PHASE_7_3_6C8_HUMAN_ACCEPTANCE.md) · [Issue register](HOSPITAL_V2_PHASE_7_3_6C_ISSUE_REGISTER.md)
