# Ward 13 W3 architectural acceptance

The project lead formally accepted W3.1–W3.7 after completing W3.7 human acceptance. This checkpoint preserves the isolated architectural foundation at G0 parent `69f3ae116009caa8422397eef98a908b8bbc19ad`. The approved scope ends before W4 and production integration.

## Accepted construction

The [isolated development scene](Assets/_Ward13/Development/Ward13_Architecture/Ward13_Architecture_Development.unity) contains eight zones, 30 named spaces, seven main connectors, both chase bypasses, 423 accounted structural records, 54 openings including 26 primary room doors and four observation windows, and 28 narrative and horror reservations. The envelope is 148 × 24 m and the specification's gross slab footprint is 2,312.40 m². The scene preserves the elevator arrival interface, fitted observation assemblies, W05 partial collapse and both bypasses, W07 service architecture and the W08 sliding assembly. The landing retains its approved 1.40 m depth.

Reopened-scene static and Editor physics validation reported zero errors. It covered the built envelope, opening clearances, protected bypass strips, representative floor continuity, missing script and material checks, duplicate collider checks, 4,923 player-sized capsule samples and 48 exit-leaf pose checks. Scene inventory was 1,349 objects, 542 renderers, 390 colliders, 13 referenced materials and 7,116 mesh triangles. These are development-scene counts.

The [construction tool](Assets/_Ward13/Development/Ward13_Architecture/Editor/WardArchitecture.cs) rebuilds only its owned hierarchy and verifies the signed-off ten-file specification. Rebuilding or running the full automated door schedule requires the approved sibling Ward13_Production_Specification directory. Viewing the saved scene and launching a manual walkthrough require no rebuild. Use Ward13 → Architecture → Live validation from the isolated scene in Edit Mode.

## Human gameplay acceptance

| Character | Project-lead result |
|---|---:|
| Abid | 11/11 passed |
| Areeba | 4/4 passed |
| Haider | 4/4 passed |
| **Total** | **19/19 passed** |

The project lead reported zero issues and accepted the tested routes, door approaches, observation windows, bypasses, generator service aisles, emergency exit positions, landing turns and camera recovery. The result is the project lead's consolidated confirmation. Individual checklist descriptions or timestamps were not supplied.

## Automated live evidence

Abid completed 126 recorded checkpoints with zero failures, including all seven main connectors and 26 primary doors. Areeba completed 44 checkpoints with one initial failed closed-exit checkpoint. Haider completed 41 checkpoints with zero failures. The targeted runs used fewer room and connector variations than Abid's comprehensive route. The existing production movement and camera operated each character from the accepted cabin spawn using virtual keyboard and mouse input.

Areeba's original crossing at the closed-exit checkpoint remains in the local evidence. The independent retest closed and settled the leaves before movement. Two sustained approaches stopped at Z=141.715, and the open approach reached Z=143.014. The retest passed. The launcher now releases movement between checkpoints and settles the leaves before the closed-door check. No scene correction was applied.

On the landing, the live camera arm compressed to 0.457–0.462 m at its shortest sampled reaches, with zero sampled camera-center collisions. Areeba's torso reference was in the viewport for 279/348 frames and Haider's for 111/162 frames, with zero sampled wall occlusions to that reference. Both recovered to about 3.62 m after returning to the escape corridor. These diagnostics remain part of the record. The project lead accepted the landing and camera recovery in human testing. Retain the 1.40 m landing and the global production camera controller and settings.

## Editor performance and deferred work

The instrumented Game View ran at 944 × 414. Median / p95 frame intervals were Abid 10.87 / 17.56 ms, Areeba 10.33 / 16.95 ms and Haider 12.74 / 18.41 ms. The continuous render-counter recorder provided no usable samples. Direct Game View readings near the generator aisle showed 147 draw calls, 9 SetPass calls, 5,438 triangles and 2 static batches. The vestibule approach showed 77 draw calls, 9 SetPass calls and 4,310 triangles. These samples do not establish standalone performance.

Defer enemy navigation and door policy, chase fairness, final furnishing and camera clearances, powered exit and progression integration, and standalone frame-time and performance validation to the later authorized gameplay and performance stages, including W7 navigation and gameplay validation. The current sliding assembly supports isolated validation poses. No production NavMesh bake, power/key gameplay, ending activation or W4 implementation was accepted here.

## Preservation

The isolated scene was clean in Edit Mode with no runtime players or cameras at publication preflight. Production Hospital V2 and compact Ward13, their GUIDs, Build Settings, shared assets, character prefabs and gameplay scripts matched G0. All 43 recovery copies, 1,005 protected dependency/reference files, and the 16 pre-existing retention paths passed revalidation. Raw W3 captures and walkthrough logs remain local. The commit scope is the isolated scene, Editor tools, development materials and mesh, their Unity metadata, and this record.
