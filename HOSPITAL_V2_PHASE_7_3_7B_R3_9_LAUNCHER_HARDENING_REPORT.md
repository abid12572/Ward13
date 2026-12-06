# Isolated signage-trial launcher

Use **Ward13 > Testing > Hospital V2 Signage Trial**. The launcher validates the isolated scene, disabled spawner, spawn point, character prefab references and one active MainCamera with a ThirdPersonCamera component. It looks up the existing private, parameterless void spawn method and validates the single spawned player and camera target. The scoped play-session guard prevents duplicate spawn invocation. Invalid prerequisites, invocation failures and an unexpected active-scene change request Play Mode exit. The previous character selection is restored on return to Edit Mode.

The normal launch path was checked with all three characters. Failure branches require separate injected-state coverage.
