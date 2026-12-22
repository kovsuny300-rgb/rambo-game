using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RamboGame.Combat;
using RamboGame.Data;
using RamboGame.Input;
using RamboGame.Systems;
using RamboGame.VFX;

namespace RamboGame.Player
{
    /// <summary>
    /// Khmer-vibe Rambo 2D run-and-gun player controller.
    /// Features full FSM, coyote time, jump buffering, variable jump height,
    /// crouch hitbox shrink, one-way platform drop-through, lives, i-frames, and checkpoint respawn.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(InputReader))]
    public class RamboController : MonoBehaviour
    {
        [Header("Movement Physics")]
        public float MoveSpeed = 7.4f;
        public float GroundAccel = 58f;
        public float GroundDecel = 65f;
        public float AirAccel = 36f;
        public float JumpForce = 14.2f;
        public float VariableJumpCut = 0.5f;
        public float CoyoteTime = 0.10f;
        public float JumpBufferTime = 0.10f;
        public float FallMultiplier = 1.6f;

        [Header("Collision & Hitboxes")]
        public LayerMask GroundMask = ~0;
        public Vector2 StandingColliderSize = new Vector2(0.75f, 1.45f);
        public Vector2 StandingColliderOffset = new Vector2(0f, 0.0f);
        public Vector2 CrouchColliderSize = new Vector2(0.85f, 0.82f);
        public Vector2 CrouchColliderOffset = new Vector2(0f, -0.31f);

        [Header("Survival & Lives")]
        public int Lives = 3;
        public float RespawnDelay = 1.1f;
        public float SpawnInvulnerability = 2.4f;

        [Header("Procedural Khmer Sprites (Auto-filled if null)")]
        public Sprite IdleSprite;
        public Sprite RunSpriteA;
        public Sprite RunSpriteB;
        public Sprite JumpSprite;
        public Sprite CrouchSprite;

        public PlayerState CurrentState { get; private set; } = PlayerState.Idle;
        public int FacingDirection { get; private set; } = 1;
        public bool IsGrounded { get; private set; }
        public bool IsCrouching { get; private set; }
        public InputReader Input => _input;
        public HealthComponent Health => _health;

        private Rigidbody2D _rb;
        private BoxCollider2D _col;
        private HealthComponent _health;
        private InputReader _input;
        private SpriteRenderer _sr;
        private WeaponSystem _weapons;

        private float _coyoteTimer;
        private float _jumpBufferTimer;
        private float _hurtTimer;
        private float _animTimer;
        private bool _wasGrounded;
        private bool _shieldNotified;
        private bool _isRespawning;
        private readonly List<Collider2D> _ignoredOneWay = new List<Collider2D>();

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _col = GetComponent<BoxCollider2D>();
            _health = GetComponent<HealthComponent>();
            _input = GetComponent<InputReader>();
            _weapons = GetComponent<WeaponSystem>();
            _sr = GetComponentInChildren<SpriteRenderer>();

            if (_sr == null)
            {
                GameObject visual = new GameObject("Visual");
                visual.transform.SetParent(transform, false);
                _sr = visual.AddComponent<SpriteRenderer>();
                _sr.sortingOrder = 10;
            }

            if (GetComponent<HitFlash>() == null)
            {
                gameObject.AddComponent<HitFlash>();
            }

            _rb.freezeRotation = true;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _rb.gravityScale = 3.2f;

            _health.IsPlayer = true;
            _health.InvulnerabilityDuration = 0.75f;

            EnsureKhmerSprites();
        }

        private void Start()
        {
            GameManager gm = GameManager.EnsureInstance();
            DifficultyConfig diff = gm.ActiveDifficulty != null
                ? gm.ActiveDifficulty
                : DifficultyConfig.CreateRuntimeDefault(DifficultyLevel.Commando);

            Lives = diff.StartingLives;
            _health.Initialize(diff.PlayerMaxHp);
            gm.RegisterInitialSpawn(transform.position);

            GameEvents.RaisePlayerLivesChanged(Lives);
            GameEvents.RaisePlayerShieldChanged(false);

            _health.OnDamaged += HandleDamaged;
            _health.OnDied += HandleDied;
        }

        private void OnDestroy()
        {
            if (_health != null)
            {
                _health.OnDamaged -= HandleDamaged;
                _health.OnDied -= HandleDied;
            }
        }

        private void EnsureKhmerSprites()
        {
            if (IdleSprite == null) IdleSprite = KhmerArtGenerator.GetRamboIdleSprite();
            if (RunSpriteA == null) RunSpriteA = KhmerArtGenerator.GetRamboRunSpriteA();
            if (RunSpriteB == null) RunSpriteB = KhmerArtGenerator.GetRamboRunSpriteB();
            if (JumpSprite == null) JumpSprite = KhmerArtGenerator.GetRamboJumpSprite();
            if (CrouchSprite == null) CrouchSprite = KhmerArtGenerator.GetRamboCrouchSprite();

            if (_sr != null && _sr.sprite == null)
            {
                _sr.sprite = IdleSprite;
            }
        }

