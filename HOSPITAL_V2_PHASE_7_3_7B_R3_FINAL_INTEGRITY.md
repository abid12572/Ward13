# Phase 7.3.7B-R3 — Production integrity and cleanup

| Check | Result |
|---|---|
| Git checkpoint | `ward13_ai_development`, local and directly queried remote `cbfbe283443e4a467c5b31ab64c760135c466267` before and after R3. Index empty. |
| Production scene | Active saved `Assets/_Ward13/Scenes/VerticalSlice/Hospital_V2.unity` in Ward13 Unity 6000.6.2f1 Edit Mode. Compilation and importing idle. MCP responded after cleanup. |
| Git scene blob | `922b7dd36269aed3cc48ddd0c55971eee6407f6e` before and after, matches published HEAD. |
| Scene file SHA-256 | `946F101EF8659F44444DF1628DDDEE3EACE2D5D3A352760D9A721E6209D9EDEC` before and after. |
| Production references | 133 connected furnishing roots, 70 valid prefabs, zero missing scene scripts and W3 clear. The unchanged scene and mapping preserve all 128 requirements and 127 unaffected poses. |
| Cabinet corrections | C5 (18.5500, 0, 1.4355), P25 (−16.6000, 0, 12.5645), X4 (18.5600, 0, −6.5645) and unchanged N4 (−7.3700, 0, −2.4500). All three X4 accessory centres, relative rotations, scales and prefab connections matched. |
| Navigation | Zero active triangles. Saved NavMesh data reference null. |
| Production assets | 11 original GLBs, four original PNGs and workstation source hash matched. Four production atlas caps remain 2048. No production scene, script, asset, Build Profile or package changes. |
| Original story artwork SHA-256 | `DFA55D818E0E350F699C8839F2615BF0F9378B559915D48BB7449B8D6D564353`. |
| Prototype provenance | Verified 149-file rollback copy with hashes, in `Library/Ward13_737BR3/Baseline`. Comparing the original manifest, only eight prototype material files and the copied scene changed. The copied scene diff is one serialized spawner enabled flag. All original approved PNG and SVG sources and all 139 canonical screenshot hashes matched. |
| R3 assets | Added the Editor-only launcher, a prototype texture subfolder with 12 derived BC1 candidates (8 selected, 4 inactive), its Unity metadata, and 51 validated captures. |
| Console | Fresh final MCP query returned zero warnings/errors. Intermediate refresh returned the two historical Hale CS0618 warnings. Initial launcher debugging saw the prior no-character behavior and an early unbound-camera diagnostic. The corrected final launches produced usable controllers. The phase did not clear the Console. |

Exited Play Mode after diagnostic runs and reopened production. The initialized test selection restored to its prior value after each stable Edit Mode transition. The testing sentinel was removed at cleanup, restoring the prior empty selection. No temporary scripts or components remain on production objects. Test callbacks, virtual input devices and transient material instances were torn down. The only new script is the intended Editor-only launcher. Local rollback, telemetry and the original R1 review export remain excluded in Library. No stage, commit or push occurred.
