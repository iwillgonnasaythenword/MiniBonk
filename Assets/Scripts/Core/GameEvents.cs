using System;
using System.Collections.Generic;
using UnityEngine;

namespace MiniBonk.Core
{
    public enum GameFlowStateId
    {
        MainMenu,
        Playing,
        LevelUp,
        Paused,
        Victory,
        GameOver
    }

    public static class GameEvents
    {
        public static event Action<GameFlowStateId> OnGameStateChanged;
        public static event Action<float, float> OnHealthChanged;
        public static event Action<int, int, int> OnExperienceChanged;
        public static event Action<int> OnCoinsChanged;
        public static event Action<int> OnKillsChanged;
        public static event Action<float, float> OnRunTimerChanged;
        public static event Action<IReadOnlyList<UpgradeOption>> OnLevelUpChoicesReady;
        public static event Action<UpgradeOption> OnUpgradeApplied;
        public static event Action<float> OnDashCooldownNormalized;
        public static event Action<float> OnCameraShakeRequested;

        // Boss events
        public static event Action<string, float, float> OnBossSpawned;
        public static event Action<float, float> OnBossHealthChanged;
        public static event Action OnBossDefeated;
        public static event Action<Vector3, float> OnBossAoESlam;

        // Feedback events (Audio & VFX)
        public static event Action<Vector3, Color> OnEnemyHitVfx;
        public static event Action<Vector3, float, bool> OnEnemyDamagedNumber;
        public static event Action<Vector3, Color> OnEnemyDiedVfx;
        public static event Action<Vector3, Color, int> OnPickupCollected;
        public static event Action OnSwordSlash;
        public static event Action OnPlayerDamaged;

        public static void RaiseGameStateChanged(GameFlowStateId state) => OnGameStateChanged?.Invoke(state);
        public static void RaiseHealthChanged(float current, float max) => OnHealthChanged?.Invoke(current, max);
        public static void RaiseExperienceChanged(int currentXp, int requiredXp, int level) => OnExperienceChanged?.Invoke(currentXp, requiredXp, level);
        public static void RaiseCoinsChanged(int coins) => OnCoinsChanged?.Invoke(coins);
        public static void RaiseKillsChanged(int kills) => OnKillsChanged?.Invoke(kills);
        public static void RaiseRunTimerChanged(float elapsed, float target) => OnRunTimerChanged?.Invoke(elapsed, target);
        public static void RaiseLevelUpChoicesReady(IReadOnlyList<UpgradeOption> options) => OnLevelUpChoicesReady?.Invoke(options);
        public static void RaiseUpgradeApplied(UpgradeOption option) => OnUpgradeApplied?.Invoke(option);
        public static void RaiseDashCooldownNormalized(float normalizedReady) => OnDashCooldownNormalized?.Invoke(normalizedReady);
        public static void RaiseCameraShake(float intensity) => OnCameraShakeRequested?.Invoke(intensity);

        public static void RaiseBossSpawned(string bossName, float current, float max) => OnBossSpawned?.Invoke(bossName, current, max);
        public static void RaiseBossHealthChanged(float current, float max) => OnBossHealthChanged?.Invoke(current, max);
        public static void RaiseBossDefeated() => OnBossDefeated?.Invoke();
        public static void RaiseBossAoESlam(Vector3 position, float radius) => OnBossAoESlam?.Invoke(position, radius);

        public static void RaiseEnemyHit(Vector3 position, Color color) => OnEnemyHitVfx?.Invoke(position, color);
        public static void RaiseEnemyDamagedNumber(Vector3 position, float amount, bool isBoss) => OnEnemyDamagedNumber?.Invoke(position, amount, isBoss);
        public static void RaiseEnemyDied(Vector3 position, Color color) => OnEnemyDiedVfx?.Invoke(position, color);
        public static void RaisePickupCollected(Vector3 position, Color color, int pickupTypeIndex) => OnPickupCollected?.Invoke(position, color, pickupTypeIndex);
        public static void RaiseSwordSlash() => OnSwordSlash?.Invoke();
        public static void RaisePlayerDamaged() => OnPlayerDamaged?.Invoke();
    }
}
