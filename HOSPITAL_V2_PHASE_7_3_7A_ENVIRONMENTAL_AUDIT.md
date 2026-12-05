# Hospital V2 — Phase 7.3.7A environmental completeness audit

**Status:** Read-only design audit for project-lead review. All coordinates, dimensions and budgets below identified as proposals require approval. C8-R4 reconciliation, R5 human acceptance and R6 publication remain open. Production implementation waits for all three.

## Baseline and method

Ward13 ran Unity 6000.6.2f1 in Edit Mode with `Assets/_Ward13/Scenes/VerticalSlice/Hospital_V2.unity` active and saved. Live MCP checks confirmed 133 connected furnishing roots, 70 loadable production furnishing prefabs, W3 clear and zero active NavMesh triangles. The schedule covers 128 requirements. Git branch `ward13_ai_development` remains at `93eca90975e141e40516ee6ce93324072847a284`. Existing C1–C8 changes are present. Eleven GLB archives and four original 4K PNGs matched their established hashes. All four shared atlas imports remain 2048². The Console baseline was zero errors, two existing Hale CS0618 warnings and two MCP transport warnings. The active developer target is eighth-generation Intel Core i5, UHD 620 and 16 GB RAM. The previously documented 256 GB SSD was not remeasured.

The audit combines live scene hierarchy, world-space renderer bounds and collider rays with published design and gameplay evidence. Renderer AABBs and single-height samples cannot establish continuous physical clearance. Projected lettering uses a reference camera model. Screenshots distinguish current Edit Mode from historical scenes and gameplay. No Play Mode run, navigation bake, new shader, new script or new performance capture was needed for this investigation.

## A1–A3. Built spaces and signage

The [room and entrance register](HOSPITAL_V2_PHASE_7_3_7A_ROOM_ENTRANCE_REGISTER.csv) records 13 enclosed spaces and 13 corresponding entrance approaches. Twelve are served by D02–D13 and the thirteenth is the inner elevator cabin. D01 is a separate exterior story closure. Floor 02 is a restricted landing above the occupied floor, and the elevator service enclosure is infrastructure. Neither is counted as a room. Five open public zones are inventoried separately. There are 13 numbered architectural doorways, of which ten are operable, two are open frames and one is the D01 story closure. The cabin frame is a separate unnumbered opening. Main occupied floor is Y=0 and the upper landing is Y=3.20 m. Numbered frames have 0.20 m gross depth, 3.20 m gross height, and nominal 0.95 m or 1.90 m openings. The room dimensions in the register come from the approved layout, and frame transforms and renderer bounds are live.

Dedicated room identification coverage is **0/13 (0%)**. G7 identifies the Emergency wing from a lateral position, G5 indicates Treatment and Lifts from the gallery, and G9 points toward Staff and Storage. Interior information board A5 and the cabin's floor numeral do not function as room headers. All 13 entries should get named identifiers. Preserve the EXIT story closure, Floor 02 closure, elevator floor indicator and signs that help decision-point navigation.

The [sign register](HOSPITAL_V2_PHASE_7_3_7A_SIGNAGE_REGISTER.csv) records **18 independent displays**: ten G signs, three extinguisher plaques, two other noticeboards, EXIT, Floor 02 and the elevator 01 indicator. Five additional TMP labels reside on controls and are excluded from this count. There are 15 board/atlas displays prioritized for improvement and three architectural displays to review under the approved readability goal. No human measurement establishes how many independently fail a distance threshold. G1–G9 use restrained sage/ivory or Emergency red/ivory, notices use clinical green/ivory, and the three safety plaques use red. Live transforms cover panel size, mounting height and orientation. The font baked into the original artwork has no verified family in the asset metadata. Live architectural TMP uses LiberationSans SDF.

Sign hierarchy is harder to read at corridor decision points than at the counter. G1 and G3 face across the lobby from its east backing, G5 and G6 face south from the north gallery, G8 faces west into the clinical approach, and G9 faces north toward traffic. Check arrow directions by walking their actual routes in the approved B/E stages. Several boards are approached obliquely and share heading area with short secondary text. The G4 multi-line junction directory is the most complex reading task. Existing boards remain useful for destination discovery while new signs identify the exact threshold. No public signs should foreshadow Floor 13 or expose work screens by design. The existing fictional internal workstation graphic includes Ward 13 wording and merits a story-exposure review if visible from the public side.

