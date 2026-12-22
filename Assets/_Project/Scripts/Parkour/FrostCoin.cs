// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Finite collectible FrostCoin used for strategic Altar betting (no respawning per run).
using System;
using UnityEngine;

namespace SnowglobeAscent
{
    public class FrostCoin : MonoBehaviour
    {
        public static event Action<Vector3> OnAnyCoinCollected;

        [SerializeField] private int coinValue = 1;
        [SerializeField] private float rotateSpeed = 125f;
        [SerializeField] private float bobAmplitude = 0.22f;
        [SerializeField] private float bobFrequency = 2.6f;

        private Vector3 _basePos;
        private bool _collected;

        public void Configure(int value = 1)
        {
            coinValue = Mathf.Max(1, value);
        }

        private void Start()
        {
            _basePos = transform.position;
        }

        private void Update()
        {
            if (_collected) return;
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
            float yOff = Mathf.Sin(Time.time * bobFrequency + _basePos.x * 0.7f + _basePos.z * 0.5f) * bobAmplitude;
            transform.position = _basePos + Vector3.up * yOff;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_collected) return;
            if (other.GetComponent<PlayerController>() == null) return;

            _collected = true;
            OnAnyCoinCollected?.Invoke(transform.position);
            GameManager.Instance?.AddCoins(coinValue);
            gameObject.SetActive(false);
        }
    }
}
