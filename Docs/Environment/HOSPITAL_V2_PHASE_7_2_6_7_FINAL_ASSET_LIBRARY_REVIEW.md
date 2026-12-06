# Hospital V2 · Final furnishing library review

**Status** Project-lead approved. Phase 7.3.1 authorized after publication.

[Full prefab inventory](HOSPITAL_V2_PHASE_7_2_6_7_PREFAB_INVENTORY.tsv) · [Texture inventory](HOSPITAL_V2_PHASE_7_2_6_7_TEXTURE_INVENTORY.tsv) · [Phase 7.3 placement mapping](HOSPITAL_V2_PHASE_7_3_PLACEMENT_MAPPING.md) · [Visual gallery](HOSPITAL_V2_PHASE_7_2_6_7_VISUAL_REVIEW.html)

## Published Phase 7.2.5 checkpoint

The project lead approved the 40 custom furnishings, three D10 refinements, custom visuals and materials, and the E16 offset support proposal for future in-room implementation and validation. The Phase 7.2.5 commit `cefcb8a7b01babbe570f538797b5c609d771382b` was pushed on `ward13_ai_development`. A direct remote query matched local HEAD with a clean tree before the combined work began. The verified duplicate extraction of the review ZIP was preserved outside Git in `Library/Ward13_725/Extracted_Review_Duplicates`. The original captures and ZIP are in the published checkpoint. [Approved Phase 7.2.5 report](HOSPITAL_V2_PHASE_7_2_5_CUSTOM_FURNITURE.md)

## Prefab library, geometry and collision

- **70 of 70 reload and reference checks passed**. This includes 16 MadDuck wrappers, 14 external prefabs and 40 native custom prefabs. The three D10 accessories are counted in the external library. Every measured rendered bound, root transform, triangle and vertex count, renderer count, material and texture assignment, and nested-prefab count matched the pre-optimization audit. The inventory distinguishes one-per-location states, reusable subassemblies and unscheduled variants.
- The library uses **228 referenced meshes** and **45 referenced textures**, with deduplicated Unity Editor estimates of **11.18 MiB mesh objects** and **319.42 MiB texture objects** across the library. These object totals can include Editor copies, and the library contains variants that will not render simultaneously. The sum of triangles across all 70 prefabs is **210,975** including variants and shared components. Shape, topology and texture import settings stayed the same.
- **25 prefab definitions** received conservative shadow changes for shallow wall graphics, static leads and curtain runners. Library shadow-eligible renderers dropped from **297 to 257** with geometry unchanged. Cloth, larger furniture and clinical equipment retain their visual shadows. No decimation or LODs were justified by this isolated data. The prepared stretcher and crash cart remain at **23,758** and **29,995** triangles. BP monitor, stethoscope and pulse oximeter remain at **6,206**, **3,452** and **2,230**. Deployed curtains remain at **5,752–7,336** including rail hardware and two-sided cloth.
- **30 prefab assets have collision**, including inherited IV pole collision in the assembled variant. Overall **54 prefab files** changed through collision or shadow configuration. Broad solid bodies use one or more inset boxes. Desks and shelves use separated tops, supports and modesty panels where applicable. Beds, stretchers, wheelchairs, carts and the exam couch separate major occupied surfaces. IV collision covers the base and shaft. The attached bag, magazines, tabletop instruments, mugs, papers, and other minor decorative props remain nonblocking. Curtain cloth, rails and runners are visual-only in both states. The wall monitor, basin and extinguisher have simplified projection collision. No Rigidbody, MeshCollider, physics matrix or layer changes were introduced. Native prefab defaults and existing layer assignments were retained.
- The existing tabletop and loose screened components remain independently reusable. No dependency on the temporary benchmark or 2K copies survived. No missing scheduled furnishing category was found. The generic staff chair and S1 first-fit table remain clearance-dependent. S1’s optional fallback table is outside this preparation until the trial decides fit.

[Collision on furniture](Captures/Hospital_V2_726_7/Collider_Furniture.png) · [Collision on equipment](Captures/Hospital_V2_726_7/Collider_Equipment.png)

## 4K versus 2K atlas

