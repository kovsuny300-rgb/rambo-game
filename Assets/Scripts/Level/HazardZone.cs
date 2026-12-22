using UnityEngine;
using RamboGame.Combat;
using RamboGame.Data;
using RamboGame.Player;

namespace RamboGame.Level
{
    /// <summary>
    /// Instant-death bottomless pit or jungle river/spike hazard zone.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class HazardZone : MonoBehaviour
    {
        public bool InstantKill = true;
        public int DamageAmount = 25;

        private void Awake()
        {
            BoxCollider2D col = GetComponent<BoxCollider2D>();
            col.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            RamboController player = other.GetComponent<RamboController>();
            if (player != null)
            {
                if (InstantKill)
                {
                    player.Health.KillInstant();
                }
                else
                {
                    player.Health.TakeDamage(new DamageInfo(DamageAmount, transform.position, Vector2.up * 8f, false));
                }
            }
        }
    }
}
