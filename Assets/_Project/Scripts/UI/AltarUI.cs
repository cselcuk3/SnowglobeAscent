// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Runtime Altar Bargaining Modal UI with async waiting animation (A5), Unallowed Rules notice, Reset Pact button, and Offline Spirit Mode 3-preset fallback (A3).
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SnowglobeAscent
{
    public class AltarUI : MonoBehaviour
    {
        public static event Action OnAltarButtonClicked;

        [Header("Root & Prompt")]
        [SerializeField] private GameObject modalPanel;
        [SerializeField] private GameObject proximityPromptPanel;
        [SerializeField] private TMP_Text proximityPromptText;

        [Header("Header & Spirit Reply")]
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text spiritGreetingText;
        [SerializeField] private TMP_Text spiritResultText;
        [SerializeField] private TMP_Text waitingStatusText;

        [Header("Free-Text Input")]
        [SerializeField] private TMP_InputField wishInputField;
        [SerializeField] private Button offerButton;
        [SerializeField] private Button resetPactButton;
        [SerializeField] private Button closeButton;

        [Header("Offline Spirit Mode Fallback (A3)")]
        [SerializeField] private GameObject offlineFallbackPanel;
        [SerializeField] private TMP_Text offlineBannerText;
        [SerializeField] private Button presetLunarButton;
        [SerializeField] private Button presetFrozenButton;
        [SerializeField] private Button presetSkyButton;

        private AltarInteraction _currentAltar;
        private bool _isRequestInFlight;
        private float _spinnerTimer;

        public void WireReferences(
            GameObject modal, GameObject promptPanel, TMP_Text promptText,
            TMP_Text title, TMP_Text greeting, TMP_Text result, TMP_Text waiting,
            TMP_InputField input, Button offerBtn, Button resetBtn, Button closeBtn,
            GameObject fallbackPanel, TMP_Text fallbackBanner,
            Button lunarBtn, Button frozenBtn, Button skyBtn)
        {
            modalPanel = modal;
            proximityPromptPanel = promptPanel;
            proximityPromptText = promptText;
            titleText = title;
            spiritGreetingText = greeting;
            spiritResultText = result;
            waitingStatusText = waiting;
            wishInputField = input;
            offerButton = offerBtn;
            resetPactButton = resetBtn;
            closeButton = closeBtn;
            offlineFallbackPanel = fallbackPanel;
            offlineBannerText = fallbackBanner;
            presetLunarButton = lunarBtn;
            presetFrozenButton = frozenBtn;
            presetSkyButton = skyBtn;
        }

        private void Awake()
        {
            if (offerButton != null) offerButton.onClick.AddListener(OnOfferClicked);
            if (resetPactButton != null) resetPactButton.onClick.AddListener(OnResetPactClicked);
            if (closeButton != null) closeButton.onClick.AddListener(CloseModal);

            if (presetLunarButton != null) presetLunarButton.onClick.AddListener(() => ApplyOfflinePreset(PactPayload.CreatePresetLunarEclipse()));
            if (presetFrozenButton != null) presetFrozenButton.onClick.AddListener(() => ApplyOfflinePreset(PactPayload.CreatePresetFrozenGears()));
            if (presetSkyButton != null) presetSkyButton.onClick.AddListener(() => ApplyOfflinePreset(PactPayload.CreatePresetSkyWalker()));
        }

        private void OnEnable()
        {
            AltarInteraction.OnAltarProximityChanged += HandleProximityChanged;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
            }
        }

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
                GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
            }
            if (modalPanel != null) modalPanel.SetActive(false);
            if (proximityPromptPanel != null) proximityPromptPanel.SetActive(false);
            if (waitingStatusText != null) waitingStatusText.gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            AltarInteraction.OnAltarProximityChanged -= HandleProximityChanged;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
            }
        }

        private void Update()
        {
            if (_isRequestInFlight && waitingStatusText != null)
            {
                _spinnerTimer += Time.unscaledDeltaTime * 3.5f;
                int dots = (Mathf.FloorToInt(_spinnerTimer) % 4);
                waitingStatusText.text = "The Spirit reshapes the globe" + new string('.', dots);
            }

            if (modalPanel != null && modalPanel.activeSelf && !_isRequestInFlight)
            {
                if (GameInput.SubmitPressedThisFrame() && wishInputField != null && wishInputField.isFocused)
                {
                    OnOfferClicked();
                }
            }
        }

        private void HandleProximityChanged(AltarInteraction altar, bool inRange)
        {
            if (proximityPromptPanel == null) return;
            proximityPromptPanel.SetActive(inRange);
            if (inRange && proximityPromptText != null)
            {
                proximityPromptText.text = $"[F] Bargain with the Snowglobe Spirit ({altar.AltarName})";
            }
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (state != GameState.AltarOpen && modalPanel != null && modalPanel.activeSelf)
            {
                modalPanel.SetActive(false);
            }
            if (state != GameState.Playing && proximityPromptPanel != null)
            {
                proximityPromptPanel.SetActive(false);
            }
        }

        public void OpenForAltar(AltarInteraction altar)
        {
            _currentAltar = altar;
            GameManager.Instance?.OpenAltar();

            if (modalPanel != null) modalPanel.SetActive(true);
            if (proximityPromptPanel != null) proximityPromptPanel.SetActive(false);
            if (titleText != null) titleText.text = altar != null ? altar.AltarName : "Snowglobe Blessing Altar";

            int deaths = GameManager.Instance != null ? GameManager.Instance.DeathCount : 0;
            int crystals = GameManager.Instance != null ? GameManager.Instance.CrystalsCollected : 0;
            if (spiritGreetingText != null)
            {
                string memoryLine = deaths == 0
                    ? "Your footsteps are untouched by the abyss so far. Name any wish to bend this frozen dome—every Blessing carries a Curse."
                    : $"You have fallen {deaths} time(s) beneath the glass, yet hold {crystals}/3 Crystals. Speak your creative bargain—power always demands a price.";
                spiritGreetingText.text = memoryLine + "\n<color=#FF8A80>Forbidden Laws: No teleporting, no deleting obstacles, no invincibility, no zero-curse freebies.</color>";
            }

            bool hasOnlineKey = LLMClient.Instance != null && LLMClient.Instance.HasApiKeyLoaded &&
                                Application.internetReachability != NetworkReachability.NotReachable;
            SetOfflinePanelVisible(!hasOnlineKey, !hasOnlineKey
                ? "Offline Spirit Mode Active — Choose a Parametric Pact below (or drop api_key.txt next to the game for Live Cloud AI):"
                : string.Empty);

            if (spiritResultText != null)
            {
                if (WorldPactManager.Instance != null && WorldPactManager.Instance.HasActivePact)
                {
                    var active = WorldPactManager.Instance.ActivePact;
                    spiritResultText.text = $"<b>Active Pact:</b> {active.pactName}\n<color=#00E5FF>Blessing:</color> {active.blessingSummary}\n<color=#FF6E6E>Curse:</color> {active.curseSummary}";
                }
                else
                {
                    spiritResultText.text = "Type any creative wish (e.g., \"Shrink me like a squirrel with moon gravity\" or \"Freeze the rotating wheels and spawn an ice bridge\").";
                }
            }

            if (wishInputField != null)
            {
                wishInputField.text = string.Empty;
                wishInputField.ActivateInputField();
            }
        }

        public void CloseModal()
        {
            OnAltarButtonClicked?.Invoke();
            if (modalPanel != null) modalPanel.SetActive(false);
            GameManager.Instance?.CloseAltar();
        }

        private async void OnOfferClicked()
        {
            if (_isRequestInFlight) return;
            OnAltarButtonClicked?.Invoke();

            string wish = wishInputField != null ? wishInputField.text.Trim() : string.Empty;
            if (string.IsNullOrEmpty(wish))
            {
                if (spiritResultText != null)
                    spiritResultText.text = "<color=#FFD54F>Whisper a wish into the box first, or pick an Offline Spirit preset below.</color>";
                return;
            }

            await SubmitWishAsync(wish);
        }

        public async System.Threading.Tasks.Task SubmitWishAsync(string wish)
        {
            var llm = LLMClient.Instance ?? FindAnyObjectByType<LLMClient>();
            var pm = WorldPactManager.Instance ?? FindAnyObjectByType<WorldPactManager>();
            if (llm == null || pm == null) return;

            _isRequestInFlight = true;
            if (offerButton != null) offerButton.interactable = false;
            if (waitingStatusText != null)
            {
                waitingStatusText.gameObject.SetActive(true);
                waitingStatusText.text = "The Spirit reshapes the globe...";
            }

            var gm = GameManager.Instance ?? FindAnyObjectByType<GameManager>();
            var ctx = new SessionContext
            {
                deathCount = gm != null ? gm.DeathCount : 0,
                crystalsCollected = gm != null ? gm.CrystalsCollected : 0,
                totalCrystals = gm != null ? gm.TotalCrystals : 3,
                lastPactName = pm.HasActivePact ? pm.ActivePact.pactName : "None",
                altarName = _currentAltar != null ? _currentAltar.AltarName : "Blessing Altar"
            };

            var (validation, metrics) = await llm.RequestPactAsync(wish, ctx);

            _isRequestInFlight = false;
            if (offerButton != null) offerButton.interactable = true;
            if (waitingStatusText != null) waitingStatusText.gameObject.SetActive(false);

            if (metrics.usedOfflineFallback || validation == null || !validation.isValid)
            {
                SetOfflinePanelVisible(true, $"Offline Spirit Mode ({metrics.errorReason}) — Choose a Parametric Pact:");
                if (spiritResultText != null)
                {
                    spiritResultText.text = "<color=#FFD54F>The distant Spirit could not be reached. Select one of the 3 Offline Spirit Pacts below to reshape the Snowglobe!</color>";
                }
                return;
            }

            var pact = validation.sanitizedPact;
            pm.ApplyPact(pact);

            if (validation.isForbidden)
            {
                if (spiritResultText != null)
                {
                    spiritResultText.text = $"<color=#FF5252><b>FORBIDDEN LAW VIOLATION</b></color>\n\"{pact.spiritReply}\"";
                }
            }
            else
            {
                string budgetTag = validation.curseAutoInjected ? " <color=#FFB74D>[Frost Tax Enforced]</color>" : "";
                if (spiritResultText != null)
                {
                    spiritResultText.text =
                        $"<b>{pact.pactName}</b>{budgetTag} ({metrics.latencyMs} ms)\n" +
                        $"<i>\"{pact.spiritReply}\"</i>\n" +
                        $"<color=#00E5FF>Blessing:</color> {pact.blessingSummary}\n" +
                        $"<color=#FF6E6E>Curse:</color> {pact.curseSummary}";
                }
            }
        }

        public void ApplyOfflinePreset(PactPayload preset)
        {
            OnAltarButtonClicked?.Invoke();
            if (WorldPactManager.Instance == null || preset == null) return;

            WorldPactManager.Instance.ApplyPact(preset);
            if (spiritResultText != null)
            {
                spiritResultText.text =
                    $"<b>{preset.pactName}</b> (Offline Spirit Mode)\n" +
                    $"<i>\"{preset.spiritReply}\"</i>\n" +
                    $"<color=#00E5FF>Blessing:</color> {preset.blessingSummary}\n" +
                    $"<color=#FF6E6E>Curse:</color> {preset.curseSummary}";
            }
        }

        private void OnResetPactClicked()
        {
            OnAltarButtonClicked?.Invoke();
            WorldPactManager.Instance?.ResetPact();
            if (spiritResultText != null)
            {
                spiritResultText.text = "<color=#80DEEA>Your active pact has been lifted. Gravity, wheels, and weather returned to balance.</color>";
            }
        }

        private void SetOfflinePanelVisible(bool visible, string banner)
        {
            if (offlineFallbackPanel != null) offlineFallbackPanel.SetActive(visible);
            if (offlineBannerText != null && !string.IsNullOrEmpty(banner))
            {
                offlineBannerText.text = banner;
            }
        }
    }
}
