# Hospital V2 — Phase 7.2.4D.3.2A workflow verification

**BLOCKED — no suitable installed authoring and export workflow was found.** The three source baselines were independently measured and previewed. The production round trip and reimport acceptance criteria remain untested.

## Approved starting checkpoint

The approved D.3.1 audit was committed and pushed as `d8b756d50f84f021c924035e596c7e8f9928ab40` on `ward13_ai_development`. The actual remote hash matched and the working tree was clean before D.3.2A began. All eleven archived originals matched their SHA-256 records.

## Tools verified

| Tool | Result |
| --- | --- |
| Blender, Assimp, MeshLab, Autodesk tools | No installation or command-line exporter found in PATH, standard install roots, checked application registry entries or checked Steam paths. This inventory does not rule out an undisclosed portable install elsewhere. |
| Python 3.13.7 | Standard library only for this trial. No trimesh, pygltflib, NumPy, PyMeshLab, bpy, Open3D, Pillow or assimp_py found. |
| Node v26.9.0 / npm 12.0.2 | No global glTF or mesh conversion utility listed. npm.cmd provided inventory because the PowerShell npm shim was blocked by execution policy. |
| Existing Ward 13 GLB scripts | Valid inspection and temporary flattened preview buffers. No lossless authoring/export or faithful shader translation. Reused without altering production files. |
| Unity 6000.6.2f1 (770e33f6875c), project Unity MCP | Existing FBX usage and in-memory mesh inspection/rendering. No glTF importer or FBX exporter package in manifest, lock, cache or matching project script search. PreviewRenderUtility verifies source geometry visibility. It does not reimport an exported model or verify production materials and pivots. |

## Executed source-only diagnostic workflow

Workspace `D:/Study/6th Semester/Game/Ward13/Library/Ward13_724D32A/` is ignored by Git and outside Assets. Candidate-specific original directories contain checksum-matched copies. Work directories hold derived flat geometry and preview buffers. The Batch 2 Python GLB inspector and binary preview helper were reused. Nothing was copied into Assets or imported as a Unity asset.

1. Read exact GLB v2 headers, JSON, BIN data, primitive indices and node transforms from the three working copies. Retained source measurements and hierarchy metadata separately.
2. Compute world-space positions in metres by composing the actual glTF node matrices. For the in-memory diagnostic frame reflect Z and reverse triangle winding once. Bounds and the source front/head references agree with the [technical comparison](HOSPITAL_V2_PHASE_7_2_4D3_2A_TECHNICAL_COMPARISON.md). The cart parent matrix already converts its local units and orientation. Applying another unit conversion would be incorrect.
3. Render in isolated Unity PreviewRenderUtility using the previous neutral pipeline. Use 960×640 orthographic front, rear, side, top and three-quarter views from the bounds center. The two neutral directional lights use intensity 1.3 and .7 and Euler angles (37,−36,0) and (19,155,0). Orthographic half-height is .60× the largest model extent. These images recalculate normals and apply flat colors, so the visible preview is a diagnostic derivative. It does not reproduce UV layout, pivot behavior, source normals/tangents, textures, alpha or emissive rendering.
4. No suitable production export was available. There are no import/export settings or reimport results to report. A file copy, JSON repack or untextured mesh buffer cannot establish authoring fidelity. No source-versus-round-trip image pair is claimed.

## Prerequisite for production geometry work

Request the smallest separately approved workflow: verify an existing portable Blender installation if one is available, or approve a single portable Blender authoring workflow with its bundled glTF input/output and an agreed Unity-compatible output route. Prefer a controlled format test rather than adding production project dependencies. For FBX, independently test a deterministic PBR sidecar/reconstruction path if the exported format cannot transfer glTF material semantics. Archive UVs, normals, tangents, material links, image identities, alpha and emission before translation. Use cleared or neutral artwork in isolated tests. Repeat unmodified round trips, compare geometric equivalence and test authored pivots in Unity before classifying a workflow as production-ready.

D.3.2B is awaiting separate authorization. The C02 adaptation, E3 offset, stretcher pole and 4K atlas remain untouched.

[Technical comparison](HOSPITAL_V2_PHASE_7_2_4D3_2A_TECHNICAL_COMPARISON.md) · [Source-only gallery](HOSPITAL_V2_PHASE_7_2_4D3_2A_VISUAL_REVIEW.html)
