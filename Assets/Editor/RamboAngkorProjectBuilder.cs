#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using RamboGame.Camera;
using RamboGame.Data;
using RamboGame.Enemies;
using RamboGame.Level;
using RamboGame.Systems;
using RamboGame.UI;

namespace RamboGame.Editor
{
    /// <summary>
    /// 1-Click Unity 6 Editor Builder:
    /// Run via top menu: Tools -> Rambo Angkor -> Build All Scenes & Assets (16-Bit Pixel)
    /// Exports crisp FilterMode.Point Khmer Krama & Angkor Wat pixel PNGs, generates ScriptableObjects,
    /// builds MainMenu, Stage01_AngkorForest, and Stage02_TempleOutpost scenes, and wires Build Settings!
    /// </summary>
    public static class RamboAngkorProjectBuilder
    {
        [MenuItem("Tools/Rambo Angkor/Build All Scenes & Assets (16-Bit Pixel)", false, 1)]
        public static void BuildAll()
        {
            ExportPixelArtAssets();
            CreateScriptableObjectAssets();
            CreateScenesAndBuildSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
            EditorUtility.DisplayDialog(
                "Rambo: Angkor Forest Ready!",
                "16-Bit Pixel Art sprites, Weapon & Difficulty ScriptableObjects, and all 3 playable scenes (MainMenu, Stage01_AngkorForest, Stage02_TempleOutpost) have been built and added to Build Settings!\n\nPress Play in Unity to start playing immediately.",
                "Awesome!");
        }

        private static void ExportPixelArtAssets()
        {
            SavePixelPng("Assets/Art/Sprites/Player/khmer_rambo_idle.png", KhmerArtGenerator.BuildRamboTexture(0));
            SavePixelPng("Assets/Art/Sprites/Player/khmer_rambo_run_a.png", KhmerArtGenerator.BuildRamboTexture(1));
            SavePixelPng("Assets/Art/Sprites/Player/khmer_rambo_run_b.png", KhmerArtGenerator.BuildRamboTexture(2));
            SavePixelPng("Assets/Art/Sprites/Player/khmer_rambo_jump.png", KhmerArtGenerator.BuildRamboTexture(3));
            SavePixelPng("Assets/Art/Sprites/Player/khmer_rambo_crouch.png", KhmerArtGenerator.BuildRamboTexture(4));

            SavePixelPng("Assets/Art/Backgrounds/angkor_wat_skyline.png", KhmerArtGenerator.BuildAngkorSkylineTexture());
            SavePixelPng("Assets/Art/Backgrounds/cambodian_forest_midground.png", KhmerArtGenerator.BuildForestMidgroundTexture());
            SavePixelPng("Assets/Art/Backgrounds/jungle_ferns_foreground.png", KhmerArtGenerator.BuildJungleForegroundTexture());

            SavePixelPng("Assets/Art/Sprites/Tilesets/angkor_sandstone_ground.png", KhmerArtGenerator.BuildAngkorGroundTile());
            SavePixelPng("Assets/Art/Sprites/Tilesets/bamboo_bridge_platform.png", KhmerArtGenerator.BuildBambooPlatformTile());
            SavePixelPng("Assets/Art/Sprites/Tilesets/angkor_temple_wall.png", KhmerArtGenerator.BuildTempleWallTile());
            SavePixelPng("Assets/Art/Sprites/Tilesets/jungle_river_water.png", KhmerArtGenerator.BuildWaterTile());

            SavePixelPng("Assets/Art/Sprites/Enemies/enemy_rifle_grunt.png", KhmerArtGenerator.BuildInfantryTexture(InfantryArchetype.RifleGrunt));
            SavePixelPng("Assets/Art/Sprites/Enemies/enemy_rooftop_sniper.png", KhmerArtGenerator.BuildInfantryTexture(InfantryArchetype.RooftopSniper));
            SavePixelPng("Assets/Art/Sprites/Enemies/enemy_grenadier.png", KhmerArtGenerator.BuildInfantryTexture(InfantryArchetype.Grenadier));
            SavePixelPng("Assets/Art/Sprites/Enemies/enemy_heavy_shield.png", KhmerArtGenerator.BuildInfantryTexture(InfantryArchetype.HeavyShield));
            SavePixelPng("Assets/Art/Sprites/Enemies/enemy_mounted_turret.png", KhmerArtGenerator.BuildTurretTexture());
            SavePixelPng("Assets/Art/Sprites/Enemies/enemy_armored_jeep.png", KhmerArtGenerator.BuildJeepTexture());
            SavePixelPng("Assets/Art/Sprites/Enemies/boss_angkor_gunship.png", KhmerArtGenerator.BuildHelicopterTexture());
            SavePixelPng("Assets/Art/Sprites/Enemies/boss_temple_tank.png", KhmerArtGenerator.BuildBossTankTexture());

            SavePixelPng("Assets/Art/Sprites/Weapons/proj_bullet.png", KhmerArtGenerator.BuildBulletTexture(false));
            SavePixelPng("Assets/Art/Sprites/Weapons/proj_rocket.png", KhmerArtGenerator.BuildBulletTexture(true));
            SavePixelPng("Assets/Art/Sprites/Weapons/proj_angkor_fire_arrow.png", KhmerArtGenerator.BuildFireArrowTexture());
            SavePixelPng("Assets/Art/Sprites/Weapons/frag_grenade.png", KhmerArtGenerator.BuildGrenadeTexture());
            SavePixelPng("Assets/Art/Sprites/VFX/pixel_explosion.png", KhmerArtGenerator.BuildExplosionTexture());
            SavePixelPng("Assets/Art/Sprites/VFX/kampit_knife_slash.png", KhmerArtGenerator.BuildKnifeSlashTexture());

            AssetDatabase.Refresh();
        }

