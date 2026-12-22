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

        [Header("Coin Wager Controls")]
        [SerializeField] private TMP_Text wagerDisplayText;
        [SerializeField] private Button wagerMinusButton;
        [SerializeField] private Button wagerPlusButton;

        [Header("Offline Spirit Mode Fallback (A3)")]
        [SerializeField] private GameObject offlineFallbackPanel;
        [SerializeField] private TMP_Text offlineBannerText;
        [SerializeField] private Button presetLunarButton;
        [SerializeField] private Button presetFrozenButton;
        [SerializeField] private Button presetSkyButton;

        private AltarInteraction _currentAltar;
        private bool _isRequestInFlight;
        private float _spinnerTimer;
        private int _currentWager = 2;

        public void WireWagerControls(TMP_Text display, Button minusBtn, Button plusBtn)
        {
            wagerDisplayText = display;
            wagerMinusButton = minusBtn;
            wagerPlusButton = plusBtn;
        }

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
            if (wagerMinusButton != null) wagerMinusButton.onClick.AddListener(() => AdjustWager(-1));
            if (wagerPlusButton != null) wagerPlusButton.onClick.AddListener(() => AdjustWager(1));

            if (presetLunarButton != null) presetLunarButton.onClick.AddListener(() => TryApplyOfflinePreset(PactPayload.CreatePresetLunarEclipse(), 2));
            if (presetFrozenButton != null) presetFrozenButton.onClick.AddListener(() => TryApplyOfflinePreset(PactPayload.CreatePresetFrozenGears(), 3));
            if (presetSkyButton != null) presetSkyButton.onClick.AddListener(() => TryApplyOfflinePreset(PactPayload.CreatePresetSkyWalker(), 10));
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

            int wallet = GameManager.Instance != null ? GameManager.Instance.FrostCoins : 0;
            _currentWager = Mathf.Clamp(wallet >= 2 ? 2 : wallet, 0, wallet);
            RefreshWagerUI();
        }

        private void AdjustWager(int delta)
        {
            OnAltarButtonClicked?.Invoke();
            int wallet = GameManager.Instance != null ? GameManager.Instance.FrostCoins : 0;
            _currentWager = Mathf.Clamp(_currentWager + delta, 0, Mathf.Max(0, wallet));
            RefreshWagerUI();
        }

        private void RefreshWagerUI()
        {
            int wallet = GameManager.Instance != null ? GameManager.Instance.FrostCoins : 0;
            if (_currentWager > wallet) _currentWager = wallet;

            string tierLabel = _currentWager <= 0 ? "<color=#FF8A80>Pauper (Tiny / Harsh Curse)</color>" :
                               _currentWager <= 2 ? "<color=#FFD54F>Bronze (Shrink/Normal/Double)</color>" :
                               _currentWager <= 9 ? "<color=#80DEEA>Silver (Strong / Triple Jump)</color>" :
                               _currentWager <= 14 ? "<color=#FFCA28>Gold (4x Quad Jump!)</color>" :
                                                     "<color=#69F0AE>Diamond (5x Penta Jump!)</color>";
            if (wagerDisplayText != null)
            {
                wagerDisplayText.text = $"Wager: <b>{_currentWager}</b> / {wallet} Coins  —  {tierLabel}";
            }
            if (wagerMinusButton != null) wagerMinusButton.interactable = _currentWager > 0;
            if (wagerPlusButton != null) wagerPlusButton.interactable = _currentWager < wallet;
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
            int wallet = gm != null ? gm.FrostCoins : 0;
            int wagerToSpend = Mathf.Clamp(_currentWager, 0, wallet);

            var ctx = new SessionContext
            {
                deathCount = gm != null ? gm.DeathCount : 0,
                crystalsCollected = gm != null ? gm.CrystalsCollected : 0,
                totalCrystals = gm != null ? gm.TotalCrystals : 3,
                coinsBet = wagerToSpend,
                coinsRemainingAfterBet = Mathf.Max(0, wallet - wagerToSpend),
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
                    spiritResultText.text = "<color=#FFD54F>The distant Spirit could not be reached. Select one of the Offline Spirit Pacts below (Coins were NOT spent).</color>";
                }
                return;
            }

            var pact = validation.sanitizedPact;

            if (!validation.isForbidden && wagerToSpend > 0 && gm != null)
            {
                gm.TrySpendCoins(wagerToSpend);
            }
            RefreshWagerUI();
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
                        $"<b>{pact.pactName}</b> ({wagerToSpend} Coins){budgetTag} · {metrics.latencyMs} ms\n" +
                        $"<i>\"{pact.spiritReply}\"</i>\n" +
                        $"<color=#00E5FF>Blessing:</color> {pact.blessingSummary}\n" +
                        $"<color=#FF6E6E>Curse:</color> {pact.curseSummary}";
                }
            }
        }

        private void TryApplyOfflinePreset(PactPayload preset, int coinCost)
        {
            OnAltarButtonClicked?.Invoke();
            var gm = GameManager.Instance ?? FindAnyObjectByType<GameManager>();
            if (gm != null && coinCost > 0 && !gm.TrySpendCoins(coinCost))
            {
                if (spiritResultText != null)
                {
                    spiritResultText.text = $"<color=#FF8A80>Not enough Frost Coins! <b>{preset.pactName}</b> requires <b>{coinCost} Coins</b> (You have {gm.FrostCoins}). Explore hidden paths or restart run to spend wisely!</color>";
                }
                RefreshWagerUI();
                return;
            }
            RefreshWagerUI();
            ApplyOfflinePreset(preset);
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
            var pm = WorldPactManager.Instance ?? FindAnyObjectByType<WorldPactManager>();
            if (pm == null || !pm.HasActivePact)
            {
                if (spiritResultText != null)
                {
                    spiritResultText.text = "<color=#B0BEC5>You are already in your normal form (no active pact to lift).</color>";
                }
                return;
            }

            var gm = GameManager.Instance ?? FindAnyObjectByType<GameManager>();
            if (gm != null && !gm.TrySpendCoins(1))
            {
                if (spiritResultText != null)
                {
                    spiritResultText.text = "<color=#FF8A80>Returning to normal requires <b>1 Frost Coin</b> (You have 0 Coins).</color>";
                }
                RefreshWagerUI();
                return;
            }

            pm.ResetPact();
            RefreshWagerUI();
            if (spiritResultText != null)
            {
                spiritResultText.text = "<color=#80DEEA>Spent <b>1 Coin</b> — Your active pact has been lifted and you returned to normal.</color>";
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
