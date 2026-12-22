// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Async non-blocking Cloud LLM client (Gemini Flash / OpenAI gpt-4o-mini) with external api_key.txt loading (A6), 6s timeout (A5), latency/cost metrics (A7), and clean Offline Fallback signaling (A3).
using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using Debug = UnityEngine.Debug;

namespace SnowglobeAscent
{
    public class LLMClient : MonoBehaviour
    {
        public static LLMClient Instance { get; private set; }

        [Header("Network Settings (A5)")]
        [SerializeField] private int timeoutSeconds = 10;

        // Session A7 Metrics
        public int TotalRequests { get; private set; }
        public int OnlineSuccessCount { get; private set; }
        public int FallbackCount { get; private set; }
        public long TotalLatencyMs { get; private set; }
        public long MinLatencyMs { get; private set; } = long.MaxValue;
        public long MaxLatencyMs { get; private set; }
        public int TotalTokensEstimate { get; private set; }
        public double TotalEstimatedCostUsd { get; private set; }
        public bool HasApiKeyLoaded => !string.IsNullOrWhiteSpace(_apiKey);
        public string ActiveProviderName => _providerName;

        private string _apiKey = string.Empty;
        private string _providerName = "Offline Spirit Mode";
        private bool _isGemini;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            LoadExternalApiKey();
        }

        private void OnEnable()
        {
            if (Instance == null) Instance = this;
            if (string.IsNullOrWhiteSpace(_apiKey)) LoadExternalApiKey();
        }

        public void ReloadApiKey()
        {
            LoadExternalApiKey();
        }

        private void LoadExternalApiKey()
        {
            _apiKey = string.Empty;
            _providerName = "Offline Spirit Mode";
            _isGemini = false;

            // Search strictly inside build folder / project root (never hardcoded, never logged - A6)
            string[] candidatePaths = new[]
            {
                Path.Combine(Application.dataPath, "../api_key.txt"),
                Path.Combine(Application.dataPath, "../../api_key.txt"),
                Path.Combine(Directory.GetCurrentDirectory(), "api_key.txt")
            };

            foreach (string path in candidatePaths)
            {
                try
                {
                    if (File.Exists(path))
                    {
                        string content = File.ReadAllText(path).Trim();
                        if (!string.IsNullOrWhiteSpace(content) && content.Length > 10)
                        {
                            _apiKey = content;
                            if (_apiKey.StartsWith("AIza", StringComparison.Ordinal))
                            {
                                _isGemini = true;
                                _providerName = $"Google Gemini ({AltarPromptConfig.GeminiModel})";
                            }
                            else
                            {
                                _isGemini = false;
                                _providerName = $"OpenAI ({AltarPromptConfig.OpenAIModel})";
                            }
                            Debug.Log($"[LLMClient] External API key detected cleanly ({_providerName}). Key hidden per A6.");
                            return;
                        }
                    }
                }
                catch (Exception)
                {
                    // Silent fail -> Offline Fallback handles cleanly
                }
            }

            Debug.Log("[LLMClient] No external api_key.txt found -> Offline Spirit Mode ready (A3).");
        }

