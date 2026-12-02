# Hospital V2 — Phase 7.2.4D.3.1 production preparation audit

**Approved by the project lead · 2 December 2026.** The audit, flexible quality-driven triangle targets, estimated texture budgets, reusable prefab architecture, shared clinical materials, original fictional art, mandatory round trip and conditional C02 trial are approved. D.3.2A alone is authorized next.

Triangle targets do not justify visible quality loss. Texture estimates do not establish GPU residency. Global destructive decimation is outside scope. Verify a faithful mesh round trip before editing geometry. C02 remains conditional and its custom fallback needs separate lead approval. D10-C02 is the stethoscope and D10-C03 the pulse oximeter. Keep archive filenames and hashes unchanged and give future derivatives descriptive names based on payload identity. The 214 mm extinguisher proxy is provisional. The actual mounted assembly must meet the 220 mm limit. Preserve the 4K atlas until Phase 7.2.6 review. The original D2–D8 and Patient Room 2 historical quantity records remain unavailable.

## Checkpoint and scope

- Local HEAD, local upstream and actual remote matched `6cfb6ff79cd36fb6464c02953283af048e81cba3` on `ward13_ai_development`. The starting working tree was clean.
- Live Unity MCP reported Hospital_V2 loaded, saved and in Edit Mode. The eight scene roots match the approved checkpoint. Read-only hierarchy inspection found zero linked furnishing-library prefab instances or proposed `PF_HV2_` roots. The scene file remains identical to HEAD.
- The approved library contains 16 prefabs, eight materials and 19 textures. The source archive records and all eleven original GLB SHA-256 hashes match.
- Console baseline was six messages, three MCP WebSocket messages and three UnityConnect token-exchange messages. No project compiler error was reported and no fresh compilation was run.

