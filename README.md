# Snowglobe Ascent

Trapped inside a living winter snowglobe, you ascend icy parkour islands, wager finite Frost Coins with a glass-shrine spirit, and listen closely to environmental audio cues to gather 3 Frost Crystals and escape through the Summit Portal.

* **Gameplay & Audio Showcase Video (2m 50s):** [`Snowglobe_Ascent_Audio_Design.mp4`](./Snowglobe_Ascent_Audio_Design.mp4) *(1080p HD · 48 kHz Stereo Audio)*

---

## Team

| Name | Student No | GitHub | Role |
|---|---|---|---|
| [Cuma Selçuk Kulaksız] | [240404050] | cselcuk3 | Solo Developer — Sound Design, Own Recordings, Unity Audio Integration, Mixing, Level & Gameplay |

*(Solo project — instructor approved)*

---

## 1. Concept

**Snowglobe Ascent** is a short 3D stylized winter parkour platformer set inside a giant snowglobe dome. The player jumps, dashes, and navigates across floating snowy islands, telegraphed wind-gust platforms, rotating ice wheels, a blustery wind corridor, and a spiral crystal tower. Along the way, finite Frost Coins can be wagered at Golden Shrines to negotiate physics-altering Blessings (such as shrinking to enter a sealed ice vault or unlocking multi-air-jumps to clear a glacier wall) paired with dynamic winter Curses. The goal is to collect **3 Main Frost Crystals** (plus **2 optional Secret Frost Crystals** for a 5-Star Rating), unlock the Summit Snowflake Portal, and escape the snowglobe.

---

## 2. Genre & Mood

* **Genre:** 3D Stylized Parkour Platformer with Dynamic Audio & Interactive Shrine Pacts.
* **Mood:** Crisp, atmospheric, magical winter wonder blended with focused vertical tension—cozy music-box chimes and crunchy snow footsteps at rest, contrasting with howling blizzards, creaking frozen mechanisms, and a muffled icy heartbeat when injured.

---

## 3. Core Loop

Explore winter islands → read visual & audio hazard cues (wind-gust telegraph, rotating ice wheels, crimson sweepers) → collect Frost Coins & Main/Secret Frost Crystals → wager coins at Golden Shrines for Blessings/Curses → unlock the Summit Snowflake Portal → escape for a 1–5 Star Victory Rating.

---

## 4. Controls

| Key | Action |
|---|---|
| `W A S D` / Arrow Keys | Move |
| `Mouse Move` / `Scroll` | Orbit & Zoom Camera |
| `Space` | Jump (and Mid-Air Jumps when blessed) |
| `Left Shift` / `E` | Frost Dash |
| `F` | Interact with Golden Shrine Altar (when nearby) |
| `Esc` | Pause / Resume Menu |
| `H` | Toggle On-Screen Controls Hint |

---

## 5. Scope

* **Game Size:** One self-contained playable snowglobe level (`MainLevel.unity`) structured into 4 clear ascent zones plus 2 optional secret branches, taking roughly **3–6 minutes** from Main Menu to the animated 5-Star Victory screen.
* **Audio Scope:** **33 final WAV assets** (48 kHz, 16-bit PCM, −1.0 dB normalized, zero leading silence, click-free loops), routed 100% through `SnowglobeAudioMixer` (`Music`, `Ambience`, `Foley`, `SFX`, `UI` + 3 dynamic snapshots: `NormalGameplay`, `ModalDucking`, `LowHealthTension`), covering **8 distinct trigger types** and **5 original own recordings** (well above the solo minimum of 2).
* **What is NOT in the game:** No combat/enemies, no multiplayer, no multi-level campaign, no dialogue/voice acting, and no inventory crafting—keeping the scope tightly focused on clean parkour flow and rich interactive sound design.

---

## 6. Audio Vision

* **What does the world sound like?**  
  Inside the dome, a delicate winter music-box melody welcomes the player in the Main Menu, then gently recedes into the background during active gameplay while a soft, peaceful snowy outdoor air ambience (`ambience_winter_snowfall_01.wav`) fades in underneath. Every footstep crunches crisply in snow with pitch and volume variation, while entering specific spaces shifts the acoustic world—an intense howling gale sweeps through the open Wind Corridor, whereas stepping inside the Sealed Shrink Vault muffles the outside storm into quiet crystalline chamber resonance.
