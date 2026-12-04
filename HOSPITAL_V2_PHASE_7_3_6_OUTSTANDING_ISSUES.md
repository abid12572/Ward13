# Hospital V2 Phase 7.3.6 outstanding issues

Phase 7.3.6A measured the current installation. The [issue register](HOSPITAL_V2_PHASE_7_3_6A_ISSUE_REGISTER.md) identifies confirmed geometry and the limits of static verification. Phase 7.3.6B has not started.

- **B — Traversal, doors and camera.** Verify continuous paths at Consultation, Examination and Emergency, the 651.7 mm E3/E5 throat, D12 latch closure and remaining door cycles, clearance around retained equipment, and moving-camera IV sorting. The original corridor waypoint intersects the lobby pier. The revised Staff/Storage route passed for all three characters.
- **C — Stairs, elevator and NavMesh.** Verify actual traversal, transitions and navigation with the furnished scene.
- **D — Visual quality.** Review P25, C5 and X4 cabinet alignment, N4 backing and seated sightlines, X1 step access, X2 equipment clearance, signage readability, contact shadows and environmental richness. Any permanent placement change requires approval.
- **E — Controlled optimization and standalone profiling.** Preserve current texture caps, profile representative routes on the 16 GB target, and investigate the patient-route timing regression and high public triangle counts. Compare occlusion and shadows under controlled conditions.
- **F — Final regression and approval.** Revalidate progression and the complete scene against approved fixes and carry forward any remaining exceptions.

Phase 7.3.6 remains pending. The approved roadmap is A furnishing and mounting audit, B traversal, doors and camera, C stairs, elevator and NavMesh, D visual refinement, E controlled optimization and standalone profiling, and F final regression and approval. Each subphase has a separate review gate. Closed findings and provisional measurements are recorded in the linked phase reports.

| Area | Outstanding work and required evidence |
|---|---|
| Public | Retain W3 access. Review lobby visual depth, contact shadows, sign readability and restraint in any enrichment. Recheck F1 backing and approach during manual interaction tests. |
| Patient wing | Check P25 wall alignment, bay access, both sides of P18, and moving-camera IV bag sorting. Reproduce the previously recorded 51.7% patient-route Editor timing increase under controlled conditions. |
| Clinical | Check Nurse Station seated and standing sightlines, X2 workstation clearances, X3 couch access and step usability, X4 cabinet-depth discrepancy and diagnostic contact, and tight clinical routes including N4 and C5. |
| Emergency | Preserve E8 and E16 gathered. The installed E16 brace leaves a 220 mm measured south overhang and 62.5 mm nominal flange separation. Check sustained in-room viewing, E3/E5 narrow gap, E4 shortcut, equipment-side access and manual camera clearance. |
| Staff | The project lead approved the permanent 100 mm outward S2–S5 arrangement. Retain the final coordinates in the placement register. Verify noticeboard readability, manual camera coverage and complete D12 shut-latch closure. The automated corridor shortcut stalled near X = 6.10, Z = −13.0. All three characters reached both rooms by the alternate approach. |
| Storage | Complete manual shelf and cabinet access, camera checks and the D13 close/reopen cycle. The automated routes verified entry, aisle traversal and exit. Preserve approved shelf coordinates and all hosted supplies. |
| Equipment | Validate mounting and retention under actual use conditions, including all monitors and F1–F3, stretcher equipment, crash-cart drawers, oxygen support and curtain hangers. |
| Gameplay and navigation | Finish manual camera and dynamic-clearance checks, door close/reopen cycles, stair and elevator traversal, and final NavMesh evaluation. Preserve the existing player and camera settings. |
| Performance | Run controlled occlusion and shadow tests and standalone profiling. Target eighth-generation Core i5, Intel UHD Graphics 620 and 16 GB RAM. The nominal 256 GB SSD remains a previously reported specification. Retain existing 2K atlas imports and original 4K sources. |

[Public](HOSPITAL_V2_PHASE_7_3_1_PUBLIC_FURNISHING.md) · [Clinical](HOSPITAL_V2_PHASE_7_3_3_CLINICAL_FURNISHING.md) · [Emergency](HOSPITAL_V2_PHASE_7_3_4_EMERGENCY_FURNISHING.md) · [Staff and Storage](HOSPITAL_V2_PHASE_7_3_5_STAFF_STORAGE_FURNISHING.md)
