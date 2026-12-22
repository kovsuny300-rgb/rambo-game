using UnityEngine;
using UnityEngine.Pool;

namespace RamboGame.Combat
{
    /// <summary>
    /// Object pool for player and enemy projectiles using UnityEngine.Pool to keep firefights at 60 FPS.
    /// </summary>
    public class ProjectilePool : MonoBehaviour
    {
        public static ProjectilePool Instance { get; private set; }

        private ObjectPool<Projectile> _pool;

        public static ProjectilePool EnsureInstance()
        {
            if (Instance != null) return Instance;
            ProjectilePool existing = FindFirstObjectByType<ProjectilePool>();
            if (existing != null)
            {
                Instance = existing;
                return Instance;
            }

            GameObject go = new GameObject("ProjectilePool");
            Instance = go.AddComponent<ProjectilePool>();
            return Instance;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            _pool = new ObjectPool<Projectile>(
                CreateProjectile,
                p => p.gameObject.SetActive(true),
                p => p.gameObject.SetActive(false),
                p => { if (p != null) Destroy(p.gameObject); },
                false,
                40,
                250);
        }

        private Projectile CreateProjectile()
        {
            GameObject go = new GameObject("Projectile");
            go.transform.SetParent(transform, false);
            return go.AddComponent<Projectile>();
        }

        public Projectile Spawn(
            Vector2 origin,
            Vector2 direction,
            float speed,
            int damage,
            bool fromPlayer,
            bool isExplosive = false,
            float explosionRadius = 0f,
            float lifetime = 2.0f,
            Color? tint = null,
            Sprite sprite = null)
        {
            Projectile p = _pool.Get();
            p.Launch(
                this,
                origin,
                direction,
                speed,
                damage,
                fromPlayer,
                isExplosive,
                explosionRadius,
                lifetime,
                tint ?? (fromPlayer ? new Color(1f, 0.9f, 0.35f) : new Color(1f, 0.25f, 0.25f)),
                sprite);
            return p;
        }

        public void Release(Projectile p)
        {
            if (p != null && _pool != null)
            {
                _pool.Release(p);
            }
        }
    }
}
