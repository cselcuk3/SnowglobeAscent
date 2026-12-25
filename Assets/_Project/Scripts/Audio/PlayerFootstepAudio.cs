// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: 3D Mono Movement Footstep Variation (4 snow clips, non-repeating + pitch/vol jitter) and Continuous Speed-Based Wind Rush Audio attached to Player.
using UnityEngine;
using UnityEngine.Audio;

namespace SnowglobeAscent
{
    public class PlayerFootstepAudio : MonoBehaviour
    {
        [Header("Mixer Routing")]
        public AudioMixerGroup foleyGroup;
        public AudioMixerGroup sfxGroup;

        [Header("Movement Footsteps (3D Mono, Variation)")]
        public AudioClip[] footstepClips;
        [SerializeField] private float baseStepDistance = 1.65f;
        [SerializeField] private float baseFootstepVolume = 0.68f;
        [SerializeField] private float pitchVariance = 0.09f;
        [SerializeField] private float volumeVariance = 0.12f;

        [Header("Continuous Speed Rush (3D Mono Loop)")]
        public AudioClip speedRushLoopClip;
        [SerializeField] private float speedThreshold = 8.5f;
        [SerializeField] private float maxRushSpeed = 24.0f;
        [SerializeField] private float maxRushVolume = 0.55f;

        private PlayerController _player;
        private AudioSource _footstepSource;
        private AudioSource _speedRushSource;
        private float _distanceAccum;
        private int _lastClipIndex = -1;

        public void Configure(AudioMixerGroup foley, AudioMixerGroup sfx, AudioClip[] steps = null, AudioClip speedLoop = null)
        {
            foleyGroup = foley;
            sfxGroup = sfx;
            if (steps != null && steps.Length > 0) footstepClips = steps;
            if (speedLoop != null) speedRushLoopClip = speedLoop;
            SyncSourceRouting();
        }

        private void Awake()
        {
            _player = GetComponent<PlayerController>();

            _footstepSource = EnsureChildSource("Audio_PlayerFootsteps_3D", foleyGroup, false);
            _speedRushSource = EnsureChildSource("Audio_PlayerSpeedRush_3D", sfxGroup, true);
        }

        private AudioSource EnsureChildSource(string childName, AudioMixerGroup group, bool loop)
        {
            Transform existing = transform.Find(childName);
            GameObject go = existing != null ? existing.gameObject : new GameObject(childName);
            if (existing == null) go.transform.SetParent(transform, false);

            AudioSource src = go.GetComponent<AudioSource>();
            if (src == null) src = go.AddComponent<AudioSource>();
            src.loop = loop;
            src.playOnAwake = false;
            src.spatialBlend = 1.0f;
            src.rolloffMode = AudioRolloffMode.Logarithmic;
            src.minDistance = 1.5f;
            src.maxDistance = 18.0f;
            src.outputAudioMixerGroup = group;
            return src;
        }

        private void SyncSourceRouting()
        {
            if (_footstepSource != null) _footstepSource.outputAudioMixerGroup = foleyGroup;
            if (_speedRushSource != null) _speedRushSource.outputAudioMixerGroup = sfxGroup;
        }

        private void Start()
        {
            SyncSourceRouting();
            if (_speedRushSource != null && speedRushLoopClip != null)
            {
                _speedRushSource.clip = speedRushLoopClip;
                _speedRushSource.volume = 0f;
                _speedRushSource.Play();
            }
        }

        private void Update()
        {
            if (_player == null) return;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                if (_speedRushSource != null)
                    _speedRushSource.volume = Mathf.Lerp(_speedRushSource.volume, 0f, Time.unscaledDeltaTime * 8f);
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0.0001f) return;

            Vector3 vel = _player.Velocity;
            float horizSpeed = new Vector2(vel.x, vel.z).magnitude;

            // 1. Movement Footsteps Trigger (synced to actual stride distance & player scale)
            if (_player.IsGrounded && horizSpeed > 0.6f)
            {
                float scaledStep = baseStepDistance * Mathf.Clamp(_player.playerScale, 0.55f, 1.45f);
                _distanceAccum += horizSpeed * dt;
                if (_distanceAccum >= scaledStep)
                {
                    _distanceAccum -= scaledStep;
                    PlayVariedFootstep();
                }
            }
            else if (!_player.IsGrounded)
            {
                _distanceAccum = 0f;
            }

            // 2. Continuous Speed Trigger (rushing wind during JumpPads, dashes, and fast falls)
            if (_speedRushSource != null && speedRushLoopClip != null)
            {
                if (!_speedRushSource.isPlaying)
                {
                    _speedRushSource.clip = speedRushLoopClip;
                    _speedRushSource.Play();
                }

                float totalSpeed = vel.magnitude;
                float t = Mathf.InverseLerp(speedThreshold, maxRushSpeed, totalSpeed);
                float master = AudioManager.Instance != null ? AudioManager.Instance.masterVolume : 0.9f;
                float targetVol = t * maxRushVolume * master;
                float targetPitch = Mathf.Lerp(0.85f, 1.42f, t);

                _speedRushSource.volume = Mathf.Lerp(_speedRushSource.volume, targetVol, dt * 7f);
                _speedRushSource.pitch = Mathf.Lerp(_speedRushSource.pitch, targetPitch, dt * 6f);
            }
        }

        private void PlayVariedFootstep()
        {
            if (_footstepSource == null || footstepClips == null || footstepClips.Length == 0) return;

            int idx = 0;
            if (footstepClips.Length > 1)
            {
                int tries = 0;
                do
                {
                    idx = Random.Range(0, footstepClips.Length);
                    tries++;
                } while (idx == _lastClipIndex && tries < 6);
            }
            _lastClipIndex = idx;

            AudioClip clip = footstepClips[idx];
            if (clip == null) return;

            // Shrunk players get slightly higher-pitched footsteps!
            float scalePitchOffset = Mathf.Lerp(1.16f, 0.88f, Mathf.InverseLerp(0.55f, 1.45f, _player.playerScale));
            _footstepSource.pitch = Mathf.Clamp(scalePitchOffset + Random.Range(-pitchVariance, pitchVariance), 0.65f, 1.65f);

            float master = AudioManager.Instance != null ? AudioManager.Instance.masterVolume : 0.9f;
            float vol = baseFootstepVolume * master * (1f + Random.Range(-volumeVariance, volumeVariance));
            _footstepSource.PlayOneShot(clip, Mathf.Clamp01(vol));
        }
    }
}
