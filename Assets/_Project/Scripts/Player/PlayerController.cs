// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Responsive 3D parkour CharacterController with coyote time, jump buffer, dash, platform delta carry, ground ring, and parametric AI physics modifiers.
using System;
using UnityEngine;

namespace SnowglobeAscent
{
    public interface IPlatformCarrier
    {
        Vector3 FramePositionDelta { get; }
        float FrameYawDeltaDegrees { get; }
        Vector3 RotationPivotWorld { get; }
    }

    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Base Movement Metrics")]
        [SerializeField] private float baseMoveSpeed = 7.4f;
        [SerializeField] private float rotationSmoothSpeed = 14f;
        [SerializeField] private float baseGroundAccel = 48f;
        [SerializeField] private float baseAirAccel = 22f;

        [Header("Jump & Feel")]
        [SerializeField] private float baseJumpHeight = 2.35f;
        [SerializeField] private float baseGravity = -24f;
        [SerializeField] private float coyoteTime = 0.12f;
        [SerializeField] private float jumpBufferTime = 0.12f;

        [Header("Dash")]
        [SerializeField] private float baseDashSpeed = 18.5f;
        [SerializeField] private float dashDuration = 0.16f;
        [SerializeField] private float baseDashCooldown = 1.8f;

        [Header("Safety Failsafe")]
        [SerializeField] private float fallDeathY = -12f;

        [Header("Parametric AI Runtime Modifiers")]
        public float playerScale = 1.0f;
        public float moveSpeedMult = 1.0f;
        public float jumpMult = 1.0f;
        public int extraAirJumps = 0;
        public float gravityMult = 1.0f;
        public bool dashEnabled = true;
        public float dashPowerMult = 1.0f;
        public float groundFrictionMult = 1.0f;
        public float bounciness = 0.0f;
        public Vector3 externalWindVelocity = Vector3.zero;
        public Vector3 globalWindVelocity = Vector3.zero;

        [Header("References")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Transform groundIndicator;

        public event Action OnJump;
        public event Action OnAirJump;
        public event Action OnDash;
        public event Action<float> OnLand;

        public bool IsGrounded => _isGrounded;
        public float DashCooldownRemaining => _dashCooldownTimer;
        public float DashCooldownNormalized => baseDashCooldown > 0.01f ? 1f - Mathf.Clamp01(_dashCooldownTimer / baseDashCooldown) : 1f;
        public int AirJumpsRemaining => _airJumpsRemaining;
        public Vector3 Velocity => new Vector3(_horizontalVelocity.x, _verticalVelocity, _horizontalVelocity.z);

        private CharacterController _cc;
        private Vector3 _horizontalVelocity;
        private float _verticalVelocity;
        private bool _isGrounded;
        private bool _wasGrounded;
        private float _coyoteTimer;
        private float _jumpBufferTimer;
        private int _airJumpsRemaining;

        private bool _isDashing;
        private float _dashTimer;
        private float _dashCooldownTimer;
        private Vector3 _dashDirection;

        private float _appliedScale = 1.0f;
        private IPlatformCarrier _activeCarrier;
        private float _lastAirVerticalVelocity;
        private float _launchMomentumTimer;

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
        }

        private void Start()
        {
            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
            ApplyScaleImmediate(playerScale);
        }

        public void SetCameraTransform(Transform cam)
        {
            cameraTransform = cam;
        }

        public void SetGroundIndicator(Transform indicator)
        {
            groundIndicator = indicator;
        }

        public void ResetAllModifiers()
        {
            playerScale = 1.0f;
            moveSpeedMult = 1.0f;
            jumpMult = 1.0f;
            extraAirJumps = 0;
            gravityMult = 1.0f;
            dashEnabled = true;
            dashPowerMult = 1.0f;
            groundFrictionMult = 1.0f;
            bounciness = 0.0f;
            globalWindVelocity = Vector3.zero;
            ApplyScaleImmediate(1.0f);
        }

        public void ApplyScaleImmediate(float newScale)
        {
            float clamped = Mathf.Clamp(newScale, 0.55f, 1.45f);
            bool growing = clamped > _appliedScale + 0.02f;
            playerScale = clamped;
            _appliedScale = clamped;
            transform.localScale = Vector3.one * clamped;
            if (_cc != null)
            {
                _cc.skinWidth = Mathf.Clamp(0.05f * clamped, 0.02f, 0.08f);
            }

            if (growing && _cc != null && _cc.enabled)
            {
                _cc.Move(Vector3.up * 0.35f);
            }
        }

        public void LaunchImpulse(Vector3 velocity)
        {
            if (velocity.y > 0f)
            {
                _verticalVelocity = Mathf.Max(_verticalVelocity, velocity.y);
                _isGrounded = false;
                _coyoteTimer = 0f;
                _airJumpsRemaining = extraAirJumps;
            }
            Vector3 horiz = new Vector3(velocity.x, 0f, velocity.z);
            if (horiz.sqrMagnitude > 0.01f)
            {
                _horizontalVelocity = horiz;
                _launchMomentumTimer = 1.65f;
            }
        }

