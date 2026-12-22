using UnityEngine;
using RamboGame.Data;
using RamboGame.Player;
using RamboGame.Systems;
using RamboGame.VFX;

namespace RamboGame.Combat
{
    /// <summary>
    /// Pooled projectile supporting bullets, heavy rounds, RPG rockets, and Angkor Fire Arrows.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    public class Projectile : MonoBehaviour
    {
        private Rigidbody2D _rb;
        private SpriteRenderer _sr;
        private ProjectilePool _pool;

        private int _damage;
        private bool _fromPlayer;
        private bool _isExplosive;
        private float _explosionRadius;
        private float _expireTime;
        private Vector2 _direction;
        private bool _released;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0f;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            CircleCollider2D col = GetComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.14f;

            _sr = GetComponent<SpriteRenderer>();
            if (_sr == null) _sr = gameObject.AddComponent<SpriteRenderer>();
            _sr.sortingOrder = 15;
        }

        public void Launch(
            ProjectilePool pool,
            Vector2 origin,
            Vector2 direction,
            float speed,
            int damage,
            bool fromPlayer,
            bool isExplosive,
            float explosionRadius,
            float lifetime,
            Color tint,
            Sprite sprite)
        {
            _pool = pool;
            _direction = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.right;
            _damage = damage;
            _fromPlayer = fromPlayer;
            _isExplosive = isExplosive;
            _explosionRadius = explosionRadius;
            _expireTime = Time.time + lifetime;
            _released = false;

            transform.position = origin;
            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);

            _sr.sprite = sprite != null ? sprite : KhmerArtGenerator.GetBulletSprite(isExplosive);
            _sr.color = tint;
            transform.localScale = isExplosive ? new Vector3(1.45f, 1.45f, 1f) : Vector3.one;

            gameObject.SetActive(true);
            _rb.SetVelocity(_direction * speed);
        }

        private void Update()
        {
            if (Time.time >= _expireTime)
            {
                ReturnToPool();
                return;
            }

            UnityEngine.Camera mainCam = UnityEngine.Camera.main;
            if (mainCam != null)
            {
                Vector3 vp = mainCam.WorldToViewportPoint(transform.position);
                if (vp.x < -0.25f || vp.x > 1.25f || vp.y < -0.25f || vp.y > 1.25f)
                {
                    ReturnToPool();
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_released || other == null) return;
            if (other.GetComponent<Projectile>() != null) return;
            if (other.GetComponent<Grenade>() != null) return;

            bool isPlayerObj = other.GetComponent<RamboController>() != null;
            if (_fromPlayer && isPlayerObj) return;
            if (!_fromPlayer && other.GetComponent<EnemyBaseProxy>() != null) return;

            IDamageable damageable = other.GetComponentInParent<IDamageable>();
            if (damageable != null && damageable.IsAlive)
            {
                if (_isExplosive)
                {
                    Detonate();
                }
                else
                {
                    damageable.TakeDamage(new DamageInfo(
                        _damage,
                        transform.position,
                        _direction * 3.5f,
                        _fromPlayer,
                        false,
                        false));
                    ExplosionVfx.SpawnSpark(transform.position);
                }

                ReturnToPool();
                return;
            }

            // Solid terrain hit (ignore non-solid triggers like checkpoints/arena zones/pickups)
            if (!other.isTrigger && other.GetComponent<PlatformEffector2D>() == null)
            {
                if (_isExplosive)
                {
                    Detonate();
                }
                else
                {
                    ExplosionVfx.SpawnSpark(transform.position);
                }
                ReturnToPool();
            }
        }

        private void Detonate()
        {
            float rad = Mathf.Max(1.2f, _explosionRadius);
            ExplosionVfx.Spawn(transform.position, rad * 0.7f);
            GameEvents.RaisePlaySfx(SfxType.Explosion);
            GameEvents.RaiseCameraShake(0.28f, 0.22f);
            GameEvents.RaiseExplosion(transform.position, rad);

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, rad);
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i] == null) continue;
                IDamageable dmg = hits[i].GetComponentInParent<IDamageable>();
                if (dmg == null || !dmg.IsAlive) continue;

                bool hitIsPlayer = hits[i].GetComponentInParent<RamboController>() != null;
                if (_fromPlayer && hitIsPlayer) continue;

                Vector2 push = ((Vector2)hits[i].transform.position - (Vector2)transform.position).normalized * 6f;
                dmg.TakeDamage(new DamageInfo(_damage, transform.position, push, _fromPlayer, true, false));
            }
        }

        private void ReturnToPool()
        {
            if (_released) return;
            _released = true;
            _rb.SetVelocity(Vector2.zero);
            if (_pool != null)
            {
                _pool.Release(this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