## A4. Proposed signage system

| Element | Proposed design and acceptance trial |
|---|---|
| Room name | 0.70 × 0.20 m plate, ≤28 mm projection, centre Y2.82 m for standard frames. One high-contrast name. Size cap height 70–90 mm for first 2–4 m trials. Cabin label beside floor numeral on available fascia subject to fit. |
| Directional | 0.72–0.90 × 0.24–0.30 m, centre Y2.20–2.35 m. Restrained arrows, shortest destination phrase and cap height 100–120 mm for priority lines. Preview at 4, 6 and 8 m. |
| Directory | Two to four groups and larger text in a 0.75–0.95 × 0.40–0.55 m panel. Detail readable at 1–2 m. Centre Y2.05–2.25 m after sightline review. |
| Notices and safety | Keep familiar red/white for safety and muted sage for information. Preserve EXIT and Floor 02. Safety text remains subordinate to standardized visual symbol. Retain lower centre heights where already serving mounted content. |
| Type and material | Medium-weight sans, sentence or title case for room names, tabular numerals, clear arrow silhouettes. Prototype LiberationSans SDF or baked reusable glyph atlas. Prefer shared opaque matte sign backing and shared text material, avoid per-sign materials and emission. |
| Mounting | Keep clear of leaf sweeps, trim, fixtures and maintenance access. Proposed 0.115 m offset from frame centre plane needs actual backing verification. Recheck text orientation, actual corridor movement and readability with all three production characters. |

The existing 1024 graphic atlas uses nominal 256×128 tiles. An 18 px heading within a 0.25 m plate represents about 35 mm of lettering. With 60° vertical FOV and a 414 px-high image, projected head-on glyph height is about 6.3 / 3.1 / 2.1 / 1.6 px at 2 / 4 / 6 / 8 m before angular compression. A 120 mm heading produces about 5.4 px at 8 m. This is an estimate and explains why reducing reading distance or using larger priority type is preferable to merely increasing atlas resolution. Test day-to-day visibility under actual lighting and normal camera field of view. Example palette trial: matte deep sage `#25453A`, warm white `#F4F3EA`, charcoal `#202623`, and safety red `#9D2630`.

## A5. Public halls

| Zone | Existing environment and action |
|---|---|
| Main Lobby | Approx. 13.5 × 11.5 m nominal. Main approach and open turnover area are visually sparse. Keep central volume and pier clearance. Put any visual hierarchy on backing walls via improved G1, selective wall graphics and deliberate focal lighting review in 7.3.6D. |
| Reception | Approx. 4 × 6 m. Existing E01 counter, two approved workstations, staff seating and reception fascia. Keep in-use and standby states, preserve staff access and resolve screen exposure with story review. Refine fascia legibility before adding countertop clutter. |
| Waiting | Approx. 3.25 × 8 m. Existing benches, water service and signage. W3 remains completely clear. Present obvious seating and accessibility, no floor placement around the bay. |
| Lobby Overflow | Existing O1/O2 benches and O3 plant, G10 wall board. Candidate EA-L01 is optional and should serve visitor information only if it adds a clear function beyond G10. Leave usable aisle and boards unobstructed. |
| Central Junction | Approx. 7 × 8 m nominal. G4 carries several destinations amid branching routes. Prioritize text hierarchy and recognize junction as an open decision point. Do not add a freestanding board or furniture around the core spine. |

Recommend zero additional floor furniture initially. The two waiting benches and two overflow benches already offer a visual seat supply. No documented occupancy requirement justifies repeating seats or adding queue hardware. The preferred additions use wall surfaces outside W3 and the doorway/sightline volumes. Existing screenshots show sparse walls and inconsistent signage scale. Shadow, exposure and reflections belong to the controlled visual/performance phase.

## A6. Corridors and protected approaches