Temporary Unity import copies used the same texture settings and changed maximum size from 4096 to 2048. Cameras, model transforms, lighting, exposure and output resolution were fixed within each side-by-side pair. The three sampled models were the clinical cabinet, warm cabinet and visitor chair. Distances were 0.96 m and 3.8 m. The approved base-colour textures are sRGB BC7. Shared normals use linear BC5 and Normal Map import, and the linear packed mask uses BC7 with input alpha. Mip counts are 13 and 12 for the respective resolutions.

| Map | 4K Editor object bytes | Temporary 2K Editor object bytes |
| --- | ---: | ---: |
| Shared base colour | 44,740,224 | 5,593,360 |
| Clinical cabinet base colour | 44,740,259 | 5,593,395 |
| Shared normal | 44,740,224 | 5,593,360 |
| Shared packed mask | 44,740,224 | 5,593,360 |
| **Total** | **178,960,931** | **22,373,475** |

The 4K and 2K top mip payloads across four BC7/BC5 textures are approximately 64 and 16 MiB, or approximately 85.33 and 21.33 MiB including complete mip chains. The predicted **64 MiB** full-mip payload reduction is separate from the measured Editor object difference, which also reflects import/readability overhead. GPU residency was not measured. The 2K copies softened some fine laminate grain at close range. The clinical panel boundaries, hardware, and upholstery pattern remained legible in the tested gameplay views. **Recommend approving 2K as the normal development/gameplay cap after reviewing the comparisons. Keep the 4K original PNG sources.** The project lead approved 2K. Default and Standalone maximums are now 2048 for the four maps. Unity confirmed 2048², 12 mips, three BC7 maps and one BC5 normal map. The original 4096² PNGs and GUIDs remain intact.

The custom atlas is 1024² BC7, and medical monitor displays are 256 × 128 DXT1. External embedded equipment textures in this library are 256² or 512² RGB24. The IV bag base colour retains input opacity, with existing normal and packed mask maps and transparent material. No source textures, colours or artwork changed. Final IV transparency sorting against occupied-room backgrounds and hardware views remains open.

## Representative performance

### Editor render before and after

Unity 6000.6.2f1, Intel UHD Graphics 620, **16,191 MB detected system RAM**. Fixed 960 × 540 offscreen target, orthographic framing per rack, two directionals, fixed exposure and transforms. Each case had two warm-up submissions and four measured synchronous preview renders plus readback. The reported value is the lower middle sample. Geometry totals and submitted material slots sum enabled renderers by instance and exclude engine passes. Timings include the PreviewRenderUtility and readback overhead.

| Case | Instances | Renderers | Submitted slots | Asset triangles | Asset vertices | Shadow-eligible renderers, before → after | Editor render/readback ms, before → after |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Patient room | 5 | 6 | 6 | 45,406 | 35,980 | 6 → 6 | 18.96 → 14.42 |
| Emergency | 6 | 66 | 126 | 76,071 | 69,329 | 64 → 64 | 14.75 → 14.43 |
| Reception | 4 | 24 | 24 | 7,328 | 5,688 | 22 → 20 | 13.84 → 13.32 |
| Nurse station | 4 | 26 | 26 | 6,738 | 4,438 | 24 → 22 | 13.54 → 13.03 |
| Examination | 6 | 46 | 46 | 17,040 | 13,558 | 43 → 42 | 13.46 → 13.23 |
| Staff and storage | 5 | 18 | 18 | 8,466 | 4,428 | 17 → 17 | 14.11 → 13.28 |
| Curtains | 3 | 18 | 18 | 16,112 | 9,084 | 18 → 12 | 14.28 → 14.27 |
| Combined | 33 | 204 | 264 | 177,161 | 142,505 | 194 → 183 | 15.98 → 15.84 |

### Isolated Unity Play Mode

A temporary empty scene ran on the same laptop with an independent 960 × 540 render texture, hard-shadow directionals and the same rack placements. Each case discarded the first 10 Editor updates and took the median of the following 25. The first eight runs replayed the original shadow flags in memory after preparation. The next eight used prepared flags. The actual pre-optimization evidence is the Editor render table above. No production scene, Game View resolution preference, render settings, or physics settings changed to conduct this test.

