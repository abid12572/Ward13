# Hospital V2 Phase 7.3.6B gameplay validation

**Project-lead approval** The automated validation is accepted for publication. Manual checks, the preserved issue register, future temporary NavMesh investigation and standalone profiling remain open. Keep the existing Emergency, Clinical and Staff layouts and use the verified wider routes. Temporary cabinet, camera, grounding, door and IV trials are authorized in Phase 7.3.6C. Permanent corrections require separate approval.

**Status** Automated gameplay trials and focused retries performed. Manual verification remains open. Phase 7.3.6A is published at `fdd73ac47ee0506192224dda264787bde493b201` on `ward13_ai_development`. The direct remote query matched and the tree was clean before gameplay testing.

## Scope and method

The [approved design](HOSPITAL_V2_FURNISHING_PLAN.md), [layout](HOSPITAL_V2_FURNISHING_LAYOUT.svg), [placement mapping](HOSPITAL_V2_PHASE_7_3_PLACEMENT_MAPPING.md), [static audit](HOSPITAL_V2_PHASE_7_3_6A_FURNISHING_AUDIT.md), [133-root register](HOSPITAL_V2_PHASE_7_3_6A_AUDIT_REGISTER.csv) and installation reports establish the baseline. The 128 scheduled requirements reconcile to 133 roots across six areas. The baseline includes 70 production prefabs, empty W3, approved atlas caps and unchanged production assets.

An isolated Editor harness uses the production Character Selection methods and observes the actual spawned CharacterController. It queues standard Input System keyboard and mouse events. Walking, running on public segments, E interactions and turns all use the actual controller. No player transform, collider, gravity or scene placement is substituted. A room's ending sample can include the approach to the next room, so update and camera data apply to the recorded route segment. For double doors, the harness logs the left leaf. Open, close and reopen figures are sampled angular positions. A zero displayed residual is within the tool's precision and is not a separate mechanical latch measurement. Automated threshold crossings and camera samples do not replace human free-look or door collision checks.

The public spine return after Emergency initially targeted the Nurse Station through its south partition. The revised input route includes (0, −4.15) before turning north at the spine, without moving any production object. The original timeout remains in the route evidence. Different route segments, camera orientations, screenshot frames and door waiting periods prevent a controlled performance comparison.

## Static findings and limits

- Emergency E3/E5 has 651.7 mm projected renderer clearance and 652.5 mm between the facing body and cabinet collider faces in the common X interval, across Y = 0–0.7116 m. The 147.5 mm collider deficit versus the 800 mm nominal controller diameter confirms the throat is not a suitable test route. Both bays have wider approaches. Equipment operation and full access around the castors were not simulated.
- The historical Consultation and Examination shortcut stalls are retained. Their previously successful south/east approach around the Consultation desk and aisle east of X3 were used as the normal test paths. X2 retains the documented 20 mm nominal envelope margin. This is separate from the live 700 mm projected rear wall span at its worktop.
- The prior live Staff shortcut capsule overlaps the inner pier at (6.60, −13.10). The approved chair layout is preserved. This is an unsuitable destination, not a reason to move the pier or furniture.
- Live backing rays rechecked N4 (126.5 mm), C5 (556.5 mm) and X4 (376.5 mm). The published P25 rear gap is 456.5 mm. These are existing stationary, floor-supported cabinets. A visual alignment review may consider changes while preserving drawer access and X4 diagnostic support. No cabinet moved.
- Nurse Station rays from the staff side at Y 1.28 and 1.65 m met the W07 observation-window collider at X −2.5885 m. The window collider spans the panel, so collider results alone do not measure visible transmission through glazing or sill occlusion. Earlier seated stills show the limited view. D05 is an intentional open frame; preserve sill, glazing, desk and chair anchors.
- The production elevator lobby D07 and cabin allow entry and exit through open frames. The Hospital V2 cabin controls are display geometry and text, with no interaction component on the checked controls. No transition was triggered.
- Hospital V2 has no active NavMeshSurface or assigned NavMeshData. Live triangulation returned zero triangles and a spine path query returned invalid. Serialized agent defaults are radius 0.5 m and height 2 m. There is no basis for a production path-connectivity claim. In Phase 7.3.6C, identify intended AI areas and door policy, then compare isolated paths before proposing a production bake.
- IV and hosted accessory captures are in-scene gameplay evidence. Full camera-dependent transparency sorting, close label reading and all installation contact angles remain separate checks. No material, physics or retention system was changed.

## Character traversal and stair results

All three spawned independently and recorded matching live settings: height 2.00 m, radius 0.40 m, center (0, 0, 0), skin 0.05 m, step 0.30 m and slope limit 45°. Each uses the Player layer, 4 m/s walking and 7 m/s sprinting. Each camera recorded a 4 m desired distance, 0.8 m shoulder offset, 0.2 m vertical offset, 0.25 m collision radius, 0.15 m padding and −20°/60° pitch limits. Public samples covered walking and Shift sprint. E input uses the production interaction system.

