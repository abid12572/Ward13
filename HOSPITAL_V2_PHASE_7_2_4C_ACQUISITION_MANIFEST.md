# Hospital V2 — Phase 7.2.4C approved zero-cost acquisition manifest

The project lead approved the sequence and candidate selection. **Phase 7.2.4D.1 awaits a separate implementation prompt.** The manifest covers twelve source models across the approved selection for ten families and 30 placements. Every model remains unacquired. Selection approval leaves physical fit, production readiness and installation pending.

## Batch 1 — Phase 7.2.4D.1

Seven source models, in acquisition order. Evaluate D04, D06 and D10 as one compatibility group before deciding on the trolley and diagnostic host. Complete the D03 measurement trial in this batch.

| Order | Source model | Status | Format, availability and license | Required checks |
| ---: | --- | --- | --- | --- |
| 1 | [D04-C01 — Instrument trolley](https://kernelcad.com/catalog/medical/instrument-trolley/) | Evaluation only | GLB, STEP. Free (USD 0), GLB/STEP listed. [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/). | Compare usable tray, handle and caster realism within the common .55 × .55 m plan. Test all five orientations and both payloads. |
| 2 | [D04-C02 — Medical cart](https://kernelcad.com/catalog/medical/medical-cart/) | Evaluation only | GLB, STEP. Free (USD 0), GLB/STEP listed. [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/). | Repeat the same trolley checks and compare directly with C01. Use a custom narrow trolley if neither passes. |
| 3 | [D10-C01 — Blood pressure monitor with cuff](https://kernelcad.com/catalog/medical/blood-pressure-monitor/) | Evaluation only | GLB, STEP. Free (USD 0), GLB/STEP listed. [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/). | Verify the digital display, cuff and tubing fit together on the usable host surface. |
| 4 | [D10-C02 — Stethoscope](https://kernelcad.com/catalog/medical/stethoscope/) | Evaluation only | GLB, STEP. Free (USD 0), GLB/STEP listed. [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/). | Test laid-flat clearance with the cuff and oximeter. |
| 5 | [D10-C03 — Pulse oximeter](https://kernelcad.com/catalog/medical/pulse-oximeter/) | Evaluation only | GLB, STEP. Free (USD 0), GLB/STEP listed. [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/). | Test the complete set on X5 first, X4 fallback. |
| 6 | [D06-C01 — Patient monitor](https://www.innerscene.com/tools/library/3d-parts/patient-monitor-8ce1cd07) | Selected, technical validation pending | Metric GLB. Free (USD 0), direct GLB listed. [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/). | Measure bare housing, screen and cables. Test A1 wall bracket and four trolley mounts. |
| 7 | [D03-C01 — Examination Couch](https://vinish.dev/free-3d-models/medical-equipment) | Evaluation only | GLB, glTF, OBJ, STL. Free (USD 0), no login. [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). | Measure full and step-off bounds and raised head. X1 east-facing 2.05 × .78 m world XZ. No distortion or relocation. Use a fitted custom couch if it fails. |

## Batch 2 — Phase 7.2.4D.2

Five selected source models. Start only after Batch 1 has been evaluated, reviewed and separately authorized.

| Order | Source model | Status | Format, availability and license | Required checks |
| ---: | --- | --- | --- | --- |
| 1 | [D02-C02 — Stretcher](https://vinish.dev/free-3d-models/hospital-room) | Selected, technical validation pending | GLB, glTF, OBJ, STL. Free (USD 0), no login. [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). | Check full dimensions and drip pole separability. E1/E2 .90 × 2.20 m, head south. |
| 2 | [D05-C01 — Crash Cart](https://vinish.dev/free-3d-models/hospital-room) | Selected, technical validation pending | GLB, glTF, OBJ, STL. Free (USD 0), no login. [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). | Check complete cart, defibrillator, handles, hoses and support in E3 .90 × .57 m. Aim for about 18,000 triangles during preparation. |
| 3 | [D07-C01 — Oxygen cylinder, small E size, on a cart](https://www.innerscene.com/tools/library/3d-parts/oxygen-cylinder-small-e-size-on-a-cart-c24c078e) | Selected, technical validation pending | Metric GLB. Free (USD 0), direct GLB listed. [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/). | Verify complete assembly within .45 × .45 m at E12/E13, upright support and floor contact. |
| 4 | [D01-C02 — Computer Desk — CR!STALLL](https://sketchfab.com/3d-models/computer-desk-ff0674f66e11462e8b3417dee2b58ac9) | Selected, technical validation pending | Archive formats unverified unless noted. Free (USD 0), download listed; account workflow untested. [CC BY 4.0 International](https://creativecommons.org/licenses/by/4.0/). | Verify exact archive format and notices. Later extract only monitor, keyboard and mouse and replace the screen. Custom modular fallback. |
| 5 | [D09-C01 — Powder Fire Extinguisher](https://vinish.dev/free-3d-models/safety-gear) | Selected, technical validation pending | GLB, glTF, OBJ, STL. Free (USD 0), no login. [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). | Check F1–F3 wall projection including hose, bracket and standoff against .22 m. Preserve E11 plaques and installed signs. |

**Model license fees total USD 0.** Preparation and testing are separate effort. D08 remains custom straight cloth in Phase 7.2.5 with gathered and deployed static meshes. Keep all reserves and paid models outside both batches. Use individual downloads, skipping complete collections where possible. Sketchfab sign-in or manual download may be required.

Maintain source links, credits, embedded notices and modification records. Verify companion textures, labels and fonts independently. Prefer listed metric GLB or a clean offline FBX route without a new Unity dependency. Check source axes, pivots, slots and bounds before any integration. Preserve all approved dimensions, coordinates and fallback strategies.

## Approved implementation roadmap

- **7.2.4D.1 — Limited acquisition and technical trials.** After its implementation prompt, acquire only Batch 1. Check source-file licenses, notices, formats and contents. Compare both trolleys in isolation, measure the monitor and diagnostic dependencies, and run the couch measurement trial. Deliver measured evidence and recommendations for project lead review.
- **7.2.4D.2 — Remaining approved asset acquisition.** After Batch 1 review and separate authorization, acquire Batch 2. Verify files, licenses, notices, formats and compatibility. Record provenance and technical findings, then stop for review.
- **7.2.4D.3 — External asset preparation.** With separate authorization, extract required components, clean and optimize meshes, prepare URP materials, replace stock displays and inappropriate branding with fictional project-authored content, and build reusable furnishing prefabs. Retain attribution and modification records, then stop for review.
- **7.2.4D.4 — Final external asset library review.** With separate authorization, produce isolated Unity screenshots and measured dimensions, triangles, material and texture statistics. Verify prefab reuse, compatibility and attribution, document remaining limitations and stop for final library approval.

Permanent placement requires Phase 7.3 approval. The intervening roadmap remains Phase 7.2.5 custom furniture and accessories, Phase 7.2.6 optimization and collision setup, and Phase 7.2.7 final furnishing library review.

See the [twelve approved decisions](HOSPITAL_V2_PHASE_7_2_4C_SELECTION_REGISTER.md#project-lead-approval) and [licensing verification](HOSPITAL_V2_PHASE_7_2_4C_LICENSE_VERIFICATION.md).
