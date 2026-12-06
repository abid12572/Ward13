# Hospital V2 — Phase 7.3.7B controlled signage and graphics prototyping

**Status: prototype review package complete.** Installation, wider manual traversal and acceptance of exact artwork, technique and mounts remain separate gates. Phase 7.3.7C and later work did not start.

## Preflight and authority

Repository `.`, branch `ward13_ai_development`. Local HEAD and directly queried GitHub HEAD both returned `cbfbe283443e4a467c5b31ab64c760135c466267`. Worktree and index were clean. Published 7.3.6A, 7.3.6B and C8 checkpoints remain in history. Read-only Unity MCP confirmed Ward13 Unity 6000.6.2f1 in Edit Mode, active saved Hospital_V2 and idle compilation and importing. The initial Console read returned no errors or warnings.

The production scene baseline is Git blob `922b7dd36269aed3cc48ddd0c55971eee6407f6e`. The original workstation atlas SHA-256 is `DFA55D818E0E350F699C8839F2615BF0F9378B559915D48BB7449B8D6D564353`. All 11 external GLBs and four original 4K PNG hashes matched their existing provenance records. Four shared atlas import caps were 2048.

The approved inputs include the [A1 audit](HOSPITAL_V2_PHASE_7_3_7A_ENVIRONMENTAL_AUDIT.md), [room inventory](HOSPITAL_V2_PHASE_7_3_7A_ROOM_ENTRANCE_REGISTER.csv), [sign inventory](HOSPITAL_V2_PHASE_7_3_7A_SIGNAGE_REGISTER.csv), [A2 audit](HOSPITAL_V2_PHASE_7_3_7A2_SUPPLEMENTARY_AUDIT.md), [sign titles](HOSPITAL_V2_PHASE_7_3_7A2_SIGNAGE_SPECIFICATION.csv), [trial anchors](HOSPITAL_V2_PHASE_7_3_7A2_CANDIDATE_PLACEMENT_REGISTER.csv), [alternatives](HOSPITAL_V2_PHASE_7_3_7A2_DESIGN_ALTERNATIVES.md), [reuse inventory](HOSPITAL_V2_PHASE_7_3_7A2_EXPANDED_ASSET_REGISTER.csv), [story exposure](HOSPITAL_V2_PHASE_7_3_7A2_STORY_EXPOSURE_REVIEW.md), [elevator boundary](HOSPITAL_V2_PHASE_7_3_7A2_ELEVATOR_DESIGN_REFINEMENT.md) and [A2 approval](HOSPITAL_V2_PHASE_7_3_7A2_PROJECT_LEAD_APPROVAL.md). The [C8 implementation and recovery](HOSPITAL_V2_PHASE_7_3_6C8_IMPLEMENTATION.md), [R5 acceptance](HOSPITAL_V2_PHASE_7_3_6C8_HUMAN_ACCEPTANCE.md), [R6 review](HOSPITAL_V2_PHASE_7_3_6C8_R6_PUBLICATION_REVIEW.md) and published commit establish the preserved baseline. Audit status lines predate the later published approvals and are retained as historical records.

## Isolation and delivery

Unity copied the published hospital scene into the [isolated trial scene](Assets/_Ward13/Prototypes/Phase_7_3_7B/Scenes/Hospital_V2_Signage_Trial.unity). Only that copy disables the 15 replaced sign display objects, places new signs and posters, and applies the five screen variants. Shared production assets remain read-only. Trial assets are outside the production furnishing directory and the trial scene is outside the Build Profiles scenes list. Production scene bytes and the published Git checkpoint provide recovery; no reversible trial was run inside production Hospital_V2. The separately preserved pre-C8 rollback backup remains outside the package.

