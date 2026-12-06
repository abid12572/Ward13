# Hospital V2 — Phase 7.3.7B signage specification

**Review build.** Sign geometry sits on a 28 mm matte plate with a thin warm-white accent, no decorative collider and no shadow caster. The three shared URP/Unlit plate materials keep graphic colour controlled across the existing light levels. This is a readability prototype. Review diffuse response, attachment detail and batch cost before adopting production materials.

| Family | Footprint and hierarchy | Mounting and content |
|---|---|---|
| Room identification | 0.70 × 0.20 m standard and 0.85 × 0.20 m wide. Single bold title fits within 86% plate width and up to 82 mm of glyph bounds. | Nominal Y2.82 m, cabin adjacent fascia Y2.83 m. Review 2–4 m. Use the exact room register titles. |
| Directional | Existing surveyed envelope at each mounted position, including roughly 0.62–0.68 × 0.25 m panels. Headline above short secondary line. | Maintain original orientation and semantics. G4 preserves original map relationship: Treatment/Lifts above, Patient Wing left, Clinical Wing right, Reception/Lobby below. |
| Directory | G1 0.82 × 0.42 m test plate. Bold heading, three shorter destination rows. | Existing G1 anchor under A2 proposal. Review panel expansion and the hierarchy from 4–8 m. |
| Notices and safety | Existing A5/A8/G10 and F1–F3 envelopes. Warm-white type on sage, red limited to Emergency and extinguishers. | Preserve room notices, handover heading and extinguisher meaning. Review pinned-notice styling in human acceptance. |
| Retained architecture | EXIT, Floor 02 and cabin 01 remain in their original rendered forms. | Keep current identity, story closure and indicator role. Adjacent Elevator Cabin plate is a separate A2-ID-E01 candidate. |

Prototype palette is deep sage `#25453A`, warm white `#F5F3EA`, safety red `#9D2630`, and dark sign/poster text `#26352E`. These shades combine the A2 sage/red range and B's warm-white starting point. Text uses synthetic bold on the project-supplied LiberationSans SDF, one existing shared material and font atlas. Poster and workstation text uses the existing Liberation Sans TTF in a local private font collection. [Bundled SIL Open Font License](Assets/TextMesh%20Pro/Fonts/LiberationSans%20-%20OFL.txt)

Horizontal sections and line sizes use measured glyph bounds instead of stretched type. Each sign retains its reviewed anchor and uses rotated local +Z as the public face. Compare actual play-camera readability and oblique viewing before treating target distances as accepted. Smaller existing secondary lines may need content simplification or a larger safe panel after human review. No department or direction was invented.

[Existing signs](HOSPITAL_V2_PHASE_7_3_7B_EXISTING_SIGN_REGISTER.csv) · [Entrance signs](HOSPITAL_V2_PHASE_7_3_7B_ENTRANCE_REGISTER.csv) · [Comparison](HOSPITAL_V2_PHASE_7_3_7B_TECHNIQUE_COMPARISON.md) · [Gallery](HOSPITAL_V2_PHASE_7_3_7B_VISUAL_REVIEW.html)
