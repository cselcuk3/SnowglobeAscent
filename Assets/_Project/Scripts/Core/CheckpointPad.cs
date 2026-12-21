// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Interactive warm-gold Checkpoint Pad with visual activation pulse.
using UnityEngine;

namespace SnowglobeAscent
{
    public class CheckpointPad : MonoBehaviour
    {
        [SerializeField] private string checkpointName = "Checkpoint";
        [SerializeField] private Vector3 spawnOffset = new Vector3(0f, 1.2f, 0f);
        [SerializeField] private Renderer beaconRenderer;
        [SerializeField] private Color inactiveColor = new Color(0.85f, 0.58f, 0.12f, 1f);
        [SerializeField] private Color activeColor = new Color(1f, 0.78f, 0.15f, 1f);

        private bool _activated;
        private MaterialPropertyBlock _mpb;

        public void Configure(string nameLabel, Renderer ringRenderer)
        {
            checkpointName = nameLabel;
            beaconRenderer = ringRenderer;
            if (Application.isPlaying) ApplyVisual(false);
        }

        private void Start()
        {
            ApplyVisual(_activated);
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player == null) return;

            if (CheckpointSystem.Instance != null)
            {
                Vector3 targetPos = transform.position + spawnOffset;
                CheckpointSystem.Instance.SetCheckpoint(targetPos, transform.rotation, checkpointName);
            }

            if (!_activated)
            {
                _activated = true;
                ApplyVisual(true);
            }
        }

        private void ApplyVisual(bool active)
        {
            if (beaconRenderer == null) return;
            if (_mpb == null) _mpb = new MaterialPropertyBlock();
            Color c = active ? activeColor : inactiveColor;
            beaconRenderer.GetPropertyBlock(_mpb);
            _mpb.SetColor("_BaseColor", c);
            _mpb.SetColor("_EmissionColor", c * (active ? 2.6f : 0.75f));
            beaconRenderer.SetPropertyBlock(_mpb);
        }
    }
}
