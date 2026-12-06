# Phase 7.3.7B — Posters and workstation graphics

## Original health-awareness posters

| Design | A2 trial mount | Editable source | Unity raster | Context |
|---|---|---|---|---|
| P1 · Clean hands, safer care | A2-H01 · (-10.9, 1.75, -22.282) | [SVG](Assets/_Ward13/Prototypes/Phase_7_3_7B/Source/P1.svg) | [PNG](Assets/_Ward13/Prototypes/Phase_7_3_7B/Textures/P1.png) | [Trial render](Captures/Hospital_V2_737B/Poster_P1_Context.png) |
| P2 · Cover your cough | A2-H02 · (7.5, 1.75, 12.882) | [SVG](Assets/_Ward13/Prototypes/Phase_7_3_7B/Source/P2.svg) | [PNG](Assets/_Ward13/Prototypes/Phase_7_3_7B/Textures/P2.png) | [Trial render](Captures/Hospital_V2_737B/Poster_P2_Context.png) |
| P3 · Your safety matters | A2-H03 · (13, 1.75, -10.882) | [SVG](Assets/_Ward13/Prototypes/Phase_7_3_7B/Source/P3.svg) | [PNG](Assets/_Ward13/Prototypes/Phase_7_3_7B/Textures/P3.png) | [Trial render](Captures/Hospital_V2_737B/Poster_P3_Context.png) |

All three use 0.55 × 0.39 m mounts, the existing A2 anchor positions and outward directions, a shared 28 mm plate form and a printed-face quad. P1 covers hand hygiene, P2 respiratory etiquette and P3 asking for assistance. P2/P3 apply B's approved content briefs at the previously approved H02/H03 trial locations. Original vector and raster artwork share layout and copy. Raster icon outlines were redrawn in the same design rather than passed through Unity's SVG importer. No organization logos, statistics or real records are used. The raster exports are 1100 × 780 PNG, imported with 1024 max, sRGB, clamp, trilinear filtering and mipmaps. The measured final format is in the [technical comparison](HOSPITAL_V2_PHASE_7_3_7B_TECHNIQUE_COMPARISON.md#asset-cost-and-deferred-optimization). Backings are native meshes inspired by the existing noticeboard format. Existing production board prefabs were left intact.

## Neutral workstations

Five active instances were identified in A2, all using the Ward 13 display tile. Each trial variant uses fictional counts or statuses and no personal records. Reuse the existing monitor geometry. On the five copied screen faces, scoped meshes normalize the source atlas UV region to a single 832 × 432 neutral image. Separate prototype materials replace only those copied screen renderers. Tone uses dark sage/charcoal, neutral labels and no emission or additional lights. Compare workstation visibility at ordinary camera distance and clear story boundaries during later human review. N1.PC2 retains its off state.

[Five-instance workstation register](HOSPITAL_V2_PHASE_7_3_7B_WORKSTATION_REGISTER.csv) · [Before and after renders](HOSPITAL_V2_PHASE_7_3_7B_VISUAL_REVIEW.html#screens)

The original `T_HV2_CustomGraphics.png` remains byte-identical (SHA-256 `DFA55D818E0E350F699C8839F2615BF0F9378B559915D48BB7449B8D6D564353`). The atlas and material remain available for separately authorized story use. The artwork JSON records title, role, body text and the accepted anchors. Production workstation prefabs and story-trigger references were preserved.
