using System.Collections;
using UnityEngine;
using RamboGame.Combat;
using RamboGame.Data;
using RamboGame.Player;
using RamboGame.Systems;
using RamboGame.VFX;

namespace RamboGame.Enemies
{
    /// <summary>
    /// Pressure-triggered jungle landmine with warning beep/blink before exploding.
    /// Can also be detonated early by shooting it.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(HealthComponent))]
    public class JungleLandmine : MonoBehaviour
    {
        public float TriggerDelay = 0.55f;
        public float BlastRadius = 2.4f;
        public int Damage = 35;

        private bool _armed;
        private bool _exploded;
        private SpriteRenderer _sr;
        private HealthComponent _health;

        private void Awake()
        {
            BoxCollider2D col = GetComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.8f, 0.45f);

            _sr = GetComponent<SpriteRenderer>();
            if (_sr == null) _sr = gameObject.AddComponent<SpriteRenderer>();
            _sr.sprite = KhmerArtGenerator.GetLandmineSprite();
            _sr.sortingOrder = 8;

            _health = GetComponent<HealthComponent>();
            _health.IsPlayer = false;
            _health.Initialize(10);
            _health.OnDied += _ => Detonate();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_armed || _exploded) return;
            if (other.GetComponent<RamboController>() != null)
            {
                _armed = true;
                StartCoroutine(CountdownAndExplode());
            }
        }

        private IEnumerator CountdownAndExplode()
        {
            float elapsed = 0f;
            GameEvents.RaisePlaySfx(SfxType.MineBeep);
            while (elapsed < TriggerDelay)
            {
                if (_sr != null)
                {
                    _sr.color = Mathf.PingPong(elapsed * 26f, 1f) > 0.5f ? Color.red : Color.yellow;
                }
                elapsed += Time.deltaTime;
                yield return null;
            }
            Detonate();
        }

        private void Detonate()
        {
            if (_exploded) return;
            _exploded = true;

            ExplosionVfx.Spawn(transform.position, BlastRadius * 0.75f);
            GameEvents.RaisePlaySfx(SfxType.Explosion);
            GameEvents.RaiseCameraShake(0.28f, 0.2f);
            GameEvents.RaiseExplosion(transform.position, BlastRadius);

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, BlastRadius);
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i] == null) continue;
                IDamageable dmg = hits[i].GetComponentInParent<IDamageable>();
                if (dmg != null && dmg.IsAlive)
                {
                    Vector2 push = ((Vector2)hits[i].transform.position - (Vector2)transform.position).normalized * 6f + Vector2.up * 3f;
                    dmg.TakeDamage(new DamageInfo(Damage, transform.position, push, false, true, false));
                }
            }

            Destroy(gameObject);
        }
    }
}
