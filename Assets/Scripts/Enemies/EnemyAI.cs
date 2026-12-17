using System.Collections.Generic;
using MiniBonk.Core;
using MiniBonk.Pickups;
using MiniBonk.Player;
using MiniBonk.World;
using UnityEngine;

namespace MiniBonk.Enemies
{
    public class EnemyAI : MonoBehaviour
    {
        public enum EnemyState { Chase, HitStun, Dead }

        public static readonly List<EnemyAI> ActiveEnemies = new List<EnemyAI>();

        [SerializeField] private EnemyTypeConfig config;
        [SerializeField] private GameObject xpCrystalPrefab;
        [SerializeField] private GameObject coinPrefab;
        [SerializeField] private GameObject healPotionPrefab;
        [SerializeField] private bool isBoss;

        public EnemyState State { get; private set; } = EnemyState.Chase;
        public bool IsDead => State == EnemyState.Dead;
        public bool IsBoss => isBoss;
        public bool MovementPaused { get; set; }
        public EnemyTypeConfig Config => config;
        public float CurrentHealth => _currentHealth;
        public float MaxHealth => _maxHealth;

        private PlayerStats _playerStats;
        private Transform _playerTransform;
        private float _currentHealth;
        private float _maxHealth;
        private float _hitStunTimer;
        private float _contactTimer;
        private float _flashTimer;
        private Vector3 _knockbackVel;
        private Renderer[] _renderers;
        private Color[] _originalColors;
        private Color _primaryColor = Color.green;
        private float _animPhase;
        private bool _isSlime;
        private Vector3 _baseScale;

        public void Initialize(EnemyTypeConfig cfg, PlayerStats player, GameObject xpPrefab, GameObject goldPrefab, GameObject healPrefab, float hpScale = 1f, bool bossFlag = false)
        {
            config = cfg;
            isBoss = bossFlag;
            _playerStats = player;
            _playerTransform = player != null ? player.transform : null;
            xpCrystalPrefab = xpPrefab;
            coinPrefab = goldPrefab;
            healPotionPrefab = healPrefab;
            _maxHealth = (config != null ? config.maxHealth : 24f) * hpScale;
            _currentHealth = _maxHealth;
            State = EnemyState.Chase;
            MovementPaused = false;
            _baseScale = transform.localScale;
            _isSlime = config != null && config.enemyName != null && config.enemyName.ToLower().Contains("slime");

            if (isBoss)
                GameEvents.RaiseBossSpawned(config != null ? config.enemyName : "Arena Boss", _currentHealth, _maxHealth);
        }

        private void Awake()
        {
            _animPhase = Random.Range(0f, Mathf.PI * 2f);
            _baseScale = transform.localScale;
            _renderers = GetComponentsInChildren<Renderer>();
            _originalColors = new Color[_renderers.Length];
            for (int i = 0; i < _renderers.Length; i++)
            {
                Material m = _renderers[i] != null ? _renderers[i].sharedMaterial : null;
                _originalColors[i] = (m != null && m.HasProperty("_Color")) ? m.color : Color.white;
            }
            if (_originalColors.Length > 0) _primaryColor = _originalColors[0];
        }

        private void OnEnable()
        {
            if (!ActiveEnemies.Contains(this)) ActiveEnemies.Add(this);
        }

        private void OnDisable() => ActiveEnemies.Remove(this);

        private void Start()
        {
            if (_playerStats == null)
            {
                _playerStats = FindFirstObjectByType<PlayerStats>();
                _playerTransform = _playerStats != null ? _playerStats.transform : null;
            }
            if (_maxHealth <= 0f)
            {
                _maxHealth = config != null ? config.maxHealth : 24f;
                _currentHealth = _maxHealth;
            }
        }

        private void Update()
        {
            if (State == EnemyState.Dead || Time.timeScale <= 0f || _playerTransform == null)
                return;

            if (_contactTimer > 0f) _contactTimer -= Time.deltaTime;
            UpdateHitFlash();

            if (MovementPaused)
                return;

            if (State == EnemyState.HitStun)
            {
                Vector3 p = transform.position + _knockbackVel * Time.deltaTime;
                p.y = ArenaGenerator.GetHeightAt(p.x, p.z);
                transform.position = p;
                _knockbackVel = Vector3.Lerp(_knockbackVel, Vector3.zero, 12f * Time.deltaTime);
                _hitStunTimer -= Time.deltaTime;
                if (_hitStunTimer <= 0f) State = EnemyState.Chase;
            }
            else if (State == EnemyState.Chase)
            {
                TickChase();
            }
        }

