# Snowglobe Ascent

**Team / Author (Solo Project — Instructor Approved):**  
- **Full Name:** `[Your Full Name]`  
- **Student Number:** `[Your Student Number]`  
- **GitHub Username:** `cselcuk3`  
- **Repository:** `https://github.com/cselcuk3/SnowglobeAscent`  
- **Gameplay Video (2–3 min):** `[Add video file / link in repository before final submission]`

---

## 1. Mini GDD — Game Overview

* **Genre:** 3D Stylized Winter Parkour Platformer with Dynamic Audio & AI Spirit Pact System
* **Core Premise:** Trapped inside a living winter snowglobe, the player ascends across floating snow platforms, telegraphed 1-second periodic wind-gust pads, rotating ice wheels, a blustery wind corridor, and a spiral crystal tower. Along the way, finite Frost Coins can be wagered at Golden Shrines to negotiate physics-altering **Blessings** paired with real **Curses** (e.g., shrinking to enter the Sealed Shrink Vault or unlocking multi-air-jumps to clear the Glacier Wall). Collecting **3 Main Frost Crystals** (plus **2 Secret Frost Crystals** for a 5-Star Rating) unlocks the Summit Snowflake Portal to escape the dome.
* **Playable Goal & Loop:** Main Menu → Start & Warm-Up Pads → Zone 1–4 Parkour + AI Shrines + 2 Secret Paths → Unlock Summit Portal → Animated 5-Star Victory Screen.
* **Controls:**
  * `W A S D` / Arrow Keys: Move
  * `Mouse Move` / `Scroll`: Orbit & Zoom Camera
  * `Space`: Jump (and Air Jumps when blessed)
  * `Left Shift` / `E`: Dash
  * `F` (near a Golden Shrine): Open AI Blessing Altar
  * `Esc`: Pause Menu (`Resume`, `Restart`, `Controls`, `Main Menu`, `Quit`)
  * `H`: Toggle on-screen controls hint

---

## 2. Audio Design Architecture

* **Audio Mixer (`Assets/_Project/Audio/SnowglobeAudioMixer.mixer`):**
  * **5 Routed Groups:** `Master` → `Music`, `Ambience`, `Foley`, `SFX`, `UI`.
  * **100% Routing Verified:** Every `AudioSource` in `MainLevel.unity` and every runtime-pooled `AudioSource` (`AudioManager`, `PlayerFootstepAudio`, `WorldAudioEmitter3D`, `AudioAreaZone`, `PeriodicWindGust`) is routed to a Mixer group (`0` unrouted sources).
  * **3 Dynamic Snapshots:**
    1. `NormalGameplay`: Balanced gameplay mix (`Music -7.5 dB`, `Ambience -6.0 dB`, `Foley -1.5 dB`, `SFX 0.0 dB`, `UI -2.5 dB`).
    2. `ModalDucking`: Automatically ducks Music (`-16 dB`), Ambience (`-14 dB`), and Foley (`-6 dB`) while Pause Menu or AI Altar UI is open.
    3. `LowHealthTension`: Automatically engages when HP drops to `<= 50%`, pulling Music down (`-13 dB`) to highlight the low-health heartbeat loop.
* **Technical Audio Standard (33 / 33 WAVs Verified):**
  * **Format:** Uncompressed PCM `.wav`, **48,000 Hz**, **16-bit**, normalized to **−1.00 dB** peak, zero leading silence, zero clipping, click-free equal-power crossfaded loops.
  * **2D Stereo vs. 3D Mono:** All world-space sounds (footsteps, landings, dashes, jumps, coins, crystals, hazards, checkpoints, wind gusts, and 3D world loops) are **3D Mono** (`spatialBlend = 1.0`, logarithmic rolloff); Music, Ambience beds, Game-State tension, AI modal cues, and UI sounds are **2D Stereo** (`spatialBlend = 0.0`).
* **Variation System:**
  * `PlayerFootstepAudio.cs` alternates non-repeatingly across **2 own-recorded snow footstep clips** (`foley_player_footstep_01/02.wav`) with randomized pitch (`±9%`), volume (`±12%`), and dynamic player-scale pitch shifting (shrunk players have lighter, higher-pitched steps).
  * `AudioManager.cs` applies subtle pitch jitter to repeated SFX/UI actions and ascending pitch across multi-air-jump chains and victory star pops.
