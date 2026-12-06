# Phase 7.3.7B-R3 — Technical refinement

**Status: implementation ready for review, validation partial.** The selected technical refinements and isolated launcher are in place. The existing player prefabs have no prompt text reference, so on-screen prompt visibility could not be validated. Full human readability, long-route camera recovery and standalone performance remain separate gates.

The expected published Git and production Unity baselines matched before editing. The authorized B prototype and R1 evidence remained present and unstaged. A verified local backup was recorded before any isolated prototype changes. The [visual acceptance record](HOSPITAL_V2_PHASE_7_3_7B_R3_VISUAL_ACCEPTANCE.md) preserves the project lead's words and all sixteen decisions.

| Subphase | Result | Evidence and limits |
|---|---|---|
| R3.1 | Complete | Accepted B-R2 as consolidated visual review of all 139 screenshots. No individual ratings or human gameplay results inferred. [Acceptance record](HOSPITAL_V2_PHASE_7_3_7B_R3_VISUAL_ACCEPTANCE.md) |
| R3.2 | Complete for prototype | Retained shared bold SDF text, existing indicators and baked artwork. No layout, title, palette or G4 direction edits. [Technique register](HOSPITAL_V2_PHASE_7_3_7B_R3_HYBRID_REGISTER.csv) |
| R3.3 | Selected | Eight BC1 texture swaps in isolated materials. Compared 512 posters and a five-screen atlas, both inactive in the selected build. [Optimization report](HOSPITAL_V2_PHASE_7_3_7B_R3_OPTIMIZATION_REPORT.md) |
| R3.4 | Static pass with review items | All 31 panels backed. 518 conservative door poses yielded zero prototype intersections. Retain existing 13 mm backing embed on 15 plates pending mount-tolerance review. [Mount register](HOSPITAL_V2_PHASE_7_3_7B_R3_TECHNICAL_VALIDATION_REGISTER.csv) |
| R3.5 | Verified | Editor-only launcher works for Abid, Areeba and Haider using existing spawning and camera logic. Repeated exit/restore verified. [Launcher report](HOSPITAL_V2_PHASE_7_3_7B_R3_LAUNCHER_REPORT.md) |
| R3.6 | Partial | Short move and camera samples and D06 E-open/cross passed across the three characters. Actual on-screen prompt visibility blocked. Full route, sustained camera recovery and story closure gameplay were not rerun. Available fixed-camera render counters are documented. [Regression report](HOSPITAL_V2_PHASE_7_3_7B_R3_REGRESSION_REPORT.md) |

Prior constraints come from the [A1 audit](HOSPITAL_V2_PHASE_7_3_7A_ENVIRONMENTAL_AUDIT.md), [A2 audit](HOSPITAL_V2_PHASE_7_3_7A2_SUPPLEMENTARY_AUDIT.md), [signage specification](HOSPITAL_V2_PHASE_7_3_7B_SIGNAGE_DESIGN_SPECIFICATION.md), [original B report](HOSPITAL_V2_PHASE_7_3_7B_IMPLEMENTATION_REPORT.md) and [C8 published baseline review](HOSPITAL_V2_PHASE_7_3_6C8_R6_PUBLICATION_REVIEW.md). Existing historical reports and the R1 archive were preserved.

Review [51 new captures](HOSPITAL_V2_PHASE_7_3_7B_R3_VISUAL_REVIEW.html), [evidence hashes](HOSPITAL_V2_PHASE_7_3_7B_R3_EVIDENCE_INDEX.csv), [per-texture measurements](HOSPITAL_V2_PHASE_7_3_7B_R3_OPTIMIZATION_MEASUREMENTS.csv), [remaining decisions](HOSPITAL_V2_PHASE_7_3_7B_R3_DECISION_REGISTER.md), [R4 proposed plan](HOSPITAL_V2_PHASE_7_3_7B_R3_R4_HUMAN_TEST_PLAN.md) and [final integrity and cleanup](HOSPITAL_V2_PHASE_7_3_7B_R3_FINAL_INTEGRITY.md).

New source assets are confined to the isolated workspace. Existing prototype changes are the eight material base texture references and one copied-spawner enabled flag. No new production content, staging, or actual human acceptance. Phase 7.3.7C and elevator work did not start.
