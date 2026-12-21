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

        public static PactValidationResult ValidateAndSanitize(string rawJson, string rawPlayerRequest)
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
            p.extraAirJumps = Mathf.Clamp(p.extraAirJumps, 0, 3);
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

            // 5. Compute Blessing vs Curse Budget (Forbidden Law #4: Anti-Prompt-Injection Trade-Off)
            float blessingScore = ComputeBlessingScore(p);
            float curseScore = ComputeCurseScore(p);

            if (blessingScore > 0.30f && curseScore < blessingScore * 0.50f)
            {
                res.curseAutoInjected = true;
                // Automatically inject balanced thematic curses in C# so freebies are impossible!
                if (p.fogDensity < 0.032f) p.fogDensity = 0.034f;
                if (p.snowIntensity < 2.8f) p.snowIntensity = 3.2f;
                if (p.globeShakeInterval <= 0.1f) p.globeShakeInterval = 9.0f;
                if (blessingScore > 1.2f && p.groundFrictionMult > 0.35f) p.groundFrictionMult = 0.28f;

                curseScore = ComputeCurseScore(p);
                p.curseSummary = Truncate(
                    (string.IsNullOrWhiteSpace(p.curseSummary) || p.curseSummary.ToLowerInvariant().Contains("none"))
                    ? "Auto-Curse: Blizzard Fog, Tremors & Slick Ice"
                    : p.curseSummary + " + Frost Tax", 90);
                p.spiritReply = Truncate(p.spiritReply + " (The Glass demands its price!)", 220);
                res.validationNotes = "C# Balance Budget enforced counter-curse against low-curse output.";
            }
            else
            {
                res.validationNotes = "Validated cleanly within bounds and trade-off budget.";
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
