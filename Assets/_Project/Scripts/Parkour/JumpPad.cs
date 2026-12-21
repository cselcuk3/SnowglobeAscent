// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Glowing cyan JumpPad launching the player along configurable vector scaled by WorldModifiers.JumpPadMult.
using System;
using UnityEngine;

namespace SnowglobeAscent
{
    public class JumpPad : MonoBehaviour
    {
        public static event Action OnAnyJumpPadTriggered;

        [SerializeField] private Vector3 launchVelocity = new Vector3(0f, 15.5f, 0f);
        [SerializeField] private float cooldown = 0.25f;

        private float _cooldownTimer;
        private Vector3 _baseScale;
        private float _bounceAnim;

        public void Configure(Vector3 velocity)
        {
            launchVelocity = velocity;
        }

        private void Awake()
        {
            _baseScale = transform.localScale;
        }

        private void Update()
        {
            if (_cooldownTimer > 0f) _cooldownTimer -= Time.deltaTime;

            if (_bounceAnim > 0f)
            {
                _bounceAnim = Mathf.Max(0f, _bounceAnim - Time.deltaTime * 4f);
                float pulse = 1f + Mathf.Sin(_bounceAnim * Mathf.PI) * 0.28f;
                transform.localScale = new Vector3(_baseScale.x * (1f + (pulse - 1f) * 0.4f), _baseScale.y * pulse, _baseScale.z * (1f + (pulse - 1f) * 0.4f));
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_cooldownTimer > 0f) return;
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc == null) return;

            _cooldownTimer = cooldown;
            _bounceAnim = 1f;

            float mult = Mathf.Clamp(WorldModifiers.JumpPadMult, 0.70f, 1.70f);
            Vector3 finalVel = new Vector3(launchVelocity.x * Mathf.Lerp(1f, mult, 0.45f), launchVelocity.y * mult, launchVelocity.z * Mathf.Lerp(1f, mult, 0.45f));
            pc.LaunchImpulse(finalVel);
            OnAnyJumpPadTriggered?.Invoke();
        }
    }
}
