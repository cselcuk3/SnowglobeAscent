// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Parametric AI Pact data models, session context, metrics struct, and 3 Offline Fallback presets (A1-A7).
using System;

namespace SnowglobeAscent
{
    [Serializable]
    public class PactPayload
    {
        public bool forbiddenViolation = false;
        public string pactName = "Winter Equilibrium";
        public string blessingSummary = "Vanilla snowglobe balance";
        public string curseSummary = "None";
        public string spiritReply = "The frost awaits your wish.";

        // Player Physics Knobs
        public float playerScale = 1.0f;
        public float moveSpeedMult = 1.0f;
        public float jumpMult = 1.0f;
        public int extraAirJumps = 0;
        public float gravityMult = 1.0f;
        public bool dashEnabled = true;
        public float dashPowerMult = 1.0f;
        public float groundFrictionMult = 1.0f;
        public float bounciness = 0.0f;

        // World & Obstacles Knobs
        public float obstacleSpeedMult = 1.0f;
        public float jumpPadMult = 1.0f;
        public bool spawnIceBridge = false;
        public float crumbleDelaySec = 0.0f;

        // Dome Weather & VFX Knobs
        public float windForceMult = 1.0f;
        public float fogDensity = 0.005f;
        public float snowIntensity = 1.0f;
        public float globeShakeInterval = 0.0f;
        public string skyTintHex = "#9EC8F0";

        public static PactPayload CreateVanilla()
        {
            return new PactPayload();
        }

        public static PactPayload CreatePresetLunarEclipse()
        {
            return new PactPayload
            {
                forbiddenViolation = false,
                pactName = "Lunar Eclipse",
                blessingSummary = "Low moon gravity, higher leaps & +1 air jump",
                curseSummary = "Dense twilight blizzard fog & heavy snowfall",
                spiritReply = "Float like pale moonlight beneath the glass... though the blizzard shall veil your footing.",
                playerScale = 1.0f,
                moveSpeedMult = 1.08f,
                jumpMult = 1.24f,
                extraAirJumps = 1,
                gravityMult = 0.48f,
                dashEnabled = true,
                dashPowerMult = 1.0f,
                groundFrictionMult = 0.90f,
                bounciness = 0.12f,
                obstacleSpeedMult = 1.0f,
                jumpPadMult = 1.10f,
                spawnIceBridge = false,
                crumbleDelaySec = 0.0f,
                windForceMult = 1.15f,
                fogDensity = 0.036f,
                snowIntensity = 3.4f,
                globeShakeInterval = 0.0f,
                skyTintHex = "#34225E"
            };
        }

        public static PactPayload CreatePresetFrozenGears()
        {
            return new PactPayload
            {
                forbiddenViolation = false,
                pactName = "Frozen Gears",
                blessingSummary = "Rotating wheels frozen to 0.30x speed & +20% sprint",
                curseSummary = "Slippery glacial ice & periodic snowglobe tremors",
                spiritReply = "I chill the turning wheels to a crawl... yet the frost makes every ledge slick and trembling.",
                playerScale = 0.92f,
                moveSpeedMult = 1.20f,
                jumpMult = 1.05f,
                extraAirJumps = 0,
                gravityMult = 1.0f,
                dashEnabled = true,
                dashPowerMult = 1.15f,
                groundFrictionMult = 0.24f,
                bounciness = 0.0f,
                obstacleSpeedMult = 0.30f,
                jumpPadMult = 1.0f,
                spawnIceBridge = false,
                crumbleDelaySec = 0.0f,
                windForceMult = 0.65f,
                fogDensity = 0.014f,
                snowIntensity = 2.2f,
                globeShakeInterval = 8.5f,
                skyTintHex = "#4FA3D1"
            };
        }

        public static PactPayload CreatePresetSkyWalker()
        {
            return new PactPayload
            {
                forbiddenViolation = false,
                pactName = "Sky Walker",
                blessingSummary = "Triple jump & glowing Tower Ice Bridge materialized",
                curseSummary = "Fierce gale winds & crumbling ice platforms",
                spiritReply = "Walk the frozen air and ascend my bridge of frost... but never linger while the gale roars.",
                playerScale = 1.0f,
                moveSpeedMult = 1.05f,
                jumpMult = 1.08f,
                extraAirJumps = 2,
                gravityMult = 0.88f,
                dashEnabled = true,
                dashPowerMult = 1.0f,
                groundFrictionMult = 0.85f,
                bounciness = 0.0f,
                obstacleSpeedMult = 1.15f,
                jumpPadMult = 1.15f,
                spawnIceBridge = true,
                crumbleDelaySec = 2.1f,
                windForceMult = 2.0f,
                fogDensity = 0.018f,
                snowIntensity = 2.8f,
                globeShakeInterval = 0.0f,
                skyTintHex = "#245C7A"
            };
        }
    }

    [Serializable]
    public struct SessionContext
    {
        public int deathCount;
        public int crystalsCollected;
        public int totalCrystals;
        public int coinsBet;
        public int coinsRemainingAfterBet;
        public string lastPactName;
        public string altarName;
    }

    public class PactValidationResult
    {
        public bool isValid;
        public bool isForbidden;
        public bool curseAutoInjected;
        public float blessingScore;
        public float curseScore;
        public string validationNotes;
        public PactPayload sanitizedPact;
    }

    [Serializable]
    public struct LLMCallMetrics
    {
        public long latencyMs;
        public int promptTokensEstimate;
        public int responseTokensEstimate;
        public double estimatedCostUsd;
        public bool usedOfflineFallback;
        public string providerUsed;
        public string errorReason;
    }
}