* **What are the 3 most important sounds, and why?**
  1. **Telegraphed Wind Gust Warning & Active Burst (`sfx_windgust_telegraph_01.wav` + `sfx_wind_gust_01.wav`):** Warns the player 1.15 seconds before the Zone 1 warm-up pads blast them sideways off the ledge, turning sound into an active survival mechanic.
  2. **Snow Footsteps & Continuous Speed Wind Rush (`foley_player_footstep_01/02.wav` + `sfx_player_speedrush_01.wav`):** Grounds every stride in tactile winter foley (shifting pitch when the player shrinks) and communicates airtime/velocity continuously during JumpPad launches and high falls.
  3. **Layered Outdoor & Area Ambience (`ambience_winter_snowfall_01.wav`, `ambience_windzone_gale_01.wav`, `ambience_vault_indoor_01.wav`):** Establishes the snowglobe's sense of place and spatial contrast between peaceful falling snow, exposed windy corridors, and sheltered icy interiors.
* **How does sound help the player play (listening alone)?**
  * **Hazard Timing:** Hearing the rising whistling telegraph lets the player jump off a Zone 1 pad before the 1-second wind burst pushes them into the void.
  * **3D Navigation:** 3D Mono spatial loops guide the player toward nearby Golden Shrines, hidden Frost Crystals, the rotating ice wheels (whose creaking pitch speeds up or slows down with active curses), and the Summit Portal (whose hum rises harmonically once unlocked).
  * **Player & Game State Feedback:** At `<= 50% HP`, the Mixer smoothly transitions to `LowHealthTension` (ducking music and pulsing a muffled icy heartbeat), while ascending air-jump chimes let the player count remaining mid-air jumps by ear without looking at the HUD.

---

## 7. Sound List

All 33 files are located in `Assets/_Project/Audio/` and mastered to **WAV · 48 kHz · 16-bit · −1.0 dB · Mono (3D) / Stereo (2D)**.

