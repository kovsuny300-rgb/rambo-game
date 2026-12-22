using System.Collections.Generic;
using UnityEngine;
using RamboGame.Audio;
using RamboGame.Camera;
using RamboGame.Combat;
using RamboGame.Data;
using RamboGame.Enemies;
using RamboGame.Player;
using RamboGame.Systems;
using RamboGame.UI;

namespace RamboGame.Level
{
    /// <summary>
    /// Assembles complete, richly detailed 16-bit pixel Angkor Forest (Stage 1)
    /// and Ancient Temple Outpost (Stage 2) layouts at scene start so every sprite,
    /// parallax Angkor Wat layer, enemy, boss arena, checkpoint, barrel, and POW cage
    /// works cleanly with zero missing Inspector references.
    /// </summary>
    public class AngkorStageRuntimeBuilder : MonoBehaviour
    {
        public int StageNumber = 1;
        public bool AutoBuildOnStart = true;

        private void Start()
        {
            if (AutoBuildOnStart)
            {
                BuildStage(StageNumber);
            }
        }

        public void BuildStage(int stage)
        {
            StageNumber = stage;
            GameManager gm = GameManager.EnsureInstance();
            AudioManager.EnsureInstance();
            ProjectilePool.EnsureInstance();

            Transform root = new GameObject($"Stage0{stage}_World").transform;

            // 1. Setup Pixel-Perfect 16-Bit Camera
            UnityEngine.Camera cam = UnityEngine.Camera.main;
            if (cam == null)
            {
                GameObject camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<UnityEngine.Camera>();
                camGo.AddComponent<AudioListener>();
            }
            cam.transform.position = new Vector3(4f, 2.2f, -10f);
            cam.backgroundColor = stage == 1
                ? new Color(0.18f, 0.13f, 0.24f)
                : new Color(0.11f, 0.14f, 0.19f);

            PixelPerfectViewport ppv = cam.GetComponent<PixelPerfectViewport>();
            if (ppv == null) ppv = cam.gameObject.AddComponent<PixelPerfectViewport>();
            ppv.PixelsPerUnit = 16;
            ppv.ReferenceVerticalPixels = 180;
            ppv.ApplyPixelSettings();

            CameraController2D camCtrl = cam.GetComponent<CameraController2D>();
            if (camCtrl == null) camCtrl = cam.gameObject.AddComponent<CameraController2D>();
            camCtrl.MinBounds = new Vector2(0f, 1.5f);
            camCtrl.MaxBounds = new Vector2(118f, 8.5f);

            // 2. Multi-Layer Angkor Wat & Cambodian Forest Parallax Backdrop
            BuildAngkorParallax(root, stage);

            // 3. HUD Controller
            if (FindFirstObjectByType<HudController>() == null)
            {
                GameObject hudGo = new GameObject("HudController");
                hudGo.AddComponent<HudController>();
            }

            // 4. Spawn Khmer Rambo Player
            RamboController player = FindFirstObjectByType<RamboController>();
            if (player == null)
            {
                GameObject pGo = new GameObject("KhmerRambo");
                pGo.tag = "Player";
                pGo.transform.position = new Vector3(2.5f, 1.6f, 0f);
                player = pGo.AddComponent<RamboController>();
                pGo.AddComponent<WeaponSystem>();
            }
            camCtrl.Target = player.transform;

            // 5. Build Stage Terrain, Platforms, Enemies, POWs, Checkpoints, and Boss Courtyard
            if (stage == 1)
            {
                BuildStage1AngkorForest(root, gm);
                GameEvents.RaiseStatusBanner("STAGE 1: ANGKOR JUNGLE FOREST — RESCUE THE POWs!");
            }
            else
            {
                BuildStage2TempleOutpost(root, gm);
                GameEvents.RaiseStatusBanner("STAGE 2: ANCIENT TEMPLE OUTPOST — DESTROY THE FORTRESS TANK!");
            }
        }

