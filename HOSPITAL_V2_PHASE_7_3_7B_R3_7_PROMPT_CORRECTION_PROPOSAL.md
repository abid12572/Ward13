# R3.7 — Interaction prompt correction proposal

**Proposed — Not Implemented.** Production changes require separate approval.

| Option | Assessment and impact |
|---|---|
| A · Reuse already present scene HUD | Inapplicable in Hospital_V2 and its trial copy. There is no compatible scene object or prompt binding to reuse. Borrow the legacy design vocabulary only. |
| B · Scene-owned HUD + spawner binding | Preferred. One passive overlay and one TMP label, one bind per spawn, existing Input System and doors stay unchanged. Supports all three characters with no player prefab edits. Scene-owned lifetimes handle unload. Trial can replicate the approved scene wiring later. Small scene and two-script rollback surface. |
| C · Player-prefab-owned UI | Possible with a shared nested HUD prefab but adds edits to all three character sources, cross-scene duplicate risk and document-UI ownership complexity. Reject for this scene. |
| D · InspectionManager integration | Useful as an integration point where inspection UI already exists. Hospital_V2 has no manager instance. Do not introduce the entire legacy inspection stack or make general E prompts depend on document UI. |
| E · Trial-only prompt | May unblock a later isolated UI experiment but leaves the known production gap unresolved and risks approving a different gameplay configuration. Do not use as production acceptance evidence. |

## Exact proposed scope

1. `Assets/_Ward13/Scenes/VerticalSlice/Hospital_V2.unity`: add one scene-local screen-space overlay Canvas under a new `InteractionHUD` root, with scaled TMP child `InteractionPrompt`, initially hidden, raycast target disabled. A passive label needs no GraphicRaycaster or EventSystem. A restrained warm-white lower-centre label on a dark contrast backing, “Press E to interact”, follows the legacy copy. Reserve document overlay space and avoid HUD/sign occlusion. Confirm ordering against any future inspection presentation before integration.
2. `Assets/_Ward13/Scripts/VerticalSlice/PlayerSpawner.cs`: add an optional serialized `TextMeshProUGUI` prompt reference and assign it to the scene-local label on the existing scene spawner. After Instantiate, find the new instance's existing PlayerInteraction once and bind it before its first interaction update. Keep current camera binding and spawn flow unchanged.
3. `Assets/_Ward13/Scripts/Interaction/PlayerInteraction.cs`: expose an explicit null-safe bind that starts hidden and clears on disable. Reuse the current targeting rules and E execution. Refresh visibility only from the current eligible target. A null UI or lost camera must leave feedback hidden while preserving existing permitted input where targeting can run. Use a fixed label, without per-frame string construction, target searches beyond current detection, or changes to IInteractable. On player teardown/unbind, release the old view and hide it so a scene reload never leaves a stale label.
4. Keep character prefabs, door scripts, SceneLoader and CharacterSelection unchanged. Keep InspectionManager and InspectDocument unchanged in this first Hospital-only fix. If integrating with an existing document UI elsewhere, separately approve binding the real manager to the same view, with hide during inspection and re-evaluation upon exit instead of unconditional redisplay. Use the normal copied-scene spawner call for any separately authorized trial update. Current isolated scene remains untouched.

The first slice offers generic E feedback. “Open Door”, “Close Door”, “Inspect” and “Locked” would require additional state/prompt semantics and separate approval. A locked door can still receive E to deliver the existing locked response. No lock state, inventory rule or document mechanic is proposed.

## Acceptance and rollback

| Check for Abid, Areeba and Haider | Future expectation |
|---|---|
| Spawn and transition | Exactly one player, one bound prompt and no duplicate Canvas/EventSystem. Restart, switch character, unload and return with no stale binding. |
| Target and range | Show for a valid visible target. Hide when looking away, out of range, missing camera, disabling the player or changing to an invalid target. No stale target, off-screen obstruction or per-frame scene lookup. |
| Door and locked flow | Open and close intended ordinary single/double doors and verify locked feedback only where supported. Label stays generic and existing locks and E behaviours remain unchanged. |
| Document flow | Where wired, show existing feedback, hide during inspection, restore normal targeting after E/Escape and avoid duplicate text or blur overlap. Mark unavailable flows accordingly in Hospital_V2. |
| Degraded binding | Validate optional null label preserves E gameplay and emits no null error. Confirm trial launcher can use the intended corresponding setup without adding a second spawner or runtime singleton. |

Isolate the future changes in a dedicated reviewed diff. Roll back the added Canvas/label, the scene spawner reference and the two narrow script changes together. Do not alter saved character prefabs or unrelated systems.
