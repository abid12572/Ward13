# Hospital V2 — Phase 7.2.4D.3.1 material and texture plan

Approved planning direction. Shared clinical materials and original fictional artwork are approved. The budgets remain estimates. Retain the existing 4K atlas until Phase 7.2.6 review.

Planning only. Inventoried GLB JSON directly from all eleven checksum-verified originals. All source images are embedded. No GLB references an external texture. Prior isolated previews recalculated normals and used neutral flat colors to document geometry. Compare source finishes on isolated diagnostic copies during authorized D.3.3.

## Verified inventory and proposed preparation

| Source | Current texture and shader data | Proposed URP direction and nominal texture budget | Decoded source MiB → proposed BC mip MiB |
| --- | --- | --- | --- |
| D03-C01 | Six 256² images. Brushed steel, vinyl and crepe base/normal pairs. Opaque. | Archive reference only. Project-owned clinical finishes for the custom couch in 7.2.5. | 2.00 → excluded |
| D04-C01 | Eight untextured PBR definitions. | Rejected. Keep source archived. | 0 → excluded |
| D04-C02 | Twelve untextured PBR definitions and no UV0. | URP/Lit opaque shared metal/polymer/rubber palette. Start with factors, allow one shared 512² detail map only if needed. | 0 → ≤0.33 |
| D06-C01 | Fourteen 2048² JPEGs, mainly base colors and normals. ABS shares a normal. Printed controls/screen and blue light have emission. | One shared head finish. Trial 1024² base, 1024² normal and 1024² fictional screen atlas with three static states. Neutral off-white/grey housing, dark bezel and controlled emission. | 298.67 → ≤4.00 |
| D10-C01 | Nine flat PBR definitions, no bitmap, UV0 or emission. | URP/Lit opaque polymer, fabric cuff and tubing. Share up to one 512² fictional display atlas with D10-C03. | 0 → ≤0.33 across D10 |
| D10-C02 | Five flat PBR definitions, no bitmap or UV0. | Shared steel and dark tubing. Differentiate metal, pad and diaphragm with factors. | 0 → 0 incremental |
| D10-C03 | Seven flat PBR definitions, no bitmap or UV0. | Shared polymer/silicone. Keep clean clamshell highlights and use D10 display atlas where needed. | 0 → 0 incremental |
| D02-C02 | Six 256² frame, pillow/sheet and vinyl base/normal images. One 1024² alpha-mask stock label atlas. | Distinct frame metal, clean fabric/vinyl and rubber. Trial one 1024² base and one 1024² normal, or retain 256² tileables if atlasing compromises seams. Use original shared fictional labels. | 7.33 → ≤2.67 excluding shared decals |
| D05-C01 | Two 1024² images, stock emissive screen and masked labels. Five primitives use blended blue plastic. | Preserve emergency red and restrained highlights. Use original static 1024² defibrillator screen atlas and shared 1024² medical labels with stretcher and extinguisher. Prefer opaque accessories where feasible. | 10.67 → ≤2.67 incl shared decals |
| D07-C01 | Nine 2048² base color images, one per material, and blended gauge glass. No normal or ORM maps. | Compare 512² base/data pair against 1024² pair. Keep painted cylinder, carrier, brass regulator and rubber distinctly readable. Limit transparency to gauge glass if essential. | 192.00 → 0.67–2.67 |
| D09-C01 | One 256² gauge base image. Six opaque material definitions. | Shared emergency red and dark hardware, opaque bracket. Original 256² gauge and shared fictional decal if needed. | 0.33 → ≤0.083 plus shared decals |

MiB use full mips and 4 B/pixel RGBA32 for conservative decoded source estimates. Prepared examples assume 8 bits/pixel BC7 color/alpha or packed data and BC5 normals on supported desktop targets. Reference sources are excluded. Proposed sets total approximately **10.75–12.75 MiB** when optional maps are included and shared maps counted once. GPU residency, support, alpha edges and streaming remain unmeasured. Compare actual texture memory later on UHD 620/8 GB.

## Source material assignments

Each count is the number of GLB primitives referring to that source material. Image indices refer to the array listed for each source. Untextured assignments use factors. No source samples metallic-roughness or occlusion maps. Source metallic/roughness factors still vary per material.

### D03-C01

Images: 0: brushed 256×256, 1: brushed_normal 256×256, 2: vinylteal 256×256, 3: vinylteal_normal 256×256, 4: crepe 256×256, 5: crepe_normal 256×256.