        private void BuildAngkorParallax(Transform root, int stage)
        {
            Transform bgRoot = new GameObject("Parallax_AngkorWat").transform;
            bgRoot.SetParent(root, false);

            // Layer 1: Golden Angkor Wat 5-Tower Skyline (tiles seamlessly across the horizon)
            Sprite skySpr = KhmerArtGenerator.GetAngkorSkylineSprite();
            for (int i = -1; i <= 2; i++)
            {
                GameObject tile = new GameObject($"AngkorSkyline_{i}");
                tile.transform.SetParent(bgRoot, false);
                tile.transform.position = new Vector3(i * 20f + 10f, 3.0f, 5f);
                SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
                sr.sprite = skySpr;
                sr.sortingOrder = -30;
                if (stage == 2) sr.color = new Color(0.82f, 0.72f, 0.88f, 1f);
                ParallaxBackground pb = tile.AddComponent<ParallaxBackground>();
                pb.ParallaxFactorX = 0.85f;
                pb.ParallaxFactorY = 0.90f;
            }

            // Layer 2: Cambodian Forest, Sugar Palms (Thnot) & Ta Prohm Ancient Ruins
            Sprite midSpr = KhmerArtGenerator.GetForestMidgroundSprite();
            for (int i = -1; i <= 2; i++)
            {
                GameObject tile = new GameObject($"CambodianForest_{i}");
                tile.transform.SetParent(bgRoot, false);
                tile.transform.position = new Vector3(i * 20f + 10f, 2.2f, 3f);
                SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
                sr.sprite = midSpr;
                sr.sortingOrder = -20;
                ParallaxBackground pb = tile.AddComponent<ParallaxBackground>();
                pb.ParallaxFactorX = 0.55f;
                pb.ParallaxFactorY = 0.75f;
            }

            // Layer 3: Foreground Tropical Ferns
            Sprite foreSpr = KhmerArtGenerator.GetJungleForegroundSprite();
            for (int i = -1; i <= 3; i++)
            {
                GameObject tile = new GameObject($"JungleFerns_{i}");
                tile.transform.SetParent(bgRoot, false);
                tile.transform.position = new Vector3(i * 16f + 8f, -1.6f, -1f);
                SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
                sr.sprite = foreSpr;
                sr.sortingOrder = 16;
                ParallaxBackground pb = tile.AddComponent<ParallaxBackground>();
                pb.ParallaxFactorX = 0.15f;
                pb.ParallaxFactorY = 0.35f;
            }
        }

