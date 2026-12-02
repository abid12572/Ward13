# Hospital V2 — Phase 7.2.4D.3.1 prefab and implementation plan

The prefab architecture and controlled geometry sequence are approved. Each step has its own review gate. Only D.3.2A is currently authorized.

| Step | Evidence for separate review |
| --- | --- |
| D.3.2A Mesh Workflow Verification | Unedited round-trip equivalence and isolated Unity inspection, or a documented tooling blocker. |
| D.3.2B Conditional Geometry Trials | C02 adaptation evidence and conditional geometry fit checks. Custom fallback needs separate approval. |
| D.3.2C Large Medical Equipment | Stretcher and crash cart geometry, component boundaries and support. |
| D.3.2D Small Medical Equipment | Reusable monitor head and independent D10 props. |
| D.3.2E Near-source Equipment | Oxygen carrier and extinguisher geometry and mount references. |
| D.3.2F Geometry Validation | Review final geometry, pivots, bounds and budget exceptions before materials. |

Proposed design. No assets, prefabs, collisions or runtime behavior were created. See [approved decisions and inventory](HOSPITAL_V2_PHASE_7_2_4D3_1_PRODUCTION_AUDIT.md), [geometry plan](HOSPITAL_V2_PHASE_7_2_4D3_1_GEOMETRY_PLAN.md) and [material plan](HOSPITAL_V2_PHASE_7_2_4D3_1_MATERIAL_PLAN.md).

## Prefab architecture and dependency conventions

Use a `PF_HV2_<AssetName>` placement root at unit scale with identity local rotation, Unity Y-up, and +Z as the semantic front. Declare front per prefab and apply the approved instance orientation later. Floor root at contact plane, tabletop root at resting surface, wall root on the approved wall face/height. Use local `VisualRoot` only for orientation, non-destructive centering or component offsets. Never move a scheduled placement point to correct a model pivot. Preserve measurable occupied bounds including attachments. Put names on movable parts and justified attachment anchors. Reserve naming for future `CollisionRoot` in Phase 7.2.6. Avoid empty objects.

| Proposed prefab | Hierarchy and shared dependencies |
| --- | --- |
| PF_HV2_MedicalCart | Stable floor root, tray visual/handle, reusable caster assembly ×4, optional `MonitorMount` and independent top surface reference. C02 trial gates production choice. Keep hardware reusable with crash cart only if dimensions and finish are equivalent. |
| PF_HV2_PatientMonitorHead | One shared visual head with named display, feet and display-state material variants. Wall and tray wrapper prefabs nest the same head. Wall instance uses the approved mount reference. No duplicated textures or live behavior. |
| PF_HV2_BloodPressureMonitor, PF_HV2_Stethoscope, PF_HV2_PulseOximeter | Three independent tabletop roots. Group only as an optional X4 arrangement preview. Body, cuff and tube remain logically separable. Share metal/rubber and justified display atlas. |
| PF_HV2_Stretcher | Floor root with frame, independently pivoted backrest and rails, supported mattress/pillow, lift and reusable casters. Name pole and equipment attachments if separate. Head defines semantic front. Use static representative states. |
| PF_HV2_CrashCart | Stable floor root with a VisualRoot for the trial centering offset. Named drawers 01–05, distinct defibrillator and support, oxygen bottle, pole, handles and casters. Drawers and screen stay independently inspectable. Front = drawer direction. |
| PF_HV2_OxygenCylinderCarrier | Stable parked floor root, one complete carrier with named retention/cylinder and wheels. Keep gauge glass optional and separate if needed. Front = regulator/gauge presentation. |
| PF_HV2_FireExtinguisher | Wall-face root, opaque bracket, supported body/nozzle entry and optional separate fictional label. Measure full projection including mounting. Front = toward corridor. |

Names are proposals. Keep geometry/material dependencies in the existing external furnishing organization once authorized. Use project-owned derivative paths and attribution records rather than writing into original archives. No D04-C01 or D03-C01 production dependency. Custom X1 couch, D01 workstations and D08 static curtains belong to Phase 7.2.5.

## Implementation sequence and acceptance gates

| Subphase | Order and acceptance evidence |
| --- | --- |
| D.3.2 Geometry Preparation | First verify an approved round-trip mesh workflow. Existing parser and Unity preview can inspect source geometry, but do not establish a faithful production export route. Dry-run a copy with hierarchy, pivots, UVs, normals and units intact before editing. Prototype the C02 caster/handle and E3 offset and review D02 pole retention early. Preserve hard part boundaries on stretcher and cart, remove only hidden geometry, consolidate identical hardware, then separate D06 head and refine D10. Keep oxygen/extinguisher near source geometry. Compare part counts, source/derivative bounds, pivots, silhouette and contact. Lead reviews any budget or C02 fallback decision. |
| D.3.3 Material and Texture Preparation | Establish a small shared neutral clinical metal/rubber/polymer palette, add emergency red separately. Test D07 resolution and gauge clarity, then monitor and defibrillator static interfaces, labels and texture sharing. Verify color space, tangent normals, clipping/alpha, seams, scale and readability at 1/2/4 m. Produce measured texture inventory, attribution and independent rights confirmation. |
| D.3.4 Equipment Details and Assembly | Validate caster/tray support, separate wall and tray monitor mounts, equipment retention and X4 instrument contact. Test stretcher pillow/rail/lift and pole clearance, crash cart drawers and defibrillator/oxygen retention, oxygen carrier stability and actual extinguisher bracket projection. Pictures and measured bounds must cover moved parts. Use temporary proxy layouts while preserving production coordinates. |
| D.3.5 Production Prefab Construction | Build reusable prefab roots and nested components only after assembly review. Verify oriented bounds, identity root, metre scale, shared asset references, correct attachment direction and static variants, source credits and no stale temporary dependencies. No permanent scene placement or final collision setup. |
| D.3.6 Technical Validation and Visual Review | Compare source and prepared captures in a controlled isolated environment. Measure triangles, materials, actual render submeshes, texture format/memory and world-space fits. Report scene/console integrity, exceptions and remaining in-room work. Lead approval is needed before further phases or placement. |

