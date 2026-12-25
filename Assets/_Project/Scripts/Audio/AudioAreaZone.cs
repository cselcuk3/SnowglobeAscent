// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Entering-An-Area Ambience Trigger smoothly crossfading stereo 2D area beds (Wind Corridor gale & Sealed Shrink Vault interior resonance) routed to Ambience Mixer group.
using UnityEngine;
using UnityEngine.Audio;

namespace SnowglobeAscent
{
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(AudioSource))]
    public class AudioAreaZone : MonoBehaviour
    {
        [Header("Area Ambience Settings (2D Stereo)")]
        public AudioClip areaLoopClip;
        public AudioMixerGroup ambienceGroup;
        [Range(0f, 1f)] public float targetVolume = 0.62f;
        public float fadeSpeed = 3.2f;
        public bool scaleWithWindForce = false;

        private AudioSource _source;
        private bool _playerInside;

        public void Configure(AudioMixerGroup group, float volume, bool windScaled, AudioClip clip = null)
        {
            ambienceGroup = group;
            targetVolume = volume;
            scaleWithWindForce = windScaled;
            if (clip != null) areaLoopClip = clip;
            ApplySourceSettings();
        }

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
            ApplySourceSettings();
        }

        private void ApplySourceSettings()
        {
            if (_source == null) _source = GetComponent<AudioSource>();
            if (_source == null) return;

            _source.loop = true;
            _source.playOnAwake = false;
            _source.spatialBlend = 0.0f; // 2D Stereo for area ambience beds!
            _source.volume = 0f;
            if (ambienceGroup != null) _source.outputAudioMixerGroup = ambienceGroup;
            if (areaLoopClip != null) _source.clip = areaLoopClip;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<PlayerController>() != null)
            {
                _playerInside = true;
                if (_source != null && areaLoopClip != null && !_source.isPlaying)
                {
                    _source.clip = areaLoopClip;
                    _source.Play();
                }
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponent<PlayerController>() != null)
            {
                _playerInside = false;
            }
        }

        private void Update()
        {
            if (_source == null || areaLoopClip == null) return;

            float master = AudioManager.Instance != null ? AudioManager.Instance.masterVolume : 0.9f;
            float windBoost = scaleWithWindForce ? Mathf.Clamp(Mathf.Abs(WorldModifiers.WindForceMult), 0.35f, 1.85f) : 1.0f;
            float desiredVol = _playerInside ? Mathf.Clamp01(targetVolume * windBoost * master) : 0f;

            _source.volume = Mathf.Lerp(_source.volume, desiredVol, Time.unscaledDeltaTime * fadeSpeed);
            if (scaleWithWindForce)
            {
                float desiredPitch = Mathf.Lerp(0.85f, 1.25f, Mathf.InverseLerp(0.35f, 1.85f, windBoost));
                _source.pitch = Mathf.Lerp(_source.pitch, desiredPitch, Time.unscaledDeltaTime * fadeSpeed);
            }

            if (!_playerInside && _source.isPlaying && _source.volume < 0.005f)
            {
                _source.Stop();
            }
        }
    }
}
