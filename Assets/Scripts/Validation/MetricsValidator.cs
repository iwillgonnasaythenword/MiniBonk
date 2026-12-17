using MiniBonk.Core;
using MiniBonk.Player;
using UnityEngine;

namespace MiniBonk.Validation
{
    public class MetricsValidator : MonoBehaviour
    {
        [SerializeField] private PrototypeMetricsConfig metrics;
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] private bool drawValidationGizmos = true;

        public void Configure(PrototypeMetricsConfig cfg, PlayerStats player)
        {
            metrics = cfg;
            playerStats = player;
        }

        [ContextMenu("Log Metrics Validation Report")]
        public void LogValidationReport()
        {
            Debug.Log(BuildReport());
        }

        public string BuildReport()
        {
            if (metrics == null)
                return "[MetricsValidator] Missing PrototypeMetricsConfig!";

            float arenaSpan = metrics.arenaHalfExtent * 2f;
            float crossTime = arenaSpan / Mathf.Max(0.1f, metrics.playerMoveSpeed);
            float dashDistance = metrics.dashSpeed * metrics.dashDuration;
            float meleeDps = metrics.baseSwordDamage / Mathf.Max(0.05f, metrics.meleeCooldown);
            float firstLevelSeconds = (metrics.baseXpPerLevel / 2f) * 2.2f;

            return
                $"=== MiniBonk Prototype Metrics Validation ===\n" +
                $"- Arena Playable Size: {arenaSpan:F1}m x {arenaSpan:F1}m (HalfExtent: {metrics.arenaHalfExtent:F1}m)\n" +
                $"- Player Move Speed: {metrics.playerMoveSpeed:F2} m/s -> Arena Cross Time: {crossTime:F2} s\n" +
                $"- Dash: Speed {metrics.dashSpeed:F1} m/s x {metrics.dashDuration:F2}s = {dashDistance:F2}m distance (CD: {metrics.dashCooldown:F1}s)\n" +
                $"- Sword Slash Reach: {metrics.meleeSlashRadius:F2}m ({metrics.meleeSlashAngle:F0} deg), Base DPS: {meleeDps:F1}\n" +
                $"- Orbit Orb Radius: {metrics.orbitOrbRadius:F2}m | Magnet Radius: {metrics.pickupMagnetRadius:F2}m\n" +
                $"- Enemy Spawn Ring: {metrics.minSpawnDistance:F1}m .. {metrics.maxSpawnDistance:F1}m\n" +
                $"- Target Run Duration: {metrics.targetRunDurationSeconds:F0}s | Est. First Level-Up: ~{firstLevelSeconds:F1}s";
        }

        private void OnDrawGizmos()
        {
            if (!drawValidationGizmos || metrics == null)
                return;

            Vector3 center = playerStats != null ? playerStats.transform.position : Vector3.zero;
            center.y = 0.08f;

            Gizmos.color = new Color(0f, 0.9f, 1f, 0.85f);
            Gizmos.DrawWireSphere(center, metrics.meleeSlashRadius);

            Gizmos.color = new Color(0.2f, 1f, 0.5f, 0.7f);
            Gizmos.DrawWireSphere(center, metrics.orbitOrbRadius);

            Gizmos.color = new Color(1f, 0.85f, 0.1f, 0.65f);
            Gizmos.DrawWireSphere(center, metrics.pickupMagnetRadius);

            Gizmos.color = new Color(1f, 0.3f, 0.2f, 0.45f);
            Gizmos.DrawWireSphere(center, metrics.minSpawnDistance);
            Gizmos.DrawWireSphere(center, metrics.maxSpawnDistance);

            float h = metrics.arenaHalfExtent;
            Gizmos.color = Color.white;
            Gizmos.DrawWireCube(new Vector3(0f, 0.1f, 0f), new Vector3(h * 2f, 0.2f, h * 2f));
        }
    }
}
