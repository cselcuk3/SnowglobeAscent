// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: CrumblingPlatform active when AI Crumble Curse sets WorldModifiers.CrumbleDelaySec > 0.
using System.Collections;
using UnityEngine;

namespace SnowglobeAscent
{
    public class CrumblingPlatform : MonoBehaviour
    {
        [SerializeField] private float respawnSeconds = 4.0f;

        private Vector3 _originPos;
        private Collider[] _colliders;
        private Renderer[] _renderers;
        private bool _isCrumbling;
        private MaterialPropertyBlock _mpb;

        private void Awake()
        {
            _originPos = transform.position;
            _colliders = GetComponentsInChildren<Collider>();
            _renderers = GetComponentsInChildren<Renderer>();
            _mpb = new MaterialPropertyBlock();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_isCrumbling) return;
            if (WorldModifiers.CrumbleDelaySec <= 0.1f) return;
            if (other.GetComponent<PlayerController>() == null) return;

            StartCoroutine(CrumbleRoutine(WorldModifiers.CrumbleDelaySec));
        }

        private IEnumerator CrumbleRoutine(float delay)
        {
            _isCrumbling = true;
            float elapsed = 0f;

            // Crimson crack warning tint + shake
            SetWarningTint(true);
            while (elapsed < delay)
            {
                elapsed += Time.deltaTime;
                float shake = 0.08f * (elapsed / Mathf.Max(0.1f, delay));
                transform.position = _originPos + new Vector3(
                    Random.Range(-shake, shake),
                    Random.Range(-shake * 0.5f, shake * 0.5f),
                    Random.Range(-shake, shake)
                );
                yield return null;
            }

            transform.position = _originPos;
            SetPlatformEnabled(false);

            yield return new WaitForSeconds(respawnSeconds);

            SetWarningTint(false);
            SetPlatformEnabled(true);
            _isCrumbling = false;
        }

        private void SetPlatformEnabled(bool enabledState)
        {
            foreach (Renderer r in _renderers) if (r != null) r.enabled = enabledState;
            foreach (Collider c in _colliders) if (c != null) c.enabled = enabledState;
        }

        private void SetWarningTint(bool warn)
        {
            foreach (Renderer r in _renderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(_mpb);
                if (warn)
                {
                    _mpb.SetColor("_BaseColor", new Color(0.92f, 0.30f, 0.35f, 1f));
                    _mpb.SetColor("_EmissionColor", new Color(0.85f, 0.18f, 0.25f) * 1.4f);
                }
                else
                {
                    _mpb.Clear();
                }
                r.SetPropertyBlock(_mpb);
            }
        }
    }
}