Choose component reuse and static renderers before LODs. Reuse one geometry/material set across duplicate placements and qualify static batching only for immobile parts. Keep drawers, rail variants or swappable displays separate where needed. A second LOD is justified only if the stretcher or cart still materially contributes cost in 7.2.6 profiling without a visual regression. Avoid unnecessary lights, simulations or runtime scripts. Source primitive counts do not equal achieved draw calls. Compare with Unity rendering statistics/Profiler at fixed resolution on the 8 GB/UHD 620 development target. Document CPU/GPU frame and texture residency evidence. No FPS claims here.

## Unresolved issue register

“Gate” identifies the work that depends on the result. Every item remains open.

| Issue | Future phase and acceptance evidence | Gate |
| --- | --- | --- |
| E16 unsupported .77 m overhang | 7.2.5 design and 7.3 install. Verify terminal support and full approved cloth span. | Curtain support/placement |
| E16 fixture and mounting clearance | 7.2.5 fit trial with actual ceiling fixture, bracket and suspension clearance. | Curtain mounting |
| S1 .10–.15 m outward chair trial | 7.3 measured route, chair pullback and D12 sweep. Preserve current approved coordinates until review. | Placement only |
| D08 gathered/deployed static states | 7.2.5 isolated measured folds and gathered envelope at all four approved spans. | Custom fabrication |
| X4 ~7 mm depth excess | 7.3 wall standoff, usable top and circulation check. | Placement only |
| Approved 4K atlas hold | 7.2.6 visual and memory profiling before any proposed change. | Optimization, no change now |
| Source-material fidelity and unresolved stock art | D.3.3 matched previews and documented rights/original replacements. | Material approval |
| IV transparency and sorting | 7.2.6/7.3 in-room overlapping tubing and glass view tests. | Final visual/placement |
| C02 caster, handle and tray suitability | D.3.2/D.3.4 pivot and assembly trial. Obtain lead decision if custom fallback is needed. | Cart production selection |
| Monitor retention | D.3.4 loaded tray and A1 wall mockup. Verify matched support, rear clearance and retention. | Monitor assembly |
| Instrument surface contact | D.3.4 support test showing cuff contact and all three independently reusable. X4 installed test in 7.3. | Assembly and placement |
| Couch step and approach | 7.2.5 custom geometry with usable supported step within X1, then 7.3 patient/player approach. | Custom and placement |
| Stretcher support and retention | D.3.4 wheel/pillow contact, lift/rail extremes, drip-pole clearance and equipment support. | Assembly |
| Crash cart drawer access and centering | D.3.4 verify oriented ~26 mm offset, closed/open bounds and retention. 7.3 actual reach/door sweep. | Assembly and placement |
| Oxygen cylinder stability | D.3.4 parked floor contacts and strap/restraint support. Check final orientation on site. | Assembly |
| Extinguisher attachment/projection | D.3.4 mock up actual slim bracket and maintain ≤220 mm including hose. 7.3 actual door sweep. | Assembly and placement |
| Actual door sweeps | 7.3 full leaf arcs and wheelchair/player approach after approved mockup. | Placement only |
| Player and third-person camera clearances | 7.3 seated/standing prop routes, camera retraction and stock controller unchanged. | Placement only |
| Final collision validation | 7.2.6 collider types and gameplay contact, repeat at 7.3. | Final library/placement |
| Runtime profiling | 7.2.6 isolated representative stress case and 7.3 furnished profiling. Publish settings, CPU/GPU times and texture memory. | Performance approval |
| Original design records unavailable | Keep current approved D5/layout and recovered requirements authoritative. Do not infer historical D2–D8 or Patient Room 2 quantities. | Documentation constraint |

The workstation download instructions and D01-C02 intake row in the historical sourcing, selection and acquisition plans are superseded by the [approved custom workstation](HOSPITAL_V2_PHASE_7_2_4D2_COMPATIBILITY_REVIEW.md#d01-custom-workstation-requirements). Do not acquire D01-C01. Verify actual tops, cable routes and clearances when Phase 7.2.5 is authorized.

## Decisions for lead review

Review the proposed count and texture budgets, the D.3.2 round-trip workflow and C02 early trial gate. A fallback selection or software/package change would need its own approval. Review any visible loss requiring a budget exception before accepting the prepared model. D.3.2 remains pending authorization.
