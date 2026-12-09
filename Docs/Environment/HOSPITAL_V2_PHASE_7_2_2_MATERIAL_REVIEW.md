# Hospital V2 Phase 7.2.2 furniture materials and visual quality

**Implementation complete · 2 December 2026.** The project lead approved Phase 7.2.1, the local import subset and original magazine artwork. This checkpoint prepares seven URP/Lit material families for all twelve approved source meshes. Final prefab work awaits Phase 7.2.3 approval.

## Status and scope

- The work began on `ward13_ai_development` at `483abbf14c3bc2cbef281d81dc1c77ac572b6f23`. The local remote-tracking ref matches HEAD. The saved `Hospital_V2` scene was active in Edit Mode. The initial Console contained zero errors and two MCP bridge disconnect warnings.
- The 18 imported textures and seven material assets are under `Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/`. Original MadDuck files and importer metadata, all existing scene and prefab files, gameplay scripts, architectural materials and pipeline settings match the checkpoint. The active scene has zero dependencies on the new furnishing folder. The approved Phase 7.1 plan and SVG placement IDs remain intact.
- Source texture reads were limited to the approved local MadDuck folder. The six resulting review sheets are outside `Assets/`. All preview render objects and in-memory material and texture copies were released; Unity’s preview scene count returned to its baseline after each run.

## Texture source and destination manifest

The destination paths below are relative to `Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/`. All publisher sources are relative to `D:/Ward13_HospitalAssetPack/Hospital_assets/`. The in-project PNGs are the selected runtime sources or generated derivatives. The old magazine texture, standalone opacity image, Blender file, height and displacement maps, and unneeded alternate normals remain outside Unity.

| Unity destination | Local source or artwork origin | Imported size and desktop format |
|---|---|---|
| `Textures/MadDuck/Bed/Bed_BaseColor.png` | `textures/bed/Bed_BaseColor.png` · selective RGB finish | 2048² · BC7 |
| `Textures/MadDuck/Bed/Bed_Normal.png` | `textures/bed/Bed_Normal.png` | 2048² · BC5 |
| `Textures/MadDuck/Bed/Bed_URPMask.png` | `UE5_textures/bed/hospital_Bed_OcclusionRoughnessMetallic.tga` · channel repack | 2048² · BC7 |
| `Textures/MadDuck/SharedFurniture/Chairs_tables_1_BaseColor.png` | `textures/Chairs_table_1/Chairs_tables_1_BaseColor.png` · selective RGB finish | 4096² · BC7 |
| `Textures/MadDuck/SharedFurniture/Chairs_tables_1_Normal.png` | `textures/Chairs_table_1/Chairs_tables_1_Normal.png` | 4096² · BC5 |
| `Textures/MadDuck/SharedFurniture/Chairs_tables_1_URPMask.png` | `UE5_textures/Chairs_table_1/hospital_Chairs_tables_1_OcclusionRoughnessMetallic.tga` · channel repack | 4096² · BC7 |
| `Textures/MadDuck/IVPole/IV_pole_bag_Base_color.png` | `textures/Iv_pole/IV_pole_bag_Base_color.png` | 1024² · BC7 |
| `Textures/MadDuck/IVPole/IV_pole_bag_Normal.png` | `textures/Iv_pole/IV_pole_bag_Normal.png` | 1024² · BC5 |
| `Textures/MadDuck/IVPole/IV_pole_bag_URPMask.png` | `UE5_textures/iv_bag_holder/IV_Bag_holder_IV_pole_bag_OcclusionRoughnessMetallic.png` · channel repack | 1024² · BC7 |
| `Textures/MadDuck/IVBag/IV_Bag_IV_pole_bag_BaseColor.png` | `UE5_textures/iv_bag/IV_Bag_IV_pole_bag_BaseColor.png` · selective RGB finish | 2048² · BC7 |
| `Textures/MadDuck/IVBag/IV_Bag_IV_pole_bag_Normal.png` | `UE5_textures/iv_bag/IV_Bag_IV_pole_bag_Normal.png` | 2048² · BC5 |
| `Textures/MadDuck/IVBag/IV_Bag_IV_pole_bag_URPMask.png` | `UE5_textures/iv_bag/IV_Bag_IV_pole_bag_OcclusionRoughnessMetallic.png` · channel repack | 2048² · BC7 |
| `Textures/MadDuck/Wheelchair/Wheel_chair_BaseColor.png` | `textures/wheel_chair/Wheel_chair_BaseColor.png` · selective RGB finish | 2048² · BC7 |
| `Textures/MadDuck/Wheelchair/Wheel_chair_Normal.png` | `textures/wheel_chair/Wheel_chair_Normal.png` | 2048² · BC5 |
| `Textures/MadDuck/Wheelchair/Wheel_chair_URPMask.png` | `UE5_textures/wheel_chair/hospital_Wheel_chair_OcclusionRoughnessMetallic.tga` · channel repack | 2048² · BC7 |
| `Textures/MadDuck/ExitSign/Exit_sign_Base_color.png` | `textures/exit_sign/Exit_sign_Base_color.png` · selective RGB finish | 512² · BC7 |
| `Textures/MadDuck/ExitSign/Exit_sign_URPMask.png` | `UE5_textures/exit_sign/Exit_sign_Exit_sign_OcclusionRoughnessMetallic.png` · channel repack | 512² · BC7 |
| `Textures/ProjectAuthored/Magazine/Ward13_Magazine_BaseColor.png` | Original artwork, The Quiet Garden | 2048² · BC7 |