- Plastic_Light · 1 primitive(s) · factors only · OPAQUE
- Steel_Brushed · 2 primitive(s) · normalTexture→1, baseColorTexture→0 · OPAQUE
- Rubber · 1 primitive(s) · factors only · OPAQUE
- Vinyl_Teal · 2 primitive(s) · normalTexture→3, baseColorTexture→2 · OPAQUE
- Paper_Sheet · 2 primitive(s) · normalTexture→5, baseColorTexture→4 · OPAQUE
- Paper_Roll · 1 primitive(s) · normalTexture→5, baseColorTexture→4 · OPAQUE

### D04-C01

Images: none.

- lower-shelf · 1 primitive(s) · factors only · OPAQUE
- top-tray · 1 primitive(s) · factors only · OPAQUE
- tray-lip · 1 primitive(s) · factors only · OPAQUE
- upright--160 · 1 primitive(s) · factors only · OPAQUE
- wheel--160 · 1 primitive(s) · factors only · OPAQUE
- upright-160 · 1 primitive(s) · factors only · OPAQUE
- wheel-160 · 1 primitive(s) · factors only · OPAQUE
- handle · 1 primitive(s) · factors only · OPAQUE

### D04-C02

Images: none.

- shelf-0 · 1 primitive(s) · factors only · OPAQUE
- lip-0 · 1 primitive(s) · factors only · OPAQUE
- shelf-1 · 1 primitive(s) · factors only · OPAQUE
- lip-1 · 1 primitive(s) · factors only · OPAQUE
- post--185--125 · 1 primitive(s) · factors only · OPAQUE
- wheel--185--125 · 1 primitive(s) · factors only · OPAQUE
- post--185-125 · 1 primitive(s) · factors only · OPAQUE
- wheel--185-125 · 1 primitive(s) · factors only · OPAQUE
- post-185--125 · 1 primitive(s) · factors only · OPAQUE
- wheel-185--125 · 1 primitive(s) · factors only · OPAQUE
- post-185-125 · 1 primitive(s) · factors only · OPAQUE
- wheel-185-125 · 1 primitive(s) · factors only · OPAQUE

### D06-C01

Images: 0: md202_col_3c8ce6_matte 2048×2048, 1: md202_n_plastic 2048×2048, 2: md202_col_3e4046_plastic 2048×2048, 3: md202_col_26272a_plastic 2048×2048, 4: md202_panels 2048×2048, 5: md202_n_rubber 2048×2048, 6: md202_col_242527_rubber 2048×2048, 7: md202_col_b01c1a_plastic 2048×2048, 8: md202_col_787c82_plastic 2048×2048, 9: md202_col_288c46_plastic 2048×2048, 10: md202_col_b0b4b8_plastic 2048×2048, 11: md202_col_1c5696_plastic 2048×2048, 12: md202_col_b0b4b8_satin 2048×2048, 13: md202_col_383a3e_satin 2048×2048.

- Blue ambient light strip · 1 primitive(s) · emissiveTexture→0, baseColorTexture→0 · OPAQUE · emissive factor 1/1/1 · emissive strength extension {"emissiveStrength":2}
- Dark grey ABS · 2 primitive(s) · normalTexture→1, baseColorTexture→2 · OPAQUE
- Black moulded plastic · 3 primitive(s) · normalTexture→1, baseColorTexture→3 · OPAQUE
- Printed displays and control panels · 1 primitive(s) · emissiveTexture→4, baseColorTexture→4 · OPAQUE · emissive factor 0.8/0.8/0.8
- Black rubber · 1 primitive(s) · normalTexture→5, baseColorTexture→6 · OPAQUE
- Red plastic · 2 primitive(s) · normalTexture→1, baseColorTexture→7 · OPAQUE
- Grey ABS · 3 primitive(s) · normalTexture→1, baseColorTexture→8 · OPAQUE
- Green plastic · 1 primitive(s) · baseColorTexture→9 · OPAQUE
- Light grey ABS housing · 1 primitive(s) · normalTexture→1, baseColorTexture→10 · OPAQUE
- Medical blue ABS · 2 primitive(s) · normalTexture→1, baseColorTexture→11 · OPAQUE
- Light grey cable jacket · 1 primitive(s) · baseColorTexture→12 · OPAQUE
- Dark grey cable jacket · 1 primitive(s) · baseColorTexture→13 · OPAQUE

### D10-C01

