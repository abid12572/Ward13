# Ward 13 third-party asset record

This record tracks third-party source rights and attribution for Hospital V2. Stated permissions come from the publisher or license linked below. A proposed asset becomes an acquired entry only after approval and verification.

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
| Phase 7.2.2 status | The approved runtime subset was imported from the local source. Six derived URP data maps and selective base-color finishes remain MadDuck derivatives and carry the same sharing restrictions. The [material review](HOSPITAL_V2_PHASE_7_2_2_MATERIAL_REVIEW.md) records each source, destination and change. Reusable prefab preparation awaits Phase 7.2.3. |

## Future acquisition entries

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
