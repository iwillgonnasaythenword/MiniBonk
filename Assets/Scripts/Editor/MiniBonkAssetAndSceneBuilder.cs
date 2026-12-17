using System.IO;
using MiniBonk.Audio;
using MiniBonk.CameraSystem;
using MiniBonk.Core;
using MiniBonk.Enemies;
using MiniBonk.Pickups;
using MiniBonk.Player;
using MiniBonk.UI;
using MiniBonk.Validation;
using MiniBonk.VFX;
using MiniBonk.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MiniBonk.EditorTools
{
    public static class MiniBonkAssetAndSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/SampleScene.unity";
        private const string MetricsPath = "Assets/Settings/PrototypeMetricsConfig.asset";

        [MenuItem("Tools/MiniBonk/Build Complete Demo Scene")]
        public static void BuildCompleteDemoScene()
        {
            MiniBonkBuilderAssets.EnsureFolderStructure();

            Shader litShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Shader unlitShader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color") ?? litShader;

            // Stylized palette matching Moodboard
            Material matGrass = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_ArenaGrass.mat", litShader, Hex("#4E9A41"));
            Material matGrassAlt = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_ArenaGrassAlt.mat", litShader, Hex("#3C8D4A"));
            Material matGrassRing = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_ArenaRing.mat", litShader, Hex("#CBD5E1"));
            Material matStone = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_RuinStone.mat", litShader, Hex("#8D949E"));
            Material matSlate = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_DarkSlate.mat", litShader, Hex("#22303F"));
            Material matWood = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_Wood.mat", litShader, Hex("#8A5636"));
            Material matFoliage = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_TreeFoliage.mat", litShader, Hex("#23865B"));

            Material matHeroArmor = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_HeroBody.mat", litShader, Hex("#17324F"));
            Material matHeroHair = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_HeroHair.mat", litShader, Hex("#5C3A21"));
            Material matHeroSkin = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_HeroSkin.mat", litShader, Hex("#F5CBA7"));
            Material matHeroScarf = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_HeroScarf.mat", litShader, Hex("#FF5436"));
            Material matSword = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_Sword.mat", litShader, Hex("#E2E8F0"));
            Material matEyeDark = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_EyeDark.mat", unlitShader, Hex("#0F172A"));

            Material matSlime = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_Slime.mat", litShader, Hex("#52C44B"));
            Material matSlimeCap = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_SlimeCap.mat", litShader, Hex("#2F855A"));
            Material matSlimeEye = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_SlimeEye.mat", unlitShader, Hex("#FDE047"));
            Material matSkeleton = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_Skeleton.mat", litShader, Hex("#E2E8F0"));
            Material matGolem = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_Golem.mat", litShader, Hex("#94A3B8"));
            Material matGolemEye = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_GolemEye.mat", unlitShader, Hex("#38BDF8"));
            Material matBoss = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_Boss.mat", litShader, Hex("#1E293B"));
            Material matBossAccent = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_BossAccent.mat", unlitShader, Hex("#FF3B30"));

            Material matXp = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_XpCrystal.mat", unlitShader, Hex("#14E0FF"));
            Material matCoin = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_GoldCoin.mat", unlitShader, Hex("#FFC82C"));
            Material matHealWhite = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_HealBoxWhite.mat", litShader, Hex("#F8FAFC"));
            Material matHealGreen = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_HealBoxGreen.mat", unlitShader, Hex("#22C55E"));
            Material matSlash = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_SlashCyan.mat", unlitShader, Hex("#14E0FF"));
            Material matOrb = MiniBonkBuilderAssets.CreateOrLoadMaterial("Assets/Materials/Mat_OrbitOrb.mat", unlitShader, Hex("#00BFD4"));

            PrototypeMetricsConfig metrics = CreateOrLoadMetricsConfig(MetricsPath);

            // Enemy configs (higher coin & HP-box drop rates!)
            EnemyTypeConfig slimeCfg = MiniBonkBuilderAssets.CreateOrLoadEnemyConfig(
                "Assets/Settings/Enemy_MossSlime.asset", "Moss Slime", 20f, 3.4f, 8f, 0.75f, 0.65f, 0.0f, 2, 0.65f, 0.10f);
            EnemyTypeConfig skeletonCfg = MiniBonkBuilderAssets.CreateOrLoadEnemyConfig(
                "Assets/Settings/Enemy_Skeleton.asset", "Skeleton", 28f, 4.35f, 11f, 0.65f, 0.70f, 0.15f, 3, 0.75f, 0.12f);
            EnemyTypeConfig golemCfg = MiniBonkBuilderAssets.CreateOrLoadEnemyConfig(
                "Assets/Settings/Enemy_StoneGolem.asset", "Stone Golem", 65f, 2.3f, 15f, 0.90f, 0.85f, 0.6f, 5, 0.90f, 0.16f);
            EnemyTypeConfig eliteCfg = MiniBonkBuilderAssets.CreateOrLoadEnemyConfig(
                "Assets/Settings/Enemy_EliteGolem.asset", "Elite Moss Golem", 150f, 2.6f, 20f, 0.85f, 1.05f, 0.8f, 10, 1.0f, 0.40f);
            EnemyTypeConfig bossCfg = MiniBonkBuilderAssets.CreateOrLoadEnemyConfig(
                "Assets/Settings/Enemy_ArenaBoss.asset", "Arena Warden", 340f, 2.4f, 22f, 0.85f, 1.35f, 0.92f, 25, 1.0f, 0.60f);

            // Stylized Pickups & Chest Prefabs
            GameObject xpPrefab = CreateOrSaveXpCrystalPrefab("Assets/Prefabs/XpCrystal.prefab", matXp);
            GameObject coinPrefab = CreateOrSaveCoinPrefab("Assets/Prefabs/GoldCoin.prefab", matCoin);
            GameObject healBoxPrefab = CreateOrSaveHealBoxPrefab("Assets/Prefabs/HealPotion.prefab", matHealWhite, matHealGreen);
            GameObject chestPrefab = CreateOrSaveTreasureChestPrefab("Assets/Prefabs/TreasureChest.prefab", matWood, matCoin, matEyeDark);

            // Stylized Low-Poly Enemy & Boss Prefabs
            GameObject slimePrefab = CreateOrSaveSlimePrefab("Assets/Prefabs/Enemy_Slime.prefab", matSlime, matSlimeCap, matSlimeEye);
            GameObject skeletonPrefab = CreateOrSaveSkeletonPrefab("Assets/Prefabs/Enemy_Skeleton.prefab", matSkeleton, matEyeDark, matStone);
            GameObject golemPrefab = CreateOrSaveGolemPrefab("Assets/Prefabs/Enemy_Golem.prefab", matGolem, matSlimeCap, matGolemEye);
            GameObject bossPrefab = CreateOrSaveBossPrefab("Assets/Prefabs/Enemy_Boss.prefab", matBoss, matBossAccent, bossCfg);

            AssetDatabase.SaveAssets();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateLighting();
            BuildBaseArenaFloor(metrics.arenaHalfExtent, matGrass, matGrassRing, matStone, matSlate);

            GameObject player = BuildStylizedHero(metrics, matHeroArmor, matHeroHair, matHeroSkin, matHeroScarf, matSword, matEyeDark, matSlash, matOrb);
            PlayerStats playerStats = player.GetComponent<PlayerStats>();
            PlayerController playerController = player.GetComponent<PlayerController>();

            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Hex("#17324F");
            cam.fieldOfView = 50f;
            camGo.AddComponent<AudioListener>();
            camGo.transform.position = new Vector3(0f, 16.5f, -11.5f);
            TopDownCameraFollow camFollow = camGo.AddComponent<TopDownCameraFollow>();
            camFollow.SetTarget(player.transform);

            GameObject systemsRoot = new GameObject("--- SYSTEMS ---");

            GameObject arenaGenGo = new GameObject("ArenaGenerator");
            arenaGenGo.transform.SetParent(systemsRoot.transform);
            ArenaGenerator arenaGen = arenaGenGo.AddComponent<ArenaGenerator>();
            arenaGen.Configure(metrics, matGrass, matGrassAlt, matStone, matSlate, matWood, matFoliage, chestPrefab, xpPrefab);

            GameObject spawnerGo = new GameObject("WaveSpawner");
            spawnerGo.transform.SetParent(systemsRoot.transform);
            WaveSpawner waveSpawner = spawnerGo.AddComponent<WaveSpawner>();
            waveSpawner.Configure(metrics, playerStats, slimePrefab, skeletonPrefab, golemPrefab, bossPrefab, slimeCfg, skeletonCfg, golemCfg, eliteCfg, bossCfg, xpPrefab, coinPrefab, healBoxPrefab);

            GameObject gmGo = new GameObject("GameManager");
            gmGo.transform.SetParent(systemsRoot.transform);
            GameManager gameManager = gmGo.AddComponent<GameManager>();
            gameManager.Configure(metrics, playerStats, playerController, waveSpawner, arenaGen, false);

            GameObject audioGo = new GameObject("SimpleAudioManager");
            audioGo.transform.SetParent(systemsRoot.transform);
            audioGo.AddComponent<SimpleAudioManager>();

            GameObject vfxGo = new GameObject("SimpleVfxManager");
            vfxGo.transform.SetParent(systemsRoot.transform);
            vfxGo.AddComponent<SimpleVfxManager>();

            GameObject validatorGo = new GameObject("MetricsValidator");
            validatorGo.transform.SetParent(systemsRoot.transform);
            MetricsValidator validator = validatorGo.AddComponent<MetricsValidator>();
            validator.Configure(metrics, playerStats);

            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();

            BuildCanvasUI(gameManager, playerStats);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.Refresh();

            Debug.Log("[MiniBonk] Stylized Dynamic Scene built and saved to " + ScenePath + "\n" + validator.BuildReport());
            EditorUtility.DisplayDialog(
                "MiniBonk: Arena Rush",
                "Готово! Сцена v3 зібрана:\n• Спливаючі цифри шкоди над ворогами\n• Процедурна анімація руху ворогів (стрибки/погойдування)\n• 3D-ціна над скриньками (зелена коли вистачає монет)\n• Банер появи боса (4:00) та кнопка Mute у паузі\n• Рандомна карта, стилізовані моделі та панель прокачки\n\nНатисни Play!",
                "Супер!"
            );
        }

        [MenuItem("Tools/MiniBonk/Build Windows x64 Prototype")]
        public static void BuildWindowsPrototype()
        {
            if (!File.Exists(ScenePath)) BuildCompleteDemoScene();

            string buildDir = "Builds";
            if (!Directory.Exists(buildDir)) Directory.CreateDirectory(buildDir);
            string exePath = Path.Combine(buildDir, "MiniBonk_ArenaRush.exe");

            BuildPlayerOptions opts = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = exePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(opts);
            if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Debug.Log($"[MiniBonk] Windows build succeeded: {exePath} ({report.summary.totalSize / (1024 * 1024)} MB)");
                EditorUtility.RevealInFinder(exePath);
            }
            else
            {
                Debug.LogError($"[MiniBonk] Windows build failed: {report.summary.result}");
            }
        }

        private static GameObject CreateOrSaveXpCrystalPrefab(string path, Material mat)
        {
            GameObject root = new GameObject("XpCrystal");
            GameObject gem = CreateVisualPart(root.transform, "CrystalMesh", PrimitiveType.Cube, Vector3.zero, new Vector3(0.32f, 0.56f, 0.32f), mat);
            gem.transform.localRotation = Quaternion.Euler(45f, 45f, 0f);
            SphereCollider col = root.AddComponent<SphereCollider>();
            col.isTrigger = true;
            col.radius = 0.35f;
            PickupItem item = root.AddComponent<PickupItem>();
            item.Configure(PickupType.XpCrystal, 2);
            return SaveAndDestroy(root, path);
        }

        private static GameObject CreateOrSaveCoinPrefab(string path, Material mat)
        {
            GameObject root = new GameObject("GoldCoin");
            GameObject disc = CreateVisualPart(root.transform, "CoinMesh", PrimitiveType.Cylinder, Vector3.zero, new Vector3(0.55f, 0.08f, 0.55f), mat);
            disc.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            SphereCollider col = root.AddComponent<SphereCollider>();
            col.isTrigger = true;
            col.radius = 0.38f;
            PickupItem item = root.AddComponent<PickupItem>();
            item.Configure(PickupType.GoldCoin, 1);
            return SaveAndDestroy(root, path);
        }

        private static GameObject CreateOrSaveHealBoxPrefab(string path, Material whiteMat, Material greenMat)
        {
            GameObject root = new GameObject("HealBox");
            CreateVisualPart(root.transform, "Crate", PrimitiveType.Cube, Vector3.zero, new Vector3(0.62f, 0.52f, 0.62f), whiteMat);
            CreateVisualPart(root.transform, "CrossH", PrimitiveType.Cube, new Vector3(0f, 0.27f, 0f), new Vector3(0.36f, 0.04f, 0.12f), greenMat);
            CreateVisualPart(root.transform, "CrossV", PrimitiveType.Cube, new Vector3(0f, 0.27f, 0f), new Vector3(0.12f, 0.04f, 0.36f), greenMat);
            CreateVisualPart(root.transform, "Band", PrimitiveType.Cube, new Vector3(0f, 0f, 0f), new Vector3(0.65f, 0.12f, 0.65f), greenMat);
            SphereCollider col = root.AddComponent<SphereCollider>();
            col.isTrigger = true;
            col.radius = 0.45f;
            PickupItem item = root.AddComponent<PickupItem>();
            item.Configure(PickupType.HealPotion, 25);
            return SaveAndDestroy(root, path);
        }

        private static GameObject CreateOrSaveTreasureChestPrefab(string path, Material woodMat, Material goldMat, Material darkMat)
        {
            GameObject root = new GameObject("TreasureChest");
            CreateVisualPart(root.transform, "Base", PrimitiveType.Cube, new Vector3(0f, 0.4f, 0f), new Vector3(1.25f, 0.8f, 0.9f), woodMat);
            CreateVisualPart(root.transform, "TrimL", PrimitiveType.Cube, new Vector3(-0.56f, 0.4f, 0f), new Vector3(0.16f, 0.82f, 0.94f), goldMat);
            CreateVisualPart(root.transform, "TrimR", PrimitiveType.Cube, new Vector3(0.56f, 0.4f, 0f), new Vector3(0.16f, 0.82f, 0.94f), goldMat);
            CreateVisualPart(root.transform, "Lock", PrimitiveType.Cube, new Vector3(0f, 0.68f, 0.48f), new Vector3(0.24f, 0.28f, 0.1f), goldMat);
            CreateVisualPart(root.transform, "Keyhole", PrimitiveType.Cube, new Vector3(0f, 0.66f, 0.54f), new Vector3(0.08f, 0.12f, 0.04f), darkMat);

            GameObject lidPivot = new GameObject("LidPivot");
            lidPivot.transform.SetParent(root.transform, false);
            lidPivot.transform.localPosition = new Vector3(0f, 0.8f, -0.45f);
            CreateVisualPart(lidPivot.transform, "Lid", PrimitiveType.Cube, new Vector3(0f, 0.2f, 0.45f), new Vector3(1.3f, 0.38f, 0.94f), woodMat);
            CreateVisualPart(lidPivot.transform, "LidTrim", PrimitiveType.Cube, new Vector3(0f, 0.22f, 0.45f), new Vector3(1.32f, 0.1f, 0.96f), goldMat);

            BoxCollider bc = root.AddComponent<BoxCollider>();
            bc.center = new Vector3(0f, 0.55f, 0f);
            bc.size = new Vector3(1.35f, 1.1f, 1.0f);

            TreasureChest tc = root.AddComponent<TreasureChest>();
            SerializedObject so = new SerializedObject(tc);
            so.FindProperty("lidTransform").objectReferenceValue = lidPivot.transform;
            so.ApplyModifiedProperties();

            return SaveAndDestroy(root, path);
        }

        private static GameObject CreateOrSaveSlimePrefab(string path, Material bodyMat, Material capMat, Material eyeMat)
        {
            GameObject root = new GameObject("MossSlime");
            CreateVisualPart(root.transform, "Body", PrimitiveType.Cube, new Vector3(0f, 0.42f, 0f), new Vector3(0.95f, 0.78f, 0.92f), bodyMat);
            CreateVisualPart(root.transform, "MossCap", PrimitiveType.Cube, new Vector3(0f, 0.82f, 0f), new Vector3(1.04f, 0.22f, 1.0f), capMat);
            CreateVisualPart(root.transform, "SproutStem", PrimitiveType.Cube, new Vector3(0.1f, 1.05f, 0f), new Vector3(0.1f, 0.26f, 0.1f), bodyMat);
            CreateVisualPart(root.transform, "SproutLeaf", PrimitiveType.Cube, new Vector3(0.24f, 1.15f, 0f), new Vector3(0.28f, 0.1f, 0.16f), bodyMat);
            CreateVisualPart(root.transform, "EyeL", PrimitiveType.Cube, new Vector3(-0.22f, 0.48f, 0.47f), new Vector3(0.16f, 0.18f, 0.08f), eyeMat);
            CreateVisualPart(root.transform, "EyeR", PrimitiveType.Cube, new Vector3(0.22f, 0.48f, 0.47f), new Vector3(0.16f, 0.18f, 0.08f), eyeMat);

            CapsuleCollider cc = root.AddComponent<CapsuleCollider>();
            cc.height = 1.0f; cc.radius = 0.52f; cc.center = new Vector3(0f, 0.5f, 0f);
            root.AddComponent<EnemyAI>();
            return SaveAndDestroy(root, path);
        }

        private static GameObject CreateOrSaveSkeletonPrefab(string path, Material boneMat, Material darkMat, Material clubMat)
        {
            GameObject root = new GameObject("Skeleton");
            CreateVisualPart(root.transform, "LegL", PrimitiveType.Cube, new Vector3(-0.16f, 0.35f, 0f), new Vector3(0.18f, 0.7f, 0.18f), boneMat);
            CreateVisualPart(root.transform, "LegR", PrimitiveType.Cube, new Vector3(0.16f, 0.35f, 0f), new Vector3(0.18f, 0.7f, 0.18f), boneMat);
            CreateVisualPart(root.transform, "Ribcage", PrimitiveType.Cube, new Vector3(0f, 1.0f, 0f), new Vector3(0.58f, 0.65f, 0.36f), boneMat);
            CreateVisualPart(root.transform, "Skull", PrimitiveType.Cube, new Vector3(0f, 1.62f, 0f), new Vector3(0.58f, 0.56f, 0.54f), boneMat);
            CreateVisualPart(root.transform, "EyeL", PrimitiveType.Cube, new Vector3(-0.14f, 1.64f, 0.28f), new Vector3(0.14f, 0.14f, 0.06f), darkMat);
            CreateVisualPart(root.transform, "EyeR", PrimitiveType.Cube, new Vector3(0.14f, 1.64f, 0.28f), new Vector3(0.14f, 0.14f, 0.06f), darkMat);
            CreateVisualPart(root.transform, "Club", PrimitiveType.Cube, new Vector3(0.45f, 1.05f, 0.38f), new Vector3(0.16f, 0.16f, 0.85f), clubMat);

            CapsuleCollider cc = root.AddComponent<CapsuleCollider>();
            cc.height = 1.9f; cc.radius = 0.42f; cc.center = new Vector3(0f, 0.95f, 0f);
            root.AddComponent<EnemyAI>();
            return SaveAndDestroy(root, path);
        }

        private static GameObject CreateOrSaveGolemPrefab(string path, Material stoneMat, Material mossMat, Material eyeMat)
        {
            GameObject root = new GameObject("StoneGolem");
            CreateVisualPart(root.transform, "Torso", PrimitiveType.Cube, new Vector3(0f, 0.95f, 0f), new Vector3(1.25f, 1.25f, 0.95f), stoneMat);
            CreateVisualPart(root.transform, "Head", PrimitiveType.Cube, new Vector3(0f, 1.75f, 0.08f), new Vector3(0.85f, 0.65f, 0.75f), stoneMat);
            CreateVisualPart(root.transform, "MossTop", PrimitiveType.Cube, new Vector3(0f, 2.12f, 0.08f), new Vector3(0.9f, 0.18f, 0.78f), mossMat);
            CreateVisualPart(root.transform, "ShoulderL", PrimitiveType.Cube, new Vector3(-0.85f, 1.25f, 0f), new Vector3(0.55f, 0.85f, 0.65f), stoneMat);
            CreateVisualPart(root.transform, "ShoulderR", PrimitiveType.Cube, new Vector3(0.85f, 1.25f, 0f), new Vector3(0.55f, 0.85f, 0.65f), stoneMat);
            CreateVisualPart(root.transform, "EyeL", PrimitiveType.Cube, new Vector3(-0.22f, 1.78f, 0.47f), new Vector3(0.18f, 0.18f, 0.08f), eyeMat);
            CreateVisualPart(root.transform, "EyeR", PrimitiveType.Cube, new Vector3(0.22f, 1.78f, 0.47f), new Vector3(0.18f, 0.18f, 0.08f), eyeMat);

            CapsuleCollider cc = root.AddComponent<CapsuleCollider>();
            cc.height = 2.1f; cc.radius = 0.72f; cc.center = new Vector3(0f, 1.05f, 0f);
            root.AddComponent<EnemyAI>();
            return SaveAndDestroy(root, path);
        }

        private static GameObject CreateOrSaveBossPrefab(string path, Material bodyMat, Material accentMat, EnemyTypeConfig cfg)
        {
            GameObject root = new GameObject(cfg.enemyName);
            CreateVisualPart(root.transform, "BossTorso", PrimitiveType.Cube, new Vector3(0f, 1.35f, 0f), new Vector3(2.2f, 2.2f, 1.7f), bodyMat);
            CreateVisualPart(root.transform, "Core", PrimitiveType.Cube, new Vector3(0f, 1.3f, 0.88f), new Vector3(0.65f, 0.65f, 0.12f), accentMat);
            CreateVisualPart(root.transform, "PauldronL", PrimitiveType.Cube, new Vector3(-1.45f, 2.05f, 0f), new Vector3(0.95f, 0.95f, 1.35f), bodyMat);
            CreateVisualPart(root.transform, "PauldronR", PrimitiveType.Cube, new Vector3(1.45f, 2.05f, 0f), new Vector3(0.95f, 0.95f, 1.35f), bodyMat);
            CreateVisualPart(root.transform, "FistL", PrimitiveType.Cube, new Vector3(-1.48f, 0.9f, 0.35f), new Vector3(0.85f, 0.95f, 0.95f), bodyMat);
            CreateVisualPart(root.transform, "FistR", PrimitiveType.Cube, new Vector3(1.48f, 0.9f, 0.35f), new Vector3(0.85f, 0.95f, 0.95f), bodyMat);
            CreateVisualPart(root.transform, "HornL", PrimitiveType.Cube, new Vector3(-0.7f, 2.85f, 0f), new Vector3(0.32f, 0.8f, 0.32f), accentMat);
            CreateVisualPart(root.transform, "HornR", PrimitiveType.Cube, new Vector3(0.7f, 2.85f, 0f), new Vector3(0.32f, 0.8f, 0.32f), accentMat);
            CreateVisualPart(root.transform, "EyeL", PrimitiveType.Cube, new Vector3(-0.48f, 2.05f, 0.88f), new Vector3(0.36f, 0.24f, 0.12f), accentMat);
            CreateVisualPart(root.transform, "EyeR", PrimitiveType.Cube, new Vector3(0.48f, 2.05f, 0.88f), new Vector3(0.36f, 0.24f, 0.12f), accentMat);

            CapsuleCollider cc = root.AddComponent<CapsuleCollider>();
            cc.height = 2.9f; cc.radius = 1.15f; cc.center = new Vector3(0f, 1.45f, 0f);
            root.AddComponent<EnemyAI>();
            root.AddComponent<BossController>();
            return SaveAndDestroy(root, path);
        }

        private static GameObject SaveAndDestroy(GameObject go, string path)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static PrototypeMetricsConfig CreateOrLoadMetricsConfig(string path)
        {
            PrototypeMetricsConfig cfg = AssetDatabase.LoadAssetAtPath<PrototypeMetricsConfig>(path);
            if (cfg == null)
            {
                cfg = ScriptableObject.CreateInstance<PrototypeMetricsConfig>();
                AssetDatabase.CreateAsset(cfg, path);
            }
            cfg.arenaHalfExtent = 20f;
            cfg.meleeSlashRadius = 3.2f;
            cfg.meleeSlashAngle = 155f;
            cfg.orbitOrbRadius = 2.4f;
            cfg.pickupMagnetRadius = 4.5f;
            cfg.minSpawnDistance = 13f;
            cfg.maxSpawnDistance = 19f;
            cfg.playerMoveSpeed = 6.5f;
            cfg.dashSpeed = 16.5f;
            cfg.dashDuration = 0.18f;
            cfg.dashCooldown = 2.2f;
            cfg.meleeCooldown = 0.95f;
            cfg.orbitAngularSpeed = 210f;
            cfg.bossSpawnTimeSeconds = 240f;
            cfg.targetRunDurationSeconds = 300f;
            cfg.baseMaxHealth = 100f;
            cfg.baseSwordDamage = 18f;
            cfg.baseOrbDamage = 12f;
            cfg.baseXpPerLevel = 5;
            cfg.xpStepPerLevel = 5;
            EditorUtility.SetDirty(cfg);
            return cfg;
        }

        private static void CreateLighting()
        {
            GameObject lightGo = new GameObject("Directional Light");
            Light light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.96f, 0.88f);
            light.intensity = 1.25f;
            light.shadows = LightShadows.Soft;
            lightGo.transform.rotation = Quaternion.Euler(52f, -32f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = Hex("#4B6478");
        }

        private static void BuildBaseArenaFloor(float halfExtent, Material grass, Material ring, Material stone, Material slate)
        {
            GameObject arenaRoot = new GameObject("--- ARENA (BASE) ---");
            float outerSize = (halfExtent + 2f) * 2f;

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "ArenaGround";
            ground.transform.SetParent(arenaRoot.transform);
            ground.transform.position = new Vector3(0f, -0.5f, 0f);
            ground.transform.localScale = new Vector3(outerSize, 1f, outerSize);
            ground.GetComponent<MeshRenderer>().sharedMaterial = grass;

            GameObject centerRing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            centerRing.name = "CenterStoneMark";
            centerRing.transform.SetParent(arenaRoot.transform);
            centerRing.transform.position = new Vector3(0f, 0.02f, 0f);
            centerRing.transform.localScale = new Vector3(6.8f, 0.02f, 6.8f);
            Object.DestroyImmediate(centerRing.GetComponent<Collider>());
            centerRing.GetComponent<MeshRenderer>().sharedMaterial = ring;

            GameObject innerDisc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            innerDisc.name = "CenterInnerGrass";
            innerDisc.transform.SetParent(arenaRoot.transform);
            innerDisc.transform.position = new Vector3(0f, 0.03f, 0f);
            innerDisc.transform.localScale = new Vector3(5.4f, 0.02f, 5.4f);
            Object.DestroyImmediate(innerDisc.GetComponent<Collider>());
            innerDisc.GetComponent<MeshRenderer>().sharedMaterial = grass;

            float wallOffset = halfExtent + 1.2f;
            CreateWall(arenaRoot.transform, "Wall_North", new Vector3(0f, 0.85f, wallOffset), new Vector3(outerSize, 1.7f, 1.5f), slate);
            CreateWall(arenaRoot.transform, "Wall_South", new Vector3(0f, 0.85f, -wallOffset), new Vector3(outerSize, 1.7f, 1.5f), slate);
            CreateWall(arenaRoot.transform, "Wall_East", new Vector3(wallOffset, 0.85f, 0f), new Vector3(1.5f, 1.7f, outerSize), slate);
            CreateWall(arenaRoot.transform, "Wall_West", new Vector3(-wallOffset, 0.85f, 0f), new Vector3(1.5f, 1.7f, outerSize), slate);

            float pOff = halfExtent + 0.8f;
            Vector3[] corners =
            {
                new Vector3(-pOff, 0f, -pOff), new Vector3(pOff, 0f, -pOff),
                new Vector3(-pOff, 0f, pOff), new Vector3(pOff, 0f, pOff)
            };
            for (int i = 0; i < corners.Length; i++)
            {
                GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pillar.name = $"CornerPillar_{i + 1}";
                pillar.transform.SetParent(arenaRoot.transform);
                pillar.transform.position = corners[i] + Vector3.up * 2.2f;
                pillar.transform.localScale = new Vector3(2.4f, 4.4f, 2.4f);
                pillar.GetComponent<MeshRenderer>().sharedMaterial = stone;
            }
        }

        private static void CreateWall(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject w = GameObject.CreatePrimitive(PrimitiveType.Cube);
            w.name = name;
            w.transform.SetParent(parent);
            w.transform.position = pos;
            w.transform.localScale = scale;
            w.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }

        private static GameObject BuildStylizedHero(PrototypeMetricsConfig metrics, Material armorMat, Material hairMat, Material skinMat, Material scarfMat, Material swordMat, Material eyeMat, Material slashMat, Material orbMat)
        {
            GameObject player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = Vector3.zero;

            CharacterController cc = player.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.45f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.stepOffset = 0.65f; // Smoothly climb stepped low-poly hills!

            PlayerStats stats = player.AddComponent<PlayerStats>();
            stats.SetMetricsConfig(metrics);

            PlayerController ctrl = player.AddComponent<PlayerController>();

            PlayerWeaponSystem weapons = player.AddComponent<PlayerWeaponSystem>();
            weapons.SetMaterials(slashMat, orbMat);

            GameObject visual = new GameObject("VisualRoot");
            visual.transform.SetParent(player.transform, false);

            CreateVisualPart(visual.transform, "BootL", PrimitiveType.Cube, new Vector3(-0.2f, 0.14f, 0f), new Vector3(0.24f, 0.28f, 0.3f), armorMat);
            CreateVisualPart(visual.transform, "BootR", PrimitiveType.Cube, new Vector3(0.2f, 0.14f, 0f), new Vector3(0.24f, 0.28f, 0.3f), armorMat);
            CreateVisualPart(visual.transform, "Armor", PrimitiveType.Cube, new Vector3(0f, 0.62f, 0f), new Vector3(0.74f, 0.72f, 0.52f), armorMat);
            CreateVisualPart(visual.transform, "Belt", PrimitiveType.Cube, new Vector3(0f, 0.36f, 0f), new Vector3(0.78f, 0.12f, 0.56f), hairMat);
            CreateVisualPart(visual.transform, "Head", PrimitiveType.Cube, new Vector3(0f, 1.32f, 0f), new Vector3(0.74f, 0.68f, 0.68f), skinMat);
            CreateVisualPart(visual.transform, "HairTop", PrimitiveType.Cube, new Vector3(0f, 1.66f, -0.02f), new Vector3(0.84f, 0.24f, 0.78f), hairMat);
            CreateVisualPart(visual.transform, "HairSpike", PrimitiveType.Cube, new Vector3(0f, 1.82f, -0.18f), new Vector3(0.58f, 0.22f, 0.42f), hairMat);
            CreateVisualPart(visual.transform, "EyeL", PrimitiveType.Cube, new Vector3(-0.18f, 1.32f, 0.35f), new Vector3(0.11f, 0.2f, 0.05f), eyeMat);
            CreateVisualPart(visual.transform, "EyeR", PrimitiveType.Cube, new Vector3(0.18f, 1.32f, 0.35f), new Vector3(0.11f, 0.2f, 0.05f), eyeMat);
            CreateVisualPart(visual.transform, "Scarf", PrimitiveType.Cube, new Vector3(0f, 0.98f, 0.02f), new Vector3(0.86f, 0.2f, 0.7f), scarfMat);
            CreateVisualPart(visual.transform, "ScarfTail", PrimitiveType.Cube, new Vector3(0f, 0.84f, -0.45f), new Vector3(0.28f, 0.46f, 0.2f), scarfMat);
            CreateVisualPart(visual.transform, "SwordGuard", PrimitiveType.Cube, new Vector3(0.58f, 0.72f, 0.2f), new Vector3(0.32f, 0.14f, 0.12f), hairMat);
            CreateVisualPart(visual.transform, "SwordBlade", PrimitiveType.Cube, new Vector3(0.58f, 0.72f, 0.72f), new Vector3(0.14f, 0.08f, 1.05f), swordMat);

            SerializedObject ctrlSo = new SerializedObject(ctrl);
            ctrlSo.FindProperty("visualRoot").objectReferenceValue = visual.transform;
            ctrlSo.ApplyModifiedProperties();

            return player;
        }

        private static GameObject CreateVisualPart(Transform parent, string name, PrimitiveType shape, Vector3 localPos, Vector3 localScale, Material mat)
        {
            GameObject part = GameObject.CreatePrimitive(shape);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPos;
            part.transform.localScale = localScale;
            part.GetComponent<MeshRenderer>().sharedMaterial = mat;
            Object.DestroyImmediate(part.GetComponent<Collider>());
            return part;
        }

        private static void BuildCanvasUI(GameManager gameManager, PlayerStats playerStats)
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            GameObject canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;

            GameHUD hud = canvasGo.AddComponent<GameHUD>();
            hud.BindManagerAndStats(gameManager, playerStats);

            GameObject hudPanel = MiniBonkBuilderUIHelpers.CreateUIPanel(canvasGo.transform, "HUDPanel", new Color(0, 0, 0, 0));
            hudPanel.GetComponent<Image>().raycastTarget = false;

            // Top-Left cluster
            Image hpFill = MiniBonkBuilderUIHelpers.CreateProgressBar(hudPanel.transform, "HPBar", Vector2.zero, new Vector2(260, 26), new Color(0.09f, 0.14f, 0.2f, 0.88f), Hex("#FF5436"));
            SetTopLeft(hpFill.transform.parent.GetComponent<RectTransform>(), new Vector2(150, -34));
            Text hpTxt = MiniBonkBuilderUIHelpers.CreateUIText(hpFill.transform.parent, "HPText", "HP 100/100", font, 16, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(260, 26), Color.white);

            Image xpFill = MiniBonkBuilderUIHelpers.CreateProgressBar(hudPanel.transform, "XPBar", Vector2.zero, new Vector2(260, 18), new Color(0.09f, 0.14f, 0.2f, 0.88f), Hex("#14E0FF"));
            SetTopLeft(xpFill.transform.parent.GetComponent<RectTransform>(), new Vector2(150, -64));

            Text lvlTxt = MiniBonkBuilderUIHelpers.CreateUIText(hudPanel.transform, "LevelText", "LVL 1", font, 20, TextAnchor.MiddleLeft, Vector2.zero, new Vector2(140, 28), Color.white);
            SetTopLeft(lvlTxt.rectTransform, new Vector2(92, -92));

            Text statsTxt = MiniBonkBuilderUIHelpers.CreateUIText(hudPanel.transform, "StatsText", "Kills: 0   Coins: 0", font, 17, TextAnchor.MiddleLeft, Vector2.zero, new Vector2(260, 28), Hex("#FFC82C"));
            SetTopLeft(statsTxt.rectTransform, new Vector2(150, -118));

            Image dashFill = MiniBonkBuilderUIHelpers.CreateProgressBar(hudPanel.transform, "DashBar", Vector2.zero, new Vector2(160, 12), new Color(0.09f, 0.14f, 0.2f, 0.8f), Hex("#38BDF8"));
            SetTopLeft(dashFill.transform.parent.GetComponent<RectTransform>(), new Vector2(100, -142));

            // Bottom-Left Upgrades Panel
            GameObject upgBox = new GameObject("UpgradesPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            upgBox.transform.SetParent(hudPanel.transform, false);
            RectTransform upgRt = upgBox.GetComponent<RectTransform>();
            upgRt.anchorMin = Vector2.zero;
            upgRt.anchorMax = Vector2.zero;
            upgRt.sizeDelta = new Vector2(228f, 172f);
            upgRt.anchoredPosition = new Vector2(130f, 102f);
            upgBox.GetComponent<Image>().color = new Color(0.07f, 0.13f, 0.22f, 0.72f);
            upgBox.GetComponent<Image>().raycastTarget = false;

            Text upgradesSummaryTxt = MiniBonkBuilderUIHelpers.CreateUIText(
                upgBox.transform, "UpgradesSummaryText",
                "ПРОКАЧКА\n• Шкода: +0%\n• Шв. атаки: +0%\n• Шв. руху: +0%\n• Макс. HP: +0\n• Магніт: +0.0м\n• Сфери: 1/6\n• Радіус меча: +0%",
                font, 14, TextAnchor.UpperLeft, Vector2.zero, new Vector2(204f, 152f), Color.white);
            upgradesSummaryTxt.raycastTarget = false;

            // Top-Center timer
            Text timerTxt = MiniBonkBuilderUIHelpers.CreateUIText(hudPanel.transform, "TimerText", "00:00 / 05:00 (Left 05:00)  |  Boss 04:00", font, 20, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(540, 36), Color.white);
            timerTxt.rectTransform.anchorMin = new Vector2(0.5f, 1f);
            timerTxt.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            timerTxt.rectTransform.anchoredPosition = new Vector2(0f, -34f);

            // Bottom-Center Boss HP Bar
            GameObject bossBarRoot = new GameObject("BossBarRoot", typeof(RectTransform));
            bossBarRoot.transform.SetParent(hudPanel.transform, false);
            RectTransform bossRt = bossBarRoot.GetComponent<RectTransform>();
            bossRt.anchorMin = new Vector2(0.5f, 0f);
            bossRt.anchorMax = new Vector2(0.5f, 0f);
            bossRt.anchoredPosition = new Vector2(0f, 52f);
            bossRt.sizeDelta = new Vector2(520f, 44f);

            Image bossHpFill = MiniBonkBuilderUIHelpers.CreateProgressBar(bossBarRoot.transform, "BossHPBar", new Vector2(0f, -8f), new Vector2(520f, 24f), new Color(0.12f, 0.06f, 0.08f, 0.92f), Hex("#FF3B30"));
            Text bossNameTxt = MiniBonkBuilderUIHelpers.CreateUIText(bossBarRoot.transform, "BossName", "BOSS: Arena Warden", font, 18, TextAnchor.MiddleCenter, new Vector2(0f, 18f), new Vector2(520f, 24f), Hex("#FFC82C"));
            bossBarRoot.SetActive(false);

            // Top-Center Boss Spawn Banner (v3)
            GameObject bossBannerRoot = new GameObject("BossSpawnBanner", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            bossBannerRoot.transform.SetParent(hudPanel.transform, false);
            RectTransform bannerRt = bossBannerRoot.GetComponent<RectTransform>();
            bannerRt.anchorMin = new Vector2(0.5f, 1f);
            bannerRt.anchorMax = new Vector2(0.5f, 1f);
            bannerRt.anchoredPosition = new Vector2(0f, -96f);
            bannerRt.sizeDelta = new Vector2(560f, 52f);
            Image bannerBg = bossBannerRoot.GetComponent<Image>();
            bannerBg.color = new Color(0.24f, 0.04f, 0.06f, 0.92f);
            bannerBg.raycastTarget = false;
            Text bossBannerTxt = MiniBonkBuilderUIHelpers.CreateUIText(bossBannerRoot.transform, "BossBannerText", "БОС З'ЯВИВСЯ!", font, 24, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(540f, 44f), Hex("#FFC82C"));
            bossBannerTxt.raycastTarget = false;
            bossBannerRoot.SetActive(false);

            // Top-Right minimap
            GameObject mmGo = new GameObject("Minimap", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            mmGo.transform.SetParent(hudPanel.transform, false);
            RectTransform mmRt = mmGo.GetComponent<RectTransform>();
            mmRt.anchorMin = new Vector2(1f, 1f);
            mmRt.anchorMax = new Vector2(1f, 1f);
            mmRt.sizeDelta = new Vector2(150, 150);
            mmRt.anchoredPosition = new Vector2(-95, -95);
            mmGo.GetComponent<Image>().color = new Color(0.09f, 0.19f, 0.31f, 0.78f);
            GameObject pDot = new GameObject("PlayerDot", typeof(RectTransform), typeof(Image));
            pDot.transform.SetParent(mmGo.transform, false);
            pDot.GetComponent<RectTransform>().sizeDelta = new Vector2(8, 8);
            pDot.GetComponent<Image>().color = Hex("#FF6748");

            // Main Menu Panel
            GameObject mainPanel = MiniBonkBuilderUIHelpers.CreateUIPanel(canvasGo.transform, "MainMenuPanel", new Color(0.06f, 0.12f, 0.2f, 0.88f));
            MiniBonkBuilderUIHelpers.CreateUIText(mainPanel.transform, "Title", "MINIBONK: ARENA RUSH", font, 46, TextAnchor.MiddleCenter, new Vector2(0, 140), new Vector2(820, 80), Hex("#FFC82C"));
            MiniBonkBuilderUIHelpers.CreateUIText(mainPanel.transform, "Controls", "WASD / Стрілки — Рух  |  Space / Shift — Ривок  |  Esc — Пауза\nЗбирай монети, відкривай скриньки за монети (XP) та переможи боса на 4:00!", font, 19, TextAnchor.MiddleCenter, new Vector2(0, 50), new Vector2(880, 76), Color.white);
            Text mainBestTxt = MiniBonkBuilderUIHelpers.CreateUIText(mainPanel.transform, "BestRecord", "Рекорд: Kills 0  |  LVL 1  |  Best Win --:--", font, 19, TextAnchor.MiddleCenter, new Vector2(0, -15), new Vector2(720, 36), Hex("#14E0FF"));
            Button startBtn = MiniBonkBuilderUIHelpers.CreateUIButton(mainPanel.transform, "StartButton", "ПОЧАТИ ГРУ", font, 26, new Vector2(0, -95), new Vector2(280, 68), Hex("#23865B"));

            // Pause Panel
            GameObject pausePanel = MiniBonkBuilderUIHelpers.CreateUIPanel(canvasGo.transform, "PausePanel", new Color(0.05f, 0.1f, 0.17f, 0.80f));
            MiniBonkBuilderUIHelpers.CreateUIText(pausePanel.transform, "PauseTitle", "ПАУЗА", font, 42, TextAnchor.MiddleCenter, new Vector2(0, 132), new Vector2(400, 60), Color.white);
            Button resumeBtn = MiniBonkBuilderUIHelpers.CreateUIButton(pausePanel.transform, "ResumeButton", "ПРОДОВЖИТИ", font, 22, new Vector2(0, 48), new Vector2(250, 56), Hex("#23865B"));
            Button muteBtn = MiniBonkBuilderUIHelpers.CreateUIButton(pausePanel.transform, "MuteButton", "ЗВУК: УВІМК", font, 22, new Vector2(0, -24), new Vector2(250, 56), Hex("#334155"));
            Text muteBtnTxt = muteBtn.GetComponentInChildren<Text>();
            Button menuBtn = MiniBonkBuilderUIHelpers.CreateUIButton(pausePanel.transform, "PauseMenuButton", "ГОЛОВНЕ МЕНЮ", font, 22, new Vector2(0, -96), new Vector2(250, 56), Hex("#17324F"));

            // Level Up Panel
            GameObject levelUpPanel = MiniBonkBuilderUIHelpers.CreateUIPanel(canvasGo.transform, "LevelUpPanel", new Color(0.04f, 0.08f, 0.14f, 0.86f));
            MiniBonkBuilderUIHelpers.CreateUIText(levelUpPanel.transform, "LevelUpTitle", "НОВИЙ РІВЕНЬ! ОБЕРИ ПОКРАЩЕННЯ", font, 34, TextAnchor.MiddleCenter, new Vector2(0, 210), new Vector2(780, 55), Hex("#14E0FF"));
            Button[] cardBtns = new Button[3];
            Text[] cardTitles = new Text[3];
            Text[] cardDescs = new Text[3];
            float[] xs = { -320f, 0f, 320f };
            for (int i = 0; i < 3; i++)
                MiniBonkUIElements.CreateCardUI(levelUpPanel.transform, font, i, xs[i], out cardBtns[i], out cardTitles[i], out cardDescs[i]);

            // Victory Panel
            GameObject victoryPanel = MiniBonkBuilderUIHelpers.CreateUIPanel(canvasGo.transform, "VictoryPanel", new Color(0.06f, 0.18f, 0.12f, 0.88f));
            MiniBonkBuilderUIHelpers.CreateUIText(victoryPanel.transform, "VictoryTitle", "ПЕРЕМОГА! БОС ПЕРЕМОЖЕНИЙ", font, 42, TextAnchor.MiddleCenter, new Vector2(0, 130), new Vector2(780, 70), Hex("#FFC82C"));
            Text vicSummary = MiniBonkBuilderUIHelpers.CreateUIText(victoryPanel.transform, "VictorySummary", "", font, 23, TextAnchor.MiddleCenter, new Vector2(0, 15), new Vector2(720, 110), Color.white);
            Button vicRestart = MiniBonkBuilderUIHelpers.CreateUIButton(victoryPanel.transform, "VictoryRestartButton", "ЗІГРАТИ ЩЕ РАЗ", font, 24, new Vector2(0, -100), new Vector2(280, 64), Hex("#23865B"));

            // Game Over Panel
            GameObject gameOverPanel = MiniBonkBuilderUIHelpers.CreateUIPanel(canvasGo.transform, "GameOverPanel", new Color(0.18f, 0.05f, 0.06f, 0.88f));
            MiniBonkBuilderUIHelpers.CreateUIText(gameOverPanel.transform, "GameOverTitle", "ПОРАЗКА", font, 46, TextAnchor.MiddleCenter, new Vector2(0, 130), new Vector2(500, 70), Hex("#FF5436"));
            Text goSummary = MiniBonkBuilderUIHelpers.CreateUIText(gameOverPanel.transform, "GameOverSummary", "", font, 23, TextAnchor.MiddleCenter, new Vector2(0, 15), new Vector2(720, 110), Color.white);
            Button goRestart = MiniBonkBuilderUIHelpers.CreateUIButton(gameOverPanel.transform, "GameOverRestartButton", "РЕСТАРТ", font, 24, new Vector2(0, -100), new Vector2(280, 64), Hex("#FF5436"));

            hudPanel.SetActive(false);
            pausePanel.SetActive(false);
            levelUpPanel.SetActive(false);
            victoryPanel.SetActive(false);
            gameOverPanel.SetActive(false);
            mainPanel.SetActive(true);

            MiniBonkBuilderUIBinder.BindSerializedHUD(
                hud, mainPanel, hudPanel, pausePanel, levelUpPanel, victoryPanel, gameOverPanel,
                hpFill, hpTxt, xpFill, lvlTxt, timerTxt, statsTxt, dashFill,
                upgradesSummaryTxt,
                bossBarRoot, bossHpFill, bossNameTxt,
                bossBannerRoot, bossBannerTxt,
                mainBestTxt, vicSummary, goSummary, mmRt,
                startBtn, resumeBtn, muteBtn, muteBtnTxt, menuBtn, vicRestart, goRestart,
                cardBtns, cardTitles, cardDescs
            );
        }

        private static void SetTopLeft(RectTransform rt, Vector2 pos)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.anchoredPosition = pos;
        }

        private static Color Hex(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color c)) return c;
            return Color.white;
        }
    }
}