        private void Update()
        {
            GameManager gm = GameManager.Instance;
            if (_input.PausePressed && gm != null)
            {
                gm.TogglePause();
            }

            if (gm != null && gm.State != GamePlayState.Playing) return;
            if (CurrentState == PlayerState.Dead || _isRespawning) return;

            if (_shieldNotified && !_health.HasShield)
            {
                _shieldNotified = false;
                GameEvents.RaisePlayerShieldChanged(false);
            }
            else if (!_shieldNotified && _health.HasShield)
            {
                _shieldNotified = true;
            }

            if (_hurtTimer > 0f)
            {
                _hurtTimer -= Time.deltaTime;
            }

            if (Mathf.Abs(_input.MoveX) > 0.1f)
            {
                FacingDirection = _input.MoveX > 0f ? 1 : -1;
            }

            if (_input.JumpPressed)
            {
                if (IsGrounded && _input.CrouchHeld && TryDropThroughOneWay())
                {
                    _jumpBufferTimer = 0f;
                }
                else
                {
                    _jumpBufferTimer = JumpBufferTime;
                }
            }
            else if (_jumpBufferTimer > 0f)
            {
                _jumpBufferTimer -= Time.deltaTime;
            }

            // Variable jump height cut when releasing jump early
            Vector2 vel = _rb.GetVelocity();
            if (!_input.JumpHeld && vel.y > 0f)
            {
                _rb.SetVelocity(new Vector2(vel.x, vel.y * (1f - VariableJumpCut * Time.deltaTime * 12f)));
            }

            UpdateVisuals();
        }

        private void FixedUpdate()
        {
            GameManager gm = GameManager.Instance;
            if (gm != null && gm.State != GamePlayState.Playing) return;
            if (CurrentState == PlayerState.Dead || _isRespawning) return;

            CheckGrounded();

            if (IsGrounded)
            {
                _coyoteTimer = CoyoteTime;
                if (!_wasGrounded && _rb.GetVelocity().y <= 0.1f)
                {
                    GameEvents.RaisePlaySfx(SfxType.Land);
                }
            }
            else if (_coyoteTimer > 0f)
            {
                _coyoteTimer -= Time.fixedDeltaTime;
            }

            _wasGrounded = IsGrounded;

            bool wantCrouch = IsGrounded && _input.CrouchHeld && !_input.AimLockHeld;
            SetCrouchState(wantCrouch);

            // Horizontal movement (locked in place while AimLock or Crouching)
            float targetSpeed = (_input.AimLockHeld || IsCrouching) ? 0f : _input.MoveX * MoveSpeed;
            Vector2 vel = _rb.GetVelocity();
            float accel = IsGrounded
                ? (Mathf.Abs(targetSpeed) > 0.05f ? GroundAccel : GroundDecel)
                : AirAccel;

            if (_hurtTimer <= 0f)
            {
                vel.x = Mathf.MoveTowards(vel.x, targetSpeed, accel * Time.fixedDeltaTime);
            }

            // Jump execution with coyote time + jump buffer
            if (_jumpBufferTimer > 0f && _coyoteTimer > 0f && !IsCrouching)
            {
                vel.y = JumpForce;
                _jumpBufferTimer = 0f;
                _coyoteTimer = 0f;
                IsGrounded = false;
                GameEvents.RaisePlaySfx(SfxType.Jump);
            }

            // Snappier arcade fall gravity
            if (vel.y < 0f)
            {
                vel.y += Physics2D.gravity.y * (_rb.gravityScale * (FallMultiplier - 1f)) * Time.fixedDeltaTime;
            }

            _rb.SetVelocity(vel);
            UpdateStateMachine(vel);
        }

