using System.Collections.Generic;
using UnityEngine;
using RamboGame.Data;
using RamboGame.Enemies;
using RamboGame.Level;

namespace RamboGame.Systems
{
    /// <summary>
    /// Procedural 16-bit retro pixel-art generator (FilterMode.Point, 16 PPU) creating:
    /// - Khmer-vibe Rambo hero (red-and-white checkered Khmer Krama headband & scarf, olive tactical vest, camo pants)
    /// - Golden Angkor Wat 5-tower sunset skyline parallax background
    /// - Cambodian jungle forest, sugar palms (Thnot), and mossy Ta Prohm sandstone ruins midground
    /// - Pixel tiles, enemies, turrets, vehicles, bosses, POW bamboo cages, red barrels, weapons, and pickups.
    /// </summary>
    public static class KhmerArtGenerator
    {
        public const float PixelPpu = 16f;
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static Sprite GetRamboIdleSprite() => GetOrCreate("rambo_idle", () => BuildRamboTexture(0));
        public static Sprite GetRamboRunSpriteA() => GetOrCreate("rambo_run_a", () => BuildRamboTexture(1));
        public static Sprite GetRamboRunSpriteB() => GetOrCreate("rambo_run_b", () => BuildRamboTexture(2));
        public static Sprite GetRamboJumpSprite() => GetOrCreate("rambo_jump", () => BuildRamboTexture(3));
        public static Sprite GetRamboCrouchSprite() => GetOrCreate("rambo_crouch", () => BuildRamboTexture(4));

        public static Sprite GetAngkorSkylineSprite() => GetOrCreate("bg_angkor_skyline", BuildAngkorSkylineTexture);
        public static Sprite GetForestMidgroundSprite() => GetOrCreate("bg_forest_mid", BuildForestMidgroundTexture);
        public static Sprite GetJungleForegroundSprite() => GetOrCreate("bg_jungle_fore", BuildJungleForegroundTexture);

        public static Sprite GetGroundTileSprite() => GetOrCreate("tile_angkor_ground", BuildAngkorGroundTile);
        public static Sprite GetPlatformTileSprite() => GetOrCreate("tile_bamboo_platform", BuildBambooPlatformTile);
        public static Sprite GetTempleWallSprite() => GetOrCreate("tile_temple_wall", BuildTempleWallTile);
        public static Sprite GetWaterTileSprite() => GetOrCreate("tile_jungle_water", BuildWaterTile);

        public static Sprite GetBulletSprite(bool explosive) => GetOrCreate(explosive ? "proj_rocket" : "proj_bullet", () => BuildBulletTexture(explosive));
        public static Sprite GetFireArrowSprite() => GetOrCreate("proj_fire_arrow", BuildFireArrowTexture);
        public static Sprite GetGrenadeSprite() => GetOrCreate("proj_grenade", BuildGrenadeTexture);
        public static Sprite GetExplosionSprite() => GetOrCreate("vfx_explosion", BuildExplosionTexture);
        public static Sprite GetSparkSprite() => GetOrCreate("vfx_spark", BuildSparkTexture);
        public static Sprite GetKnifeSlashSprite() => GetOrCreate("vfx_knife_slash", BuildKnifeSlashTexture);
        public static Sprite GetShellSprite() => GetOrCreate("vfx_shell", BuildShellTexture);

        public static Sprite GetEnemySprite(InfantryArchetype arch) => GetOrCreate($"enemy_{arch}", () => BuildInfantryTexture(arch));
        public static Sprite GetTurretSprite() => GetOrCreate("enemy_turret", BuildTurretTexture);
        public static Sprite GetLandmineSprite() => GetOrCreate("enemy_landmine", BuildLandmineTexture);
        public static Sprite GetJeepSprite() => GetOrCreate("enemy_jeep", BuildJeepTexture);
        public static Sprite GetHelicopterSprite() => GetOrCreate("enemy_heli", BuildHelicopterTexture);
        public static Sprite GetBossTankSprite() => GetOrCreate("enemy_boss_tank", BuildBossTankTexture);

        public static Sprite GetCheckpointSprite(bool lit) => GetOrCreate(lit ? "prop_checkpoint_lit" : "prop_checkpoint_off", () => BuildCheckpointTexture(lit));
        public static Sprite GetPropSprite(PropKind kind) => GetOrCreate($"prop_{kind}", () => BuildPropTexture(kind));
        public static Sprite GetPowCageSprite(bool freed) => GetOrCreate(freed ? "prop_pow_freed" : "prop_pow_cage", () => BuildPowCageTexture(freed));
        public static Sprite GetPickupSprite(PickupType type) => GetOrCreate($"pickup_{type}", () => BuildPickupTexture(type));