The six converted masks use **R metallic, G ambient occlusion, B zero, A 1 − roughness**. A 32 × 32 sample grid across each mask matched the source channels exactly, totaling 6,144 channel-pack sample positions. Each mask is assigned to both the Lit Metallic Map and Occlusion Map, with the material’s smoothness source set to Metallic Alpha.

Live inspection verified sRGB for base maps, linear mask data, Normal Map type for all five normals, and no height conversion or green-channel flip for the selected exports. All 18 textures use mipmaps, Clamp, trilinear filtering, anisotropy 4, and disabled runtime Read/Write. Desktop overrides use BC7 and BC5 with the chosen full resolutions. The IV bag uses the matched 2K alternate maps with input alpha. All 4,194,304 pre-compression alpha values in the updated bag PNG exactly match the source.

## Material assignments and finish

Original FBXs below are under `Assets/_Ward13/HospitalPack/Models/`. The table maps each target material for isolated review and future prefab assignment. The embedded slots on the original FBXs were left intact.

| Material path under Furnishing | Mapped source models | Surface | Smoothness / AO strength |
|---|---|---|---:|
| `Materials/MadDuck/MAT_HV2_Bed.mat` | `bed.fbx` | Opaque | 0.78 / 0.64 |
| `Materials/MadDuck/MAT_HV2_SharedFurniture.mat` | `bench.fbx`, `chair.fbx`, `table.fbx`, `cabinet_1.fbx`, `cabinet_2.fbx`, `cabinet_3.fbx` | Opaque | 0.76 / 0.60 |
| `Materials/MadDuck/MAT_HV2_IVPole.mat` | `IV_Bag_holder.fbx` | Opaque | 0.85 / 0.60 |
| `Materials/MadDuck/MAT_HV2_IVBag.mat` | `IV_Bag.fbx` | Transparent / Alpha | 0.76 / 0.06 |
| `Materials/MadDuck/MAT_HV2_Wheelchair.mat` | `wheel_chair.fbx` | Opaque | 0.77 / 0.62 |
| `Materials/MadDuck/MAT_HV2_ExitSign.mat` | `Exit_sign.fbx` | Opaque | 0.64 / 0.55 |
| `Materials/ProjectAuthored/MAT_HV2_Magazine.mat` | `Magazine1.fbx` | Opaque | 0.68 / 0.00 |

- The bed uses muted sage bedding with softened warm-neutral trim. The six shared furniture models retain one atlas and one material. Selected wood and upholstery regions shift to warm laminate and neutral sage while handles and other metal remain distinct. The wheelchair uses slate-green upholstery with neutral hardware. The IV pole retains its original color map and stainless response.
- The source IV bag had saturated red fluid artwork and very dark baked occlusion in that region. The project copy uses cool neutral liquid and a reduced AO multiplier. The transparent shell and tubing use the original alpha, including the opaque source fluid region. The material uses Lit’s Alpha mode with preserved specular lighting and depth write off.
- **The Quiet Garden** is an original fictional seasonal journal. The front and back use original editorial text and vector-style landscape artwork drawn into the measured UV charts. The front cover is readable close up on the source model. The source EXIT sign retains its original symbol and arrow. The project copy softens the upper housing finish. Hospital V2’s installed EXIT and Floor 02 signs were untouched.