Images: none.

- monitor · 1 primitive(s) · factors only · OPAQUE
- foot-left · 1 primitive(s) · factors only · OPAQUE
- foot-right · 1 primitive(s) · factors only · OPAQUE
- screen · 1 primitive(s) · factors only · OPAQUE
- button--34 · 1 primitive(s) · factors only · OPAQUE
- button-0 · 1 primitive(s) · factors only · OPAQUE
- button-34 · 1 primitive(s) · factors only · OPAQUE
- cuff · 1 primitive(s) · factors only · OPAQUE
- tube · 1 primitive(s) · factors only · OPAQUE

### D10-C02

Images: none.

- tubing · 1 primitive(s) · factors only · OPAQUE
- earpiece-left · 1 primitive(s) · factors only · OPAQUE
- earpiece-right · 1 primitive(s) · factors only · OPAQUE
- chestpiece · 1 primitive(s) · factors only · OPAQUE
- diaphragm · 1 primitive(s) · factors only · OPAQUE

### D10-C03

Images: none.

- lower-jaw · 1 primitive(s) · factors only · OPAQUE
- upper-jaw · 1 primitive(s) · factors only · OPAQUE
- hinge · 1 primitive(s) · factors only · OPAQUE
- display · 1 primitive(s) · factors only · OPAQUE
- button · 1 primitive(s) · factors only · OPAQUE
- finger-pad-lower · 1 primitive(s) · factors only · OPAQUE
- finger-pad-upper · 1 primitive(s) · factors only · OPAQUE

### D02-C02

Images: 0: frame 256×256, 1: frame_normal 256×256, 2: sheet 256×256, 3: sheet_normal 256×256, 4: vinyl 256×256, 5: vinyl_normal 256×256, 6: labels 1024×1024.

- Plastic_Light · 2 primitive(s) · factors only · OPAQUE
- Plastic_Grey · 3 primitive(s) · factors only · OPAQUE
- Plastic_Black · 1 primitive(s) · factors only · OPAQUE
- Plastic_Red · 3 primitive(s) · factors only · OPAQUE
- Plastic_Green · 1 primitive(s) · factors only · OPAQUE
- Frame · 1 primitive(s) · normalTexture→1, baseColorTexture→0 · OPAQUE
- Steel · 2 primitive(s) · factors only · OPAQUE
- Chrome · 3 primitive(s) · factors only · OPAQUE
- Brass · 1 primitive(s) · factors only · OPAQUE
- Cyl_White · 1 primitive(s) · factors only · OPAQUE
- Cyl_Black · 1 primitive(s) · factors only · OPAQUE
- Tyre · 1 primitive(s) · factors only · OPAQUE
- Rubber · 1 primitive(s) · factors only · OPAQUE
- Pillow · 1 primitive(s) · normalTexture→3, baseColorTexture→2 · OPAQUE
- Vinyl_Blue · 2 primitive(s) · normalTexture→5, baseColorTexture→4 · OPAQUE
- Strap · 1 primitive(s) · factors only · OPAQUE
- Labels · 1 primitive(s) · baseColorTexture→6 · MASK

### D05-C01

Images: 0: screens 1024×1024, 1: labels 1024×1024.

- Plastic_White · 1 primitive(s) · factors only · OPAQUE
- Plastic_Light · 7 primitive(s) · factors only · OPAQUE
- Plastic_Grey · 2 primitive(s) · factors only · OPAQUE
- Plastic_Black · 1 primitive(s) · factors only · OPAQUE
- Plastic_Red · 2 primitive(s) · factors only · OPAQUE
- Plastic_Green · 1 primitive(s) · factors only · OPAQUE
- Plastic_Yellow · 2 primitive(s) · factors only · OPAQUE
- Plastic_Blue_Clear · 5 primitive(s) · factors only · BLEND
- Paint_Red · 6 primitive(s) · factors only · OPAQUE
- Steel · 1 primitive(s) · factors only · OPAQUE
- Chrome · 1 primitive(s) · factors only · OPAQUE
- Alu · 6 primitive(s) · factors only · OPAQUE
- Brass · 1 primitive(s) · factors only · OPAQUE
- Cyl_White · 1 primitive(s) · factors only · OPAQUE
- Cyl_Black · 1 primitive(s) · factors only · OPAQUE
- Tyre · 1 primitive(s) · factors only · OPAQUE
- Dark · 1 primitive(s) · factors only · OPAQUE
- Screen_Frame · 1 primitive(s) · factors only · OPAQUE
- Screens · 1 primitive(s) · emissiveTexture→0, baseColorTexture→0 · OPAQUE · emissive factor 1/1/1
- Labels · 7 primitive(s) · baseColorTexture→1 · MASK
- Cable_Black · 1 primitive(s) · factors only · OPAQUE

