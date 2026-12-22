// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Modular rotating wheel platform and crimson sweeping hazard bar with IPlatformCarrier carry and frost slow visual feedback.
using UnityEngine;

namespace SnowglobeAscent
{
    public class RotatingWheel : MonoBehaviour, IPlatformCarrier
    {
        [Header("Rotation Settings")]
        [SerializeField] private Vector3 localAxis = Vector3.up;
        [SerializeField] private float degreesPerSecond = 40f;
        [SerializeField] private bool isHazardSweeper = false;
        [SerializeField] private float hazardKnockback = 12f;
        [SerializeField] private float hazardDamage = 50f;

        [Header("Visual Frost Feedback")]
        [SerializeField] private Color normalTint = Color.white;
        [SerializeField] private Color frostSlowTint = new Color(0.35f, 0.92f, 1.0f, 1f);

        public Vector3 FramePositionDelta => Vector3.zero;
        public float FrameYawDeltaDegrees => _lastYawDelta;
        public Vector3 RotationPivotWorld => transform.position;

        private float _lastYawDelta;
        private Renderer[] _renderers;
        private MaterialPropertyBlock _mpb;
        private bool _wasFrosted;
        private float _hitCooldown;

        public void Configure(Vector3 axis, float degPerSec, bool hazardSweeper = false, float knockback = 12f)
        {
            localAxis = axis.normalized;
            degreesPerSecond = degPerSec;
            isHazardSweeper = hazardSweeper;
            hazardKnockback = knockback;
        }

        private void Awake()
        {
            _renderers = GetComponentsInChildren<Renderer>();
            _mpb = new MaterialPropertyBlock();
            if (isHazardSweeper)
            {
                normalTint = new Color(0.90f, 0.22f, 0.21f, 1f);
            }
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Paused)
            {
                _lastYawDelta = 0f;
                return;
            }

            if (_hitCooldown > 0f) _hitCooldown -= Time.deltaTime;

            float speedMult = WorldModifiers.ObstacleSpeedMult;
            float angleDelta = degreesPerSecond * speedMult * Time.deltaTime;

            transform.Rotate(localAxis, angleDelta, Space.Self);
            _lastYawDelta = (!isHazardSweeper && Mathf.Abs(localAxis.y) > 0.5f) ? angleDelta * Mathf.Sign(localAxis.y) : 0f;

            bool isFrosted = Mathf.Abs(speedMult) < 0.7f;
            if (isFrosted != _wasFrosted)
            {
                _wasFrosted = isFrosted;
                ApplyFrostTint(isFrosted);
            }
        }

        private void ApplyFrostTint(bool frosted)
        {
            if (_renderers == null || _renderers.Length == 0) return;
            foreach (Renderer r in _renderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(_mpb);
                if (frosted)
                {
                    _mpb.SetColor("_BaseColor", frostSlowTint);
                    _mpb.SetColor("_EmissionColor", frostSlowTint * 0.9f);
                }
                else
                {
                    _mpb.Clear();
                }
                r.SetPropertyBlock(_mpb);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!isHazardSweeper || _hitCooldown > 0f) return;
            TrySweepPlayer(other);
        }

        private void OnTriggerStay(Collider other)
        {
            if (!isHazardSweeper || _hitCooldown > 0f) return;
            TrySweepPlayer(other);
        }

        private void TrySweepPlayer(Collider other)
        {
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc == null) return;

            _hitCooldown = 0.45f;
            Vector3 away = (pc.transform.position - transform.position);
            away.y = 0f;
            if (away.sqrMagnitude < 0.01f) away = Vector3.forward;
            away.Normalize();

            // Apply 50% HP hazard damage (2 hits = kill & respawn!)
            PlayerHealth health = other.GetComponent<PlayerHealth>();
            if (health != null && hazardDamage > 0f)
            {
                health.TakeDamage(hazardDamage);
            }

            // Tangential + outward knockback
            Vector3 tangent = Vector3.Cross(Vector3.up, away) * Mathf.Sign(degreesPerSecond * WorldModifiers.ObstacleSpeedMult);
            Vector3 push = (away * 0.7f + tangent * 0.5f).normalized * hazardKnockback + Vector3.up * 4.5f;
            pc.LaunchImpulse(push);

            ThirdPersonCamera cam = FindAnyObjectByType<ThirdPersonCamera>();
            cam?.AddShake(0.32f, 0.25f);
        }
    }
}
