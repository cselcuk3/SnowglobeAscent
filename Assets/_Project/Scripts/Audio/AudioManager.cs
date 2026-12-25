// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Full Audio Design AudioManager with Unity AudioMixer routing (Music, SFX, Foley, Ambience, UI), dynamic snapshots (Normal/ModalDuck/LowHealth), 3D Mono spatialized pool, Music bed, Low-Health game-state loop, and variation support.
using UnityEngine;
using UnityEngine.Audio;

namespace SnowglobeAscent
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Mixer & Groups (100% Routed)")]
        public AudioMixer mainMixer;
        public AudioMixerGroup musicGroup;
        public AudioMixerGroup ambienceGroup;
        public AudioMixerGroup foleyGroup;
        public AudioMixerGroup sfxGroup;
        public AudioMixerGroup uiGroup;

        [Header("Audio Mixer Snapshots (Dynamic Ducking)")]
        public AudioMixerSnapshot snapshotNormal;
        public AudioMixerSnapshot snapshotModalDuck;
        public AudioMixerSnapshot snapshotLowHealth;

        [Header("2D Stereo Music & Ambience Beds")]
        public AudioClip musicSnowglobeTheme;
        public AudioClip ambientWinterWindLoop;

        [Header("3D Mono Player Movement & Foley")]
        public AudioClip sfxJump;
        public AudioClip sfxAirJump;
        public AudioClip sfxDash;
        public AudioClip sfxLand;
        public AudioClip sfxJumpPad;
        public AudioClip sfxPlayerDamage;

        [Header("3D Mono World & Progression SFX")]
        public AudioClip sfxCrystalPickup;
        public AudioClip sfxCoinPickup;
        public AudioClip sfxCheckpoint;
        public AudioClip sfxRespawn;
        public AudioClip sfxPortalUnlock;

        [Header("2D Stereo Game State, AI Altar & Victory")]
        public AudioClip sfxGameStateLowHealth;
        public AudioClip sfxAltarOpen;
        public AudioClip sfxPactAccepted;
        public AudioClip sfxPactRejected;
        public AudioClip sfxGlobeShake;
        public AudioClip sfxVictoryEscape;

        [Header("2D Stereo UI SFX")]
        public AudioClip sfxUiClick;
        public AudioClip sfxUiHover;
        public AudioClip sfxUiPauseToggle;

        [Header("Volume Mix")]
        [Range(0f, 1f)] public float masterVolume = 0.92f;
        [Range(0f, 1f)] public float baseMusicVolume = 0.36f;
        [Range(0f, 1f)] public float gameplayMusicVolume = 0.13f;
        [Range(0f, 1f)] public float baseAmbientVolume = 0.26f;
        [Range(0f, 1f)] public float sfxVolume = 0.95f;
        [Range(0f, 1f)] public float uiVolume = 0.78f;

        private const int PoolSize3D = 8;

        private AudioSource _musicSource;
        private AudioSource _ambientSource;
        private AudioSource _lowHealthSource;
        private AudioSource _sfx2DSource;
        private AudioSource _uiSource;
        private AudioSource[] _pool3D;
        private int _poolIndex;

        private PlayerController _player;
        private PlayerHealth _playerHealth;
        private int _airJumpStreak;
        private bool _isLowHealth;
        private GameState _lastGameState = GameState.MainMenu;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            _musicSource = CreateRoutedSource("MusicSource_2D", musicGroup, true, 0f);
            _ambientSource = CreateRoutedSource("AmbienceSource_2D", ambienceGroup, true, 0f);
            _lowHealthSource = CreateRoutedSource("LowHealthSource_2D", sfxGroup, true, 0f);
            _sfx2DSource = CreateRoutedSource("SFX2DSource", sfxGroup, false, 0f);
            _uiSource = CreateRoutedSource("UISource_2D", uiGroup, false, 0f);

            _pool3D = new AudioSource[PoolSize3D];
            for (int i = 0; i < PoolSize3D; i++)
            {
                AudioSource src = CreateRoutedSource($"SFX3D_Pool_{i}", sfxGroup, false, 1f);
                src.rolloffMode = AudioRolloffMode.Logarithmic;
                // 3rd-person camera sits ~7-9m behind the player, so minDistance=9m preserves full loudness at player while still spatializing 3D!
                src.minDistance = 9.0f;
                src.maxDistance = 42.0f;
                src.dopplerLevel = 0.10f;
                _pool3D[i] = src;
            }
        }

        private AudioSource CreateRoutedSource(string childName, AudioMixerGroup group, bool loop, float spatialBlend)
        {
            GameObject child = new GameObject(childName);
            child.transform.SetParent(transform, false);
            AudioSource src = child.AddComponent<AudioSource>();
            src.loop = loop;
            src.playOnAwake = false;
            src.spatialBlend = spatialBlend;
            src.outputAudioMixerGroup = group;
            return src;
        }

        public void ConfigureMixer(
            AudioMixer mixer,
            AudioMixerGroup music, AudioMixerGroup ambience, AudioMixerGroup foley,
            AudioMixerGroup sfx, AudioMixerGroup ui,
            AudioMixerSnapshot normalSnap, AudioMixerSnapshot modalDuckSnap, AudioMixerSnapshot lowHealthSnap)
        {
            mainMixer = mixer;
            musicGroup = music;
            ambienceGroup = ambience;
            foleyGroup = foley;
            sfxGroup = sfx;
            uiGroup = ui;
            snapshotNormal = normalSnap;
            snapshotModalDuck = modalDuckSnap;
            snapshotLowHealth = lowHealthSnap;
        }

        private void Start()
        {
            if (musicSnowglobeTheme != null && _musicSource != null)
            {
                _musicSource.clip = musicSnowglobeTheme;
                _musicSource.volume = baseMusicVolume * masterVolume;
                _musicSource.Play();
            }

            if (ambientWinterWindLoop != null && _ambientSource != null)
            {
                _ambientSource.clip = ambientWinterWindLoop;
                _ambientSource.volume = 0f;
                // Do not play at game start — only music box plays on startup;
                // cold wind fades in smoothly at high tower altitude or during blizzard curses.
            }

            if (sfxGameStateLowHealth != null && _lowHealthSource != null)
            {
                _lowHealthSource.clip = sfxGameStateLowHealth;
                _lowHealthSource.volume = 0f;
            }

            BindEvents();
            ApplyMixerSnapshot(GameManager.Instance != null ? GameManager.Instance.CurrentState : GameState.MainMenu);
        }

        private void OnDestroy()
        {
            UnbindEvents();
        }

        private void Update()
        {
            GameState currentState = GameManager.Instance != null ? GameManager.Instance.CurrentState : GameState.MainMenu;
            bool isPlaying = currentState == GameState.Playing;

            // Main Menu: full cozy music box; Active Gameplay: smoothly duck music box softly so ambience & 3D SFX shine!
            if (_musicSource != null && _musicSource.isPlaying)
            {
                float targetMusicVol = (currentState == GameState.MainMenu
                    ? baseMusicVolume
                    : (currentState == GameState.Victory ? baseMusicVolume * 0.78f : gameplayMusicVolume)) * masterVolume;
                _musicSource.volume = Mathf.Lerp(_musicSource.volume, targetMusicVol, Time.unscaledDeltaTime * 2.2f);
            }

            // Quiet peaceful winter snowfall ambience fades in ONLY during Gameplay (silent on Main Menu!)
            if (_ambientSource != null && ambientWinterWindLoop != null)
            {
                if (isPlaying && !_ambientSource.isPlaying)
                {
                    _ambientSource.clip = ambientWinterWindLoop;
                    _ambientSource.Play();
                }

                float stormBoost = Mathf.Clamp01(
                    Mathf.Max(0f, Mathf.Abs(WorldModifiers.WindForceMult) - 1.15f) * 0.65f +
                    Mathf.Max(0f, WorldModifiers.FogDensity - 0.015f) * 30f);
                float targetVol = isPlaying
                    ? Mathf.Lerp(baseAmbientVolume, baseAmbientVolume * 1.85f, stormBoost) * masterVolume
                    : 0f;
                float targetPitch = Mathf.Lerp(0.98f, 1.18f, stormBoost);
                _ambientSource.volume = Mathf.Lerp(_ambientSource.volume, targetVol, Time.unscaledDeltaTime * 2.5f);
                _ambientSource.pitch = Mathf.Lerp(_ambientSource.pitch, targetPitch, Time.unscaledDeltaTime * 2.5f);

                if (!isPlaying && _ambientSource.isPlaying && _ambientSource.volume < 0.005f)
                {
                    _ambientSource.Stop();
                }
            }

            // Smooth Game State Low-Health heartbeat pulse volume
            if (_lowHealthSource != null && sfxGameStateLowHealth != null)
            {
                bool shouldPlay = _isLowHealth && (GameManager.Instance == null || GameManager.Instance.CurrentState == GameState.Playing);
                if (shouldPlay && !_lowHealthSource.isPlaying)
                {
                    _lowHealthSource.clip = sfxGameStateLowHealth;
                    _lowHealthSource.Play();
                }

                float targetLowVol = shouldPlay ? (0.62f * sfxVolume * masterVolume) : 0f;
                _lowHealthSource.volume = Mathf.Lerp(_lowHealthSource.volume, targetLowVol, Time.unscaledDeltaTime * 4f);

                if (!shouldPlay && _lowHealthSource.isPlaying && _lowHealthSource.volume < 0.01f)
                {
                    _lowHealthSource.Stop();
                }
            }
        }

        private void BindEvents()
        {
            _player = FindAnyObjectByType<PlayerController>();
            if (_player != null)
            {
                _player.OnJump += HandleJump;
                _player.OnAirJump += HandleAirJump;
                _player.OnDash += HandleDash;
                _player.OnLand += HandleLand;
                _playerHealth = _player.GetComponent<PlayerHealth>();
            }

            JumpPad.OnAnyJumpPadTriggered += HandleJumpPad;
            PlayerHealth.OnAnyPlayerDamaged += HandlePlayerDamage;
            PlayerHealth.OnAnyHealthChanged += HandleHealthChanged;
            FrostCrystal.OnAnyCrystalCollected += HandleCrystal;
            FrostCoin.OnAnyCoinCollected += HandleCoin;
            SummitPortal.OnPortalActivated += HandlePortalUnlock;
            SummitPortal.OnPortalEntered += HandleVictory;
            AltarInteraction.OnAltarOpened += HandleAltarOpen;
            GameUIManager.OnUIButtonClicked += HandleUiClick;
            AltarUI.OnAltarButtonClicked += HandleUiClick;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
            }

            if (CheckpointSystem.Instance != null)
            {
                CheckpointSystem.Instance.OnCheckpointActivated += HandleCheckpoint;
                CheckpointSystem.Instance.OnPlayerRespawned += HandleRespawn;
            }

            if (WorldPactManager.Instance != null)
            {
                WorldPactManager.Instance.OnPactApplied += HandlePactAccepted;
                WorldPactManager.Instance.OnPactRejected += HandlePactRejected;
                WorldPactManager.Instance.OnGlobeShake += HandleGlobeShake;
            }
        }

        private void UnbindEvents()
        {
            if (_player != null)
            {
                _player.OnJump -= HandleJump;
                _player.OnAirJump -= HandleAirJump;
                _player.OnDash -= HandleDash;
                _player.OnLand -= HandleLand;
            }

            JumpPad.OnAnyJumpPadTriggered -= HandleJumpPad;
            PlayerHealth.OnAnyPlayerDamaged -= HandlePlayerDamage;
            PlayerHealth.OnAnyHealthChanged -= HandleHealthChanged;
            FrostCrystal.OnAnyCrystalCollected -= HandleCrystal;
            FrostCoin.OnAnyCoinCollected -= HandleCoin;
            SummitPortal.OnPortalActivated -= HandlePortalUnlock;
            SummitPortal.OnPortalEntered -= HandleVictory;
            AltarInteraction.OnAltarOpened -= HandleAltarOpen;
            GameUIManager.OnUIButtonClicked -= HandleUiClick;
            AltarUI.OnAltarButtonClicked -= HandleUiClick;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
            }

            if (CheckpointSystem.Instance != null)
            {
                CheckpointSystem.Instance.OnCheckpointActivated -= HandleCheckpoint;
                CheckpointSystem.Instance.OnPlayerRespawned -= HandleRespawn;
            }

            if (WorldPactManager.Instance != null)
            {
                WorldPactManager.Instance.OnPactApplied -= HandlePactAccepted;
                WorldPactManager.Instance.OnPactRejected -= HandlePactRejected;
                WorldPactManager.Instance.OnGlobeShake -= HandleGlobeShake;
            }
        }

        public void PlayOneShot(AudioClip clip, float volumeScale = 1f, float pitchJitter = 0.04f)
        {
            if (clip == null || _sfx2DSource == null) return;
            _sfx2DSource.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
            _sfx2DSource.PlayOneShot(clip, Mathf.Clamp01(sfxVolume * masterVolume * volumeScale));
        }

        public void PlayUI(AudioClip clip, float volumeScale = 0.75f, float pitchJitter = 0.04f)
        {
            if (clip == null || _uiSource == null) return;
            _uiSource.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
            _uiSource.PlayOneShot(clip, Mathf.Clamp01(uiVolume * masterVolume * volumeScale));
        }

        public void PlayUiHover()
        {
            PlayUI(sfxUiHover, 0.52f, 0.05f);
        }

        public void PlayOneShot3D(AudioClip clip, Vector3 worldPosition, AudioMixerGroup overrideGroup = null, float volumeScale = 1f, float pitchBase = 1f, float pitchJitter = 0.05f)
        {
            if (clip == null || _pool3D == null || _pool3D.Length == 0) return;
            AudioSource src = _pool3D[_poolIndex];
            _poolIndex = (_poolIndex + 1) % _pool3D.Length;

            src.transform.position = worldPosition;
            src.outputAudioMixerGroup = overrideGroup != null ? overrideGroup : sfxGroup;
            src.pitch = Mathf.Clamp(pitchBase + Random.Range(-pitchJitter, pitchJitter), 0.5f, 2.2f);
            src.PlayOneShot(clip, Mathf.Clamp01(sfxVolume * masterVolume * volumeScale));
        }

        public void PlayStarPop(int starIndex)
        {
            if (_sfx2DSource == null) return;
            AudioClip clip = (starIndex >= 4 && sfxCrystalPickup != null)
                ? sfxCrystalPickup
                : (sfxCoinPickup != null ? sfxCoinPickup : sfxCrystalPickup);
            if (clip == null) return;

            float[] pentatonicPitches = { 0.94f, 1.06f, 1.18f, 1.33f, 1.50f };
            float pitch = pentatonicPitches[Mathf.Clamp(starIndex, 0, pentatonicPitches.Length - 1)];
            _sfx2DSource.pitch = pitch;
            _sfx2DSource.PlayOneShot(clip, Mathf.Clamp01(sfxVolume * masterVolume * 0.95f));
        }

        private Vector3 PlayerPos => _player != null ? _player.transform.position : Vector3.zero;

        private void HandleGameStateChanged(GameState newState)
        {
            if ((newState == GameState.Paused || _lastGameState == GameState.Paused) && sfxUiPauseToggle != null)
            {
                PlayUI(sfxUiPauseToggle, 0.80f, 0.03f);
            }
            _lastGameState = newState;
            ApplyMixerSnapshot(newState);
        }

        private void HandleHealthChanged(float current, float max)
        {
            float norm = max > 0.01f ? current / max : 1f;
            bool nowLow = norm > 0.01f && norm <= 0.51f;
            if (nowLow != _isLowHealth)
            {
                _isLowHealth = nowLow;
                ApplyMixerSnapshot(GameManager.Instance != null ? GameManager.Instance.CurrentState : GameState.Playing);
            }
        }

        private void ApplyMixerSnapshot(GameState state)
        {
            if (state == GameState.Paused || state == GameState.AltarOpen)
            {
                snapshotModalDuck?.TransitionTo(0.28f);
            }
            else if (_isLowHealth && state == GameState.Playing)
            {
                snapshotLowHealth?.TransitionTo(0.35f);
            }
            else
            {
                snapshotNormal?.TransitionTo(0.35f);
            }
        }

        private void HandleJump()
        {
            _airJumpStreak = 0;
            PlayOneShot3D(sfxJump, PlayerPos, sfxGroup, 0.80f, 1.0f, 0.07f);
        }

        private void HandleAirJump()
        {
            _airJumpStreak++;
            float pitchBoost = 1.0f + Mathf.Min(_airJumpStreak - 1, 4) * 0.11f;
            PlayOneShot3D(sfxAirJump, PlayerPos, sfxGroup, 0.88f, pitchBoost, 0.03f);
        }

        private void HandleDash() => PlayOneShot3D(sfxDash, PlayerPos, foleyGroup != null ? foleyGroup : sfxGroup, 0.90f, 1.0f, 0.06f);
        private void HandleLand(float impact)
        {
            _airJumpStreak = 0;
            PlayOneShot3D(sfxLand, PlayerPos, foleyGroup != null ? foleyGroup : sfxGroup, Mathf.Clamp(impact / 13f, 0.28f, 0.85f), 1.0f, 0.09f);
        }
        private void HandleJumpPad() => PlayOneShot3D(sfxJumpPad, PlayerPos, sfxGroup, 0.92f, 1.0f, 0.04f);
        private void HandlePlayerDamage(float _) => PlayOneShot3D(sfxPlayerDamage != null ? sfxPlayerDamage : sfxPactRejected, PlayerPos, sfxGroup, 0.95f, 1.0f, 0.05f);
        private void HandleCrystal(Vector3 pos) => PlayOneShot3D(sfxCrystalPickup, pos, sfxGroup, 1.0f, 1.0f, 0.03f);
        private void HandleCoin(Vector3 pos) => PlayOneShot3D(sfxCoinPickup != null ? sfxCoinPickup : sfxCheckpoint, pos, sfxGroup, 1.0f, 1.0f, 0.06f);
        private void HandleCheckpoint(string _) => PlayOneShot3D(sfxCheckpoint, PlayerPos, sfxGroup, 1.0f, 1.0f, 0.02f);
        private void HandleRespawn() => PlayOneShot3D(sfxRespawn, PlayerPos, sfxGroup, 0.96f, 1.0f, 0.03f);
        private void HandleAltarOpen(AltarInteraction _) => PlayOneShot(sfxAltarOpen, 0.88f, 0.02f);
        private void HandlePactAccepted(PactPayload _) => PlayOneShot(sfxPactAccepted, 0.95f, 0.02f);
        private void HandlePactRejected(string _) => PlayOneShot(sfxPactRejected, 0.95f, 0.02f);
        private void HandleGlobeShake() => PlayOneShot(sfxGlobeShake, 0.92f, 0.05f);
        private void HandlePortalUnlock() => PlayOneShot(sfxPortalUnlock, 1.0f, 0.01f);
        private void HandleVictory() => PlayOneShot(sfxVictoryEscape, 1.0f, 0.0f);
        private void HandleUiClick() => PlayUI(sfxUiClick, 0.72f, 0.04f);
    }
}
