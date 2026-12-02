# Hospital V2 — Phase 7.2.4D.1 acquisition register

**Phase 7.2.4D.1 — Completed and approved by project lead.** All seven archived GLBs matched their recorded SHA-256 hashes and isolated working copies at checkpoint verification. Source status remains evaluation-only. The [approved asset and X4 placement decisions](HOSPITAL_V2_PHASE_7_2_4D1_COMPATIBILITY_REVIEW.md#project-lead-approval) govern later work. Production preparation, placement and Batch 2 await separate authorization.

## Resumed intake and permanent archive

**Seven of seven acquired and verified. USD 0.** The project lead supplied five official kernelCAD GLBs in `D:/Ward13_ExternalAssets/Phase_7_2_4D1/Manual_Downloads/`. Each has valid internal GLB v2 buffers, indexed triangles, metric Y-up geometry, default listing dimensions and matching named components. kernelCAD 0.1.0 and 2 December 2026 appear in export metadata. The exact exporter settings are unknown. The PBR exports have higher tessellation than the published low-poly listings. The individual official listings linked below confirm CC0 1.0 Universal. There is no embedded license text, bitmap, font or external companion for these five files.

Two handoff filenames were reversed. The file named `pulse-oximeter.glb` contains the stethoscope's earpieces, tubing and chestpiece. The file named `stethoscope.glb` contains pulse-oximeter jaws, hinge, display and pads. IDs follow payload identity and original filenames and bytes are preserved.

| ID | Original filename | Bytes | SHA-256 |
| --- | --- | ---: | --- |
| D04-C01 | `instrument-trolley.glb` | 130680 | `181f9a72a6b8581b7142994f34d1a009201e1355335acc966eb950177b2d599b` |
| D04-C02 | `medical-cart.glb` | 254888 | `6fe51f73e4b1e031019718f45505e4525f0984f967b639339450ec3156b4a6d3` |
| D10-C01 | `blood-pressure-monitor.glb` | 161800 | `93e416aabe76e45415021a5ecdc272d45893a5197fa593b07d741eb359e3ed5d` |
| D10-C02 | `pulse-oximeter.glb` | 127844 | `67814cb833e13d2608c260971d542c60da5215c963e3e78d8754f89e6cf46f2a` |
| D10-C03 | `stethoscope.glb` | 70092 | `fa0a1d2604e38f9aef40544e3e77f603d929544fe60caabb718455292fab354b` |

Permanent copies are in `D:/Ward13_ExternalAssets/Phase_7_2_4D1/Source_Archive/<candidate ID>/original/`. All seven original hashes match working copies under `Library/Ward13_724D1/<candidate ID>/original/`. The archive retains measurements, embedded metadata extracts, both inspection scripts, and diagnostic geometry. The two SHA256SUMS files record verified originals and supplemental trial copies. Manual originals remain untouched. No Batch 2 or reserve asset was acquired.

## Initial acquisition record

The following initial account predates the five authenticated manual handoffs. Its 404 results describe direct-link attempts.

2 December 2026. **Two of seven individual GLBs acquired. Five blocked. Model license fees USD 0.** The live remote, local HEAD and branch verified at `d898c4c6bf7505794e639615ac0f6c5a67ff0c54` on `ward13_ai_development` before acquisition. The starting working tree was clean. No Batch 2, reserve or rejected model was acquired.

Original storage is `Library/Ward13_724D1/<candidate ID>/original/` under the Unity project root. It is outside `Assets/`, ignored by the existing Library ignore rule, and had approximately 45.7 GB available before the trial. Originals remain unchanged. Per-candidate `work/` stores derived neutral preview geometry. `measurements.json` and `inspect_glb.py` are in the same ignored staging root. The source notices are embedded in the GLBs and extracted into the measurement record. Preserve or back up the staging area before clearing Unity Library.

| Order | Candidate and official listing | Individual endpoint | License | Result |
| ---: | --- | --- | --- | --- |
| 1 | [D04-C01 · Instrument trolley](https://kernelcad.com/catalog/medical/instrument-trolley/) · kernelCAD | [instrument-trolley.glb](https://kernelcad.com/catalog/medical/instrument-trolley/instrument-trolley.glb) | [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) | Blocked. Official GLB GET returned 404. GLB and STEP HEAD checks also returned 404. No file stored. |
| 2 | [D04-C02 · Medical cart](https://kernelcad.com/catalog/medical/medical-cart/) · kernelCAD | [medical-cart.glb](https://kernelcad.com/catalog/medical/medical-cart/medical-cart.glb) | [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) | Blocked. Official GLB GET returned 404. GLB and STEP HEAD checks also returned 404. No file stored. |
| 3 | [D10-C01 · Blood pressure monitor with cuff](https://kernelcad.com/catalog/medical/blood-pressure-monitor/) · kernelCAD | [blood-pressure-monitor.glb](https://kernelcad.com/catalog/medical/blood-pressure-monitor/blood-pressure-monitor.glb) | [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) | Blocked. Official GLB GET returned 404. GLB and STEP HEAD checks also returned 404. No file stored. |
| 4 | [D10-C02 · Stethoscope](https://kernelcad.com/catalog/medical/stethoscope/) · kernelCAD | [stethoscope.glb](https://kernelcad.com/catalog/medical/stethoscope/stethoscope.glb) | [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) | Blocked. Official GLB GET returned 404. GLB and STEP HEAD checks also returned 404. No file stored. |
| 5 | [D10-C03 · Pulse oximeter](https://kernelcad.com/catalog/medical/pulse-oximeter/) · kernelCAD | [pulse-oximeter.glb](https://kernelcad.com/catalog/medical/pulse-oximeter/pulse-oximeter.glb) | [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) | Blocked. Official GLB GET returned 404. GLB and STEP HEAD checks also returned 404. No file stored. |
| 6 | [D06-C01 · Patient monitor](https://www.innerscene.com/tools/library/3d-parts/patient-monitor-8ce1cd07) · Innerscene | [patient-monitor.glb](https://www.innerscene.com/api/library/patient-monitor-8ce1cd07/download) | [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/) | Acquired 2 December 2026. Valid GLB v2. 8,919,408 bytes. SHA-256 `81d03d616870f9f477394e0fec0b0c806be700636b3c53bfa7673e197c0e5b07`. |
| 7 | [D03-C01 · Examination Couch](https://vinish.dev/free-3d-models/medical-equipment) · vinish.dev | [examination-couch.glb](https://vinish-models.pages.dev/medical-equipment/examination-couch.glb) | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) | Acquired 2 December 2026. Valid GLB v2. 297,292 bytes. SHA-256 `ec3c3183747a4cde9ddf86b285e1da13b46a3f3e90587f6651dc9fe8329b73e6`. |

The five kernelCAD pages still advertise free default GLB and STEP with CC0 1.0 links. Neither advertised file endpoint delivered a model. The official Studio loaded the Instrument Trolley by name but was still rebuilding in the browser check, so no usable export was verified. Use the publisher’s **Open in Studio** link from the individual listing if it provides a working **Default GLB** export, or ask the publisher to restore the default downloads. The expected filename is shown above and the candidate-specific destination is `Library/Ward13_724D1/<candidate ID>/original/`. No alternate variant, mirror, authentication bypass, or format substituted.

Both acquired GLBs have valid binary headers and embedded buffers with no external companion files referenced. Both use embedded JPEGs. D03 credits Examination Couch by vinish.dev as CC BY 4.0 in copyright and extras. D06 carries an Innerscene Corp CC0 1.0 Universal notice. The D06 printed screen and control art remains isolated from the project. Verify stock labels and panel art before preparation and use fictional art later as approved. No separate font file, archive or executable was delivered. Embedded art was not licensed independently during this geometry-only trial.

[Technical trial report](HOSPITAL_V2_PHASE_7_2_4D1_TECHNICAL_TRIALS.md) · [Fit review](HOSPITAL_V2_PHASE_7_2_4D1_COMPATIBILITY_REVIEW.md) · [Visual evidence](HOSPITAL_V2_PHASE_7_2_4D1_VISUAL_REVIEW.html)
