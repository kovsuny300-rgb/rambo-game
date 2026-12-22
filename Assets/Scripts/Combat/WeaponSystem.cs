using System.Collections.Generic;
using UnityEngine;
using RamboGame.Data;
using RamboGame.Player;
using RamboGame.Systems;
using RamboGame.VFX;

namespace RamboGame.Combat
{
    /// <summary>
    /// 8-directional aiming, Rambo Khmer arsenal (M60, Heavy MG, Spread, RPG, Angkor Fire Bow),
    /// close-range Kampit Combat Knife melee, and Frag Grenades.
    /// </summary>
    [RequireComponent(typeof(RamboController))]
    public class WeaponSystem : MonoBehaviour
    {
        [Header("Arsenal Configs (Auto-initialized if empty)")]
        public WeaponData[] AvailableWeapons;

        [Header("Melee Kampit Knife")]
        public int KnifeDamage = 45;
        public float KnifeRange = 1.45f;
        public float KnifeCooldown = 0.34f;
        public bool AutoKnifeAtPointBlank = true;

        [Header("Grenades")]
        public int GrenadeCount = 5;
        public int MaxGrenades = 12;
        public float GrenadeCooldown = 0.55f;

        private RamboController _player;
        private readonly Dictionary<WeaponType, WeaponData> _weaponMap = new Dictionary<WeaponType, WeaponData>();
        private readonly Dictionary<WeaponType, int> _ammoMap = new Dictionary<WeaponType, int>();
        private readonly List<WeaponType> _unlockedOrder = new List<WeaponType>();

        private WeaponType _activeType = WeaponType.M60Rifle;
        private float _nextFireTime;
        private float _nextKnifeTime;
        private float _nextGrenadeTime;

        public WeaponData ActiveWeapon => _weaponMap[_activeType];
        public int ActiveAmmo => _ammoMap.TryGetValue(_activeType, out int a) ? a : 0;

        private void Awake()
        {
            _player = GetComponent<RamboController>();
            InitializeArsenal();
        }

        private void Start()
        {
            GameManager gm = GameManager.EnsureInstance();
            if (gm.ActiveDifficulty != null)
            {
                GrenadeCount = gm.ActiveDifficulty.StartingGrenades;
            }

            BroadcastWeaponState();
            GameEvents.RaiseGrenadesChanged(GrenadeCount);
        }

        private void InitializeArsenal()
        {
            _weaponMap.Clear();
            _ammoMap.Clear();
            _unlockedOrder.Clear();

            if (AvailableWeapons != null)
            {
                for (int i = 0; i < AvailableWeapons.Length; i++)
                {
                    if (AvailableWeapons[i] != null)
                    {
                        _weaponMap[AvailableWeapons[i].Type] = AvailableWeapons[i];
                    }
                }
            }

            WeaponType[] allTypes =
            {
                WeaponType.M60Rifle,
                WeaponType.HeavyMG,
                WeaponType.SpreadShotgun,
                WeaponType.RocketLauncher,
                WeaponType.KhmerFireBow
            };

            for (int i = 0; i < allTypes.Length; i++)
            {
                WeaponType wt = allTypes[i];
                if (!_weaponMap.ContainsKey(wt))
                {
                    _weaponMap[wt] = WeaponData.CreateRuntimeDefault(wt);
                }
                _ammoMap[wt] = wt == WeaponType.M60Rifle ? 999 : 0;
            }

            _unlockedOrder.Add(WeaponType.M60Rifle);
            _activeType = WeaponType.M60Rifle;
        }

        private void Update()
        {
            GameManager gm = GameManager.Instance;
            if (gm != null && gm.State != GamePlayState.Playing) return;
            if (_player == null || _player.CurrentState == PlayerState.Dead) return;

            if (_player.Input.WeaponSwitchPressed)
            {
                CycleWeapon();
            }

            if (_player.Input.MeleePressed && Time.time >= _nextKnifeTime)
            {
                PerformKnifeSlash();
            }

            if (_player.Input.GrenadePressed && Time.time >= _nextGrenadeTime && GrenadeCount > 0)
            {
                ThrowGrenade();
            }

            if (_player.Input.FireHeld && Time.time >= _nextFireTime)
            {
                if (AutoKnifeAtPointBlank && Time.time >= _nextKnifeTime && HasPointBlankTarget())
                {
                    PerformKnifeSlash();
                }
                else
                {
                    FireActiveWeapon();
                }
            }
        }