        private void BuildStage1AngkorForest(Transform root, GameManager gm)
        {
            // Ground Segments (with a jungle river gap between x=36 and x=44 bridged by bamboo!)
            CreateGroundSpan(root, -4f, 36f, -0.5f, 2.0f);
            CreateWaterPit(root, 36f, 44f, -1.6f);
            CreateOneWayPlatform(root, 37f, 43f, 0.8f); // Bamboo river bridge!
            CreateGroundSpan(root, 44f, 82f, -0.5f, 2.0f);
            CreateWaterPit(root, 82f, 88f, -1.6f);
            CreateOneWayPlatform(root, 83f, 87f, 1.3f);
            CreateGroundSpan(root, 88f, 132f, -0.5f, 2.0f); // Angkor Temple Boss Courtyard!

            // Left/Right Invisible World Walls
            CreateBoundaryWall(root, -3.5f, 4f);
            CreateBoundaryWall(root, 128.5f, 4f);

            // Elevated One-Way Bamboo Platforms & Ancient Sandstone Ledges
            CreateOneWayPlatform(root, 11f, 17f, 2.5f);
            CreateOneWayPlatform(root, 24f, 31f, 3.0f);
            CreateOneWayPlatform(root, 50f, 57f, 2.6f);
            CreateOneWayPlatform(root, 59f, 66f, 4.3f);
            CreateOneWayPlatform(root, 72f, 78f, 2.8f);
            CreateOneWayPlatform(root, 96f, 102f, 2.6f);
            CreateOneWayPlatform(root, 113f, 119f, 2.6f);

            // Checkpoints (Angkor Temple Lantern Pillars)
            CreateCheckpoint(root, 46f, 1.5f);
            CreateCheckpoint(root, 91f, 1.5f);

            // Destructible Crates, Sandstone Cover & Chain-Reaction Red Barrels
            CreateProp(root, 10f, 1.1f, PropKind.WoodenCrate, true, PickupType.HeavyMG);
            CreateProp(root, 20f, 1.1f, PropKind.ExplosiveBarrel, false, PickupType.AmmoRefill);
            CreateProp(root, 21.3f, 1.1f, PropKind.ExplosiveBarrel, false, PickupType.AmmoRefill);
            CreateProp(root, 33f, 1.1f, PropKind.SandstoneBarricade, false, PickupType.AmmoRefill);
            CreateProp(root, 54f, 1.1f, PropKind.ExplosiveBarrel, false, PickupType.AmmoRefill);
            CreateProp(root, 68f, 1.1f, PropKind.WoodenCrate, true, PickupType.Medkit);
            CreateProp(root, 94f, 1.1f, PropKind.WoodenCrate, true, PickupType.RocketLauncher);
            CreateProp(root, 105f, 1.1f, PropKind.ExplosiveBarrel, false, PickupType.AmmoRefill);

            // 3 POW Bamboo Cages to Rescue!
            CreatePowCage(root, 14f, 3.5f, PickupType.KhmerFireBow);
            CreatePowCage(root, 62f, 5.3f, PickupType.SpreadShotgun);
            CreatePowCage(root, 90f, 1.3f, PickupType.ShieldBuff);
            gm.RegisterStagePowCount(3);

            // Extra Pickups
            PickupItem.Spawn(new Vector3(28f, 4.0f, 0f), PickupType.GrenadePack);
            PickupItem.Spawn(new Vector3(75f, 3.8f, 0f), PickupType.Medkit);
            PickupItem.Spawn(new Vector3(99f, 3.6f, 0f), PickupType.ExtraLife);

            // Infantry, Snipers, Grenadiers, Heavies, Turrets, Mines & Jeep Ambush
            CreateInfantry(root, 15f, 1.3f, InfantryArchetype.RifleGrunt);
            CreateInfantry(root, 21f, 1.3f, InfantryArchetype.RifleGrunt);
            CreateInfantry(root, 27f, 4.0f, InfantryArchetype.RooftopSniper);
            CreateLandmine(root, 29f, 0.7f);
            CreateTurret(root, 34.5f, 1.1f);

            CreateInfantry(root, 52f, 3.6f, InfantryArchetype.Grenadier);
            CreateInfantry(root, 56f, 1.3f, InfantryArchetype.HeavyShield);
            CreateLandmine(root, 63f, 0.7f);
            CreateInfantry(root, 64f, 5.3f, InfantryArchetype.RooftopSniper);

            // Armored Jeep Ambush
            EnemyVehicle jeep = CreateVehicle(root, 76f, 1.35f, VehicleType.ArmoredJeep);
            CreateArenaLock(root, 68f, new Vector2(6f, 1.8f), "JUNGLE AMBUSH — DESTROY THE ARMORED JEEP!", new EnemyBase[] { jeep }, null, false);

            // Stage 1 Boss Arena: Angkor Iron Gunship in the Angkor Wat Temple Courtyard!
            BossController gunship = CreateBoss(root, 114f, 5.6f, BossArchetype.AngkorGunship);
            CreateArenaLock(root, 98f, new Vector2(10f, 2.2f), "ANGKOR COURTYARD — DEFEAT THE IRON GUNSHIP!", null, gunship, true);
        }