* **8 Distinct Trigger Types Implemented (Minimum Required: 4):**
  1. **UI Hover & Click (`IPointerEnterHandler` / Button Click):** `UIButtonHoverAudio.cs` (on all 23 UI buttons) & `AudioManager.PlayUI`.
  2. **Movement (Stride-Synced Footsteps):** `PlayerFootstepAudio.cs` tracks real ground distance traveled per stride.
  3. **Continuous Speed:** `PlayerFootstepAudio.cs` modulates `sfx_player_speedrush_01.wav` volume & pitch continuously from player velocity (dashes, JumpPads, fast falls).
  4. **Distance (3D World Spatial Loops):** `WorldAudioEmitter3D.cs` across 11 world emitters (2 Altars, 5 Frost Crystals, 3 Rotating Ice Wheels scaled by obstacle speed, 1 Summit Portal scaled by unlock state).
  5. **Entering an Area:** `AudioAreaZone.cs` smoothly crossfades `ambience_windzone_gale_01.wav` inside the Wind Corridor and `ambience_vault_indoor_01.wav` inside the Sealed Shrink Vault.
  6. **Collision / Hazard / Pickup:** JumpPads, Crimson Sweepers (`-50 HP`), Frost Coins, Frost Crystals, landing impacts.
  7. **Key Press / Interaction / Timed Hazard Telegraph:** Jump, Air-Jump, Dash, Altar Open (`F`), Pause (`Esc`), and `PeriodicWindGust.cs` (1.15s warning telegraph → 1.0s lateral push burst on Zone 1 warm-up pads).
  8. **Game State:** Low-Health (`<= 50% HP`) heartbeat loop + `LowHealthTension` Mixer snapshot, Portal Unlock state transition, Victory escape fanfare.

---

## 3. Complete Sound List (33 Implemented Sounds)

> **Own Recordings Highlight (Bonus):** **5 original real-world recordings** mastered in Blender 5.2 (`aud` + NumPy) into **6 final game WAVs** (exceeding the solo minimum of 2 own recordings).

