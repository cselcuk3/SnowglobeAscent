// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Drives Pact burst VFX (cyan blessing burst / crimson forbidden pulse) and crystal pickup burst feedback.
using UnityEngine;

namespace SnowglobeAscent
{
    public class PactVFXController : MonoBehaviour
    {
        [SerializeField] private ParticleSystem pactBurstParticles;
        [SerializeField] private ParticleSystem crystalBurstParticles;

        public void Configure(ParticleSystem pactBurst, ParticleSystem crystalBurst)
        {
            pactBurstParticles = pactBurst;
            crystalBurstParticles = crystalBurst;
        }

        private void OnEnable()
        {
            FrostCrystal.OnAnyCrystalCollected += HandleCrystalCollected;
            if (WorldPactManager.Instance != null)
            {
                WorldPactManager.Instance.OnPactApplied += HandlePactApplied;
                WorldPactManager.Instance.OnPactRejected += HandlePactRejected;
            }
        }

        private void Start()
        {
            if (WorldPactManager.Instance != null)
            {
                WorldPactManager.Instance.OnPactApplied -= HandlePactApplied;
                WorldPactManager.Instance.OnPactRejected -= HandlePactRejected;
                WorldPactManager.Instance.OnPactApplied += HandlePactApplied;
                WorldPactManager.Instance.OnPactRejected += HandlePactRejected;
            }
        }

        private void OnDisable()
        {
            FrostCrystal.OnAnyCrystalCollected -= HandleCrystalCollected;
            if (WorldPactManager.Instance != null)
            {
                WorldPactManager.Instance.OnPactApplied -= HandlePactApplied;
                WorldPactManager.Instance.OnPactRejected -= HandlePactRejected;
            }
        }

        private void HandlePactApplied(PactPayload pact)
        {
            EmitAtPlayer(pactBurstParticles, new Color(0.0f, 0.92f, 1.0f, 1f), 42);
        }

        private void HandlePactRejected(string reason)
        {
            EmitAtPlayer(pactBurstParticles, new Color(0.95f, 0.20f, 0.25f, 1f), 36);
        }

        private void HandleCrystalCollected(Vector3 pos)
        {
            if (crystalBurstParticles == null) return;
            crystalBurstParticles.transform.position = pos;
            crystalBurstParticles.Emit(35);
        }

        private void EmitAtPlayer(ParticleSystem ps, Color color, int count)
        {
            if (ps == null) return;
            PlayerController pc = FindAnyObjectByType<PlayerController>();
            if (pc != null)
            {
                ps.transform.position = pc.transform.position + Vector3.up * 1.1f;
            }
            var main = ps.main;
            main.startColor = color;
            ps.Emit(count);
        }
    }
}
