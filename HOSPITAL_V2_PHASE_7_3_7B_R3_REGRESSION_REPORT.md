# Phase 7.3.7B-R3 — Automated regression

## Launcher, camera and D06

All three characters passed the copied-scene launcher spawn, single controller and camera binding checks. Virtual W and mouse input produced short grounded movement and camera following at the normal spawn. The separate D06 runs began from an explicitly positioned, runtime-only approach pose. They establish E opening and W crossing at that sampled double door. They did not trace the full route to D06, cycle every door or validate camera recovery through every approach.

```text
Abid AbidPlaceholder(Clone) spawnedPlayers=1 layer=Player movement=True cameras=1 spawn=(0.000, 1.050, -4.000) moved=1.425 grounded=True cameraMoved=1.397 scene=Assets/_Ward13/Prototypes/Phase_7_3_7B/Scenes/Hospital_V2_Signage_Trial.unity
Areeba AreebaPlaceholder(Clone) spawnedPlayers=1 layer=Player movement=True cameras=1 spawn=(0.000, 1.050, -4.000) moved=1.412 grounded=True cameraMoved=1.384 scene=Assets/_Ward13/Prototypes/Phase_7_3_7B/Scenes/Hospital_V2_Signage_Trial.unity
Haider HaiderPlaceholder(Clone) spawnedPlayers=1 layer=Player movement=True cameras=1 spawn=(0.000, 1.050, -4.000) moved=1.388 grounded=True cameraMoved=1.360 scene=Assets/_Ward13/Prototypes/Phase_7_3_7B/Scenes/Hospital_V2_Signage_Trial.unity
open left=89.57488 right=89.57488
Abid positioned diagnostic start=(0.500, 1.050, 11.650) finish=(0.500, 1.050, 15.020) grounded=True camera=(0.822, 2.366, 13.466) scene=Hospital_V2_Signage_Trial
prompt assigned=False visible=False
open left=89.57088 right=89.57088
Areeba positioned diagnostic start=(0.500, 1.050, 11.650) finish=(0.500, 1.050, 15.043) grounded=True camera=(0.828, 2.372, 13.459)
prompt before E=False
open left=89.58987 right=89.58987
Haider positioned diagnostic start=(0.500, 1.050, 11.650) finish=(0.500, 1.050, 15.025) grounded=True camera=(0.822, 2.367, 13.468) scene=Hospital_V2_Signage_Trial
```

After stable Edit Mode, repeated Abid, Areeba and Haider runs restored their previous selection strings and cleared the armed test state. One early Areeba call reached the camera before its target was assigned. The delayed retry passed the D06 sample. Evidence from invalid startup attempts was excluded. The existing PlayerInteraction component is present on all three source prefabs, but each has an unassigned interaction-text reference. Haider's check saw no visible prompt and Areeba confirmed the reference was unassigned. The existing E input still opened both leaves and allowed traversal. Prompt visibility remains blocked. No production script or prefab was changed to make it pass.

## Signage and physical integrity

All 18 existing entries, 15 replacement signs, three retained indicators, 13 entrance signs, three posters and five neutral screens were accounted for. N1.PC2 and the original story art are unchanged. All 31 trial-mounted panels returned four backing rays, and none adds a collider. The 13 entrance plates measured approximately 1 mm from their backing. The three posters measured 4 mm. The 15 replacement sign panels retain a 13 mm backing inset against the detected collider surface, with faces visible beyond it. The backing overlap on those 15 is distinct from a door collision, and should be reviewed against actual trim and visual intent before permanent installation. No mount was moved. The cabin title uses mixed wall/frame backing beside the retained 01 label.

The repeated conservative check tested **14 moving pivots × 37 sampled angles = 518 AABB envelopes**, finding zero intersections with prototype group bounds. It gives geometric coverage over both rotation directions and supplements the live D06 sample. It does not cover elevator motion or establish manual prompt visibility. Standard entrance plates top out at Y2.920 and the cabin approach at Y2.930, leaving nominal ceiling separations of 280 and 270 mm against the 3.20 m reference. Actual fixture sightlines remain a human walkthrough item. W3 and existing production story closures are unchanged.

[Mount and signage register](HOSPITAL_V2_PHASE_7_3_7B_R3_TECHNICAL_VALIDATION_REGISTER.csv) · [Launcher and texture captures](HOSPITAL_V2_PHASE_7_3_7B_R3_VISUAL_REVIEW.html) · [Performance sample](HOSPITAL_V2_PHASE_7_3_7B_R3_OPTIMIZATION_REPORT.md)
