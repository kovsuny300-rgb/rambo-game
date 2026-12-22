using UnityEngine;
using RamboGame.Combat;
using RamboGame.Data;
using RamboGame.Systems;
using RamboGame.VFX;

namespace RamboGame.Level
{
    public enum PropKind
    {
        WoodenCrate,
        SandstoneBarricade,
        ExplosiveBarrel
    }

    /// <summary>
    /// Interactive level props: destructible crates, Angkor sandstone cover, and chain-reaction explosive red barrels.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(HealthComponent))]
    public class DestructibleProp : MonoBehaviour
    {
        public PropKind Kind = PropKind.WoodenCrate;
        public bool DropPickupOnBreak = false;
        public PickupType DropType = PickupType.AmmoRefill;
        public float BarrelExplosionRadius = 3.2f;
        public int BarrelExplosionDamage = 85;

        private HealthComponent _health;
        private SpriteRenderer _sr;
        private bool _destroyed;

        private void Awake()
        {
            _health = GetComponent<HealthComponent>();
            _health.IsPlayer = false;
            _sr = GetComponent<SpriteRenderer>();
            if (_sr == null) _sr = gameObject.AddComponent<SpriteRenderer>();
            _sr.sortingOrder = 7;

            if (GetComponent<HitFlash>() == null) gameObject.AddComponent<HitFlash>();
            ConfigureVisual();
        }

        private void Start()
        {
            int hp = Kind == PropKind.SandstoneBarricade ? 70 : (Kind == PropKind.ExplosiveBarrel ? 20 : 30);
            _health.Initialize(hp);
            _health.OnDied += HandleBroken;
        }

        public void ConfigureVisual()
        {
            _sr.sprite = KhmerArtGenerator.GetPropSprite(Kind);
        }

        private void HandleBroken(DamageInfo damage)
        {
            if (_destroyed) return;
            _destroyed = true;

            GameManager.EnsureInstance().AddScore(50);

            if (Kind == PropKind.ExplosiveBarrel)
            {
                ExplosionVfx.Spawn(transform.position, BarrelExplosionRadius * 0.8f);
                GameEvents.RaisePlaySfx(SfxType.Explosion);
                GameEvents.RaiseCameraShake(0.36f, 0.25f);
                GameEvents.RaiseExplosion(transform.position, BarrelExplosionRadius);
                GameManager.EnsureInstance().TriggerHitStop(0.03f);

                Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, BarrelExplosionRadius);
                for (int i = 0; i < hits.Length; i++)
                {
                    if (hits[i] == null || hits[i].gameObject == gameObject) continue;
                    IDamageable target = hits[i].GetComponentInParent<IDamageable>();
                    if (target != null && target.IsAlive)
                    {
                        Vector2 push = ((Vector2)hits[i].transform.position - (Vector2)transform.position).normalized * 7f;
                        target.TakeDamage(new DamageInfo(BarrelExplosionDamage, transform.position, push, true, true, false));
                    }
                }
            }
            else
            {
                ExplosionVfx.Spawn(transform.position, 0.65f);
            }

            if (DropPickupOnBreak)
            {
                PickupItem.Spawn(transform.position + Vector3.up * 0.35f, DropType);
            }

            Destroy(gameObject);
        }
    }
}
