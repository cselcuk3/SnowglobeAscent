// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Core GameManager state machine, crystal/death/timer tracking, cursor control, and game loop events.
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SnowglobeAscent
{
    public enum GameState
    {
        MainMenu,
        Playing,
        AltarOpen,
        Paused,
        Victory
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Flow Settings")]
        [SerializeField] private bool startInMainMenu = false;
        [SerializeField] private int totalCrystals = 3;
        [SerializeField] private int totalSecretCrystals = 2;
        [SerializeField] private int totalCoinsInLevel = 18;

        public GameState CurrentState { get; private set; } = GameState.Playing;
        public int NormalCrystalsCollected { get; private set; }
        public int SecretCrystalsCollected { get; private set; }
        public int CrystalsCollected => NormalCrystalsCollected + SecretCrystalsCollected;
        public int TotalCrystals => totalCrystals;
        public int TotalSecretCrystals => totalSecretCrystals;
        public int MaxAllCrystals => totalCrystals + totalSecretCrystals;
        public int StarsEarned => Mathf.Clamp(CrystalsCollected, 0, 5);
        public int FrostCoins { get; private set; }
        public int CoinsCollectedTotal { get; private set; }
        public int TotalCoinsInLevel => totalCoinsInLevel;
        public int DeathCount { get; private set; }
        public int PactsMade { get; private set; }
        public float ElapsedTime { get; private set; }
        public bool IsPortalUnlocked => CrystalsCollected >= totalCrystals;
        private bool _portalUnlockAnnounced;

        public event Action<GameState> OnGameStateChanged;
        public event Action<int, int> OnCrystalCountChanged;
        public event Action<int, int> OnCoinsChanged;
        public event Action<int> OnDeathCountChanged;
        public event Action<int> OnPactCountChanged;
        public event Action OnPortalUnlocked;
        public event Action<string> OnToastMessage;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnEnable()
        {
            if (Instance == null) Instance = this;
        }

        private void Start()
        {
            SetState(startInMainMenu ? GameState.MainMenu : GameState.Playing);
            OnCrystalCountChanged?.Invoke(CrystalsCollected, totalCrystals);
            OnCoinsChanged?.Invoke(FrostCoins, CoinsCollectedTotal);
            OnDeathCountChanged?.Invoke(DeathCount);
        }

        private void Update()
        {
            if (CurrentState == GameState.Playing)
            {
                ElapsedTime += Time.deltaTime;
            }

            if (GameInput.PausePressedThisFrame())
            {
                if (CurrentState == GameState.Playing)
                {
                    SetState(GameState.Paused);
                }
                else if (CurrentState == GameState.Paused)
                {
                    SetState(GameState.Playing);
                }
                else if (CurrentState == GameState.AltarOpen)
                {
                    CloseAltar();
                }
            }
        }

        public void SetStartInMainMenu(bool value)
        {
            startInMainMenu = value;
        }

        public void SetState(GameState newState)
        {
            CurrentState = newState;
            Time.timeScale = (newState == GameState.Paused) ? 0f : 1f;

            bool lockCursor = (newState == GameState.Playing);
            Cursor.lockState = lockCursor ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !lockCursor;

            OnGameStateChanged?.Invoke(newState);
        }

        public void StartGame()
        {
            SetState(GameState.Playing);
        }

        public void OpenAltar()
        {
            if (CurrentState == GameState.Playing)
            {
                SetState(GameState.AltarOpen);
            }
        }

        public void CloseAltar()
        {
            if (CurrentState == GameState.AltarOpen)
            {
                SetState(GameState.Playing);
            }
        }

        public void ResumeGame()
        {
            if (CurrentState == GameState.Paused)
            {
                SetState(GameState.Playing);
            }
        }

        public void RegisterCrystal(bool isSecret = false)
        {
            if (isSecret)
            {
                SecretCrystalsCollected = Mathf.Clamp(SecretCrystalsCollected + 1, 0, totalSecretCrystals);
            }
            else
            {
                NormalCrystalsCollected = Mathf.Clamp(NormalCrystalsCollected + 1, 0, totalCrystals);
            }

            OnCrystalCountChanged?.Invoke(CrystalsCollected, totalCrystals);

            if (IsPortalUnlocked && !_portalUnlockAnnounced)
            {
                _portalUnlockAnnounced = true;
                OnPortalUnlocked?.Invoke();
                if (isSecret)
                {
                    ShowToast($"SECRET FROST CRYSTAL FOUND! Summit Portal OPEN ({CrystalsCollected}/{MaxAllCrystals} Stars!)");
                }
                else
                {
                    ShowToast($"3 Frost Crystals Gathered! Summit Portal is OPEN! (Find Secret Crystals for 5/5 Stars)");
                }
            }
            else if (isSecret)
            {
                ShowToast($"SECRET FROST CRYSTAL FOUND! (+1 Bonus Star — {CrystalsCollected}/{MaxAllCrystals} Stars!)");
            }
            else
            {
                ShowToast($"Frost Crystal Collected ({NormalCrystalsCollected}/{totalCrystals} Main | {CrystalsCollected}/{MaxAllCrystals} Stars)");
            }
        }

        public int CalculateVictoryScore()
        {
            int normalPts = NormalCrystalsCollected * 1000;
            int secretPts = SecretCrystalsCollected * 1500;
            int coinPts = FrostCoins * 150;
            int survivalPts = Mathf.Max(0, 1000 - DeathCount * 150);
            int speedPts = Mathf.Max(0, 600 - Mathf.FloorToInt(ElapsedTime * 2f));
            return normalPts + secretPts + coinPts + survivalPts + speedPts;
        }

        public void RegisterDeath()
        {
            DeathCount++;
            OnDeathCountChanged?.Invoke(DeathCount);
        }

        public void AddCoins(int amount)
        {
            if (amount <= 0) return;
            FrostCoins += amount;
            CoinsCollectedTotal += amount;
            OnCoinsChanged?.Invoke(FrostCoins, CoinsCollectedTotal);
            ShowToast($"+{amount} Frost Coin (Wallet: {FrostCoins} | Found: {CoinsCollectedTotal}/{totalCoinsInLevel})");
        }

        public bool TrySpendCoins(int amount)
        {
            if (amount <= 0) return true;
            if (FrostCoins < amount) return false;
            FrostCoins -= amount;
            OnCoinsChanged?.Invoke(FrostCoins, CoinsCollectedTotal);
            return true;
        }

        public void RegisterPact()
        {
            PactsMade++;
            OnPactCountChanged?.Invoke(PactsMade);
        }

        public void ShowToast(string message)
        {
            if (!string.IsNullOrEmpty(message))
            {
                OnToastMessage?.Invoke(message);
            }
        }

        public void TriggerVictory()
        {
            if (CurrentState == GameState.Victory) return;
            SetState(GameState.Victory);
        }

        public void RestartRun()
        {
            Time.timeScale = 1f;
            Scene active = SceneManager.GetActiveScene();
            SceneManager.LoadScene(active.buildIndex);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            // Reload scene cleanly; MainMenu UI starts active when startInMainMenu is enabled
            Scene active = SceneManager.GetActiveScene();
            SceneManager.LoadScene(active.buildIndex);
        }

        public void QuitGame()
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