| Character | Traversal outcome | Focused exceptions and retries |
|---|---|---|
| Abid | Public spine, Reception approach, Waiting, both patient rooms, Lounge, Nurse Station, Treatment, Consultation, Examination, both Emergency bays, Staff, Storage, elevator cabin and stair return reached. | The Nurse Station partition approach stalled, then passed after returning via the spine. A clinical-concourse waypoint before the elevator timed out, but the next approach passed. A separate Overflow replay reached the benches and returned to public circulation after the first supplemental route started from the wrong corridor. |
| Areeba | All routed room groups, both Emergency bays, the Overflow benches and a return to the public spine reached. | No maximal-stage waypoint timeout in the primary route. |
| Haider | All routed room groups and both Emergency bays reached. Retried and completed Storage exit, elevator traversal, stairs, Overflow and a return to public circulation. | The primary run reached Storage before its orchestration deadline. The Consultation and Examination shortcut stops were reproduced and recovered by ordinary input. Haider exited Consultation by retracing the west approach. Abid and Areeba completed its south/east route. |

Each character used D08, climbed to the intermediate and upper landings, descended and returned to the gallery. Upper terminal samples were grounded at controller Y = 4.250 m. All entered and left the existing elevator cabin through D07 and its interior opening. The D01 entrance and Floor 02 closure have solid colliders and no door interaction component. Their fresh check was static. No current-run E press or push-against-door test was performed for those two closures.

Haider reproduced the Consultation stop near (14.986, 7.845) X/Z while attempting (16.980, 7.900). The direct south turn also stalled. Retracing (14.15, 7.55) and then (13.65, 4.92) restored a walkable exit. In Examination the attempted crossing toward (16.020, −4.550) stopped near (16.349, −4.706). Retreating east toward (17.700, −4.650) restored the aisle and exit. Both results support retaining the wider routes. No confirmed issue requires moving a production asset.

## Doors and camera

All ten operable doors responded to E and were crossed in and out. Abid closed and reopened all ten from the approach. The sampled closure residual was 0.0° at each logged leaf, with reopening approximately 89.6°. The register records opening angles by character. D05 and D07 were walked through as open frames. Sampling one leaf on double doors and approaching from a scripted angle leaves physical latch behavior, manual inside opening and swing-adjacent trapping tests pending.

The minimum sampled camera-to-target distances across route segments were 0.596 m for Abid, 0.595 m for Areeba and 0.596 m for Haider. The supplemental camera probe recorded 2,402 frames, with zero solid hits inside the sampled 0.08 m camera sphere and zero solid linecast occlusions on the sampled target line. That probe began partway through Abid's primary run and ended at the orchestration timeout. Two injected horizontal/pitch changes per character were recorded at Staff and Storage checkpoints. Camera clipping, jumps, sustained player visibility and recovery between samples still require human review. One Abid Lounge checkpoint was briefly ungrounded. Subsequent steps reached the return route.

## Performance observations

The Editor reported 944 × 414, PC quality, Intel UHD 620 and 16,191 MB RAM. Windows reported an Intel Core i5-8350U. SSD capacity remains the previously reported nominal 256 GB. The sample includes editor input and some in-game capture frames. Initial frame sampling excluded the harness's first 12 update ticks where available. Batch count was unavailable. These values describe observed Editor intervals and counters, with no standalone FPS claim or controlled comparison to earlier phases.

| Abid primary segment | Samples | Update median / p95 ms | Main median ms | GPU median ms | Triangles median | SetPass median | Texture MiB |
|---|---:|---:|---:|---:|---:|---:|---:|
| Public | 1511 | 13.89 / 22.85 | 13.85 | 15.35 | 748628 | 79 | 483.01 |
| Emergency, first pass | 1687 | 11.93 / 18.70 | 11.92 | 13.24 | 516947 | 74 | 481.01 |
| Staff | 1276 | 10.55 / 17.60 | 10.51 | 11.58 | 169122 | 69 | 481.01 |
| Storage | 1306 | 10.70 / 15.31 | 10.67 | 10.90 | 219832 | 74 | 481.01 |
| Stairwell and return | 1244 | 11.01 / 17.59 | 11.01 | 12.47 | 284222 | 60 | 483.01 |

The earlier patient-route regression and high public triangle count remain open for controlled standalone profiling. Follow-up capture and route differences are excluded from causal comparisons.

## Final integrity and approval boundary

Hospital_V2 is active, saved and in Edit Mode. The harness was moved out of Assets and its compiled type was absent after refresh. The final live register matched all 133 placement IDs, areas, prefab paths, connection states and transforms. All 70 production prefabs loaded with zero missing mesh, material or script references detected. W3 remained clear. The four shared atlas maps retained 2048 default and Standalone caps. Their four original 4K source hashes and all 11 archived GLB hashes matched. There are no Git diffs in production Assets, Packages or ProjectSettings. The Console returned zero errors and two existing Hale CS0618 warnings. Git whitespace checks passed and the gallery links and all 35 screenshot ZIP entries were verified.

No critical or high production defect was confirmed. The classified medium findings cover unsuitable shortcuts and clearance limits, unresolved camera and IV edge cases, a visual cabinet and seating review, and the earlier performance concern. No permanent correction was applied. These results await project-lead review. Phase 7.3.6C and Phase 7.3.6D have not started.

[Character route register](HOSPITAL_V2_PHASE_7_3_6B_CHARACTER_ROUTE_REGISTER.csv) · [Door interaction register](HOSPITAL_V2_PHASE_7_3_6B_DOOR_REGISTER.csv) · [Issue register](HOSPITAL_V2_PHASE_7_3_6B_ISSUE_REGISTER.md) · [Correction proposals](HOSPITAL_V2_PHASE_7_3_6B_CORRECTION_PROPOSALS.md) · [Visual review](HOSPITAL_V2_PHASE_7_3_6B_VISUAL_REVIEW.html) · [Screenshot ZIP](Captures/Hospital_V2_736B_Review_Images.zip)
