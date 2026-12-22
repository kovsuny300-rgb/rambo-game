using UnityEngine;
using RamboGame.Combat;
using RamboGame.Data;
using RamboGame.Systems;
using RamboGame.VFX;

namespace RamboGame.Level
{
    /// <summary>
    /// Captive ally/villager in a bamboo jungle cage. Shoot or knife the cage to rescue for bonus points & guaranteed drop!
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(HealthComponent))]
    public class PowHostage : MonoBehaviour
    {
        public PickupType RewardPickup = PickupType.KhmerFireBow;
        public int RescueScore = 500;

        private HealthComponent _health;
        private SpriteRenderer _sr;
        private bool _rescued;

        private void Awake()
        {
            _health = GetComponent<HealthComponent>();
            _health.IsPlayer = false;
            _sr = GetComponent<SpriteRenderer>();
            if (_sr == null) _sr = gameObject.AddComponent<SpriteRenderer>();
            _sr.sprite = KhmerArtGenerator.GetPowCageSprite(false);
            _sr.sortingOrder = 7;

            if (GetComponent<HitFlash>() == null) gameObject.AddComponent<HitFlash>();
        }

        private void Start()
        {
            _health.Initialize(20);
            _health.OnDied += HandleCageBroken;
        }

        private void HandleCageBroken(DamageInfo damage)
        {
            if (_rescued) return;
            _rescued = true;

            _sr.sprite = KhmerArtGenerator.GetPowCageSprite(true);
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            ExplosionVfx.SpawnSpark(transform.position);
            GameManager.EnsureInstance().RegisterPowRescued(RescueScore);
            PickupItem.Spawn(transform.position + new Vector3(0.6f, 0.4f, 0f), RewardPickup);

            Destroy(gameObject, 1.8f);
        }
    }
}
