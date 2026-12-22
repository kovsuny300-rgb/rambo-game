using System.Collections;
using UnityEngine;
using RamboGame.Combat;
using RamboGame.Data;
using RamboGame.Systems;
using RamboGame.VFX;

namespace RamboGame.Enemies
{
    public enum BossArchetype
    {
        AngkorGunship,
        TempleHeavyTank
    }

    /// <summary>
    /// Multi-phase Stage Boss controller (Stage 1: Angkor Gunship, Stage 2: Temple Heavy Tank).
    /// Features 3 HP-driven phases, telegraphed bullet sweeps, missile salvos, troop drops,
    /// HUD boss health bar signals, and chained explosion victory sequence.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class BossController : EnemyBase
    {
        public BossArchetype BossType = BossArchetype.AngkorGunship;
        public string BossDisplayName = "ANGKOR IRON GUNSHIP";
        public float ArenaHalfWidth = 6.5f;

        private Vector2 _homePos;
        private float _phaseTimer;
        private float _attackTimer;
        private int _currentPhase = 1;
        private int _attackPatternIndex;
        private bool _bossActive;
        private bool _defeatSequenceRunning;

        protected override void Awake()
        {
            base.Awake();
            Health.IsArmored = true;
            ScoreValue = 2500;
            LootDropChance = 0f;
            ConfigureBossVisual();
        }

        protected override void Start()
        {
            base.Start();
            _homePos = transform.position;
            Health.OnHealthChanged += HandleBossHealthChanged;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (Health != null)
            {
                Health.OnHealthChanged -= HandleBossHealthChanged;
            }
        }

        public void ConfigureBossVisual()
        {
            if (BossType == BossArchetype.AngkorGunship)
            {
                BaseMaxHp = 520;
                BossDisplayName = "ANGKOR IRON GUNSHIP";
                SpriteRenderer.sprite = KhmerArtGenerator.GetHelicopterSprite();
                transform.localScale = new Vector3(1.65f, 1.65f, 1f);
            }
            else
            {
                BaseMaxHp = 650;
                BossDisplayName = "TEMPLE FORTRESS TANK";
                SpriteRenderer.sprite = KhmerArtGenerator.GetBossTankSprite();
                transform.localScale = new Vector3(1.55f, 1.55f, 1f);
            }
        }

        public void ActivateBoss()
        {
            if (_bossActive) return;
            _bossActive = true;
            IsActivated = true;
            _attackTimer = 1.2f;
            GameEvents.RaiseBossSpawned(BossDisplayName, Health.CurrentHp, Health.MaxHp);
            GameEvents.RaiseStatusBanner($"BOSS WARNING: {BossDisplayName}");
        }

        private void HandleBossHealthChanged(int current, int max)
        {
            if (!_bossActive) return;
            GameEvents.RaiseBossHealthChanged(current, max);

            float ratio = max > 0 ? (float)current / max : 0f;
            int nextPhase = ratio <= 0.30f ? 3 : (ratio <= 0.60f ? 2 : 1);
            if (nextPhase != _currentPhase)
            {
                _currentPhase = nextPhase;
                GameEvents.RaiseCameraShake(0.32f, 0.28f);
                ExplosionVfx.Spawn(transform.position + (Vector3)Random.insideUnitCircle, 1.1f);
                GameEvents.RaiseStatusBanner(_currentPhase == 3
                    ? $"{BossDisplayName} — ENRAGED PHASE 3!"
                    : $"{BossDisplayName} — PHASE {_currentPhase}!");
            }
        }

        protected override void TickAI(float dt, float distanceToPlayer)
        {
            if (!_bossActive)
            {
                if (distanceToPlayer < 14f) ActivateBoss();
                else return;
            }

            if (_defeatSequenceRunning) return;

            _phaseTimer += dt * (1f + (_currentPhase - 1) * 0.32f);
            float moveX = _homePos.x + Mathf.Sin(_phaseTimer * 0.9f) * ArenaHalfWidth;
            float moveY = BossType == BossArchetype.AngkorGunship
                ? _homePos.y + Mathf.Sin(_phaseTimer * 1.9f) * 1.15f
                : _homePos.y;
            transform.position = Vector2.Lerp(transform.position, new Vector2(moveX, moveY), dt * 3.5f);

            if (Player != null)
            {
                SpriteRenderer.flipX = Player.transform.position.x < transform.position.x;
            }

            _attackTimer -= dt * GetEnemyFireRateMultiplier();
            if (_attackTimer <= 0f)
            {
                ExecuteBossPattern();
                _attackTimer = Mathf.Max(0.75f, 1.95f - (_currentPhase - 1) * 0.42f);
            }
        }

        private void ExecuteBossPattern()
        {
            if (Player == null) return;

            Vector2 toPlayer = ((Vector2)Player.transform.position - (Vector2)transform.position).normalized;
            float spd = 10.5f * GetEnemyBulletSpeedMultiplier();
            ProjectilePool pool = ProjectilePool.EnsureInstance();

            int pattern = _attackPatternIndex % 3;
            _attackPatternIndex++;

            if (pattern == 0)
            {
                // Fan machine-gun sweep
                int count = 3 + _currentPhase * 2;
                float spread = 46f;
                for (int i = 0; i < count; i++)
                {
                    float t = count > 1 ? (float)i / (count - 1) : 0.5f;
                    float deg = Mathf.Lerp(-spread * 0.5f, spread * 0.5f, t);
                    Vector2 dir = Rotate(toPlayer, deg);
                    pool.Spawn((Vector2)transform.position + dir * 1.0f, dir, spd, 16, false, false, 0f, 2.8f, new Color(1f, 0.3f, 0.15f));
                }
                GameEvents.RaisePlaySfx(SfxType.HeavyMgShot);
            }
            else if (pattern == 1)
            {
                // Explosive missile salvo
                int missiles = _currentPhase >= 3 ? 3 : 2;
                for (int i = 0; i < missiles; i++)
                {
                    Vector2 dir = Rotate(toPlayer, (i - (missiles - 1) * 0.5f) * 14f);
                    pool.Spawn((Vector2)transform.position + dir * 1.1f, dir, spd * 0.85f, 24, false, true, 1.8f, 3.0f, new Color(1f, 0.55f, 0.1f));
                }
                GameEvents.RaisePlaySfx(SfxType.RocketLaunch);
            }
            else
            {
                // Bomb drop / lobbed mortar barrage
                int bombs = _currentPhase >= 2 ? 3 : 2;
                for (int i = 0; i < bombs; i++)
                {
                    float vx = (i - (bombs - 1) * 0.5f) * 3.8f + Mathf.Sign(toPlayer.x) * 2.5f;
                    float vy = BossType == BossArchetype.TempleHeavyTank ? 8.5f : 1.5f;
                    Grenade.Spawn((Vector2)transform.position + Vector2.down * 0.5f, new Vector2(vx, vy), 25, 2.2f, false, 1.4f);
                }
                GameEvents.RaisePlaySfx(SfxType.GrenadeThrow);
            }
        }

        protected override void HandleDied(DamageInfo damage)
        {
            if (_defeatSequenceRunning) return;
            _defeatSequenceRunning = true;
            CurrentState = EnemyState.Dead;
            GameManager.EnsureInstance().RegisterEnemyDefeated(ScoreValue);
            GameEvents.RaiseBossDefeated();
            StartCoroutine(BossDefeatSequence());
        }

        private IEnumerator BossDefeatSequence()
        {
            GameManager.EnsureInstance().TriggerHitStop(0.08f);
            for (int i = 0; i < 7; i++)
            {
                Vector3 offset = (Vector3)(Random.insideUnitCircle * 1.6f);
                ExplosionVfx.Spawn(transform.position + offset, 1.45f);
                GameEvents.RaisePlaySfx(SfxType.Explosion);
                GameEvents.RaiseCameraShake(0.4f, 0.22f);
                yield return new WaitForSeconds(0.18f);
            }

            SpriteRenderer.enabled = false;
            yield return new WaitForSeconds(0.6f);
            GameManager.EnsureInstance().TriggerStageClear();
            Destroy(gameObject);
        }

        private static Vector2 Rotate(Vector2 v, float deg)
        {
            float rad = deg * Mathf.Deg2Rad;
            float c = Mathf.Cos(rad);
            float s = Mathf.Sin(rad);
            return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
        }
    }
}