| # | File Name (`Assets/_Project/Audio/`) | Category | 2D / 3D | Loop / OneShot | Mixer Group | Trigger Type | Status | Source / Tool & Prompt |
| :-: | :--- | :--- | :-: | :-: | :-: | :--- | :-: | :--- |
| 1 | `music_snowglobe_theme_01.wav` | Music | 2D Stereo | Loop | Music | Game Start / Gameplay Bed | Implemented | ElevenLabs SFX (`5.0s`, loop): *"Delicate magical winter music box melody with soft celesta chimes and gentle snowy pad, cozy snowglobe theme, seamless loop"* |
| 2 | `ambience_dome_wind_01.wav` | Ambience | 2D Stereo | Loop | Ambience | Continuous Dome Bed (Wind/Fog Scaled) | Implemented | **Own recording** — `[Your Full Name]` (blowing across glass bottle neck, mastered & crossfade-looped in Blender 5.2) |
| 3 | `ambience_windzone_gale_01.wav` | Ambience | 2D Stereo | Loop | Ambience | Entering an Area (`WindCorridor_Zone`) | Implemented | ElevenLabs SFX (`5.0s`, loop): *"Fierce howling icy mountain blizzard gale rushing through frozen canyon, dramatic winter wind loop"* |
| 4 | `ambience_vault_indoor_01.wav` | Ambience | 2D Stereo | Loop | Ambience | Entering an Area (`ShrinkVaultInterior`) | Implemented | ElevenLabs SFX (`5.0s`, loop): *"Quiet cavernous frozen ice chamber interior ambience with subtle muffled crystal resonance, calm indoor room tone loop"* |
| 5 | `foley_player_footstep_01.wav` | Foley | 3D Mono | OneShot | Foley | Movement (Stride Variation 1/2) | Implemented | **Own recording** — `[Your Full Name]` (snow crunch recording 1, trimmed & mastered in Blender 5.2) |
| 6 | `foley_player_footstep_02.wav` | Foley | 3D Mono | OneShot | Foley | Movement (Stride Variation 2/2) | Implemented | **Own recording** — `[Your Full Name]` (snow crunch recording 2, trimmed & mastered in Blender 5.2) |
| 7 | `foley_player_land_01.wav` | Foley | 3D Mono | OneShot | Foley | Collision (Impact-Scaled Landing) | Implemented | ElevenLabs SFX (`0.8s`): *"Single soft heavy boot landing thud into packed winter snow with brief crunch, crisp foley"* |
| 8 | `foley_player_dash_01.wav` | Foley | 3D Mono | OneShot | Foley | Key Press (`Shift` / `E` Dash) | Implemented | ElevenLabs SFX (`0.8s`): *"Fast icy winter cloak fabric whoosh with frosty air burst, short agile dash foley"* |
| 9 | `sfx_player_jump_01.wav` | SFX | 3D Mono | OneShot | SFX | Key Press (`Space` Ground Jump) | Implemented | ElevenLabs SFX (`0.7s`): *"Light snappy winter jump spring off crunchy snow with subtle frosty puff, clean game SFX"* |
| 10 | `sfx_player_airjump_01.wav` | SFX | 3D Mono | OneShot | SFX | Key Press (`Space` Mid-Air Jump, Pitch-Ascending) | Implemented | ElevenLabs SFX (`0.8s`): *"Magical crystalline frosty wing whoosh with delicate sparkling ice chime, mid-air double jump SFX"* |
| 11 | `sfx_player_speedrush_01.wav` | SFX | 3D Mono | Loop | SFX | Speed (Continuous Velocity Rush) | Implemented | ElevenLabs SFX (`4.5s`, loop): *"Continuous rushing cold air stream past ears while falling fast in winter sky, clean aerodynamic speed loop"* |
| 12 | `sfx_jumppad_launch_01.wav` | SFX | 3D Mono | OneShot | SFX | Collision (`JumpPad` Trigger) | Implemented | ElevenLabs SFX (`1.1s`): *"Bouncy crystalline ice spring catapult launch with shimmering upward whoosh, stylized game jump pad SFX"* |
| 13 | `sfx_windgust_telegraph_01.wav` | SFX | 3D Mono | OneShot | SFX | Timed Hazard Warning (`PeriodicWindGust`) | Implemented | ElevenLabs SFX (`1.2s`): *"Rising frosty whistling air intake telegraph signal before a wind gust, crisp winter warning cue"* |
| 14 | `sfx_wind_gust_01.wav` | SFX | 3D Mono | OneShot | SFX | Timed Hazard Active Burst (`PeriodicWindGust`) | Implemented | **Own recording** — `[Your Full Name]` (peak gust surge from glass bottle wind recording, mastered 3D Mono in Blender 5.2) |
| 15 | `sfx_hazard_hit_01.wav` | SFX | 3D Mono | OneShot | SFX | Collision (`Crimson Sweeper` -50 HP) | Implemented | ElevenLabs SFX (`0.9s`): *"Sharp icy crystal shatter impact with dull metallic knock, player takes damage hit SFX"* |
| 16 | `sfx_coin_pickup_01.wav` | SFX | 3D Mono | OneShot | SFX | Collision (`FrostCoin` Pickup) | Implemented | **Own recording** — `[Your Full Name]` (Turkish tea glass clink recording, trimmed & mastered 3D Mono in Blender 5.2) |
| 17 | `sfx_crystal_pickup_01.wav` | SFX | 3D Mono | OneShot | SFX | Collision (`FrostCrystal` Pickup) | Implemented | ElevenLabs SFX (`1.6s`): *"Shimmering harmonic frost crystal chime arpeggio with sparkling glass resonance, magical collectible SFX"* |
| 18 | `sfx_altar_hum_01.wav` | SFX | 3D Mono | Loop | SFX | Distance 3D (`Altar_01`, `Altar_02`) | Implemented | ElevenLabs SFX (`5.0s`, loop): *"Mystical resonant glass shrine harmonic hum with gentle crystalline shimmer, quiet magical winter altar loop"* |
| 19 | `sfx_crystal_shimmer_01.wav` | SFX | 3D Mono | Loop | SFX | Distance 3D (5 `FrostCrystal` Emitters) | Implemented | ElevenLabs SFX (`5.0s`, loop): *"Floating magical ice crystal high delicate sparkling chime hum, ethereal winter beacon loop"* |
| 20 | `sfx_wheel_creak_01.wav` | SFX | 3D Mono | Loop | SFX | Distance 3D + Speed (`WarmupWheel_Ki`, `Wheel_RouteA_01/02`) | Implemented | ElevenLabs SFX (`5.0s`, loop): *"Heavy slow rotating frozen ice mechanism grinding and creaking softly in cold wind, mechanical winter loop"* |
| 21 | `sfx_portal_hum_01.wav` | SFX | 3D Mono | Loop | SFX | Distance 3D + Game State (`SummitSnowflakePortal`) | Implemented | ElevenLabs SFX (`5.0s`, loop): *"Ethereal shimmering winter snowflake portal energy hum with deep airy frost resonance, seamless loop"* |
| 22 | `sfx_checkpoint_activate_01.wav` | SFX | 3D Mono | OneShot | SFX | Collision / Trigger (`Checkpoint`) | Implemented | ElevenLabs SFX (`1.4s`): *"Lantern igniting softly with bright crystalline frost bell chime, winter checkpoint activated game SFX"* |
| 23 | `sfx_respawn_frost_01.wav` | SFX | 3D Mono | OneShot | SFX | Game State (Player Respawn) | Implemented | ElevenLabs SFX (`1.4s`): *"Swirling icy wind reforming with shimmering snow sparkle sweep, magical winter respawn game SFX"* |
| 24 | `sfx_gamestate_lowhealth_01.wav` | SFX | 2D Stereo | Loop | SFX | Game State (`HP <= 50%` + Snapshot) | Implemented | ElevenLabs SFX (`4.0s`, loop): *"Deep slow muffled icy heartbeat pulse with faint frosty tinnitus hum, low health game tension loop, no melody"* |
| 25 | `sfx_altar_open_01.wav` | SFX | 2D Stereo | OneShot | SFX | Key Press / Interaction (`F` at Altar) | Implemented | ElevenLabs SFX (`1.5s`): *"Ancient crystalline ice shrine awakening chime with resonant glass bell shimmer, fantasy game altar open sound"* |
| 26 | `sfx_pact_accepted_01.wav` | SFX | 2D Stereo | OneShot | SFX | Game State (AI Blessing Applied) | Implemented | ElevenLabs SFX (`1.8s`): *"Warm triumphant magical frost chord with sparkling crystal chime bloom, blessing pact accepted game sound"* |
| 27 | `sfx_pact_rejected_01.wav` | SFX | 2D Stereo | OneShot | SFX | Game State (AI Pact Rejected) | Implemented | ElevenLabs SFX (`1.4s`): *"Cold brittle cracking ice discord with hollow glass thud, magic curse or rejected wish game sound"* |
| 28 | `sfx_globe_shake_01.wav` | SFX | 2D Stereo | OneShot | SFX | Game State (Curse Globe Shake Event) | Implemented | ElevenLabs SFX (`1.8s`): *"Giant glass snowglobe shaking with swirling blizzard whoosh and tinkling ice crystals rattling inside"* |
| 29 | `sfx_portal_unlock_01.wav` | SFX | 2D Stereo | OneShot | SFX | Game State (3/3 Crystals → Portal Unlocked) | Implemented | ElevenLabs SFX (`2.2s`): *"Grand harmonic ice chimes unlocking a glowing winter snowflake portal with ascending resonant crystalline chord"* |
| 30 | `sfx_victory_fanfare_01.wav` | SFX | 2D Stereo | OneShot | SFX | Game State (Victory Escape) | Implemented | ElevenLabs SFX (`3.2s`): *"Joyful bright winter music box and sparkling celesta victory fanfare chord with shimmering frost bells, game level complete"* |
| 31 | `ui_button_hover_01.wav` | UI | 2D Stereo | OneShot | UI | UI Hover (23 Buttons via `UIButtonHoverAudio`) | Implemented | **Own recording** — `[Your Full Name]` (fingernail tap on packing tape, trimmed & mastered 2D Stereo in Blender 5.2) |
| 32 | `ui_button_click_01.wav` | UI | 2D Stereo | OneShot | UI | UI Click (All Menu & Altar Buttons) | Implemented | ElevenLabs SFX (`0.5s`): *"Crisp clean frosted ice crystal tap click, minimal winter game UI button press sound, short snappy attack"* |
| 33 | `ui_pause_toggle_01.wav` | UI | 2D Stereo | OneShot | UI | Key Press / UI State (`Esc` Pause Toggle) | Implemented | ElevenLabs SFX (`0.6s`): *"Soft delicate frosted glass whoosh tap, clean minimal winter UI pause menu toggle sound"* |

