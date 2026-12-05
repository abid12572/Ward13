# Hospital V2 C8-R6.1 and R6.2 — Publication review

**Ready for project-lead review.** R5 passed all 17 consolidated checks for Abid, Areeba and Haider. This report records R6.1 acceptance reconciliation and R6.2 verification. R6.3 staging, commit and push await explicit authorization.

## Evidence chronology

- C1–C7 diagnostic measurements and the original 81-image archive remain historical evidence.
- M1–M7 were manual acceptance of the original configuration. The cabinet clearances and accessory support values come from the completed C8 measurements. C8 static validation passed 418 door poses. Automated regression completed three routes and 138 grounded checkpoints.
- R1 preserved the recovery evidence, R2.1 restored read-only MCP connectivity, and R3 passed post-cleanup integrity verification. R4 reconciled that history without repeating the tests.
- The [R5 acceptance record](HOSPITAL_V2_PHASE_7_3_6C8_HUMAN_ACCEPTANCE.md) records the project lead's consolidated post-correction pass. R6 ran read-only verification and did not repeat human, static clearance or automated gameplay tests.
- The [verbatim A2 approval](HOSPITAL_V2_PHASE_7_3_7A2_PROJECT_LEAD_APPROVAL.md) authorizes future controlled trials and preserves the separate implementation gate.

## Production integrity

| Check | R6.2 result |
|---|---|
| Git checkpoint | Active branch `ward13_ai_development`. Local HEAD and direct `git ls-remote origin refs/heads/ward13_ai_development` both returned `93eca90975e141e40516ee6ce93324072847a284`. The 7.3.6A checkpoint remains an ancestor. |
| Live Editor | Ward13 Unity 6000.6.2f1. `Assets/_Ward13/Scenes/VerticalSlice/Hospital_V2.unity` active, clean and saved in Edit Mode. Compilation and asset import idle. |
| Saved scene | Git blob `922b7dd36269aed3cc48ddd0c55971eee6407f6e` matches the accepted R3/R4 scene. The only production diff is six authorized `m_LocalPosition.z` overrides. No other scene, script, asset, package or setting diff exists. |
| Root and requirement coverage | Live: 133 connected furnishing roots, W3 overlap count zero, and 70 furnishing prefabs loaded without missing mesh, material or script references. The unchanged serialized poses establish preservation of the 127 unaffected roots relative to the pre-C8 checkpoint, and the unchanged scene structure and placement mapping retain all 128 scheduled requirements. |
| Cabinets | Live values C5 (18.5500, 0, 1.4355), P25 (−16.6000, 0, 12.5645), X4 (18.5600, 0, −6.5645), N4 (−7.3700, 0, −2.4500). Prefab connection and unit scale verified. Historical rear gaps were 12.0 mm for C5/P25/X4 and 126.5 mm for N4. |
| X4 accessories | Live relative XYZ and yaw match the approved records: blood pressure monitor (−0.2800, 0.7116, 0.0100), 0°; stethoscope (0.0900, 0.7116, 0.0500), 12°; pulse oximeter (0.3200, 0.7116, −0.0500), 0°. Saved diff confirms world-Z translations of −0.3645 m, preserving hierarchy. Prefab connections and unit scales verified live. Support was previously measured and accepted in R5. |
| Cleanup and navigation | Zero missing scene scripts, no live harness name matches and no serialized additions for temporary trial objects, cameras, lights or components. The unchanged R3-clean scene confirms cleanup persists. Live NavMesh triangulation returned zero, and saved `m_NavMeshData` is null. |
| Console | Fresh R6 query returned zero errors and warnings. Two Hale CS0618 deprecations and four MCP WebSocket transport warnings remain historical at R4. No new warnings returned. R6 did not clear the Console. |
| Source assets | 11 original GLB hashes and four original 4K PNG hashes matched. All four shared atlases loaded at 2048² with 2048 max import size. |
| Rollback | `Library/Ward13_736C8/Hospital_V2.pre-C8.unity` still hashes to `fd4847330dbb183e0f07df68aa9716d0ca204afc`. It remains excluded from publication. |

## Evidence and file size review

All 195 standalone evidence PNGs across the four folders decoded. The 182 PNG entries across three ZIPs matched their corresponding files by SHA-256. A1 and A2 archives also contain their evidence indexes. Existing captures and archives are byte-identical to their R4 baseline. The three ZIPs are retained in the proposed checkpoint because the review reports link to them. They duplicate the standalone gallery images in part. No individual new evidence file approaches the 100 MiB GitHub file limit.

| Evidence set | Standalone PNGs | Folder bytes | Linked ZIP PNGs | ZIP bytes |
|---|---:|---:|---:|---:|
| C1–C7 | 81 | 61,230,814 | 81 | 61,257,196 |
| C8 | 47 | 36,201,014 | — | — |
| A1 | 61 | 37,201,611 | 61 | 37,213,561 |
| A2 | 6 | 3,061,533 | 40, including 34 A1 references | 25,654,233 |

Total proposed evidence payload is approximately 250 MiB on disk, including the linked review archives. Exact Git transfer size is unmeasured. Keep the ZIPs and corresponding gallery files together. None requires LFS solely by individual file size.

## Proposed publication

The [exact staging manifest](HOSPITAL_V2_PHASE_7_3_6C8_R6_STAGING_MANIFEST.csv) lists every proposed path individually in categories A–D and lists category E exclusions. It covers **239 proposed files**. Stage only the reviewed exact paths after R6.3 approval. Inspect the staged path set and staged diff against this manifest before committing. Exclude raw/local diagnostic exports, harnesses, Library backup, machine settings and caches. Check the direct remote again before publishing.

Recommend **one atomic checkpoint** so the C8 recovery report's links to A1/A2 and the environmental audits' links to C8 and shared mapping all resolve as soon as the checkpoint is published. Preserve subsystem traceability with the A–D manifest categories and a commit body listing the six scene overrides, 17 R5 confirmations, evidence archives and separate environmental approval. Suggested commit subject:

```text
Complete Hospital V2 Phase 7.3.6C cabinet validation and environmental audits
```

The index is empty, `git diff --check` passed with existing line-ending advice, and no changes were staged, committed or pushed. Final character camera revalidation, navigation scope, and standalone performance and visual validation remain deferred. Environmental trials and implementation require their separate phase authorization.
