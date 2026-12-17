using System;
using MiniBonk.Core;
using UnityEngine;

namespace MiniBonk.Player
{
    public class PlayerStats : MonoBehaviour
    {
        [SerializeField] private PrototypeMetricsConfig metrics;

        public PrototypeMetricsConfig Metrics => metrics;
        public float CurrentHealth { get; private set; }
        public float MaxHealth { get; private set; }
        public int Level { get; private set; } = 1;
        public int CurrentXp { get; private set; }
        public int RequiredXp { get; private set; }
        public int Coins { get; private set; }
        public int Kills { get; private set; }
        public bool IsDead { get; private set; }

        public float DamageMultiplier { get; private set; } = 1f;
        public float AttackSpeedMultiplier { get; private set; } = 1f;
        public float MoveSpeedMultiplier { get; private set; } = 1f;
        public float SlashRadiusMultiplier { get; private set; } = 1f;
        public float PickupMagnetRadius { get; private set; } = 4.5f;
        public int OrbitOrbCount { get; private set; } = 1;

        public float BonusMagnetMeters { get; private set; }
        public int BonusMaxHp { get; private set; }

        public bool IsDashInvulnerable { get; set; }
        public bool IsInvulnerable => IsDead || IsDashInvulnerable || _hitInvulnTimer > 0f;

        public event Action OnDied;
        public event Action OnLevelUp;

        private float _hitInvulnTimer;

        public void SetMetricsConfig(PrototypeMetricsConfig config)
        {
            metrics = config;
        }

        private void Awake()
        {
            ResetStats();
        }

        public void ResetStats()
        {
            float baseHp = metrics != null ? metrics.baseMaxHealth : 100f;
            float baseMagnet = metrics != null ? metrics.pickupMagnetRadius : 4.5f;
            int baseXp = metrics != null ? metrics.baseXpPerLevel : 5;

            MaxHealth = baseHp;
            CurrentHealth = MaxHealth;
            Level = 1;
            CurrentXp = 0;
            RequiredXp = baseXp;
            Coins = 0;
            Kills = 0;
            IsDead = false;
            IsDashInvulnerable = false;
            _hitInvulnTimer = 0f;

            DamageMultiplier = 1f;
            AttackSpeedMultiplier = 1f;
            MoveSpeedMultiplier = 1f;
            SlashRadiusMultiplier = 1f;
            PickupMagnetRadius = baseMagnet;
            BonusMagnetMeters = 0f;
            BonusMaxHp = 0;
            OrbitOrbCount = 1;

            BroadcastAll();
        }

        public void BroadcastAll()
        {
            GameEvents.RaiseHealthChanged(CurrentHealth, MaxHealth);
            GameEvents.RaiseExperienceChanged(CurrentXp, RequiredXp, Level);
            GameEvents.RaiseCoinsChanged(Coins);
            GameEvents.RaiseKillsChanged(Kills);
        }

        private void Update()
        {
            if (_hitInvulnTimer > 0f)
                _hitInvulnTimer -= Time.deltaTime;
        }

        public void TakeDamage(float amount)
        {
            if (IsInvulnerable || amount <= 0f)
                return;

            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            _hitInvulnTimer = 0.45f;
            GameEvents.RaiseHealthChanged(CurrentHealth, MaxHealth);
            GameEvents.RaiseCameraShake(0.35f);
            GameEvents.RaisePlayerDamaged();

            if (CurrentHealth <= 0f && !IsDead)
            {
                IsDead = true;
                OnDied?.Invoke();
            }
        }

        public void Heal(float amount)
        {
            if (IsDead || amount <= 0f)
                return;

            CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
            GameEvents.RaiseHealthChanged(CurrentHealth, MaxHealth);
        }

        public void AddCoins(int amount)
        {
            if (IsDead || amount <= 0)
                return;

            Coins += amount;
            GameEvents.RaiseCoinsChanged(Coins);
        }

        public bool TrySpendCoins(int amount)
        {
            if (IsDead || amount <= 0 || Coins < amount)
                return false;

            Coins -= amount;
            GameEvents.RaiseCoinsChanged(Coins);
            return true;
        }

        public void RegisterKill()
        {
            Kills++;
            GameEvents.RaiseKillsChanged(Kills);
        }

        public void AddExperience(int amount)
        {
            if (IsDead || amount <= 0)
                return;

            CurrentXp += amount;
            bool leveledUp = false;

            while (CurrentXp >= RequiredXp)
            {
                CurrentXp -= RequiredXp;
                Level++;
                int baseXp = metrics != null ? metrics.baseXpPerLevel : 5;
                int step = metrics != null ? metrics.xpStepPerLevel : 5;
                RequiredXp = baseXp + (Level - 1) * step;
                leveledUp = true;
            }

            GameEvents.RaiseExperienceChanged(CurrentXp, RequiredXp, Level);

            if (leveledUp)
                OnLevelUp?.Invoke();
        }

        public void ApplyUpgrade(UpgradeOption option)
        {
            if (option == null)
                return;

            switch (option.type)
            {
                case UpgradeType.SwordDamage:
                    DamageMultiplier += option.value;
                    break;
                case UpgradeType.AttackSpeed:
                    AttackSpeedMultiplier += option.value;
                    break;
                case UpgradeType.MoveSpeed:
                    MoveSpeedMultiplier += option.value;
                    break;
                case UpgradeType.MaxHealthAndHeal:
                    BonusMaxHp += Mathf.RoundToInt(option.value);
                    MaxHealth += option.value;
                    CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + 35f);
                    GameEvents.RaiseHealthChanged(CurrentHealth, MaxHealth);
                    break;
                case UpgradeType.PickupMagnet:
                    BonusMagnetMeters += option.value;
                    PickupMagnetRadius += option.value;
                    break;
                case UpgradeType.AddOrbitOrb:
                    OrbitOrbCount = Mathf.Min(6, OrbitOrbCount + Mathf.RoundToInt(option.value));
                    break;
                case UpgradeType.SlashRadius:
                    SlashRadiusMultiplier += option.value;
                    break;
            }

            GameEvents.RaiseUpgradeApplied(option);
        }

        public string GetUpgradesSummaryText()
        {
            int dmgPct = Mathf.RoundToInt((DamageMultiplier - 1f) * 100f);
            int spdPct = Mathf.RoundToInt((AttackSpeedMultiplier - 1f) * 100f);
            int movePct = Mathf.RoundToInt((MoveSpeedMultiplier - 1f) * 100f);
            int radPct = Mathf.RoundToInt((SlashRadiusMultiplier - 1f) * 100f);

            return
                $"ПРОКАЧКА\n" +
                $"• Шкода: +{dmgPct}%\n" +
                $"• Шв. атаки: +{spdPct}%\n" +
                $"• Шв. руху: +{movePct}%\n" +
                $"• Макс. HP: +{BonusMaxHp}\n" +
                $"• Магніт: +{BonusMagnetMeters:F1}м\n" +
                $"• Сфери: {OrbitOrbCount}/6\n" +
                $"• Радіус меча: +{radPct}%";
        }
    }
}
