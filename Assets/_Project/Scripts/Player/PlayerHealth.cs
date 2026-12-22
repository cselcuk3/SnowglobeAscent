// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Player health system (100 HP, 50% damage per crimson hazard hit, respawn on 0 HP, full heal on respawn/checkpoint).
using System;
using UnityEngine;

namespace SnowglobeAscent
{
    public class PlayerHealth : MonoBehaviour
    {
        public static event Action<float, float> OnAnyHealthChanged;
        public static event Action<float> OnAnyPlayerDamaged;

        [Header("Health Settings")]
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float invulnerabilityDuration = 0.75f;

        public float MaxHealth => maxHealth;
        public float CurrentHealth { get; private set; }
        public float HealthNormalized => maxHealth > 0.01f ? Mathf.Clamp01(CurrentHealth / maxHealth) : 1f;

        private float _invulnTimer;
        private PlayerController _player;

        private void Awake()
        {
            _player = GetComponent<PlayerController>();
            CurrentHealth = maxHealth;
        }

        private void Start()
        {
            CurrentHealth = maxHealth;
            OnAnyHealthChanged?.Invoke(CurrentHealth, maxHealth);

            if (CheckpointSystem.Instance != null)
            {
                CheckpointSystem.Instance.OnPlayerRespawned += HandleHealFull;
                CheckpointSystem.Instance.OnCheckpointActivated += HandleCheckpointHeal;
            }
        }

        private void OnDestroy()
        {
            if (CheckpointSystem.Instance != null)
            {
                CheckpointSystem.Instance.OnPlayerRespawned -= HandleHealFull;
                CheckpointSystem.Instance.OnCheckpointActivated -= HandleCheckpointHeal;
            }
        }

        private void Update()
        {
            if (_invulnTimer > 0f)
            {
                _invulnTimer = Mathf.Max(0f, _invulnTimer - Time.deltaTime);
            }
        }

        public void TakeDamage(float amount)
        {
            if (amount <= 0f || _invulnTimer > 0f) return;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing) return;

            _invulnTimer = invulnerabilityDuration;
            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);

            OnAnyPlayerDamaged?.Invoke(amount);
            OnAnyHealthChanged?.Invoke(CurrentHealth, maxHealth);

            if (CurrentHealth <= 0.01f)
            {
                GameManager.Instance?.ShowToast("Shattered by Hazard! Respawning at Checkpoint...");
                if (CheckpointSystem.Instance != null && _player != null)
                {
                    CheckpointSystem.Instance.RespawnPlayer(_player);
                }
            }
            else
            {
                GameManager.Instance?.ShowToast($"Hazard Hit! -{Mathf.RoundToInt(amount)} HP ({Mathf.RoundToInt(CurrentHealth)}/{Mathf.RoundToInt(maxHealth)})");
            }
        }

        public void RestoreFullHealth()
        {
            CurrentHealth = maxHealth;
            _invulnTimer = 0.25f;
            OnAnyHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        private void HandleHealFull()
        {
            RestoreFullHealth();
        }

        private void HandleCheckpointHeal(string _)
        {
            if (CurrentHealth < maxHealth)
            {
                RestoreFullHealth();
            }
        }
    }
}
