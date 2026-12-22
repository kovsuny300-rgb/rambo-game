using UnityEngine;
using RamboGame.Data;
using RamboGame.Player;
using RamboGame.Systems;
using RamboGame.VFX;

namespace RamboGame.Combat
{
    /// <summary>
    /// Throwable parabolic Frag Grenade with bounce physics, warning fuse blink, and AoE explosion.
    /// Shared by Rambo and Grenadier enemies.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    public class Grenade : MonoBehaviour
    {
        public float FuseDuration = 1.35f;
        public float ExplosionRadius = 3.0f;
        public int Damage = 75;
        public bool FromPlayer = true;

        private Rigidbody2D _rb;
        private SpriteRenderer _sr;
        private float _explodeAt;
        private bool _detonated;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 2.4f;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            CircleCollider2D col = GetComponent<CircleCollider2D>();
            col.radius = 0.16f;
            PhysicsMaterial2D bounceMat = new PhysicsMaterial2D("GrenadeBounce")
            {
                bounciness = 0.45f,
                friction = 0.35f
            };
            col.sharedMaterial = bounceMat;

            _sr = GetComponent<SpriteRenderer>();
            if (_sr == null) _sr = gameObject.AddComponent<SpriteRenderer>();
            _sr.sprite = KhmerArtGenerator.GetGrenadeSprite();
            _sr.sortingOrder = 15;
        }

        public static Grenade Spawn(Vector2 origin, Vector2 velocity, int damage, float radius, bool fromPlayer, float fuse = 1.35f)
        {
            GameObject go = new GameObject("FragGrenade");
            go.transform.position = origin;
            Grenade g = go.AddComponent<Grenade>();
            g.Damage = damage;
            g.ExplosionRadius = radius;
            g.FromPlayer = fromPlayer;
            g.FuseDuration = fuse;
            g._explodeAt = Time.time + fuse;
            g._rb.SetVelocity(velocity);
            g._rb.angularVelocity = fromPlayer ? -420f : 420f;
            return g;
        }

        private void Update()
        {
            if (_detonated) return;

            float remaining = _explodeAt - Time.time;
            if (remaining <= 0f)
            {
                Detonate();
                return;
            }

            if (_sr != null && remaining < 0.55f)
            {
                _sr.color = Mathf.PingPong(Time.time * 20f, 1f) > 0.5f ? Color.red : Color.white;
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (_detonated) return;

            IDamageable target = collision.collider.GetComponentInParent<IDamageable>();
            if (target != null && target.IsAlive)
            {
                bool hitPlayer = collision.collider.GetComponentInParent<RamboController>() != null;
                if ((FromPlayer && !hitPlayer) || (!FromPlayer && hitPlayer))
                {
                    Detonate();
                    return;
                }
            }

            GameEvents.RaisePlaySfx(SfxType.GrenadeBounce);
        }

        private void Detonate()
        {
            if (_detonated) return;
            _detonated = true;

            ExplosionVfx.Spawn(transform.position, ExplosionRadius * 0.78f);
            GameEvents.RaisePlaySfx(SfxType.Explosion);
            GameEvents.RaiseCameraShake(0.35f, 0.25f);
            GameEvents.RaiseExplosion(transform.position, ExplosionRadius);
            GameManager.EnsureInstance().TriggerHitStop(0.035f);

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, ExplosionRadius);
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i] == null) continue;
                IDamageable dmg = hits[i].GetComponentInParent<IDamageable>();
                if (dmg == null || !dmg.IsAlive) continue;

                bool isPlayer = hits[i].GetComponentInParent<RamboController>() != null;
                if (FromPlayer && isPlayer) continue;

                Vector2 push = ((Vector2)hits[i].transform.position - (Vector2)transform.position).normalized * 7.5f + Vector2.up * 2.5f;
                dmg.TakeDamage(new DamageInfo(Damage, transform.position, push, FromPlayer, true, false));
            }

            Destroy(gameObject);
        }
    }
}
