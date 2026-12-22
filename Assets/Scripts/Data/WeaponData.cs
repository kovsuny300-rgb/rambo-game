using UnityEngine;

namespace RamboGame.Data
{
    [CreateAssetMenu(fileName = "WeaponData", menuName = "Rambo Angkor/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        public string DisplayName = "M60 Rifle";
        public WeaponType Type = WeaponType.M60Rifle;
        public int Damage = 15;
        public float FireRate = 7.5f;
        public float ProjectileSpeed = 18f;
        public int PelletsPerShot = 1;
        public float SpreadAngle = 2f;
        public int MaxAmmo = 0;
        public bool InfiniteAmmo = true;
        public bool IsExplosive = false;
        public float ExplosionRadius = 0f;
        public float ProjectileLifetime = 2.0f;
        public Color ProjectileColor = new Color(1f, 0.9f, 0.35f, 1f);
        public SfxType FireSfx = SfxType.RifleShot;

        public static WeaponData CreateRuntimeDefault(WeaponType type)
        {
            WeaponData data = CreateInstance<WeaponData>();
            data.Type = type;

            switch (type)
            {
                case WeaponType.M60Rifle:
                    data.DisplayName = "M60 RIFLE";
                    data.Damage = 15;
                    data.FireRate = 7.5f;
                    data.ProjectileSpeed = 19f;
                    data.PelletsPerShot = 1;
                    data.SpreadAngle = 2f;
                    data.MaxAmmo = 0;
                    data.InfiniteAmmo = true;
                    data.IsExplosive = false;
                    data.ExplosionRadius = 0f;
                    data.ProjectileColor = new Color(1f, 0.92f, 0.38f, 1f);
                    data.FireSfx = SfxType.RifleShot;
                    break;

                case WeaponType.HeavyMG:
                    data.DisplayName = "HEAVY MG";
                    data.Damage = 20;
                    data.FireRate = 12f;
                    data.ProjectileSpeed = 22f;
                    data.PelletsPerShot = 1;
                    data.SpreadAngle = 4f;
                    data.MaxAmmo = 120;
                    data.InfiniteAmmo = false;
                    data.IsExplosive = false;
                    data.ExplosionRadius = 0f;
                    data.ProjectileColor = new Color(1f, 0.65f, 0.15f, 1f);
                    data.FireSfx = SfxType.HeavyMgShot;
                    break;

                case WeaponType.SpreadShotgun:
                    data.DisplayName = "SPREAD SHOT";
                    data.Damage = 14;
                    data.FireRate = 2.6f;
                    data.ProjectileSpeed = 17f;
                    data.PelletsPerShot = 5;
                    data.SpreadAngle = 28f;
                    data.MaxAmmo = 35;
                    data.InfiniteAmmo = false;
                    data.IsExplosive = false;
                    data.ExplosionRadius = 0f;
                    data.ProjectileLifetime = 0.75f;
                    data.ProjectileColor = new Color(1f, 0.42f, 0.22f, 1f);
                    data.FireSfx = SfxType.ShotgunBlast;
                    break;

                case WeaponType.RocketLauncher:
                    data.DisplayName = "RPG LAUNCHER";
                    data.Damage = 65;
                    data.FireRate = 1.2f;
                    data.ProjectileSpeed = 13.5f;
                    data.PelletsPerShot = 1;
                    data.SpreadAngle = 0f;
                    data.MaxAmmo = 12;
                    data.InfiniteAmmo = false;
                    data.IsExplosive = true;
                    data.ExplosionRadius = 2.8f;
                    data.ProjectileColor = new Color(0.95f, 0.25f, 0.15f, 1f);
                    data.FireSfx = SfxType.RocketLaunch;
                    break;

                case WeaponType.KhmerFireBow:
                    data.DisplayName = "ANGKOR FIRE BOW";
                    data.Damage = 48;
                    data.FireRate = 2.2f;
                    data.ProjectileSpeed = 21f;
                    data.PelletsPerShot = 1;
                    data.SpreadAngle = 0f;
                    data.MaxAmmo = 20;
                    data.InfiniteAmmo = false;
                    data.IsExplosive = true;
                    data.ExplosionRadius = 2.0f;
                    data.ProjectileColor = new Color(1f, 0.55f, 0.1f, 1f);
                    data.FireSfx = SfxType.FireBowShot;
                    break;
            }

            return data;
        }
    }
}
