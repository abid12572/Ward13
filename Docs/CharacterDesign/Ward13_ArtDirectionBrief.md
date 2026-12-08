# Ward 13 — Character Art Direction Brief

Owner: Haider (Characters, AI, Horror & Audio) · Version 1.1 · 2 Dec 2026 (playable characters renamed Player 1-3 until final names are chosen)
Approved visual targets: `DrHale/DrHale_concept_tripo.png` (ghost family), `Player3/Player3_concept_tripo.png` (living family)

## 1. Game frame
- **Player fantasy:** an ordinary hospital patient trapped in a ward that officially does not exist.
- **Core verbs:** explore, inspect, hide, run, solve.
- **Setting:** a large present-day Pakistani government teaching hospital. Ward 13 burned in **1998**; the hospital erased it from the records.
- **Dr. Victor Hale:** a foreign specialist secretly brought in to run unapproved "experimental treatments"; the only Western character, by design (an outsider).
- **Engine / renderer:** Unity 6 (6000.6), URP, Forward+, HDR, post-processing.
- **Platform:** Windows PC, keyboard and mouse.
- **Camera:** third-person over-the-shoulder (about 4 m behind, slight right offset); switches to first person for close inspection.
- **On-screen size:** characters are usually 25–60% of screen height and are mostly seen from behind (player) or at mid-distance in darkness (enemies). Faces are seen up close only on the character-selection screen and in inspection moments.

## 2. Visual system
| Axis | Decision |
|---|---|
| Realism | Photoreal "modern horror game" render. No stylisation, no cartoon proportions (exception: the Crawling Patient's limbs). |
| Ethnicity | Every character except Dr. Hale is **Pakistani / South Asian** with natural facial features. |
| Death rule | Ghosts keep their ethnicity. Dead skin = **ashen, desaturated brown with grey undertones**, never pale white or grey. |
| Shape | Living: natural, relaxed, soft shapes. Ghosts: gaunt, narrow, sunken, angular. Threat level rises with thinness and length. |
| Silhouette | Each character needs one feature readable from behind at mid-distance (see manifest "silhouette hook"). |
| Value | Living characters: medium values with one clear accent colour. Ghosts: light clothing (white/pale green) so they read against dark corridors; dark burn and soot breaks up the shape. |
| Palette roles | Player 2 brown/black · Player 1 grey-green/black · Player 3 maroon/beige · present-day staff white, khaki, light blue · visitors teal · Ward 13 ghosts: 1990s pale green, yellowed white, soot black, charred brown-red. |
| Materials | Cotton (kameez, gowns), leather, denim, khaki twill; ghosts add soot, scorch marks, stains, torn hems, charred skin. |
| Era | Present day for the living. **1998** for ghosts: older uniforms, cloth caps or dupattas, yellowed fabric, older-style glasses. |
| Lighting (concepts) | Soft, even studio light, plain light-grey background. Mood lighting happens in Unity, not baked into textures. |
| Detail density | Highest on face, hands and chest. Clothing kept simple and close to the body. |
| Motion character | Players: grounded, realistic (Mixamo). Hale: slow and deliberate. Patient 27: still, then sudden. Burned Nurse: slow pushing. Crawling Patient: fast and jerky. |

### Explicit exclusions
- Western nurse caps and button-front 1950s nurse dresses.
- Brand logos, readable text, name tags with words.
- Props in hand (wheelchairs, syringes, clipboards are separate Unity props).
- Long loose cloth that hangs away from the body (open trench coats, flowing dupattas, capes): it stretches badly when rigged.
- Imitating a named artist's style.

## 3. Technical contract
- **Concept output:** single character, front view, neutral **A-pose**, full body head to feet, plain light-grey background, soft even light. Saved as `<Name>_concept_original.png`, then cropped and enlarged to `<Name>_concept_tripo.png`.
- **3D generation:** Tripo, Image to 3D, texture ON. Export FBX ("for Mixamo"). Keep the raw download in `CharacterWork/<Name>/`.
- **Rig:** Mixamo auto-rig → Unity **Humanoid** avatar, so all characters share Player 2's existing animations.
- **Scale and pivot:** 1 unit = 1 m. Adults about 1.60–1.85 m; Hale about 1.90 m. Pivot at the feet, facing +Z in Unity.
- **Budgets:** playable characters ≤ 30k triangles, NPCs and enemies ≤ 20k triangles, one 2K texture set per character (decimate in Blender if over).
- **Unity folders:** models in `Assets/_Ward13/Models/Characters/<Name>/`, prefabs in `Assets/_Ward13/Prefabs/Player/PlayableCharacters/` or `Prefabs/NPCs/`.

## 4. Visual target and acceptance gates
- **Living family target:** Player 3 concept. **Ghost family target:** Dr. Hale concept. New characters are generated with the matching target attached as a style reference.
- A concept is accepted only if: it reads as Pakistani (except Hale); it matches the target's realism, framing and lighting; it is in A-pose with nothing cropped; it has no props, logos or text.
- A 3D model is accepted only after checks in Blender and Unity: scale, facing, triangle count, textures, Mixamo rig, and a look at third-person distance in the dark Ward 13 lighting.

## 5. Provenance
- **Concepts:** generated with Google Gemini from prompts written for this project. Player 2 and Player 1 are loosely based on team-member photos, used with their consent.
- **3D models:** Tripo (Starter plan: private models, commercial use).
- **Rigging and animation:** Adobe Mixamo (free, royalty-free).
- Each asset's tool, date and licence is recorded in `Ward13_CharacterManifest.json`.
