# Snowglobe Ascent · Assets & Licences Table (`docs/assets_and_licences.md`)

> Course Requirement (G9 & Report Section 5): Every third-party, exported, or AI-assisted asset with source, license, and edit status.

| Asset Name | Category | Source | Licence | Edited? | Notes |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `Winter_Tree.fbx` | 3D Environment Mesh | Custom/Project Roblox Export (`Winter_Tree`) | Project Author / Custom Export | Yes | Rescaled to Unity meters & fitted with clean primitive trunk/branch colliders |
| `Kartanesi_sus.gltf` | 3D Landmark Mesh | Custom/Project Roblox Export (Glowing Snowflake) | Project Author / Custom Export | Yes | Imported via `glTFast`, paired with Unity URP HDR Emissive material & sparkle VFX |
| `Exportspheresky.gltf` / `SnowglobeDome_Panorama.png` | Dome Sky Panorama Texture | Poly Haven Winter Panorama (via `Exportspheresky.gltf`) | CC0 1.0 (Public Domain) | Yes | Extracted embedded equirectangular texture for `M_SnowglobeDome_Interior` (`Cull Front` URP shader, replaceable `_BaseMap`) |
| Unity 6 URP, Cinemachine, ProBuilder, glTFast, Input System, uGUI/TMP | Engine & Official Packages | Unity Registry (Official) | Unity Companion / Apache-2.0 (`glTFast`) | No | Installed strictly via official Unity Package Manager |
| Antigravity (Gemini) | Development AI Assistant | Google DeepMind | Commercial / Course-disclosed Dev Tool | Yes | Assisted C# scripts (each marked with top-of-file header), shaders, and scene tooling |
| Gemini 2.5 Flash / OpenAI `gpt-4o-mini` (Runtime LLM) | Runtime AI Model (`A1–A7`) | Google Gemini API / OpenAI API (Cloud HTTPS) | API Terms of Service (Cloud; external key, not bundled) | Yes | Wrapped with strict C# `PactValidator` (5 Unallowed Rules, clamping, trade-off budget) and Offline Fallback |
| `SnowglobeDomeInterior.shader`, `SnowglobeGlassShell.shader`, `T_SoftParticle.png` & URP Particle VFX | Custom Shaders & Native VFX | Custom Project Asset (Unity URP ShaderLab / C#) | Project Author (Original) | Yes | Custom `Cull Front` panorama dome with swappable `_BaseMap`, Fresnel glass shell, and LLM-driven Snow/Wind/Sparkle/Rune/Burst VFX |
| 16 Synthesized Winter & UI `.wav` Clips (`Assets/_Project/Audio/`) | Ambient Wind & Gameplay SFX (`G6`) | Procedurally Synthesized Locally in Unity C# | CC0 1.0 / Project Author (Original) | Yes | Covers all 16 gameplay/AI/UI events; cleanly swappable via Inspector slots on `AudioManager` for ElevenLabs upgrades |
| 9 Stylized Winter Kit Meshes (`Assets/_Project/Models/BlenderKit/*.glb`) | 3D Environment & Parkour Kit | Custom Modeled in Blender 5.2 LTS via Blender MCP | Project Author (Original) | Yes | `IslandDisc`, `IceBlock`, `GlacierSpireTower`, `IceWheel`, `SummitPortalArch`, `BlessingAltar`, `LanternPost`, `FrostCrystal`, `Snowman` (zero cameras/lights exported, original Unity colliders preserved) |
