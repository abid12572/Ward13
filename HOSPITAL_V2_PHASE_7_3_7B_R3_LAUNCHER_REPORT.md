# Phase 7.3.7B-R3 — Isolated launcher

Menu **Ward13 > Testing > Hospital V2 Signage Trial**. Select Abid, Areeba or Haider and choose **Launch isolated trial**. Use **Exit trial Play Mode** and then **Open production Hospital_V2 in Edit Mode**. Resolve unsaved scenes before launching. See the [R4 human test plan](HOSPITAL_V2_PHASE_7_3_7B_R3_R4_HUMAN_TEST_PLAN.md).

[Editor-only launcher source](Assets/_Ward13/Prototypes/Phase_7_3_7B/Editor/SignageTrialLauncher.cs) · [Isolated copied scene](Assets/_Ward13/Prototypes/Phase_7_3_7B/Scenes/Hospital_V2_Signage_Trial.unity)

The launcher opens or reuses the exact copied scene path, rejects unsaved or additive setups and waits for compilation/import. It verifies one disabled copied spawner and one enabled tagged camera, with spawn point and character prefab references. The only scene component change disables Start on that copied spawner. After entering Play Mode the Editor-only callback assigns the trial selection and invokes the existing production spawn method once. The runtime guard rejects a changed spawner or an already present player. Production selection, loader, spawner, camera, movement and Build Profiles are unchanged. No custom runtime script is shipped.

Character selection is an existing static string. The launcher captures its previous value in Editor SessionState before entering Play Mode and restores it on the EnteredEditMode callback. No PlayerPrefs or persistent gameplay settings are touched. Wait for the callback after stopping. If interrupted, stop the trial and wait for stable Edit Mode before reopening production. A runtime probe immediately after a stop request may see the old value before transition finishes.

Initial testing exposed a domain-reload race that left zero players and no camera target despite setting the static selection. The retained copy now disables its automatic Start and uses the explicit Editor-session callback above. All three final launcher runs spawned one correctly named placeholder on the Player layer, with one camera and a production camera target. Repeated launches were run after stopping. The diagnostic attempt that sampled Areeba too early is logged separately from the verified launch. Source protection was checked against published scene bytes.

This tool is only for the isolated trial. A renamed scene or a change to the private existing spawn method invalidates the setup and must be reviewed. Human acceptance remains Not Tested.
