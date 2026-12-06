# Phase 7.3.7B-R3.9 interaction HUD integration and trial readiness

| Subphase | Result |
|---|---|
| R3.9.1 | Preflight verified the branch, published checkpoint, clean index, live scene and protected assets. A local rollback copy was made before editing. |
| R3.9.2 | Production HUD serialized. The actual 944 × 414 Game View demonstrates the visible layout. Remaining aspect ratios need review. |
| R3.9.3 | Optional scene-label binding added to the existing spawner and interactor. Existing target selection and E input paths retained. |
| R3.9.4 | Equivalent scene-owned HUD wired in the isolated trial. Prototype mounts, artwork and optimized textures were preserved. |
| R3.9.5 | Existing Editor launcher hardened. All three normal launches verified. Failure injection has partial coverage. |
| R3.9.6 | Both scene configurations verified for spawn and binding across all three characters. Representative trial interactions exercised. Full character-by-scenario coverage remains incomplete. |
| R3.9.7 | See the final integrity report for saved scene identity, source hashes and protected paths. |

The implementation uses a passive Canvas and one initially inactive container. The production spawner follows the normal Character Selection flow. The trial's copied spawner remains disabled and is invoked by its existing Editor launcher. Both use the same player-to-label binding. The chosen 320 × 48 reference-pixel container and 64 px bottom inset are implementation settings within the approved minimal presentation. The source-level document interaction check preserves the existing non-door SphereCast target and Interact dispatch. No document was collected in Play Mode. No standalone performance, CPU or GPU timing result was collected.

## Project-lead authorization

1. Accept B-R3.7 interaction prompt investigation.
2. Accept B-R3.8 technical review and verified evidence package.
3. Accept the 51 R3 screenshots following the project lead's own visual review.
4. Retain all eight selected BC1 textures and keep rejected alternatives inactive.
5. Approve one scene-owned passive interaction HUD.
6. Approve the generic wording "Press E to interact".
7. Approve the proposed minimal lower-centre HUD presentation.
8. Authorize the required narrow modifications to production Hospital_V2, PlayerSpawner.cs and PlayerInteraction.cs.
9. Authorize equivalent HUD wiring in the isolated signage trial.
10. Authorize narrowly scoped launcher failure-handling and safety improvements.
11. Preserve all three character prefabs, targeting rules, door mechanics, inventory and story restrictions.
12. Preserve existing document inspection systems and defer contextual interaction prompts.
13. Preserve signage and poster positions pending manual side-angle inspection.
14. Require automated interaction HUD regression for all three characters.
15. Preserve all production furnishings, cabinet corrections and W3 clearance.
16. Prohibit permanent signage installation, elevator implementation and Git publication.
17. Defer B-R4 until the corrective phase is reviewed.
18. Authorize Phase 7.3.7B-R3.9.