        public async Task<(PactValidationResult validation, LLMCallMetrics metrics)> RequestPactAsync(string playerRequest, SessionContext ctx)
        {
            var sw = Stopwatch.StartNew();
            TotalRequests++;

            // 1. Check hard Forbidden Laws locally first (fast & prevents wasted API call)
            if (PactValidator.IsExplicitlyForbiddenRequest(playerRequest, out _))
            {
                sw.Stop();
                var forbiddenRes = PactValidator.ValidateAndSanitize("{}", playerRequest);
                var localMetrics = new LLMCallMetrics
                {
                    latencyMs = sw.ElapsedMilliseconds,
                    usedOfflineFallback = false,
                    providerUsed = "C# PactValidator (Forbidden Law Guard)",
                    errorReason = string.Empty
                };
                return (forbiddenRes, localMetrics);
            }

            // 2. If no API key or no internet -> instant clean Offline Fallback (A3)
            if (!HasApiKeyLoaded || Application.internetReachability == NetworkReachability.NotReachable)
            {
                sw.Stop();
                FallbackCount++;
                var offlineMetrics = new LLMCallMetrics
                {
                    latencyMs = sw.ElapsedMilliseconds,
                    usedOfflineFallback = true,
                    providerUsed = "Offline Spirit Mode",
                    errorReason = !HasApiKeyLoaded ? "No external api_key.txt found" : "No internet connection"
                };
                LogMetrics(offlineMetrics);
                return (null, offlineMetrics);
            }

            // 3. Build Cloud HTTPS Request (Gemini or OpenAI)
            string systemPrompt = AltarPromptConfig.BuildSystemPrompt();
            string userMessage = AltarPromptConfig.BuildUserMessage(playerRequest, ctx);
            int promptTokens = EstimateTokens(systemPrompt + userMessage);

            string url;
            string requestBody;
            if (_isGemini)
            {
                url = $"https://generativelanguage.googleapis.com/v1beta/models/{AltarPromptConfig.GeminiModel}:generateContent?key={_apiKey}";
                string combined = systemPrompt + "\n\n" + userMessage;
                requestBody = "{\"contents\":[{\"parts\":[{\"text\":" + EscapeJsonString(combined) + "}]}],\"generationConfig\":{\"temperature\":0.7,\"responseMimeType\":\"application/json\"}}";
            }
            else
            {
                url = "https://api.openai.com/v1/chat/completions";
                requestBody = "{\"model\":\"" + AltarPromptConfig.OpenAIModel + "\",\"temperature\":0.7,\"response_format\":{\"type\":\"json_object\"},\"messages\":[" +
                              "{\"role\":\"system\",\"content\":" + EscapeJsonString(systemPrompt) + "}," +
                              "{\"role\":\"user\",\"content\":" + EscapeJsonString(userMessage) + "}]}";
            }

            using (var req = new UnityWebRequest(url, "POST"))
            {
                byte[] bodyRaw = Encoding.UTF8.GetBytes(requestBody);
                req.uploadHandler = new UploadHandlerRaw(bodyRaw);
                req.downloadHandler = new DownloadHandlerBuffer();
                req.SetRequestHeader("Content-Type", "application/json");
                if (!_isGemini)
                {
                    req.SetRequestHeader("Authorization", "Bearer " + _apiKey);
                }
                req.timeout = timeoutSeconds;

                var op = req.SendWebRequest();
                while (!op.isDone)
                {
                    await Task.Yield();
                }

                sw.Stop();
                long elapsed = sw.ElapsedMilliseconds;

                if (req.result != UnityWebRequest.Result.Success)
                {
                    FallbackCount++;
                    var errMetrics = new LLMCallMetrics
                    {
                        latencyMs = elapsed,
                        promptTokensEstimate = promptTokens,
                        usedOfflineFallback = true,
                        providerUsed = _providerName,
                        errorReason = $"Network/API error (HTTP {req.responseCode}): {req.error}"
                    };
                    LogMetrics(errMetrics);
                    return (null, errMetrics);
                }

                string rawEnvelope = req.downloadHandler.text;
                string modelText = _isGemini ? ExtractGeminiText(rawEnvelope) : ExtractOpenAIText(rawEnvelope);
                int respTokens = EstimateTokens(modelText);

                // Pricing estimate (Gemini 2.5 Flash / gpt-4o-mini ~$0.15/1M input, $0.60/1M output)
                double costUsd = (promptTokens * 0.00000015) + (respTokens * 0.00000060);

                PactValidationResult validation = PactValidator.ValidateAndSanitize(modelText, playerRequest, ctx.coinsBet);
                if (!validation.isValid)
                {
                    FallbackCount++;
                    var badJsonMetrics = new LLMCallMetrics
                    {
                        latencyMs = elapsed,
                        promptTokensEstimate = promptTokens,
                        responseTokensEstimate = respTokens,
                        estimatedCostUsd = costUsd,
                        usedOfflineFallback = true,
                        providerUsed = _providerName,
                        errorReason = validation.validationNotes
                    };
                    LogMetrics(badJsonMetrics);
                    return (null, badJsonMetrics);
                }

                OnlineSuccessCount++;
                TotalLatencyMs += elapsed;
                if (elapsed < MinLatencyMs) MinLatencyMs = elapsed;
                if (elapsed > MaxLatencyMs) MaxLatencyMs = elapsed;
                TotalTokensEstimate += (promptTokens + respTokens);
                TotalEstimatedCostUsd += costUsd;

                var okMetrics = new LLMCallMetrics
                {
                    latencyMs = elapsed,
                    promptTokensEstimate = promptTokens,
                    responseTokensEstimate = respTokens,
                    estimatedCostUsd = costUsd,
                    usedOfflineFallback = false,
                    providerUsed = _providerName,
                    errorReason = string.Empty
                };
                LogMetrics(okMetrics);
                return (validation, okMetrics);
            }
        }

