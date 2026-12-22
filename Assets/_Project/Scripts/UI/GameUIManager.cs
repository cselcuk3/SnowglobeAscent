// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Complete UI controller managing Main Menu (exterior Snowglobe camera), Gameplay HUD, Active Pact Banner, Dash bar, Toasts, Controls, Credits (G9), Pause (G8), and Escape Victory Screen (G2).
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SnowglobeAscent
{
    public class GameUIManager : MonoBehaviour
    {
        public static event Action OnUIButtonClicked;

        [Header("Root Panels")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject victoryPanel;
        [SerializeField] private GameObject controlsOverlay;
        [SerializeField] private GameObject creditsOverlay;
        [SerializeField] private Image escapeFlashImage;

        [Header("HUD Elements")]
        [SerializeField] private TMP_Text crystalsText;
        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private TMP_Text deathsText;
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private GameObject controlsHintBox;
        [SerializeField] private GameObject activePactBanner;
        [SerializeField] private TMP_Text activePactTitleText;
        [SerializeField] private TMP_Text activePactDetailsText;
        [SerializeField] private Image dashFillImage;
        [SerializeField] private TMP_Text dashLabelText;
        [SerializeField] private Image healthFillImage;
        [SerializeField] private TMP_Text healthLabelText;
        [SerializeField] private Image damageFlashImage;
        [SerializeField] private GameObject toastBanner;
        [SerializeField] private TMP_Text toastText;

        [Header("Victory Summary")]
        [SerializeField] private TMP_Text victoryStatsText;

        [Header("Buttons")]
        [SerializeField] private Button mainPlayBtn;
        [SerializeField] private Button mainControlsBtn;
        [SerializeField] private Button mainCreditsBtn;
        [SerializeField] private Button mainQuitBtn;
        [SerializeField] private Button pauseResumeBtn;
        [SerializeField] private Button pauseRestartBtn;
        [SerializeField] private Button pauseControlsBtn;
        [SerializeField] private Button pauseMainMenuBtn;
        [SerializeField] private Button pauseQuitBtn;
        [SerializeField] private Button victoryPlayAgainBtn;
        [SerializeField] private Button victoryCreditsBtn;
        [SerializeField] private Button victoryMainMenuBtn;
        [SerializeField] private Button victoryQuitBtn;
        [SerializeField] private Button controlsBackBtn;
        [SerializeField] private Button creditsBackBtn;

        private PlayerController _player;
        private float _toastTimer;
        private float _flashAlpha;
        private float _damageFlashAlpha;
        private bool _showControlsHint = true;

        public void WireHealthUI(Image hpFill, TMP_Text hpLabel, Image dmgFlash)
        {
            healthFillImage = hpFill;
            healthLabelText = hpLabel;
            damageFlashImage = dmgFlash;
        }

        public void WireCoinsText(TMP_Text coinsTxt)
        {
            coinsText = coinsTxt;
        }

        public void WireReferences(
            GameObject mainMenu, GameObject hud, GameObject pause, GameObject victory,
            GameObject controls, GameObject credits, Image flashImg,
            TMP_Text crystals, TMP_Text deaths, TMP_Text timer, GameObject hintBox,
            GameObject pactBanner, TMP_Text pactTitle, TMP_Text pactDetails,
            Image dashFill, TMP_Text dashLabel, GameObject toastObj, TMP_Text toastTxt,
            TMP_Text vicStats,
            Button bMainPlay, Button bMainCtrl, Button bMainCred, Button bMainQuit,
            Button bPauseRes, Button bPauseRst, Button bPauseCtrl, Button bPauseMenu, Button bPauseQuit,
            Button bVicAgain, Button bVicCred, Button bVicMenu, Button bVicQuit,
            Button bCtrlBack, Button bCredBack)
        {
            mainMenuPanel = mainMenu;
            hudPanel = hud;
            pausePanel = pause;
            victoryPanel = victory;
            controlsOverlay = controls;
            creditsOverlay = credits;
            escapeFlashImage = flashImg;

            crystalsText = crystals;
            deathsText = deaths;
            timerText = timer;
            controlsHintBox = hintBox;
            activePactBanner = pactBanner;
            activePactTitleText = pactTitle;
            activePactDetailsText = pactDetails;
            dashFillImage = dashFill;
            dashLabelText = dashLabel;
            toastBanner = toastObj;
            toastText = toastTxt;
            victoryStatsText = vicStats;

            mainPlayBtn = bMainPlay;
            mainControlsBtn = bMainCtrl;
            mainCreditsBtn = bMainCred;
            mainQuitBtn = bMainQuit;
            pauseResumeBtn = bPauseRes;
            pauseRestartBtn = bPauseRst;
            pauseControlsBtn = bPauseCtrl;
            pauseMainMenuBtn = bPauseMenu;
            pauseQuitBtn = bPauseQuit;
            victoryPlayAgainBtn = bVicAgain;
            victoryCreditsBtn = bVicCred;
            victoryMainMenuBtn = bVicMenu;
            victoryQuitBtn = bVicQuit;
            controlsBackBtn = bCtrlBack;
            creditsBackBtn = bCredBack;
        }

        private void Awake()
        {
            Bind(mainPlayBtn, () => GameManager.Instance?.StartGame());
            Bind(mainControlsBtn, () => SetOverlay(controlsOverlay, true));
            Bind(mainCreditsBtn, () => SetOverlay(creditsOverlay, true));
            Bind(mainQuitBtn, () => GameManager.Instance?.QuitGame());

            Bind(pauseResumeBtn, () => GameManager.Instance?.ResumeGame());
            Bind(pauseRestartBtn, () => GameManager.Instance?.RestartRun());
            Bind(pauseControlsBtn, () => SetOverlay(controlsOverlay, true));
            Bind(pauseMainMenuBtn, () => GameManager.Instance?.ReturnToMainMenu());
            Bind(pauseQuitBtn, () => GameManager.Instance?.QuitGame());

            Bind(victoryPlayAgainBtn, () => GameManager.Instance?.RestartRun());
            Bind(victoryCreditsBtn, () => SetOverlay(creditsOverlay, true));
            Bind(victoryMainMenuBtn, () => GameManager.Instance?.ReturnToMainMenu());
            Bind(victoryQuitBtn, () => GameManager.Instance?.QuitGame());

            Bind(controlsBackBtn, () => SetOverlay(controlsOverlay, false));
            Bind(creditsBackBtn, () => SetOverlay(creditsOverlay, false));
        }

        private void Bind(Button btn, Action action)
        {
            if (btn == null) return;
            btn.onClick.AddListener(() =>
            {
                OnUIButtonClicked?.Invoke();
                action?.Invoke();
            });
        }

        private void Start()
        {
            _player = FindAnyObjectByType<PlayerController>();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
                GameManager.Instance.OnCrystalCountChanged += HandleCrystalChanged;
                GameManager.Instance.OnCoinsChanged += HandleCoinsChanged;
                GameManager.Instance.OnDeathCountChanged += HandleDeathChanged;
                GameManager.Instance.OnToastMessage += ShowToast;

                HandleGameStateChanged(GameManager.Instance.CurrentState);
                HandleCrystalChanged(GameManager.Instance.CrystalsCollected, GameManager.Instance.TotalCrystals);
                HandleCoinsChanged(GameManager.Instance.FrostCoins, GameManager.Instance.CoinsCollectedTotal);
                HandleDeathChanged(GameManager.Instance.DeathCount);
            }

            if (WorldPactManager.Instance != null)
            {
                WorldPactManager.Instance.OnPactApplied += HandlePactApplied;
                WorldPactManager.Instance.OnPactReset += HandlePactReset;
            }

            PlayerHealth.OnAnyHealthChanged += HandleHealthChanged;
            PlayerHealth.OnAnyPlayerDamaged += HandlePlayerDamaged;
            PlayerHealth ph = FindAnyObjectByType<PlayerHealth>();
            if (ph != null) HandleHealthChanged(ph.CurrentHealth, ph.MaxHealth);

            if (damageFlashImage != null)
            {
                var dc = damageFlashImage.color;
                dc.a = 0f;
                damageFlashImage.color = dc;
                damageFlashImage.raycastTarget = false;
            }

            if (controlsOverlay != null) controlsOverlay.SetActive(false);
            if (creditsOverlay != null) creditsOverlay.SetActive(false);
            if (activePactBanner != null) activePactBanner.SetActive(false);
            if (toastBanner != null) toastBanner.SetActive(false);
            if (escapeFlashImage != null)
            {
                var c = escapeFlashImage.color;
                c.a = 0f;
                escapeFlashImage.color = c;
                escapeFlashImage.raycastTarget = false;
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
                GameManager.Instance.OnCrystalCountChanged -= HandleCrystalChanged;
                GameManager.Instance.OnCoinsChanged -= HandleCoinsChanged;
                GameManager.Instance.OnDeathCountChanged -= HandleDeathChanged;
                GameManager.Instance.OnToastMessage -= ShowToast;
            }
            if (WorldPactManager.Instance != null)
            {
                WorldPactManager.Instance.OnPactApplied -= HandlePactApplied;
                WorldPactManager.Instance.OnPactReset -= HandlePactReset;
            }
            PlayerHealth.OnAnyHealthChanged -= HandleHealthChanged;
            PlayerHealth.OnAnyPlayerDamaged -= HandlePlayerDamaged;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Playing)
            {
                if (timerText != null)
                {
                    float t = GameManager.Instance.ElapsedTime;
                    int mins = Mathf.FloorToInt(t / 60f);
                    int secs = Mathf.FloorToInt(t % 60f);
                    timerText.text = $"Time: {mins:00}:{secs:00}";
                }

                if (GameInput.ToggleHelpPressedThisFrame() && controlsHintBox != null)
                {
                    _showControlsHint = !_showControlsHint;
                    controlsHintBox.SetActive(_showControlsHint);
                }

                UpdateDashBar();
            }

            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.unscaledDeltaTime;
                if (_toastTimer <= 0f && toastBanner != null)
                {
                    toastBanner.SetActive(false);
                }
            }

            if (_flashAlpha > 0f && escapeFlashImage != null)
            {
                _flashAlpha = Mathf.Max(0f, _flashAlpha - Time.unscaledDeltaTime * 1.15f);
                Color c = escapeFlashImage.color;
                c.a = _flashAlpha;
                escapeFlashImage.color = c;
            }

            if (_damageFlashAlpha > 0f && damageFlashImage != null)
            {
                _damageFlashAlpha = Mathf.Max(0f, _damageFlashAlpha - Time.unscaledDeltaTime * 1.6f);
                Color dc = damageFlashImage.color;
                dc.a = _damageFlashAlpha;
                damageFlashImage.color = dc;
            }
        }

        private void HandleHealthChanged(float current, float max)
        {
            float norm = max > 0.01f ? Mathf.Clamp01(current / max) : 1f;
            if (healthFillImage != null)
            {
                healthFillImage.fillAmount = norm;
                healthFillImage.color = norm > 0.55f
                    ? new Color(0.18f, 0.85f, 0.52f, 1f)
                    : new Color(0.92f, 0.24f, 0.26f, 1f);
            }
            if (healthLabelText != null)
            {
                healthLabelText.text = $"HEALTH: {Mathf.RoundToInt(current)} / {Mathf.RoundToInt(max)}";
            }
        }

        private void HandlePlayerDamaged(float _)
        {
            _damageFlashAlpha = 0.42f;
        }

        private void UpdateDashBar()
        {
            if (_player == null) _player = FindAnyObjectByType<PlayerController>();
            if (_player == null || dashFillImage == null || dashLabelText == null) return;

            if (!_player.dashEnabled)
            {
                dashFillImage.fillAmount = 1f;
                dashFillImage.color = new Color(0.85f, 0.22f, 0.24f, 1f);
                dashLabelText.text = "DASH SEALED (CURSE)";
                return;
            }

            float norm = _player.DashCooldownNormalized;
            dashFillImage.fillAmount = norm;
            bool ready = norm >= 0.99f;
            dashFillImage.color = ready ? new Color(0.0f, 0.88f, 1.0f, 1f) : new Color(0.32f, 0.54f, 0.72f, 1f);
            dashLabelText.text = ready ? "DASH READY [Shift / E]" : $"DASHING... {_player.DashCooldownRemaining:F1}s";
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(state == GameState.MainMenu);
            if (hudPanel != null) hudPanel.SetActive(state == GameState.Playing || state == GameState.AltarOpen);
            if (pausePanel != null) pausePanel.SetActive(state == GameState.Paused);
            if (victoryPanel != null) victoryPanel.SetActive(state == GameState.Victory);

            if (state == GameState.Playing || state == GameState.AltarOpen)
            {
                if (controlsOverlay != null) controlsOverlay.SetActive(false);
                if (creditsOverlay != null) creditsOverlay.SetActive(false);
            }

            if (state == GameState.Victory)
            {
                _flashAlpha = 0.92f;
                if (victoryStatsText != null && GameManager.Instance != null)
                {
                    float t = GameManager.Instance.ElapsedTime;
                    int mins = Mathf.FloorToInt(t / 60f);
                    int secs = Mathf.FloorToInt(t % 60f);
                    string aiMode = LLMClient.Instance != null ? LLMClient.Instance.ActiveProviderName : "Offline Spirit Mode";
                    victoryStatsText.text =
                        $"Escape Time:  <b>{mins:00}:{secs:00}</b>\n" +
                        $"Falls (Deaths):  <b>{GameManager.Instance.DeathCount}</b>\n" +
                        $"Altar Pacts Sealed:  <b>{GameManager.Instance.PactsMade}</b>\n" +
                        $"Spirit Mode:  <b>{aiMode}</b>";
                }
            }
        }

        private void HandleCrystalChanged(int have, int total)
        {
            if (crystalsText != null)
            {
                string col = have >= total ? "#00E5FF" : "#FFFFFF";
                crystalsText.text = $"<color={col}>Frost Crystals: {have} / {total}</color>";
            }
        }

        private void HandleCoinsChanged(int wallet, int foundTotal)
        {
            if (coinsText != null)
            {
                int total = GameManager.Instance != null ? GameManager.Instance.TotalCoinsInLevel : 18;
                coinsText.text = $"Frost Coins: <b>{wallet}</b>  <size=14>({foundTotal}/{total} Found)</size>";
            }
        }

        private void HandleDeathChanged(int deaths)
        {
            if (deathsText != null)
            {
                deathsText.text = $"Deaths: {deaths}";
            }
        }

        private void HandlePactApplied(PactPayload pact)
        {
            if (activePactBanner == null || pact == null) return;
            activePactBanner.SetActive(true);
            if (activePactTitleText != null) activePactTitleText.text = $"ACTIVE PACT: {pact.pactName}";
            if (activePactDetailsText != null)
            {
                activePactDetailsText.text =
                    $"<color=#00E5FF>Blessing:</color> {pact.blessingSummary}   |   " +
                    $"<color=#FF6E6E>Curse:</color> {pact.curseSummary}";
            }
        }

        private void HandlePactReset()
        {
            if (activePactBanner != null) activePactBanner.SetActive(false);
        }

        private void ShowToast(string msg)
        {
            if (toastBanner == null || toastText == null) return;
            toastText.text = msg;
            toastBanner.SetActive(true);
            _toastTimer = 3.8f;
        }

        private void SetOverlay(GameObject overlay, bool visible)
        {
            if (overlay != null) overlay.SetActive(visible);
        }
    }
}
