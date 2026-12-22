// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Articulated procedural character animator for the stylized Winter Explorer (Idle, Run, Jump, Air-Jump Flip, Dash, Fall, Land Squash & Wind Scarf) synced to PlayerController physics.
using UnityEngine;

namespace SnowglobeAscent
{
    public class PlayerAnimator : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerController player;
        [SerializeField] private Transform visualRoot;

        private Transform _pelvis;
        private Transform _torso;
        private Transform _head;
        private Transform _scarfTail;
        private Transform _armL, _forearmL;
        private Transform _armR, _forearmR;
        private Transform _legL, _shinL;
        private Transform _legR, _shinR;

        private Vector3 _pelvisBaseLocalPos;
        private Vector3 _visualBaseLocalScale = Vector3.one;
        private Quaternion _scarfBaseLocalRot;

        private float _runCycle;
        private float _flipProgress = 1f;
        private float _dashAnimTimer;
        private float _landSquash;
        private float _blendRun;
        private float _blendAir;

        private bool _initialized;

        public void Wire(PlayerController pc, Transform root)
        {
            player = pc;
            visualRoot = root;
            CacheRigPivots();
        }

        private void Awake()
        {
            if (player == null) player = GetComponent<PlayerController>();
            CacheRigPivots();
        }

        private void OnEnable()
        {
            if (player == null) player = GetComponent<PlayerController>();
            if (player != null)
            {
                player.OnJump += HandleJump;
                player.OnAirJump += HandleAirJump;
                player.OnDash += HandleDash;
                player.OnLand += HandleLand;
            }
        }

        private void OnDisable()
        {
            if (player != null)
            {
                player.OnJump -= HandleJump;
                player.OnAirJump -= HandleAirJump;
                player.OnDash -= HandleDash;
                player.OnLand -= HandleLand;
            }
        }

        private void CacheRigPivots()
        {
            if (visualRoot == null)
            {
                Transform found = transform.Find("WinterExplorer_Visual");
                if (found != null) visualRoot = found;
            }
            if (visualRoot == null) return;

            _visualBaseLocalScale = visualRoot.localScale;
            _pelvis = FindDeep(visualRoot, "Pelvis_Pivot");
            _torso = FindDeep(visualRoot, "Torso_Pivot");
            _head = FindDeep(visualRoot, "Head_Pivot");
            _scarfTail = FindDeep(visualRoot, "Scarf_Tail_Pivot");
            _armL = FindDeep(visualRoot, "Arm_L_Pivot");
            _forearmL = FindDeep(visualRoot, "Forearm_L_Pivot");
            _armR = FindDeep(visualRoot, "Arm_R_Pivot");
            _forearmR = FindDeep(visualRoot, "Forearm_R_Pivot");
            _legL = FindDeep(visualRoot, "Leg_L_Pivot");
            _shinL = FindDeep(visualRoot, "Shin_L_Pivot");
            _legR = FindDeep(visualRoot, "Leg_R_Pivot");
            _shinR = FindDeep(visualRoot, "Shin_R_Pivot");

            if (_pelvis != null) _pelvisBaseLocalPos = _pelvis.localPosition;
            if (_scarfTail != null) _scarfBaseLocalRot = _scarfTail.localRotation;
            _initialized = _pelvis != null && _torso != null;
        }