Reviewed [progress](DEVELOPMENT_PROGRESS.md), [furnishing plan](HOSPITAL_V2_FURNISHING_PLAN.md), [approved SVG](HOSPITAL_V2_FURNISHING_LAYOUT.svg), [D5](HOSPITAL_V2_D5_RECOVERED_REQUIREMENTS.md), [asset recovery](HOSPITAL_V2_PHASE_7_2_1_ASSET_RECOVERY.md), [material review](HOSPITAL_V2_PHASE_7_2_2_MATERIAL_REVIEW.md), [prefab preparation](HOSPITAL_V2_PHASE_7_2_3_PREFAB_PREPARATION.md), [requirements](HOSPITAL_V2_PHASE_7_2_4A_MISSING_ASSET_INVENTORY.md), [selection](HOSPITAL_V2_PHASE_7_2_4C_SELECTION_REGISTER.md), [acquisition sequence](HOSPITAL_V2_PHASE_7_2_4C_ACQUISITION_MANIFEST.md), [Batch 1 license and source register](HOSPITAL_V2_PHASE_7_2_4D1_ACQUISITION_REGISTER.md), [Batch 1 measurements](HOSPITAL_V2_PHASE_7_2_4D1_TECHNICAL_TRIALS.md), [Batch 1 approval](HOSPITAL_V2_PHASE_7_2_4D1_COMPATIBILITY_REVIEW.md#project-lead-approval), [Batch 1 gallery](HOSPITAL_V2_PHASE_7_2_4D1_VISUAL_REVIEW.html), [Batch 2 acquisition](HOSPITAL_V2_PHASE_7_2_4D2_ACQUISITION_REGISTER.md), [Batch 2 measurements](HOSPITAL_V2_PHASE_7_2_4D2_TECHNICAL_TRIALS.md), [Batch 2 approval](HOSPITAL_V2_PHASE_7_2_4D2_COMPATIBILITY_REVIEW.md#project-lead-approval), [Batch 2 gallery](HOSPITAL_V2_PHASE_7_2_4D2_VISUAL_REVIEW.html) and [third-party policy](THIRD_PARTY_ASSETS.md). Earlier complete D2–D8 plans and the historical Patient Room 2 quantity sheet are unavailable. The approved recovered records and current plans govern.

## Source provenance and eligibility

Original path = `D:/Ward13_ExternalAssets/Phase_7_2_4D{batch}/Source_Archive/<candidate ID>/original/<filename>`. Batch 1 SHA manifest is inside Source_Archive, Batch 2 manifest at its batch root. Each row was matched to its exact local original and manifest. Data came directly from GLB v2 JSON plus checkpoint measurements derived from transformed positions. No originals were modified.

| Candidate / publisher and official listing | Batch / original | License | Placement and latest eligibility |
| --- | --- | --- | --- |
| D03-C01 · [Examination Couch](https://vinish.dev/free-3d-models/medical-equipment) · vinish.dev | 1 · `examination-couch.glb` ✓ | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) | X1 ×1 via custom replacement. Reference only. Original exceeds width by 20 mm. Raised head and fitted-step evidence guide the custom solution. |
| D04-C01 · [Instrument Trolley](https://kernelcad.com/catalog/medical/instrument-trolley/) · kernelCAD | 1 · `instrument-trolley.glb` ✓ | [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) | T3/T4/X5/E4/E9 audit only. Rejected. Two contacts on one line, caster realism and centered monitor interference. |
| D04-C02 · [Medical Cart](https://kernelcad.com/catalog/medical/medical-cart/) · kernelCAD | 1 · `medical-cart.glb` ✓ | [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) | T3, T4, X5, E4, E9 ×5. Conditional adaptation. Four contacts, usable tray, lacks proper casters and grip. Retain custom fallback. |
| D06-C01 · [Patient Monitor](https://www.innerscene.com/tools/library/3d-parts/patient-monitor-8ce1cd07) · Innerscene | 1 · `patient-monitor.glb` ✓ | [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) | A1, A6/E4, A7/E9, T3, T4 ×5. Partial reuse. 2,196-triangle head after excluding loose cables/sensors. Mounts, retention and fictional screen pending. |
| D10-C01 · [Blood pressure monitor with cuff](https://kernelcad.com/catalog/medical/blood-pressure-monitor/) · kernelCAD | 1 · `blood-pressure-monitor.glb` ✓ | [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) | X4 ×1. Refine or recreate independently. Cuff hovers 9 mm in the trial. Keep cuff and tube. |
| D10-C02 · [Stethoscope](https://kernelcad.com/catalog/medical/stethoscope/) · kernelCAD | 1 · `pulse-oximeter.glb` ✓ | [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) | X4 ×1. Refine or recreate independently. Preserve Y tubing, ear tubes, earpieces and chestpiece. |
| D10-C03 · [Pulse oximeter](https://kernelcad.com/catalog/medical/pulse-oximeter/) · kernelCAD | 1 · `stethoscope.glb` ✓ | [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) | X4 ×1. Refine or recreate independently. Preserve clamshell, finger opening and display. |
| D02-C02 · [Hospital Stretcher](https://vinish.dev/free-3d-models/hospital-room) · vinish.dev | 2 · `stretcher.glb` ✓ | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) | E1, E2 ×2, head south. Reuse with refinements. Preserve complete clinical silhouette and drip pole. Pillow, wheels, and retention verification pending. |
| D05-C01 · [Crash Cart](https://vinish.dev/free-3d-models/hospital-room) · vinish.dev | 2 · `crash-cart.glb` ✓ | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) | E3 ×1, north. Reuse with refinements. Full plan fits centered. Trial 26 mm local visual-root correction; drawer access and device retention pending. |
| D07-C01 · [Oxygen cylinder, small E size, on a cart](https://www.innerscene.com/tools/library/3d-parts/oxygen-cylinder-small-e-size-on-a-cart-c24c078e) · Innerscene | 2 · `oxygen-cylinder-small-e-size-on-a-cart.glb` ✓ | [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) | E12, E13 ×2. Reuse with refinements. Preserve complete restrained carrier. Parked stability pending. |
| D09-C01 · [Powder Fire Extinguisher](https://vinish.dev/free-3d-models/safety-gear) · vinish.dev | 2 · `powder-fire-extinguisher.glb` ✓ | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) | F1/F2/F3 ×3, north/south/north at Y=1.15 m. Reuse with refinements. Source lacks bracket. 214 mm proxy projection including 15 mm standoff against 220 mm maximum. |

D10-C02 contains the stethoscope despite the original filename `pulse-oximeter.glb`. D10-C03 contains the pulse oximeter despite `stethoscope.glb`. Attribution and archive IDs follow payload identity. D01-C02 authentication remains historical evidence. The approved six custom workstations at R1 ×2, N1 ×2, C1 ×1 and X2 ×1 transfer to Phase 7.2.5, superseding any pending-download row in older documents. D01-C01 remains reserve. Preserve the LCD, stand/base, keyboard, wired mouse, static cable and fictional powered-on/off display requirements, shared 1024² atlas proposal and 1,500–3,000 triangle goal. Worktop fit is still pending.

### Verified SHA-256 records

- D03-C01 · `ec3c3183747a4cde9ddf86b285e1da13b46a3f3e90587f6651dc9fe8329b73e6`
- D04-C01 · `181f9a72a6b8581b7142994f34d1a009201e1355335acc966eb950177b2d599b`
- D04-C02 · `6fe51f73e4b1e031019718f45505e4525f0984f967b639339450ec3156b4a6d3`
- D06-C01 · `81d03d616870f9f477394e0fec0b0c806be700636b3c53bfa7673e197c0e5b07`
- D10-C01 · `93e416aabe76e45415021a5ecdc272d45893a5197fa593b07d741eb359e3ed5d`
- D10-C02 · `67814cb833e13d2608c260971d542c60da5215c963e3e78d8754f89e6cf46f2a`
- D10-C03 · `fa0a1d2604e38f9aef40544e3e77f603d929544fe60caabb718455292fab354b`
- D02-C02 · `7c5de358fcac50834232d4d6322b474c69e368ee3f7e9314e12c08a889d41b47`
- D05-C01 · `2ce5010eb7450839c24f394f135d6b39d684fe753a8b59ad3d9df6a73c232064`
- D07-C01 · `847d5eadc2cc1b2e58dd1d14199921e86cfecddccca19f282943dd15a6d89638`
- D09-C01 · `6b79417e937709db23c3cf9ca4f3cfa3048e0c9cb93f072442db5434f2b0a8be`

## Full technical baseline

Dimensions are complete W/H/D in source metres from the accepted Batch 1/2 geometry trials. Source GLBs are right-handed Y-up. Primitive counts describe source submesh candidates rather than measured URP draw calls. Vertices include primitive splits. All listed primitives have normals. Material assignments, maps, alpha and emission are in the [material plan](HOSPITAL_V2_PHASE_7_2_4D3_1_MATERIAL_PLAN.md).

| Candidate | W × H × D m | Triangles / vertices | Meshes / primitives / materials | UV0 streams | Embedded images |
| --- | --- | ---: | ---: | ---: | --- |
| D03-C01 | 0.800000 × 1.139722 × 1.869968 | 5,346 / 4,842 | 2 / 9 / 6 | 7/9 | 6 × 256×256 |
| D04-C01 | 0.400000 × 0.720000 × 0.280000 | 4,064 / 4,128 | 8 / 8 / 8 | 0/8 | None |
| D04-C02 | 0.420000 × 0.730000 × 0.300000 | 8,080 / 8,160 | 12 / 12 / 12 | 0/12 | None |
| D06-C01 | 0.453259 × 0.325151 × 0.298517 | 5,020 / 3,739 | 11 / 19 / 12 | 19/19 | 14 × 2048×2048 |
| D10-C01 | 0.191094 × 0.096000 × 0.217000 | 5,068 / 5,136 | 9 / 9 / 9 | 0/9 | None |
| D10-C02 | 0.156000 × 0.034000 × 0.212000 | 4,068 / 4,108 | 5 / 5 / 5 | 0/5 | None |
| D10-C03 | 0.092157 × 0.069907 × 0.050000 | 2,068 / 2,136 | 7 / 7 / 7 | 0/7 | None |
| D02-C02 | 0.749416 × 1.609746 × 2.086498 | 23,504 / 20,145 | 4 / 26 / 17 | 5/26 | 6 × 256×256, 1 × 1024×1024 |
| D05-C01 | 0.867915 × 1.629918 × 0.549660 | 30,007 / 25,960 | 7 / 50 / 21 | 8/50 | 2 × 1024×1024 |
| D07-C01 | 0.198000 × 0.909000 × 0.216000 | 3,092 / 3,034 | 14 / 14 / 9 | 14/14 | 9 × 2048×2048 |
| D09-C01 | 0.169000 × 0.577000 × 0.199000 | 1,588 / 1,536 | 1 / 6 / 6 | 1/6 | 1 × 256×256 |

| Candidate | Mesh hierarchy and source reference |
| --- | --- |
| D03-C01 | Exam_Couch, Back_Rest. Couch origin at floor; separately pivoted Back_Rest at (0,.63,.35); head source +Z. |
| D04-C01 | lower-shelf, top-tray, tray-lip, upright--160, wheel--160, upright-160, wheel-160, handle. Unnamed zero root. Centerline supports and side grip; no approved forward assignment. |
| D04-C02 | shelf-0, lip-0, shelf-1, lip-1, post--185--125, wheel--185--125, post--185-125, wheel--185-125, post-185--125, wheel-185--125, post-185-125, wheel-185-125. Unnamed zero root. Tray lips source +Z; explicit push side to be chosen with handle trial. |
| D06-C01 | Alarm light, Carry handle, Display, Feet, Front bezel, Hard keys, Monitor housing, Parameter ports, Patient cables, Rotary knob, Sensors. Assembly at Y=0 including loose nodes. Child origin offset .004151 m. Screen source +Z; stripped feet start at .004151 m. |
| D10-C01 | monitor, foot-left, foot-right, screen, button--34, button-0, button-34, cuff, tube. Zero root, controls toward source +Z. Feet at Y=0, cuff underside Y=.009 m. |
| D10-C02 | tubing, earpiece-left, earpiece-right, chestpiece, diaphragm. Zero root, tabletop Y=0. Lay flat with chestpiece and earpieces presented. |
| D10-C03 | lower-jaw, upper-jaw, hinge, display, button, finger-pad-lower, finger-pad-upper. Zero root at lower jaw contact, Y=0. Establish display-readable tabletop orientation. |
| D02-C02 | Frame, Back_Section, Rail_L, Rail_R. Frame pivot zero, floor min Y=.000427 m. Head source −Z. Separate back and rail pivots. |
| D05-C01 | Cart, Drawer_1, Drawer_2, Drawer_3, Drawer_4, Drawer_5, Defibrillator. Cart pivot zero, floor min Y=.000247 m. Drawer face source +Z. Assemblies retain local drawer/defibrillator origins. |
| D07-C01 | Barbed outlet, Cart frame, Cylinder body, Cylinder shoulder (white), Flow selector knob, Gauge case, Gauge face (plain), Gauge glass, Gauge needle, Post valve, Regulator body, Valve handwheel, Wheel, Wheel.001. Root at floor, gauge/front source +Z, wheels and cylinder base reach Y=0. |
| D09-C01 | Powder_Fire_Extinguisher. Base pivot Y=0, gauge source +Z. Future root on wall plane at approved mount reference. |

## Risks and review gates

- Verify C02’s casters and grip, support and usable tray before committing to adaptation. Revert to the approved custom path only with lead review. C01 and the reference couch stay outside production imports.
- Confirm component-wise reduction on the stretcher and crash cart before broad cleanup. Preserve distinct movable components, recognizable silhouette and patient/equipment support.
- Resolve the 220 mm extinguisher projection via an actual bracket prototype, and validate stable oxygen-carrier support.
- The source images and the current neutral diagnostic galleries answer different questions. Source-material fidelity, actual runtime performance and occupied-room clearance continue to require verification. Texture and triangle estimates are planning budgets.

[Geometry plan](HOSPITAL_V2_PHASE_7_2_4D3_1_GEOMETRY_PLAN.md) · [Material and licensing plan](HOSPITAL_V2_PHASE_7_2_4D3_1_MATERIAL_PLAN.md) · [Prefab and implementation plan](HOSPITAL_V2_PHASE_7_2_4D3_1_PREFAB_AND_IMPLEMENTATION_PLAN.md)
