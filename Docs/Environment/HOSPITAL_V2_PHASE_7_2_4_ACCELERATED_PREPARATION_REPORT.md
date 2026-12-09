# Hospital V2 — Phase 7.2.4 accelerated external asset preparation

**Project lead approval.** All nine candidates and 14 reusable prefabs are accepted for production, with placement and runtime verification pending. D04-C02 is the accepted production trolley and the custom replacement is retired. The stretcher and crash cart may retain their measured counts until Phase 7.2.6 profiling. The official Unity glTFast route is approved. The earlier Blender round-trip remains blocked in the historical record. Minor D10 refinements transfer to Phase 7.2.5. The current monitor powered-off variant is a standby display. All mounting, clearance, collision and performance checks below remain open.

## Implementation record before review

**Implementation and isolated validation performed. Awaiting project-lead review.** The approved accelerated workflow supersedes the Blender export requirement. The historical D.3.2A result remains **blocked** for that earlier round-trip route. Its documentation and captures remain intact. The replacement path is original archive → hash-verified working copy → Unity Editor import → essential prefab-level refinements, native URP materials and isolated reload/visual validation.

## Checkpoint and official importer

Started at `d8b756d50f84f021c924035e596c7e8f9928ab40` on `ward13_ai_development`, matching the live remote. The existing uncommitted D.3.2A documents, captures and progress entry were preserved. All eleven archived originals passed SHA-256 before and after the implementation.

