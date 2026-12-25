// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: 3D Mono Distance-Attenuated World Audio Emitter supporting static loops (Altars, Crystals), speed-modulated loops (Ice Wheels), and state-modulated loops (Summit Portal).
using UnityEngine;
using UnityEngine.Audio;

namespace SnowglobeAscent
{
    public enum WorldEmitterMode
    {
        StaticLoop,
        ObstacleSpeedScaled,
        PortalStateScaled
    }

    [RequireComponent(typeof(AudioSource))]
    public class WorldAudioEmitter3D : MonoBehaviour
    {
        [Header("Emitter Settings (3D Mono)")]
        public WorldEmitterMode mode = WorldEmitterMode.StaticLoop;
        public AudioClip loopClip;
        public AudioMixerGroup outputGroup;
        [Range(0f, 1f)] public float baseVolume = 0.55f;
        public float minDistance = 2.0f;
        public float maxDistance = 18.0f;

        private AudioSource _source;

        public void Configure(WorldEmitterMode emitterMode, AudioMixerGroup group, float volume, float minDist, float maxDist, AudioClip clip = null)
        {
            mode = emitterMode;
            outputGroup = group;
            baseVolume = volume;
            minDistance = minDist;
            maxDistance = maxDist;
            if (clip != null) loopClip = clip;
            ApplySourceSettings();
        }

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
            ApplySourceSettings();
        }

        private void Start()
        {
            ApplySourceSettings();
            if (_source != null && loopClip != null && !_source.isPlaying)
            {
                _source.clip = loopClip;
                _source.Play();
            }
        }

        private void ApplySourceSettings()
        {
            if (_source == null) _source = GetComponent<AudioSource>();
            if (_source == null) return;

            _source.loop = true;
            _source.playOnAwake = false;
            _source.spatialBlend = 1.0f; // Strict 3D Mono for world objects!
            _source.rolloffMode = AudioRolloffMode.Logarithmic;
            _source.minDistance = minDistance;
            _source.maxDistance = maxDistance;
            _source.dopplerLevel = 0.05f;
            _source.volume = baseVolume;
            if (outputGroup != null) _source.outputAudioMixerGroup = outputGroup;
            if (loopClip != null) _source.clip = loopClip;
        }

        private void Update()
        {
            if (_source == null || loopClip == null) return;

            if (!_source.isPlaying)
            {
                _source.clip = loopClip;
                _source.Play();
            }

            float master = AudioManager.Instance != null ? AudioManager.Instance.masterVolume : 0.9f;
            bool playingState = GameManager.Instance == null || GameManager.Instance.CurrentState == GameState.Playing;

            if (mode == WorldEmitterMode.ObstacleSpeedScaled)
            {
                float absSpeed = Mathf.Abs(WorldModifiers.ObstacleSpeedMult);
                float targetPitch = Mathf.Clamp(0.55f + absSpeed * 0.45f, 0.45f, 1.55f);
                float targetVol = (playingState ? baseVolume : baseVolume * 0.35f) * Mathf.Clamp(0.4f + absSpeed * 0.6f, 0.25f, 1.2f) * master;
                _source.pitch = Mathf.Lerp(_source.pitch, targetPitch, Time.deltaTime * 5f);
                _source.volume = Mathf.Lerp(_source.volume, targetVol, Time.deltaTime * 5f);
            }
            else if (mode == WorldEmitterMode.PortalStateScaled)
            {
                bool unlocked = GameManager.Instance != null && GameManager.Instance.IsPortalUnlocked;
                float targetPitch = unlocked ? 1.24f : 0.78f;
                float targetVol = (unlocked ? baseVolume * 1.35f : baseVolume * 0.55f) * master;
                _source.pitch = Mathf.Lerp(_source.pitch, targetPitch, Time.deltaTime * 3f);
                _source.volume = Mathf.Lerp(_source.volume, targetVol, Time.deltaTime * 3f);
            }
            else
            {
                float targetVol = (playingState ? baseVolume : baseVolume * 0.35f) * master;
                _source.volume = Mathf.Lerp(_source.volume, targetVol, Time.unscaledDeltaTime * 4f);
            }
        }
    }
}
