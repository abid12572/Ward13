# Phase 7.3.7A2 — Supplementary environmental audit

Read-only design review. The balanced option adds a small, purposeful perimeter arrangement without treating every corridor as a furnishing location. **Recommend B**, with 12 additions and one conditional rail. Thirteen required room signs and one in-place directory refresh are common to all options.

## Review package

- [Public area design and probe evidence](HOSPITAL_V2_PHASE_7_3_7A2_PUBLIC_AREA_DESIGN.md)
- [Expanded asset register](HOSPITAL_V2_PHASE_7_3_7A2_EXPANDED_ASSET_REGISTER.csv)
- [A, B and C design alternatives](HOSPITAL_V2_PHASE_7_3_7A2_DESIGN_ALTERNATIVES.md) and [detailed placement register](HOSPITAL_V2_PHASE_7_3_7A2_CANDIDATE_PLACEMENT_REGISTER.csv)
- [Signage specification](HOSPITAL_V2_PHASE_7_3_7A2_SIGNAGE_SPECIFICATION.csv)
- [Elevator design refinement](HOSPITAL_V2_PHASE_7_3_7A2_ELEVATOR_DESIGN_REFINEMENT.md)
- [Workstation story exposure](HOSPITAL_V2_PHASE_7_3_7A2_STORY_EXPOSURE_REVIEW.md)
- [Performance estimates](HOSPITAL_V2_PHASE_7_3_7A2_PERFORMANCE_ESTIMATES.md)
- [Decisions and roadmap](HOSPITAL_V2_PHASE_7_3_7A2_DECISIONS_AND_ROADMAP.md)
- [Visual gallery](HOSPITAL_V2_PHASE_7_3_7A2_VISUAL_REVIEW.html), [evidence index](HOSPITAL_V2_PHASE_7_3_7A2_EVIDENCE_INDEX.csv), [new screenshot ZIP](Captures/Hospital_V2_737A2_Review_Images.zip)

The audit uses the [accepted A1 report](HOSPITAL_V2_PHASE_7_3_7A_ENVIRONMENTAL_AUDIT.md), [approved layout](HOSPITAL_V2_LAYOUT.md), [furnishing plan](HOSPITAL_V2_FURNISHING_PLAN.md), [mapping](HOSPITAL_V2_PHASE_7_3_PLACEMENT_MAPPING.md), [C8 implementation](HOSPITAL_V2_PHASE_7_3_6C8_IMPLEMENTATION.md), scene queries and the production prefab inventory. The scope covers five public areas and thirteen corridors/approaches. Verified statics include seven zero-overlap floor candidate proxies and six wall backing contacts at nominal heights. Full widths and camera behavior remain implementation acceptance checks.

## Signage and asset outcomes

Use deep sage `#25453A`, warm white `#F4F3EA`, charcoal `#202623` and safety red `#9D2630`. Use a semibold or bold sans serif and widen long names. Reserve approximately 70–90 mm caps for room IDs and 100–120 mm for priority direction labels. A1's 60° FOV and 414 px reference show about 5.4 pixels of projected height for 120 mm at 8 m. That estimate supports grouping and contrast tests before choosing baked graphics or SDF. Preserve required all-entry coverage, existing EXIT/Floor 02 controls and local architecture. The register gives proposed widths, orientations, backing strategies and verified versus pending conditions.

Reuse verified planters, benches, bins, clocks and sign backing. The repository contains seating, small tables, a water dispenser, wheelchair, fire extinguishers and imported hospital pack meshes. A new poster artwork set is necessary for B, and the corridor rail remains a new asset only if approved. The 14 approved prefab rows retain their existing source/licensing and scheduled-use records. No import or production edit occurred.

## Preflight and final integrity

| Check | Result |
|---|---|
| Git | `ward13_ai_development` at `93eca90975e141e40516ee6ce93324072847a284`. The 7.3.6A milestone `fdd73ac47ee0506192224dda264787bde493b201` is an ancestor. Index empty and `git diff --check` passed with existing line-ending advice. |
| Production file differences | Saved Hospital_V2 blob `922b7dd36269aed3cc48ddd0c55971eee6407f6e` was identical at preflight and final. The same six authorized C8 Z overrides remain the only production diff. No changes under Packages or ProjectSettings. |
| Live Editor | Ward13 Unity 6000.6.2f1, active saved Hospital_V2 in Edit Mode, compilation and asset updating idle. Read-only MCP queries succeeded after captures. No new reload or active test harness observed. |
| Live area and source coverage | 133 connected roots, 70 production prefabs with zero invalid references or scripts found, W3 overlap count zero and zero active NavMesh triangles. The unchanged scene and placement mapping retain coverage of all 128 scheduled requirements. |
| C8 persistence | C5 (18.5500, 0, 1.4355), P25 (−16.6000, 0, 12.5645), X4 (18.5600, 0, −6.5645), N4 (−7.3700, 0, −2.4500). X4 hosts retain approved relative X/Z (−0.2800, 0.0100), (0.0900, 0.0500) and (0.3200, −0.0500). Each relative support height is 0.7116 m, yaw 0°/12°/0°, and scale (1, 1, 1). |
| Source protection | Eleven GLB and four original 4K PNG hashes matched. Live import max and loaded dimensions are 2048 for all four shared textures. Pre-C8 rollback backup still matches `fd4847330dbb183e0f07df68aa9716d0ca204afc`. C1–C8 and A1 evidence remain present. |
| Console | Zero errors, two prior Hale CS0618 warnings and four prior MCP WebSocket warnings. Same count and classes before and after. |
| A2 evidence | 28 unique proposed register IDs, including all 13 room IDs and separate elevator label/door entries. The gallery links 40 decoded images, six new and 34 from A1. All 40 ZIP image hashes and the index matched the source files. |

New files are confined to the A2 reports and registers, six screenshots and review ZIP. Existing modified and untracked C1–C8 and A1 deliverables remain in the working tree. C8-R4 through R6 remain pending. No staging, commit, push or implementation phase took place.
