using System;
using System.Collections.Generic;
using MiniBonk.Core;
using MiniBonk.Pickups;
using UnityEngine;

namespace MiniBonk.World
{
    public class ArenaGenerator : MonoBehaviour
    {
        public static ArenaGenerator Instance { get; private set; }

        [Serializable]
        private struct ElevationZone
        {
            public float cx;
            public float cz;
            public float halfX;
            public float halfZ;
            public float height;
        }

        [Header("Config & Materials")]
        [SerializeField] private PrototypeMetricsConfig metrics;
        [SerializeField] private Material grassMat;
        [SerializeField] private Material grassAltMat;
        [SerializeField] private Material stoneMat;
        [SerializeField] private Material slateMat;
        [SerializeField] private Material woodMat;
        [SerializeField] private Material foliageMat;
        [SerializeField] private GameObject chestPrefab;
        [SerializeField] private GameObject xpCrystalPrefab;

        [Header("Dynamic Generation Settings")]
        [SerializeField] private int elevationPlatforms = 6;
        [SerializeField] private int ruinClusters = 5;
        [SerializeField] private int treeCount = 14;
        [SerializeField] private int chestCount = 6;
        [SerializeField] private int baseChestCoinCost = 5;

        public int CurrentSeed { get; private set; }

        private readonly List<ElevationZone> _zones = new List<ElevationZone>();
        private static readonly HashSet<int> SessionUsedSeeds = new HashSet<int>();
        private const string PrefLastSeed = "MiniBonk_LastMapSeed";
        private Transform _dynamicRoot;

        public void Configure(
            PrototypeMetricsConfig cfg,
            Material grass,
            Material grassAlt,
            Material stone,
            Material slate,
            Material wood,
            Material foliage,
            GameObject chest,
            GameObject xp)
        {
            metrics = cfg;
            grassMat = grass;
            grassAltMat = grassAlt;
            stoneMat = stone;
            slateMat = slate;
            woodMat = wood;
            foliageMat = foliage;
            chestPrefab = chest;
            xpCrystalPrefab = xp;
        }

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public static float GetHeightAt(float x, float z)
        {
            return Instance != null ? Instance.GetGroundHeight(x, z) : 0f;
        }

        public float GetGroundHeight(float x, float z)
        {
            float h = 0f;
            for (int i = 0; i < _zones.Count; i++)
            {
                ElevationZone zInfo = _zones[i];
                if (Mathf.Abs(x - zInfo.cx) <= zInfo.halfX && Mathf.Abs(z - zInfo.cz) <= zInfo.halfZ)
                {
                    if (zInfo.height > h) h = zInfo.height;
                }
            }
            return h;
        }

