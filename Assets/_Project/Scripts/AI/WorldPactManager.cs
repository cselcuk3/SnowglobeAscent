// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: WorldPactManager applying validated AI parametric Blessings & Curses to player physics, obstacles, weather, tower ice bridge, fog, lighting, and globe shake (A2).
using System;
using UnityEngine;

namespace SnowglobeAscent
{
    public class WorldPactManager : MonoBehaviour
    {
        public static WorldPactManager Instance { get; private set; }

        [Header("Scene References")]
        [SerializeField] private PlayerController player;
        [SerializeField] private GameObject towerHelperPlatforms;
        [SerializeField] private Light sunLight;
        [SerializeField] private ParticleSystem snowfallParticles;
        [SerializeField] private Renderer snowglobeInteriorDomeRenderer;

        public PactPayload ActivePact { get; private set; } = PactPayload.CreateVanilla();
        public bool HasActivePact { get; private set; }

        public event Action<PactPayload> OnPactApplied;
        public event Action<string> OnPactRejected;
        public event Action OnPactReset;
        public event Action OnGlobeShake;

        private float _shakeCountdown;
        private Color _defaultLightColor = new Color(0.92f, 0.96f, 1.0f, 1f);
        private Color _defaultAmbientColor = new Color(0.58f, 0.68f, 0.80f, 1f);
        private MaterialPropertyBlock _domeMpb;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            _domeMpb = new MaterialPropertyBlock();
        }

        private void OnEnable()
        {
            if (Instance == null) Instance = this;
        }

        private void Start()
        {
            if (player == null) player = FindAnyObjectByType<PlayerController>();
            if (sunLight == null)
            {
                foreach (var l in FindObjectsByType<Light>(FindObjectsInactive.Exclude))
                {
                    if (l.type == LightType.Directional) { sunLight = l; break; }
                }
            }
            if (sunLight != null) _defaultLightColor = sunLight.color;
            _defaultAmbientColor = RenderSettings.ambientLight;

            if (towerHelperPlatforms == null)
            {
                var ten = GameObject.Find("Zone4_Ten_CentralSummitTower");
                if (ten != null)
                {
                    Transform helper = ten.transform.Find("TowerHelperPlatforms");
                    if (helper != null) towerHelperPlatforms = helper.gameObject;
                }
            }

            ResetPactSilent();
        }

        public void SetSceneHooks(PlayerController pc, GameObject helperBridge, Light directionalLight, ParticleSystem snowVfx, Renderer domeRenderer)
        {
            if (pc != null) player = pc;
            if (helperBridge != null) towerHelperPlatforms = helperBridge;
            if (directionalLight != null) sunLight = directionalLight;
            if (snowVfx != null) snowfallParticles = snowVfx;
            if (domeRenderer != null) snowglobeInteriorDomeRenderer = domeRenderer;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return;

            if (WorldModifiers.GlobeShakeInterval > 0.5f)
            {
                _shakeCountdown -= Time.deltaTime;
                if (_shakeCountdown <= 0f)
                {
                    _shakeCountdown = WorldModifiers.GlobeShakeInterval;
                    TriggerGlobeShake(0.38f, 0.55f);
                }
            }
        }

        public void ApplyPact(PactPayload pact)
        {
            if (pact == null) return;

            if (pact.forbiddenViolation)
            {
                TriggerGlobeShake(0.32f, 0.35f);
                OnPactRejected?.Invoke(pact.spiritReply);
                return;
            }

            // Cleanly reset prior pact before applying the new parametric world state
            ResetPactSilent();

            ActivePact = pact;
            HasActivePact = true;

            // 1. Player Physics
            if (player != null)
            {
                player.ApplyScaleImmediate(pact.playerScale);
                player.moveSpeedMult = pact.moveSpeedMult;
                player.jumpMult = pact.jumpMult;
                player.extraAirJumps = pact.extraAirJumps;
                player.gravityMult = pact.gravityMult;
                player.dashEnabled = pact.dashEnabled;
                player.dashPowerMult = pact.dashPowerMult;
                player.groundFrictionMult = pact.groundFrictionMult;
                player.bounciness = pact.bounciness;

                // Global cross-breeze when windForceMult is intense (> 1.4)
                if (pact.windForceMult > 1.4f)
                {
                    player.globalWindVelocity = new Vector3((pact.windForceMult - 1.2f) * 2.2f, 0f, 0f);
                }
                else
                {
                    player.globalWindVelocity = Vector3.zero;
                }
            }

            // 2. Obstacles & World Modifiers
            WorldModifiers.ObstacleSpeedMult = pact.obstacleSpeedMult;
            WorldModifiers.JumpPadMult = pact.jumpPadMult;
            WorldModifiers.WindForceMult = pact.windForceMult;
            WorldModifiers.CrumbleDelaySec = pact.crumbleDelaySec;
            WorldModifiers.SnowIntensity = pact.snowIntensity;
            WorldModifiers.FogDensity = pact.fogDensity;
            WorldModifiers.GlobeShakeInterval = pact.globeShakeInterval;
            WorldModifiers.IceBridgeActive = pact.spawnIceBridge;

            if (ColorUtility.TryParseHtmlString(pact.skyTintHex, out Color tint))
            {
                WorldModifiers.SkyTint = tint;
            }
            else
            {
                WorldModifiers.SkyTint = new Color(0.62f, 0.78f, 0.94f, 1f);
            }

            // 3. Tower Helper Ice Bridge
            if (towerHelperPlatforms != null)
            {
                towerHelperPlatforms.SetActive(pact.spawnIceBridge);
            }

            // 4. Atmosphere: Fog, Lighting, Snowfall, Dome Tint
            ApplyAtmosphereVisuals(WorldModifiers.SkyTint, pact.fogDensity, pact.snowIntensity);

            // 5. Globe Shake countdown
            _shakeCountdown = pact.globeShakeInterval > 0.5f ? pact.globeShakeInterval * 0.55f : 0f;

            WorldModifiers.NotifyChanged();
            GameManager.Instance?.RegisterPact();
            OnPactApplied?.Invoke(pact);
            GameManager.Instance?.ShowToast($"Pact Sealed: {pact.pactName}");
        }