        private void BuildStage2TempleOutpost(Transform root, GameManager gm)
        {
            CreateGroundSpan(root, -4f, 48f, -0.5f, 2.0f);
            CreateWaterPit(root, 48f, 55f, -1.6f);
            CreateOneWayPlatform(root, 49f, 54f, 1.2f);
            CreateGroundSpan(root, 55f, 132f, -0.5f, 2.0f);

            CreateBoundaryWall(root, -3.5f, 4f);
            CreateBoundaryWall(root, 128.5f, 4f);

            // Multi-tier Ancient Temple Terraces
            CreateOneWayPlatform(root, 12f, 20f, 2.6f);
            CreateOneWayPlatform(root, 22f, 30f, 4.4f);
            CreateOneWayPlatform(root, 34f, 44f, 2.8f);
            CreateOneWayPlatform(root, 60f, 70f, 2.8f);
            CreateOneWayPlatform(root, 72f, 82f, 4.5f);
            CreateOneWayPlatform(root, 98f, 105f, 2.8f);
            CreateOneWayPlatform(root, 114f, 121f, 2.8f);

            CreateCheckpoint(root, 57f, 1.5f);
            CreateCheckpoint(root, 93f, 1.5f);

            CreateProp(root, 9f, 1.1f, PropKind.WoodenCrate, true, PickupType.SpreadShotgun);
            CreateProp(root, 25f, 1.1f, PropKind.ExplosiveBarrel, false, PickupType.AmmoRefill);
            CreateProp(root, 39f, 1.1f, PropKind.SandstoneBarricade, false, PickupType.AmmoRefill);
            CreateProp(root, 65f, 1.1f, PropKind.ExplosiveBarrel, false, PickupType.AmmoRefill);
            CreateProp(root, 95f, 1.1f, PropKind.WoodenCrate, true, PickupType.RocketLauncher);

            CreatePowCage(root, 26f, 5.4f, PickupType.KhmerFireBow);
            CreatePowCage(root, 76f, 5.5f, PickupType.HeavyMG);
            CreatePowCage(root, 91f, 1.3f, PickupType.Medkit);
            gm.RegisterStagePowCount(3);

            PickupItem.Spawn(new Vector3(40f, 3.8f, 0f), PickupType.ShieldBuff);
            PickupItem.Spawn(new Vector3(101f, 3.8f, 0f), PickupType.GrenadePack);

            CreateInfantry(root, 16f, 3.6f, InfantryArchetype.RifleGrunt);
            CreateInfantry(root, 24f, 1.3f, InfantryArchetype.HeavyShield);
            CreateInfantry(root, 28f, 5.4f, InfantryArchetype.RooftopSniper);
            CreateTurret(root, 42f, 1.1f);
            CreateLandmine(root, 35f, 0.7f);

            CreateInfantry(root, 64f, 3.8f, InfantryArchetype.Grenadier);
            CreateInfantry(root, 75f, 1.3f, InfantryArchetype.HeavyShield);
            CreateTurret(root, 84f, 1.1f);

            EnemyVehicle heli = CreateVehicle(root, 77f, 5.6f, VehicleType.PatrolHelicopter);
            CreateArenaLock(root, 68f, new Vector2(8f, 2.2f), "OUTPOST AIR RAID — SHOOT DOWN THE PATROL CHOPPER!", new EnemyBase[] { heli }, null, false);

            // Stage 2 Final Boss: Temple Fortress Tank!
            BossController tank = CreateBoss(root, 116f, 1.85f, BossArchetype.TempleHeavyTank);
            CreateArenaLock(root, 99f, new Vector2(10f, 2.0f), "FINAL BOSS — DESTROY THE TEMPLE FORTRESS TANK!", null, tank, true);
        }