        public void GenerateNewMap()
        {
            if (_dynamicRoot != null)
                Destroy(_dynamicRoot.gameObject);

            _zones.Clear();
            TreasureChest.ActiveChests.Clear();

            int seed = PickUniqueSeed();
            CurrentSeed = seed;
            System.Random rng = new System.Random(seed);

            _dynamicRoot = new GameObject($"DynamicArena_Seed_{seed}").transform;
            _dynamicRoot.SetParent(transform, false);

            float halfExtent = metrics != null ? metrics.arenaHalfExtent : 20f;
            float usable = halfExtent - 3.5f;

            // 1. Stepped low-poly elevation hills / plateaus (walkable with CharacterController stepOffset!)
            for (int i = 0; i < elevationPlatforms; i++)
            {
                float cx = Range(rng, -usable + 2f, usable - 2f);
                float cz = Range(rng, -usable + 2f, usable - 2f);

                // Keep spawn center flat and clear
                if (new Vector2(cx, cz).magnitude < 5.5f) continue;

                float width = Range(rng, 5.0f, 8.8f);
                float depth = Range(rng, 5.0f, 8.8f);
                float height = 0.42f; // easily walkable first tier

                CreatePlateau(cx, cz, width, depth, height, rng.NextDouble() > 0.45 ? grassAltMat : stoneMat);
                _zones.Add(new ElevationZone
                {
                    cx = cx,
                    cz = cz,
                    halfX = width * 0.5f,
                    halfZ = depth * 0.5f,
                    height = height
                });

                // Optional second higher tier for visual depth (still climbable!)
                if (rng.NextDouble() > 0.45)
                {
                    float topW = width * 0.58f;
                    float topD = depth * 0.58f;
                    float topH = height + 0.42f;
                    CreatePlateau(cx, cz, topW, topD, topH, stoneMat);
                    _zones.Add(new ElevationZone
                    {
                        cx = cx,
                        cz = cz,
                        halfX = topW * 0.5f,
                        halfZ = topD * 0.5f,
                        height = topH
                    });
                }
            }

            // 2. Stylized grass/moss decorative flat tiles for terrain variation
            for (int i = 0; i < 12; i++)
            {
                float x = Range(rng, -halfExtent + 2f, halfExtent - 2f);
                float z = Range(rng, -halfExtent + 2f, halfExtent - 2f);
                float y = GetGroundHeight(x, z);
                GameObject patch = GameObject.CreatePrimitive(PrimitiveType.Cube);
                patch.name = $"MossPatch_{i + 1}";
                patch.transform.SetParent(_dynamicRoot, false);
                patch.transform.position = new Vector3(x, y + 0.015f, z);
                patch.transform.localScale = new Vector3(Range(rng, 1.8f, 3.6f), 0.03f, Range(rng, 1.8f, 3.6f));
                patch.transform.rotation = Quaternion.Euler(0f, Range(rng, 0f, 360f), 0f);
                patch.GetComponent<MeshRenderer>().sharedMaterial = grassAltMat != null ? grassAltMat : grassMat;
                Destroy(patch.GetComponent<Collider>());
            }

            // 3. Decorative ruin pillars & rocks around outer ring
            for (int i = 0; i < ruinClusters; i++)
            {
                float angle = (float)rng.NextDouble() * Mathf.PI * 2f;
                float dist = Range(rng, 8.5f, usable);
                float x = Mathf.Cos(angle) * dist;
                float z = Mathf.Sin(angle) * dist;
                float y = GetGroundHeight(x, z);
                CreateRuinCluster(new Vector3(x, y, z), rng);
            }

            // 4. Low-poly trees around perimeter & corners
            for (int i = 0; i < treeCount; i++)
            {
                float angle = (float)rng.NextDouble() * Mathf.PI * 2f;
                float dist = Range(rng, halfExtent + 1.8f, halfExtent + 5.5f);
                float x = Mathf.Cos(angle) * dist;
                float z = Mathf.Sin(angle) * dist;
                CreateTree(new Vector3(x, 0f, z), Range(rng, 0.85f, 1.35f));
            }

            // 5. Coin-unlocked XP Treasure Chests scattered around the map
            if (chestPrefab != null)
            {
                for (int i = 0; i < chestCount; i++)
                {
                    float angle = (Mathf.PI * 2f / chestCount) * i + Range(rng, -0.3f, 0.3f);
                    float dist = Range(rng, 6.5f, usable - 0.5f);
                    float x = Mathf.Cos(angle) * dist;
                    float z = Mathf.Sin(angle) * dist;
                    float y = GetGroundHeight(x, z);

                    GameObject chestGo = Instantiate(chestPrefab, new Vector3(x, y, z), Quaternion.Euler(0f, Range(rng, 0f, 360f), 0f), _dynamicRoot);
                    TreasureChest tc = chestGo.GetComponent<TreasureChest>();
                    if (tc != null)
                        tc.Configure(baseChestCoinCost + (i % 3) * 2, xpCrystalPrefab, 6);
                }
            }

            Debug.Log($"[MiniBonk] Generated unique arena layout. Seed: {seed}");
        }

