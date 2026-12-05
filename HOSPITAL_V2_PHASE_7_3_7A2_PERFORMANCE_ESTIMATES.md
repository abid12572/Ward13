# Phase 7.3.7A2 — Incremental performance estimates

Target development hardware is an eighth-generation Intel Core i5, Intel UHD 620 and 16 GB RAM. The previously documented 256 GB SSD was not independently remeasured. No Play Mode or standalone timing run was performed.

| Option | Optional roots | Triangles | Renderers | Maximum shadow-eligible renderers from reuse | Floor instances requiring collider review |
|---|---:|---:|---:|---:|---:|
| A | 5 | 2804 | 17 | 12 | 3 |
| B | 13 | 8648 | 39 | 25 | 7 |
| C | 24 | 29176 | 73 | 49 | 13 |
| Common 13 room IDs | 13 | ≤1,300 | ≤26 | 0 proposed | 0 |
| G1 refresh | 0 | Replaces current 94-triangle mesh if resized | Existing 2 or limit to 2 | 0 | 0 |

Production prefab statistics come from the [expanded asset register](HOSPITAL_V2_PHASE_7_3_7A2_EXPANDED_ASSET_REGISTER.csv) and approved prefab inventory. Poster and rail increments use ceilings of 100 triangles/two renderers and 400 triangles/two renderers respectively. Counting A/B/C plus room IDs gives 18/26/37 new roots, including each rail only if approved. Preserve existing shadows pending authorized profiling. Proposed posters, room plates and rail should require no new shadows or transparent rendering. The floor collider count is an estimate of roots to review, and excludes wall accessories. Retain existing supported prefab collider shapes where appropriate. Additional C projections, wheelchair and service clearances need particular review.

Reuse uses existing material instances, meshes and textures. Proposed plates/posters may share up to two opaque material variants and one shared graphics dependency, with one optional shared font material and texture in the SDF option. Rail can reuse an existing matte material. A shared 1024² BC7 atlas with mipmaps is about 1.33 MiB, or 5.33 MiB uncompressed RGBA32. A 512² R8 SDF with mipmaps is about 0.33 MiB. Only count these payloads if assets use new textures and import formats are confirmed. Actual GPU residency is unmeasured. Reused textures could become resident in more views without adding dependencies. Respect four existing 2048 caps and keep original sources.

Repeated planter, bench and bin assets can share material slots and meshes. Count renderers separately from draw calls. SRP batching depends on compatible shader variants and material state. Do not assume occlusion gains. Avoid making movable elevator leaves static occluders. Their two existing renderers and colliders move during approved operation and require a separate motion/collision profile. Proposed controller adds one synchronized state driver plus call and exit interaction surfaces, with no geometry duplication. Test static occlusion assumptions, visibility around piers, SRP batches and GPU/CPU shadow cost in the approved standalone phase.
