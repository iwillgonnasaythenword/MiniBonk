using System.Collections.Generic;
using MiniBonk.Core;
using MiniBonk.Enemies;
using UnityEngine;

namespace MiniBonk.Player
{
    [RequireComponent(typeof(PlayerStats))]
    public class PlayerWeaponSystem : MonoBehaviour
    {
        [SerializeField] private Material slashMaterial;
        [SerializeField] private Material orbMaterial;

        private PlayerStats _stats;
        private PlayerController _controller;
        private float _slashTimer;
        private float _orbitAngle;
        private readonly List<Transform> _orbitOrbs = new List<Transform>();
        private readonly Dictionary<EnemyAI, float> _orbHitCooldowns = new Dictionary<EnemyAI, float>();
        private GameObject _slashVisualObj;
        private float _slashVisualTimer;
        private const float SlashVisualDuration = 0.22f;

        private void Awake()
        {
            _stats = GetComponent<PlayerStats>();
            _controller = GetComponent<PlayerController>();
        }

        public void SetMaterials(Material slashMat, Material orbMat)
        {
            slashMaterial = slashMat;
            orbMaterial = orbMat;
        }

        private void Start()
        {
            EnsureSlashVisual();
            SyncOrbitOrbCount();
        }

        private void Update()
        {
            if (_stats.IsDead || Time.timeScale <= 0f)
                return;

            PrototypeMetricsConfig m = _stats.Metrics;
            float cooldown = (m != null ? m.meleeCooldown : 0.95f) / Mathf.Max(0.25f, _stats.AttackSpeedMultiplier);

            _slashTimer += Time.deltaTime;
            if (_slashTimer >= cooldown)
            {
                _slashTimer = 0f;
                PerformCrescentSlash();
            }

            UpdateSlashVisual();
            SyncOrbitOrbCount();
            UpdateOrbitOrbs();
        }

        private void PerformCrescentSlash()
        {
            PrototypeMetricsConfig m = _stats.Metrics;
            float radius = (m != null ? m.meleeSlashRadius : 3.2f) * _stats.SlashRadiusMultiplier;
            float arcAngle = m != null ? m.meleeSlashAngle : 155f;
            float damage = (m != null ? m.baseSwordDamage : 18f) * _stats.DamageMultiplier;

            Vector3 forward = FindBestAttackDirection(radius * 1.4f);
            float halfCos = Mathf.Cos(arcAngle * 0.5f * Mathf.Deg2Rad);

            GameEvents.RaiseSwordSlash();

            List<EnemyAI> snapshot = new List<EnemyAI>(EnemyAI.ActiveEnemies);
            bool hitAny = false;
            foreach (EnemyAI enemy in snapshot)
            {
                if (enemy == null || enemy.IsDead) continue;
                Vector3 toEnemy = enemy.transform.position - transform.position;
                toEnemy.y = 0f;
                float dist = toEnemy.magnitude;
                if (dist > radius) continue;

                Vector3 dir = dist > 0.001f ? toEnemy / dist : forward;
                if (dist < 1.15f || Vector3.Dot(forward, dir) >= halfCos)
                {
                    enemy.TakeDamage(damage, dir * 5.5f);
                    hitAny = true;
                }
            }

            ShowSlashVisual(forward, radius);
            if (hitAny) GameEvents.RaiseCameraShake(0.08f);
        }

        private Vector3 FindBestAttackDirection(float searchRadius)
        {
            EnemyAI closest = null;
            float bestSqr = searchRadius * searchRadius;
            for (int i = 0; i < EnemyAI.ActiveEnemies.Count; i++)
            {
                EnemyAI e = EnemyAI.ActiveEnemies[i];
                if (e == null || e.IsDead) continue;
                Vector3 d = e.transform.position - transform.position;
                d.y = 0f;
                if (d.sqrMagnitude < bestSqr) { bestSqr = d.sqrMagnitude; closest = e; }
            }
            if (closest != null)
            {
                Vector3 dir = closest.transform.position - transform.position;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.001f) return dir.normalized;
            }
            return _controller != null ? _controller.FacingDirection : transform.forward;
        }

        private void EnsureSlashVisual()
        {
            if (_slashVisualObj != null) return;
            _slashVisualObj = new GameObject("SlashCrescentVisual");
            _slashVisualObj.transform.SetParent(transform, false);
            var mf = _slashVisualObj.AddComponent<MeshFilter>();
            var mr = _slashVisualObj.AddComponent<MeshRenderer>();
            mf.sharedMesh = BuildCrescentMesh(155f, 0.58f, 1f, 20);
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            mr.sharedMaterial = slashMaterial != null ? slashMaterial : CreateFallbackMat(new Color(0.15f, 0.92f, 1f));
            _slashVisualObj.SetActive(false);
        }

        private void ShowSlashVisual(Vector3 direction, float radius)
        {
            EnsureSlashVisual();
            _slashVisualObj.transform.position = transform.position + Vector3.up * 0.75f;
            _slashVisualObj.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
            _slashVisualObj.transform.localScale = new Vector3(radius, 1f, radius);
            _slashVisualObj.SetActive(true);
            _slashVisualTimer = SlashVisualDuration;
        }

