using UnityEngine;

namespace MiniBonk.Core
{
    [CreateAssetMenu(fileName = "PrototypeMetricsConfig", menuName = "MiniBonk/Prototype Metrics Config")]
    public class PrototypeMetricsConfig : ScriptableObject
    {
        [Header("Spatial Metrics (meters)")]
        public float arenaHalfExtent = 20f;
        public float meleeSlashRadius = 3.2f;
        [Range(30f, 360f)] public float meleeSlashAngle = 155f;
        public float orbitOrbRadius = 2.4f;
        public float pickupMagnetRadius = 4.5f;
        public float minSpawnDistance = 13f;
        public float maxSpawnDistance = 19f;

        [Header("Temporal & Movement Metrics")]
        public float playerMoveSpeed = 6.5f;
        public float dashSpeed = 16.5f;
        public float dashDuration = 0.18f;
        public float dashCooldown = 2.2f;
        public float meleeCooldown = 0.95f;
        public float orbitAngularSpeed = 210f;

        [Header("Boss & Run Timing (Lab1: ~5 min run)")]
        [Tooltip("Час появи боса (240 с = 4:00). Для швидкого демо на захисті зменш у Inspector.")]
        public float bossSpawnTimeSeconds = 240f;
        [Tooltip("Максимальний час раунду до поразки, якщо боса не переможено (300 с = 5:00).")]
        public float targetRunDurationSeconds = 300f;

        [Header("Combat & Progression")]
        public float baseMaxHealth = 100f;
        public float baseSwordDamage = 18f;
        public float baseOrbDamage = 12f;
        public int baseXpPerLevel = 5;
        public int xpStepPerLevel = 5;
    }
}