        private static Transform FindDeep(Transform root, string targetName)
        {
            if (root.name == targetName) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform res = FindDeep(root.GetChild(i), targetName);
                if (res != null) return res;
            }
            return null;
        }

        private void HandleJump()
        {
            _landSquash = -0.18f; // upward stretch!
        }

        private void HandleAirJump()
        {
            _flipProgress = 0f; // joyful 360-degree mid-air front flip!
        }

        private void HandleDash()
        {
            _dashAnimTimer = 0.24f;
        }

        private void HandleLand(float impactSpeed)
        {
            _landSquash = Mathf.Clamp(impactSpeed / 22f, 0.14f, 0.34f);
        }

        private void LateUpdate()
        {
            if (!_initialized)
            {
                CacheRigPivots();
                if (!_initialized) return;
            }
            if (player == null) return;

            float dt = Time.deltaTime;
            if (dt <= 0.0001f) return;

            Vector3 vel = player.Velocity;
            float horizSpeed = new Vector2(vel.x, vel.z).magnitude;
            bool grounded = player.IsGrounded;

            float targetRun = grounded ? Mathf.Clamp01(horizSpeed / 6.5f) : 0f;
            _blendRun = Mathf.Lerp(_blendRun, targetRun, dt * 12f);
            _blendAir = Mathf.Lerp(_blendAir, grounded ? 0f : 1f, dt * 11f);

            if (_dashAnimTimer > 0f) _dashAnimTimer = Mathf.Max(0f, _dashAnimTimer - dt);
            float dashBlend = Mathf.Clamp01(_dashAnimTimer / 0.18f);

            // Advance stride cycle proportional to actual speed (faster with speed blessings!)
            if (horizSpeed > 0.25f)
            {
                _runCycle += dt * (4.2f + horizSpeed * 1.15f);
            }

            // Advance 360-degree Air-Jump flip
            float flipAngle = 0f;
            if (_flipProgress < 1f)
            {
                _flipProgress = Mathf.Min(1f, _flipProgress + dt * 2.55f);
                float eased = 1f - Mathf.Pow(1f - _flipProgress, 2.2f);
                flipAngle = eased * 360f;
            }

            // Recover landing squash/stretch elastically
            _landSquash = Mathf.Lerp(_landSquash, 0f, dt * 10f);
            if (visualRoot != null)
            {
                float sy = 1f - _landSquash * 0.55f;
                float sxz = 1f + _landSquash * 0.32f;
                visualRoot.localScale = new Vector3(
                    _visualBaseLocalScale.x * sxz,
                    _visualBaseLocalScale.y * sy,
                    _visualBaseLocalScale.z * sxz);
            }

            float t = Time.time;
            float s = Mathf.Sin(_runCycle);
            float c = Mathf.Cos(_runCycle);

            // 1. Pelvis bob & Air-Jump flip
            float idleBob = Mathf.Sin(t * 2.6f) * 0.018f * (1f - _blendRun) * (1f - _blendAir);
            float runBob = Mathf.Abs(s) * 0.055f * _blendRun;
            _pelvis.localPosition = _pelvisBaseLocalPos + new Vector3(0f, idleBob + runBob, 0f);
            _pelvis.localRotation = Quaternion.Euler(flipAngle, s * 6f * _blendRun, -s * 3.5f * _blendRun);

            // 2. Torso lean (run lean, dash lean, fall tilt)
            float torsoPitch = _blendRun * 14f + dashBlend * 34f + _blendAir * (vel.y > 0f ? -8f : 10f);
            float torsoYaw = -s * 9f * _blendRun;
            _torso.localRotation = Quaternion.Euler(torsoPitch, torsoYaw, 0f);

            // 3. Head counter-balance & subtle idle look
            if (_head != null)
            {
                float headPitch = -torsoPitch * 0.45f + Mathf.Sin(t * 1.9f) * 3f * (1f - _blendRun);
                float headYaw = Mathf.Sin(t * 1.15f) * 6f * (1f - _blendRun) * (1f - _blendAir);
                _head.localRotation = Quaternion.Euler(headPitch, headYaw, 0f);
            }

            // 4. Legs & Knees (Opposite stride on ground, dynamic tuck in air!)
            float legRunL = -s * 54f * _blendRun;
            float legRunR = s * 54f * _blendRun;
            float shinRunL = Mathf.Max(0f, c) * 62f * _blendRun;
            float shinRunR = Mathf.Max(0f, -c) * 62f * _blendRun;

            float airLegL = vel.y > 0f ? -44f : -18f;
            float airLegR = vel.y > 0f ? 26f : -28f;
            float airShinL = vel.y > 0f ? 68f : 38f;
            float airShinR = vel.y > 0f ? 28f : 44f;

            float finalLegL = Mathf.Lerp(legRunL, airLegL, _blendAir);
            float finalLegR = Mathf.Lerp(legRunR, airLegR, _blendAir);
            float finalShinL = Mathf.Lerp(shinRunL, airShinL, _blendAir);
            float finalShinR = Mathf.Lerp(shinRunR, airShinR, _blendAir);

            if (_legL != null) _legL.localRotation = Quaternion.Euler(finalLegL, 0f, 0f);
            if (_legR != null) _legR.localRotation = Quaternion.Euler(finalLegR, 0f, 0f);
            if (_shinL != null) _shinL.localRotation = Quaternion.Euler(finalShinL, 0f, 0f);
            if (_shinR != null) _shinR.localRotation = Quaternion.Euler(finalShinR, 0f, 0f);

            // 5. Arms & Elbows (Opposite arm swing, lifted in air, swept back on dash!)
            float idleArm = Mathf.Sin(t * 2.2f) * 4f * (1f - _blendRun) * (1f - _blendAir);
            float armRunL = s * 48f * _blendRun + idleArm;
            float armRunR = -s * 48f * _blendRun - idleArm;
            float elbowRunL = -Mathf.Lerp(12f, 52f, _blendRun * (0.5f + 0.5f * Mathf.Clamp01(s)));
            float elbowRunR = -Mathf.Lerp(12f, 52f, _blendRun * (0.5f + 0.5f * Mathf.Clamp01(-s)));

            float airArmPitch = vel.y > 0f ? -128f : -112f;
            float airArmSpread = vel.y > 0f ? 26f : 44f;

            float finalArmLPitch = Mathf.Lerp(Mathf.Lerp(armRunL, airArmPitch, _blendAir), 58f, dashBlend);
            float finalArmRPitch = Mathf.Lerp(Mathf.Lerp(armRunR, airArmPitch, _blendAir), 58f, dashBlend);
            float finalArmSpread = Mathf.Lerp(6f, airArmSpread, _blendAir) + dashBlend * 14f;

            if (_armL != null) _armL.localRotation = Quaternion.Euler(finalArmLPitch, 0f, finalArmSpread);
            if (_armR != null) _armR.localRotation = Quaternion.Euler(finalArmRPitch, 0f, -finalArmSpread);
            if (_forearmL != null) _forearmL.localRotation = Quaternion.Euler(Mathf.Lerp(elbowRunL, -22f, _blendAir), 0f, 0f);
            if (_forearmR != null) _forearmR.localRotation = Quaternion.Euler(Mathf.Lerp(elbowRunR, -22f, _blendAir), 0f, 0f);

            // 6. Dynamic Wind & Speed Scarf Tail Flutter!
            if (_scarfTail != null)
            {
                float windMag = Mathf.Abs(WorldModifiers.WindForceMult);
                float flutterFreq = 5.5f + horizSpeed * 1.1f + windMag * 2.5f;
                float lift = Mathf.Clamp(horizSpeed * 4.5f + dashBlend * 42f + (vel.y < -2f ? Mathf.Abs(vel.y) * 3.5f : 0f), 0f, 75f);
                float waveX = Mathf.Sin(t * flutterFreq) * (8f + horizSpeed * 1.6f);
                float waveZ = Mathf.Cos(t * flutterFreq * 0.8f) * (6f + windMag * 5f);
                _scarfTail.localRotation = _scarfBaseLocalRot * Quaternion.Euler(lift + waveX, 0f, waveZ);
            }
        }
    }
}
