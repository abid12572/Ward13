# Ward 13 third-party asset record

This record tracks third-party source rights and attribution for Hospital V2. Stated permissions come from the publisher or license linked below. A proposed asset becomes an acquired entry only after approval and verification.

Phase 7.2.6 and 7.2.7 added or adjusted Unity primitive collider configuration and shadow settings in existing furnishing prefabs. The project preserves third-party model geometry, artwork, texture import settings, source archives, original notices and existing attribution. See the [library inventory and final review](HOSPITAL_V2_PHASE_7_2_6_7_FINAL_ASSET_LIBRARY_REVIEW.md).

The project lead approved the Phase 7.2.5 Unity-native furnishing geometry, fictional artwork and three kernelCAD D10 refinements on 3 December 2026. The refinements retain the documented CC0 source lineage and existing fictional display artwork. All 11 original archive hashes were reverified. See the [approved Phase 7.2.5 report](HOSPITAL_V2_PHASE_7_2_5_CUSTOM_FURNITURE.md).

## MADDUCK-001 · Free Modular 3D hospital environment

| Field | Record |
|---|---|
| Publisher and source | MadDuck, [Free Modular 3D hospital environment](https://madduck.itch.io/modular-3d-hospital-environment) |
| License checked | 2 December 2026. Publisher-specific terms on the asset page. No SPDX license was supplied. |
| Use and modification | The publisher allows commercial and non-commercial project use and modification. Credit is optional. Suggested voluntary credit is “Modular 3D Hospital Environment by MadDuck.” |
| Sharing | The publisher allows private sharing within the development team. The asset files, including modified versions, may not be resold or redistributed as game assets. Confirm the grant for any academic handoff of editable files outside the team. A packaged game or source-free deliverable is the planned alternative when editable file sharing lacks permission. |
| Existing project presence | `Assets/_Ward13/HospitalPack/` holds the imported models, original floor maps and Unity metadata. Hospital V2 architecture also uses vendor-derived variants under `Assets/_Ward13/Hospital_Assets/Hospital_V2/`. The Git index contains 70 paths in the original pack directory. |
| Confirmed local source | `D:/Ward13_HospitalAssetPack/FBX/` and `D:/Ward13_HospitalAssetPack/Hospital_assets/`. The latter includes Blender 4.00 source, standard textures and alternate packed textures. The Blender file and loose maps remain in the original local folder. |
| Source verification | All 25 model files compare SHA-256 identical with the project copies. The twelve furnishing-related model assignments and exact proposed destinations are in the [recovery report](HOSPITAL_V2_PHASE_7_2_1_ASSET_RECOVERY.md). |
| Repository visibility | GitHub’s authenticated repository API verified `abid12572/Ward13` was private on 2 December 2026. Verify team access and permissions again before changing visibility or sharing editable files by archive, fork or release. |
| Embedded content | The recovered magazine texture contains editorial artwork and branding with no separately verified rights. It remains in the local pack. The project-authored fictional journal **The Quiet Garden** uses the MadDuck mesh and original text and artwork. |
| Phase 7.2.2 and 7.2.3 status | The approved runtime subset was imported from the local source. Six derived URP data maps and selective base-color finishes remain MadDuck derivatives and carry the same sharing restrictions. The [material review](HOSPITAL_V2_PHASE_7_2_2_MATERIAL_REVIEW.md) records each source, destination and change. [Phase 7.2.3](HOSPITAL_V2_PHASE_7_2_3_PREFAB_PREPARATION.md) completed and approved all 16 reusable prefabs. |

## Future acquisition entries

The approved accelerated Phase 7.2.4 cycle created nine prepared Unity model derivatives under `Assets/_Ward13/Hospital_Assets/Hospital_V2/Furnishing/External/`. The [consolidated attribution and change record](HOSPITAL_V2_PHASE_7_2_4_ACCELERATED_PREPARATION_REPORT.md#attribution) lists each official source and modified work. Original archives remain external and immutable. Unresolved stock artwork was removed from prepared model payloads and original fictional displays and labels were authored for Ward 13. These are reusable prefab assets. Permanent placement remains pending.

Phase 7.2.4D.2 is complete and approved. Four GLBs acquired for USD 0 are approved for later reuse with refinements. Vinish’s Hospital Stretcher, Crash Cart and Powder Fire Extinguisher embed CC BY 4.0 credits. Innerscene Corp’s E-size oxygen cylinder and cart embeds a CC0 1.0 dedication. Preserve originals and notices. D01-C02 remains unacquired, and Phase 7.2.5 owns the approved custom workstation. Stock artwork remains under review. [Official sources, archive hashes and academic/team sharing terms](HOSPITAL_V2_PHASE_7_2_4D2_ACQUISITION_REGISTER.md)

**Phase 7.2.4D.1 — Completed and approved by project lead.** The [selection and placement decisions](HOSPITAL_V2_PHASE_7_2_4D1_COMPATIBILITY_REVIEW.md#project-lead-approval) preserve all seven archived originals, including the rejected C01 trolley and reference-only D03 couch. Approval covers the investigation and asset selection. Production preparation and installation remain pending.

Phase 7.2.4D.1 acquired seven evaluation-only GLBs. All remain outside Unity Assets. The five kernelCAD files were supplied through the publisher's official workflow and are CC0 1.0 per their official listings. Their GLBs contain generator metadata and no embedded license notices. Preserve the publisher links alongside the archived files. [Provenance, notices, storage paths and hashes](HOSPITAL_V2_PHASE_7_2_4D1_ACQUISITION_REGISTER.md)

| Candidate | Source and rights | Trial usage |
| --- | --- | --- |
| D03-C01 | [Examination Couch by vinish.dev](https://vinish.dev/free-3d-models/medical-equipment), [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Embedded credit retained. | Neutral diagnostic renders and temporary measurement isolation of the step. Original GLB unchanged. |
| D06-C01 | [Patient Monitor by Innerscene Corp](https://www.innerscene.com/tools/library/3d-parts/patient-monitor-8ce1cd07), [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/). Embedded dedication retained. | Neutral diagnostic renders and optional hiding of cable and sensor nodes. Original GLB unchanged. Stock screen and labels remain unapproved for production. |

The [furnishing shortlist](HOSPITAL_V2_FURNISHING_PLAN.md#acquisition-shortlist-and-licensing) contains candidates. Phase 7.2.2 used the recovered MadDuck files and project-authored artwork. For each approved new acquisition, record the following at intake.

| Field | Information to record |
|---|---|
| Identification | Asset ID, exact package and filenames, author, source URL, version or release, and acquisition date |
| Approval and provenance | Approving lead, acquisition reference or receipt where applicable, source checksum and intended Hospital V2 use |
| Rights | License name and version, license URL or supplied terms, permitted game use, derivative and editable-file redistribution conditions, and any team entitlement |
| Bundled content | Separate rights for any included art, trademarks, font, audio or textures |
| Project integration | Import paths and affected prefabs, derivative changes, and location of credits and preserved source notices |
| Distribution | Approved team and academic sharing scope, rights checks, and any exclusions from shipped or editable deliverables |

For CC BY assets, retain creator, source, license, and change attribution. For CC0, record provenance and the publisher’s rights to bundled content. For Asset Store content, verify the publisher-specific terms and applicable team entitlement before acquisition. [Creative Commons Attribution 4.0](https://creativecommons.org/licenses/by/4.0/) · [CC0](https://creativecommons.org/publicdomain/zero/1.0/) · [Unity Asset Store licensing FAQ](https://assetstore.unity.com/browse/eula-faq)