## Isolated visual results

Rendered through the project’s actual PC URP pipeline in a temporary Unity preview scene. The two-light setup reproduced a neutral fluorescent-like key and soft fill without editing the hospital lighting. The gallery uses imported mesh transforms with temporary preview centering. It samples front, rear, side, three-quarter, approximately 4 m gameplay-distance, and close views for every model. This was a material review. In-scene furniture fit, placement and player-camera clearance belong to later checkpoints.

- [Before and after](Captures/Hospital_V2_722/01_Before_and_After.jpg) pairs the embedded source material and prepared material at equal camera angles.
- The all-model gallery is split into [bed and seating](Captures/Hospital_V2_722/02_Seating_and_Bed.jpg), [casework and IV pole](Captures/Hospital_V2_722/03_Casework_and_Pole.jpg), and [clinical equipment, magazine and signage](Captures/Hospital_V2_722/04_Clinical_and_Signage.jpg).
- [Close-up review](Captures/Hospital_V2_722/05_Detail_Review.jpg) shows both sides of the IV bag against contrast panels, the magazine cover, the chair fabric and the cabinet handles. The fluid line, transparent shell and thin tubing remained distinct in the sampled views. No obvious duplicate-surface flash or ordering reversal was visible in those stills. Sorting against other transparent scene props remains a placement-stage check.
- No pink materials or missing texture references were found. The bed rails, casework handles and wheelchair wheels render with their intended atlas regions. The close cabinet views show narrow original joints, with some contrast at drawer edges and a few small angular areas of the original UV. No atlas chart bleed was apparent at the reviewed distances. The magazine and the thinnest IV tubing naturally lose detail at approximately 4 m.

## 4K and 2K comparison

The [shared-atlas comparison](Captures/Hospital_V2_722/06_Atlas_4K_vs_2K.jpg) uses the same geometry, camera and materials. The 2K variant was a GPU-only temporary copy starting at mip 1 of the imported textures, with the same BC formats and remaining mip chain. All six models were compared at close range and approximately 4 m. At approximately 4 m, none of the foreground pixels in the six pairs differed by three or more in any 8-bit channel. At close range, the chair differed most, with mean absolute channel difference **7.84/255** and 73.0% of foreground pixels differing by at least three in one channel. The other five close views measured **0.47–0.75/255**. The imported atlas remains **4K**.

| Family | Texture count | Size | Estimated compressed mip-chain payload |
|---|---:|---:|---:|
| Bed | 3 | 2048² | 16.00 MiB |
| Shared furniture | 3 | 4096² | 64.00 MiB |
| IV pole | 3 | 1024² | 4.00 MiB |
| IV bag | 3 | 2048² | 16.00 MiB |
| Wheelchair | 3 | 2048² | 16.00 MiB |
| Magazine | 1 | 2048² | 5.33 MiB |
| EXIT sign | 2 | 512² | 0.67 MiB |
| **Total** | **18** | | **122.00 MiB** |

These estimates include every mip using 16-byte BC blocks. The 2K comparison corresponds to **16.00 MiB** for the shared family, saving **48.00 MiB** of fully resident payload. Unity’s Editor profiler query reported about 244.02 MiB for the 18 live texture objects on Intel UHD 620 / Direct3D 11. That query includes Editor accounting and is not a standalone GPU footprint measurement. No frame-time improvement is claimed. Retain 4K for close quality. Revisit mip streaming or a 2K quality-tier override if later profiling shows memory pressure.

## Final verification and remaining work

