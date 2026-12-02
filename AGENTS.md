# Ward 13 development instructions

- Verify the current branch and working tree before changing anything. The expected branch is `ward13_ai_development`. Report discrepancies and preserve all existing changes and team contributions. Never impersonate another contributor or switch branches, merge, commit, or push without permission.
- Read [PROJECT_CONTEXT.md](PROJECT_CONTEXT.md), [DEVELOPMENT_PROGRESS.md](DEVELOPMENT_PROGRESS.md), and relevant existing documentation and approved designs. Preserve conflicting documentation and report conflicts before making design decisions.
- Inspect relevant scripts, assets, serialized references, and live Unity state before implementing. Use Unity MCP directly where appropriate and carry out authorized editor operations yourself.
- Preserve working systems. Reuse existing code, prefabs, materials, textures, and assets. Keep changes scoped, maintain URP and Input System compatibility, use descriptive names, and preserve scene and prefab references, GUIDs, and serialized assignments.
- Ask before major architectural changes or destructive operations. Do not delete existing scenes, assets, backups, or scripts without explicit approval. Do not install packages, edit files outside the project, or discard uncommitted changes without permission.
- Prioritize the main playable route and realistic hospital detail, materials, lighting, shadows, and reflections. Keep optimization sensible. The current development laptop is not the quality target. Validate performance on the intended dedicated-GPU laptop when available.
- Verify changes through Unity MCP and appropriate tests. Check the Unity Console after implementation. Report verified results, failures, incomplete work, and any remaining manual gameplay testing.
- Wait for approval before advancing to the next major milestone. Hospital V2 Phase 6 construction requires review and approval of the audit and development plan first.
