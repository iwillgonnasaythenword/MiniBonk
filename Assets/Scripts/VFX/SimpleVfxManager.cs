using System.Collections.Generic;
using MiniBonk.Core;
using UnityEngine;

namespace MiniBonk.VFX
{
    public class SimpleVfxManager : MonoBehaviour
    {
        private class FloatingNumber
        {
            public Transform transform;
            public TextMesh mesh;
            public Color baseColor;
            public float elapsed;
            public float duration;
            public float speedY;
        }

        private Material _particleMat;
        private readonly List<FloatingNumber> _floatingNumbers = new List<FloatingNumber>();
        private Camera _mainCam;

        private void Awake()
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Particles/Standard Unlit") ?? Shader.Find("Standard");
            _particleMat = new Material(sh);
            _particleMat.color = Color.white;
        }

        private void Start()
        {
            _mainCam = Camera.main;
        }

        private void OnEnable()
        {
            GameEvents.OnEnemyHitVfx += HandleEnemyHit;
            GameEvents.OnEnemyDamagedNumber += HandleDamageNumber;
            GameEvents.OnEnemyDiedVfx += HandleEnemyDied;
            GameEvents.OnPickupCollected += HandlePickup;
            GameEvents.OnBossAoESlam += HandleBossSlam;
            GameEvents.OnLevelUpChoicesReady += HandleLevelUp;
        }

        private void OnDisable()
        {
            GameEvents.OnEnemyHitVfx -= HandleEnemyHit;
            GameEvents.OnEnemyDamagedNumber -= HandleDamageNumber;
            GameEvents.OnEnemyDiedVfx -= HandleEnemyDied;
            GameEvents.OnPickupCollected -= HandlePickup;
            GameEvents.OnBossAoESlam -= HandleBossSlam;
            GameEvents.OnLevelUpChoicesReady -= HandleLevelUp;
        }

        private void Update()
        {
            if (_mainCam == null) _mainCam = Camera.main;
            float dt = Time.deltaTime;
            for (int i = _floatingNumbers.Count - 1; i >= 0; i--)
            {
                FloatingNumber fn = _floatingNumbers[i];
                if (fn.transform == null) { _floatingNumbers.RemoveAt(i); continue; }

                fn.elapsed += dt;
                float t = fn.elapsed / fn.duration;
                if (t >= 1f)
                {
                    Destroy(fn.transform.gameObject);
                    _floatingNumbers.RemoveAt(i);
                    continue;
                }

                fn.transform.position += Vector3.up * (fn.speedY * (1f - t * 0.5f) * dt);
                if (_mainCam != null)
                    fn.transform.rotation = _mainCam.transform.rotation;

                Color c = fn.baseColor;
                c.a = 1f - t * t;
                fn.mesh.color = c;
            }
        }

        private void HandleEnemyHit(Vector3 pos, Color color) => SpawnBurst(pos + Vector3.up * 0.6f, color, 6, 3.8f, 0.16f, 0.28f);
        private void HandleEnemyDied(Vector3 pos, Color color) => SpawnBurst(pos + Vector3.up * 0.6f, color, 16, 6.2f, 0.24f, 0.45f);
        private void HandlePickup(Vector3 pos, Color color, int _) => SpawnBurst(pos, color, 8, 3.2f, 0.14f, 0.30f);

        private void HandleDamageNumber(Vector3 pos, float amount, bool isBoss)
        {
            GameObject go = new GameObject("DmgNum");
            Vector3 offset = new Vector3(Random.Range(-0.35f, 0.35f), isBoss ? 2.5f : 1.45f, Random.Range(-0.25f, 0.25f));
            go.transform.position = pos + offset;
            if (_mainCam != null) go.transform.rotation = _mainCam.transform.rotation;

            TextMesh tm = go.AddComponent<TextMesh>();
            tm.text = Mathf.RoundToInt(amount).ToString();
            tm.fontSize = isBoss ? 48 : 38;
            tm.characterSize = isBoss ? 0.14f : 0.11f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.fontStyle = FontStyle.Bold;
            Color col = isBoss ? new Color(1f, 0.45f, 0.2f, 1f) : new Color(1f, 0.94f, 0.35f, 1f);
            tm.color = col;

            _floatingNumbers.Add(new FloatingNumber
            {
                transform = go.transform,
                mesh = tm,
                baseColor = col,
                elapsed = 0f,
                duration = 0.65f,
                speedY = isBoss ? 2.4f : 1.9f
            });
        }

        private void HandleBossSlam(Vector3 pos, float radius)
        {
            SpawnBurst(pos + Vector3.up * 0.15f, new Color(1f, 0.33f, 0.2f), 28, radius * 1.9f, 0.38f, 0.55f);
        }

        private void HandleLevelUp(IReadOnlyList<UpgradeOption> _)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                SpawnBurst(player.transform.position + Vector3.up * 0.9f, new Color(0.08f, 0.88f, 1f), 24, 5.5f, 0.22f, 0.65f);
        }

        private void SpawnBurst(Vector3 position, Color color, int count, float speed, float size, float lifetime)
        {
            GameObject go = new GameObject("VFX_Burst");
            go.transform.position = position;

            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = lifetime;
            main.loop = false;
            main.startLifetime = lifetime;
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.4f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.55f, size);
            main.startColor = color;
            main.gravityModifier = 0.6f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.playOnAwake = false;

            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.25f;

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.material = _particleMat;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            ps.Play();
            Destroy(go, lifetime + 0.35f);
        }
    }
}