| # | Sound | Category | Trigger | Where / When | Source | Why | Status |
|---|---|---|---|---|---|---|---|
| 1 | Snowglobe Theme (`music_snowglobe_theme_01.wav`, 2D Stereo Loop) | Music | Always on / Game state (ducked in Pause, Altar & Low HP) | Main Menu & Gameplay (`Music` group) | AI – ElevenLabs SFX, prompt: *"Delicate magical winter music box melody with soft celesta chimes and gentle snowy pad, cozy snowglobe theme, seamless loop"* | Establishes magical winter snowglobe mood | Final |
| 2 | Winter Snowfall Air (`ambience_winter_snowfall_01.wav`, 2D Stereo Loop) | Ambience | Game state (silent on Main Menu; gently fades in during Gameplay, intensifies with blizzard/fog curses) | Outdoor snowglobe gameplay (`Ambience` group) | AI – ElevenLabs SFX, prompt: *"Soft quiet peaceful winter snowfall air ambience in a still snowy forest, ultra gentle frosty breeze hush, calm subtle outdoor winter room tone loop, no melody, no harsh wind"* | Gives peaceful, airy winter depth during gameplay while keeping Main Menu pure music box | Final |
| 3 | Wind Corridor Gale (`ambience_windzone_gale_01.wav`, 2D Stereo Loop) | Ambience | Enter area (`AudioAreaZone`) | Entering `WindCorridor_Zone` (`Ambience` group) | AI – ElevenLabs SFX, prompt: *"Fierce howling icy mountain blizzard gale rushing through frozen canyon, dramatic winter wind loop"* | Signals dangerous high-wind corridor via smooth crossfade | Final |
| 4 | Shrink Vault Interior (`ambience_vault_indoor_01.wav`, 2D Stereo Loop) | Ambience | Enter area (`AudioAreaZone`) | Entering `Secret_02_ShrinkTunnel` interior (`Ambience` group) | AI – ElevenLabs SFX, prompt: *"Quiet cavernous frozen ice chamber interior ambience with subtle muffled crystal resonance, calm indoor room tone loop"* | Contrasts sheltered indoor secret vault against outdoor storm | Final |
| 5 | Snow Footstep 1 (`foley_player_footstep_01.wav`, 3D Mono) | Foley | Movement (stride distance, random variation + pitch/vol/scale jitter) | Player walking/running on snow (`Foley` group) | Own recording ([Your Full Name]) — snow crunch recording 1, trimmed & mastered in Blender 5.2 | Tactile grounded snow movement feedback (variation 1 of 2) | Final |
| 6 | Snow Footstep 2 (`foley_player_footstep_02.wav`, 3D Mono) | Foley | Movement (stride distance, random variation + pitch/vol/scale jitter) | Player walking/running on snow (`Foley` group) | Own recording ([Your Full Name]) — snow crunch recording 2, trimmed & mastered in Blender 5.2 | Prevents robotic repetition during footsteps (variation 2 of 2) | Final |
| 7 | Snow Landing (`foley_player_land_01.wav`, 3D Mono) | Foley | Collision (impact velocity scaled) | Player lands on any platform (`Foley` group) | AI – ElevenLabs SFX, prompt: *"Single soft heavy boot landing thud into packed winter snow with brief crunch, crisp foley"* | Communicates jump weight and fall height on impact | Final |
| 8 | Frost Dash Cloak (`foley_player_dash_01.wav`, 3D Mono) | Foley | Key press (`Left Shift` / `E`) | Player triggers Frost Dash (`Foley` group) | AI – ElevenLabs SFX, prompt: *"Fast icy winter cloak fabric whoosh with frosty air burst, short agile dash foley"* | Snappy kinetic feedback for burst dash movement | Final |
| 9 | Ground Jump (`sfx_player_jump_01.wav`, 3D Mono) | SFX | Key press (`Space` while grounded) | Player leaps off a platform (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Light snappy winter jump spring off crunchy snow with subtle frosty puff, clean game SFX"* | Instant responsive jump confirmation | Final |
| 10 | Mid-Air Jump (`sfx_player_airjump_01.wav`, 3D Mono) | SFX | Key press (`Space` mid-air, ascending pitch per air-jump) | Player uses blessed double/multi-jump (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Magical crystalline frosty wing whoosh with delicate sparkling ice chime, mid-air double jump SFX"* | Differentiates blessed mid-air jumps from ground jumps and counts jumps by ear | Final |
| 11 | Speed Wind Rush (`sfx_player_speedrush_01.wav`, 3D Mono Loop) | SFX | Speed (continuous velocity-driven volume & pitch) | High-speed JumpPad arcs, dashes, and fast falls (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Continuous rushing cold air stream past ears while falling fast in winter sky, clean aerodynamic speed loop"* | Conveys airborne speed and vertical drop sensation | Final |
| 12 | JumpPad Launch (`sfx_jumppad_launch_01.wav`, 3D Mono) | SFX | Collision (`JumpPad` trigger) | Player steps onto a cyan JumpPad (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Bouncy crystalline ice spring catapult launch with shimmering upward whoosh, stylized game jump pad SFX"* | Energetic launch cue for long ballistic arcs | Final |
| 13 | Wind Gust Warning Signal (`sfx_windgust_telegraph_01.wav`, 3D Mono) | SFX | Timed hazard telegraph (`PeriodicWindGust`) | 1.15s before gust fires on Zone 1 `WarmupPad_01` & `WarmupPad_02` (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Rising frosty whistling air intake telegraph signal before a wind gust, crisp winter warning cue"* | Warns player to vacate the platform before being pushed off | Final |
| 14 | Active Wind Gust Burst (`sfx_wind_gust_01.wav`, 3D Mono) | SFX | Timed hazard burst (`PeriodicWindGust`) | 1.0s active push phase on Zone 1 `WarmupPad_01` & `WarmupPad_02` (`SFX` group) | Own recording ([Your Full Name]) — blowing across a glass bottle neck, peak gust burst mastered 3D Mono in Blender 5.2 | Clearly marks the active 1-second lateral push hazard | Final |
| 15 | Hazard Hit (`sfx_hazard_hit_01.wav`, 3D Mono) | SFX | Collision (`Crimson Sweeper` -50 HP) | Player struck by rotating crimson hazard (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Sharp icy crystal shatter impact with dull metallic knock, player takes damage hit SFX"* | Unmistakable pain/damage impact cue | Final |
| 16 | Frost Coin Pickup (`sfx_coin_pickup_01.wav`, 3D Mono) | SFX | Collision (`FrostCoin` trigger) | Player collects any of the 18 Frost Coins (`SFX` group) | Own recording ([Your Full Name]) — Turkish tea glass clink, trimmed & mastered 3D Mono in Blender 5.2 | Crisp, rewarding glassy chime for currency collection | Final |
| 17 | Frost Crystal Pickup (`sfx_crystal_pickup_01.wav`, 3D Mono) | SFX | Collision (`FrostCrystal` trigger) | Player collects Main or Secret Frost Crystal (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Shimmering harmonic frost crystal chime arpeggio with sparkling glass resonance, magical collectible SFX"* | Celebrates major progression and secret crystal discovery | Final |
| 18 | Shrine Altar Hum (`sfx_altar_hum_01.wav`, 3D Mono Loop) | SFX | Distance (3D spatial loop) | Around `Altar_01` and `Altar_02` (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Mystical resonant glass shrine harmonic hum with gentle crystalline shimmer, quiet magical winter altar loop"* | Draws player toward interactive AI Shrines by ear | Final |
| 19 | Crystal Beacon Shimmer (`sfx_crystal_shimmer_01.wav`, 3D Mono Loop) | SFX | Distance (3D spatial loop) | Around all 5 Main & Secret `FrostCrystal` objects (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Floating magical ice crystal high delicate sparkling chime hum, ethereal winter beacon loop"* | Helps player locate main and secret crystals via 3D audio | Final |
| 20 | Ice Wheel Creak (`sfx_wheel_creak_01.wav`, 3D Mono Loop) | SFX | Distance (3D) + Obstacle speed modulation | `WarmupWheel_Ki`, `Wheel_RouteA_01`, `Wheel_RouteA_02` (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Heavy slow rotating frozen ice mechanism grinding and creaking softly in cold wind, mechanical winter loop"* | Audibly signals rotating platform hazards and slows/speeds with AI curses | Final |
| 21 | Summit Portal Hum (`sfx_portal_hum_01.wav`, 3D Mono Loop) | SFX | Distance (3D) + Game state (locked vs unlocked pitch/vol) | `SummitSnowflakePortal` at tower summit (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Ethereal shimmering winter snowflake portal energy hum with deep airy frost resonance, seamless loop"* | Anchors the final goal and intensifies once unlocked | Final |
| 22 | Checkpoint Activated (`sfx_checkpoint_activate_01.wav`, 3D Mono) | SFX | Collision (entering checkpoint lantern) | Activating any Zone checkpoint (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Lantern igniting softly with bright crystalline frost bell chime, winter checkpoint activated game SFX"* | Reassuring confirmation that spawn progress is saved | Final |
| 23 | Frost Respawn (`sfx_respawn_frost_01.wav`, 3D Mono) | SFX | Game state (player respawn) | Returning to checkpoint after void fall or 0 HP (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Swirling icy wind reforming with shimmering snow sparkle sweep, magical winter respawn game SFX"* | Smooth non-jarring reset audio back into gameplay | Final |
| 24 | Low Health Heartbeat (`sfx_gamestate_lowhealth_01.wav`, 2D Stereo Loop) | SFX | Game state (`HP <= 50%` + `LowHealthTension` Mixer snapshot) | Whenever player health is at or below 50% (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Deep slow muffled icy heartbeat pulse with faint frosty tinnitus hum, low health game tension loop, no melody"* | Creates urgency and warns player one more hit is fatal | Final |
| 25 | Shrine Altar Open (`sfx_altar_open_01.wav`, 2D Stereo) | SFX | Key press / Interaction (`F` near Altar + `ModalDucking`) | Opening the AI Blessing Altar modal (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Ancient crystalline ice shrine awakening chime with resonant glass bell shimmer, fantasy game altar open sound"* | Marks transition into the mystical spirit bargain UI | Final |
| 26 | Pact Accepted (`sfx_pact_accepted_01.wav`, 2D Stereo) | SFX | Game state (blessing & curse applied) | Spirit grants a valid parametric pact (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Warm triumphant magical frost chord with sparkling crystal chime bloom, blessing pact accepted game sound"* | Rewards player with dramatic magical confirmation | Final |
| 27 | Pact Rejected (`sfx_pact_rejected_01.wav`, 2D Stereo) | SFX | Game state (forbidden wish rejected) | Spirit rejects a rule-breaking wish (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Cold brittle cracking ice discord with hollow glass thud, magic curse or rejected wish game sound"* | Clear negative feedback when a wish violates the 5 Laws | Final |
| 28 | Snowglobe Shake (`sfx_globe_shake_01.wav`, 2D Stereo) | SFX | Game state (timed globe-shake curse) | Periodic globe-shake curse impulse triggers (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Giant glass snowglobe shaking with swirling blizzard whoosh and tinkling ice crystals rattling inside"* | Reinforces the physical sensation of the snowglobe shaking | Final |
| 29 | Summit Portal Unlock (`sfx_portal_unlock_01.wav`, 2D Stereo) | SFX | Game state (3/3 Main Crystals collected) | Collecting the 3rd Main Frost Crystal (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Grand harmonic ice chimes unlocking a glowing winter snowflake portal with ascending resonant crystalline chord"* | Announces globally that the summit escape portal is open | Final |
| 30 | Victory Escape Fanfare (`sfx_victory_fanfare_01.wav`, 2D Stereo) | SFX | Game state (entering unlocked Summit Portal) | Reaching victory & 5-Star Rating screen (`SFX` group) | AI – ElevenLabs SFX, prompt: *"Joyful bright winter music box and sparkling celesta victory fanfare chord with shimmering frost bells, game level complete"* | Celebratory musical resolution to the ascent | Final |
| 31 | UI Button Hover (`ui_button_hover_01.wav`, 2D Stereo) | UI | UI hover (`IPointerEnterHandler` on all 23 buttons) | Moving cursor over any Menu, Pause, Altar, or Victory button (`UI` group) | Own recording ([Your Full Name]) — fingernail tap on packing tape, trimmed & mastered 2D Stereo in Blender 5.2 | Crisp tactile pointer feedback across all menus | Final |
| 32 | UI Button Click (`ui_button_click_01.wav`, 2D Stereo) | UI | UI click (`Button.onClick`) | Clicking any UI button (`UI` group) | AI – ElevenLabs SFX, prompt: *"Crisp clean frosted ice crystal tap click, minimal winter game UI button press sound, short snappy attack"* | Clean frosty confirmation on every UI press | Final |
| 33 | UI Pause Toggle (`ui_pause_toggle_01.wav`, 2D Stereo) | UI | Key press / UI state (`Esc` + `ModalDucking`) | Opening or closing the Pause Menu (`UI` group) | AI – ElevenLabs SFX, prompt: *"Soft delicate frosted glass whoosh tap, clean minimal winter UI pause menu toggle sound"* | Audibly frames pausing/resuming alongside music ducking | Final |

---

## 8. Credits & Licences

* **Own Recordings (5 original recordings → 5 WAVs):** Recorded and mastered by `[Cuma Selçuk Kulaksız]` (`cselcuk3`) for academic coursework (Original / CC0).
  * `sfx_wind_gust_01.wav` (glass bottle wind gust burst)
  * `foley_player_footstep_01.wav` & `foley_player_footstep_02.wav` (snow footsteps)
  * `sfx_coin_pickup_01.wav` (Turkish tea glass clink)
  * `ui_button_hover_01.wav` (packing tape fingernail tap)
* **AI-Generated Audio (28 WAVs):** Generated via **ElevenLabs Sound Effects** (`https://elevenlabs.io/sound-effects`, Free Tier — non-commercial academic project use; exact prompt for every clip listed in Section 7).
* **Audio Processing & Mastering:** **Blender 5.2 LTS** (`aud` + NumPy, GNU GPL v3) and custom Unity Editor script `AudioMasteringTool.cs` (48 kHz, 16-bit PCM, −1.0 dB normalization, equal-power crossfade loops).
* **3D Art & Environment:** Stylized winter environment kit and explorer character modeled in **Blender 5.2 LTS** specifically for *Snowglobe Ascent*.
* **Game Engine & Official Packages:** **Unity 6.7 LTS (`6000.7.1f1`)** with official Unity Registry packages (`Universal Render Pipeline 17.7.0`, `Cinemachine 6.7.0`, `glTFast 6.22.0`, `ProBuilder 6.1.4`, `Input System 6.7.0`, `uGUI / TextMeshPro 2.7.0`).

---

### How to Open & Test in Unity
1. Open the `SnowglobeAscent` folder in **Unity 6.7 LTS (`6000.7.1f1`)**.
2. Load `Assets/_Project/Scenes/MainLevel.unity` and press **Play** (headphones recommended).
3. *(Optional for Live Cloud AI Shrines)* Place a plain text `api_key.txt` in the project root (ignored by `.gitignore`); without it, **Offline Spirit Mode** works immediately.
