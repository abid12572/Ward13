# Phase 7.3.7A2 — Workstation story exposure

Read-only inspection resolved **five powered-on workstation instances** to the same screen geometry and atlas region (first UV 0.248, 0.877). The A1 atlas inspection identified “WARD 13 HEALTH / INTERNAL USE” text in that region. Each screen face is approximately 0.416 × 0.216 m. A sixth installed workstation, N1.PC2, is the Off prefab and does not use the active graphic.

| Scene placement | World screen centre m | Mesh face | 2, 4 and 6 m face-normal eye samples at Y1.50 | Public exposure assessment |
|---|---|---|---|---|
| R1.PC1 | (−3.708, 1.050, −16.250) | West | Clear at 2 m, Emergency_East_01 blocks at 4/6 m | Faces staff side. Public lobby east of counter sees the back in normal direct approach. Staff-side access is capable of exposing it. |
| R1.PC2 | (−3.708, 1.050, −14.750) | West | Clear at 2 m, Emergency_East_02 blocks at 4/6 m | Same staff-side exposure. |
| N1.PC1 | (−3.448, 1.050, −2.140) | West | Clear at 2/4 m, Nurse_West_01 blocks at 6 m | A1 Nurse Station corridor view documents the existing workstation in context. Direct corridor is east, reverse or side angles and actual text readability require camera testing. |
| C1.PC | (15.650, 1.050, 7.128) | North | Consultation_North_03 blocks 2/4 m, D08 at sampled 6 m | In-room chair/approach risk. No demonstrated public corridor sightline. |
| X2.PC | (15.700, 1.050, −5.882) | North | Clear at 2/4/6 m in static face-normal tests | Highest open-axis exposure in Examination. These samples do not prove a public route or readable text. |
| N1.PC2 | (−3.470, 0.750, −1.310) root | West-facing assembly | Off variant | No active source graphic in this variant. |

A clear geometry ray establishes a potential sightline. It cannot establish an accessible camera pose, rendered legibility, collider-free movement, or exposure from every public approach. The confirmed finding is production use of a story-sensitive graphic and its normal orientation. Public gameplay readability remains unverified. The close-up and A1 scenes in the [visual gallery](HOSPITAL_V2_PHASE_7_3_7A2_VISUAL_REVIEW.html) show viewing context only.

Shared assets:
- [Powered-on prefab](Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Custom/Prefabs/PF_HV2_Workstation_On.prefab) and [off variant](Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Custom/Prefabs/PF_HV2_Workstation_Off.prefab).
- [MAT_HV2_FictionalGraphics](Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Custom/Materials/MAT_HV2_FictionalGraphics.mat) and [T_HV2_CustomGraphics](Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/Custom/Textures/T_HV2_CustomGraphics.png). The atlas and material are also live on signage, fire plaques, patient files and carton art. Changing the shared source could affect unrelated assets.

Recommend a separate approved neutral workstation variant using fictional appointment or patient-management graphics. Use the existing off state where ambient active display is unnecessary. Preserve the source material and the original story-related atlas. Keep Ward 13 wording restricted to the approved story cues. Before acceptance, check all five from both normal and legitimate off-axis player camera positions, including the staff-side access and the Examination room. No texture, workstation or story change was made.
