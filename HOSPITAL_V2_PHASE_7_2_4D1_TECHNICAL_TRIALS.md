# Hospital V2 — Phase 7.2.4D.1 technical trials

**Phase 7.2.4D.1 — Completed and approved by project lead.** The [approved decisions](HOSPITAL_V2_PHASE_7_2_4D1_COMPATIBILITY_REVIEW.md#project-lead-approval) supersede earlier trial recommendations. Measurements describe evaluation geometry. Production preparation, source-material fidelity, in-room fit, collisions and runtime checks remain pending.

## Resumed source measurements and outcomes

| ID | Actual W × H × D (m) | Triangles / primitive vertices | Meshes / primitives / materials | Embedded images | Outcome |
| --- | --- | ---: | ---: | ---: | --- |
| D04-C01 | 0.400000 × 0.720000 × 0.280000 | 4064 / 4128 | 8 / 8 / 8 | 0 | FAIL |
| D04-C02 | 0.420000 × 0.730000 × 0.300000 | 8080 / 8160 | 12 / 12 / 12 | 0 | CONDITIONAL |
| D10-C01 | 0.191094 × 0.096000 × 0.217000 | 5068 / 5136 | 9 / 9 / 9 | 0 | CONDITIONAL |
| D10-C02 | 0.156000 × 0.034000 × 0.212000 | 4068 / 4108 | 5 / 5 / 5 | 0 | PASS |
| D10-C03 | 0.092157 × 0.069907 × 0.050000 | 2068 / 2136 | 7 / 7 / 7 | 0 | CONDITIONAL |

All five files use Y-up metres, rest at Y=0, and have separable mesh nodes with offsets baked into the geometry. Unity in-memory bounds matched the parser. Preview normals and flat colors are diagnostic. Source material fidelity and runtime performance remain unverified. C01 has two wheel-like discs and one side grip. C02 has four discs and no dedicated push handle. The discs read more like fixed feet than articulated casters. The BP monitor has feet, three keys, blank display, cuff and tube. Its cuff underside sits 9 mm above the tray when the monitor rests on its feet. The stethoscope has earpieces, tubing and chestpiece. The pulse oximeter has jaws, hinge, pads and a plain display. There are no missing required instrument components.

Trolley source counts are 4,064 and 8,080 against 224 and 400 listed. D10 totals 11,204 against 644 listed. Metric bounds match published sizes. The source geometry budget is therefore materially higher than first forecast. C02 needs at least a 2,080-triangle reduction to meet the 6,000 planning ceiling before additional detail. Future preparation could reduce repeated round segments and consolidate materials. Neither was performed here. D06 remains CONDITIONAL for attachment verification and stock screen replacement. D03 remains CONDITIONAL as source geometry, with custom preferred on fit and access grounds.

## Resumed integrity checks

Unity MCP confirmed Hospital_V2 loaded and saved in Edit Mode. The final Console returned MCP WebSocket messages and UnityConnect token-exchange messages. No project compiler error was reported, and no compile was forced. Git whitespace checks passed with the routine LF-to-CRLF notices. The scene, package and project settings, layouts and all 16 prefabs, eight materials and 19 textures remained unchanged. Gallery links validate against 33 PNGs and the preserved footprint diagram.

## Initial two-model measurements

The following initial record preserves the two original source reports and the earlier blocker.

**Partially completed. Awaiting the five kernelCAD source files.** Hospital_V2 remained loaded, saved and in Edit Mode. The approved scene, layout, materials, gameplay, package dependencies and all 16 prefabs, eight materials and 19 textures are unchanged.

## Inspection method

The existing package manifests exposed no GLB importer, and no Blender or Assimp executable was found in PATH or the checked installation locations. The trial used an offline GLB v2 parser for triangle primitives and embedded buffers. It applied the default-scene node matrices to the vertices in source metres. It then passed neutral, temporary mesh copies to Unity MCP’s in-memory PreviewRenderUtility, reflecting source Z and reversing winding to preserve orientation. Source geometry was not rescaled. Unity mesh bounds independently matched the file measurements. Preview normals were recalculated and flat material colors were approximate. UVs, source normals, textures, transparency and material fidelity were inventoried or left for later fidelity checks rather than reproduced in the preview. The measured hierarchy is in the local JSON. No source or converted asset entered Unity’s Assets directory, no scene asset was created and no production materials were changed.

| Candidate | Actual complete W × H × D | Triangles / primitive vertices | Source meshes / primitives / materials | Embedded images | Outcome |
| --- | --- | --- | --- | --- | --- |
| D03-C01 | 0.800000 × 1.139722 × 1.869968 m | 5,346 / 4,842 | 2 / 9 / 6 | Six 256² JPEGs, including albedo and normal images | CONDITIONAL body geometry, full assembly fails X1 |
| D06-C01 | 0.453259 × 0.325151 × 0.298517 m | 5,020 / 3,739 | 11 / 19 / 12 | Fourteen 2,048² JPEGs, including stock panels and material texture maps | CONDITIONAL housing, mount trials outstanding |
| D04-C01, D04-C02, D10-C01, D10-C02, D10-C03 | Unavailable | Unavailable | Unavailable | Unavailable | BLOCKED, official endpoints returned 404 |

Numbers are counted per used primitive, including vertex splits, not a unique-vertex weld count. The model origins are floor-aligned at Y=0 for the full source scenes, including the monitor cables. No invalid triangle indexing or missing position primitives were encountered in either GLB. Asset file size is not runtime memory. UV and normal-map quality, original alpha, in-engine source materials and runtime performance remain unverified.

### D03-C01 Examination Couch

Source coordinates are Y-up in metres, with the head at source +Z. Full bounds are X −0.300 to +0.500, Y 0 to 1.139722, Z approximately −0.935 to +0.934968. The source has Exam_Couch at origin and Back_Rest with a separate pivot near (0, .63, .35). A separate node supports a later headrest study. No adjustment mechanism was verified. The fixed upholstered platform upper vertices reach Y=.71991 m, the raised back upholstery Y=1.01460 m, and the highest head assembly reaches Y=1.139722 m. Frame and feet reach Y=0. The size and 5,346 triangles agree with the rounded listing.

The step, two short supports and tread can be isolated by mesh connectivity in a diagnostic copy. They are four disconnected islands across two shared-material primitives inside Exam_Couch, not an independent scene node. Together they measure .220 × .046 × .380 m, Y=.200–.246, and contain 178 triangles. The diagnostic body with those islands excluded measures .600 × 1.139722 × 1.869968 m, 5,168 triangles. No step piece was removed from the original. Some Y=.74423 geometry belongs to paper/support detail, so it is distinct from the fixed upholstered platform height. The 8,000-triangle budget leaves ample room for later iteration if a safe step arrangement exists.

### D06-C01 Patient Monitor

Source is metric Y-up, display towards source +Z. Full scene min/max X −.294759/.158500, Y 0/.325151, Z −.075000/.223517. The listed .317 × .270 × .150 m housing is accurate to the mesh. The separate screen node spans .258 m wide and .169 m high with a dedicated printed display/control-panel material region. Cables and sensors are separate nodes. Excluding them leaves 2,196 triangles and a .322 × .321 × .164 m assembly including feet, handle, bezel and ports. Feet contact is Y=.004151 m once those loose components are excluded. The bare housing node starts at Y=.012151 and the carry handle reaches .325151. Put a reused head on its feet rather than the full source origin. No mounting bracket is in the supplied assembly.

Visual captures show a clean clinical housing and readable screen proportions. Full texture bindings and screen graphics are intentionally absent from neutral captures. The stripped geometry is below the 4,000-triangle planning budget including future mounts, but the actual wall/tray assembly and preparation cost remain unverified. Fourteen 2K maps and twelve material definitions merit later consolidation after the head and mount are approved. No optimization was performed.

## Final verification

Unity MCP live checks confirmed Hospital_V2 remained clean in Edit Mode. The first in-memory preview helper compilation failed because PreviewRenderUtility is not IDisposable. Explicit cleanup fixed it and the rerun rendered all seven PNG views. Unity Console returned the same pre-existing MCP WebSocket transport message before and after. No new project script compilation messages were observed. No project script compilation was forced. The original GLBs, derived review geometry and parser remain under ignored Library staging. PNG and SVG review evidence is under `Captures/Hospital_V2_724D1/`.

[Acquisition register](HOSPITAL_V2_PHASE_7_2_4D1_ACQUISITION_REGISTER.md) · [Fit review](HOSPITAL_V2_PHASE_7_2_4D1_COMPATIBILITY_REVIEW.md) · [Visual evidence](HOSPITAL_V2_PHASE_7_2_4D1_VISUAL_REVIEW.html)