Installed [official com.unity.cloud.gltfast 6.21.0](https://packages.unity.com/com.unity.cloud.gltfast) using Unity Package Manager. The registry lists Unity 6000.0 as the minimum. Verified on Unity 6000.6.2f1 with URP 17.7.0. Manifest adds the single direct dependency. The resolved lock adds glTFast and built-in Mathematics 1.4.0, and updates package reachability depths. Existing Burst 2.0.0 and Collections 6.6.0 built-ins remain at the same versions. Editor, URP, Input System and other existing package versions are unchanged.

The first refresh arrived before glTFast's importer had loaded. After package resolution/compilation, the same files passed explicit synchronous Editor import. Three checksum-matched copies were kept in an isolated Assets trial folder. Saved temporary prefabs were reimported and loaded in isolation. Bounds and triangle counts matched independent source geometry to displayed precision. Mesh/material references persisted, with zero detected missing references or scripts.

| Trial source | Imported W × H × D in metres | Triangles | Unity meshes with UV0 / normals | Embedded textures |
| --- | --- | ---: | --- | ---: |
| stretcher | 0.749417 × 1.609747 × 2.086499 | 23,504 | 3 / 7 | 7 |
| patient-monitor | 0.453259 × 0.325151 × 0.298517 | 5,020 | 11 / 11 | 14 |
| medical-cart | 0.420000 × 0.730000 × 0.300000 | 8,080 | 0 / 12 | 0 |

glTFast reflects source X into Unity for these files. The stretcher rail X positions swap signs, and the source backrest retains its 32° local tilt and measured offset. Source primitives can be grouped into Unity meshes by material and attribute set. The monitor retains the separate display, feet, ports and cable nodes in the unmodified trial. The cart imports with exactly one parent conversion from local millimetres, 0.001 scale and −90° X rotation. Production wrappers remain in metres and do not apply the conversion again. Source normal and UV streams, masked stretcher labels, monitor emissive material data, and texture resolutions were inventoried through import and source measurements. Native production materials use documented repairs and palette changes. The dark out-of-box Shader Graph rendition in the isolated preview was a visual translation limitation despite valid shader references. The final prefabs use native URP/Lit and static URP/Unlit displays. No in-room visual rating follows from these trials.

## Production prefab inventory

Path `Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/External/Prefabs/`. Each row was reloaded from its saved asset. Bounds include renderable geometry only. Texture MiB are per-prefab Unity Editor texture-object estimates, not GPU residency or total process memory. Shared items must be counted only once. The nine primary roots sum to about 30 MiB on this estimate, with the variants referencing the same source textures. Many small textures and static materials are reused by all placed instances.

| Prefab | W × H × D m | Visible triangles | Referenced material / texture count | Editor texture MiB | Box colliders |
| --- | --- | ---: | ---: | ---: | ---: |
| PF_HV2_Stretcher | 0.749417 × 1.609747 × 2.086499 | 23,758 | 17 / 6 | 3.51 | 1 |
| PF_HV2_MedicalCart | 0.420000 × 0.730000 × 0.338500 | 4,856 | 4 / 0 | 0.00 | 1 |
| PF_HV2_CrashCart | 0.867915 × 1.629917 × 0.549661 | 29,995 | 22 / 1 | 0.04 | 1 |
| PF_HV2_PatientMonitorHead | 0.322000 × 0.321000 × 0.164000 | 2,198 | 11 / 12 | 25.72 | 0 |
| PF_HV2_OxygenCylinderCarrier | 0.198000 × 0.909000 × 0.216000 | 3,092 | 6 / 0 | 0.00 | 1 |
| PF_HV2_FireExtinguisher | 0.169000 × 0.592000 × 0.215400 | 1,640 | 9 / 2 | 0.63 | 0 |
| PF_HV2_BloodPressureMonitor | 0.191094 × 0.096000 × 0.216991 | 5,070 | 5 / 1 | 0.04 | 0 |
| PF_HV2_Stethoscope | 0.156000 × 0.034000 × 0.212000 | 4,068 | 3 / 0 | 0.00 | 0 |
| PF_HV2_PulseOximeter | 0.092157 × 0.069907 × 0.050000 | 2,070 | 5 / 1 | 0.04 | 0 |
| PF_HV2_PatientMonitor_Wall | 0.340000 × 0.335000 × 0.205000 | 2,222 | 12 / 12 | 25.72 | 0 |
| PF_HV2_PatientMonitor_Trolley | 0.330000 × 0.331000 × 0.182000 | 2,210 | 12 / 12 | 25.72 | 0 |
| PF_HV2_PatientMonitor_On | 0.322000 × 0.321000 × 0.164000 | 2,198 | 11 / 12 | 25.72 | 0 |
| PF_HV2_PatientMonitor_Off | 0.322000 × 0.321000 × 0.164000 | 2,198 | 11 / 12 | 25.72 | 0 |
| PF_HV2_PatientMonitor_Alert | 0.322000 × 0.321000 × 0.164000 | 2,198 | 11 / 12 | 25.72 | 0 |

The new external subtree has nine GLB model assets, 14 prefabs, seven 256×128 project-authored artwork PNGs, two native mesh assets and 68 native material assets. Referenced materials are shared across equivalent factors and compatible maps. Some imported glTFast-generated subassets remain in the GLB container, but the prepared renderers use the stated native references. Pure display and label meshes do not cast shadows. No runtime scripts or rigidbodies were added. Simple box colliders are fitted to the four floor equipment roots, while wall-mounted and tabletop props defer interaction/collision checks.

## Essential refinements and fits

| Candidate | Result and remaining acceptance checks |
| --- | --- |
| D02-C02 Stretcher | Retained source backrest, separate rails, pillow, lift, mattress, handles, wheels and pole. The pillow showed seated contact in the close preview and local mattress/pillow extrema overlap by ~12 mm, so no translation was applied. Grounded the visual root from the wheel minimum. Lower cylinder rests in its existing tray with two native retention bands around its measured barrel. Normalize semantic front to head +Z for head-south placement. E1/E2 each retain 0.90 × 2.20 m. Open/adjusted equipment and actual circulation still need tests. |
| D04-C02 Medical Cart | Kept two trays/lips, adapted uprights, replaced discs with four swivel-style units and added rear push grip. Ground contact verified by bounds. Final .420 × .3385 m plan fits the .55 × .55 m common limit and T3/T4/E4/E9. West-facing X5 swaps footprint axes to .3385 × .420 m. The isolated monitor tray plate fits between the upper posts. This adapted option is ready for lead review. Custom fallback remains available if review rejects the fit or visual quality. |
| D05-C01 Crash Cart | Preserved all five drawer nodes, distinct defibrillator, casters, cylinder and IV pole, with emergency red and original static defibrillator UI. Applied +26 mm at the local VisualRoot after glTFast’s X reflection. Placement root remains identity and E3 remains approved north-facing. Full plan .867915 × .549661 m fits .90 × .57 m when centered. Closed-state equipment support was inspected. Drawer pull-out, hands-on retention and occupied-room clearances await placement checks. |
| D06-C01 Patient Monitor | Kept 2,196 head triangles and added a 2-triangle display plane. Loose cable/sensor nodes omitted from wrapper. Five extra prefabs expose wall and trolley mounts and On/Off/Alert variants sharing the head. Wall-face root uses the planned A1 mount reference. Trolley plate trial on C02 uses tray Y=.572 m. Final anchor height, practical retention, orientation at A1/A6/A7/T3/T4 and in-room readability remain pending. |
| D07-C01 Oxygen Cylinder | Kept complete carrier including its wheels, bands, gauge and regulator. Replaced nine 2K solid/finish images with distinct factor-based finishes for sage carrier, dark cylinder and rubber, white shoulder and brass/steel fittings. Visually inspected parked support and checked floor-minimum contact. E12/E13 remain .45 × .45 m. Real placement contact and stability remain pending. |
| D09-C01 Fire Extinguisher | Kept cylinder, lever, pin, gauge and hose. Added original curved label, wall plate, lower cradle and rear stabilizer. Projection from the wall-face root is **215.4 mm**, leaving **4.6 mm** nominal under 220 mm. This replaces the earlier 214 mm proxy reading for the prepared assembly. Verify actual mount surface and F1/F2/F3 door sweeps before placement. |
| D10-C01/02/03 Diagnostic set | Independently reusable BP, stethoscope and pulse oximeter. BP cuff moved down 9 mm to meet the tabletop reference. Added fictional BP and SpO₂ static displays. Preserved native instrument shapes and the approved X4 host. The three local group views are isolated. Cabinet standoff and 7 mm depth discrepancy, final tube/cuff pose and route checks are pending. X5 stays a trolley. |

Pillow and cylinder capture evidence is static support geometry, not physical loading validation. Production counts intentionally exceed some earlier goals: stretcher 23,758 vs ~12,000, crash cart 29,995 vs ~18,000, and unchanged small equipment sources plus displays. C02 finishes below its earlier ~6,000 goal. Do targeted geometry/material draw-call work later only if profiling warrants it. Monitor embedded images were reduced to 512² in the derivative. Runtime frame time and texture residency were not measured. The existing 4K shared furnishing atlas was left intact.

## Attribution

- **Hospital Stretcher**, **Crash Cart** and **Powder Fire Extinguisher** by **vinish.dev** under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Official sources: [Hospital Room](https://vinish.dev/free-3d-models/hospital-room), [Safety Gear](https://vinish.dev/free-3d-models/safety-gear). Derived GLBs omit shared stock labels/screens where present, without changing source geometry. Prepared URP materials, fictional markings and local roots, retention bands and wall bracket are Ward 13 changes. Preserve embedded credit plus this modification record in editable and distributed attribution.
- **Patient Monitor** and **Oxygen cylinder, small E size, on a cart** by **Innerscene Corp**, [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). Official sources: [monitor](https://www.innerscene.com/tools/library/3d-parts/patient-monitor-8ce1cd07), [cylinder](https://www.innerscene.com/tools/library/3d-parts/oxygen-cylinder-small-e-size-on-a-cart-c24c078e). Prepared monitor omits stock panel imagery and unused loose accessories from the prefab, downsamples retained maps and adds fictional states/mounts. Cylinder derivative uses factor-based URP finishes. Original dedications remain intact.
- **Medical Cart**, **Blood Pressure Monitor**, **Stethoscope** and **Pulse Oximeter** by **kernelCAD**, CC0 1.0 per [cart](https://kernelcad.com/catalog/medical/medical-cart/), [BP monitor](https://kernelcad.com/catalog/medical/blood-pressure-monitor/), [stethoscope](https://kernelcad.com/catalog/medical/stethoscope/) and [oximeter](https://kernelcad.com/catalog/medical/pulse-oximeter/) publisher pages. Changes are native caster/grip assemblies, material bindings, cuff placement and fictional screens. Production filenames follow verified payload identities and preserve the archive’s swapped original filenames unchanged.
- Stock labels/screens with unresolved independent rights were stripped from production model derivatives. Original diagnostic source comparison renders are review evidence. Raw archive files stayed outside Assets. See [license policy and previous records](THIRD_PARTY_ASSETS.md).

## Review and carried-forward work

[Consolidated gallery](HOSPITAL_V2_PHASE_7_2_4_ACCELERATED_VISUAL_REVIEW.html) · [original D.3.2A source baselines](HOSPITAL_V2_PHASE_7_2_4D3_2A_TECHNICAL_COMPARISON.md) · [selection record](HOSPITAL_V2_PHASE_7_2_4C_SELECTION_REGISTER.md)

D03-C01 remains reference-only, D04-C01 rejected, D01-C02 unacquired and D01-C01 reserve. Custom X1 couch, D01 workstations and D08 curtain states remain in 7.2.5. E16 unsupported 0.77 m and fixture clearance, S1 .10–.15 m chair trial, IV sorting, X4 fit, all open door sweeps, player/camera and NavMesh clearance, final collider review and runtime profiling carry forward. Historical D2–D8 and Patient Room 2 quantity documents remain unavailable.

Git HEAD remains at the verified approved checkpoint. New production assets, comparison images and documentation remain uncommitted. Earlier D.3.2A uncommitted evidence remains. Hospital_V2 is outside the production prefab creation workflow and no permanent furnishings were installed.

Final Unity MCP checks reported Hospital_V2 loaded, saved and in Edit Mode, zero permanent furnishing instances, 14 production prefab assets, no temporary import folder and zero dependencies on that folder. Audit counts for the original furnishings still match 16 prefabs, eight materials and 19 textures. No architecture, scene, lighting, gameplay, layout or project setting changed. glTFast assemblies compiled and the Editor was idle at verification. The final Console contained zero error or warning entries after the package reload. The earlier saved baseline included six MCP transport and UnityConnect messages. One isolated inspection helper was retried after the in-memory compiler rejected an obsolete API. No project script was added. All 29 gallery links and eleven original hashes passed. Git whitespace validation passed with routine line-ending notices.
