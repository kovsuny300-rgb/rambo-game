using UnityEngine;
using RamboGame.Combat;
using RamboGame.Data;
using RamboGame.Level;
using RamboGame.Player;
using RamboGame.Systems;
using RamboGame.VFX;

namespace RamboGame.Enemies
{
    /// <summary>
    /// Base enemy AI component providing viewport activation, HealthComponent scaling,
    /// score awards, and random/guaranteed pickup drops.
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    public abstract class EnemyBase : MonoBehaviour
    {
        [Header("Base Enemy Stats")]
        public int BaseMaxHp = 40;
        public int ScoreValue = 150;
        public float ActivationDistance = 17f;
        public float LootDropChance = 0.28f;
        public bool DropSpecificPickup = false;
        public PickupType GuaranteedPickup = PickupType.Medkit;

        public bool IsAlive => Health != null && Health.IsAlive;
        public EnemyState CurrentState { get; protected set; } = EnemyState.Idle;

        protected HealthComponent Health;
        protected SpriteRenderer SpriteRenderer;
        protected RamboController Player;
        protected bool IsActivated;

        protected virtual void Awake()
        {
            Health = GetComponent<HealthComponent>();
            Health.IsPlayer = false;

            SpriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (SpriteRenderer == null)
            {
                SpriteRenderer = gameObject.AddComponent<SpriteRenderer>();
                SpriteRenderer.sortingOrder = 9;
            }

            if (GetComponent<HitFlash>() == null) gameObject.AddComponent<HitFlash>();
            if (GetComponent<EnemyBaseProxy>() == null) gameObject.AddComponent<EnemyBaseProxy>();
        }

        protected virtual void Start()
        {
            GameManager gm = GameManager.EnsureInstance();
            float hpMult = gm.ActiveDifficulty != null ? gm.ActiveDifficulty.EnemyHpMultiplier : 1f;
            Health.Initialize(Mathf.Max(5, Mathf.RoundToInt(BaseMaxHp * hpMult)));
            Health.OnDied += HandleDied;

            Player = FindFirstObjectByType<RamboController>();
        }

        protected virtual void OnDestroy()
        {
            if (Health != null)
            {
                Health.OnDied -= HandleDied;
            }
        }

        protected virtual void Update()
        {
            GameManager gm = GameManager.Instance;
            if (gm != null && gm.State != GamePlayState.Playing) return;
            if (!IsAlive) return;

            if (Player == null)
            {
                Player = FindFirstObjectByType<RamboController>();
                if (Player == null) return;
            }

            float dist = Vector2.Distance(transform.position, Player.transform.position);
            if (!IsActivated)
            {
                if (dist <= ActivationDistance)
                {
                    IsActivated = true;
                    CurrentState = EnemyState.Alert;
                }
                else
                {
                    return;
                }
            }

            if (dist > ActivationDistance * 2.2f) return;

            TickAI(Time.deltaTime, dist);
        }

        protected abstract void TickAI(float dt, float distanceToPlayer);

        protected float GetEnemyFireRateMultiplier()
        {
            GameManager gm = GameManager.Instance;
            return (gm != null && gm.ActiveDifficulty != null) ? gm.ActiveDifficulty.EnemyFireRateMultiplier : 1f;
        }

        protected float GetEnemyBulletSpeedMultiplier()
        {
            GameManager gm = GameManager.Instance;
            return (gm != null && gm.ActiveDifficulty != null) ? gm.ActiveDifficulty.EnemyBulletSpeedMultiplier : 1f;
        }

        protected virtual void HandleDied(DamageInfo damage)
        {
            CurrentState = EnemyState.Dead;
            GameManager.EnsureInstance().RegisterEnemyDefeated(ScoreValue);
            ExplosionVfx.Spawn(transform.position, 0.9f);

            if (DropSpecificPickup)
            {
                PickupItem.Spawn(transform.position + Vector3.up * 0.4f, GuaranteedPickup);
            }
            else if (Random.value <= LootDropChance)
            {
                PickupType[] pool =
                {
                    PickupType.Medkit,
                    PickupType.AmmoRefill,
                    PickupType.GrenadePack,
                    PickupType.HeavyMG,
                    PickupType.SpreadShotgun,
                    PickupType.KhmerFireBow,
                    PickupType.RocketLauncher
                };
                PickupItem.Spawn(transform.position + Vector3.up * 0.4f, pool[Random.Range(0, pool.Length)]);
            }

            Destroy(gameObject);
        }
    }
}