- A clean script compilation and domain reload completed in Unity 6000.6.2f1 with zero Console errors. Four existing `CS0618` warnings reappeared on the clean build in `HorrorAtmosphere.cs` and `Ward13HaleTestSetup.cs`. The final Console contained only those warnings.
- After the reload, Unity MCP validated the texture importers, material slots, render states and saved Edit Mode scene. The active scene contains zero dependencies on the new furnishing assets. The scene’s Git blob matches Phase 6.18, and Git shows no tracked changes to `Assets/`, `Packages/` or `ProjectSettings/`.
- Final prefab normalization, runtime colliders, actual furniture placement and in-scene lighting/sorting remain later work. **E16’s 0.77 m rail overhang and final mounting clearance** remain pending. Phase 7.2.3 requires explicit approval.
- The remaining branch work consists of the material assets, screenshots and documentation below. The Phase 7.1 plan, annotated SVG and recovered D5 requirements were already present as untracked review documents, and were preserved during this checkpoint.

## Complete file list

Documentation created in Phase 7.2.2 is this report. Existing documentation updated in this checkpoint is `DEVELOPMENT_PROGRESS.md`, `HOSPITAL_V2_PHASE_7_2_1_ASSET_RECOVERY.md` and `THIRD_PARTY_ASSETS.md`.

