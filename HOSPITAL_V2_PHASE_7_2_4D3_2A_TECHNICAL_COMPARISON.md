# Hospital V2 — Phase 7.2.4D.3.2A technical comparison

The source measurements below were recomputed from checksum-matched working copies. Every export/reimport result remains **BLOCKED** by tool availability. An unavailable measurement has no valid absolute or percentage delta.

| Compare | D02-C02 Stretcher | D06-C01 Patient Monitor | D04-C02 Medical Cart | Round trip / Δ / Δ% |
| --- | --- | --- | --- | --- |
| Original GLB | `stretcher.glb` | `patient-monitor.glb` | `medical-cart.glb` | Unavailable |
| Original SHA-256 | `7c5de358fcac50834232d4d6322b474c69e368ee3f7e9314e12c08a889d41b47` | `81d03d616870f9f477394e0fec0b0c806be700636b3c53bfa7673e197c0e5b07` | `6fe51f73e4b1e031019718f45505e4525f0984f967b639339450ec3156b4a6d3` | Unavailable |
| Meshes / nodes | 4 / 4 | 11 / 12 | 12 / 13 | Unavailable |
| Primitives / material definitions | 26 / 17 | 19 / 12 | 12 / 12 | Unavailable |
| Triangles / primitive vertices | 23504 / 20145 | 5020 / 3739 | 8080 / 8160 | Unavailable |
| World W/H/D m | 0.749416 × 1.609746 × 2.086498 | 0.453259 × 0.325151 × 0.298517 | 0.420000 × 0.730000 × 0.300000 | Unavailable |
| World min/max XYZ m | (-0.374708, 0.000427, -1.043249) to (0.374708, 1.610173, 1.043249) | (-0.294759, 0, -0.075) to (0.1585, 0.325151, 0.223517) | (-0.21, 0, -0.15) to (0.21, 0.73, 0.15) | Unavailable |
| UV0 / normals / tangents | 5 / 26 / 4 of 26 | 19 / 19 / 0 of 19 | 0 / 12 / 0 of 12 | Unavailable |
| Material instances | 17 definitions, label MASK, no emissive surface | 12 definitions, screen/control and blue light emit, opaque | 12 untextured PBR definitions, opaque | Unavailable |
| Embedded image inventory | Six 256² base/normal images, one 1024² label atlas | Fourteen 2048² base, normal and screen/emission references | None | Unavailable |