        private void CreateGroundSpan(Transform root, float xStart, float xEnd, float yCenter, float height)
        {
            float width = xEnd - xStart;
            GameObject go = new GameObject($"Ground_{xStart}_{xEnd}");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(xStart + width * 0.5f, yCenter, 0f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = KhmerArtGenerator.GetGroundTileSprite();
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(width, height);
            sr.sortingOrder = 0;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(width, height);
        }

        private void CreateOneWayPlatform(Transform root, float xStart, float xEnd, float yCenter)
        {
            float width = xEnd - xStart;
            GameObject go = new GameObject($"BambooPlatform_{xStart}_{xEnd}");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(xStart + width * 0.5f, yCenter, 0f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = KhmerArtGenerator.GetPlatformTileSprite();
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(width, 0.5f);
            sr.sortingOrder = 2;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(width, 0.35f);
            col.usedByEffector = true;

            PlatformEffector2D eff = go.AddComponent<PlatformEffector2D>();
            eff.useOneWay = true;
            eff.surfaceArc = 160f;
        }

        private void CreateWaterPit(Transform root, float xStart, float xEnd, float yCenter)
        {
            float width = xEnd - xStart;
            GameObject go = new GameObject($"JungleRiver_{xStart}_{xEnd}");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(xStart + width * 0.5f, yCenter, 0f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = KhmerArtGenerator.GetWaterTileSprite();
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(width, 1.5f);
            sr.sortingOrder = 1;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(width, 1.2f);
            col.isTrigger = true;
            go.AddComponent<HazardZone>();
        }

        private void CreateBoundaryWall(Transform root, float x, float y)
        {
            GameObject wall = new GameObject($"BoundaryWall_{x}");
            wall.transform.SetParent(root, false);
            wall.transform.position = new Vector3(x, y, 0f);
            BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1f, 20f);
        }

        private void CreateCheckpoint(Transform root, float x, float y)
        {
            GameObject go = new GameObject($"Checkpoint_{x}");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, y, 0f);
            go.AddComponent<Checkpoint>();
        }

        private void CreateProp(Transform root, float x, float y, PropKind kind, bool dropLoot, PickupType loot)
        {
            GameObject go = new GameObject($"Prop_{kind}_{x}");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, y, 0f);
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.0f, 1.15f);
            DestructibleProp prop = go.AddComponent<DestructibleProp>();
            prop.Kind = kind;
            prop.DropPickupOnBreak = dropLoot;
            prop.DropType = loot;
            prop.ConfigureVisual();
        }

        private void CreatePowCage(Transform root, float x, float y, PickupType reward)
        {
            GameObject go = new GameObject($"PowCage_{x}");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, y, 0f);
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.25f, 1.5f);
            PowHostage pow = go.AddComponent<PowHostage>();
            pow.RewardPickup = reward;
        }

        private InfantryEnemy CreateInfantry(Transform root, float x, float y, InfantryArchetype arch)
        {
            GameObject go = new GameObject($"Enemy_{arch}_{x}");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, y, 0f);
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.85f, 1.45f);
            InfantryEnemy e = go.AddComponent<InfantryEnemy>();
            e.Archetype = arch;
            e.ConfigureArchetype();
            return e;
        }

        private MountedTurret CreateTurret(Transform root, float x, float y)
        {
            GameObject go = new GameObject($"MountedTurret_{x}");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, y, 0f);
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.4f, 1.15f);
            return go.AddComponent<MountedTurret>();
        }

        private void CreateLandmine(Transform root, float x, float y)
        {
            GameObject go = new GameObject($"Landmine_{x}");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, y, 0f);
            go.AddComponent<JungleLandmine>();
        }

        private EnemyVehicle CreateVehicle(Transform root, float x, float y, VehicleType type)
        {
            GameObject go = new GameObject($"Vehicle_{type}_{x}");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, y, 0f);
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = type == VehicleType.ArmoredJeep ? new Vector2(2.6f, 1.4f) : new Vector2(3.2f, 1.6f);
            EnemyVehicle v = go.AddComponent<EnemyVehicle>();
            v.Type = type;
            v.ConfigureVehicle();
            return v;
        }

        private BossController CreateBoss(Transform root, float x, float y, BossArchetype type)
        {
            GameObject go = new GameObject($"Boss_{type}");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, y, 0f);
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = type == BossArchetype.AngkorGunship ? new Vector2(3.4f, 1.7f) : new Vector2(3.6f, 2.0f);
            BossController b = go.AddComponent<BossController>();
            b.BossType = type;
            b.ConfigureBossVisual();
            return b;
        }

        private void CreateArenaLock(Transform root, float x, Vector2 centerOffset, string banner, EnemyBase[] enemies, BossController boss, bool bossMusic)
        {
            GameObject go = new GameObject($"ArenaLock_{x}");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, 2.5f, 0f);
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(1.5f, 10f);
            col.isTrigger = true;

            ArenaLockZone zone = go.AddComponent<ArenaLockZone>();
            zone.ArenaCenterOffset = centerOffset;
            zone.ArenaBanner = banner;
            zone.RequiredEnemies = enemies;
            zone.Boss = boss;
            zone.SwitchToBossMusic = bossMusic;
        }
    }
}