| Route | Historical clear width or geometry | Recommendation |
|---|---|---|
| Core spine | 6.8 m nominal clear, approx. 20 m run | Keep open, improve G1/G4 at decisions. |
| North gallery | 3.8 m clear, approx. 27 m run | Review G5/G6 first. Consider EA-C01 only if decision-point coverage remains poor. |
| Patient approach | 4.3 m clear, approx. 6.5 m run | Add D03 ID, preserve approach arc. |
| PR1 spur | 3.2 m plan clear, approx. 3.5 m run | Add D02 ID and keep walls/floor clear around turn and equipment. |
| West cross | 3.8 m clear, approx. 17.5 m run | Add D04 and D11 identifiers and maintain Emergency approach. |
| Clinical concourse | 5.8 m clear, approx. 16 m run | Add D05/D09/D10 IDs. No objects in glazing/sightline zone. |
| South clinical cross | 3.8 m clear, approx. 15.5 m run | Keep opposing doors accessible. EA-C02 conditional on G9 route review. |

Treatment, elevator, stair, Emergency, Staff and Storage received individual approach probes in addition to the seven principal corridors. The elevator apron is 4.75 m between D07 and cabin frame axes. No new floor furnishings or handrails proposed on these approaches. Keep E3/E5, shortcut/cabinet issues and Staff seating approvals governed by prior evidence.

The following live collider-ray samples used Y=1.0 m, 8 m reach on each side, ignored triggers and kept architecture, leaves and furnishings in the query. Values over 8 m denote open/no first hit within the query. Widths are local and an open branch can inflate a sample. Use the approved cross-section and forthcoming swept-volume tests for placement acceptance.

```text
Spine (0,0) X: 2.400 Doorway_Mesh | >8 |
North Gallery (4,11) Z: >8 | 1.900 Wall_Mesh |
Patient Approach (-4.75,7) X: 2.222 Door_Mesh | >8 |
PR1 Spur (-8.7,11.4) X: 1.600 Wall_Mesh | >8 |
West Cross (-10,-5) Z: 1.900 Wall_Mesh | 1.900 Wall_Mesh |
Clinical Concourse (8,0) X: >8 | 2.400 Wall_Mesh |
South Cross (13,-9.15) Z: 1.750 Wall_Mesh | 2.050 Wall_Mesh |
Treatment Approach (0.5,11.3) X: >8 | >8 |
Elevator Apron (10.75,15.2) X: 2.650 Wall_Mesh | 2.650 Wall_Mesh |
Stair Approach (16.75,11.3) X: >8 | 3.050 Wall_Mesh |
Emergency Approach (-13.5,-5.5) X: 6.300 Wall_Mesh | >8 |
Staff Approach (11.75,-9.5) X: >8 | >8 |
Storage Approach (17.75,-9.5) X: >8 | 2.050 Wall_Mesh |
Overflow Wall (-10.9,-21.8) Z: 0.500 Wall_Mesh | 4.700 Wall_Mesh |
North Wall (7.5,12.4) Z: >8 | 0.500 Wall_Mesh |
South Wall (13,-10.4) Z: 0.500 Wall_Mesh | 3.300 Wall_Mesh |
```

## A7. Elevator architecture and functional proposal

D07 is the open lobby approach, and the inner frame at (10.750, 0, 17.750) is the cabin entrance. Cabin opening X9.800–11.700 is 1.900 m wide with 2.5216 m vertical clearance. Measured frame Z17.650–17.850 gives 0.200 m depth. Cabin clear envelope is about 4.20 × 4.25 m, with 0.20 m wall assemblies, floor near Y=0 and ceiling underside Y3.20 m. Threshold alignment needs a swept player test across the floor plane. The apron probe measured 5.30 m wall to wall at Z15.20. The assembly includes exterior call hardware with a future interaction location, 01 indicator, lit cabin, interior panel, 01/02/13 labels and a floor indicator. No functional sliding-door controller or live transition binding was found on the inspected assembly. The general SceneLoader exposes a Ward13 scene-load method. A story interaction for Floor 13 requires separate scope and approval.

