// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Collectible glowing cyan FrostCrystal with bob/spin animation and GameManager integration.
using System;
using UnityEngine;

namespace SnowglobeAscent
{
    public class FrostCrystal : MonoBehaviour
    {
        public static event Action<Vector3> OnAnyCrystalCollected;

        [SerializeField] private string crystalId = "FrostCrystal_01";
        [SerializeField] private bool isSecretCrystal = false;
        [SerializeField] private float rotateSpeed = 75f;
        [SerializeField] private float bobAmplitude = 0.35f;
        [SerializeField] private float bobFrequency = 2.0f;

        private Vector3 _basePos;
        private bool _collected;

        public bool IsSecretCrystal => isSecretCrystal;

        public void Configure(string id, bool isSecret = false)
        {
            crystalId = id;
            isSecretCrystal = isSecret;
        }

        private void Start()
        {
            _basePos = transform.position;
        }

        private void Update()
        {
            if (_collected) return;
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
            float yOffset = Mathf.Sin(Time.time * bobFrequency + _basePos.x) * bobAmplitude;
            transform.position = _basePos + Vector3.up * yOffset;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_collected) return;
            if (other.GetComponent<PlayerController>() == null) return;

            _collected = true;
            OnAnyCrystalCollected?.Invoke(transform.position);
            GameManager.Instance?.RegisterCrystal(isSecretCrystal);
            gameObject.SetActive(false);
        }
    }
}