        public static Sprite GetOrCreate(string key, System.Func<Texture2D> factory)
        {
            if (Cache.TryGetValue(key, out Sprite existing) && existing != null)
            {
                return existing;
            }

            Texture2D tex = factory();
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.Apply(false, false);

            Sprite spr = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), PixelPpu);
            spr.name = key;
            Cache[key] = spr;
            return spr;
        }

        private static Texture2D CreateBlank(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color[] clear = new Color[w * h];
            tex.SetPixels(clear);
            return tex;
        }

        private static void FillRect(Texture2D tex, int x, int y, int w, int h, Color c)
        {
            for (int px = x; px < x + w; px++)
            {
                if (px < 0 || px >= tex.width) continue;
                for (int py = y; py < y + h; py++)
                {
                    if (py < 0 || py >= tex.height) continue;
                    tex.SetPixel(px, py, c);
                }
            }
        }

        private static void SetPx(Texture2D tex, int x, int y, Color c)
        {
            if (x >= 0 && x < tex.width && y >= 0 && y < tex.height)
            {
                tex.SetPixel(x, y, c);
            }
        }

        private static void DrawOutline(Texture2D tex, Color outline)
        {
            int w = tex.width;
            int h = tex.height;
            Color[] src = tex.GetPixels();
            Color[] dst = (Color[])src.Clone();

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (src[y * w + x].a > 0.1f) continue;
                    bool neighbor =
                        (x > 0 && src[y * w + (x - 1)].a > 0.1f) ||
                        (x < w - 1 && src[y * w + (x + 1)].a > 0.1f) ||
                        (y > 0 && src[(y - 1) * w + x].a > 0.1f) ||
                        (y < h - 1 && src[(y + 1) * w + x].a > 0.1f);
                    if (neighbor) dst[y * w + x] = outline;
                }
            }
            tex.SetPixels(dst);
        }

        /// <summary>
        /// 16-bit Khmer Rambo sprite (24x28): bronze skin, red-and-white checkered Khmer Krama headband
        /// with flowing scarf tail, krama neck scarf, olive vest, brass ammo belt, camo pants, M60 rifle.
        /// </summary>
        public static Texture2D BuildRamboTexture(int pose)
        {
            bool crouch = pose == 4;
            Texture2D tex = CreateBlank(24, 28);

            Color skin = new Color(0.76f, 0.52f, 0.34f);
            Color skinDark = new Color(0.58f, 0.37f, 0.22f);
            Color hair = new Color(0.10f, 0.09f, 0.10f);
            Color kramaRed = new Color(0.84f, 0.14f, 0.16f);
            Color kramaWhite = new Color(0.96f, 0.94f, 0.90f);
            Color vest = new Color(0.24f, 0.36f, 0.20f);
            Color vestLight = new Color(0.34f, 0.48f, 0.26f);
            Color ammoGold = new Color(0.92f, 0.76f, 0.22f);
            Color pants = new Color(0.20f, 0.28f, 0.17f);
            Color boot = new Color(0.18f, 0.14f, 0.11f);
            Color gunMetal = new Color(0.26f, 0.28f, 0.31f);
            Color gunHi = new Color(0.48f, 0.52f, 0.56f);

            int yOff = crouch ? -5 : 0;

            // Boots & legs
            if (pose == 1)
            {
                FillRect(tex, 6, 1, 3, 7, pants);
                FillRect(tex, 13, 2, 3, 6, pants);
                FillRect(tex, 5, 0, 4, 2, boot);
                FillRect(tex, 13, 1, 4, 2, boot);
            }
            else if (pose == 2)
            {
                FillRect(tex, 8, 2, 3, 6, pants);
                FillRect(tex, 11, 1, 3, 7, pants);
                FillRect(tex, 7, 1, 4, 2, boot);
                FillRect(tex, 11, 0, 4, 2, boot);
            }
            else if (pose == 3)
            {
                FillRect(tex, 6, 4, 4, 5, pants);
                FillRect(tex, 12, 3, 4, 5, pants);
                FillRect(tex, 6, 2, 4, 2, boot);
                FillRect(tex, 12, 1, 4, 2, boot);
            }
            else if (crouch)
            {
                FillRect(tex, 6, 1, 5, 4, pants);
                FillRect(tex, 11, 1, 5, 4, pants);
                FillRect(tex, 6, 0, 4, 2, boot);
                FillRect(tex, 12, 0, 4, 2, boot);
            }
            else
            {
                FillRect(tex, 7, 2, 3, 7, pants);
                FillRect(tex, 12, 2, 3, 7, pants);
                FillRect(tex, 7, 0, 3, 2, boot);
                FillRect(tex, 12, 0, 4, 2, boot);
            }

            // Torso / olive tactical vest + brass bandolier
            FillRect(tex, 7, 9 + yOff, 8, 8, vest);
            FillRect(tex, 8, 10 + yOff, 6, 6, vestLight);
            for (int i = 0; i < 6; i++)
            {
                SetPx(tex, 8 + i, 15 + yOff - i, ammoGold);
            }

            // Iconic Khmer Krama checkered scarf around neck
            for (int kx = 7; kx < 15; kx++)
            {
                SetPx(tex, kx, 16 + yOff, (kx % 2 == 0) ? kramaRed : kramaWhite);
                SetPx(tex, kx, 17 + yOff, (kx % 2 == 0) ? kramaWhite : kramaRed);
            }

            // Muscular bronze arms
            FillRect(tex, 5, 11 + yOff, 2, 5, skin);
            FillRect(tex, 15, 11 + yOff, 3, 4, skin);
            SetPx(tex, 5, 11 + yOff, skinDark);

            // Head & hair
            FillRect(tex, 8, 18 + yOff, 6, 6, skin);
            FillRect(tex, 8, 23 + yOff, 6, 3, hair);
            SetPx(tex, 12, 20 + yOff, hair); // eye

            // Iconic Khmer Krama checkered headband + trailing cloth tail!
            for (int hx = 7; hx < 15; hx++)
            {
                SetPx(tex, hx, 22 + yOff, (hx % 2 == 0) ? kramaRed : kramaWhite);
                SetPx(tex, hx, 23 + yOff, (hx % 2 == 0) ? kramaWhite : kramaRed);
            }
            int tailWave = (pose == 1 || pose == 3) ? 1 : 0;
            SetPx(tex, 6, 22 + yOff, kramaRed);
            SetPx(tex, 5, 21 + yOff + tailWave, kramaWhite);
            SetPx(tex, 4, 21 + yOff + tailWave, kramaRed);
            SetPx(tex, 3, 20 + yOff + tailWave, kramaWhite);

            // Heavy M60 rifle held forward
            FillRect(tex, 11, 11 + yOff, 11, 3, gunMetal);
            FillRect(tex, 13, 13 + yOff, 8, 1, gunHi);
            FillRect(tex, 14, 9 + yOff, 2, 2, ammoGold); // ammo box

            DrawOutline(tex, new Color(0.07f, 0.06f, 0.06f, 1f));
            return tex;
        }

        /// <summary>
        /// 16-bit Pixel Art Angkor Wat Golden Sunrise Skyline (320x180):
        /// Dithered tropical sunrise gradient, iconic 5 Angkor Wat lotus towers, temple gallery, and moat reflection.
        /// </summary>
        public static Texture2D BuildAngkorSkylineTexture()
        {
            int w = 320, h = 180;
            Texture2D tex = CreateBlank(w, h);

            Color[] skyBands =
            {
                new Color(0.20f, 0.14f, 0.30f),
                new Color(0.42f, 0.21f, 0.32f),
                new Color(0.72f, 0.34f, 0.22f),
                new Color(0.92f, 0.56f, 0.22f),
                new Color(0.98f, 0.78f, 0.38f)
            };

            // Classic 16-bit dithered sunrise sky
            for (int y = 42; y < h; y++)
            {
                float t = 1f - (float)(y - 42) / (h - 42);
                float scaled = t * (skyBands.Length - 1);
                int idx = Mathf.Clamp(Mathf.FloorToInt(scaled), 0, skyBands.Length - 2);
                float frac = scaled - idx;
                for (int x = 0; x < w; x++)
                {
                    bool dither = ((x + y) % 2 == 0) && frac > 0.35f && frac < 0.68f;
                    Color c = dither ? skyBands[idx + 1] : (frac >= 0.68f ? skyBands[idx + 1] : skyBands[idx]);
                    tex.SetPixel(x, y, c);
                }
            }

            // Tropical golden sun behind Angkor Wat's central tower
            int sunCx = 160, sunCy = 98, sunR = 26;
            Color sunCore = new Color(1f, 0.94f, 0.68f);
            Color sunRim = new Color(1f, 0.82f, 0.42f);
            for (int y = sunCy - sunR; y <= sunCy + sunR; y++)
            {
                for (int x = sunCx - sunR; x <= sunCx + sunR; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(sunCx, sunCy));
                    if (d <= sunR)
                    {
                        SetPx(tex, x, y, d < sunR - 4 ? sunCore : sunRim);
                    }
                }
            }

            // Distant misty jungle mountains
            Color hill = new Color(0.24f, 0.18f, 0.26f);
            for (int x = 0; x < w; x++)
            {
                int mh = 52 + Mathf.RoundToInt(Mathf.Sin(x * 0.03f) * 8f + Mathf.Cos(x * 0.07f) * 4f);
                FillRect(tex, x, 42, 1, mh - 42, hill);
            }

            // Iconic 5 Lotus-Bud Prang Towers of Angkor Wat + Stepped Galleries
            Color templeDark = new Color(0.15f, 0.12f, 0.17f);
            Color templeHighlight = new Color(0.32f, 0.23f, 0.24f);
            Color templeGoldTrim = new Color(0.68f, 0.46f, 0.24f);

            // Base outer gallery wall
            FillRect(tex, 64, 42, 192, 14, templeDark);
            FillRect(tex, 84, 56, 152, 11, templeDark);
            FillRect(tex, 108, 67, 104, 9, templeDark);

            // Draw the 5 prang towers (center tallest, flanked by two mid towers and two outer towers)
            DrawAngkorPrang(tex, 160, 76, 16, 48, templeDark, templeHighlight, templeGoldTrim); // Central main prang
            DrawAngkorPrang(tex, 126, 67, 12, 34, templeDark, templeHighlight, templeGoldTrim); // Inner left
            DrawAngkorPrang(tex, 194, 67, 12, 34, templeDark, templeHighlight, templeGoldTrim); // Inner right
            DrawAngkorPrang(tex, 92, 56, 10, 26, templeDark, templeHighlight, templeGoldTrim);  // Outer left
            DrawAngkorPrang(tex, 228, 56, 10, 26, templeDark, templeHighlight, templeGoldTrim); // Outer right

            // Gallery doorway silhouettes & lotus trim
            for (int gx = 72; gx < 248; gx += 12)
            {
                FillRect(tex, gx, 44, 4, 6, templeHighlight);
            }
            FillRect(tex, 64, 55, 192, 1, templeGoldTrim);

            // Angkor Wat Moat Reflection (bottom 42px)
            for (int y = 0; y < 42; y++)
            {
                int srcY = Mathf.Clamp(42 + (42 - y), 42, h - 1);
                for (int x = 0; x < w; x++)
                {
                    int rippleX = Mathf.Clamp(x + ((y % 4 == 0) ? 1 : -1), 0, w - 1);
                    Color refCol = tex.GetPixel(rippleX, srcY);
                    Color moatTint = new Color(0.14f, 0.20f, 0.28f);
                    Color blended = Color.Lerp(refCol, moatTint, 0.45f);
                    if (y % 5 == 0 && x % 7 < 3) blended = Color.Lerp(blended, sunRim, 0.28f);
                    tex.SetPixel(x, y, blended);
                }
            }

            return tex;
        }

        private static void DrawAngkorPrang(Texture2D tex, int cx, int baseY, int halfW, int height, Color body, Color hi, Color trim)
        {
            for (int dy = 0; dy < height; dy++)
            {
                float progress = (float)dy / height;
                // Stepped lotus-bud curve characteristic of Khmer prang architecture
                float lotusCurve = Mathf.Pow(1f - progress, 0.65f);
                int tierStep = (dy % 5 == 0) ? 1 : 0;
                int w = Mathf.Max(1, Mathf.RoundToInt(halfW * lotusCurve) + tierStep);
                FillRect(tex, cx - w, baseY + dy, w * 2 + 1, 1, body);
                if (w > 2)
                {
                    SetPx(tex, cx - w + 1, baseY + dy, hi);
                    if (dy % 6 == 0) FillRect(tex, cx - w + 1, baseY + dy, w * 2 - 1, 1, trim);
                }
            }
            // Spire finial tip
            FillRect(tex, cx, baseY + height, 1, 5, trim);
        }

        /// <summary>
        /// 16-bit Cambodian Jungle Forest & Ta Prohm Ancient Ruins Midground (320x140):
        /// Sugar palm (Thnot) trees, mossy sandstone temple arches, banyan roots, emerald forest canopy.
        /// </summary>
        public static Texture2D BuildForestMidgroundTexture()
        {
            int w = 320, h = 140;
            Texture2D tex = CreateBlank(w, h);

            Color forestBack = new Color(0.09f, 0.22f, 0.14f);
            Color forestMid = new Color(0.13f, 0.32f, 0.18f);
            Color forestHi = new Color(0.22f, 0.46f, 0.24f);
            Color trunk = new Color(0.20f, 0.14f, 0.10f);
            Color stone = new Color(0.32f, 0.30f, 0.26f);
            Color stoneDark = new Color(0.20f, 0.19f, 0.17f);
            Color moss = new Color(0.18f, 0.42f, 0.20f);

            // Rolling dense jungle bushline
            for (int x = 0; x < w; x++)
            {
                int top = 46 + Mathf.RoundToInt(Mathf.Sin(x * 0.06f) * 10f + Mathf.Cos(x * 0.14f) * 5f);
                FillRect(tex, x, 0, 1, top, forestBack);
                FillRect(tex, x, top - 6, 1, 6, forestMid);
                if (x % 3 == 0) SetPx(tex, x, top, forestHi);
            }

            // Cambodian Sugar Palm (Thnot) trees — iconic Cambodian forest skyline
            int[] palmX = { 26, 82, 148, 224, 286 };
            int[] palmH = { 92, 108, 98, 112, 95 };
            for (int i = 0; i < palmX.Length; i++)
            {
                int px = palmX[i];
                int ph = palmH[i];
                for (int y = 0; y < ph; y++)
                {
                    int curve = Mathf.RoundToInt(Mathf.Sin(y * 0.04f + i) * 3f);
                    FillRect(tex, px + curve, y, 3, 1, trunk);
                }
                int crownX = px + Mathf.RoundToInt(Mathf.Sin(ph * 0.04f + i) * 3f);
                // Fan-shaped sugar palm crown
                for (int angle = 0; angle < 360; angle += 30)
                {
                    float rad = angle * Mathf.Deg2Rad;
                    for (int r = 2; r < 14; r++)
                    {
                        int fx = crownX + Mathf.RoundToInt(Mathf.Cos(rad) * r);
                        int fy = ph + Mathf.RoundToInt(Mathf.Sin(rad) * r * 0.75f);
                        SetPx(tex, fx, fy, r < 8 ? forestMid : forestHi);
                    }
                }
            }

            // Ancient Ta Prohm mossy sandstone ruin archways
            int[] ruinX = { 48, 178 };
            for (int i = 0; i < ruinX.Length; i++)
            {
                int rx = ruinX[i];
                FillRect(tex, rx, 0, 10, 56, stone);
                FillRect(tex, rx + 30, 0, 10, 56, stone);
                FillRect(tex, rx - 4, 52, 48, 10, stone);
                FillRect(tex, rx + 4, 62, 32, 7, stoneDark);
                // Moss & hanging banyan roots
                FillRect(tex, rx - 2, 59, 44, 3, moss);
                for (int vx = rx + 6; vx < rx + 34; vx += 7)
                {
                    FillRect(tex, vx, 32, 2, 24, moss);
                }
            }

            return tex;
        }

        public static Texture2D BuildJungleForegroundTexture()
        {
            int w = 256, h = 64;
            Texture2D tex = CreateBlank(w, h);
            Color darkLeaf = new Color(0.07f, 0.18f, 0.10f, 0.92f);
            Color midLeaf = new Color(0.14f, 0.34f, 0.16f, 0.92f);

            for (int x = 0; x < w; x++)
            {
                int fernH = 10 + Mathf.RoundToInt(Mathf.Abs(Mathf.Sin(x * 0.12f)) * 12f);
                FillRect(tex, x, 0, 1, fernH, darkLeaf);
                if (x % 2 == 0) FillRect(tex, x, fernH - 3, 1, 3, midLeaf);
            }
            return tex;
        }

        public static Texture2D BuildAngkorGroundTile()
        {
            Texture2D tex = CreateBlank(16, 16);
            Color mossTop = new Color(0.20f, 0.50f, 0.22f);
            Color mossBright = new Color(0.32f, 0.64f, 0.28f);
            Color stone = new Color(0.42f, 0.37f, 0.30f);
            Color stoneDark = new Color(0.27f, 0.24f, 0.20f);
            Color mortar = new Color(0.16f, 0.14f, 0.12f);

            FillRect(tex, 0, 0, 16, 12, stone);
            FillRect(tex, 0, 12, 16, 4, mossTop);
            FillRect(tex, 0, 14, 16, 2, mossBright);

            // Carved Angkor sandstone brick seams
            FillRect(tex, 0, 6, 16, 1, mortar);
            FillRect(tex, 7, 6, 1, 6, mortar);
            FillRect(tex, 3, 0, 1, 6, mortar);
            FillRect(tex, 12, 0, 1, 6, mortar);
            FillRect(tex, 1, 7, 5, 2, stoneDark);
            FillRect(tex, 9, 1, 3, 2, stoneDark);
            return tex;
        }

        public static Texture2D BuildBambooPlatformTile()
        {
            Texture2D tex = CreateBlank(16, 16);
            Color bamboo = new Color(0.58f, 0.46f, 0.22f);
            Color bambooHi = new Color(0.74f, 0.62f, 0.32f);
            Color rope = new Color(0.32f, 0.22f, 0.12f);

            FillRect(tex, 0, 9, 16, 6, bamboo);
            FillRect(tex, 0, 13, 16, 2, bambooHi);
            FillRect(tex, 3, 9, 2, 6, rope);
            FillRect(tex, 11, 9, 2, 6, rope);
            return tex;
        }

        public static Texture2D BuildTempleWallTile()
        {
            Texture2D tex = CreateBlank(16, 16);
            Color stone = new Color(0.38f, 0.34f, 0.28f);
            Color carve = new Color(0.50f, 0.44f, 0.34f);
            Color dark = new Color(0.20f, 0.18f, 0.16f);

            FillRect(tex, 0, 0, 16, 16, stone);
            FillRect(tex, 0, 0, 16, 1, dark);
            FillRect(tex, 0, 8, 16, 1, dark);
            FillRect(tex, 2, 2, 12, 4, carve);
            FillRect(tex, 4, 10, 8, 4, carve);
            return tex;
        }

        public static Texture2D BuildWaterTile()
        {
            Texture2D tex = CreateBlank(16, 16);
            Color deep = new Color(0.10f, 0.28f, 0.40f, 0.9f);
            Color foam = new Color(0.45f, 0.78f, 0.85f, 0.95f);
            FillRect(tex, 0, 0, 16, 14, deep);
            FillRect(tex, 0, 13, 16, 2, foam);
            FillRect(tex, 2, 9, 5, 1, foam);
            FillRect(tex, 9, 5, 5, 1, foam);
            return tex;
        }

        public static Texture2D BuildInfantryTexture(InfantryArchetype arch)
        {
            Texture2D tex = CreateBlank(22, 26);
            Color skin = new Color(0.78f, 0.60f, 0.46f);
            Color uniform = arch switch
            {
                InfantryArchetype.RifleGrunt => new Color(0.38f, 0.24f, 0.22f),
                InfantryArchetype.RooftopSniper => new Color(0.22f, 0.30f, 0.34f),
                InfantryArchetype.Grenadier => new Color(0.46f, 0.32f, 0.16f),
                _ => new Color(0.26f, 0.28f, 0.32f)
            };
            Color helmet = arch == InfantryArchetype.HeavyShield
                ? new Color(0.18f, 0.20f, 0.24f)
                : new Color(0.22f, 0.28f, 0.18f);
            Color gun = new Color(0.20f, 0.20f, 0.22f);

            FillRect(tex, 7, 1, 3, 7, uniform);
            FillRect(tex, 12, 1, 3, 7, uniform);
            FillRect(tex, 7, 8, 8, 9, uniform);
            FillRect(tex, 8, 17, 6, 5, skin);
            FillRect(tex, 7, 21, 8, 3, helmet);
            FillRect(tex, 12, 11, 9, 2, gun);

            if (arch == InfantryArchetype.HeavyShield)
            {
                FillRect(tex, 17, 4, 3, 15, new Color(0.35f, 0.40f, 0.46f));
                FillRect(tex, 18, 14, 1, 3, new Color(0.9f, 0.2f, 0.2f));
            }

            DrawOutline(tex, new Color(0.08f, 0.06f, 0.06f, 1f));
            return tex;
        }

        public static Texture2D BuildTurretTexture()
        {
            Texture2D tex = CreateBlank(26, 20);
            FillRect(tex, 3, 0, 20, 8, new Color(0.32f, 0.30f, 0.26f));
            FillRect(tex, 6, 8, 14, 8, new Color(0.24f, 0.30f, 0.22f));
            FillRect(tex, 16, 11, 9, 3, new Color(0.18f, 0.18f, 0.20f));
            FillRect(tex, 11, 13, 4, 2, new Color(0.95f, 0.22f, 0.18f));
            DrawOutline(tex, Color.black);
            return tex;
        }

        public static Texture2D BuildLandmineTexture()
        {
            Texture2D tex = CreateBlank(14, 8);
            FillRect(tex, 2, 0, 10, 4, new Color(0.24f, 0.28f, 0.22f));
            FillRect(tex, 5, 4, 4, 2, new Color(0.95f, 0.2f, 0.15f));
            DrawOutline(tex, Color.black);
            return tex;
        }

        public static Texture2D BuildJeepTexture()
        {
            Texture2D tex = CreateBlank(44, 24);
            Color body = new Color(0.26f, 0.34f, 0.20f);
            Color dark = new Color(0.15f, 0.18f, 0.14f);
            Color wheel = new Color(0.12f, 0.12f, 0.12f);

            FillRect(tex, 4, 6, 36, 9, body);
            FillRect(tex, 12, 15, 18, 6, dark);
            FillRect(tex, 18, 18, 14, 3, new Color(0.22f, 0.22f, 0.24f)); // mounted MG
            FillRect(tex, 7, 1, 8, 7, wheel);
            FillRect(tex, 29, 1, 8, 7, wheel);
            DrawOutline(tex, Color.black);
            return tex;
        }

        public static Texture2D BuildHelicopterTexture()
        {
            Texture2D tex = CreateBlank(56, 28);
            Color hull = new Color(0.24f, 0.30f, 0.22f);
            Color glass = new Color(0.35f, 0.72f, 0.85f);
            Color rotor = new Color(0.16f, 0.16f, 0.18f);
            Color red = new Color(0.88f, 0.20f, 0.16f);

            FillRect(tex, 4, 23, 48, 2, rotor);  // main rotor
            FillRect(tex, 25, 19, 4, 4, rotor);  // mast
            FillRect(tex, 14, 7, 28, 12, hull);  // fuselage
            FillRect(tex, 2, 12, 14, 5, hull);   // tail boom
            FillRect(tex, 2, 11, 3, 9, red);     // tail fin
            FillRect(tex, 32, 11, 9, 6, glass);  // cockpit
            FillRect(tex, 22, 4, 16, 3, rotor);  // skids + rocket pod
            FillRect(tex, 36, 5, 8, 3, red);
            DrawOutline(tex, Color.black);
            return tex;
        }

        public static Texture2D BuildBossTankTexture()
        {
            Texture2D tex = CreateBlank(58, 32);
            Color armor = new Color(0.28f, 0.32f, 0.24f);
            Color tread = new Color(0.14f, 0.14f, 0.15f);
            Color cannon = new Color(0.22f, 0.24f, 0.26f);
            Color core = new Color(0.95f, 0.25f, 0.15f);

            FillRect(tex, 4, 1, 50, 9, tread);
            FillRect(tex, 8, 10, 42, 10, armor);
            FillRect(tex, 16, 20, 24, 9, armor);
            FillRect(tex, 38, 23, 18, 4, cannon);
            FillRect(tex, 24, 22, 6, 4, core);
            DrawOutline(tex, Color.black);
            return tex;
        }

        public static Texture2D BuildCheckpointTexture(bool lit)
        {
            Texture2D tex = CreateBlank(16, 32);
            Color stone = new Color(0.46f, 0.40f, 0.32f);
            Color flame = lit ? new Color(1f, 0.82f, 0.22f) : new Color(0.25f, 0.24f, 0.24f);
            FillRect(tex, 4, 0, 8, 22, stone);
            FillRect(tex, 2, 20, 12, 4, stone);
            FillRect(tex, 5, 24, 6, 6, flame);
            DrawOutline(tex, Color.black);
            return tex;
        }

        public static Texture2D BuildPropTexture(PropKind kind)
        {
            Texture2D tex = CreateBlank(18, 20);
            if (kind == PropKind.ExplosiveBarrel)
            {
                FillRect(tex, 3, 1, 12, 18, new Color(0.84f, 0.16f, 0.14f));
                FillRect(tex, 3, 6, 12, 2, new Color(0.96f, 0.80f, 0.18f));
                FillRect(tex, 3, 13, 12, 2, new Color(0.96f, 0.80f, 0.18f));
            }
            else if (kind == PropKind.SandstoneBarricade)
            {
                FillRect(tex, 1, 1, 16, 14, new Color(0.52f, 0.45f, 0.35f));
                FillRect(tex, 1, 13, 16, 3, new Color(0.24f, 0.50f, 0.22f));
            }
            else
            {
                FillRect(tex, 2, 1, 14, 15, new Color(0.58f, 0.38f, 0.18f));
                FillRect(tex, 4, 3, 10, 11, new Color(0.46f, 0.29f, 0.14f));
            }
            DrawOutline(tex, Color.black);
            return tex;
        }

        public static Texture2D BuildPowCageTexture(bool freed)
        {
            Texture2D tex = CreateBlank(22, 26);
            Color skin = new Color(0.76f, 0.54f, 0.36f);
            Color shirt = new Color(0.88f, 0.84f, 0.72f);
            Color krama = new Color(0.82f, 0.16f, 0.18f);
            Color bamboo = new Color(0.62f, 0.50f, 0.22f);

            // Captive ally inside
            FillRect(tex, 8, 2, 6, 10, shirt);
            FillRect(tex, 9, 12, 4, 4, skin);
            FillRect(tex, 8, 10, 6, 2, krama);

            if (!freed)
            {
                FillRect(tex, 2, 0, 18, 2, bamboo);
                FillRect(tex, 2, 22, 18, 2, bamboo);
                for (int x = 3; x <= 18; x += 4)
                {
                    FillRect(tex, x, 2, 2, 20, bamboo);
                }
            }
            DrawOutline(tex, Color.black);
            return tex;
        }

        public static Texture2D BuildPickupTexture(PickupType type)
        {
            Texture2D tex = CreateBlank(16, 16);
            Color bg = type switch
            {
                PickupType.Medkit => new Color(0.95f, 0.95f, 0.95f),
                PickupType.ExtraLife => new Color(0.95f, 0.78f, 0.18f),
                PickupType.ShieldBuff => new Color(0.25f, 0.78f, 0.96f),
                PickupType.GrenadePack => new Color(0.24f, 0.56f, 0.24f),
                _ => new Color(0.82f, 0.20f, 0.16f)
            };
            Color sym = type == PickupType.Medkit ? new Color(0.90f, 0.14f, 0.14f) : new Color(1f, 0.92f, 0.35f);

            FillRect(tex, 2, 2, 12, 12, bg);
            FillRect(tex, 6, 4, 4, 8, sym);
            FillRect(tex, 4, 6, 8, 4, sym);
            DrawOutline(tex, Color.black);
            return tex;
        }

        public static Texture2D BuildBulletTexture(bool explosive)
        {
            Texture2D tex = explosive ? CreateBlank(12, 6) : CreateBlank(8, 4);
            if (explosive)
            {
                FillRect(tex, 2, 1, 7, 4, new Color(0.32f, 0.36f, 0.26f));
                FillRect(tex, 8, 2, 3, 2, new Color(0.95f, 0.28f, 0.14f));
                FillRect(tex, 0, 2, 2, 2, new Color(1f, 0.85f, 0.22f));
            }
            else
            {
                FillRect(tex, 1, 1, 6, 2, new Color(1f, 0.95f, 0.45f));
            }
            return tex;
        }

        public static Texture2D BuildFireArrowTexture()
        {
            Texture2D tex = CreateBlank(14, 5);
            FillRect(tex, 1, 2, 9, 1, new Color(0.65f, 0.48f, 0.22f));
            FillRect(tex, 9, 1, 4, 3, new Color(1f, 0.48f, 0.10f));
            SetPx(tex, 12, 2, new Color(1f, 0.94f, 0.38f));
            return tex;
        }

        public static Texture2D BuildGrenadeTexture()
        {
            Texture2D tex = CreateBlank(10, 10);
            FillRect(tex, 2, 1, 6, 7, new Color(0.24f, 0.42f, 0.20f));
            FillRect(tex, 4, 8, 2, 2, new Color(0.75f, 0.72f, 0.32f));
            DrawOutline(tex, Color.black);
            return tex;
        }

        public static Texture2D BuildExplosionTexture()
        {
            Texture2D tex = CreateBlank(24, 24);
            for (int y = 0; y < 24; y++)
            {
                for (int x = 0; x < 24; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(11.5f, 11.5f));
                    if (d < 5f) SetPx(tex, x, y, new Color(1f, 0.98f, 0.72f));
                    else if (d < 8.5f) SetPx(tex, x, y, new Color(1f, 0.62f, 0.12f));
                    else if (d < 11f && ((x + y) % 2 == 0)) SetPx(tex, x, y, new Color(0.88f, 0.22f, 0.08f));
                }
            }
            return tex;
        }

        public static Texture2D BuildSparkTexture()
        {
            Texture2D tex = CreateBlank(10, 10);
            FillRect(tex, 4, 1, 2, 8, Color.white);
            FillRect(tex, 1, 4, 8, 2, Color.white);
            return tex;
        }

        public static Texture2D BuildKnifeSlashTexture()
        {
            Texture2D tex = CreateBlank(18, 18);
            for (int i = 2; i < 15; i++)
            {
                int x = Mathf.RoundToInt(4 + Mathf.Sin(i * 0.22f) * 9f);
                FillRect(tex, x, i, 3, 2, new Color(1f, 0.96f, 0.80f));
            }
            return tex;
        }

        public static Texture2D BuildShellTexture()
        {
            Texture2D tex = CreateBlank(4, 2);
            FillRect(tex, 0, 0, 4, 2, new Color(0.95f, 0.78f, 0.22f));
            return tex;
        }
    }
}