---

## 4. Credits & Licences

* **Own Recordings (5 raw recordings → 6 WAVs):** Recorded and mastered by `[Your Full Name]` (`cselcuk3`) for academic project use (CC0 / Project Original).
* **AI-Generated Audio (27 WAVs):** Generated via **ElevenLabs Sound Effects API** (`text_to_sound_effects`) for non-commercial academic project use, mastered to 48 kHz / 16-bit / −1 dB WAV with Blender 5.2 and `AudioMasteringTool.cs`.
* **3D Models & Environment:** Custom stylized winter environment kit and explorer character modeled in **Blender 5.2** specifically for *Snowglobe Ascent*.
* **Engine & Official Unity Packages:**
  * Unity `6000.7.1f1` (Unity 6.7 LTS) · Universal Render Pipeline (`URP 17.7.0`)
  * `com.unity.cinemachine` (`6.7.0`), `com.unity.cloud.gltfast` (`6.22.0`), `com.unity.probuilder` (`6.1.4`), `com.unity.inputsystem` (`6.7.0`), `com.unity.ugui` (`2.7.0`)

---

## 5. How to Run the Project

1. Clone this repository and open `SnowglobeAscent` in **Unity 6.7 LTS (`6000.7.1f1`)**.
2. Open `Assets/_Project/Scenes/MainLevel.unity` and press **Play** (headphones recommended to hear full 3D spatialization, area ambience crossfades, and dynamic Mixer snapshots).
3. *(Optional for Live Cloud AI Shrines)* Place a plain text file named `api_key.txt` with a Google Gemini or OpenAI key in the project root (ignored by `.gitignore`). Without it, **Offline Spirit Mode** works immediately with 3 coin-priced parametric pacts.
