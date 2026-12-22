// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Smooth third-person orbit camera with wall-clip SphereCast protection, camera shake, and exterior Snowglobe menu/victory orbit mode.
using UnityEngine;

namespace SnowglobeAscent
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        [Header("Target & Framing")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 pivotOffset = new Vector3(0f, 1.55f, 0f);
        [SerializeField] private float distance = 6.8f;
        [SerializeField] private float minDistance = 3.5f;
        [SerializeField] private float maxDistance = 11.0f;

        [Header("Orbit Settings")]
        [SerializeField] private float mouseSensitivity = 2.8f;
        [SerializeField] private float minPitch = -22f;
        [SerializeField] private float maxPitch = 68f;
        [SerializeField] private float followSmoothTime = 12f;

        [Header("Collision")]
        [SerializeField] private float collisionRadius = 0.28f;
        [SerializeField] private LayerMask collisionMask = ~0;

        [Header("Exterior Snowglobe Orbit (Main Menu & Victory)")]
        [SerializeField] private Vector3 snowglobeCenter = new Vector3(0f, 10f, 0f);
        [SerializeField] private float exteriorRadius = 148f;
        [SerializeField] private float exteriorHeight = 36f;
        [SerializeField] private float exteriorOrbitSpeed = 7f;
        [SerializeField] private float modeBlendSpeed = 4.5f;

        private float _yaw;
        private float _pitch = 16f;
        private float _exteriorAngle = -110f;
        private float _shakeIntensity;
        private float _shakeTimer;
        private float _shakeDuration;

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            if (target != null)
            {
                _yaw = target.eulerAngles.y;
            }
        }

        public void AddShake(float intensity, float duration)
        {
            _shakeIntensity = Mathf.Max(_shakeIntensity, intensity);
            _shakeDuration = Mathf.Max(_shakeDuration, duration);
            _shakeTimer = Mathf.Max(_shakeTimer, duration);
        }

        private void Start()
        {
            if (target == null)
            {
                PlayerController pc = FindAnyObjectByType<PlayerController>();
                if (pc != null) target = pc.transform;
            }
            if (target != null)
            {
                _yaw = target.eulerAngles.y;
            }

            // Snap immediately to scenic exterior Snowglobe vantage when starting in Main Menu
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.MainMenu)
            {
                float rad = _exteriorAngle * Mathf.Deg2Rad;
                Vector3 extPos = new Vector3(
                    snowglobeCenter.x + Mathf.Cos(rad) * exteriorRadius,
                    exteriorHeight,
                    snowglobeCenter.z + Mathf.Sin(rad) * exteriorRadius
                );
                transform.position = extPos;
                transform.rotation = Quaternion.LookRotation((snowglobeCenter - extPos).normalized, Vector3.up);
            }
        }

        private void LateUpdate()
        {
            float dt = Time.unscaledDeltaTime;
            GameState state = GameManager.Instance != null ? GameManager.Instance.CurrentState : GameState.Playing;

            // Camera Shake decay
            Vector3 shakeOffset = Vector3.zero;
            if (_shakeTimer > 0f)
            {
                _shakeTimer = Mathf.Max(0f, _shakeTimer - dt);
                float ratio = _shakeDuration > 0.001f ? (_shakeTimer / _shakeDuration) : 0f;
                float amp = _shakeIntensity * ratio;
                shakeOffset = new Vector3(
                    (Mathf.PerlinNoise(Time.unscaledTime * 35f, 1.3f) - 0.5f) * 2f * amp,
                    (Mathf.PerlinNoise(4.7f, Time.unscaledTime * 35f) - 0.5f) * 2f * amp,
                    0f
                );
                if (_shakeTimer <= 0f)
                {
                    _shakeIntensity = 0f;
                    _shakeDuration = 0f;
                }
            }

            if (state == GameState.MainMenu || state == GameState.Victory)
            {
                _exteriorAngle += exteriorOrbitSpeed * dt;
                float rad = _exteriorAngle * Mathf.Deg2Rad;
                Vector3 desiredPos = new Vector3(
                    snowglobeCenter.x + Mathf.Cos(rad) * exteriorRadius,
                    exteriorHeight,
                    snowglobeCenter.z + Mathf.Sin(rad) * exteriorRadius
                );
                Quaternion desiredRot = Quaternion.LookRotation((snowglobeCenter - desiredPos).normalized, Vector3.up);

                transform.position = Vector3.Lerp(transform.position, desiredPos + shakeOffset, 1f - Mathf.Exp(-modeBlendSpeed * dt));
                transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, 1f - Mathf.Exp(-modeBlendSpeed * dt));
                return;
            }

            if (target == null) return;

            if (state == GameState.Playing)
            {
                Vector2 lookDelta = GameInput.GetMouseDelta();
                _yaw += lookDelta.x * mouseSensitivity;
                _pitch -= lookDelta.y * mouseSensitivity;
                _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);

                float scroll = GameInput.GetMouseScrollY();
                if (Mathf.Abs(scroll) > 0.001f)
                {
                    distance = Mathf.Clamp(distance - scroll * 4f, minDistance, maxDistance);
                }
            }

            Quaternion orbitRot = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 pivot = target.position + pivotOffset * Mathf.Clamp(target.localScale.y, 0.55f, 1.45f);
            Vector3 backDir = orbitRot * Vector3.back;

            float safeDist = distance;
            RaycastHit[] hits = Physics.SphereCastAll(pivot, collisionRadius, backDir, distance, collisionMask, QueryTriggerInteraction.Ignore);
            foreach (RaycastHit hit in hits)
            {
                if (hit.collider.transform == target || hit.collider.transform.IsChildOf(target)) continue;
                if (hit.collider.gameObject.name.Contains("SnowglobeDome")) continue;
                if (hit.distance < safeDist)
                {
                    safeDist = Mathf.Max(1.1f, hit.distance - 0.15f);
                }
            }

            Vector3 targetCamPos = pivot + backDir * safeDist + shakeOffset;
            float smooth = 1f - Mathf.Exp(-followSmoothTime * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, targetCamPos, smooth);
            transform.LookAt(pivot);
        }
    }
}