        private void CreatePlateau(float cx, float cz, float width, float depth, float totalHeight, Material mat)
        {
            GameObject p = GameObject.CreatePrimitive(PrimitiveType.Cube);
            p.name = "ElevationPlateau";
            p.transform.SetParent(_dynamicRoot, false);
            p.transform.position = new Vector3(cx, totalHeight * 0.5f, cz);
            p.transform.localScale = new Vector3(width, totalHeight, depth);
            p.GetComponent<MeshRenderer>().sharedMaterial = mat != null ? mat : stoneMat;
        }

        private void CreateRuinCluster(Vector3 basePos, System.Random rng)
        {
            GameObject cluster = new GameObject("RuinCluster");
            cluster.transform.SetParent(_dynamicRoot, false);
            cluster.transform.position = basePos;

            float h = Range(rng, 1.2f, 2.6f);
            GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pillar.transform.SetParent(cluster.transform, false);
            pillar.transform.localPosition = new Vector3(0f, h * 0.5f, 0f);
            pillar.transform.localScale = new Vector3(0.95f, h, 0.95f);
            pillar.GetComponent<MeshRenderer>().sharedMaterial = stoneMat;

            GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rock.transform.SetParent(cluster.transform, false);
            rock.transform.localPosition = new Vector3(0.95f, 0.3f, 0.45f);
            rock.transform.localScale = new Vector3(0.85f, 0.6f, 0.75f);
            rock.transform.localRotation = Quaternion.Euler(8f, Range(rng, 0f, 90f), -6f);
            rock.GetComponent<MeshRenderer>().sharedMaterial = slateMat != null ? slateMat : stoneMat;
            Destroy(rock.GetComponent<Collider>());
        }

        private void CreateTree(Vector3 pos, float scale)
        {
            GameObject tree = new GameObject("LowPolyTree");
            tree.transform.SetParent(_dynamicRoot, false);
            tree.transform.position = pos;
            tree.transform.localScale = Vector3.one * scale;

            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cube);
            trunk.transform.SetParent(tree.transform, false);
            trunk.transform.localPosition = new Vector3(0f, 1.1f, 0f);
            trunk.transform.localScale = new Vector3(0.65f, 2.2f, 0.65f);
            trunk.GetComponent<MeshRenderer>().sharedMaterial = woodMat;
            Destroy(trunk.GetComponent<Collider>());

            GameObject crown1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crown1.transform.SetParent(tree.transform, false);
            crown1.transform.localPosition = new Vector3(0f, 2.6f, 0f);
            crown1.transform.localScale = new Vector3(2.4f, 1.25f, 2.4f);
            crown1.GetComponent<MeshRenderer>().sharedMaterial = foliageMat;
            Destroy(crown1.GetComponent<Collider>());

            GameObject crown2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crown2.transform.SetParent(tree.transform, false);
            crown2.transform.localPosition = new Vector3(0f, 3.55f, 0f);
            crown2.transform.localScale = new Vector3(1.55f, 1.0f, 1.55f);
            crown2.GetComponent<MeshRenderer>().sharedMaterial = grassAltMat != null ? grassAltMat : foliageMat;
            Destroy(crown2.GetComponent<Collider>());
        }

        private static int PickUniqueSeed()
        {
            int lastSaved = PlayerPrefs.GetInt(PrefLastSeed, 0);
            int seed = Environment.TickCount ^ Guid.NewGuid().GetHashCode();
            for (int tries = 0; tries < 25; tries++)
            {
                seed = Math.Abs(seed + tries * 7919);
                if (seed != 0 && seed != lastSaved && !SessionUsedSeeds.Contains(seed))
                    break;
            }
            SessionUsedSeeds.Add(seed);
            PlayerPrefs.SetInt(PrefLastSeed, seed);
            PlayerPrefs.Save();
            return seed;
        }

        private static float Range(System.Random rng, float min, float max)
        {
            return (float)(min + rng.NextDouble() * (max - min));
        }
    }
}