| Geometry | Live collider bounds or derived travel |
|---|---|
| Left leaf | X8.815–9.775 |
| Right leaf | X11.725–12.685 |
| Shared envelope | Y0.005–2.495 and Z17.8525–17.9175. Each 0.960 × 2.490 × 0.065 m. |
| Fully open | Innermost leaf faces are 25 mm outside the nominal opening on either side. The outer edges have 165 mm to the inner side walls. Side pockets span 1.15 m per side. |
| Proposed closed | Centres X10.270 and 11.230, about 0.975 m travel from each parked centre. At nominal dimensions leaves meet at X10.750, with 10 mm jamb coverage per outer edge. |
| Tight tolerances | Frame back and nominal collider face are 2.5 mm apart in Z. Leaf top is about 26.6 mm below header. Prove trim, visual mesh, floor transition and collider sweep clearance before assuming feasibility. |

Prefer reusing the two parked leaves and metal finish. Use a single deterministic local-axis motion controller with endpoints, progress, obstruction detection and explicit interlock states for closed, opening, open, closing, held and restricted. Preserve the current open default for exploration during initial trials. An approved call interaction can later control doors, with occupancy holding open and reversing on a blocked close. No player crushing or forced displacement. Preserve the existing production player interaction conventions and approval boundary. The existing E interaction uses a 2.1 m door reach for recognized door types, so classify or adapt the elevator through an explicitly reviewed integration instead of assuming that existing hinged behavior applies. Leave floor selection, story transitions and Floor 13 access gated separately. Reuse the existing call/indicator skins where possible and verify active-state visuals without adding real-time lights.

For a prototype, use closed-state colliders that cover the opening and remain active through travel, an explicit prompt such as “Call elevator,” damped opening and closing, and idempotent input handling while the doors move. Optional restrained motor and arrival audio can be reviewed separately. The existing interaction contracts are [IInteractable](Assets/_Ward13/Scripts/Interaction/IInteractable.cs), [PlayerInteraction](Assets/_Ward13/Scripts/Interaction/PlayerInteraction.cs), [DoorInteractable](Assets/_Ward13/Scripts/Interaction/DoorInteractable.cs), [LockedDoorInteractable](Assets/_Ward13/Scripts/Interaction/LockedDoorInteractable.cs) and [SceneLoader](Assets/_Ward13/Scripts/VerticalSlice/SceneLoader.cs). A dedicated IInteractable can participate in ordinary targeting. Any door-specific fallback change should be localized and approved, preserving existing hinged-door semantics.

Acceptance before publication: sweep visual meshes and colliders from both directions across complete travel, compare at the tight header and frame separation, verify full open clearance, then run all three real controllers through apron and threshold. Test E targeting on both sides where intended, repeated calls, obstruction while closing, stopping/reopening, blocked story controls, camera compression/recovery and save/reload with an approved default. No signs, doors or story behavior were implemented in this audit.

## A8–A11. Environmental priorities, reuse and feasibility

| Priority | Counted issue | Evidence and disposition |
|---|---|---|
| P0 | 1 elevator implementation dependency | Physically present leaves remain parked. Functional and story behavior need approval and clearance tests. Current approach remains available. |
| P1 | 2 wayfinding gaps | No dedicated headers at 13 room approaches, and small board typography needs comparison in actual gameplay. Resolve with one coordinated sign family. |
| P2 | 3 environment opportunities | Main hall visual sparseness, uneven corridor cues, and cabin call/indicator feedback. Use existing functional elements and wall-backed candidates. |
| P3 | 2 optional reviews | Contact shadow/visual depth and exposure of internal story-related wording. Review under 7.3.6D or story approval. |

The [asset reuse register](HOSPITAL_V2_PHASE_7_3_7A_ASSET_REUSE_REGISTER.csv) records 17 production prefab types by path, size, triangle count, renderer count, materials, textures, colliders and provenance from the published 70-prefab inventory. Two installed architectural leaves are separate reuse instances. Reuse G-type backing geometry, signs, noticeboards, bench, planter, side table and dispenser designs without duplicating the scene's approved furniture quantities. No downloads are needed. Three new requirement groups remain: a modular room-ID sign family and content set, a shared readable wayfinding graphics/font treatment, and standalone elevator interaction/safety behavior. Generic wall decoration is optional and can reuse existing noticeboard geometry.