| Phase | Implemented result and evidence | Remaining review |
|---|---|---|
| B1 | Shared plate family, two room widths, day-to-day sage/white and selective safety red. [Sign specification](HOSPITAL_V2_PHASE_7_3_7B_SIGNAGE_DESIGN_SPECIFICATION.md) | Approve materials, typography, final safe dimensions and mounting treatment. |
| B2 | Five matched SDF and baked sets in the copied hospital at 2/4/6/8 m front and 4 m at 32°. One additional matched production-camera G1 pair. [Comparison and performance](HOSPITAL_V2_PHASE_7_3_7B_TECHNIQUE_COMPARISON.md) | Human readability, compressed atlasing and standalone performance. |
| B3 | Reviewed 18/18. Built 15 replacements and retained EXIT, Floor 02 and cabin 01 with evidence. G4 preserves its four-direction map. [Existing sign register](HOSPITAL_V2_PHASE_7_3_7B_EXISTING_SIGN_REGISTER.csv) | Approve each treatment, especially directory distance and the small pre-existing notice/safety envelopes. |
| B4 | 13/13 exact titles and candidate anchors. Three representative views per entrance. [Entrance register](HOSPITAL_V2_PHASE_7_3_7B_ENTRANCE_REGISTER.csv) | Human readability at 2–4 m and final mounted verification near the fascia and existing fixtures. |
| B5 | Three original editable artwork designs and raster variants at H01–H03. [Artwork specifications and previews](HOSPITAL_V2_PHASE_7_3_7B_ARTWORK_SPECIFICATION.md) | Approve copy, artwork and mounting envelopes. |
| B6 | Five neutral variants on the intended copied screen instances. [Workstation register](HOSPITAL_V2_PHASE_7_3_7B_WORKSTATION_REGISTER.csv) | Human visibility and emission review, and a shared texture approach. |
| B7 | Short production-input samples for all entrance approaches with Abid and additional Treatment samples for Areeba and Haider. Static door-envelope pass and controlled G1 Editor counters. [Integrated results](#integrated-results) | Full human camera walkthrough, sustained routes, dynamic interaction prompt checks and final standalone evaluation. |

There are 72 non-metadata files in the isolated prototype package: 33 prefabs, 16 materials, five UV mesh assets, 13 PNG textures, three SVG source files, one layout JSON and one scene. The scene contains 31 additional prototype group roots and all five screen swaps. Five baked comparison prefab assets remain available independently. The [gallery](HOSPITAL_V2_PHASE_7_3_7B_VISUAL_REVIEW.html) links 139 decoded captures (44,885,767 bytes) with an [evidence index](HOSPITAL_V2_PHASE_7_3_7B_EVIDENCE_INDEX.csv) and hashes. No new ZIP duplicates the screenshots.

## Integrated results

All 13 proposed entrance mounts returned four backing-corner hits and zero plate-volume collider hits in the copied hospital. The standard signs start at Y2.7200 with about 280 mm to the nominal Y3.20 ceiling. The cabin sign begins at Y2.7300 and its backing hits span trim and wall. It remains a distinct candidate beside the retained `01` fascia display. A conservative two-direction hinge AABB sweep across 14 moving pivots and 518 sampled envelopes found zero intersections with prototype group bounds. This is a geometric screen, rather than a live multi-angle door interaction or hardware attachment test. The sign/poster group has zero colliders, and the production W3 reserve was untouched.

The runtime test used the real PlayerSpawner, character prefabs, movement Input System and ThirdPersonCamera in the copied scene. The tool assigned the selection in the trial session and started fresh players near each tested approach. It did not run through the Character Selection menu or a continuous hospital walk. The first attempt stalled at two player frames as the editor went unfocused, so movement and camera poses did not update. Its invalid captures remain local under Library and are excluded from the gallery. The rerun temporarily enabled background ticking in Play Mode, then restored the original setting and released the simulated input devices. Each valid sample used a short W input and settled before capture.

All 16 short samples (13 Abid entrance approaches, Abid G1, Areeba Treatment and Haider Treatment) moved and ended grounded. All sampled sign centres were in the camera frame with a clear collider ray when ignoring the Player layer. Actual camera distance was about 3.1–5.8 m and some rooms therefore exceeded the 2–4 m target in these snapshots. The ray excludes the character and cannot establish absence of character occlusion. Endpoint views include cases where the placeholder occupies a large part of the frame. No sustained manual movement, actual swing/prompt interaction, dynamic readability or all-character/full-entrance matrix was completed. These are later review checks, not deficiencies established by the short run.

```text
A2-ID-D02_Abid moved=2.043 grounded=True frameDelta=68 cameraDist=3.106 viewport=(0.449, 0.720, 2.985) rayBlock=none camera=(-8.360, 1.725, 9.999)
A2-ID-D03_Abid moved=2.029 grounded=True frameDelta=68 cameraDist=5.807 viewport=(0.447, 0.601, 5.713) rayBlock=none camera=(-1.296, 1.462, 7.799)
A2-ID-D04_Abid moved=2.038 grounded=True frameDelta=69 cameraDist=3.585 viewport=(0.466, 0.668, 3.505) rayBlock=none camera=(-14.938, 1.726, -6.514)
A2-ID-D05_Abid moved=2.074 grounded=True frameDelta=66 cameraDist=5.769 viewport=(0.446, 0.603, 5.674) rayBlock=none camera=(3.165, 1.462, 1.999)
A2-ID-D06_Abid moved=2.046 grounded=True frameDelta=70 cameraDist=5.785 viewport=(0.446, 0.602, 5.690) rayBlock=none camera=(1.301, 1.462, 7.319)
A2-ID-D07_Abid moved=2.026 grounded=True frameDelta=86 cameraDist=3.582 viewport=(0.470, 0.673, 3.502) rayBlock=none camera=(11.080, 1.730, 9.489)
A2-ID-D08_Abid moved=2.045 grounded=True frameDelta=87 cameraDist=3.585 viewport=(0.403, 0.679, 3.408) rayBlock=none camera=(17.066, 1.725, 9.486)
A2-ID-D09_Abid moved=2.018 grounded=True frameDelta=78 cameraDist=5.811 viewport=(0.447, 0.601, 5.717) rayBlock=none camera=(4.792, 1.462, 4.199)
A2-ID-D10_Abid moved=2.060 grounded=True frameDelta=82 cameraDist=5.770 viewport=(0.446, 0.603, 5.675) rayBlock=none camera=(4.834, 1.462, -3.800)
A2-ID-D11_Abid moved=2.023 grounded=True frameDelta=75 cameraDist=3.585 viewport=(0.466, 0.669, 3.506) rayBlock=none camera=(-13.812, 1.725, -3.485)
A2-ID-D12_Abid moved=2.025 grounded=True frameDelta=62 cameraDist=3.587 viewport=(0.390, 0.681, 3.378) rayBlock=none camera=(11.445, 1.726, -7.483)
A2-ID-D13_Abid moved=2.052 grounded=True frameDelta=42 cameraDist=3.578 viewport=(0.419, 0.678, 3.432) rayBlock=none camera=(17.423, 1.725, -7.494)
A2-ID-E01_Abid moved=2.054 grounded=True frameDelta=69 cameraDist=4.328 viewport=(0.454, 0.639, 4.244) rayBlock=none camera=(12.408, 1.638, 13.506)
G1_Abid moved=1.925 grounded=True frameDelta=76 cameraDist=5.813 viewport=(0.449, 0.506, 5.761) rayBlock=none camera=(2.185, 1.462, -14.870)
A2-ID-D06_Areeba moved=2.028 grounded=True frameDelta=75 cameraDist=5.795 viewport=(0.447, 0.602, 5.701) rayBlock=none camera=(1.299, 1.462, 7.308)
A2-ID-D06_Haider moved=2.046 grounded=True frameDelta=78 cameraDist=5.797 viewport=(0.447, 0.602, 5.703) rayBlock=none camera=(1.300, 1.462, 7.306)
```

## Final production integrity and cleanup

Returned to `Assets/_Ward13/Scenes/VerticalSlice/Hospital_V2.unity` in Edit Mode, saved, compilation and asset importing idle. Production had no missing scripts, no broken furnishing references, 133 connected roots, 70 loadable furnishing prefab sources, W3 clear, zero NavMesh triangles and no assigned permanent NavMesh. The exact unchanged production scene blob and published mapping preserve all 128 scheduled requirements and 127 unaffected poses. Four cabinet positions and three X4 accessory transforms, yaw, unit scale and prefab connections matched the accepted state. Their support measurements are historical C8 results. All original GLB and PNG hashes, four 2048 atlas caps and the story atlas SHA-256 matched. No production scene, scripts, prefabs, textures, materials, Build Profiles or project settings were modified.

Unity Console reported zero errors. The `No character was selected.` warning came from entering the isolated trial directly before its diagnostic selection started. The fresh recovery query also returned two MCP WebSocket closure warnings, with successful live queries after reconnection. Temporary cameras, stand-ins, test input devices and callbacks were released. No harness script was imported. The first-run diagnostics and local telemetry in Library are excluded from review files. The Console was not cleared by this audit.

Recovery found the trial scene, prototype package, review documents and canonical captures already saved. The final checks verified the 139 image hashes, local links, Unity asset metadata, exact production scene hash, source hashes and live Editor state. No valid assets or successful trials were recreated.

Git remains on the published HEAD, index empty, with isolated prototype assets, evidence, review documentation and the development progress update only. `git diff --check` passed. Nothing was staged, committed or pushed.

[Signage specification](HOSPITAL_V2_PHASE_7_3_7B_SIGNAGE_DESIGN_SPECIFICATION.md) · [Existing sign register](HOSPITAL_V2_PHASE_7_3_7B_EXISTING_SIGN_REGISTER.csv) · [Entrance register](HOSPITAL_V2_PHASE_7_3_7B_ENTRANCE_REGISTER.csv) · [Artwork specification](HOSPITAL_V2_PHASE_7_3_7B_ARTWORK_SPECIFICATION.md) · [Workstation register](HOSPITAL_V2_PHASE_7_3_7B_WORKSTATION_REGISTER.csv) · [Review checklist and decisions](HOSPITAL_V2_PHASE_7_3_7B_REVIEW_CHECKLIST.md)

Publication privacy note: the repository root was normalized to a portable path. The byte-identical historical original is preserved locally.