| Trial | Rack | Editor update interval ms | Main thread ms | GPU counter ms | SetPass | Profiler triangles | Profiler vertices |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Shadow baseline replay | Patient room | 7.75 | 7.72 | unavailable | 12.00 | 199,504 | 157,790 |
| Shadow baseline replay | Emergency | 9.58 | 9.70 | 7.42 | 18.00 | 333,891 | 302,836 |
| Shadow baseline replay | Reception | 6.26 | 6.16 | 5.63 | 15.00 | 33,736 | 26,672 |
| Shadow baseline replay | Nurse station | 6.07 | 5.94 | 4.98 | 15.00 | 30,694 | 20,374 |
| Shadow baseline replay | Examination | 7.02 | 6.96 | 5.50 | 13.00 | 69,258 | 54,802 |
| Shadow baseline replay | Staff/storage | 5.98 | 6.17 | 5.08 | 13.00 | 38,982 | 20,394 |
| Shadow baseline replay | Curtains | 5.97 | 5.94 | 5.09 | 11.00 | 78,342 | 44,262 |
| Shadow baseline replay | Combined | 7.74 | 7.73 | 7.25 | 22.00 | 1,015,535 | 815,200 |
| Prepared | Patient room | 7.23 | 6.98 | 5.02 | 12.00 | 199,504 | 157,790 |
| Prepared | Emergency | 7.43 | 7.31 | 5.51 | 18.00 | 333,891 | 302,836 |
| Prepared | Reception | 7.16 | 6.86 | 5.36 | 15.00 | 32,896 | 26,222 |
| Prepared | Nurse station | 7.51 | 7.48 | 4.91 | 15.00 | 29,854 | 19,924 |
| Prepared | Examination | 8.21 | 8.11 | 6.11 | 13.00 | 68,922 | 54,622 |
| Prepared | Staff/storage | 6.43 | 6.43 | 5.22 | 13.00 | 38,982 | 20,394 |
| Prepared | Curtains | 9.57 | 9.70 | 6.41 | 11.00 | 65,694 | 37,566 |
| Prepared | Combined | 8.76 | 8.83 | 7.33 | 22.00 | 994,391 | 803,986 |

Unity did not supply usable render thread or batch counters. The patient-room baseline GPU counter was unavailable. The triangle and vertex counters include rendering passes. The combined rack reduced reported submission from **1,015,535 to 994,391 triangles**, with SetPass **22 → 22**. Median main thread was **7.73 → 8.83 ms** and the GPU counter **7.25 → 7.33 ms**, so this short sequential run establishes no speedup. The reciprocal of combined Editor update intervals was about **129 → 114 updates/s**. This is not standalone game FPS. Camera rendering to a texture, Editor scheduling, the installed system's 16 GB RAM, sample size and pass content all limit applicability to the final 8 GB target. The occupied hospital, player, camera, post-processing, shadow complexity, navigation and dedicated-GPU laptop require a representative game build profile.

## Assembly and fit evidence