        private void TickChase()
        {
            float speed = config != null ? config.moveSpeed : 3.4f;
            float hitR = config != null ? config.hitRadius : 0.75f;
            float dmg = config != null ? config.contactDamage : 10f;
            float cd = config != null ? config.contactCooldown : 0.7f;

            Vector3 toPlayer = _playerTransform.position - transform.position;
            toPlayer.y = 0f;
            float dist = toPlayer.magnitude;
            Vector3 moveDir = dist > 0.01f ? toPlayer / dist : Vector3.zero;
            Vector3 finalDir = moveDir + ComputeSeparation() * 0.75f;
            finalDir.y = 0f;
            if (finalDir.sqrMagnitude > 0.001f) finalDir.Normalize();

            Vector3 nextPos = transform.position + finalDir * (speed * Time.deltaTime);
            float groundY = ArenaGenerator.GetHeightAt(nextPos.x, nextPos.z);

            // Procedural movement animation (slime hop/squash, humanoid march bob/sway)
            float wave = Time.time * (_isSlime ? 7.5f : isBoss ? 5.0f : 9.0f) + _animPhase;
            if (_isSlime)
            {
                float hop = Mathf.Abs(Mathf.Sin(wave));
                nextPos.y = groundY + hop * 0.30f;
                float stretchY = Mathf.Lerp(0.84f, 1.16f, hop);
                float squashXZ = Mathf.Lerp(1.12f, 0.90f, hop);
                transform.localScale = new Vector3(_baseScale.x * squashXZ, _baseScale.y * stretchY, _baseScale.z * squashXZ);
            }
            else
            {
                float bob = Mathf.Abs(Mathf.Sin(wave));
                nextPos.y = groundY + bob * (isBoss ? 0.14f : 0.09f);
                if (moveDir.sqrMagnitude > 0.01f)
                {
                    float sway = Mathf.Sin(wave) * (isBoss ? 4.5f : 7.5f);
                    Quaternion look = Quaternion.LookRotation(moveDir, Vector3.up) * Quaternion.Euler(0f, 0f, sway);
                    transform.rotation = Quaternion.Slerp(transform.rotation, look, 10f * Time.deltaTime);
                }
            }

            transform.position = nextPos;

            if (_isSlime && moveDir.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(moveDir, Vector3.up), 10f * Time.deltaTime);

            if (dist <= hitR + 0.45f && _contactTimer <= 0f && _playerStats != null && !_playerStats.IsDead)
            {
                _contactTimer = cd;
                _playerStats.TakeDamage(dmg);
            }
        }

        private Vector3 ComputeSeparation()
        {
            Vector3 sep = Vector3.zero;
            const float minDist = 1.05f;
            for (int i = 0; i < ActiveEnemies.Count; i++)
            {
                EnemyAI other = ActiveEnemies[i];
                if (other == null || other == this || other.IsDead) continue;
                Vector3 diff = transform.position - other.transform.position;
                diff.y = 0f;
                float sqr = diff.sqrMagnitude;
                if (sqr > 0.0001f && sqr < minDist * minDist)
                    sep += diff.normalized * (1f - Mathf.Sqrt(sqr) / minDist);
            }
            return sep;
        }

        public void TakeDamage(float amount, Vector3 knockbackImpulse)
        {
            if (State == EnemyState.Dead) return;
            _currentHealth = Mathf.Max(0f, _currentHealth - amount);
            _flashTimer = 0.11f;
            for (int i = 0; i < _renderers.Length; i++)
                if (_renderers[i] != null) _renderers[i].material.color = Color.white;

            GameEvents.RaiseEnemyHit(transform.position, _primaryColor);
            GameEvents.RaiseEnemyDamagedNumber(transform.position, amount, isBoss);

            if (isBoss)
                GameEvents.RaiseBossHealthChanged(_currentHealth, _maxHealth);

            if (_currentHealth <= 0f) { Die(); return; }

            float res = config != null ? Mathf.Clamp01(config.knockbackResistance) : 0f;
            _knockbackVel = knockbackImpulse * (1f - res);
            _hitStunTimer = isBoss ? 0.05f : 0.11f;
            State = EnemyState.HitStun;
        }

        private void UpdateHitFlash()
        {
            if (_flashTimer <= 0f) return;
            _flashTimer -= Time.deltaTime;
            if (_flashTimer <= 0f)
                for (int i = 0; i < _renderers.Length; i++)
                    if (_renderers[i] != null) _renderers[i].material.color = _originalColors[i];
        }

        private void Die()
        {
            State = EnemyState.Dead;
            _playerStats?.RegisterKill();
            GameEvents.RaiseEnemyDied(transform.position, _primaryColor);

            if (isBoss)
                GameEvents.RaiseBossDefeated();

            Vector3 p = transform.position;
            p.y = ArenaGenerator.GetHeightAt(p.x, p.z) + 0.45f;

            if (xpCrystalPrefab != null)
            {
                var xp = Instantiate(xpCrystalPrefab, p, Quaternion.identity).GetComponent<PickupItem>();
                xp?.Configure(PickupType.XpCrystal, config != null ? config.xpDropValue : 2);
            }
            if (coinPrefab != null && Random.value <= (config != null ? config.coinDropChance : 0.65f))
            {
                Vector3 off = new Vector3(Random.Range(-0.65f, 0.65f), 0f, Random.Range(-0.65f, 0.65f));
                Vector3 cp = p + off;
                cp.y = ArenaGenerator.GetHeightAt(cp.x, cp.z) + 0.42f;
                var c = Instantiate(coinPrefab, cp, Quaternion.identity).GetComponent<PickupItem>();
                c?.Configure(PickupType.GoldCoin, 1);
            }
            if (healPotionPrefab != null && Random.value <= (config != null ? config.healDropChance : 0.12f))
            {
                Vector3 off = new Vector3(Random.Range(-0.75f, 0.75f), 0f, Random.Range(-0.75f, 0.75f));
                Vector3 hpPos = p + off;
                hpPos.y = ArenaGenerator.GetHeightAt(hpPos.x, hpPos.z) + 0.45f;
                var h = Instantiate(healPotionPrefab, hpPos, Quaternion.identity).GetComponent<PickupItem>();
                h?.Configure(PickupType.HealPotion, 25);
            }
            Destroy(gameObject);
        }
    }
}
