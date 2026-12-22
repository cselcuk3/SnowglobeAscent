# Snowglobe Ascent

**Author:** C. Selcuk (`cselcuk3`) — Solo Project  
**Course:** Game Studio: AI in Game Development (Final Project, 2026)  
**Pitch:** Trapped inside a living winter snowglobe, conquer demanding rotating-wheel, winter-tree, windy-corridor, and spiral-tower parkour—manage finite Frost Coins to wager with an AI Altar Spirit that trades physics-bending **Blessings** for real **Curses**—collect 3 Main + 2 Secret Frost Crystals for a 5-Star Victory Rating, and escape through the Summit Snowflake Portal.

---

## 1. How to Run the Game (Clean Windows PC)

1. Extract `SnowglobeAscent` build folder to any directory on Windows 10/11 (no Unity installation required).
2. *(Optional for Live Cloud AI)* Place a plain text file named `api_key.txt` containing a single Google Gemini API key (`AIza...`) or OpenAI API key (`sk-...`) directly beside `SnowglobeAscent.exe` (or in the Unity project root when running inside the Editor).
   * **Offline Ready:** If `api_key.txt` is omitted or there is no internet connection, the game never freezes and automatically runs in **Offline Spirit Mode** with 3 coin-priced parametric pacts (`Lunar Eclipse [2 Coins]`, `Frozen Gears [3 Coins]`, `Sky Sovereign [10 Coins]`).
3. Double-click `SnowglobeAscent.exe` (or open `Assets/_Project/Scenes/MainLevel.unity` in Unity 6.7 LTS and press **Play**).
4. **Controls:**
   * `W A S D` / Arrow Keys: Move
   * `Mouse Move` / `Scroll`: Orbit & Zoom Camera
   * `Space`: Jump (and Air Jumps if blessed)
   * `Left Shift` / `E`: Dash
   * `F` (near a Golden Altar): Open AI Blessing Altar
   * `Esc`: Pause Menu (`Resume`, `Restart`, `Controls`, `Main Menu`, `Quit`)
   * `H`: Toggle on-screen controls hint

---

## 2. Runtime AI Feature (`A1–A7`)

* **Model & Mode:** Cloud LLM via async HTTPS `UnityWebRequest` (`10s` timeout, non-blocking waiting UI — `A5`). Auto-detects **Google Gemini (`gemini-3.5-flash-lite`)** or **OpenAI (`gpt-4o-mini`)** from external `api_key.txt` (`A6`, ignored in `.gitignore`).
* **Parametric World Engine (`A1`, `A2`):** Players type any natural-language wish (English or Turkish). The model proposes 18 continuous physics, obstacle, and weather parameters (`playerScale`, `moveSpeedMult`, `jumpMult`, `extraAirJumps`, `gravityMult`, `dashEnabled`, `dashPowerMult`, `groundFrictionMult`, `bounciness`, `obstacleSpeedMult`, `jumpPadMult`, `spawnIceBridge`, `crumbleDelaySec`, `windForceMult`, `fogDensity`, `snowIntensity`, `globeShakeInterval`, `skyTintHex`).
* **Code Decides (`A4`):** `PactValidator.cs` strips markdown fences, parses JSON safely, enforces **5 Forbidden Laws** (no teleporting/instant win, no deleting obstacles/locks, no invincibility, no zero-curse freebies, no engine-breaking values), clamps every number to playable bounds, and computes a C# **Blessing vs. Curse Trade-Off Budget** that automatically injects balanced curses against prompt injection.
* **Offline Fallback (`A3`):** Missing key, offline status, timeout, or bad JSON switches smoothly to **Offline Spirit Mode** with 3 handcrafted parametric pacts plus a `Reset Active Pact` button to prevent soft-locks.
* **Metrics (`A7`):** `LLMClient.cs` logs per-call latency (ms), estimated tokens (~650 tokens/request), and estimated cost (~`$0.0002` per bargain, `< $0.001` per 3-bargain session) to Console without ever printing the API key.

---

## 3. Unity Version & Official Packages Used

* **Engine:** Unity 6.7 LTS (`6000.7.1f1`) · Universal Render Pipeline (`URP 17.7.0`)
* **Packages (Official Unity Registry):**
  * `com.unity.render-pipelines.universal` (`17.7.0`)
  * `com.unity.cinemachine` (`6.7.0`)
  * `com.unity.cloud.gltfast` (`6.22.0`)
  * `com.unity.probuilder` (`6.1.4`)
  * `com.unity.inputsystem` (`6.7.0`)
  * `com.unity.ugui` (`2.7.0` — TextMeshPro)

---

## 4. Known Bugs & Optional Polish Notes

* **Known Blocker Bugs:** None (0 Console errors, 0 missing/pink materials across 712 scene renderers, full online & offline standalone Windows x64 build verified).
* **Optional Customization Notes:**
  * `M_SnowglobeDome_Interior` includes an exposed `_BaseMap` slot pre-populated with the extracted winter panorama so an alternate sky texture can be swapped in with one click.
  * All 18 audio slots on `---SYSTEMS--- -> AudioManager` are pre-populated with clean locally-synthesized `.wav` clips and ready for one-click ElevenLabs audio swaps.
