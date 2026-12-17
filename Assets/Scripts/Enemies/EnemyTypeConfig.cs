using UnityEngine;

namespace MiniBonk.Enemies
{
    [CreateAssetMenu(fileName = "EnemyTypeConfig", menuName = "MiniBonk/Enemy Type Config")]
    public class EnemyTypeConfig : ScriptableObject
    {
        public string enemyName = "Moss Slime";
        public float maxHealth = 24f;
        public float moveSpeed = 3.4f;
        public float contactDamage = 10f;
        public float contactCooldown = 0.7f;
        public float hitRadius = 0.75f;
        public float knockbackResistance = 0f;
        public int xpDropValue = 2;
        [Range(0f, 1f)] public float coinDropChance = 0.35f;
        [Range(0f, 1f)] public float healDropChance = 0.05f;
    }
}
