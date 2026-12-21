# Snowglobe Ascent · AI Prompt Log (`docs/prompt_log.md`)

> Course Requirement: Log AI tool usage across development (date, tool, prompt summary, result, and what we reviewed/changed).

| Date | Phase | Tool / Model | Prompt Summary | Result | What We Reviewed / Changed |
| :--- | :--- | :--- | :--- | :--- | :--- |
| 22.12.2026 | Phase 0 | Antigravity (Gemini) | Create Unity 6.7 URP project `SnowglobeAscent`, install `glTFast`, `Cinemachine`, `ProBuilder`, set up `_Project` folder hierarchy, import `Winter_Tree.fbx`, `Kartanesi_sus.gltf`, and `Exportspheresky.gltf`, configure `.gitignore` for `api_key.txt`, and create `MainLevel.unity`. | Created clean Unity 6 URP structure, extracted embedded winter dome panorama from `Exportspheresky.gltf`, secured `.gitignore` against secret leaks, initialized `MainLevel.unity`. | Verified Unity Console (0 errors), inspected imported model bounds, and verified `.gitignore` excludes `api_key.txt`. |
| 22.12.2026 | Phase 1 | Antigravity (Gemini) | Implement `GameManager`, `CheckpointSystem`, `CheckpointPad`, `DeathZone`, `PlayerController` (coyote time, jump buffer, dash, platform carry, parametric AI modifiers), and `ThirdPersonCamera` (wall-clip SphereCast, shake, exterior Snowglobe orbit). | Built complete movement & respawn architecture with stylized explorer model, ground landing ring, and test courtyard. | Replaced `renderer.material` edit-mode leak with `MaterialPropertyBlock`; caught floating player over scaled Cylinder `CapsuleCollider` via Multi-Angle screenshot and switched to `MeshCollider`. |