        public Vector2 GetAimDirection()
        {
            float ax = _player.Input.MoveX;
            float ay = _player.Input.AimY;

            // Cannot aim straight down while grounded (crouching shoots straight ahead)
            if (_player.IsGrounded && ay < -0.5f)
            {
                return new Vector2(_player.FacingDirection, 0f);
            }

            // Straight up if holding up without horizontal input (or standing still)
            if (ay > 0.5f && Mathf.Abs(ax) < 0.2f)
            {
                return Vector2.up;
            }

            // Straight down while airborne
            if (!_player.IsGrounded && ay < -0.5f && Mathf.Abs(ax) < 0.2f)
            {
                return Vector2.down;
            }

            // 45-degree diagonals
            if (Mathf.Abs(ay) > 0.5f && Mathf.Abs(ax) > 0.2f)
            {
                return new Vector2(Mathf.Sign(ax), Mathf.Sign(ay)).normalized;
            }

            return new Vector2(_player.FacingDirection, 0f);
        }

        private Vector2 GetMuzzlePosition(Vector2 aimDir)
        {
            float yOffset = _player.IsCrouching ? -0.18f : 0.16f;
            Vector2 baseOrigin = (Vector2)transform.position + new Vector2(0f, yOffset);
            return baseOrigin + aimDir * 0.65f;
        }

        private void FireActiveWeapon()
        {
            WeaponData weapon = ActiveWeapon;
            if (!weapon.InfiniteAmmo && ActiveAmmo <= 0)
            {
                EquipWeapon(WeaponType.M60Rifle);
                weapon = ActiveWeapon;
            }

            Vector2 aimDir = GetAimDirection();
            Vector2 muzzle = GetMuzzlePosition(aimDir);
            ProjectilePool pool = ProjectilePool.EnsureInstance();

            int pellets = Mathf.Max(1, weapon.PelletsPerShot);
            float halfSpread = weapon.SpreadAngle * 0.5f;

            for (int i = 0; i < pellets; i++)
            {
                float angleOffset;
                if (pellets == 1)
                {
                    angleOffset = Random.Range(-halfSpread, halfSpread);
                }
                else
                {
                    float t = pellets > 1 ? (float)i / (pellets - 1) : 0.5f;
                    angleOffset = Mathf.Lerp(-halfSpread, halfSpread, t);
                }

                Vector2 dir = RotateVector(aimDir, angleOffset);
                Sprite spr = weapon.Type == WeaponType.KhmerFireBow
                    ? KhmerArtGenerator.GetFireArrowSprite()
                    : KhmerArtGenerator.GetBulletSprite(weapon.IsExplosive);

                pool.Spawn(
                    muzzle,
                    dir,
                    weapon.ProjectileSpeed,
                    weapon.Damage,
                    true,
                    weapon.IsExplosive,
                    weapon.ExplosionRadius,
                    weapon.ProjectileLifetime,
                    weapon.ProjectileColor,
                    spr);
            }

            ExplosionVfx.SpawnMuzzleFlash(muzzle, aimDir);
            if (weapon.Type == WeaponType.M60Rifle || weapon.Type == WeaponType.HeavyMG || weapon.Type == WeaponType.SpreadShotgun)
            {
                ShellCasing.Spawn(muzzle - aimDir * 0.25f, -_player.FacingDirection);
            }

            GameEvents.RaisePlaySfx(weapon.FireSfx);
            if (weapon.IsExplosive || weapon.Type == WeaponType.SpreadShotgun)
            {
                GameEvents.RaiseCameraShake(0.11f, 0.08f);
            }

            _nextFireTime = Time.time + (1f / Mathf.Max(0.2f, weapon.FireRate));

            if (!weapon.InfiniteAmmo)
            {
                _ammoMap[_activeType] = Mathf.Max(0, _ammoMap[_activeType] - 1);
                if (_ammoMap[_activeType] <= 0)
                {
                    EquipWeapon(WeaponType.M60Rifle);
                    GameEvents.RaiseStatusBanner("SPECIAL AMMO EMPTY — SWITCHED TO M60");
                }
                else
                {
                    BroadcastWeaponState();
                }
            }
        }