        public void TeleportTo(Vector3 position, Quaternion rotation)
        {
            _horizontalVelocity = Vector3.zero;
            _verticalVelocity = 0f;
            _isDashing = false;
            _activeCarrier = null;
            externalWindVelocity = Vector3.zero;

            if (_cc != null)
            {
                _cc.enabled = false;
                transform.SetPositionAndRotation(position, rotation);
                _cc.enabled = true;
            }
            else
            {
                transform.SetPositionAndRotation(position, rotation);
            }
        }

        private void Update()
        {
            if (Mathf.Abs(playerScale - _appliedScale) > 0.005f)
            {
                ApplyScaleImmediate(playerScale);
            }

            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
            {
                UpdateGroundIndicator();
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            if (_dashCooldownTimer > 0f)
            {
                _dashCooldownTimer = Mathf.Max(0f, _dashCooldownTimer - dt);
            }

            // 1. Platform Carry Delta (avoid raw parenting so non-uniform obstacle scale never distorts player)
            if (_isGrounded && _activeCarrier != null)
            {
                Vector3 carryMove = _activeCarrier.FramePositionDelta;
                float yawDelta = _activeCarrier.FrameYawDeltaDegrees;
                if (Mathf.Abs(yawDelta) > 0.0001f)
                {
                    Vector3 pivot = _activeCarrier.RotationPivotWorld;
                    Vector3 offset = transform.position - pivot;
                    Vector3 rotatedOffset = Quaternion.Euler(0f, yawDelta, 0f) * offset;
                    carryMove += (rotatedOffset - offset);
                    transform.Rotate(0f, yawDelta, 0f, Space.World);
                }
                if (carryMove.sqrMagnitude > 0f)
                {
                    _cc.Move(carryMove);
                }
            }

            // 2. Read Input (Unity 6 New Input System via GameInput)
            Vector2 move2D = GameInput.GetMoveVector();
            Vector3 rawInput = new Vector3(move2D.x, 0f, move2D.y);

            Vector3 moveDir = GetCameraRelativeDirection(rawInput);

            if (GameInput.JumpPressedThisFrame())
            {
                _jumpBufferTimer = jumpBufferTime;
            }
            else if (_jumpBufferTimer > 0f)
            {
                _jumpBufferTimer -= dt;
            }

            if (GameInput.DashPressedThisFrame() && dashEnabled && _dashCooldownTimer <= 0f && !_isDashing)
            {
                StartDash(moveDir);
            }

            // 3. Coyote Timer
            if (_isGrounded)
            {
                _coyoteTimer = coyoteTime;
                _airJumpsRemaining = extraAirJumps;
            }
            else
            {
                _coyoteTimer = Mathf.Max(0f, _coyoteTimer - dt);
            }

            // 4. Jump Execution
            float effGravity = baseGravity * Mathf.Clamp(gravityMult, 0.38f, 1.60f);
            float effJumpHeight = baseJumpHeight * Mathf.Clamp(jumpMult, 0.75f, 1.55f);
            float jumpVelocity = Mathf.Sqrt(Mathf.Abs(2f * effGravity * effJumpHeight));

            if (_jumpBufferTimer > 0f)
            {
                if (_coyoteTimer > 0f)
                {
                    _verticalVelocity = jumpVelocity;
                    _isGrounded = false;
                    _coyoteTimer = 0f;
                    _jumpBufferTimer = 0f;
                    _isDashing = false;
                    OnJump?.Invoke();
                }
                else if (_airJumpsRemaining > 0)
                {
                    _verticalVelocity = jumpVelocity * 0.94f;
                    _airJumpsRemaining--;
                    _jumpBufferTimer = 0f;
                    _isDashing = false;
                    OnAirJump?.Invoke();
                }
            }

            // 5. Horizontal Movement & Friction (Supports slippery ice!)
            if (_isDashing)
            {
                _dashTimer -= dt;
                float effDashSpeed = baseDashSpeed * Mathf.Clamp(dashPowerMult, 0.60f, 1.65f);
                _horizontalVelocity = _dashDirection * effDashSpeed;
                _verticalVelocity = Mathf.Max(_verticalVelocity, 0f);
                if (_dashTimer <= 0f)
                {
                    _isDashing = false;
                    _horizontalVelocity *= 0.55f;
                }
            }
            else
            {
                float targetSpeed = baseMoveSpeed * Mathf.Clamp(moveSpeedMult, 0.55f, 1.75f);
                Vector3 desiredVel = moveDir * targetSpeed;
                float friction = Mathf.Clamp(groundFrictionMult, 0.15f, 1.20f);
                float accel = _isGrounded ? (baseGroundAccel * friction) : baseAirAccel;

                // Slippery ice keeps momentum when releasing input; JumpPad ballistic arc preserves launch speed!
                if (_isGrounded)
                {
                    _launchMomentumTimer = 0f;
                    if (rawInput.sqrMagnitude < 0.01f)
                    {
                        float decel = baseGroundAccel * friction * (friction < 0.5f ? 0.35f : 1.0f);
                        _horizontalVelocity = Vector3.MoveTowards(_horizontalVelocity, Vector3.zero, decel * dt);
                    }
                    else
                    {
                        _horizontalVelocity = Vector3.MoveTowards(_horizontalVelocity, desiredVel, accel * dt);
                    }
                }
                else if (_launchMomentumTimer > 0f)
                {
                    _launchMomentumTimer = Mathf.Max(0f, _launchMomentumTimer - dt);
                    // Preserve JumpPad ballistic arc; allow gentle directional steering only when pressing WASD
                    if (rawInput.sqrMagnitude > 0.01f)
                    {
                        _horizontalVelocity = Vector3.MoveTowards(_horizontalVelocity, desiredVel, 4.5f * dt);
                    }
                }
                else
                {
                    _horizontalVelocity = Vector3.MoveTowards(_horizontalVelocity, desiredVel, accel * dt);
                }

                // Gravity
                _verticalVelocity += effGravity * dt;
                if (_verticalVelocity < -42f) _verticalVelocity = -42f;
            }

            // Rotate smoothly toward movement
            if (moveDir.sqrMagnitude > 0.01f)
            {
                Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSmoothSpeed * dt);
            }

            // 6. Apply Combined Motion (including WindZone + Global Wind)
            Vector3 windTotal = externalWindVelocity + globalWindVelocity;
            if (_isGrounded) windTotal *= 0.55f; // stronger wind effect mid-air

            Vector3 totalMove = (_horizontalVelocity + windTotal) * dt + Vector3.up * (_verticalVelocity * dt);
            _lastAirVerticalVelocity = _verticalVelocity;
            _activeCarrier = null;

            CollisionFlags flags = _cc.Move(totalMove);
            _wasGrounded = _isGrounded;
            _isGrounded = (flags & CollisionFlags.Below) != 0 || _cc.isGrounded;

            if ((flags & CollisionFlags.Above) != 0 && _verticalVelocity > 0f)
            {
                _verticalVelocity = -1f;
            }

            // Landing & Bounciness
            if (_isGrounded)
            {
                if (!_wasGrounded && _lastAirVerticalVelocity < -3.5f)
                {
                    float impactSpeed = Mathf.Abs(_lastAirVerticalVelocity);
                    OnLand?.Invoke(impactSpeed);

                    if (bounciness > 0.05f && impactSpeed > 5.5f)
                    {
                        _verticalVelocity = impactSpeed * Mathf.Clamp(bounciness, 0f, 0.70f);
                        _isGrounded = false;
                        OnJump?.Invoke();
                    }
                    else
                    {
                        _verticalVelocity = -2.5f;
                    }
                }
                else if (_verticalVelocity < 0f)
                {
                    _verticalVelocity = -2.5f;
                }
            }

            // Failsafe fall check
            if (transform.position.y < fallDeathY && CheckpointSystem.Instance != null)
            {
                CheckpointSystem.Instance.RespawnPlayer(this);
            }

            UpdateGroundIndicator();
        }

