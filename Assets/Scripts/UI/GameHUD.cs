using System.Collections.Generic;
using MiniBonk.Audio;
using MiniBonk.Core;
using MiniBonk.Enemies;
using MiniBonk.Pickups;
using MiniBonk.Player;
using MiniBonk.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace MiniBonk.UI
{
    public class GameHUD : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private PlayerStats playerStats;

        [Header("Top-Left HUD")]
        [SerializeField] private Image hpFill;
        [SerializeField] private Text hpText;
        [SerializeField] private Image xpFill;
        [SerializeField] private Text levelText;
        [SerializeField] private Text timerText;
        [SerializeField] private Text statsText;
        [SerializeField] private Image dashFill;

        [Header("Bottom-Left Upgrades Summary")]
        [SerializeField] private Text upgradesSummaryText;

        [Header("Boss Bar")]
        [SerializeField] private GameObject bossBarRoot;
        [SerializeField] private Image bossHpFill;
        [SerializeField] private Text bossNameText;
        [SerializeField] private GameObject bossBannerRoot;
        [SerializeField] private Text bossBannerText;

        [Header("Panels")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject levelUpPanel;
        [SerializeField] private GameObject victoryPanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Text mainMenuBestText;
        [SerializeField] private Text victorySummaryText;
        [SerializeField] private Text gameOverSummaryText;

        [Header("Menu Buttons")]
        [SerializeField] private Button startButton;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button muteButton;
        [SerializeField] private Text muteButtonText;
        [SerializeField] private Button pauseMenuButton;
        [SerializeField] private Button victoryRestartButton;
        [SerializeField] private Button gameOverRestartButton;

        [Header("Upgrade Cards")]
        [SerializeField] private Button[] upgradeButtons = new Button[3];
        [SerializeField] private Text[] upgradeTitles = new Text[3];
        [SerializeField] private Text[] upgradeDescriptions = new Text[3];

        [Header("Minimap")]
        [SerializeField] private RectTransform minimapRoot;
        [SerializeField] private float minimapWorldRange = 22f;

        private readonly List<Image> _dotPool = new List<Image>();
        private InputAction _key1Action;
        private InputAction _key2Action;
        private InputAction _key3Action;
        private float _bossBannerTimer;

        private void Awake()
        {
            _key1Action = new InputAction("Pick1", InputActionType.Button, "<Keyboard>/1");
            _key2Action = new InputAction("Pick2", InputActionType.Button, "<Keyboard>/2");
            _key3Action = new InputAction("Pick3", InputActionType.Button, "<Keyboard>/3");
        }

        private void OnEnable()
        {
            _key1Action?.Enable();
            _key2Action?.Enable();
            _key3Action?.Enable();

            GameEvents.OnGameStateChanged += HandleStateChanged;
            GameEvents.OnHealthChanged += HandleHealthChanged;
            GameEvents.OnExperienceChanged += HandleXpChanged;
            GameEvents.OnCoinsChanged += HandleCoinsOrKills;
            GameEvents.OnKillsChanged += HandleCoinsOrKills;
            GameEvents.OnRunTimerChanged += HandleTimerChanged;
            GameEvents.OnLevelUpChoicesReady += HandleLevelUpChoices;
            GameEvents.OnUpgradeApplied += HandleUpgradeApplied;
            GameEvents.OnDashCooldownNormalized += HandleDashReady;
            GameEvents.OnBossSpawned += HandleBossSpawned;
            GameEvents.OnBossHealthChanged += HandleBossHealthChanged;
            GameEvents.OnBossDefeated += HandleBossDefeated;
        }

        private void OnDisable()
        {
            _key1Action?.Disable();
            _key2Action?.Disable();
            _key3Action?.Disable();

            GameEvents.OnGameStateChanged -= HandleStateChanged;
            GameEvents.OnHealthChanged -= HandleHealthChanged;
            GameEvents.OnExperienceChanged -= HandleXpChanged;
            GameEvents.OnCoinsChanged -= HandleCoinsOrKills;
            GameEvents.OnKillsChanged -= HandleCoinsOrKills;
            GameEvents.OnRunTimerChanged -= HandleTimerChanged;
            GameEvents.OnLevelUpChoicesReady -= HandleLevelUpChoices;
            GameEvents.OnUpgradeApplied -= HandleUpgradeApplied;
            GameEvents.OnDashCooldownNormalized -= HandleDashReady;
            GameEvents.OnBossSpawned -= HandleBossSpawned;
            GameEvents.OnBossHealthChanged -= HandleBossHealthChanged;
            GameEvents.OnBossDefeated -= HandleBossDefeated;
        }

        private void OnDestroy()
        {
            _key1Action?.Dispose();
            _key2Action?.Dispose();
            _key3Action?.Dispose();
        }

        public void BindManagerAndStats(GameManager mgr, PlayerStats stats)
        {
            gameManager = mgr;
            playerStats = stats;
        }

        private void Start()
        {
            if (startButton != null) { startButton.onClick.RemoveAllListeners(); startButton.onClick.AddListener(() => gameManager?.StartNewRun()); }
            if (resumeButton != null) { resumeButton.onClick.RemoveAllListeners(); resumeButton.onClick.AddListener(() => gameManager?.ResumeGame()); }
            if (muteButton != null)
            {
                muteButton.onClick.RemoveAllListeners();
                muteButton.onClick.AddListener(() =>
                {
                    SimpleAudioManager.Instance?.ToggleMute();
                    RefreshMuteButtonLabel();
                });
            }
            if (pauseMenuButton != null) { pauseMenuButton.onClick.RemoveAllListeners(); pauseMenuButton.onClick.AddListener(() => gameManager?.ReturnToMainMenu()); }
            if (victoryRestartButton != null) { victoryRestartButton.onClick.RemoveAllListeners(); victoryRestartButton.onClick.AddListener(() => gameManager?.StartNewRun()); }
            if (gameOverRestartButton != null) { gameOverRestartButton.onClick.RemoveAllListeners(); gameOverRestartButton.onClick.AddListener(() => gameManager?.StartNewRun()); }

            for (int i = 0; i < upgradeButtons.Length; i++)
            {
                if (upgradeButtons[i] == null) continue;
                int captured = i;
                upgradeButtons[i].onClick.RemoveAllListeners();
                upgradeButtons[i].onClick.AddListener(() => gameManager?.SelectUpgrade(captured));
            }

            if (bossBarRoot != null) bossBarRoot.SetActive(false);
            if (bossBannerRoot != null) bossBannerRoot.SetActive(false);
            RefreshMuteButtonLabel();

            if (gameManager != null)
                HandleStateChanged(gameManager.CurrentFlowState);
            playerStats?.BroadcastAll();
            RefreshUpgradesSummary();
        }

        private void Update()
        {
            if (_bossBannerTimer > 0f)
            {
                _bossBannerTimer -= Time.unscaledDeltaTime;
                if (_bossBannerTimer <= 0f && bossBannerRoot != null)
                    bossBannerRoot.SetActive(false);
            }

            if (gameManager != null && gameManager.CurrentFlowState == GameFlowStateId.LevelUp)
            {
                if (_key1Action.WasPressedThisFrame()) gameManager.SelectUpgrade(0);
                else if (_key2Action.WasPressedThisFrame()) gameManager.SelectUpgrade(1);
                else if (_key3Action.WasPressedThisFrame()) gameManager.SelectUpgrade(2);
            }

            if (hudPanel != null && hudPanel.activeSelf)
                UpdateMinimap();
        }

        private void HandleStateChanged(GameFlowStateId state)
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(state == GameFlowStateId.MainMenu);
            if (hudPanel != null) hudPanel.SetActive(state == GameFlowStateId.Playing || state == GameFlowStateId.LevelUp || state == GameFlowStateId.Paused);
            if (pausePanel != null) pausePanel.SetActive(state == GameFlowStateId.Paused);
            if (levelUpPanel != null) levelUpPanel.SetActive(state == GameFlowStateId.LevelUp);
            if (victoryPanel != null) victoryPanel.SetActive(state == GameFlowStateId.Victory);
            if (gameOverPanel != null) gameOverPanel.SetActive(state == GameFlowStateId.GameOver);

            if (state == GameFlowStateId.Playing)
                RefreshUpgradesSummary();
            if (state == GameFlowStateId.Paused)
                RefreshMuteButtonLabel();

            if (state == GameFlowStateId.MainMenu)
            {
                if (bossBarRoot != null) bossBarRoot.SetActive(false);
                if (bossBannerRoot != null) bossBannerRoot.SetActive(false);
                _bossBannerTimer = 0f;
                if (mainMenuBestText != null && gameManager != null)
                    mainMenuBestText.text = gameManager.GetBestRecordString();
            }

            if ((state == GameFlowStateId.Victory || state == GameFlowStateId.GameOver) && playerStats != null)
            {
                if (bossBarRoot != null) bossBarRoot.SetActive(false);
                if (bossBannerRoot != null) bossBannerRoot.SetActive(false);
                _bossBannerTimer = 0f;
                string best = gameManager != null ? gameManager.GetBestRecordString() : "";
                string summary =
                    $"Level: {playerStats.Level}  |  Kills: {playerStats.Kills}  |  Coins: {playerStats.Coins}\n" +
                    $"Time: {FormatTime(gameManager != null ? gameManager.ElapsedRunTime : 0f)}\n" +
                    best;
                if (victorySummaryText != null) victorySummaryText.text = summary;
                if (gameOverSummaryText != null) gameOverSummaryText.text = summary;
            }
        }

        private void HandleUpgradeApplied(UpgradeOption _) => RefreshUpgradesSummary();

        private void RefreshUpgradesSummary()
        {
            if (upgradesSummaryText != null && playerStats != null)
                upgradesSummaryText.text = playerStats.GetUpgradesSummaryText();
        }

        private void RefreshMuteButtonLabel()
        {
            if (muteButtonText == null) return;
            bool muted = SimpleAudioManager.Instance != null && SimpleAudioManager.Instance.IsMuted;
            muteButtonText.text = muted ? "ЗВУК: ВИМК" : "ЗВУК: УВІМК";
        }

        private void HandleBossSpawned(string bossName, float current, float max)
        {
            if (bossBarRoot != null) bossBarRoot.SetActive(true);
            if (bossNameText != null) bossNameText.text = $"BOSS: {bossName} ({Mathf.CeilToInt(current)}/{Mathf.CeilToInt(max)})";
            if (bossHpFill != null) bossHpFill.fillAmount = max > 0f ? Mathf.Clamp01(current / max) : 1f;
            if (bossBannerRoot != null)
            {
                bossBannerRoot.SetActive(true);
                _bossBannerTimer = 2.8f;
            }
            if (bossBannerText != null)
                bossBannerText.text = $"БОС З'ЯВИВСЯ: {bossName.ToUpper()}!";
        }

        private void HandleBossHealthChanged(float current, float max)
        {
            if (bossHpFill != null) bossHpFill.fillAmount = max > 0f ? Mathf.Clamp01(current / max) : 0f;
            if (bossNameText != null) bossNameText.text = $"BOSS: {Mathf.CeilToInt(current)}/{Mathf.CeilToInt(max)}";
        }

        private void HandleBossDefeated()
        {
            if (bossBarRoot != null) bossBarRoot.SetActive(false);
        }

        private void HandleHealthChanged(float current, float max)
        {
            if (hpFill != null) hpFill.fillAmount = max > 0f ? Mathf.Clamp01(current / max) : 0f;
            if (hpText != null) hpText.text = $"HP {Mathf.CeilToInt(current)}/{Mathf.CeilToInt(max)}";
        }

        private void HandleXpChanged(int current, int required, int level)
        {
            if (xpFill != null) xpFill.fillAmount = required > 0 ? Mathf.Clamp01((float)current / required) : 0f;
            if (levelText != null) levelText.text = $"LVL {level}";
        }

        private void HandleCoinsOrKills(int _)
        {
            if (statsText != null && playerStats != null)
                statsText.text = $"Kills: {playerStats.Kills}   Coins: {playerStats.Coins}";
        }

        private void HandleTimerChanged(float elapsed, float target)
        {
            if (timerText != null)
            {
                float remaining = Mathf.Max(0f, target - elapsed);
                float toBoss = gameManager != null ? Mathf.Max(0f, gameManager.BossSpawnTime - elapsed) : 0f;
                string bossHint = toBoss > 0f ? $"  |  Boss {FormatTime(toBoss)}" : "  |  BOSS!";
                timerText.text = $"{FormatTime(elapsed)} / {FormatTime(target)} (Left {FormatTime(remaining)}){bossHint}";
            }
        }

        private void HandleDashReady(float normalizedReady)
        {
            if (dashFill != null) dashFill.fillAmount = Mathf.Clamp01(normalizedReady);
        }

        private void HandleLevelUpChoices(IReadOnlyList<UpgradeOption> options)
        {
            if (options == null) return;
            for (int i = 0; i < upgradeButtons.Length; i++)
            {
                if (upgradeButtons[i] == null) continue;
                bool active = i < options.Count;
                upgradeButtons[i].gameObject.SetActive(active);
                if (!active) continue;

                UpgradeOption opt = options[i];
                if (upgradeTitles[i] != null) upgradeTitles[i].text = $"[{i + 1}] {opt.title}";
                if (upgradeDescriptions[i] != null) upgradeDescriptions[i].text = opt.description;
                Image bg = upgradeButtons[i].GetComponent<Image>();
                if (bg != null) bg.color = Color.Lerp(new Color(0.14f, 0.2f, 0.27f, 0.96f), opt.accentColor, 0.22f);
            }
        }

        private void UpdateMinimap()
        {
            if (minimapRoot == null || playerStats == null) return;
            float halfUi = minimapRoot.rect.width * 0.44f;
            Vector3 playerPos = playerStats.transform.position;
            int used = 0;

            for (int i = 0; i < TreasureChest.ActiveChests.Count; i++)
            {
                TreasureChest ch = TreasureChest.ActiveChests[i];
                if (ch == null || ch.IsOpened) continue;
                Vector3 rel = ch.transform.position - playerPos;
                Vector2 norm = new Vector2(rel.x, rel.z) / minimapWorldRange;
                if (norm.sqrMagnitude > 1f) norm.Normalize();
                SetDot(used++, norm * halfUi, new Color(1f, 0.82f, 0.12f, 1f), 8f);
            }

            for (int i = 0; i < EnemyAI.ActiveEnemies.Count; i++)
            {
                EnemyAI e = EnemyAI.ActiveEnemies[i];
                if (e == null || e.IsDead) continue;
                Vector3 rel = e.transform.position - playerPos;
                Vector2 norm = new Vector2(rel.x, rel.z) / minimapWorldRange;
                if (norm.sqrMagnitude > 1f) norm.Normalize();
                Color c = e.IsBoss ? new Color(1f, 0.12f, 0.12f, 1f) : new Color(1f, 0.35f, 0.25f, 0.95f);
                float sz = e.IsBoss ? 11f : 6f;
                SetDot(used++, norm * halfUi, c, sz);
            }

            for (int i = 0; i < PickupItem.ActivePickups.Count; i++)
            {
                PickupItem p = PickupItem.ActivePickups[i];
                if (p == null) continue;
                Vector3 rel = p.transform.position - playerPos;
                Vector2 norm = new Vector2(rel.x, rel.z) / minimapWorldRange;
                if (norm.sqrMagnitude > 1f) continue;
                Color c = p.Type == PickupType.GoldCoin ? new Color(1f, 0.8f, 0.15f)
                        : p.Type == PickupType.HealPotion ? new Color(0.22f, 0.9f, 0.45f)
                        : new Color(0.15f, 0.9f, 1f);
                SetDot(used++, norm * halfUi, c, p.Type == PickupType.HealPotion ? 6f : 4f);
            }

            for (int i = used; i < _dotPool.Count; i++)
                _dotPool[i].gameObject.SetActive(false);
        }

        private void SetDot(int index, Vector2 anchoredPos, Color color, float size)
        {
            while (_dotPool.Count <= index)
            {
                GameObject go = new GameObject("MapDot", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(minimapRoot, false);
                Image img = go.GetComponent<Image>();
                img.raycastTarget = false;
                _dotPool.Add(img);
            }
            Image dot = _dotPool[index];
            dot.gameObject.SetActive(true);
            dot.color = color;
            dot.rectTransform.anchoredPosition = anchoredPos;
            dot.rectTransform.sizeDelta = new Vector2(size, size);
        }

        private static string FormatTime(float sec)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt(sec));
            return $"{total / 60:00}:{total % 60:00}";
        }
    }
}
