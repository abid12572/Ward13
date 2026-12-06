# Launcher safety and stale-session correction

Before the correction, a synthetic stale armed flag made an ordinary CharacterSelection Play Mode session stop by itself and restored the seeded prior selection. The launcher interpreted the persistent flag as proof it owned the session.

The Editor-only launcher now requires a fresh in-memory request before carrying a trial session through the ExitingEditMode callback. Ordinary transitions clear only launcher-owned keys; they do not restore a stale selection. The active-scene handler also requires that a transition originate in the trial. The rollback SHA-256 and final hash are in the corrective change register.

After recompilation, seeded armed and launched keys were cleared while CharacterSelection remained in Play Mode. Selection remained empty through startup, an unrelated sentinel key survived and the Abid UI button loaded the normal Hospital_V2 scene with the expected HUD. The launcher refused a request during unrelated Play Mode. Normal isolated launches then worked for all three characters. Repeated launch, dirty trial, disabled and inactive camera, duplicate camera and missing spawn-point guard tests all refused safely.

The first asynchronous LoadScene request did not stop the session within the observation window. A separately verified diagnostic changed the active scene explicitly to a temporary empty Play Mode scene. The trial stopped, selection returned to Haider and launcher-owned state cleared. Reflection exceptions, independently missing prefab or spawner cases, launch from unrelated clean Edit Mode and deliberate duplicate subscription injection remain source-reviewed or untested as noted in the supplemental register.