| Assembly | Isolated result | Carry forward |
| --- | --- | --- |
| IV pole and bag | Nested bag attachment and BagHook share the measured root position (−0.0090, 1.6856, 0.2490) m. Grounded pole, nonblocking bag. | Behind-the-cloth depth sorting, route yaw and final tubing clearance. |
| Wall and trolley patient monitor | Two mount prefabs load. Wall bracket projects 205 mm overall from local mounting plane. Retention plate 0.330 × 0.182 m seats on the cart's top tray at Y=0.572 m. Static display states retain the approved fictional artwork. | Verify fasteners/backing, display angle, and actual occupied trolley/wall clearance. |
| Stretcher | Preserved the original visible pillow, mattress/backrest, rails, drip pole and wheels. Current assembly min Y is floor contact. Retention bands remain on the lower oxygen cylinder. Collider uses deck/backrest, rails and lower support volumes. | Confirm physical retention and pillow/backrest contact from final room viewpoints and bed approach. |
| Crash cart | +26 mm local visual-root correction remains on an identity placement root. Defibrillator collision is aligned to its measured bounds. Drawers and mounted equipment remain separate. | Confirm drawer travel/access, visual support and occupied-room clearance. |
| Medical cart | Four caster tyres reach the support plane. Collider uses measured trays, open frames, push grip and casters. | Monitor and accessory mounts, handle clearance and actual movement routes. |
| Oxygen cylinder carrier | Carrier, retention details, wheels, gauge and valve load together. Visual bounds reach the floor plane. | Actual installed parked support and cylinder retention. |
| Extinguisher | Complete assembly, including its bracket, measures **215.4 mm** from the mounting plane. The isolated model has **4.6 mm** remaining under the 220 mm cap. | Confirm real backing, standoff, wall flatness, gauge/label sightline, and door sweep at F1–F3. |
| Exam couch | Grounded legs and separate step contact planes. Local raised head and platform are represented by separate collider volumes. Overall outline fits X1 in isolation. | Patient access and door/player/camera sweeps. |
| X4 diagnostics and workstation | Preserved the existing isolated X4 and workstation host trials. Six workstation mappings retain their approved host coordinates. X5 remains a trolley. | X4 depth, each instrument pad, seated knee room, screen sightline, cables and operator access. |
| Curtains | Eight static prefabs. Original rail spans, scheduled hangers, gathered ends and floor clearance retained. E16 offset proposal is approved for room implementation. | Current E16 unsupported south end remains about 0.77 m pending approved hanger implementation. The proposed attachment leaves about 0.22 m outside the support. Verify actual backing, grille/fluorescent clearances, stability and route. |

[Isolated mount previews](Captures/Hospital_V2_726_7/IV_And_Monitor.png) · [E16 proposal](Captures/Hospital_V2_725/E16_OffsetSupport_Diagram.png) · [X4 contact evidence](Captures/Hospital_V2_725/X4_DiagnosticTrial.png)

## Placement gate and integrity

The placement map accounts for **128 approved scheduled requirements** and empty W3 reserve while preserving positions, facing, host and variant selection. Prefab-level preparation is ready for project-lead approval and subsequent Phase 7.3 staging. Physical sign backings, wall standoffs and room-specific geometry must be confirmed before treating any mapped position as installed. Preserve the working game route and validate in this order:

1. Confirm E16 support, remaining rail overhang, fluorescent and grille clearances. Verify F1–F3 brackets and all monitor, extinguisher, IV and oxygen mounts.
2. Confirm X4's approximately 7 mm depth excess, similar casework standoffs, X2's approximately 20 mm nominal depth margin, Nurse Station screen sightlines, seat pullback and all workstation cable routes. Trial S1 chair shifts of 0.10–0.15 m with no changes to approved coordinates until the trial is approved.
3. Check exam couch step access, stretcher and pillow/cylinder stability, medical cart access, crash-cart drawer and equipment retention, and IV sorting at gameplay distances.
4. Check door opening sweeps, player movement, third-person camera clearance, camera transitions, NavMesh where applicable, final collision and representative runtime profiling after furnishing. Keep the alternative curtain state nonblocking and preserve installed signs.

All 11 original external GLB checksums match their archives. Existing provenance is retained, including the Vinish CC BY 4.0 derivative disclosures, Innerscene and kernelCAD CC0 records and the MadDuck publisher-specific rights. Phase 7.2.6 and 7.2.7 added no external content. [Third-party record](THIRD_PARTY_ASSETS.md)

Unity compiled the temporary Editor harness, ran the isolated Play Mode trial and reopened the saved, clean `Hospital_V2` in Edit Mode. The temporary scene and script were relocated outside Assets. The 2K trial imports were removed. Production scenes, geometry, lights, package configuration, gameplay, governing coordinates and settings did not change. The following checks describe the combined review before publication.

After temporary asset cleanup, Unity finished compiling with zero errors. Compilation emitted two CS0618 warnings from unchanged `Ward13HaleTestSetup.cs` at lines 100 and 167 for the deprecated `FindFirstObjectByType` calls. They were absent from the initial Console snapshot and surfaced during recompilation of the existing code. Validated 197 local review links and passed `git diff --check`. The working tree contains 54 modified prefabs, 20 new review captures and seven new or updated documentation/inventory files. The index is empty.
