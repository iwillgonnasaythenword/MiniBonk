using MiniBonk.Core;
using MiniBonk.Player;
using MiniBonk.World;
using UnityEngine;

namespace MiniBonk.Enemies
{
    [RequireComponent(typeof(EnemyAI))]
    public class BossController : MonoBehaviour
    {
        [Header("Telegraphed AoE Slam")]
        [SerializeField] private float attackCooldown = 4.5f;
        [SerializeField] private float telegraphDuration = 1.4f;
        [SerializeField] private float aoeRadius = 5.2f;
        [SerializeField] private float aoeDamage = 26f;
        [SerializeField] private float triggerDistance = 7.5f;

        private EnemyAI _enemyAI;
        private PlayerStats _playerStats;
        private float _cooldownTimer = 2.5f;
        private float _telegraphTimer;
        private bool _isTelegraphing;

        private GameObject _ringObj;
        private Material _ringMat;
        private Vector3 _lockedCenter;

        private void Awake()
        {
            _enemyAI = GetComponent<EnemyAI>();
        }

        private void Start()
        {
            _playerStats = FindFirstObjectByType<PlayerStats>();
            CreateTelegraphRing();
        }

        private void Update()
        {
            if (_enemyAI == null || _enemyAI.IsDead || Time.timeScale <= 0f || _playerStats == null || _playerStats.IsDead)
            {
                if (_ringObj != null && _ringObj.activeSelf) _ringObj.SetActive(false);
                return;
            }

            if (_isTelegraphing)
            {
                _telegraphTimer -= Time.deltaTime;
                float t = Mathf.Clamp01(1f - _telegraphTimer / telegraphDuration);

                if (_ringObj != null)
                {
                    float scale = Mathf.Lerp(aoeRadius * 0.4f, aoeRadius * 2f, t);
                    float gy = ArenaGenerator.GetHeightAt(_lockedCenter.x, _lockedCenter.z);
                    _ringObj.transform.position = new Vector3(_lockedCenter.x, gy + 0.08f, _lockedCenter.z);
                    _ringObj.transform.localScale = new Vector3(scale, 0.03f, scale);
                    if (_ringMat != null)
                        _ringMat.color = Color.Lerp(new Color(1f, 0.45f, 0.1f, 0.55f), new Color(1f, 0.12f, 0.12f, 0.9f), t);
                }

                if (_telegraphTimer <= 0f)
                {
                    ExecuteAoESlam();
                }
                return;
            }

            _cooldownTimer -= Time.deltaTime;
            float dist = Vector3.Distance(
                new Vector3(transform.position.x, 0f, transform.position.z),
                new Vector3(_playerStats.transform.position.x, 0f, _playerStats.transform.position.z));

            if (_cooldownTimer <= 0f && dist <= triggerDistance)
            {
                StartTelegraph();
            }
        }

        private void StartTelegraph()
        {
            _isTelegraphing = true;
            _telegraphTimer = telegraphDuration;
            _enemyAI.MovementPaused = true;
            _lockedCenter = new Vector3(transform.position.x, 0f, transform.position.z);
            if (_ringObj != null) _ringObj.SetActive(true);
        }

        private void ExecuteAoESlam()
        {
            _isTelegraphing = false;
            _enemyAI.MovementPaused = false;
            _cooldownTimer = attackCooldown;
            if (_ringObj != null) _ringObj.SetActive(false);

            float gy = ArenaGenerator.GetHeightAt(_lockedCenter.x, _lockedCenter.z);
            GameEvents.RaiseBossAoESlam(new Vector3(_lockedCenter.x, gy, _lockedCenter.z), aoeRadius);
            GameEvents.RaiseCameraShake(0.45f);

            if (_playerStats != null && !_playerStats.IsDead)
            {
                Vector3 p = _playerStats.transform.position;
                float dist = Vector2.Distance(new Vector2(p.x, p.z), new Vector2(_lockedCenter.x, _lockedCenter.z));
                if (dist <= aoeRadius)
                {
                    _playerStats.TakeDamage(aoeDamage);
                }
            }
        }

        private void CreateTelegraphRing()
        {
            _ringObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            _ringObj.name = "Boss_AoE_Telegraph";
            Destroy(_ringObj.GetComponent<Collider>());

            Shader sh = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color") ?? Shader.Find("Standard");
            _ringMat = new Material(sh);
            _ringMat.color = new Color(1f, 0.25f, 0.15f, 0.65f);
            var mr = _ringObj.GetComponent<MeshRenderer>();
            mr.sharedMaterial = _ringMat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            _ringObj.SetActive(false);
        }

        private void OnDestroy()
        {
            if (_ringObj != null) Destroy(_ringObj);
            if (_ringMat != null) Destroy(_ringMat);
        }
    }
}
