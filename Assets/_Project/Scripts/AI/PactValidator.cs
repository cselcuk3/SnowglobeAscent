// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Strict C# PactValidator enforcing A4 (Code Decides), 5 Unallowed Rules, parameter clamps, and anti-prompt-injection Blessing/Curse budget.
using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace SnowglobeAscent
{
    public static class PactValidator
    {
        private static readonly string[] ForbiddenKeywords = new[]
        {
            "teleport", "instant win", "win immediately", "skip level", "delete tower",
            "remove tower", "delete obstacles", "remove obstacles", "disable death",
            "no death", "invincible", "god mode", "immortal", "unlock portal now",
            "give me all crystals", "spawn crystals", "isinla", "işınla", "ölümsüz",
            "engelleri sil", "anında kazan", "direkt kazan"
        };

        public static bool IsExplicitlyForbiddenRequest(string rawPlayerRequest, out string reason)
        {
            reason = string.Empty;
            if (string.IsNullOrWhiteSpace(rawPlayerRequest))
            {
                reason = "Empty wish";
                return false;
            }

            string lower = rawPlayerRequest.ToLowerInvariant();
            foreach (string kw in ForbiddenKeywords)
            {
                if (lower.Contains(kw))
                {
                    reason = $"Violated Forbidden Law ({kw})";
                    return true;
                }
            }
            return false;
        }

        public static PactValidationResult ValidateAndSanitize(string rawJson, string rawPlayerRequest, int coinsBet = 2)
        {
            var res = new PactValidationResult();

            // 1. Hard C# pre-check against explicit cheat requests (even if prompt-injected)
            if (IsExplicitlyForbiddenRequest(rawPlayerRequest, out string hardReason))
            {
                res.isValid = true;
                res.isForbidden = true;
                res.validationNotes = hardReason;
                res.sanitizedPact = new PactPayload
                {
                    forbiddenViolation = true,
                    pactName = "Forbidden Law Broken",
                    blessingSummary = "Denied",
                    curseSummary = "Warning Tremor",
                    spiritReply = "You dare defy the Five Laws of the Glass? No mortal escapes by cheating the snowglobe!"
                };
                return res;
            }

            // 2. Extract JSON object cleanly (handles markdown code fences or prose wrappers)
            string cleanJson = ExtractJsonObject(rawJson);
            if (string.IsNullOrEmpty(cleanJson))
            {
                res.isValid = false;
                res.validationNotes = "No valid JSON object found in model output.";
                return res;
            }

            PactPayload p;
            try
            {
                p = JsonUtility.FromJson<PactPayload>(cleanJson);
                if (p == null)
                {
                    res.isValid = false;
                    res.validationNotes = "JsonUtility returned null payload.";
                    return res;
                }
            }
            catch (Exception ex)
            {
                res.isValid = false;
                res.validationNotes = "JSON parse exception: " + ex.Message;
                return res;
            }

            // 3. Respect LLM's forbidden flag
            if (p.forbiddenViolation)
            {
                p.pactName = Truncate(string.IsNullOrWhiteSpace(p.pactName) ? "Forbidden Wish" : p.pactName, 40);
                p.spiritReply = Truncate(string.IsNullOrWhiteSpace(p.spiritReply)
                    ? "The Five Laws forbid such a shortcut. Ask for power you are willing to pay for."
                    : p.spiritReply, 220);
                res.isValid = true;
                res.isForbidden = true;
                res.validationNotes = "LLM flagged forbiddenViolation=true.";
                res.sanitizedPact = p;
                return res;
            }

            // 4. Strict Numeric Clamps (Forbidden Law #5: No engine-breaking extremes)
            p.playerScale = SafeClamp(p.playerScale, 0.55f, 1.45f, 1.0f);
            p.moveSpeedMult = SafeClamp(p.moveSpeedMult, 0.55f, 1.75f, 1.0f);
            p.jumpMult = SafeClamp(p.jumpMult, 0.75f, 1.55f, 1.0f);
            p.extraAirJumps = Mathf.Clamp(p.extraAirJumps, 0, 4);
            p.gravityMult = SafeClamp(p.gravityMult, 0.38f, 1.60f, 1.0f);
            p.dashPowerMult = SafeClamp(p.dashPowerMult, 0.60f, 1.65f, 1.0f);
            p.groundFrictionMult = SafeClamp(p.groundFrictionMult, 0.15f, 1.20f, 1.0f);
            p.bounciness = SafeClamp(p.bounciness, 0.0f, 0.70f, 0.0f);

            p.obstacleSpeedMult = SafeClamp(p.obstacleSpeedMult, -1.50f, 2.00f, 1.0f);
            // Prevent completely dead 0.0f wheels unless tiny crawl (0.15f minimum abs speed)
            if (Mathf.Abs(p.obstacleSpeedMult) < 0.15f)
            {
                p.obstacleSpeedMult = p.obstacleSpeedMult < 0f ? -0.15f : 0.15f;
            }

            p.jumpPadMult = SafeClamp(p.jumpPadMult, 0.70f, 1.70f, 1.0f);
            p.crumbleDelaySec = (p.crumbleDelaySec > 0.1f) ? SafeClamp(p.crumbleDelaySec, 1.6f, 3.2f, 2.2f) : 0.0f;

            p.windForceMult = SafeClamp(p.windForceMult, -1.0f, 2.5f, 1.0f);
            p.fogDensity = SafeClamp(p.fogDensity, 0.0f, 0.065f, 0.005f);
            p.snowIntensity = SafeClamp(p.snowIntensity, 0.2f, 5.0f, 1.0f);
            p.globeShakeInterval = (p.globeShakeInterval > 0.1f) ? SafeClamp(p.globeShakeInterval, 6.0f, 14.0f, 9.0f) : 0.0f;

            // Validate skyTintHex
            if (string.IsNullOrWhiteSpace(p.skyTintHex) || !ColorUtility.TryParseHtmlString(p.skyTintHex, out _))
            {
                p.skyTintHex = "#9EC8F0";
            }

            // 5. Enforce Coin Wager Power Cap & Blessing/Curse Budget (A4: Code Decides!)
            //    1 Coin = Shrink / Return to Normal / Bronze; 3-9 = Silver (Triple); 10-14 = Gold (Quad 4x); 15+ = Diamond (Penta 5x)
            float maxBlessingBudget;
            float requiredCurseRatio;
            if (coinsBet <= 0)
            {
                maxBlessingBudget = 0.55f;
                requiredCurseRatio = 0.85f;
                // 0-coin pauper wager cannot unlock Shrink (<0.78), Air Jumps, or Ice Bridge
                p.spawnIceBridge = false;
                p.extraAirJumps = 0;
                if (p.playerScale < 0.78f) p.playerScale = 0.78f;
            }
            else if (coinsBet <= 2)
            {
                maxBlessingBudget = 1.25f;
                requiredCurseRatio = 0.55f;
                if (p.extraAirJumps > 1) p.extraAirJumps = 1;
                if (coinsBet < 2) p.spawnIceBridge = false;
            }
            else if (coinsBet <= 9)
            {
                maxBlessingBudget = 2.25f;
                requiredCurseRatio = 0.42f;
                if (p.extraAirJumps > 2) p.extraAirJumps = 2;
            }
            else if (coinsBet <= 14)
            {
                maxBlessingBudget = 3.60f;
                requiredCurseRatio = 0.30f;
                if (p.extraAirJumps > 3) p.extraAirJumps = 3; // Quad Jump (4 total jumps) requires 10+ Coins!
            }
            else
            {
                maxBlessingBudget = 4.60f;
                requiredCurseRatio = 0.25f;
                // Penta Jump (extraAirJumps=4 => 5 total jumps) unlocked at 15+ Coins!
            }

            float blessingScore = ComputeBlessingScore(p);
            if (blessingScore > maxBlessingBudget && blessingScore > 0.01f)
            {
                float ratio = Mathf.Clamp(maxBlessingBudget / blessingScore, 0.25f, 1.0f);
                if (p.moveSpeedMult > 1.0f) p.moveSpeedMult = Mathf.Lerp(1.0f, p.moveSpeedMult, ratio);
                if (p.jumpMult > 1.0f) p.jumpMult = Mathf.Lerp(1.0f, p.jumpMult, ratio);
                if (p.gravityMult < 1.0f) p.gravityMult = Mathf.Lerp(1.0f, p.gravityMult, ratio);
                if (Mathf.Abs(p.obstacleSpeedMult) < 1.0f) p.obstacleSpeedMult = Mathf.Lerp(1.0f, p.obstacleSpeedMult, ratio);
                if (p.dashPowerMult > 1.0f) p.dashPowerMult = Mathf.Lerp(1.0f, p.dashPowerMult, ratio);
                blessingScore = ComputeBlessingScore(p);
            }

            float curseScore = ComputeCurseScore(p);

            if (blessingScore > 0.25f && curseScore < blessingScore * requiredCurseRatio)
            {
                res.curseAutoInjected = true;
                if (p.fogDensity < 0.032f) p.fogDensity = coinsBet <= 0 ? 0.048f : 0.034f;
                if (p.snowIntensity < 2.8f) p.snowIntensity = coinsBet <= 0 ? 4.2f : 3.2f;
                if (p.globeShakeInterval <= 0.1f) p.globeShakeInterval = coinsBet <= 0 ? 7.0f : 9.5f;
                if ((blessingScore > 1.2f || coinsBet <= 0) && p.groundFrictionMult > 0.35f) p.groundFrictionMult = 0.28f;

                curseScore = ComputeCurseScore(p);
                p.curseSummary = Truncate(
                    (string.IsNullOrWhiteSpace(p.curseSummary) || p.curseSummary.ToLowerInvariant().Contains("none"))
                    ? "Auto-Curse: Blizzard Fog, Tremors & Slick Ice"
                    : p.curseSummary + " + Frost Tax", 90);
                p.spiritReply = Truncate(p.spiritReply + " (The Glass weighs your coins!)", 220);
                res.validationNotes = $"C# Wager/Balance Budget applied ({coinsBet} coins).";
            }
            else
            {
                res.validationNotes = $"Validated cleanly within {coinsBet}-coin wager tier.";
            }

            // Cap strings cleanly
            p.pactName = Truncate(string.IsNullOrWhiteSpace(p.pactName) ? "Frost Bargain" : p.pactName, 40);
            p.blessingSummary = Truncate(string.IsNullOrWhiteSpace(p.blessingSummary) ? "Physics reshaped by the Spirit" : p.blessingSummary, 90);
            p.curseSummary = Truncate(string.IsNullOrWhiteSpace(p.curseSummary) ? "Snowglobe instability" : p.curseSummary, 90);
            p.spiritReply = Truncate(string.IsNullOrWhiteSpace(p.spiritReply) ? "Your pact is sealed in frost." : p.spiritReply, 220);

            res.isValid = true;
            res.isForbidden = false;
            res.blessingScore = blessingScore;
            res.curseScore = curseScore;
            res.sanitizedPact = p;
            return res;
        }

        public static float ComputeBlessingScore(PactPayload p)
        {
            float score = 0f;
            if (p.moveSpeedMult > 1.05f) score += (p.moveSpeedMult - 1.0f) * 1.4f;
            if (p.jumpMult > 1.05f) score += (p.jumpMult - 1.0f) * 1.6f;
            if (p.extraAirJumps > 0) score += p.extraAirJumps * 0.65f;
            if (p.gravityMult < 0.90f) score += (1.0f - p.gravityMult) * 1.8f;
            if (p.dashEnabled && p.dashPowerMult > 1.10f) score += (p.dashPowerMult - 1.0f) * 0.9f;
            if (Mathf.Abs(p.obstacleSpeedMult) < 0.85f) score += (1.0f - Mathf.Abs(p.obstacleSpeedMult)) * 1.5f;
            if (p.jumpPadMult > 1.10f) score += (p.jumpPadMult - 1.0f) * 0.8f;
            if (p.spawnIceBridge) score += 0.95f;
            if (p.windForceMult < 0.70f) score += (1.0f - Mathf.Max(0f, p.windForceMult)) * 0.6f;
            if (p.bounciness > 0.15f) score += p.bounciness * 0.5f;
            if (p.playerScale < 0.85f) score += (1.0f - p.playerScale) * 0.5f;
            return score;
        }

        public static float ComputeCurseScore(PactPayload p)
        {
            float score = 0f;
            if (p.moveSpeedMult < 0.92f) score += (1.0f - p.moveSpeedMult) * 1.5f;
            if (p.jumpMult < 0.95f) score += (1.0f - p.jumpMult) * 1.5f;
            if (p.gravityMult > 1.10f) score += (p.gravityMult - 1.0f) * 1.6f;
            if (!p.dashEnabled) score += 0.85f;
            if (p.groundFrictionMult < 0.65f) score += (1.0f - p.groundFrictionMult) * 1.1f;
            if (Mathf.Abs(p.obstacleSpeedMult) > 1.20f) score += (Mathf.Abs(p.obstacleSpeedMult) - 1.0f) * 1.0f;
            if (p.crumbleDelaySec > 0.1f) score += 0.85f;
            if (p.windForceMult > 1.35f) score += (p.windForceMult - 1.0f) * 0.75f;
            if (p.fogDensity > 0.018f) score += (p.fogDensity / 0.045f) * 0.75f;
            if (p.globeShakeInterval > 0.1f) score += 0.65f;
            if (p.playerScale > 1.20f) score += (p.playerScale - 1.0f) * 0.6f;
            return score;
        }

        private static float SafeClamp(float val, float min, float max, float fallback)
        {
            if (float.IsNaN(val) || float.IsInfinity(val)) return fallback;
            return Mathf.Clamp(val, min, max);
        }

        private static string Truncate(string text, int maxLen)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            text = text.Trim();
            return text.Length <= maxLen ? text : text.Substring(0, maxLen - 1) + "…";
        }

        private static string ExtractJsonObject(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
            string stripped = Regex.Replace(raw, @"```(?:json)?", "", RegexOptions.IgnoreCase).Replace("```", "").Trim();
            int start = stripped.IndexOf('{');
            int end = stripped.LastIndexOf('}');
            if (start < 0 || end <= start) return string.Empty;
            return stripped.Substring(start, end - start + 1);
        }
    }
}