Capture files created are the six linked JPGs in [isolated visual results](#isolated-visual-results) and [comparison](#4k-and-2k-comparison).

<details>
<summary>64 new Unity files, including GUID metadata</summary>

```text
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Materials.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Materials/MadDuck.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Materials/MadDuck/MAT_HV2_Bed.mat
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Materials/MadDuck/MAT_HV2_Bed.mat.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Materials/MadDuck/MAT_HV2_ExitSign.mat
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Materials/MadDuck/MAT_HV2_ExitSign.mat.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Materials/MadDuck/MAT_HV2_IVBag.mat
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Materials/MadDuck/MAT_HV2_IVBag.mat.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Materials/MadDuck/MAT_HV2_IVPole.mat
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Materials/MadDuck/MAT_HV2_IVPole.mat.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Materials/MadDuck/MAT_HV2_SharedFurniture.mat
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Materials/MadDuck/MAT_HV2_SharedFurniture.mat.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Materials/MadDuck/MAT_HV2_Wheelchair.mat
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Materials/MadDuck/MAT_HV2_Wheelchair.mat.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Materials/ProjectAuthored.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Materials/ProjectAuthored/MAT_HV2_Magazine.mat
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Materials/ProjectAuthored/MAT_HV2_Magazine.mat.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/Bed.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/Bed/Bed_BaseColor.png
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/Bed/Bed_BaseColor.png.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/Bed/Bed_Normal.png
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/Bed/Bed_Normal.png.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/Bed/Bed_URPMask.png
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/Bed/Bed_URPMask.png.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/ExitSign.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/ExitSign/Exit_sign_Base_color.png
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/ExitSign/Exit_sign_Base_color.png.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/ExitSign/Exit_sign_URPMask.png
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/ExitSign/Exit_sign_URPMask.png.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/IVBag.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/IVBag/IV_Bag_IV_pole_bag_BaseColor.png
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/IVBag/IV_Bag_IV_pole_bag_BaseColor.png.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/IVBag/IV_Bag_IV_pole_bag_Normal.png
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/IVBag/IV_Bag_IV_pole_bag_Normal.png.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/IVBag/IV_Bag_IV_pole_bag_URPMask.png
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/IVBag/IV_Bag_IV_pole_bag_URPMask.png.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/IVPole.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/IVPole/IV_pole_bag_Base_color.png
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/IVPole/IV_pole_bag_Base_color.png.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/IVPole/IV_pole_bag_Normal.png
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/IVPole/IV_pole_bag_Normal.png.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/IVPole/IV_pole_bag_URPMask.png
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/IVPole/IV_pole_bag_URPMask.png.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/SharedFurniture.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/SharedFurniture/Chairs_tables_1_BaseColor.png
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/SharedFurniture/Chairs_tables_1_BaseColor.png.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/SharedFurniture/Chairs_tables_1_Normal.png
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/SharedFurniture/Chairs_tables_1_Normal.png.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/SharedFurniture/Chairs_tables_1_URPMask.png
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/SharedFurniture/Chairs_tables_1_URPMask.png.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/Wheelchair.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/Wheelchair/Wheel_chair_BaseColor.png
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/Wheelchair/Wheel_chair_BaseColor.png.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/Wheelchair/Wheel_chair_Normal.png
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/Wheelchair/Wheel_chair_Normal.png.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/Wheelchair/Wheel_chair_URPMask.png
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/MadDuck/Wheelchair/Wheel_chair_URPMask.png.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/ProjectAuthored.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/ProjectAuthored/Magazine.meta
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/ProjectAuthored/Magazine/Ward13_Magazine_BaseColor.png
Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Textures/ProjectAuthored/Magazine/Ward13_Magazine_BaseColor.png.meta
```

</details>

## Final material refinement after review

The interrupted pass had already created the clinical material, refined the chair, bag and housing, and rendered 40 preview frames. The working files and prior evidence were intact. The resumed pass completed the Cabinet 1 accent across both UV sections of its upper drawer and replaced the blood-type artwork with an original saline label. Only the affected cabinet and IV views were rerendered.

| Change | Assignment |
|---|---|
| New `Textures/MadDuck/SharedFurniture/Chairs_tables_1_Clinical_BaseColor.png` and `Materials/MadDuck/MAT_HV2_ClinicalCabinets.mat`, each with its Unity metadata | Cabinets 1 and 3, with Cabinet 2 compatibility. Intended for Patient Rooms 1 and 2, Emergency, Treatment, Examination and Nurse Station. |
| Existing `Materials/MadDuck/MAT_HV2_SharedFurniture.mat` | Retains warm laminate cabinet use in Consultation, Patient Lounge, Staff Area and Storage, and remains the bench, chair and table material. |
| Updated base textures `Textures/MadDuck/SharedFurniture/Chairs_tables_1_BaseColor.png`, `Textures/MadDuck/IVBag/IV_Bag_IV_pole_bag_BaseColor.png`, `Textures/MadDuck/ExitSign/Exit_sign_Base_color.png` | EXIT preview model, IV bag, and chair upholstery respectively. The bench, table and warm cabinet regions were protected. |
| Updated `Materials/MadDuck/MAT_HV2_IVBag.mat` | IV bag only. Smoothness 0.82, normal strength 0.50 and AO strength 0.035. Retains transparent queue 3000. |

Paths are relative to the same Furnishing root above. All other prior texture and material files, the six original screenshots and approved layout matched their starting hashes. Clinical masks came from rasterized imported cabinet triangles with protected regions for metallic hardware and other models. The accents cover Cabinet 1 and 3 upper drawer fronts and the Cabinet 2 upper cubby back. The two finishes share the original 4K normal and packed mask. Only the upholstery components on the chair use the softened pattern. The EXIT edit uses the independent housing component’s UVs and preserves the arrow and pictogram.

The original liquid chart had alpha 255 throughout and mean packed AO 3.2/255. The plastic chart already had alpha 89–255. The derivative assigns alpha 105/255 only to the liquid chart and its padding. Plastic, tubing and connectors retain their prior alpha. The label changes shell RGB only. The stripe behind the bag was visible through the saline in both orientations against dark, light and sage backgrounds. Tubing remained visible in the sampled close views, with less contrast at approximately four metres. Sorting in motion beside other transparent scene props still needs placement-stage verification.

The additional 4K BC7 color atlas uses an estimated **21.33 MiB** fully resident including mips. The library now contains **19 textures and eight materials**, estimated at **143.33 MiB** of compressed mip payload. Normal and mask textures were reused. The 2K quality-tier decision remains for Phase 7.2.6.

- [Cabinet 1–3 comparisons](Captures/Hospital_V2_722/07_Clinical_Cabinets.jpg)
- [IV bag, visitor chair and EXIT comparisons](Captures/Hospital_V2_722/08_Material_Refinements.jpg)
- [IV transparency, both sides on three backgrounds](Captures/Hospital_V2_722/09_IV_Transparency.jpg)
- [Combined final gallery](Captures/Hospital_V2_722/10_Final_Material_Gallery.jpg)

Unity verified the material and importer settings and found zero furnishing dependencies in the clean Hospital V2 scene. Preview scene counts returned to baseline. No source scripts changed. The last clean script build completed with four existing obsolete API warnings. The refinement Console also recorded MCP reconnect warnings and Unity services token-exchange failures. Git remains on `ward13_ai_development` at `483abbf`, with the refinement assets, review evidence and documentation uncommitted. The existing tracked Unity files match the checkpoint. Phase 7.2.3 awaits approval.
