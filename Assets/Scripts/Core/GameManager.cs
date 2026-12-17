using System.Collections.Generic;
using MiniBonk.Core.StateMachine;
using MiniBonk.Enemies;
using MiniBonk.Player;
using MiniBonk.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MiniBonk.Core
{
    public class GameManager : MonoBehaviour
    {
        private const string PrefBestKills = "MiniBonk_BestKills";
        private const string PrefBestLevel = "MiniBonk_BestLevel";
        private const string PrefBestClearTime = "MiniBonk_BestClearTime";

        [SerializeField] private PrototypeMetricsConfig metrics;
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private WaveSpawner waveSpawner;
        [SerializeField] private ArenaGenerator arenaGenerator;
        [SerializeField] private bool startInPlayingMode;

        public GameFlowStateId CurrentFlowState { get; private set; }
        public float ElapsedRunTime { get; private set; }
        public float BossSpawnTime => metrics != null ? metrics.bossSpawnTimeSeconds : 240f;
        public float TargetRunDuration => metrics != null ? metrics.targetRunDurationSeconds : 300f;

        public int BestKills => PlayerPrefs.GetInt(PrefBestKills, 0);
        public int BestLevel => PlayerPrefs.GetInt(PrefBestLevel, 1);
        public float BestClearTime => PlayerPrefs.GetFloat(PrefBestClearTime, 0f);

        private readonly StateMachine<IGameState> _fsm = new StateMachine<IGameState>();
        private MainMenuState _mainMenuState;
        private PlayingState _playingState;
        private LevelUpState _levelUpState;
        private PausedState _pausedState;
        private VictoryState _victoryState;
        private GameOverState _gameOverState;

        private InputAction _pauseAction;
        private IReadOnlyList<UpgradeOption> _pendingUpgrades;

        public void Configure(PrototypeMetricsConfig cfg, PlayerStats stats, PlayerController ctrl, WaveSpawner spawner, ArenaGenerator arenaGen, bool autoStart = false)
        {
            metrics = cfg;
            playerStats = stats;
            playerController = ctrl;
            waveSpawner = spawner;
            arenaGenerator = arenaGen;
            startInPlayingMode = autoStart;
        }

        private void Awake()
        {
            _mainMenuState = new MainMenuState(this);
            _playingState = new PlayingState(this);
            _levelUpState = new LevelUpState(this);
            _pausedState = new PausedState(this);
            _victoryState = new VictoryState(this);
            _gameOverState = new GameOverState(this);

            _pauseAction = new InputAction("Pause", InputActionType.Button);
            _pauseAction.AddBinding("<Keyboard>/escape");
            _pauseAction.AddBinding("<Gamepad>/start");
        }

        private void OnEnable()
        {
            _pauseAction?.Enable();
            if (playerStats != null)
            {
                playerStats.OnDied += HandlePlayerDied;
                playerStats.OnLevelUp += HandlePlayerLevelUp;
            }
            GameEvents.OnBossDefeated += HandleBossDefeated;
        }

        private void OnDisable()
        {
            _pauseAction?.Disable();
            if (playerStats != null)
            {
                playerStats.OnDied -= HandlePlayerDied;
                playerStats.OnLevelUp -= HandlePlayerLevelUp;
            }
            GameEvents.OnBossDefeated -= HandleBossDefeated;
        }

        private void OnDestroy()
        {
            _pauseAction?.Dispose();
            Time.timeScale = 1f;
        }

        private void Start()
        {
            if (startInPlayingMode)
                StartNewRun();
            else
                ChangeFlowState(GameFlowStateId.MainMenu);
        }

        private void Update()
        {
            if (_pauseAction != null && _pauseAction.WasPressedThisFrame())
            {
                if (CurrentFlowState == GameFlowStateId.Playing)
                    ChangeFlowState(GameFlowStateId.Paused);
                else if (CurrentFlowState == GameFlowStateId.Paused)
                    ChangeFlowState(GameFlowStateId.Playing);
            }

            _fsm.Tick(Time.unscaledDeltaTime, Time.deltaTime);
        }

        public void StartNewRun()
        {
            ElapsedRunTime = 0f;
            waveSpawner?.ClearAllSpawned();
            arenaGenerator?.GenerateNewMap();
            playerStats?.ResetStats();
            playerController?.ResetPositionAndMotion();
            GameEvents.RaiseRunTimerChanged(0f, TargetRunDuration);
            waveSpawner?.StartSpawning();
            ChangeFlowState(GameFlowStateId.Playing);
        }

        public void ResumeGame()
        {
            if (CurrentFlowState == GameFlowStateId.Paused)
                ChangeFlowState(GameFlowStateId.Playing);
        }

        public void ReturnToMainMenu()
        {
            waveSpawner?.StopSpawning();
            waveSpawner?.ClearAllSpawned();
            ElapsedRunTime = 0f;
            playerStats?.ResetStats();
            playerController?.ResetPositionAndMotion();
            ChangeFlowState(GameFlowStateId.MainMenu);
        }

        public void SelectUpgrade(int index)
        {
            if (CurrentFlowState != GameFlowStateId.LevelUp || _pendingUpgrades == null)
                return;
            if (index < 0 || index >= _pendingUpgrades.Count)
                return;

            playerStats?.ApplyUpgrade(_pendingUpgrades[index]);
            _pendingUpgrades = null;
            ChangeFlowState(GameFlowStateId.Playing);
        }

        private void HandlePlayerDied()
        {
            SaveRecords(false);
            waveSpawner?.StopSpawning();
            ChangeFlowState(GameFlowStateId.GameOver);
        }

        private void HandleBossDefeated()
        {
            if (CurrentFlowState != GameFlowStateId.Playing && CurrentFlowState != GameFlowStateId.LevelUp)
                return;
            SaveRecords(true);
            waveSpawner?.StopSpawning();
            ChangeFlowState(GameFlowStateId.Victory);
        }

        private void HandlePlayerLevelUp()
        {
            _pendingUpgrades = UpgradeCatalog.PickRandomChoices(3);
            GameEvents.RaiseLevelUpChoicesReady(_pendingUpgrades);
            ChangeFlowState(GameFlowStateId.LevelUp);
        }

        private void AdvanceRunTimer(float dt)
        {
            ElapsedRunTime += dt;
            GameEvents.RaiseRunTimerChanged(ElapsedRunTime, TargetRunDuration);

            if (waveSpawner != null && !waveSpawner.BossSpawned && ElapsedRunTime >= BossSpawnTime)
            {
                waveSpawner.SpawnBoss();
            }

            if (ElapsedRunTime >= TargetRunDuration)
            {
                SaveRecords(false);
                waveSpawner?.StopSpawning();
                ChangeFlowState(GameFlowStateId.GameOver);
            }
        }

        private void SaveRecords(bool isVictory)
        {
            if (playerStats != null)
            {
                if (playerStats.Kills > BestKills)
                    PlayerPrefs.SetInt(PrefBestKills, playerStats.Kills);
                if (playerStats.Level > BestLevel)
                    PlayerPrefs.SetInt(PrefBestLevel, playerStats.Level);
            }
            if (isVictory)
            {
                float prev = BestClearTime;
                if (prev <= 0f || ElapsedRunTime < prev)
                    PlayerPrefs.SetFloat(PrefBestClearTime, ElapsedRunTime);
            }
            PlayerPrefs.Save();
        }

        public string GetBestRecordString()
        {
            string timeStr = BestClearTime > 0f
                ? $"{Mathf.FloorToInt(BestClearTime) / 60:00}:{Mathf.FloorToInt(BestClearTime) % 60:00}"
                : "--:--";
            return $"Рекорд: Kills {BestKills}  |  LVL {BestLevel}  |  Best Win {timeStr}";
        }

        private void ChangeFlowState(GameFlowStateId target)
        {
            CurrentFlowState = target;
            IGameState next = target switch
            {
                GameFlowStateId.MainMenu => _mainMenuState,
                GameFlowStateId.Playing => _playingState,
                GameFlowStateId.LevelUp => _levelUpState,
                GameFlowStateId.Paused => _pausedState,
                GameFlowStateId.Victory => _victoryState,
                GameFlowStateId.GameOver => _gameOverState,
                _ => _mainMenuState
            };
            _fsm.ChangeState(next);
            GameEvents.RaiseGameStateChanged(target);
        }

        private abstract class BaseFlowState : IGameState
        {
            protected readonly GameManager Manager;
            public abstract string StateName { get; }
            protected BaseFlowState(GameManager manager) => Manager = manager;
            public virtual void Enter() { }
            public virtual void Tick(float unscaledDeltaTime, float deltaTime) { }
            public virtual void Exit() { }
        }

        private sealed class MainMenuState : BaseFlowState
        {
            public override string StateName => "MainMenu";
            public MainMenuState(GameManager m) : base(m) { }
            public override void Enter() => Time.timeScale = 0f;
        }

        private sealed class PlayingState : BaseFlowState
        {
            public override string StateName => "Playing";
            public PlayingState(GameManager m) : base(m) { }
            public override void Enter() => Time.timeScale = 1f;
            public override void Tick(float unscaledDeltaTime, float deltaTime) => Manager.AdvanceRunTimer(deltaTime);
        }

        private sealed class LevelUpState : BaseFlowState
        {
            public override string StateName => "LevelUp";
            public LevelUpState(GameManager m) : base(m) { }
            public override void Enter() => Time.timeScale = 0f;
        }

        private sealed class PausedState : BaseFlowState
        {
            public override string StateName => "Paused";
            public PausedState(GameManager m) : base(m) { }
            public override void Enter() => Time.timeScale = 0f;
        }

        private sealed class VictoryState : BaseFlowState
        {
            public override string StateName => "Victory";
            public VictoryState(GameManager m) : base(m) { }
            public override void Enter() => Time.timeScale = 0f;
        }

        private sealed class GameOverState : BaseFlowState
        {
            public override string StateName => "GameOver";
            public GameOverState(GameManager m) : base(m) { }
            public override void Enter() => Time.timeScale = 0f;
        }
    }
}
