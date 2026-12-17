using System.IO;
using MiniBonk.Enemies;
using MiniBonk.Pickups;
using UnityEditor;
using UnityEngine;

namespace MiniBonk.EditorTools
{
    public static class MiniBonkBuilderAssets
    {
        public static void EnsureFolderStructure()
        {
            string[] folders = { "Assets/Materials", "Assets/Prefabs", "Assets/Settings", "Assets/Scenes", "Assets/Docs" };
            foreach (var f in folders)
            {
                if (!Directory.Exists(f)) Directory.CreateDirectory(f);
            }
        }

        public static Material CreateOrLoadMaterial(string path, Shader shader, Color color)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                mat.color = color;
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = shader;
                mat.color = color;
                EditorUtility.SetDirty(mat);
            }
            return mat;
        }

        public static EnemyTypeConfig CreateOrLoadEnemyConfig(
            string path, string name, float hp, float speed, float dmg, float cd, float radius, float kbRes, int xp, float coinChance, float healChance)
        {
            EnemyTypeConfig cfg = AssetDatabase.LoadAssetAtPath<EnemyTypeConfig>(path);
            if (cfg == null)
            {
                cfg = ScriptableObject.CreateInstance<EnemyTypeConfig>();
                AssetDatabase.CreateAsset(cfg, path);
            }
            cfg.enemyName = name;
            cfg.maxHealth = hp;
            cfg.moveSpeed = speed;
            cfg.contactDamage = dmg;
            cfg.contactCooldown = cd;
            cfg.hitRadius = radius;
            cfg.knockbackResistance = kbRes;
            cfg.xpDropValue = xp;
            cfg.coinDropChance = coinChance;
            cfg.healDropChance = healChance;
            EditorUtility.SetDirty(cfg);
            return cfg;
        }

        public static GameObject CreateOrSavePickupPrefab(string path, PickupType type, Material mat)
        {
            GameObject temp = GameObject.CreatePrimitive(type == PickupType.GoldCoin ? PrimitiveType.Cylinder : PrimitiveType.Sphere);
            temp.name = type.ToString();
            temp.transform.localScale = type == PickupType.GoldCoin ? new Vector3(0.45f, 0.08f, 0.45f) : new Vector3(0.45f, 0.45f, 0.45f);
            temp.GetComponent<MeshRenderer>().sharedMaterial = mat;

            Collider col = temp.GetComponent<Collider>();
            if (col != null) col.isTrigger = true;

            PickupItem item = temp.AddComponent<PickupItem>();
            item.Configure(type, type == PickupType.XpCrystal ? 2 : type == PickupType.GoldCoin ? 1 : 20);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temp, path);
            Object.DestroyImmediate(temp);
            return prefab;
        }

        public static GameObject CreateOrSaveEnemyPrefab(
            string path, PrimitiveType shape, Vector3 scale, Material mat, EnemyTypeConfig cfg, GameObject xp, GameObject coin, GameObject heal)
        {
            GameObject temp = GameObject.CreatePrimitive(shape);
            temp.name = cfg.enemyName;
            temp.transform.localScale = scale;
            temp.GetComponent<MeshRenderer>().sharedMaterial = mat;

            Collider col = temp.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
            CapsuleCollider cc = temp.AddComponent<CapsuleCollider>();
            cc.height = 1.6f;
            cc.radius = 0.45f;
            cc.center = Vector3.zero;

            EnemyAI ai = temp.AddComponent<EnemyAI>();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(temp, path);
            Object.DestroyImmediate(temp);
            return prefab;
        }
    }
}
