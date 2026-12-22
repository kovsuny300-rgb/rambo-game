using System;
using UnityEngine;
using RamboGame.Data;
using RamboGame.VFX;

namespace RamboGame.Combat
{
    /// <summary>
    /// Reusable health, invulnerability frames, shield absorption, and IDamageable receiver
    /// shared by Rambo, enemies, bosses, destructible crates, and explosive barrels.
    /// </summary>
    public class HealthComponent : MonoBehaviour, IDamageable
    {
        public int MaxHp = 100;
        public int CurrentHp;
        public float InvulnerabilityDuration = 0.0f;
        public bool IsPlayer = false;
        public bool IsArmored = false;

        public bool IsAlive => CurrentHp > 0;
        public bool IsInvulnerable => Time.time < _invulnerableUntil;
        public bool HasShield => Time.time < _shieldUntil;

        public event Action<int, int> OnHealthChanged;
        public event Action<DamageInfo> OnDamaged;
        public event Action<DamageInfo> OnDied;

        private float _invulnerableUntil;
        private float _shieldUntil;
        private HitFlash _hitFlash;
        private SpriteRenderer _spriteRenderer;

        private void Awake()
        {
            if (CurrentHp <= 0) CurrentHp = MaxHp;
            _hitFlash = GetComponent<HitFlash>();
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        private void Update()
        {
            if (IsPlayer && _spriteRenderer != null)
            {
                if (IsInvulnerable)
                {
                    float blink = Mathf.PingPong(Time.time * 24f, 1f);
                    Color c = _spriteRenderer.color;
                    c.a = blink > 0.5f ? 1f : 0.25f;
                    _spriteRenderer.color = c;
                }
                else if (_spriteRenderer.color.a < 0.99f)
                {
                    Color c = _spriteRenderer.color;
                    c.a = 1f;
                    _spriteRenderer.color = c;
                }
            }
        }

        public void Initialize(int maxHp)
        {
            MaxHp = Mathf.Max(1, maxHp);
            CurrentHp = MaxHp;
            OnHealthChanged?.Invoke(CurrentHp, MaxHp);
            if (IsPlayer)
            {
                GameEvents.RaisePlayerHealthChanged(CurrentHp, MaxHp);
            }
        }

        public void GrantInvulnerability(float duration)
        {
            _invulnerableUntil = Mathf.Max(_invulnerableUntil, Time.time + duration);
        }

        public void ActivateShield(float duration)
        {
            _shieldUntil = Time.time + duration;
            if (IsPlayer)
            {
                GameEvents.RaisePlayerShieldChanged(true);
            }
        }

        public void Heal(int amount)
        {
            if (!IsAlive || amount <= 0) return;
            CurrentHp = Mathf.Min(MaxHp, CurrentHp + amount);
            OnHealthChanged?.Invoke(CurrentHp, MaxHp);
            if (IsPlayer)
            {
                GameEvents.RaisePlayerHealthChanged(CurrentHp, MaxHp);
            }
        }

        public void KillInstant()
        {
            if (!IsAlive) return;
            _invulnerableUntil = 0f;
            _shieldUntil = 0f;
            TakeDamage(new DamageInfo(CurrentHp + 999, transform.position, Vector2.zero, !IsPlayer));
        }

        public void TakeDamage(DamageInfo damage)
        {
            if (!IsAlive) return;
            if (IsPlayer && damage.FromPlayer) return;
            if (!IsPlayer && !damage.FromPlayer && !damage.IsExplosive) return;
            if (IsInvulnerable) return;

            int finalDamage = damage.Amount;
            if (IsArmored && damage.IsExplosive)
            {
                finalDamage = Mathf.RoundToInt(finalDamage * 1.65f);
            }
            else if (IsArmored && !damage.IsExplosive)
            {
                finalDamage = Mathf.Max(1, Mathf.RoundToInt(finalDamage * 0.55f));
            }

            if (HasShield)
            {
                finalDamage = Mathf.Max(1, Mathf.RoundToInt(finalDamage * 0.35f));
            }

            CurrentHp = Mathf.Max(0, CurrentHp - finalDamage);

            if (InvulnerabilityDuration > 0f && CurrentHp > 0)
            {
                GrantInvulnerability(InvulnerabilityDuration);
            }

            if (_hitFlash != null)
            {
                _hitFlash.Flash();
            }

            OnHealthChanged?.Invoke(CurrentHp, MaxHp);
            OnDamaged?.Invoke(damage);

            if (IsPlayer)
            {
                GameEvents.RaisePlayerHealthChanged(CurrentHp, MaxHp);
                GameEvents.RaisePlaySfx(CurrentHp > 0 ? SfxType.PlayerHurt : SfxType.PlayerDeath);
                GameEvents.RaiseCameraShake(CurrentHp > 0 ? 0.16f : 0.35f, 0.18f);
            }
            else
            {
                GameEvents.RaisePlaySfx(CurrentHp > 0 ? SfxType.EnemyHit : SfxType.EnemyDeath);
            }

            if (CurrentHp <= 0)
            {
                OnDied?.Invoke(damage);
            }
        }
    }
}
