# Phase 7.3.7B-R3 — Optimization review

Selected eight isolated opaque BC1 variants. Poster output is 1024 × 1024 in texture space and displayed at the original 0.55 × 0.39 m panel aspect. Screens use 1024 × 512 variants and their unchanged physical aspect and normalized UVs. The original poster PNGs, SVGs, workstation exports and story atlas remain intact. In the retained trial the only artwork material change is the isolated base texture reference.

| Comparable active texture objects | Before | Selected | Difference |
|---|---:|---:|---:|
| Three posters | 11,894,148 B RGBA32 | 2,099,976 B BC1 | −9,794,172 B |
| Five neutral screens | 9,588,680 B RGBA32 | 1,752,360 B BC1 | −7,836,320 B |
| Eight combined | 21,482,828 B | 3,852,336 B | −17,630,492 B (82.07%) |

These are the same-session Unity Editor texture-object allocations, not GPU residency or whole-scene memory. The historical B report quoted about 50.46 MiB for five baked signs, three posters and five screens, with larger per-object results for several recently imported assets. That historical sum is not the comparable active baseline for the table. See [per-texture actual imports and comparisons](HOSPITAL_V2_PHASE_7_3_7B_R3_OPTIMIZATION_MEASUREMENTS.csv).

On StandaloneWindows64 the baseline importer requested automatic compression, preserved NPOT dimensions, and had no Standalone override. The assets actually resolved to RGBA32. Resolution and override changed together in R3, so the exact independent reason for the prior fallback is unverified. POT opaque variants with explicit Standalone DXT1 do resolve to DXT1. sRGB, trilinear filtering and mipmaps remain enabled, and read/write remains off. The renders use the same 944 × 414, 60° camera and PC lighting/quality. Posters were sampled at 1.1 m front and 2.2 m at 18°. Screens were sampled at 0.95 m front and 1.35 m at 12°. The interior-pixel measurement is an appearance proxy and cannot establish legibility.

The 512 poster variants measured 175,704 B each but softened fine letter edges more in the close comparison. Retain 1024 for review. The shared 2048 × 1024 screen-atlas candidate measured 2,797,168 B immediately after import in the trial. It could replace five screen materials with one, at the cost of reduced per-screen horizontal sampling and potential contamination beyond the 16 px gutters at coarser mips. The matched close images showed softer fine text. Keep the individual BC1 screens for review, and treat the atlas measurement as a single Editor observation. Long moving-camera mip tests were not run. These rejected variants are excluded from active scene references.

The five pre-existing baked comparison signs are historical, inactive in the selected hybrid scene and unchanged. TMP remains on one existing Liberation Sans SDF font with shared font material, the bundled SIL OFL, and zero missing characters in the probe. No new font, atlas or fallback was required by the approved copy. Combining TMP renderers could alter hierarchy and rendering behavior without changing the measured workload here, so defer it. The scene group remains 31 roots, 143 objects excluding the parent, 112 renderers, 2,184 mesh triangles, seven distinct shared material references and no added colliders. The screen swap changes no renderer or material count.

## Measured fixed-camera comparison

Same copied scene and existing camera, staff-side Reception pose. Runtime material swaps changed the eight graphic textures only. After 45 warm-up frames, 60 frames were sampled per configuration. Hardware and Game View settings are below.

```text
Screen 944x414 FOV=60 Quality=PC Intel(R) UHD Graphics 620 16191MB
Baseline n=60
SetPass Calls Count 83.00
Triangles Count 337404.00
Draw Calls Count 0.00
Batches Count 0.00
Selected n=60
SetPass Calls Count 83.00
Triangles Count 337404.00
Draw Calls Count 0.00
Batches Count 0.00
```

Draw-call and batch counters returned zero on the visible scene and are unavailable. No valid CPU or GPU timing or standalone frame pacing was collected. Identical SetPass and triangle observations apply only to this sampled view. Texture memory residency, global batching gains and final standalone performance remain unverified.

[Matched renders](HOSPITAL_V2_PHASE_7_3_7B_R3_VISUAL_REVIEW.html) · [Hybrid register](HOSPITAL_V2_PHASE_7_3_7B_R3_HYBRID_REGISTER.csv)
