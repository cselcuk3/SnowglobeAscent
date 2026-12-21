// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Summit Escape Portal unlocked upon collecting 3/3 Frost Crystals.
using System;
using UnityEngine;

namespace SnowglobeAscent
{
    public class SummitPortal : MonoBehaviour
    {
        public static event Action OnPortalActivated;
        public static event Action OnPortalEntered;

        [SerializeField] private Renderer portalCoreRenderer;
        [SerializeField] private Transform portalRingTransform;
        [SerializeField] private Color lockedColor = new Color(0.55f, 0.20f, 0.35f, 1f);
        [SerializeField] private Color unlockedColor = new Color(0.0f, 0.95f, 1.0f, 1f);

        private MaterialPropertyBlock _mpb;
        private bool _unlocked;
        private float _lockedMsgCooldown;

        public void Configure(Renderer coreRenderer, Transform ring)
        {
            portalCoreRenderer = coreRenderer;
            portalRingTransform = ring;
        }

        private void Awake()
        {
            _mpb = new MaterialPropertyBlock();
        }

        private void OnEnable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnPortalUnlocked += HandlePortalUnlocked;
            }
        }

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnPortalUnlocked -= HandlePortalUnlocked;
                GameManager.Instance.OnPortalUnlocked += HandlePortalUnlocked;
                _unlocked = GameManager.Instance.IsPortalUnlocked;
            }
            UpdateVisual(_unlocked);
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnPortalUnlocked -= HandlePortalUnlocked;
            }
        }

        private void Update()
        {
            if (_lockedMsgCooldown > 0f) _lockedMsgCooldown -= Time.deltaTime;
            if (portalRingTransform != null)
            {
                float spin = _unlocked ? 95f : 18f;
                portalRingTransform.Rotate(Vector3.forward, spin * Time.deltaTime, Space.Self);
            }
        }

        private void HandlePortalUnlocked()
        {
            _unlocked = true;
            UpdateVisual(true);
            OnPortalActivated?.Invoke();
        }

        private void UpdateVisual(bool unlocked)
        {
            if (portalCoreRenderer == null) return;
            if (_mpb == null) _mpb = new MaterialPropertyBlock();
            Color c = unlocked ? unlockedColor : lockedColor;
            portalCoreRenderer.GetPropertyBlock(_mpb);
            _mpb.SetColor("_BaseColor", c);
            portalCoreRenderer.SetPropertyBlock(_mpb);
            _mpb.SetColor("_EmissionColor", c * (unlocked ? 3.5f : 0.6f));
            portalCoreRenderer.SetPropertyBlock(_mpb);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<PlayerController>() == null) return;

            if (GameManager.Instance != null && GameManager.Instance.IsPortalUnlocked)
            {
                OnPortalEntered?.Invoke();
                ThirdPersonCamera cam = FindAnyObjectByType<ThirdPersonCamera>();
                cam?.AddShake(0.4f, 0.5f);
                GameManager.Instance.TriggerVictory();
            }
            else if (_lockedMsgCooldown <= 0f)
            {
                _lockedMsgCooldown = 2.0f;
                int have = GameManager.Instance != null ? GameManager.Instance.CrystalsCollected : 0;
                int need = GameManager.Instance != null ? GameManager.Instance.TotalCrystals : 3;
                GameManager.Instance?.ShowToast($"Summit Portal Locked — Collect {need - have} more Frost Crystal(s) ({have}/{need})");
            }
        }
    }
}
