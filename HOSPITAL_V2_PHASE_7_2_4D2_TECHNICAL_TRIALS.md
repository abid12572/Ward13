# Hospital V2 — Phase 7.2.4D.2 technical trials

**Phase 7.2.4D.2 — Completed and approved by the project lead.** Four source trials passed review with refinements. D01-C02 remained unavailable through the publisher’s account workflow. The [approved custom-workstation decision and production requirements](HOSPITAL_V2_PHASE_7_2_4D2_COMPATIBILITY_REVIEW.md#project-lead-approval) close external intake. Measurements and workstation access findings below preserve the trial record.

## Starting checkpoint and method

Local and live origin matched `8ee755891ef24ef4e25acd21cacda9ce0f27e8c9` on `ward13_ai_development` with a clean tree. Unity MCP reported Hospital_V2 loaded, saved and in Edit Mode. The 16 prefabs, eight materials and 19 textures were intact. All seven Batch 1 GLBs matched their recorded hashes. Read the approved furnishing plan and SVG, D5 requirements, prefab prep and Batch 1 records, acquisition manifest and third-party policy. Earlier original D2–D8 documents and Patient Room 2 historical quantities remain unavailable, as already documented. R1/N1/C1/X2 tabletop hosts are scheduled designs. A stocked, finished approved desk/counter geometry is not available to use as a placement reference.

GLB v2 headers, binary buffer bounds and triangle indices were checked with the adapted Batch 1 parser. Positions were transformed by scene node matrices in source metres. Unity MCP repeated bounds on temporary preview meshes after reflecting Z and correcting winding. PreviewRenderUtility rendered neutral diagnostic meshes with flat colors and recalculated normals. Available source UVs/normals and images were inspected as data. The neutral renders do not reproduce source texture fidelity, alpha or screen emission. No Unity asset was imported, no package was added and no source geometry was altered.

| Candidate | Unity-verified W × H × D (m, rounded) | Source triangles / primitive vertices | Meshes / primitives / materials | Attributes | Embedded images |
| --- | --- | ---: | ---: | --- | --- |
| D02-C02 | 0.749416 × 1.609746 × 2.086498 | 23,504 / 20,145 | 4 / 26 / 17 | 5/26 UV, all normals | 6×256² + 1×1024² |
| D05-C01 | 0.867915 × 1.629918 × 0.549660 | 30,007 / 25,960 | 7 / 50 / 21 | 8/50 UV, all normals | 2×1024² |
| D07-C01 | 0.198000 × 0.909000 × 0.216000 | 3,092 / 3,034 | 14 / 14 / 9 | 14/14 UV, all normals | 9×2048² |
| D09-C01 | 0.169000 × 0.577000 × 0.199000 | 1,588 / 1,536 | 1 / 6 / 6 | 1/6 UV, all normals | 1×256² |

Vertex counts include splits at primitive boundaries. Each texturable portion exposes UVs where counted. Sources have no animation clips, although named rails, drawers and screens provide component boundaries for future controlled preparation. No invalid triangle indexing or missing position streams were found. Texture slot count, image count and primitive count represent different risks. No Unity import material or frame timing was measured.

### D02-C02 Hospital Stretcher

Geometry is Y-up, at unit metric scale. Root Frame pivot is zero. The raised head occupies source −Z, with separate Back_Section and Rail_L/R nodes and useful origin offsets. Mattress, pillow, deck, rear raised section, hand grips, rails, underframe lift posts, lower tray cylinder and four caster assemblies are recognizable. Low vertices appear in all four wheel quadrants within 2 mm of the floor minimum, which is 0.427 mm above source Y=0. The source height is 1.610 m and the raised back reaches 1.209 m. A drip pole reaches the upper bound and is part of Frame, so convenient node-level removal is unavailable. No platform load test or rail sweep was performed.

23,504 triangles match the listing. Plan toward roughly 12,000 while retaining wheel and support silhouettes, using fewer repeated curved segments, consolidation and shared finishes. The source label material is alpha MASK. The stretcher is visually coherent at typical game distances. Neutral images do not validate fabric or labels.

### D05-C01 Crash Cart

Y-up, source drawer face +Z, root Cart pivot zero. The five drawers have separate pull-out nodes, and the actual defibrillator has its own housing, display and paddle geometry as a distinct model. The tray, casters, accessory carrier, oxygen bottle and tall pole are visible. The outer geometry lives partly in the parent Cart node, so the handle and accessories require part-level review before extraction. The shelf and caster silhouettes are readable. Four lower wheel zones are within 2 mm of the lowest vertex at 0.247 mm above source floor. Drawer-front operation, contents, pull-out envelopes and wall/camera clearance are future work. Preserve realistic grips and clinical identity. Do not substitute the Batch 1 patient monitor for the defibrillator.

30,007 triangles match the listing. The 18,000-triangle preparation ceiling requires about 40% reduction. Use common trolley metal and polymer finishes where compatible, consolidate repeated wheel/pull geometry and draw calls, and keep the actual defibrillator silhouette. Source has one blended clear-plastic material and masked label artwork. Quarantine provided screen/label content and later create fictional labels and defibrillator display.

### D07-C01 Innerscene oxygen cylinder

Metric Y-up, native pivot 0 and model rests at Y=0. Gauge/front points toward source +Z. Separate cylinder body and shoulder, post valve, handwheel, regulator, selector knob, outlet, gauge face/glass/needle, carrier frame and two wheels are present. No separate upright flowmeter is listed in the hierarchy. The geometry and preview show carrier support and two bands as part of the frame silhouette. The cylinder base and wheel vertices reach floor level. The complete 0.198 × 0.909 × 0.216 m matches listing dimensions. Source has 3,092 triangles versus a 4,000 planning target. Confirm retention/resting orientation and any extra stand needed before production. The gauge glass is alpha BLEND. Nine 2K images and nine materials are disproportionately expensive for a small repeated prop. Evaluate texture consolidation and a lower-resolution shared map before runtime use.

### D09-C01 Powder Fire Extinguisher

Y-up, origin at base, with gauge toward source +Z. Valve, operating lever, safety pin, pressure gauge, base, hose and blank label band are visible; most features share the Powder_Fire_Extinguisher mesh. Six primitives/materials, no source mounting bracket. Full front-to-back extent including hose is 0.199 m. The isolated wall-plane test adds a 0.015 m standoff behind the furthest point, leaving 0.006 m against the 0.220 m placement limit. A wall proxy represents the reference plane only. Its thickness is excluded from the projection. No bracket attachment or in-room access was tested. Keep hose and gauge readability and use a fictional label. Source 1,588 triangles matches the listing, leaving modest room under the ~2,000 budget for a bracket.

### D01-C02 Workstation

BLOCKED. Listing reports 12,548 triangles for the package scene, with separately listed monitor, keyboard and mouse and 1024² monitor and 256 × 512 keyboard/mouse textures. Those figures do not establish extracted geometry, separate stands, support contact, finished worktop fit, licensing of the screen art or source material fidelity. Do not prepare production screens or accept stock branding. Evaluate independent reusable components, cables and shared materials after manual intake.

## Memory and device considerations

A conservative decoded RGBA32 full mip estimate is 7.33 MiB for D02, 10.67 MiB for D05, 192 MiB for D07 and 0.33 MiB for D09, per distinct model texture set. Actual GPU compression, color/normal formats, sharing, upload overhead and texture streaming remain unmeasured. Repeated placement can share texture sets and meshes but still contributes visible render instances and draw calls. D05’s 50 and D02’s 26 primitives particularly merit batching/material review. Favor static geometry and tuned maps rather than expensive transparent effects. This is a source and diagnostic evaluation for the 8 GB integrated-graphics development environment, with no runtime FPS result. Preserve the approved 4K atlas.

## Final integrity checks

Unity MCP confirmed that Hospital_V2 was still loaded, saved and in Edit Mode. Its final Console entries matched the baseline MCP WebSocket and UnityConnect token-exchange messages. No new Console errors were observed and no fresh project compilation was run. Git showed changes only to the Batch 2 reports and captures, the progress and attribution documents, and the Batch 1 gallery count correction. Both galleries passed local link validation. The Batch 1 backup manifest still passed and all four Batch 2 archive hashes matched staging.