        public string GetSessionMetricsSummary()
        {
            long avg = OnlineSuccessCount > 0 ? (TotalLatencyMs / OnlineSuccessCount) : 0;
            return $"Provider: {_providerName} | Requests: {TotalRequests} (Online: {OnlineSuccessCount}, Fallback: {FallbackCount}) | Avg Latency: {avg} ms | Tokens: {TotalTokensEstimate} | Est. Cost: ${TotalEstimatedCostUsd:F6}";
        }

        private void LogMetrics(LLMCallMetrics m)
        {
            Debug.Log($"[A7 Metrics] Provider={m.providerUsed} | Fallback={m.usedOfflineFallback} | Latency={m.latencyMs}ms | Tokens={m.promptTokensEstimate + m.responseTokensEstimate} | EstCost=${m.estimatedCostUsd:F6}" +
                      (string.IsNullOrEmpty(m.errorReason) ? "" : $" | Reason={m.errorReason}"));
        }

        private static int EstimateTokens(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0;
            return Mathf.Max(1, s.Length / 4);
        }

        private static string EscapeJsonString(string s)
        {
            if (s == null) return "\"\"";
            var sb = new StringBuilder(s.Length + 16);
            sb.Append('"');
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 32) sb.Append($"\\u{(int)c:x4}");
                        else sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
            return sb.ToString();
        }

        [Serializable] private class GeminiEnvelope { public GeminiCandidate[] candidates; }
        [Serializable] private class GeminiCandidate { public GeminiContent content; }
        [Serializable] private class GeminiContent { public GeminiPart[] parts; }
        [Serializable] private class GeminiPart { public string text; }

        private static string ExtractGeminiText(string json)
        {
            try
            {
                var env = JsonUtility.FromJson<GeminiEnvelope>(json);
                if (env?.candidates != null && env.candidates.Length > 0 &&
                    env.candidates[0].content?.parts != null && env.candidates[0].content.parts.Length > 0)
                {
                    return env.candidates[0].content.parts[0].text;
                }
            }
            catch (Exception) { }
            return string.Empty;
        }

        [Serializable] private class OpenAIEnvelope { public OpenAIChoice[] choices; }
        [Serializable] private class OpenAIChoice { public OpenAIMessage message; }
        [Serializable] private class OpenAIMessage { public string content; }

        private static string ExtractOpenAIText(string json)
        {
            try
            {
                var env = JsonUtility.FromJson<OpenAIEnvelope>(json);
                if (env?.choices != null && env.choices.Length > 0 && env.choices[0].message != null)
                {
                    return env.choices[0].message.content;
                }
            }
            catch (Exception) { }
            return string.Empty;
        }
    }
}