        private void UpdateSlashVisual()
        {
            if (_slashVisualObj == null || !_slashVisualObj.activeSelf) return;
            _slashVisualTimer -= Time.deltaTime;
            if (_slashVisualTimer <= 0f) { _slashVisualObj.SetActive(false); return; }
            float t = 1f - (_slashVisualTimer / SlashVisualDuration);
            PrototypeMetricsConfig m = _stats.Metrics;
            float r = (m != null ? m.meleeSlashRadius : 3.2f) * _stats.SlashRadiusMultiplier * Mathf.Lerp(0.85f, 1.08f, t);
            _slashVisualObj.transform.localScale = new Vector3(r, 1f, r);
        }

        private void SyncOrbitOrbCount()
        {
            int target = _stats.OrbitOrbCount;
            while (_orbitOrbs.Count < target)
            {
                GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                orb.name = $"OrbitOrb_{_orbitOrbs.Count + 1}";
                Destroy(orb.GetComponent<Collider>());
                orb.transform.localScale = Vector3.one * 0.48f;
                var mr = orb.GetComponent<MeshRenderer>();
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.sharedMaterial = orbMaterial != null ? orbMaterial : CreateFallbackMat(new Color(0.15f, 0.95f, 0.85f));
                _orbitOrbs.Add(orb.transform);
            }
            while (_orbitOrbs.Count > target)
            {
                Transform last = _orbitOrbs[_orbitOrbs.Count - 1];
                _orbitOrbs.RemoveAt(_orbitOrbs.Count - 1);
                if (last != null) Destroy(last.gameObject);
            }
        }

        private void UpdateOrbitOrbs()
        {
            if (_orbitOrbs.Count == 0) return;
            PrototypeMetricsConfig m = _stats.Metrics;
            float orbitR = m != null ? m.orbitOrbRadius : 2.4f;
            float speed = (m != null ? m.orbitAngularSpeed : 210f) * _stats.AttackSpeedMultiplier;
            float dmg = (m != null ? m.baseOrbDamage : 12f) * _stats.DamageMultiplier;
            _orbitAngle = (_orbitAngle + speed * Time.deltaTime) % 360f;
            float now = Time.time;

            for (int i = 0; i < _orbitOrbs.Count; i++)
            {
                Transform orb = _orbitOrbs[i];
                if (orb == null) continue;
                float rad = (_orbitAngle + (360f / _orbitOrbs.Count) * i) * Mathf.Deg2Rad;
                Vector3 pos = transform.position + new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad)) * orbitR;
                pos.y = 0.85f;
                orb.position = pos;

                for (int eIdx = EnemyAI.ActiveEnemies.Count - 1; eIdx >= 0; eIdx--)
                {
                    EnemyAI e = EnemyAI.ActiveEnemies[eIdx];
                    if (e == null || e.IsDead) continue;
                    Vector3 diff = e.transform.position - pos;
                    diff.y = 0f;
                    if (diff.sqrMagnitude <= 0.72f && (!_orbHitCooldowns.TryGetValue(e, out float ready) || now >= ready))
                    {
                        _orbHitCooldowns[e] = now + 0.45f;
                        Vector3 kb = e.transform.position - transform.position;
                        kb.y = 0f;
                        e.TakeDamage(dmg, kb.normalized * 2.5f);
                    }
                }
            }
        }

        private static Material CreateFallbackMat(Color c)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Standard");
            Material mat = new Material(sh);
            mat.color = c;
            return mat;
        }

        private void OnDestroy()
        {
            foreach (Transform t in _orbitOrbs) if (t != null) Destroy(t.gameObject);
            _orbitOrbs.Clear();
        }

        private static Mesh BuildCrescentMesh(float arcDeg, float innerRatio, float outerR, int segs)
        {
            Mesh mesh = new Mesh();
            Vector3[] verts = new Vector3[(segs + 1) * 2];
            int[] tris = new int[segs * 6];
            float halfArc = arcDeg * 0.5f * Mathf.Deg2Rad;
            for (int i = 0; i <= segs; i++)
            {
                float t = (float)i / segs;
                float a = Mathf.Lerp(-halfArc, halfArc, t);
                float inR = Mathf.Lerp(outerR * 0.96f, outerR * innerRatio, Mathf.Sin(t * Mathf.PI));
                verts[i * 2] = new Vector3(Mathf.Sin(a) * inR, 0f, Mathf.Cos(a) * inR);
                verts[i * 2 + 1] = new Vector3(Mathf.Sin(a) * outerR, 0f, Mathf.Cos(a) * outerR);
            }
            for (int i = 0; i < segs; i++)
            {
                int b = i * 2, ti = i * 6;
                tris[ti] = b; tris[ti + 1] = b + 1; tris[ti + 2] = b + 2;
                tris[ti + 3] = b + 2; tris[ti + 4] = b + 1; tris[ti + 5] = b + 3;
            }
            mesh.vertices = verts; mesh.triangles = tris; mesh.RecalculateNormals();
            return mesh;
        }
    }
}
