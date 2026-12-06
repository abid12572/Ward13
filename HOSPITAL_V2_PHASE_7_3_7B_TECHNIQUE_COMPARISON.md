# Phase 7.3.7B — TMP SDF versus baked graphics

**Recommendation for review: hybrid.** Keep SDF for room IDs and important changing text, use baked original art for the posters and workstations, and consider a tightly shared atlas for stable small boards after compression and readability trials. Keep the retained architecture signs in their existing technique.

Five examples span short `Stairwell`, long `Patient Room 1`, G5 Treatment/Lifts, the G1 directory and G7 Emergency. For each comparison, the identical SDF panel was rendered orthographically into the baked face. Both panels then occupied the same test pose and physical envelope in the copied hospital. The baked variant uses the same backing plus one mapped quad. Source capture includes the full title, secondary copy, plate palette and accent. The test was at 944 × 414, 60° vertical FOV, PC quality, the existing PC URP asset at render scale 1, same environment and unchanged light settings. A separate B2 pair reused the exact production gameplay camera pose at the G1 approach, 5.813 m from the directory centre. These are camera-to-panel distances.

The [comparison measurements](HOSPITAL_V2_PHASE_7_3_7B_COMPARISON_MEASUREMENTS.csv) count pixels in an interior plate region with all three RGB channels at least 150. The threshold is an image signal proxy, not a readability score. All 50 controlled images have the same camera conditions within each pair. At 2 m the primary words look similar and typography is clear. At 4 m, differences vary with the line weight and framing; G1 and G5 retain more interior text signal with SDF. At 6–8 m, fine lines on the baked panels weaken sooner in these samples. The 32° sample adds oblique context at 4 m. Test full-scale human gameplay legibility before approving a material or resizing any panel.

| Example | Bright pixels at 4 m, SDF / baked | Bright pixels at 8 m, SDF / baked |
|---|---:|---:|
| A2-ID-D08 | 71 / 74 | 18 / 18 |
| A2-ID-D02 | 108 / 113 | 36 / 21 |
| G5 | 152 / 111 | 63 / 21 |
| G1 | 321 / 267 | 102 / 32 |
| G7 | 127 / 101 | 52 / 11 |

SDF permits copy changes, has no additional per-sign texture, and gains batching opportunities through the shared font material. The tested construction has one renderer per text line plus plate/accent renderers. Baked variants have two renderers total and unchanged copy needs raster export again. Each baked trial used a separate 1024-wide NPOT texture with clamp, trilinear filtering, mipmaps, sRGB and the requested high-quality compression. Unity resolved these to RGBA32 in this PC Editor test. The comparison therefore does not establish the effect of final block compression, or a verified shared atlas budget. Total measured texture object size for the five baked examples was about 9.49 MiB. The gameplay G1 sample showed the same SetPass count across all three formats and lower triangle count for baked. See [performance](#measured-editor-runtime) and the [gallery](HOSPITAL_V2_PHASE_7_3_7B_VISUAL_REVIEW.html#comparison).

## Measured Editor runtime

The same fixed camera pose in the isolated scene was held for the existing G1, the SDF prototype and the baked prototype. Each had 45 warm-up player frames and 60 sampled frames. This was a comparable single-sign swap and did not compare the entire furnished scene against production. The production camera had generated the pose during the Abid trial. For the counter sample, it was then held fixed.

```text
Screen=944x414 quality=PC GPU=Intel(R) UHD Graphics 620 RAM=16191MB
Existing G1, n=60
Draw Calls Count: 0.00 min=0 max=0
SetPass Calls Count: 81.00 min=81 max=81
Triangles Count: 335996.00 min=335996 max=335996
Batches Count: 0.00 min=0 max=0
SDF G1, n=60
Draw Calls Count: 0.00 min=0 max=0
SetPass Calls Count: 81.00 min=81 max=81
Triangles Count: 336012.00 min=336012 max=336012
Batches Count: 0.00 min=0 max=0
Baked G1, n=60
Draw Calls Count: 0.00 min=0 max=0
SetPass Calls Count: 81.00 min=81 max=81
Triangles Count: 335836.00 min=335836 max=335836
Batches Count: 0.00 min=0 max=0
```

The draw-call and batch counters returned zero on this visibly rendered scene and are treated as unavailable. No CPU/GPU frame-time result was collected. SetPass and triangle counts are Editor runtime counters for this view, not standalone performance results.

## Asset cost and deferred optimization

The active prototype scene group has 31 roots, 143 GameObjects excluding its parent, 112 renderers, 2,184 mesh triangles including generated TMP text and zero colliders. G4's directional cross accounts for two small backing elements. Up to nine renderers occur on one board. These are gross group counts, before subtracting disabled existing boards. The five workstation variants are material/mesh overrides on existing screen renderers in the trial copy.

Measured imported object allocations below are Unity Profiler object sizes. They include Editor overhead where applicable and cannot establish GPU residency. Unity imported the 1100 × 780 poster exports at 1024 × 726. Four production atlas caps and files were unaffected.

```text
Baked_A2-ID-D02 1024x241 RGBA32 mips=11 bytes=1315612
Baked_A2-ID-D08 1024x293 RGBA32 mips=11 bytes=1599356
Baked_G1 1024x524 RGBA32 mips=11 bytes=2862156
Baked_G5 1024x388 RGBA32 mips=11 bytes=2119580
Baked_G7 1024x376 RGBA32 mips=11 bytes=2054076
P1 1024x726 RGBA32 mips=11 bytes=7928504
P2 1024x726 RGBA32 mips=11 bytes=7928504
P3 1024x726 RGBA32 mips=11 bytes=7928504
Screen_1 832x432 RGBA32 mips=10 bytes=3834544
Screen_2 832x432 RGBA32 mips=10 bytes=3834544
Screen_3 832x432 RGBA32 mips=10 bytes=3834544
Screen_4 832x432 RGBA32 mips=10 bytes=3834544
Screen_5 832x432 RGBA32 mips=10 bytes=3834544
```

For a later production pass, compare a mipmapped POT sign atlas with guttered regions and compressed size budgets at 2–8 m. Test shared baked materials and merged SDF detail text before committing renderer counts. Reduce poster and workstation texture costs with shared atlases or appropriately block-aligned source dimensions. Preserve all original art. Do not trade legibility for a nominal import setting. Standalone frame pacing, actual GPU residency, shadows, occlusion, contact depth and the Patient Wing timing investigation remain assigned to Phase 7.3.6D.
