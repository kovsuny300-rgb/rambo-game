using UnityEngine;
using RamboGame.Combat;
using RamboGame.Data;
using RamboGame.Systems;

namespace RamboGame.Enemies
{
    /// <summary>
    /// Armored stationary bunker/temple pillbox turret firing 3-round aimed bursts.
    /// Vulnerable to RPG rockets and frag grenades.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class MountedTurret : EnemyBase
    {
        public float Range = 13.5f;
        public float BurstInterval = 2.1f;
        public int ShotsPerBurst = 3;

        private float _nextBurstTime;
        private int _shotsRemaining;
        private float _nextShotTime;

        protected override void Awake()
        {
            base.Awake();
            BaseMaxHp = 85;
            ScoreValue = 300;
            Health.IsArmored = true;
            SpriteRenderer.sprite = KhmerArtGenerator.GetTurretSprite();
        }

        protected override void Start()
        {
            base.Start();
            _nextBurstTime = Time.time + 0.8f;
        }

        protected override void TickAI(float dt, float distanceToPlayer)
        {
            if (distanceToPlayer > Range) return;

            Vector2 toPlayer = ((Vector2)Player.transform.position - (Vector2)transform.position).normalized;
            SpriteRenderer.flipX = toPlayer.x < 0f;

            if (_shotsRemaining <= 0 && Time.time >= _nextBurstTime)
            {
                _shotsRemaining = ShotsPerBurst;
                _nextShotTime = Time.time;
            }

            if (_shotsRemaining > 0 && Time.time >= _nextShotTime)
            {
                Vector2 muzzle = (Vector2)transform.position + toPlayer * 0.7f;
                ProjectilePool.EnsureInstance().Spawn(
                    muzzle,
                    toPlayer,
                    11.2f * GetEnemyBulletSpeedMultiplier(),
                    16,
                    false,
                    false,
                    0f,
                    2.4f,
                    new Color(1f, 0.38f, 0.15f, 1f));
                GameEvents.RaisePlaySfx(SfxType.HeavyMgShot);

                _shotsRemaining--;
                _nextShotTime = Time.time + 0.18f;
                if (_shotsRemaining <= 0)
                {
                    _nextBurstTime = Time.time + (BurstInterval / Mathf.Max(0.4f, GetEnemyFireRateMultiplier()));
                }
            }
        }
    }
}
