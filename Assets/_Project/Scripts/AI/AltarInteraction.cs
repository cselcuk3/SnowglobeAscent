// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Interactive Blessing Altar proximity detection, orb animation, and F-key bargaining trigger.
using System;
using UnityEngine;

namespace SnowglobeAscent
{
    public class AltarInteraction : MonoBehaviour
    {
        public static event Action<AltarInteraction, bool> OnAltarProximityChanged;
        public static event Action<AltarInteraction> OnAltarOpened;

        [SerializeField] private string altarName = "Courtyard Blessing Altar";
        [SerializeField] private float interactionRadius = 4.0f;
        [SerializeField] private Transform spiritOrb;

        public string AltarName => altarName;

        private PlayerController _player;
        private bool _playerInRange;
        private Vector3 _orbBaseLocalPos;

        public void Configure(string displayName, Transform orbTransform, float radius = 4.0f)
        {
            altarName = displayName;
            spiritOrb = orbTransform;
            interactionRadius = radius;
        }

        private void Start()
        {
            _player = FindAnyObjectByType<PlayerController>();
            if (spiritOrb == null)
            {
                Transform found = transform.Find("SpiritOrb");
                if (found != null) spiritOrb = found;
            }
            if (spiritOrb != null)
            {
                _orbBaseLocalPos = spiritOrb.localPosition;
            }
        }

        private void Update()
        {
            // Gentle Spirit Orb hover
            if (spiritOrb != null)
            {
                float bob = Mathf.Sin(Time.time * 2.2f + transform.position.z) * 0.16f;
                spiritOrb.localPosition = _orbBaseLocalPos + Vector3.up * bob;
                spiritOrb.Rotate(Vector3.up, 42f * Time.deltaTime, Space.World);
            }

            if (_player == null)
            {
                _player = FindAnyObjectByType<PlayerController>();
                if (_player == null) return;
            }

            bool isPlaying = GameManager.Instance == null || GameManager.Instance.CurrentState == GameState.Playing;
            float dist = Vector3.Distance(_player.transform.position, transform.position);
            bool nowInRange = isPlaying && dist <= interactionRadius;

            if (nowInRange != _playerInRange)
            {
                _playerInRange = nowInRange;
                OnAltarProximityChanged?.Invoke(this, _playerInRange);
            }

            if (_playerInRange && GameInput.InteractPressedThisFrame())
            {
                OpenAltarModal();
            }
        }

        public void OpenAltarModal()
        {
            _playerInRange = false;
            OnAltarProximityChanged?.Invoke(this, false);
            OnAltarOpened?.Invoke(this);

            AltarUI ui = FindAnyObjectByType<AltarUI>(FindObjectsInactive.Include);
            if (ui != null)
            {
                ui.OpenForAltar(this);
            }
        }
    }
}
