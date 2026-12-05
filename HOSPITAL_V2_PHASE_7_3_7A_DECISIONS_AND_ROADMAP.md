# Phase 7.3.7A — Decisions for project-lead review

The ten high-level design decisions remain approved. The options below remain proposals. Evidence links point to the [visual gallery](HOSPITAL_V2_PHASE_7_3_7A_VISUAL_REVIEW.html), [placement register](HOSPITAL_V2_PHASE_7_3_7A_PLACEMENT_REGISTER.csv) and [technical audit](HOSPITAL_V2_PHASE_7_3_7A_ENVIRONMENTAL_AUDIT.md).

| Decision | Options and recommendation | Reason, evidence and dependency |
|---|---|---|
| Palette | Existing monochrome, mixed branding, or shared sage/ivory with safety red. Recommend shared palette. | Consistent hospital identity and stronger hierarchy. Compare G4 and G7 in actual light. Share opaque materials. |
| Typography and rendering | Existing baked graphics, one shared improved baked atlas, or SDF. Prototype baked and SDF, select by legibility and draw cost. | Existing 1024 atlas is the quality baseline. Retain font license and test approaches at editor and standalone resolution. |
| Standard room dimensions | 0.55 m compact, 0.70 × 0.20 m standard, 0.90 m wide. Start standard. | 13 candidate fascia locations and nominal 0.678 m vertical space above headers. Keep ≤28 mm projection. Confirm fascia and glyph tests. |
| Directional dimensions | Keep existing plate sizes or trial 0.72–0.90 × 0.24–0.30 m. Trial the latter where needed. | G4/G5/G9 demonstrate hierarchy and oblique-read concerns. Changing plate size also requires backing and fixture checks. |
| Heights | Uniform line or context-specific. Use room centre Y2.82 m and directional Y2.20–2.35 m. | Cabin needs an adjacent fascia trial, plus mounting and realistic approach verification. |
| Naming | Plain names, numbered rooms, or invented departments. Use approved plan labels and existing patient room numbers. | Room register provides traceability. Keep Floor 13 story boundary pending. |
| Hall quantities | Keep floor layout, add one optional visitor panel, or add seats/queue hardware. Prefer floor layout and one optional panel. | Existing bench supply and W3 reserve. Add wall content only if it gives visitors useful information. |
| Corridor quantities | Refresh existing signs only or add up to two repeaters. Start with refresh and gate additions on walking trials. | Live corridor samples and historical plan show route constraints. Two optional locations avoid floor obstacles. |
| Placement regions | Header/backing regions in placement register or freestanding furniture. Prefer wall/trim mounting. | Exact trial positions need verified mounted bounds, door sweeps and camera checks. |
| Reuse | Use existing assets or commission replacements. Reuse the 17 listed types and parked leaves where appropriate. | Prefab inventory covers dependencies. No new downloads, materials only as needed. |
| Missing assets | Single sign kit plus controlled elevator logic, or separate art and meshes per location. Prefer shared kit. | Three requirement groups. Supports lower material count and less duplicated geometry. |
| Elevator geometry | Existing leaves, modified leaves or entirely new doors. Trial existing leaves and alignment. | 25 mm parked clearance per side and 2.5 mm depth gap demand full sweep check. |
| Elevator interaction | Existing fixed-open threshold, dedicated local call behavior or full floor system. Trial local call behavior. | Keep production interaction path and leave story transitions gated. Confirm state machine and prompt routing first. |
| Elevator default | Parked open or initially closed. Start open. | Preserves current exploration baseline while doors are trialled. Closed default requires explicit acceptance. |
| Closing safety | Audible timed close, occupancy hold or reverse-on-obstruction. Combine hold plus safe reversal. | Test all controllers and retain colliders. Measure coverage and avoid physics traps. |
| Story boundary | Purely decorative panel, callable local doors or future gated transition. Keep existing panel story state and authorize transitions separately. | Existing reserved 13 label and restricted Floor 02 are production context. Verify captions and exposure with lead. |
| Additional omissions | More furnishings or selective visual improvement. Select sharper signs, targeted wall visual and deferred shadows. | Existing approach clearances, contact depth and internal screen visibility warrant review. Profile actual changes. |
| Sequence | Parallel permanent edits or checkpointed sequence. Use gated B–F below. | C8 completion protects the production baseline and keeps environmental changes reviewable. |

## Proposed checkpoints

| Phase | Work and gate |
|---|---|
| C8 prerequisite | Reconcile C8-R4 documentation, obtain R5 human acceptance, publish and verify R6. Retain cabinet corrections and existing evidence. |
| 7.3.7B | Prototype signage style and text approach, walk 13 entrance approach positions, verify graphics read distances and approve sign spec. Review art pack and license before asset preparation checkpoint. |
| 7.3.7C | Confirm placement intent for halls and corridors. Inspect candidate backing at mount height, floor reserve, sweeps and comparable camera viewpoints. Lead approves quantities and candidate transforms before scene edits. |
| 7.3.7D | After prerequisites and explicit approval, implement and validate controlled elevator doors in an isolated workflow. Publish a dedicated verified checkpoint only after door, obstruction and story gates pass. |
| 7.3.7E | Implement only approved environmental items. Verify full static scene diff, door clearance, all character routes, signage links and textures, W3 and run comparable performance samples. Leave evidence for review. |
| 7.3.7F | Human visual and gameplay acceptance, resolve review findings, approve dedicated publication and verify actual remote checkpoint. |
| 7.3.6D | Separately authorized controlled final visual and performance validation, including contact shadows and standalone profiling on the 16 GB UHD 620 target. Carry the workload/readability questions forward. |

No subsequent phase was started.