The [placement register](HOSPITAL_V2_PHASE_7_3_7A_PLACEMENT_REGISTER.csv) proposes 13 room identifiers plus up to three wall panels or repeaters. The 16 potential new environmental objects exclude existing sign revisions and the proposed alteration to the two existing elevator leaves. Proposed room plates sit above the nominal head opening and below the ceiling. Candidate wall Y positions require backing checks at height and verification from the normal camera. Forego candidates that duplicate directions, remove approach legibility or interfere with fixtures. Validate angular readability, W3, 418-pose historic door sweep tolerances, real walking and running routes, common camera obstructions and workflow before approval.

For the 16-item maximum, a planning budget of two opaque renderers and up to 100 triangles per sign gives up to 32 renderers and 1,600 triangles before batching. This is a target, not observed cost. A single 1024² BC7 atlas with mipmaps is roughly 1.33 MiB compressed payload. A shared 512² R8 font texture with mipmaps is roughly 0.33 MiB if that route is supported. An equivalent uncompressed 1024² RGBA texture is roughly 5.33 MiB. Profile actual formats, shader variants, SetPasses, resident memory and incremental frame time on UHD 620/16 GB. Keep existing atlas import caps and avoid additional real-time lights, large dynamic canvases, transparent panels and individual shadows unless measured need justifies them. Two moving door renderers should be measured separately, including collider motion and effective occlusion. No runtime savings, throughput or final acceptance were measured in this audit.

## A12. Review package and limitations

- [Visual gallery](HOSPITAL_V2_PHASE_7_3_7A_VISUAL_REVIEW.html) and [verified review archive](Captures/Hospital_V2_737A_Review_Images.zip)
- [Design decisions and implementation roadmap](HOSPITAL_V2_PHASE_7_3_7A_DECISIONS_AND_ROADMAP.md)
- [Approved architectural layout](HOSPITAL_V2_LAYOUT.md), [furnishing plan](HOSPITAL_V2_FURNISHING_PLAN.md), [placement mapping](HOSPITAL_V2_PHASE_7_3_PLACEMENT_MAPPING.md), [prefab inventory](HOSPITAL_V2_PHASE_7_2_6_7_PREFAB_INVENTORY.tsv), [outstanding issues](HOSPITAL_V2_PHASE_7_3_6_OUTSTANDING_ISSUES.md)

The gallery links 61 decoded PNGs, including 39 current Unity views and 22 historical references. The ZIP contains those 61 files plus the evidence index. Every archived entry was checked against the corresponding file hash. Live Scene View captures show available editor framing. Historical Unity images provide room and representative gameplay context. A full player-distance pass for every sign, manual sign legibility, full swept volume and elevator interaction tests remain outstanding for later authorizations. Candidate coordinates express reviewable design intent.

## Final integrity

Unity reported a clean active scene in Edit Mode, no compilation or asset update, zero active NavMesh triangles and zero Console errors. The final read identified two existing Hale CS0618 warnings and four MCP WebSocket warnings. There were two additional transport warnings relative to preflight. All 133 roots remained connected, all 70 furnishing prefabs loaded with no missing meshes, materials or scripts found, the scene had zero missing scripts, and the W3 overlap probe remained clear. The diagnostic-name search only found the three approved 7.2.5 mesh detail children on X4 accessories. No audit harness or scene object was added. C5, P25, X4, N4 and the three X4 accessories were checked live again.

The saved scene still has Git blob `922b7dd36269aed3cc48ddd0c55971eee6407f6e`. Its only production diff from HEAD comprises the six pre-existing C8 Z overrides. The pre-C8 rollback backup matches blob `fd4847330dbb183e0f07df68aa9716d0ca204afc`. The final source check matched 11 GLBs and four original PNGs. The four atlas import caps remain unchanged. Existing C1–C8 reports and captures remain in place. The index is empty and `git diff --check` passed. New work consists solely of the untracked audit report, registers, design decisions and visual evidence. Nothing was staged or published.