        private void CheckGrounded()
        {
            Bounds b = _col.bounds;
            Vector2 boxCenter = new Vector2(b.center.x, b.min.y - 0.04f);
            Vector2 boxSize = new Vector2(b.size.x * 0.86f, 0.09f);

            Collider2D[] hits = Physics2D.OverlapBoxAll(boxCenter, boxSize, 0f, GroundMask);
            IsGrounded = false;
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D hit = hits[i];
                if (hit == null || hit == _col || hit.isTrigger) continue;
                if (hit.transform.IsChildOf(transform)) continue;
                if (_ignoredOneWay.Contains(hit)) continue;
                if (hit.GetComponent<EnemyBaseProxy>() != null) continue;
                if (hit.CompareTag("Enemy") || hit.CompareTag("Projectile")) continue;

                IsGrounded = true;
                break;
            }
        }

        private bool TryDropThroughOneWay()
        {
            Bounds b = _col.bounds;
            Vector2 boxCenter = new Vector2(b.center.x, b.min.y - 0.08f);
            Vector2 boxSize = new Vector2(b.size.x * 0.88f, 0.18f);
            Collider2D[] hits = Physics2D.OverlapBoxAll(boxCenter, boxSize, 0f, GroundMask);

            bool dropped = false;
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D hit = hits[i];
                if (hit == null || hit == _col || hit.isTrigger) continue;
                if (hit.GetComponent<PlatformEffector2D>() != null)
                {
                    StartCoroutine(IgnorePlatformTemporarily(hit, 0.35f));
                    dropped = true;
                }
            }

            if (dropped)
            {
                IsGrounded = false;
                Vector2 v = _rb.GetVelocity();
                _rb.SetVelocity(new Vector2(v.x, -2.5f));
            }

            return dropped;
        }

        private IEnumerator IgnorePlatformTemporarily(Collider2D platform, float duration)
        {
            if (!_ignoredOneWay.Contains(platform))
            {
                _ignoredOneWay.Add(platform);
                Physics2D.IgnoreCollision(_col, platform, true);
            }

            yield return new WaitForSeconds(duration);

            if (platform != null && _col != null)
            {
                Physics2D.IgnoreCollision(_col, platform, false);
            }
            _ignoredOneWay.Remove(platform);
        }

        private void SetCrouchState(bool crouch)
        {
            if (IsCrouching == crouch) return;
            IsCrouching = crouch;
            _col.size = crouch ? CrouchColliderSize : StandingColliderSize;
            _col.offset = crouch ? CrouchColliderOffset : StandingColliderOffset;
        }

        private void UpdateStateMachine(Vector2 vel)
        {
            if (CurrentState == PlayerState.Dead) return;
            if (_hurtTimer > 0f)
            {
                CurrentState = PlayerState.Hurt;
                return;
            }

            if (!IsGrounded)
            {
                CurrentState = vel.y > 0.1f ? PlayerState.Jump : PlayerState.Fall;
            }
            else if (IsCrouching)
            {
                CurrentState = PlayerState.Crouch;
            }
            else if (Mathf.Abs(vel.x) > 0.25f)
            {
                CurrentState = PlayerState.Run;
            }
            else
            {
                CurrentState = PlayerState.Idle;
            }
        }

        private void UpdateVisuals()
        {
            if (_sr == null) return;
            _sr.flipX = FacingDirection < 0;

            switch (CurrentState)
            {
                case PlayerState.Crouch:
                    _sr.sprite = CrouchSprite;
                    break;
                case PlayerState.Jump:
                case PlayerState.Fall:
                    _sr.sprite = JumpSprite;
                    break;
                case PlayerState.Run:
                    _animTimer += Time.deltaTime * 9f;
                    _sr.sprite = (Mathf.FloorToInt(_animTimer) % 2 == 0) ? RunSpriteA : RunSpriteB;
                    break;
                default:
                    _sr.sprite = IdleSprite;
                    break;
            }

            if (_health.HasShield)
            {
                _sr.color = new Color(0.75f, 0.95f, 1f, _sr.color.a);
            }
            else if (!_health.IsInvulnerable)
            {
                _sr.color = Color.white;
            }
        }

        private void HandleDamaged(DamageInfo damage)
        {
            if (!_health.IsAlive) return;
            _hurtTimer = 0.16f;
            Vector2 knock = damage.Knockback.sqrMagnitude > 0.01f
                ? damage.Knockback
                : new Vector2(-FacingDirection * 4.5f, 4.2f);
            _rb.SetVelocity(knock);
        }

        private void HandleDied(DamageInfo damage)
        {
            if (_isRespawning) return;
            CurrentState = PlayerState.Dead;
            _rb.SetVelocity(Vector2.zero);
            ExplosionVfx.Spawn(transform.position, 1.1f);
            StartCoroutine(RespawnRoutine());
        }

        private IEnumerator RespawnRoutine()
        {
            _isRespawning = true;
            if (_sr != null) _sr.enabled = false;
            _col.enabled = false;
            _rb.simulated = false;

            Lives = Mathf.Max(0, Lives - 1);
            GameEvents.RaisePlayerLivesChanged(Lives);

            yield return new WaitForSeconds(RespawnDelay);

            if (Lives <= 0)
            {
                GameManager.EnsureInstance().TriggerGameOver();
                yield break;
            }

            Vector2 respawnPos = GameManager.EnsureInstance().ActiveCheckpoint + new Vector2(0f, 1.4f);
            transform.position = respawnPos;
            _rb.simulated = true;
            _rb.SetVelocity(Vector2.zero);
            _col.enabled = true;
            if (_sr != null) _sr.enabled = true;

            SetCrouchState(false);
            _health.Initialize(_health.MaxHp);
            _health.GrantInvulnerability(SpawnInvulnerability);
            if (_weapons != null)
            {
                _weapons.EnsureFallbackWeapon();
            }

            CurrentState = PlayerState.Idle;
            _isRespawning = false;
        }

        public void GrantExtraLife()
        {
            Lives++;
            GameEvents.RaisePlayerLivesChanged(Lives);
            GameEvents.RaiseStatusBanner("1-UP! EXTRA LIFE");
        }
    }

    /// <summary>
    /// Lightweight marker component placed on enemy root objects so ground checks skip enemies cleanly.
    /// </summary>
    public class EnemyBaseProxy : MonoBehaviour { }
}