### D07-C01

Images: 0: af8f60ba22a145ed 2048×2048, 1: b6de8289f77e2f10 2048×2048, 2: 63a8ff709fb7dbd5 2048×2048, 3: 17911feec07fe2c2 2048×2048, 4: e25639f19db53eb3 2048×2048, 5: 49e02327e30d1fef 2048×2048, 6: 51804431ac0c0b80 2048×2048, 7: 74c456342c6bb7c5 2048×2048, 8: 5a145fbedb0efea2 2048×2048.

- Chrome-plated steel · 3 primitive(s) · baseColorTexture→0 · OPAQUE
- Cart frame, green paint · 2 primitive(s) · baseColorTexture→1 · OPAQUE
- Cylinder body, black paint · 1 primitive(s) · baseColorTexture→2 · OPAQUE
- Cylinder shoulder, white (oxygen colour code) · 1 primitive(s) · baseColorTexture→3 · OPAQUE
- Gauge face, plain white · 1 primitive(s) · baseColorTexture→4 · OPAQUE
- Gauge glass (alpha-blended) · 1 primitive(s) · baseColorTexture→5 · BLEND
- Black plastic · 2 primitive(s) · baseColorTexture→6 · OPAQUE
- Valve and regulator, brass · 1 primitive(s) · baseColorTexture→7 · OPAQUE
- Rubber wheels · 2 primitive(s) · baseColorTexture→8 · OPAQUE

### D09-C01

Images: 0: gauge 256×256.

- Black · 1 primitive(s) · factors only · OPAQUE
- Red · 1 primitive(s) · factors only · OPAQUE
- Red_Plastic · 1 primitive(s) · factors only · OPAQUE
- Steel · 1 primitive(s) · factors only · OPAQUE
- Gauge · 1 primitive(s) · baseColorTexture→0 · OPAQUE
- Panel_White · 1 primitive(s) · factors only · OPAQUE

## Pipeline and quality controls

- Prefer opaque URP/Lit with restrained satin roughness. Distinguish sage-painted steel, clinical off-white, stainless steel, rubber, fabric and polymer. Preserve emergency red. Keep decals alpha clipped where hard edges require it. Use a dedicated small transparent slot for gauge glass or other essential details, then test depth sorting and overdraw.
- Use sRGB for base colors and artwork, Normal Map import for verified tangent-space normals, and linear data for masks. glTF metallic/roughness maps, if introduced later, use G roughness and B metallic. Derive URP data as R metallic, G AO and A smoothness (1−roughness) where needed. Test handedness, seams and mips at 1, 2 and 4 m.
- Keep UV scale and visible charts. Selected meshes with no UV0 need a justified unwrap if using images. Compare 512² and 1024² on oxygen gauge edges before discarding detail. Leave the approved 4K furniture atlas intact through 7.2.6.
- Create original powered-on, powered-off and abnormal static patient monitor states with controlled emission and no additional light. Keep separate fictional defibrillator art on D05. Design an original D09 label and safety pictograms and simple fictional D10 displays. Use project-approved fonts or original lettering. D01’s custom workstation and its 1024² atlas remain in Phase 7.2.5.

## Licensing and artwork

The [source audit](HOSPITAL_V2_PHASE_7_2_4D3_1_PRODUCTION_AUDIT.md) records candidate authors, exact official URLs and licenses. The four Vinish models are CC BY 4.0. Carry creator, title, source, license and indication of edits to attribution and distributed or academic credits. Innerscene and kernelCAD items are CC0 1.0 per embedded notice or official listing record. Preserve provenance voluntarily. Model grants do not establish separate rights in fonts, marks, photos, artwork or pictograms.

Earlier source-art inspection showed generic Vinish medical labels/stock UI traces and D09 gauge colors. D06 display and controls share stock artwork and emission binding. No separate font file was referenced. Manufacturer imagery provenance was not established by inspecting slot names. Stock labels, screens and unresolved artwork stay out of prepared assets and editable submissions until cleared or replaced. Preserve complete originals and refer to the [third-party policy](THIRD_PARTY_ASSETS.md).