        private void StartDash(Vector3 moveDir)
        {
            _isDashing = true;
            _dashTimer = dashDuration;
            _dashCooldownTimer = baseDashCooldown;
            _dashDirection = moveDir.sqrMagnitude > 0.05f ? moveDir.normalized : transform.forward;
            transform.rotation = Quaternion.LookRotation(_dashDirection, Vector3.up);
            OnDash?.Invoke();

            ThirdPersonCamera cam = FindAnyObjectByType<ThirdPersonCamera>();
            cam?.AddShake(0.14f, 0.14f);
        }

        private Vector3 GetCameraRelativeDirection(Vector3 input)
        {
            if (input.sqrMagnitude < 0.001f) return Vector3.zero;
            if (cameraTransform == null)
            {
                if (Camera.main != null) cameraTransform = Camera.main.transform;
                else return input;
            }

            Vector3 forward = cameraTransform.forward;
            forward.y = 0f;
            forward.Normalize();

            Vector3 right = cameraTransform.right;
            right.y = 0f;
            right.Normalize();

            Vector3 dir = forward * input.z + right * input.x;
            return dir.sqrMagnitude > 0.001f ? dir.normalized : Vector3.zero;
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (hit.normal.y > 0.45f)
            {
                IPlatformCarrier carrier = hit.collider.GetComponentInParent<IPlatformCarrier>();
                if (carrier != null)
                {
                    _activeCarrier = carrier;
                }
            }
        }

        private void UpdateGroundIndicator()
        {
            if (groundIndicator == null) return;
            Vector3 rayOrigin = transform.position + Vector3.up * 0.2f;
            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 25f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.gameObject != gameObject && !hit.collider.transform.IsChildOf(transform))
                {
                    groundIndicator.gameObject.SetActive(true);
                    groundIndicator.position = hit.point + Vector3.up * 0.03f;
                    groundIndicator.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
                    float distScale = Mathf.Clamp(1.05f - hit.distance * 0.035f, 0.4f, 1.05f) * _appliedScale;
                    groundIndicator.localScale = new Vector3(distScale, 0.02f, distScale);
                    return;
                }
            }
            groundIndicator.gameObject.SetActive(false);
        }
    }
}
