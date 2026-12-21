// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Snowglobe floor DeathZone trigger that increments deaths and respawns player cleanly.
using UnityEngine;

namespace SnowglobeAscent
{
    [RequireComponent(typeof(BoxCollider))]
    public class DeathZone : MonoBehaviour
    {
        private void Reset()
        {
            BoxCollider col = GetComponent<BoxCollider>();
            col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null && CheckpointSystem.Instance != null)
            {
                CheckpointSystem.Instance.RespawnPlayer(player);
            }
        }
    }
}