        private bool HasPointBlankTarget()
        {
            Vector2 center = (Vector2)transform.position + new Vector2(_player.FacingDirection * 0.85f, 0f);
            Collider2D[] hits = Physics2D.OverlapCircleAll(center, 0.65f);
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i] == null) continue;
                if (hits[i].GetComponentInParent<RamboController>() != null) continue;
                IDamageable dmg = hits[i].GetComponentInParent<IDamageable>();
                if (dmg != null && dmg.IsAlive) return true;
            }
            return false;
        }

        private void PerformKnifeSlash()
        {
            _nextKnifeTime = Time.time + KnifeCooldown;
            _nextFireTime = Mathf.Max(_nextFireTime, Time.time + 0.18f);

            Vector2 slashPos = (Vector2)transform.position + new Vector2(_player.FacingDirection * 0.9f, _player.IsCrouching ? -0.15f : 0.1f);
            ExplosionVfx.SpawnKnifeSlash(slashPos, _player.FacingDirection);
            GameEvents.RaisePlaySfx(SfxType.KnifeSlash);

            Collider2D[] hits = Physics2D.OverlapCircleAll(slashPos, KnifeRange * 0.65f);
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i] == null) continue;
                if (hits[i].GetComponentInParent<RamboController>() != null) continue;

                IDamageable dmg = hits[i].GetComponentInParent<IDamageable>();
                if (dmg != null && dmg.IsAlive)
                {
                    dmg.TakeDamage(new DamageInfo(
                        KnifeDamage,
                        slashPos,
                        new Vector2(_player.FacingDirection * 5.5f, 2.5f),
                        true,
                        false,
                        true));
                }
            }
        }

        private void ThrowGrenade()
        {
            _nextGrenadeTime = Time.time + GrenadeCooldown;
            GrenadeCount = Mathf.Max(0, GrenadeCount - 1);
            GameEvents.RaiseGrenadesChanged(GrenadeCount);
            GameEvents.RaisePlaySfx(SfxType.GrenadeThrow);

            Vector2 origin = (Vector2)transform.position + new Vector2(_player.FacingDirection * 0.5f, 0.4f);
            Vector2 velocity = new Vector2(_player.FacingDirection * 8.5f, 9.2f);
            Grenade.Spawn(origin, velocity, 80, 3.1f, true, 1.35f);
        }

        public void GiveWeaponPickup(WeaponType type)
        {
            WeaponData data = _weaponMap[type];
            if (!_unlockedOrder.Contains(type))
            {
                _unlockedOrder.Add(type);
            }

            if (!data.InfiniteAmmo)
            {
                _ammoMap[type] = Mathf.Min(data.MaxAmmo * 2, _ammoMap[type] + data.MaxAmmo);
            }

            EquipWeapon(type);
            GameEvents.RaiseStatusBanner($"EQUIPPED: {data.DisplayName}!");
        }

        public void AddAmmoToActiveOrSpecial()
        {
            if (!_weaponMap[_activeType].InfiniteAmmo)
            {
                WeaponData data = _weaponMap[_activeType];
                _ammoMap[_activeType] = Mathf.Min(data.MaxAmmo * 2, _ammoMap[_activeType] + Mathf.Max(10, data.MaxAmmo / 2));
                BroadcastWeaponState();
                GameEvents.RaiseStatusBanner($"+AMMO FOR {data.DisplayName}");
                return;
            }

            AddGrenades(2);
        }

        public void AddGrenades(int count)
        {
            GrenadeCount = Mathf.Min(MaxGrenades, GrenadeCount + count);
            GameEvents.RaiseGrenadesChanged(GrenadeCount);
            GameEvents.RaiseStatusBanner($"+{count} FRAG GRENADES");
        }

        public void EnsureFallbackWeapon()
        {
            if (!_weaponMap[_activeType].InfiniteAmmo && ActiveAmmo <= 0)
            {
                EquipWeapon(WeaponType.M60Rifle);
            }
        }

        public void EquipWeapon(WeaponType type)
        {
            _activeType = type;
            BroadcastWeaponState();
        }

        private void CycleWeapon()
        {
            if (_unlockedOrder.Count <= 1) return;
            int idx = _unlockedOrder.IndexOf(_activeType);
            for (int step = 1; step <= _unlockedOrder.Count; step++)
            {
                WeaponType candidate = _unlockedOrder[(idx + step) % _unlockedOrder.Count];
                if (_weaponMap[candidate].InfiniteAmmo || _ammoMap[candidate] > 0)
                {
                    EquipWeapon(candidate);
                    return;
                }
            }
        }

        private void BroadcastWeaponState()
        {
            WeaponData w = ActiveWeapon;
            GameEvents.RaiseWeaponChanged(w.DisplayName, ActiveAmmo, w.InfiniteAmmo);
        }

        private static Vector2 RotateVector(Vector2 v, float degrees)
        {
            float rad = degrees * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);
            return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos);
        }
    }
}
