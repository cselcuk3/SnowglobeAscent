// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Periodic telegraphed 1-second Wind Gust hazard on Zone 1 Ki platforms with warning VFX/SFX signal before pushing standing players off.
using UnityEngine;
using UnityEngine.Audio;

namespace SnowglobeAscent
{
    public class PeriodicWindGust : MonoBehaviour
    {
        [Header("Timing & Push Force")]
        [SerializeField] private float safeCooldownSeconds = 3.4f;
        [SerializeField] private float warningSeconds = 1.15f;
        [SerializeField] private float activeGustSeconds = 1.0f;
        [SerializeField] private float startPhaseOffset = 0.0f;
        [SerializeField] private Vector3 gustDirection = Vector3.right;
        [SerializeField] private float pushStrength = 14.5f;
        [SerializeField] private float upwardLift = 2.4f;

        [Header("Audio (3D Mono Routed to SFX)")]
        public AudioClip warningSignalClip;
        public AudioClip activeGustClip;
        public AudioMixerGroup sfxGroup;

        [Header("Visuals")]
        [SerializeField] private ParticleSystem gustParticles;
        [SerializeField] private Renderer warningBeaconRenderer;

        private AudioSource _source3D;
        private MaterialPropertyBlock _mpb;
        private float _cycleTimer;
        private int _phase; // 0 = Safe, 1 = Warning, 2 = Active Gust
        private PlayerController _playerInside;
        private bool _pushImpulseApplied;

        public void Configure(
            Vector3 direction,
            float phaseOffset,
            AudioMixerGroup group,
            ParticleSystem vfx,
            Renderer beaconRenderer,
            AudioClip warnClip = null,
            AudioClip gustClip = null)
        {
            gustDirection = direction.normalized;
            startPhaseOffset = phaseOffset;
            sfxGroup = group;
            gustParticles = vfx;
            warningBeaconRenderer = beaconRenderer;
            if (warnClip != null) warningSignalClip = warnClip;
            if (gustClip != null) activeGustClip = gustClip;
            EnsureAudioSource();
        }

        private void Awake()
        {
            _mpb = new MaterialPropertyBlock();
            EnsureAudioSource();
        }

        private void EnsureAudioSource()
        {
            if (_source3D == null) _source3D = GetComponent<AudioSource>();
            if (_source3D == null) _source3D = gameObject.AddComponent<AudioSource>();
            _source3D.loop = false;
            _source3D.playOnAwake = false;
            _source3D.spatialBlend = 1.0f; // Strict 3D Mono!
            _source3D.rolloffMode = AudioRolloffMode.Logarithmic;
            _source3D.minDistance = 7.5f;
            _source3D.maxDistance = 30.0f;
            if (sfxGroup != null) _source3D.outputAudioMixerGroup = sfxGroup;
        }

        private void Start()
        {
            EnsureAudioSource();
            float totalCycle = safeCooldownSeconds + warningSeconds + activeGustSeconds;
            _cycleTimer = Mathf.Repeat(startPhaseOffset, totalCycle);
            _phase = -1;
            SetVisualState(0);
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null) _playerInside = pc;
        }

        private void OnTriggerStay(Collider other)
        {
            if (_playerInside == null)
            {
                PlayerController pc = other.GetComponent<PlayerController>();
                if (pc != null) _playerInside = pc;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null && pc == _playerInside)
            {
                _playerInside.externalWindVelocity = Vector3.zero;
                _playerInside = null;
            }
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                return;
            }

            float totalCycle = safeCooldownSeconds + warningSeconds + activeGustSeconds;
            _cycleTimer = (_cycleTimer + Time.deltaTime) % totalCycle;

            int nextPhase;
            if (_cycleTimer < safeCooldownSeconds)
                nextPhase = 0;
            else if (_cycleTimer < safeCooldownSeconds + warningSeconds)
                nextPhase = 1;
            else
                nextPhase = 2;

            if (nextPhase != _phase)
            {
                _phase = nextPhase;
                _pushImpulseApplied = false;
                OnEnterPhase(_phase);
            }

            if (_phase == 1 && warningBeaconRenderer != null)
            {
                // Rapid pulsing orange-cyan warning signal!
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 24f);
                SetBeaconColor(Color.Lerp(new Color(1.0f, 0.45f, 0.10f, 1f), new Color(1.0f, 0.92f, 0.35f, 1f), pulse), 2.8f);
            }
            else if (_phase == 2 && _playerInside != null)
            {
                float mult = Mathf.Clamp(Mathf.Abs(WorldModifiers.WindForceMult), 0.45f, 2.0f);
                Vector3 dir = gustDirection.normalized * (WorldModifiers.WindForceMult < 0f ? -1f : 1f);
                _playerInside.externalWindVelocity = dir * (pushStrength * mult);

                // Strong initial shove so standing on the pad blows the player right off!
                if (!_pushImpulseApplied)
                {
                    _pushImpulseApplied = true;
                    _playerInside.LaunchImpulse(dir * (pushStrength * 0.85f * mult) + Vector3.up * upwardLift);
                }
            }
            else if (_phase != 2 && _playerInside != null)
            {
                _playerInside.externalWindVelocity = Vector3.zero;
            }
        }

        private void OnEnterPhase(int phase)
        {
            SetVisualState(phase);
            float master = AudioManager.Instance != null ? AudioManager.Instance.masterVolume : 0.9f;

            if (phase == 1)
            {
                if (_source3D != null && warningSignalClip != null)
                {
                    _source3D.pitch = 1.0f + Random.Range(-0.04f, 0.04f);
                    _source3D.PlayOneShot(warningSignalClip, 0.82f * master);
                }
            }
            else if (phase == 2)
            {
                if (_source3D != null && activeGustClip != null)
                {
                    _source3D.pitch = 1.0f + Random.Range(-0.06f, 0.06f);
                    _source3D.PlayOneShot(activeGustClip, 0.95f * master);
                }
            }
        }

        private void SetVisualState(int phase)
        {
            if (gustParticles != null)
            {
                var em = gustParticles.emission;
                var main = gustParticles.main;
                if (phase == 0)
                {
                    em.rateOverTime = 0f;
                }
                else if (phase == 1)
                {
                    // Telegraph shimmer particles
                    em.rateOverTime = 16f;
                    main.startSpeed = 3.5f;
                    main.startColor = new Color(1.0f, 0.78f, 0.30f, 0.85f);
                }
                else
                {
                    // Fierce 1-second active wind streaks!
                    em.rateOverTime = 95f;
                    main.startSpeed = 16.0f;
                    main.startColor = new Color(0.75f, 0.95f, 1.0f, 0.95f);
                }
            }

            if (warningBeaconRenderer != null)
            {
                if (phase == 0)
                    SetBeaconColor(new Color(0.25f, 0.55f, 0.85f, 1f), 0.25f);
                else if (phase == 2)
                    SetBeaconColor(new Color(0.20f, 0.95f, 1.0f, 1f), 3.6f);
            }
        }

        private void SetBeaconColor(Color col, float emissionMult)
        {
            if (warningBeaconRenderer == null) return;
            if (_mpb == null) _mpb = new MaterialPropertyBlock();
            warningBeaconRenderer.GetPropertyBlock(_mpb);
            _mpb.SetColor("_BaseColor", col);
            _mpb.SetColor("_EmissionColor", col * emissionMult);
            warningBeaconRenderer.SetPropertyBlock(_mpb);
        }
    }
}