        public void ResetPact()
        {
            ResetPactSilent();
            OnPactReset?.Invoke();
            GameManager.Instance?.ShowToast("Active Pact Cleared — Snowglobe Restored to Balance");
        }

        private void ResetPactSilent()
        {
            ActivePact = PactPayload.CreateVanilla();
            HasActivePact = false;
            _shakeCountdown = 0f;

            if (player != null)
            {
                player.ResetAllModifiers();
            }

            if (towerHelperPlatforms != null)
            {
                towerHelperPlatforms.SetActive(false);
            }

            WorldModifiers.ResetDefaults();
            ApplyAtmosphereVisuals(new Color(0.76f, 0.87f, 0.98f, 1f), 0.0074f, 1.0f);
        }

        public void TriggerGlobeShake(float intensity, float duration)
        {
            ThirdPersonCamera cam = FindAnyObjectByType<ThirdPersonCamera>();
            cam?.AddShake(intensity, duration);

            if (snowfallParticles != null)
            {
                snowfallParticles.Emit(Mathf.RoundToInt(45 * Mathf.Clamp(WorldModifiers.SnowIntensity, 0.5f, 4f)));
            }

            OnGlobeShake?.Invoke();
        }

        private void ApplyAtmosphereVisuals(Color skyTint, float fogDensity, float snowIntensity)
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = Mathf.Max(fogDensity, 0.0068f);
            RenderSettings.fogColor = Color.Lerp(new Color(0.72f, 0.84f, 0.96f, 1f), skyTint, 0.55f);

            if (sunLight != null)
            {
                sunLight.color = Color.Lerp(_defaultLightColor, skyTint, 0.42f);
            }
            if (RenderSettings.ambientMode == UnityEngine.Rendering.AmbientMode.Trilight)
            {
                RenderSettings.ambientSkyColor = Color.Lerp(new Color(0.56f, 0.74f, 0.94f, 1f), skyTint, 0.40f);
                RenderSettings.ambientEquatorColor = Color.Lerp(new Color(0.38f, 0.50f, 0.66f, 1f), skyTint, 0.35f);
                RenderSettings.ambientGroundColor = new Color(0.16f, 0.24f, 0.37f, 1f);
            }
            else
            {
                RenderSettings.ambientLight = Color.Lerp(_defaultAmbientColor, skyTint, 0.45f);
            }

            if (snowfallParticles != null)
            {
                var emission = snowfallParticles.emission;
                emission.rateOverTime = Mathf.Clamp(380f * snowIntensity, 120f, 1600f);
                var main = snowfallParticles.main;
                main.simulationSpeed = Mathf.Clamp(0.85f + snowIntensity * 0.30f, 0.6f, 2.4f);
            }

            if (snowglobeInteriorDomeRenderer != null)
            {
                if (_domeMpb == null) _domeMpb = new MaterialPropertyBlock();
                snowglobeInteriorDomeRenderer.GetPropertyBlock(_domeMpb);
                Color domeColor = HasActivePact ? Color.Lerp(Color.white, skyTint, 0.52f) : Color.white;
                _domeMpb.SetColor("_TintColor", domeColor);
                snowglobeInteriorDomeRenderer.SetPropertyBlock(_domeMpb);
            }
        }
    }
}
