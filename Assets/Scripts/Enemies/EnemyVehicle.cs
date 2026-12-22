using UnityEngine;
using RamboGame.Combat;
using RamboGame.Data;
using RamboGame.Systems;

namespace RamboGame.Enemies
{
    public enum VehicleType
    {
        ArmoredJeep,
        PatrolHelicopter
    }

    /// <summary>
    /// Armored enemy vehicle encounter: Armored Jeep (drives in, deploys grunts, mounted MG)
    /// or Patrol Helicopter (strafes overhead and drops bombs).
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class EnemyVehicle : EnemyBase
    {
        public VehicleType Type = VehicleType.ArmoredJeep;
        public float PatrolWidth = 6f;
        public float Speed = 3.2f;
        public float FireCooldown = 1.5f;

        private Vector2 _anchorPos;
        private float _nextFireTime;
        private bool _deployedTroops;
        private float _hoverPhase;

        protected override void Awake()
        {
            base.Awake();
            Health.IsArmored = true;
            ConfigureVehicle();
        }

        protected override void Start()
        {
            base.Start();
            _anchorPos = transform.position;
            _nextFireTime = Time.time + 1.0f;
        }

        public void ConfigureVehicle()
        {
            if (Type == VehicleType.ArmoredJeep)
            {
                BaseMaxHp = 150;
                ScoreValue = 500;
                Speed = 2.8f;
                SpriteRenderer.sprite = KhmerArtGenerator.GetJeepSprite();
            }
            else
            {
                BaseMaxHp = 175;
                ScoreValue = 650;
                Speed = 3.8f;
                SpriteRenderer.sprite = KhmerArtGenerator.GetHelicopterSprite();
            }
        }

        protected override void TickAI(float dt, float distanceToPlayer)
        {
            _hoverPhase += dt;
            Vector2 toPlayer = (Vector2)Player.transform.position - (Vector2)transform.position;
            SpriteRenderer.flipX = toPlayer.x < 0f;

            if (Type == VehicleType.ArmoredJeep)
            {
                float targetX = Mathf.Clamp(_anchorPos.x + Mathf.Sin(_hoverPhase * 0.7f) * PatrolWidth * 0.5f, _anchorPos.x - PatrolWidth, _anchorPos.x + PatrolWidth);
                transform.position = Vector2.MoveTowards(transform.position, new Vector2(targetX, _anchorPos.y), Speed * dt);

                if (!_deployedTroops && distanceToPlayer < 12f)
                {
                    _deployedTroops = true;
                    SpawnReinforcementGrunt(transform.position + new Vector3(-1.4f, 0.5f, 0f));
                }

                if (Time.time >= _nextFireTime && distanceToPlayer < 14f)
                {
                    Vector2 dir = toPlayer.normalized;
                    ProjectilePool.EnsureInstance().Spawn(
                        (Vector2)transform.position + new Vector2(Mathf.Sign(dir.x) * 1.1f, 0.45f),
                        dir,
                        11.5f * GetEnemyBulletSpeedMultiplier(),
                        18,
                        false);
                    GameEvents.RaisePlaySfx(SfxType.HeavyMgShot);
                    _nextFireTime = Time.time + (FireCooldown / Mathf.Max(0.4f, GetEnemyFireRateMultiplier()));
                }
            }
            else
            {
                float x = _anchorPos.x + Mathf.Sin(_hoverPhase * 1.15f) * PatrolWidth;
                float y = _anchorPos.y + Mathf.Sin(_hoverPhase * 2.4f) * 0.65f;
                transform.position = new Vector2(x, y);

                if (Time.time >= _nextFireTime && distanceToPlayer < 16f)
                {
                    Vector2 dir = toPlayer.normalized;
                    ProjectilePool.EnsureInstance().Spawn(
                        (Vector2)transform.position + Vector2.down * 0.5f,
                        dir,
                        10.8f * GetEnemyBulletSpeedMultiplier(),
                        18,
                        false);
                    Grenade.Spawn((Vector2)transform.position + Vector2.down * 0.65f, new Vector2(toPlayer.x * 0.25f, -1.5f), 26, 2.2f, false, 1.3f);
                    GameEvents.RaisePlaySfx(SfxType.HeavyMgShot);
                    _nextFireTime = Time.time + (FireCooldown * 1.15f / Mathf.Max(0.4f, GetEnemyFireRateMultiplier()));
                }
            }
        }

        private void SpawnReinforcementGrunt(Vector3 pos)
        {
            GameObject go = new GameObject("JeepGrunt");
            go.transform.position = pos;
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.75f, 1.4f);
            InfantryEnemy grunt = go.AddComponent<InfantryEnemy>();
            grunt.Archetype = InfantryArchetype.RifleGrunt;
            grunt.ConfigureArchetype();
        }
    }
}
