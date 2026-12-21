// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Checkpoint tracking and safe rapid player respawn system.
using System;
using System.Collections;
using UnityEngine;

namespace SnowglobeAscent
{
    public class CheckpointSystem : MonoBehaviour
    {
        public static CheckpointSystem Instance { get; private set; }

        [Header("Default Spawn")]
        [SerializeField] private Vector3 initialSpawnPosition = new Vector3(0f, 1.5f, -34f);
        [SerializeField] private Vector3 initialSpawnEuler = Vector3.zero;
        [SerializeField] private float respawnDelay = 0.25f;

        public Vector3 CurrentPosition { get; private set; }
        public Quaternion CurrentRotation { get; private set; }
        public string CurrentCheckpointName { get; private set; } = "Start Courtyard";

        public event Action<string> OnCheckpointActivated;
        public event Action OnPlayerRespawned;

        private bool _isRespawning;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            CurrentPosition = initialSpawnPosition;
            CurrentRotation = Quaternion.Euler(initialSpawnEuler);
        }

        public void ConfigureInitialSpawn(Vector3 pos, Vector3 euler)
        {
            initialSpawnPosition = pos;
            initialSpawnEuler = euler;
            CurrentPosition = pos;
            CurrentRotation = Quaternion.Euler(euler);
        }

        public void SetCheckpoint(Vector3 position, Quaternion rotation, string checkpointName)
        {
            if (Vector3.Distance(CurrentPosition, position) < 0.5f && CurrentCheckpointName == checkpointName)
                return;

            CurrentPosition = position;
            CurrentRotation = rotation;
            CurrentCheckpointName = checkpointName;

            OnCheckpointActivated?.Invoke(checkpointName);
            GameManager.Instance?.ShowToast($"Checkpoint Reached: {checkpointName}");
        }

        public void RespawnPlayer(PlayerController player)
        {
            if (player == null || _isRespawning) return;
            StartCoroutine(RespawnRoutine(player));
        }

        private IEnumerator RespawnRoutine(PlayerController player)
        {
            _isRespawning = true;
            GameManager.Instance?.RegisterDeath();

            yield return new WaitForSeconds(respawnDelay);

            player.TeleportTo(CurrentPosition, CurrentRotation);
            OnPlayerRespawned?.Invoke();
            GameManager.Instance?.ShowToast($"Respawned at {CurrentCheckpointName}");
            _isRespawning = false;
        }
    }
}
