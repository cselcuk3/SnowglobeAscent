// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Event-driven AudioManager with 16 cleanly named Inspector AudioClip slots (ready for ElevenLabs swaps) and dynamic blizzard-reactive ambient wind loop (G6).
using UnityEngine;

namespace SnowglobeAscent
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Ambient Loop (Drop ElevenLabs Loop Here)")]
        public AudioClip ambientWinterWindLoop;

        [Header("Player Movement SFX")]
        public AudioClip sfxJump;
        public AudioClip sfxAirJump;
        public AudioClip sfxDash;
        public AudioClip sfxLand;
        public AudioClip sfxJumpPad;
        public AudioClip sfxPlayerDamage;

        [Header("Progression & World SFX")]
        public AudioClip sfxCrystalPickup;
        public AudioClip sfxCoinPickup;
        public AudioClip sfxCheckpoint;
        public AudioClip sfxRespawn;
        public AudioClip sfxPortalUnlock;
        public AudioClip sfxVictoryEscape;

        [Header("AI Altar & Snowglobe SFX")]
        public AudioClip sfxAltarOpen;
        public AudioClip sfxPactAccepted;
        public AudioClip sfxPactRejected;
        public AudioClip sfxGlobeShake;

        [Header("UI SFX")]
        public AudioClip sfxUiClick;

        [Header("Volume Mix")]
        [Range(0f, 1f)] public float masterVolume = 0.85f;
        [Range(0f, 1f)] public float baseAmbientVolume = 0.28f;
        [Range(0f, 1f)] public float sfxVolume = 0.78f;

        private AudioSource _ambientSource;
        private AudioSource _sfxSource;
        private PlayerController _player;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            _ambientSource = gameObject.AddComponent<AudioSource>();
            _ambientSource.loop = true;
            _ambientSource.playOnAwake = false;
            _ambientSource.spatialBlend = 0f;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.playOnAwake = false;
            _sfxSource.spatialBlend = 0f;
        }

        private void Start()
        {
            if (ambientWinterWindLoop != null)
            {
                _ambientSource.clip = ambientWinterWindLoop;
                _ambientSource.volume = baseAmbientVolume * masterVolume;
                _ambientSource.Play();
            }

            BindEvents();
        }

        private void OnDestroy()
        {
            UnbindEvents();
        }

        private void Update()
        {
            if (_ambientSource != null && _ambientSource.isPlaying)
            {
                float stormFactor = Mathf.Clamp01((Mathf.Abs(WorldModifiers.WindForceMult) - 0.8f) * 0.45f + WorldModifiers.FogDensity * 14f);
                float targetVol = Mathf.Lerp(baseAmbientVolume, baseAmbientVolume * 2.2f, stormFactor) * masterVolume;
                float targetPitch = Mathf.Lerp(0.95f, 1.28f, stormFactor);
                _ambientSource.volume = Mathf.Lerp(_ambientSource.volume, targetVol, Time.unscaledDeltaTime * 2.5f);
                _ambientSource.pitch = Mathf.Lerp(_ambientSource.pitch, targetPitch, Time.unscaledDeltaTime * 2.5f);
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
            }

            JumpPad.OnAnyJumpPadTriggered += HandleJumpPad;
            PlayerHealth.OnAnyPlayerDamaged += HandlePlayerDamage;
            FrostCrystal.OnAnyCrystalCollected += HandleCrystal;
            FrostCoin.OnAnyCoinCollected += HandleCoin;
            SummitPortal.OnPortalActivated += HandlePortalUnlock;
            SummitPortal.OnPortalEntered += HandleVictory;
            AltarInteraction.OnAltarOpened += HandleAltarOpen;
            GameUIManager.OnUIButtonClicked += HandleUiClick;
            AltarUI.OnAltarButtonClicked += HandleUiClick;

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
            FrostCrystal.OnAnyCrystalCollected -= HandleCrystal;
            FrostCoin.OnAnyCoinCollected -= HandleCoin;
            SummitPortal.OnPortalActivated -= HandlePortalUnlock;
            SummitPortal.OnPortalEntered -= HandleVictory;
            AltarInteraction.OnAltarOpened -= HandleAltarOpen;
            GameUIManager.OnUIButtonClicked -= HandleUiClick;
            AltarUI.OnAltarButtonClicked -= HandleUiClick;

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
            if (clip == null || _sfxSource == null) return;
            _sfxSource.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
            _sfxSource.PlayOneShot(clip, Mathf.Clamp01(sfxVolume * masterVolume * volumeScale));
        }

        public void PlayStarPop(int starIndex)
        {
            if (_sfxSource == null) return;
            AudioClip clip = (starIndex >= 4 && sfxCrystalPickup != null)
                ? sfxCrystalPickup
                : (sfxCoinPickup != null ? sfxCoinPickup : sfxCrystalPickup);
            if (clip == null) return;

            float[] pentatonicPitches = { 0.94f, 1.06f, 1.18f, 1.33f, 1.50f };
            float pitch = pentatonicPitches[Mathf.Clamp(starIndex, 0, pentatonicPitches.Length - 1)];
            _sfxSource.pitch = pitch;
            _sfxSource.PlayOneShot(clip, Mathf.Clamp01(sfxVolume * masterVolume * 0.95f));
        }

        private void HandleJump() => PlayOneShot(sfxJump, 0.75f, 0.06f);
        private void HandleAirJump() => PlayOneShot(sfxAirJump, 0.85f, 0.05f);
        private void HandleDash() => PlayOneShot(sfxDash, 0.85f, 0.06f);
        private void HandleLand(float impact) => PlayOneShot(sfxLand, Mathf.Clamp(impact / 14f, 0.25f, 0.75f), 0.08f);
        private void HandleJumpPad() => PlayOneShot(sfxJumpPad, 0.90f, 0.04f);
        private void HandlePlayerDamage(float _) => PlayOneShot(sfxPlayerDamage != null ? sfxPlayerDamage : sfxPactRejected, 0.95f, 0.05f);
        private void HandleCrystal(Vector3 _) => PlayOneShot(sfxCrystalPickup, 1.0f, 0.02f);
        private void HandleCoin(Vector3 _) => PlayOneShot(sfxCoinPickup != null ? sfxCoinPickup : sfxCheckpoint, 0.80f, 0.06f);
        private void HandleCheckpoint(string _) => PlayOneShot(sfxCheckpoint, 0.85f, 0.02f);
        private void HandleRespawn() => PlayOneShot(sfxRespawn, 0.80f, 0.03f);
        private void HandleAltarOpen(AltarInteraction _) => PlayOneShot(sfxAltarOpen, 0.85f, 0.02f);
        private void HandlePactAccepted(PactPayload _) => PlayOneShot(sfxPactAccepted, 0.95f, 0.02f);
        private void HandlePactRejected(string _) => PlayOneShot(sfxPactRejected, 0.95f, 0.02f);
        private void HandleGlobeShake() => PlayOneShot(sfxGlobeShake, 0.90f, 0.05f);
        private void HandlePortalUnlock() => PlayOneShot(sfxPortalUnlock, 1.0f, 0.01f);
        private void HandleVictory() => PlayOneShot(sfxVictoryEscape, 1.0f, 0.0f);
        private void HandleUiClick() => PlayOneShot(sfxUiClick, 0.55f, 0.03f);
    }
}