Counts describe GLB primitive streams and include vertex splits. Sources have internal buffers with no unresolved external dependencies. Per-primitive material bindings and node matrices were inspected in source and are retained in the diagnostic measurement records. See [D.3.1 material inventory](HOSPITAL_V2_PHASE_7_2_4D3_1_MATERIAL_PLAN.md#source-material-assignments) for exact property assignments, including source PBR factors where maps are absent.

## Hierarchy, transforms and orientation baseline

- **D02-C02:** Four scene roots. Frame identity at origin. Back_Section translation (0, .700, −.210) and quaternion (0.275637356, 0, 0, 0.961261696), approximately +32° about X. Rail_L and Rail_R at (±.342, .685, .120) with identity rotation. Unit scales. Source head −Z, Y up. World floor minimum .000427 m. The mattress, pillow, caster quadrants, lift and pole are included.
- **D06-C01:** Patient monitor parent translated (0, .004151016, 0), with zero local translation and identity rotation/scale on its eleven mesh children: Alarm light, Carry handle, Display, Feet, Front bezel, Hard keys, Monitor housing, Parameter ports, Patient cables, Rotary knob, Sensors. Source display faces +Z. Full source min Y=0 including loose components. Feet begin at Y=.004151 m. No nodes removed for this test.
- **D04-C02:** Twelve identity-transform mesh children under one unnamed root: shelf-0, lip-0, shelf-1, lip-1, post--185--125, wheel--185--125, post--185-125, wheel--185-125, post-185--125, wheel-185--125, post-185-125, wheel-185-125. The source parent matrix applies 0.001 scale and −90° rotation about X to millimetre-authored local vertices. World output is Y-up, in metres. Keep the root/pivot equivalent and avoid applying this transform twice. Four contacts reach Y=0. The front-lip presentation is preserved in the neutral view. No new handle or casters.

## Material transfer baseline

Values are source factors, with glTF defaults applied when absent. Texture numbers index the source glTF texture array. No Unity shader reconstruction was tested.

| Source / material | Base RGBA | Metal / rough | Alpha | Textures / emission |
| --- | --- | --- | --- | --- |
| D02-C02 / Plastic_Light | 0.6514, 0.6795, 0.6867, 1 | 0, 0.45 | OPAQUE | none |
| D02-C02 / Plastic_Grey | 0.1529, 0.1779, 0.1946, 1 | 0, 0.5 | OPAQUE | none |
| D02-C02 / Plastic_Black | 0.0123, 0.0137, 0.0152, 1 | 0, 0.5 | OPAQUE | none |
| D02-C02 / Plastic_Red | 0.5457, 0.016, 0.0137, 1 | 0, 0.4 | OPAQUE | none |
| D02-C02 / Plastic_Green | 0.0252, 0.3231, 0.0908, 1 | 0, 0.4 | OPAQUE | none |
| D02-C02 / Frame | 1, 1, 1, 1 | 0.1, 0.42 | OPAQUE | base #0, normal #1 |
| D02-C02 / Steel | 0.3231, 0.3515, 0.3712, 1 | 0.9, 0.35 | OPAQUE | none |
| D02-C02 / Chrome | 0.7231, 0.7529, 0.7758, 1 | 1, 0.12 | OPAQUE | none |
| D02-C02 / Brass | 0.5841, 0.3564, 0.0908, 1 | 0.95, 0.3 | OPAQUE | none |
| D02-C02 / Cyl_White | 0.8388, 0.855, 0.855, 1 | 0, 0.35 | OPAQUE | none |
| D02-C02 / Cyl_Black | 0.011, 0.0116, 0.013, 1 | 0, 0.35 | OPAQUE | none |
| D02-C02 / Tyre | 0.0423, 0.0467, 0.0513, 1 | 0, 0.8 | OPAQUE | none |
| D02-C02 / Rubber | 0.0168, 0.0185, 0.0203, 1 | 0, 0.85 | OPAQUE | none |
| D02-C02 / Pillow | 1, 1, 1, 1 | 0, 0.85 | OPAQUE | base #2, normal #3 |
| D02-C02 / Vinyl_Blue | 1, 1, 1, 1 | 0, 0.5 | OPAQUE | base #4, normal #5 |
| D02-C02 / Strap | 0.0144, 0.0176, 0.0232, 1 | 0, 0.85 | OPAQUE | none |
| D02-C02 / Labels | 1, 1, 1, 1 | 0, 0.5 | MASK @ 0.5 | base #6 |
| D04-C02 / shelf-0 | 0.7157, 0.7682, 0.7758, 1 | 0, 1 | OPAQUE | none |
| D04-C02 / lip-0 | 0.0452, 0.2122, 0.2423, 1 | 0, 1 | OPAQUE | none |
| D04-C02 / shelf-1 | 0.7157, 0.7682, 0.7758, 1 | 0, 1 | OPAQUE | none |
| D04-C02 / lip-1 | 0.0452, 0.2122, 0.2423, 1 | 0, 1 | OPAQUE | none |
| D04-C02 / post--185--125 | 0.7157, 0.7682, 0.7758, 1 | 0, 1 | OPAQUE | none |
| D04-C02 / wheel--185--125 | 0.0343, 0.0452, 0.0513, 1 | 0, 1 | OPAQUE | none |
| D04-C02 / post--185-125 | 0.7157, 0.7682, 0.7758, 1 | 0, 1 | OPAQUE | none |
| D04-C02 / wheel--185-125 | 0.0343, 0.0452, 0.0513, 1 | 0, 1 | OPAQUE | none |
| D04-C02 / post-185--125 | 0.7157, 0.7682, 0.7758, 1 | 0, 1 | OPAQUE | none |
| D04-C02 / wheel-185--125 | 0.0343, 0.0452, 0.0513, 1 | 0, 1 | OPAQUE | none |
| D04-C02 / post-185-125 | 0.7157, 0.7682, 0.7758, 1 | 0, 1 | OPAQUE | none |
| D04-C02 / wheel-185-125 | 0.0343, 0.0452, 0.0513, 1 | 0, 1 | OPAQUE | none |
| D06-C01 / Blue ambient light strip | 1, 1, 1, 1 | 0, 0.4 | OPAQUE | base #1, emissive #0; emission 1, 1, 1 |
| D06-C01 / Dark grey ABS | 1, 1, 1, 1 | 0, 0.45 | OPAQUE | base #3, normal #2 |
| D06-C01 / Black moulded plastic | 1, 1, 1, 1 | 0, 0.5 | OPAQUE | base #5, normal #4 |
| D06-C01 / Printed displays and control panels | 1, 1, 1, 1 | 0, 0.2 | OPAQUE | base #7, emissive #6; emission 0.8, 0.8, 0.8 |
| D06-C01 / Black rubber | 1, 1, 1, 1 | 0, 0.8 | OPAQUE | base #9, normal #8 |
| D06-C01 / Red plastic | 1, 1, 1, 1 | 0, 0.4 | OPAQUE | base #11, normal #10 |
| D06-C01 / Grey ABS | 1, 1, 1, 1 | 0, 0.45 | OPAQUE | base #13, normal #12 |
| D06-C01 / Green plastic | 1, 1, 1, 1 | 0, 0.4 | OPAQUE | base #14 |
| D06-C01 / Light grey ABS housing | 1, 1, 1, 1 | 0, 0.42 | OPAQUE | base #16, normal #15 |
| D06-C01 / Medical blue ABS | 1, 1, 1, 1 | 0, 0.4 | OPAQUE | base #18, normal #17 |
| D06-C01 / Light grey cable jacket | 1, 1, 1, 1 | 0, 0.45 | OPAQUE | base #19 |
| D06-C01 / Dark grey cable jacket | 1, 1, 1, 1 | 0, 0.45 | OPAQUE | base #20 |

## Diagnostic Unity check and production thresholds

Unity source-preview bounds agree with independent parser bounds within rounding precision. Neutral frames show complete assemblies without a pink preview shader or obvious face winding issue. This confirms the temporary reflection and rendering conversion only. Source and derivative hierarchy, material assignments, pivot behavior, UVs, source normals/tangents, shader translation and image fidelity cannot be compared in Unity without an exported and reimported mesh.

The next round-trip trial must establish no unexplained triangle/part/material/UV loss, visible UV change, mirrored geometry, inverted winding/normals or pivot displacement. Use the proposed 1 mm and 0.1% world extent criteria together and explain any legitimate seam/index splits. Compare matched front/side/rear and detail frames. Any exceptional difference needs project-lead review. No vertex or material differences have been silently accepted here.

[Workflow report](HOSPITAL_V2_PHASE_7_2_4D3_2A_WORKFLOW_VERIFICATION.md) · [Source-only gallery](HOSPITAL_V2_PHASE_7_2_4D3_2A_VISUAL_REVIEW.html)
