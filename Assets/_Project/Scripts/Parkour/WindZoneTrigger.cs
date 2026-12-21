// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Dedicated Windy Corridor trigger zone pushing players laterally scaled by WorldModifiers.WindForceMult.
using UnityEngine;

namespace SnowglobeAscent
{
    [RequireComponent(typeof(BoxCollider))]
    public class WindZoneTrigger : MonoBehaviour
    {
        [SerializeField] private Vector3 baseWindDirection = Vector3.right;
        [SerializeField] private float baseWindStrength = 5.4f;
        [SerializeField] private ParticleSystem windParticles;

        private PlayerController _playerInside;

        public void Configure(Vector3 direction, float strength, ParticleSystem vfx = null)
        {
            baseWindDirection = direction.normalized;
            baseWindStrength = strength;
            windParticles = vfx;
        }

        public void SetWindParticles(ParticleSystem vfx)
        {
            windParticles = vfx;
            SyncParticles();
        }

        private void Reset()
        {
            BoxCollider col = GetComponent<BoxCollider>();
            col.isTrigger = true;
        }

        private void OnEnable()
        {
            WorldModifiers.OnModifiersChanged += SyncParticles;
        }

        private void OnDisable()
        {
            WorldModifiers.OnModifiersChanged -= SyncParticles;
            if (_playerInside != null)
            {
                _playerInside.externalWindVelocity = Vector3.zero;
                _playerInside = null;
            }
        }

        private void Start()
        {
            SyncParticles();
        }

        private void Update()
        {
            if (_playerInside != null)
            {
                Vector3 currentWind = baseWindDirection.normalized * (baseWindStrength * WorldModifiers.WindForceMult);
                _playerInside.externalWindVelocity = currentWind;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null)
            {
                _playerInside = pc;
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

        private void SyncParticles()
        {
            if (windParticles == null) return;
            var main = windParticles.main;
            var emission = windParticles.emission;
            float mult = WorldModifiers.WindForceMult;
            float absMult = Mathf.Abs(mult);

            main.simulationSpeed = Mathf.Clamp(0.4f + absMult * 1.1f, 0.25f, 3.2f);
            emission.rateOverTime = Mathf.Clamp(18f * absMult, 2f, 80f);

            // Reverse particle emitter orientation if windForceMult is negative!
            Vector3 effDir = baseWindDirection.normalized * (mult < 0f ? -1f : 1f);
            if (effDir.sqrMagnitude > 0.01f)
            {
                windParticles.transform.rotation = Quaternion.LookRotation(effDir, Vector3.up);
            }
        }
    }
}
