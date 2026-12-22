using UnityEngine;
using RamboGame.Combat;
using RamboGame.Data;
using RamboGame.Systems;

namespace RamboGame.Enemies
{
    public enum InfantryArchetype
    {
        RifleGrunt,
        RooftopSniper,
        Grenadier,
        HeavyShield
    }

    /// <summary>
    /// Modular infantry enemy supporting 4 classic Rambo archetypes:
    /// Rifle Grunt, Rooftop Sniper (with aim telegraph), Grenadier, and Heavy Shield Trooper.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class InfantryEnemy : EnemyBase
    {
        public InfantryArchetype Archetype = InfantryArchetype.RifleGrunt;
        public float PatrolRange = 3.5f;
        public float MoveSpeed = 2.4f;
        public float AttackRange = 11.5f;
        public float FireCooldown = 1.6f;

        private Rigidbody2D _rb;
        private Vector2 _originPos;
        private int _patrolDir = -1;
        private float _nextAttackTime;
        private float _sniperAimTimer;
        private LineRenderer _laserLine;

        protected override void Awake()
        {
            base.Awake();
            _rb = GetComponent<Rigidbody2D>();
            _rb.freezeRotation = true;
            _rb.gravityScale = 2.8f;

            ConfigureArchetype();
        }

        protected override void Start()
        {
            base.Start();
            _originPos = transform.position;
            _nextAttackTime = Time.time + Random.Range(0.4f, 1.1f);
        }

        public void ConfigureArchetype()
        {
            switch (Archetype)
            {
                case InfantryArchetype.RifleGrunt:
                    BaseMaxHp = 35;
                    ScoreValue = 150;
                    MoveSpeed = 2.6f;
                    AttackRange = 10.5f;
                    FireCooldown = 1.5f;
                    Health.IsArmored = false;
                    SpriteRenderer.sprite = KhmerArtGenerator.GetEnemySprite(InfantryArchetype.RifleGrunt);
                    break;

                case InfantryArchetype.RooftopSniper:
                    BaseMaxHp = 30;
                    ScoreValue = 250;
                    MoveSpeed = 0f;
                    PatrolRange = 0f;
                    AttackRange = 16.5f;
                    FireCooldown = 2.4f;
                    Health.IsArmored = false;
                    SpriteRenderer.sprite = KhmerArtGenerator.GetEnemySprite(InfantryArchetype.RooftopSniper);
                    SetupSniperLaser();
                    break;

                case InfantryArchetype.Grenadier:
                    BaseMaxHp = 45;
                    ScoreValue = 250;
                    MoveSpeed = 1.8f;
                    AttackRange = 11.5f;
                    FireCooldown = 2.6f;
                    Health.IsArmored = false;
                    SpriteRenderer.sprite = KhmerArtGenerator.GetEnemySprite(InfantryArchetype.Grenadier);
                    break;

                case InfantryArchetype.HeavyShield:
                    BaseMaxHp = 95;
                    ScoreValue = 350;
                    MoveSpeed = 1.25f;
                    AttackRange = 9.5f;
                    FireCooldown = 1.9f;
                    Health.IsArmored = true;
                    SpriteRenderer.sprite = KhmerArtGenerator.GetEnemySprite(InfantryArchetype.HeavyShield);
                    break;
            }
        }

        private void SetupSniperLaser()
        {
            if (_laserLine != null) return;
            _laserLine = gameObject.AddComponent<LineRenderer>();
            _laserLine.positionCount = 2;
            _laserLine.startWidth = 0.04f;
            _laserLine.endWidth = 0.04f;
            _laserLine.useWorldSpace = true;
            _laserLine.sortingOrder = 14;
            _laserLine.material = new Material(Shader.Find("Sprites/Default"));
            _laserLine.startColor = new Color(1f, 0.1f, 0.1f, 0.65f);
            _laserLine.endColor = new Color(1f, 0.1f, 0.1f, 0.15f);
            _laserLine.enabled = false;
        }

        protected override void TickAI(float dt, float distanceToPlayer)
        {
            Vector2 toPlayer = (Vector2)Player.transform.position - (Vector2)transform.position;
            int face = toPlayer.x >= 0f ? 1 : -1;
            SpriteRenderer.flipX = face < 0;

            float cooldown = FireCooldown / Mathf.Max(0.4f, GetEnemyFireRateMultiplier());

            if (Archetype == InfantryArchetype.RooftopSniper)
            {
                _rb.SetVelocity(new Vector2(0f, _rb.GetVelocity().y));
                if (distanceToPlayer <= AttackRange)
                {
                    if (Time.time >= _nextAttackTime - 0.65f)
                    {
                        _sniperAimTimer += dt;
                        if (_laserLine != null)
                        {
                            _laserLine.enabled = true;
                            _laserLine.SetPosition(0, transform.position + new Vector3(face * 0.4f, 0.2f, 0f));
                            _laserLine.SetPosition(1, Player.transform.position);
                        }
                    }

                    if (Time.time >= _nextAttackTime)
                    {
                        if (_laserLine != null) _laserLine.enabled = false;
                        FireAimedShot(toPlayer.normalized, 15.5f * GetEnemyBulletSpeedMultiplier(), 24);
                        _nextAttackTime = Time.time + cooldown;
                    }
                }
                else if (_laserLine != null)
                {
                    _laserLine.enabled = false;
                }
                return;
            }

            // Patrol or advance when out of ideal range
            Vector2 vel = _rb.GetVelocity();
            if (distanceToPlayer > AttackRange * 0.72f && MoveSpeed > 0.01f)
            {
                CurrentState = EnemyState.Patrol;
                if (Mathf.Abs(transform.position.x - _originPos.x) > PatrolRange)
                {
                    _patrolDir = transform.position.x > _originPos.x ? -1 : 1;
                }
                vel.x = _patrolDir * MoveSpeed;
            }
            else
            {
                CurrentState = EnemyState.Attack;
                vel.x = 0f;
            }
            _rb.SetVelocity(vel);

            if (distanceToPlayer <= AttackRange && Time.time >= _nextAttackTime)
            {
                switch (Archetype)
                {
                    case InfantryArchetype.RifleGrunt:
                        FireAimedShot(toPlayer.normalized, 9.5f * GetEnemyBulletSpeedMultiplier(), 14);
                        break;

                    case InfantryArchetype.Grenadier:
                        Vector2 lob = new Vector2(face * Mathf.Clamp(Mathf.Abs(toPlayer.x) * 0.75f, 3.5f, 8.5f), 8.2f);
                        Grenade.Spawn((Vector2)transform.position + new Vector2(face * 0.4f, 0.45f), lob, 28, 2.3f, false, 1.45f);
                        GameEvents.RaisePlaySfx(SfxType.GrenadeThrow);
                        break;

                    case InfantryArchetype.HeavyShield:
                        Vector2 baseDir = new Vector2(face, 0f);
                        FireAimedShot(baseDir, 10.2f * GetEnemyBulletSpeedMultiplier(), 16);
                        FireAimedShot((baseDir + Vector2.up * 0.14f).normalized, 10.2f * GetEnemyBulletSpeedMultiplier(), 16);
                        FireAimedShot((baseDir - Vector2.up * 0.14f).normalized, 10.2f * GetEnemyBulletSpeedMultiplier(), 16);
                        break;
                }

                _nextAttackTime = Time.time + cooldown;
            }
        }

        private void FireAimedShot(Vector2 dir, float speed, int dmg)
        {
            Vector2 origin = (Vector2)transform.position + new Vector2(Mathf.Sign(dir.x) * 0.5f, 0.18f);
            ProjectilePool.EnsureInstance().Spawn(
                origin,
                dir,
                speed,
                dmg,
                false,
                false,
                0f,
                2.5f,
                new Color(1f, 0.25f, 0.22f, 1f));
            GameEvents.RaisePlaySfx(SfxType.RifleShot);
        }
    }
}