        private static void SavePixelPng(string assetPath, Texture2D tex)
        {
            string dir = Path.GetDirectoryName(assetPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            byte[] png = tex.EncodeToPNG();
            File.WriteAllBytes(assetPath, png);
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 16;
                importer.filterMode = FilterMode.Point;
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
        }

        private static void CreateScriptableObjectAssets()
        {
            EnsureDir("Assets/ScriptableObjects/Weapons");
            EnsureDir("Assets/ScriptableObjects/Difficulty");

            WeaponType[] weapons =
            {
                WeaponType.M60Rifle,
                WeaponType.HeavyMG,
                WeaponType.SpreadShotgun,
                WeaponType.RocketLauncher,
                WeaponType.KhmerFireBow
            };

            foreach (WeaponType wt in weapons)
            {
                string path = $"Assets/ScriptableObjects/Weapons/Weapon_{wt}.asset";
                if (AssetDatabase.LoadAssetAtPath<WeaponData>(path) == null)
                {
                    AssetDatabase.CreateAsset(WeaponData.CreateRuntimeDefault(wt), path);
                }
            }

            DifficultyLevel[] diffs =
            {
                DifficultyLevel.Recruit,
                DifficultyLevel.Commando,
                DifficultyLevel.RamboHardcore
            };

            foreach (DifficultyLevel dl in diffs)
            {
                string path = $"Assets/ScriptableObjects/Difficulty/Difficulty_{dl}.asset";
                if (AssetDatabase.LoadAssetAtPath<DifficultyConfig>(path) == null)
                {
                    AssetDatabase.CreateAsset(DifficultyConfig.CreateRuntimeDefault(dl), path);
                }
            }
        }

        private static void CreateScenesAndBuildSettings()
        {
            EnsureDir("Assets/Scenes");

            // 1. MainMenu Scene
            Scene menuScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            UnityEngine.Camera cam = camGo.AddComponent<UnityEngine.Camera>();
            cam.orthographic = true;
            cam.backgroundColor = new Color(0.14f, 0.10f, 0.16f);
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<PixelPerfectViewport>();

            GameObject menuCtrl = new GameObject("MainMenuController");
            menuCtrl.AddComponent<MainMenuController>();
            EditorSceneManager.SaveScene(menuScene, "Assets/Scenes/MainMenu.unity");

            // 2. Stage 1: Angkor Jungle Forest
            CreateStageScene("Assets/Scenes/Stage01_AngkorForest.unity", 1);

            // 3. Stage 2: Ancient Temple Outpost
            CreateStageScene("Assets/Scenes/Stage02_TempleOutpost.unity", 2);

            // Wire Unity Build Settings
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Stage01_AngkorForest.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Stage02_TempleOutpost.unity", true)
            };
        }

        private static void CreateStageScene(string scenePath, int stageNum)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(4f, 2.2f, -10f);
            UnityEngine.Camera cam = camGo.AddComponent<UnityEngine.Camera>();
            cam.orthographic = true;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<PixelPerfectViewport>();
            camGo.AddComponent<CameraController2D>();

            GameObject builderGo = new GameObject("AngkorStageBuilder");
            AngkorStageRuntimeBuilder builder = builderGo.AddComponent<AngkorStageRuntimeBuilder>();
            builder.StageNumber = stageNum;
            builder.AutoBuildOnStart = true;

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void EnsureDir(string dir)
        {
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        }
    }
}
#endif
