# Hospital V2 Phase 7.2.1 asset and texture recovery

**Inspection approved · 2 December 2026.** All twelve relevant MadDuck FBXs have matching local original textures across seven material families. The project lead approved the [Phase 7.1 furnishing design](HOSPITAL_V2_FURNISHING_PLAN.md), accepted this inspection and authorized the local subset and fictional magazine artwork. The [Phase 7.2.2 material review](HOSPITAL_V2_PHASE_7_2_2_MATERIAL_REVIEW.md) records the actual imports, derivatives and visual results.

## Git, Unity and source verification

- `ward13_ai_development` and its local remote-tracking ref both resolve to `483abbf14c3bc2cbef281d81dc1c77ac572b6f23`, the Phase 6.18 gameplay checkpoint. The initial changes were the four Phase 7.1 planning deliverables. This checkpoint updates those records and adds this report and [the attribution record](THIRD_PARTY_ASSETS.md). `Assets/`, `Packages/` and `ProjectSettings/` match the checkpoint.
- Unity MCP verified Unity 6000.6.2f1, with `Assets/_Ward13/Scenes/VerticalSlice/Hospital_V2.unity` active in Edit Mode and no unsaved scene changes. The installed URP version is 17.6.0. The inspection used read-only Unity mesh snapshots and inspected texture files outside Unity.
- `D:/Ward13_HospitalAssetPack/FBX/` contains 25 FBXs. All 25 are SHA-256 identical to their counterparts in `Assets/_Ward13/HospitalPack/Models/`. `D:/Ward13_HospitalAssetPack/Hospital_assets/` contains `hospital.blend`, `textures/` and `UE5_textures/`. The 10,022,308-byte Blender file has a Blender 4.00 header and a relative source reference to the IV bag base image. The verified loose files supply the maps.
- No MadDuck ZIP, 7z, RAR or Unity package was found in the authorized source tree or project. The workspace archive search surfaced only cached TextMesh Pro Unity packages. The original Blender-plus-textures content is available unpacked, so no publisher download is needed for the audited models. [Publisher package description](https://madduck.itch.io/modular-3d-hospital-environment)

## Imported models and UV verification

All paths below are under `Assets/_Ward13/HospitalPack/Models/`. Each FBX has a single root mesh, one submesh, one embedded URP/Lit material slot, UV0 and tangents. There are no child transforms, colliders or UV2. All embedded texture references are empty. The loose source maps are outside Unity.

Measured bounds include each saved import transform. All roots are at the origin with scale 100, and each Model Importer global scale is 1. Most imports have approximately 270° X rotation. The bench has an alternate orientation, and the IV pole and bag have individual rotations. The pivot is the origin. Bottom Y and horizontal mesh centre below show the offsets from that pivot before fitting.

| FBX | Mesh | Imported slot | Vertices / triangles | X × Y × Z (m) | Bottom Y | Centre X, Z |
|---|---|---|---:|---:|---:|---:|
| `bed.fbx` | `Bed` | `Bed` | 13,970 / 18,472 | 1.415 × 1.182 × 3.212 | -0.504 | (0.006, -0.044) |
| `bench.fbx` | `Bench` | `Chairs_tables_1` | 2,684 / 2,540 | 2.356 × 1.268 × 0.785 | -0.739 | (0.001, 0.033) |
| `chair.fbx` | `Chair` | `Chairs_tables_1` | 868 / 1,048 | 0.817 × 1.398 × 0.966 | -0.817 | (-0.000, 0.013) |
| `table.fbx` | `Table` | `Chairs_tables_1` | 604 / 620 | 2.415 × 1.048 × 1.622 | -0.765 | (-0.021, 0.006) |
| `cabinet_1.fbx` | `Cabinet_1` | `Chairs_tables_1` | 3,322 / 4,540 | 2.008 × 0.857 × 0.779 | -0.453 | (0.002, -0.269) |
| `cabinet_2.fbx` | `Cabinet_2` | `Chairs_tables_1` | 1,386 / 1,858 | 1.014 × 0.654 × 0.489 | -0.323 | (-0.019, -0.117) |
| `cabinet_3.fbx` | `Cabinet_3` | `Chairs_tables_1` | 1,994 / 2,708 | 0.651 × 0.789 × 0.540 | -0.506 | (0.003, -0.159) |
| `IV_Bag_holder.fbx` | `Iv_bag_holder` | `IV_Pole` | 3,854 / 3,380 | 0.722 × 2.003 × 0.721 | -1.152 | (0.009, 0.004) |
| `IV_Bag.fbx` | `IV_bag` | `IV_bag` | 1,324 / 1,326 | 0.471 × 1.167 × 0.482 | -0.908 | (-0.142, 0.054) |
| `wheel_chair.fbx` | `Wheel_chair` | `Wheel_chair` | 12,974 / 12,160 | 1.007 × 1.352 × 1.487 | -0.430 | (-0.000, 0.137) |
| `Magazine1.fbx` | `Magazine` | `Magazine` | 24 / 12 | 0.192 × 0.005 × 0.265 | -0.003 | (0.011, -0.019) |
| `Exit_sign.fbx` | `Exit_sign` | `Exit_sign` | 60 / 32 | 0.565 × 0.377 × 0.062 | -0.130 | (0.000, 0.000) |

All UV0 vertices are inside the 0–1 atlas. A 128 × 128 mask per asset, rasterized from imported UV triangles and overlaid on the publisher base maps, verified the matching art regions for all twelve models. The six furniture charts have no shared interior samples at that resolution. Near-zero UV area was detected on 4 bed, 44 `cabinet_1`, 24 `cabinet_2`, and 87 `cabinet_3` triangles. Recheck those details and the atlas edges at camera distance when preparing the materials.

## Recovered maps and assignments

Paths below are relative to `D:/Ward13_HospitalAssetPack/Hospital_assets/`. Append the exact suffix listed. The relevant families contain 42 standard PNGs and 22 alternate exports. The complete pack contains 72 standard PNGs and 42 alternate exports. The other six families are architectural.

| Models and material slot | Standard path prefix | Standard PNG suffixes | Resolution |
|---|---|---|---:|
| Bed → `Bed` | `textures/bed/Bed` | `_BaseColor.png`, `_Normal.png`, `_Metallic.png`, `_Roughness.png`, `_Displacement.png` | 2048² |
| Bench, chair, table, cabinets 1–3 → `Chairs_tables_1` | `textures/Chairs_table_1/Chairs_tables_1` | `_BaseColor.png`, `_Normal.png`, `_Metallic.png`, `_Roughness.png`, `_Displacement.png` | 4096² |
| IV bag holder → `IV_Pole` | `textures/Iv_pole/IV_pole_bag` | `_Base_color.png`, `_Normal.png`, `_Normal_DirectX.png`, `_Metallic.png`, `_Roughness.png`, `_Mixed_AO.png`, `_Height.png` | 1024² |
| IV bag → `IV_bag` | `textures/Iv_bag/IV_Bag_IV_pole_bag` | `_BaseColor.png`, `_Normal.png`, `_Metallic.png`, `_Roughness.png`, `_Opacity.png`, `_Height.png` | 1024² |
| Wheelchair → `Wheel_chair` | `textures/wheel_chair/Wheel_chair` | `_BaseColor.png`, `_Normal.png`, `_Metallic.png`, `_Roughness.png`, `_Displacement.png` | 2048² |
| Magazine1 → `Magazine` | `textures/Magazine/Magazine` | `_Base_color.png`, `_Normal.png`, `_Normal_DirectX.png`, `_Metallic.png`, `_Roughness.png`, `_Mixed_AO.png`, `_Height.png` | 2048² |
| EXIT sign → `Exit_sign` | `textures/exit_sign/Exit_sign` | `_Base_color.png`, `_Normal.png`, `_Normal_DirectX.png`, `_Metallic.png`, `_Roughness.png`, `_Mixed_AO.png`, `_Height.png` | 512² |

Standard base maps are RGB8 except the IV bag, which is RGBA8. The standard normals are RGB16. Metallic, roughness, AO, displacement and opacity maps are 8-bit. Files named `_Height.png` are 16-bit grayscale. Alternate TGA images are uncompressed RGB24. The alternate PNGs are RGB8 except the bag base (RGBA8) and bag opacity (grayscale8).

| Family | Alternate path prefix | Resolution and format |
|---|---|---|
| Bed | `UE5_textures/bed/hospital_Bed` | 2048² TGA |
| Shared furniture | `UE5_textures/Chairs_table_1/hospital_Chairs_tables_1` | 4096² TGA |
| IV pole | `UE5_textures/iv_bag_holder/IV_Bag_holder_IV_pole_bag` | 1024² PNG |
| IV bag | `UE5_textures/iv_bag/IV_Bag_IV_pole_bag` | 2048² PNG, also includes `_Opacity.png` |
| Wheelchair | `UE5_textures/wheel_chair/hospital_Wheel_chair` | 2048² TGA |
| Magazine | `UE5_textures/magazine/Magazine1_Magazine` | 2048² PNG |
| EXIT sign | `UE5_textures/exit_sign/Exit_sign_Exit_sign` | 512² PNG |

Every alternate prefix has `_BaseColor`, `_Normal` and `_OcclusionRoughnessMetallic` files with the extension listed. Pixel sampling within the UV charts verified alternate **R = AO, G = roughness, B = metallic**. The packed exports provide AO for bed, shared furniture, IV bag and wheelchair, whose standard folders lack standalone AO. Use a consistent bag export family because its two exports differ in resolution and sampled alpha. Both bag base maps’ alpha matched their corresponding separate opacity map in the sampled charts. The 1K standard bag alpha sampled at 74–255.

All twelve FBXs have a recovered base, normal, metallic, roughness and AO source. The bag also has matching opacity. No separate emissive map was found in these seven families. The source magazine shows branded editorial artwork and photography with no independent rights record in the inspected pack. Keep the mesh and UVs, and use a project-authored fictional cover for distribution. The source EXIT artwork matches its mesh; the approved Hospital V2 EXIT and Floor 02 signs remain part of the architecture.

## URP material and import recommendations

1. Use standard PNG color and normal maps as the baseline, except for the IV bag. Use its matched 2K alternate base, normal and ORM maps together. For bed, shared furniture and wheelchair, sampled normal green channels in the standard and alternate exports are flipped relative to each other. Start with the standard normals for those three families and the IV pole. Validate relief under side lighting, including the bag’s alternate normal. The standard magazine and EXIT normal images were flat within the sampled charts. Omit the magazine normal. Test the sign’s explicit DirectX normal with Flip Green Channel if raised detail is desired.
2. Repack the recovered ORM into a linear PNG with **R = metallic, G = AO, B = constant, A = 1 − roughness**. Assign the same derived file to Metallic Map and Occlusion Map and keep Smoothness Source set to Metallic Alpha. The installed URP Lit shader reads the occlusion map’s green channel and the metallic map’s alpha for this workflow. Use material strength to tune reflections and AO. Keep displacement and height offline unless a material has a specific need. [Unity URP Lit material reference](https://docs.unity3d.com/6000.0/Documentation/Manual/urp/lit-shader.html)
3. Use Default import with sRGB on for base color and off for linear data packs, with alpha from the input where present. Import tangent-space normals as Normal Map with height conversion disabled. Use mipmaps, Clamp wrapping and Read/Write off for the runtime atlases. Use quality desktop compression that preserves alpha for the IV base and mask packs, and normal-map compression for tangent detail. Review atlas bleeding, thin hardware, alpha edges and readable labels before lowering import quality. [Unity normal map import reference](https://docs.unity3d.com/6000.0/Documentation/Manual/texture-type-normal-map.html)
4. Use Opaque for solid props. Start the IV bag with URP/Lit Transparent/Alpha, preserving color-alpha transparency and metallic-alpha smoothness. Test its single-slot mesh for depth sorting where tubing or other geometry overlaps. Keep the stand opaque. Inspect any needed dressing changes using the existing local scene light as a reference without changing the shared URP configuration.
5. Start with maximum sizes of 2048 for bed, wheelchair and bag, 4096 for shared seating and casework, 1024 for the IV pole and 512 for EXIT. Compare 2048 before reducing the shared atlas, which serves six distinct UV regions. Compare 1024 for the bag after checking opacity and label clarity. Use 1024–2048 for the fictional cover as legibility warrants. Prefer clean white and green finishes, subtle satin reflections and shared materials. Recolor selected UV islands on project-owned derivatives if needed so the steel, upholstery and plastics retain their distinct surfaces.
6. The [original publisher archive](https://madduck.itch.io/modular-3d-hospital-environment) is a fallback if a loose file is later unavailable. For intentional style changes, use original project-authored URP variants first. An approved licensed PBR surface can supply cloth or another simple finish if it is applied to the appropriate UV islands or a separate project mesh. [Example free PBR fabric](https://ambientcg.com/view?id=Fabric048)

## Proposed folders and exact destinations

Keep original FBXs and GUIDs at `Assets/_Ward13/HospitalPack/`. Let `F` be `Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing`. These are the proposed paths relative to `F` for the Phase 7.2.2 subset. Prepare the listed masks as derived files. Use the directories only when the relevant checkpoint is approved.

| Atlas | Base and normal destination files | Mask destination |
|---|---|---|
| Bed | `Textures/MadDuck/Bed/Bed_BaseColor.png`, `Textures/MadDuck/Bed/Bed_Normal.png` | `Textures/MadDuck/Bed/Bed_URPMask.png` |
| Shared furniture | `Textures/MadDuck/SharedFurniture/Chairs_tables_1_BaseColor.png`, `Textures/MadDuck/SharedFurniture/Chairs_tables_1_Normal.png` | `Textures/MadDuck/SharedFurniture/Chairs_tables_1_URPMask.png` |
| IV pole | `Textures/MadDuck/IVPole/IV_pole_bag_Base_color.png`, `Textures/MadDuck/IVPole/IV_pole_bag_Normal.png` | `Textures/MadDuck/IVPole/IV_pole_bag_URPMask.png` |
| IV bag | Matched 2K alternate PNGs to `Textures/MadDuck/IVBag/IV_Bag_IV_pole_bag_BaseColor.png` and `Textures/MadDuck/IVBag/IV_Bag_IV_pole_bag_Normal.png` | `Textures/MadDuck/IVBag/IV_Bag_IV_pole_bag_URPMask.png` |
| Wheelchair | `Textures/MadDuck/Wheelchair/Wheel_chair_BaseColor.png`, `Textures/MadDuck/Wheelchair/Wheel_chair_Normal.png` | `Textures/MadDuck/Wheelchair/Wheel_chair_URPMask.png` |
| Magazine | Recovered cover stays in the local pack. Future fictional cover at `Textures/ProjectAuthored/Magazine/Ward13_Magazine_BaseColor.png` | Initial constant metallic 0 and smoothness near 0.70 |
| EXIT sign | `Textures/MadDuck/ExitSign/Exit_sign_Base_color.png`; optional `Textures/MadDuck/ExitSign/Exit_sign_Normal_DirectX.png` for isolated tests | `Textures/MadDuck/ExitSign/Exit_sign_URPMask.png` |

| Folder | Purpose |
|---|---|
| `F/Materials/MadDuck/` | Project materials such as `MAT_HV2_Bed`, `MAT_HV2_SharedFurniture` and `MAT_HV2_IVBag`. Assign on project variants. Preserve source material slots and FBX importer mappings. |
| `F/Materials/ProjectAuthored/`, `F/Textures/ProjectAuthored/` | Reception, fictional covers and labels, wayfinding and accessories. |
| `F/Prefabs/Furniture/`, `F/Prefabs/Medical/`, `F/Prefabs/Signage/`, `F/Prefabs/Accessories/` | Project wrappers or variants from Phase 7.2.3 onward. Use a metre-scale wrapper and normalize grounding and forward direction, preserving the source mesh. Use meaningful wall, hook and surface pivots where appropriate. |
| `Assets/_Ward13/ThirdParty/<Publisher>/<Package>/` | Future approved publisher assets and relevant credits, in a separate folder from project variants. The current MadDuck source locations remain in place. |

## Remaining checks and decisions

- The project lead approved the local subset and fictional artwork. The Phase 7.2.2 implementation used local sources and an original cover. Any later external PBR surface remains a separate acquisition decision.
- Verify final proportions and pivots against the approved envelopes during prefab work. Test surface relief, shared atlas padding, the small UV areas and IV bag transparency once materials are imported and rendered.
- **E16 Emergency east curtain** remains a technical check. Existing hanger positions cleared the fluorescent and grille meshes in the Phase 7.1 probes, but the rail’s south end projects 0.77 m beyond the final planned hanger. Verify supported overhang and installed clearance with the selected rail before placement.
- Use the [third-party record](THIRD_PARTY_ASSETS.md) for licensing, archive provenance, and permissions for team access and academic submission.
