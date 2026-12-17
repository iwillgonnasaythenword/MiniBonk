using MiniBonk.Core;
using MiniBonk.Player;
using MiniBonk.World;
using UnityEngine;

namespace MiniBonk.Enemies
{
    public class WaveSpawner : MonoBehaviour
    {
        [SerializeField] private PrototypeMetricsConfig metrics;
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] private GameObject slimePrefab;
        [SerializeField] private GameObject skeletonPrefab;
        [SerializeField] private GameObject golemPrefab;
        [SerializeField] private GameObject bossPrefab;
        [SerializeField] private EnemyTypeConfig slimeConfig;
        [SerializeField] private EnemyTypeConfig skeletonConfig;
        [SerializeField] private EnemyTypeConfig golemConfig;
        [SerializeField] private EnemyTypeConfig eliteGolemConfig;
        [SerializeField] private EnemyTypeConfig bossConfig;
        [SerializeField] private GameObject xpCrystalPrefab;
        [SerializeField] private GameObject coinPrefab;
        [SerializeField] private GameObject healPotionPrefab;

        [SerializeField] private int maxActiveEnemies = 65;

        private float _spawnTimer;
        private float _eliteTimer;
        private float _elapsedRunTime;
        private bool _isSpawningActive;
        private bool _bossSpawned;

        public bool BossSpawned => _bossSpawned;

        public void Configure(
            PrototypeMetricsConfig metricsCfg,
            PlayerStats player,
            GameObject slime,
            GameObject skeleton,
            GameObject golem,
            GameObject boss,
            EnemyTypeConfig slimeCfg,
            EnemyTypeConfig skeletonCfg,
            EnemyTypeConfig golemCfg,
            EnemyTypeConfig eliteCfg,
            EnemyTypeConfig bossCfg,
            GameObject xp,
            GameObject coin,
            GameObject heal)
        {
            metrics = metricsCfg;
            playerStats = player;
            slimePrefab = slime;
            skeletonPrefab = skeleton;
            golemPrefab = golem;
            bossPrefab = boss;
            slimeConfig = slimeCfg;
            skeletonConfig = skeletonCfg;
            golemConfig = golemCfg;
            eliteGolemConfig = eliteCfg;
            bossConfig = bossCfg;
            xpCrystalPrefab = xp;
            coinPrefab = coin;
            healPotionPrefab = heal;
        }

        public void StartSpawning()
        {
            _isSpawningActive = true;
            _bossSpawned = false;
            _elapsedRunTime = 0f;
            _spawnTimer = 0.25f;
            _eliteTimer = 50f;
        }

        public void StopSpawning()
        {
            _isSpawningActive = false;
        }

        public void ClearAllSpawned()
        {
            _bossSpawned = false;
            for (int i = EnemyAI.ActiveEnemies.Count - 1; i >= 0; i--)
            {
                if (EnemyAI.ActiveEnemies[i] != null)
                    Destroy(EnemyAI.ActiveEnemies[i].gameObject);
            }
            for (int i = Pickups.PickupItem.ActivePickups.Count - 1; i >= 0; i--)
            {
                if (Pickups.PickupItem.ActivePickups[i] != null)
                    Destroy(Pickups.PickupItem.ActivePickups[i].gameObject);
            }
        }

        public void SpawnBoss()
        {
            if (_bossSpawned || bossPrefab == null) return;
            _bossSpawned = true;
            SpawnEnemy(bossPrefab, bossConfig, 1f, 1f, true);
        }

        private void Update()
        {
            if (!_isSpawningActive || Time.timeScale <= 0f || playerStats == null || playerStats.IsDead)
                return;

            _elapsedRunTime += Time.deltaTime;
            _spawnTimer -= Time.deltaTime;
            _eliteTimer -= Time.deltaTime;

            float interval = Mathf.Lerp(1.15f, 0.42f, Mathf.Clamp01(_elapsedRunTime / 180f));
            if (_spawnTimer <= 0f && EnemyAI.ActiveEnemies.Count < maxActiveEnemies)
            {
                _spawnTimer = interval;
                int batch = _elapsedRunTime > 90f ? 2 : 1;
                for (int i = 0; i < batch; i++)
                    SpawnRegularEnemy();
            }

            if (_eliteTimer <= 0f && !_bossSpawned && EnemyAI.ActiveEnemies.Count < maxActiveEnemies)
            {
                _eliteTimer = 45f;
                SpawnEliteGolem();
            }
        }

        private void SpawnRegularEnemy()
        {
            float roll = Random.value;
            GameObject prefab = slimePrefab;
            EnemyTypeConfig cfg = slimeConfig;

            if (_elapsedRunTime >= 25f && golemPrefab != null && roll < Mathf.Lerp(0.15f, 0.30f, (_elapsedRunTime - 25f) / 140f))
            {
                prefab = golemPrefab;
                cfg = golemConfig;
            }
            else if (_elapsedRunTime >= 10f && skeletonPrefab != null && roll < 0.55f)
            {
                prefab = skeletonPrefab;
                cfg = skeletonConfig;
            }

            float hpScale = 1f + (_elapsedRunTime / 240f) * 0.65f;
            SpawnEnemy(prefab, cfg, hpScale, 1f, false);
        }

        private void SpawnEliteGolem()
        {
            if (golemPrefab == null) return;
            SpawnEnemy(golemPrefab, eliteGolemConfig != null ? eliteGolemConfig : golemConfig, 1.35f, 1.35f, false);
        }

        private void SpawnEnemy(GameObject prefab, EnemyTypeConfig cfg, float hpScale, float visualScale, bool isBoss)
        {
            if (prefab == null || playerStats == null) return;

            float minD = metrics != null ? metrics.minSpawnDistance : 13f;
            float maxD = metrics != null ? metrics.maxSpawnDistance : 19f;
            float arenaHalf = metrics != null ? metrics.arenaHalfExtent - 1.5f : 18.5f;

            float angle = Random.Range(0f, Mathf.PI * 2f);
            float dist = isBoss ? Mathf.Min(12f, arenaHalf * 0.6f) : Random.Range(minD, maxD);
            Vector3 pos = playerStats.transform.position + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * dist;
            pos.x = Mathf.Clamp(pos.x, -arenaHalf, arenaHalf);
            pos.z = Mathf.Clamp(pos.z, -arenaHalf, arenaHalf);
            pos.y = ArenaGenerator.GetHeightAt(pos.x, pos.z);

            GameObject go = Instantiate(prefab, pos, Quaternion.identity);
            go.transform.localScale *= visualScale;
            EnemyAI ai = go.GetComponent<EnemyAI>();
            if (ai != null)
                ai.Initialize(cfg, playerStats, xpCrystalPrefab, coinPrefab, healPotionPrefab, hpScale, isBoss);
        }
    }
}
