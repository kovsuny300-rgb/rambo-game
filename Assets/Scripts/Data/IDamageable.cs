using UnityEngine;

namespace RamboGame.Data
{
    public struct DamageInfo
    {
        public int Amount;
        public Vector2 HitPoint;
        public Vector2 Knockback;
        public bool IsExplosive;
        public bool IsMelee;
        public bool FromPlayer;

        public DamageInfo(
            int amount,
            Vector2 hitPoint,
            Vector2 knockback,
            bool fromPlayer,
            bool isExplosive = false,
            bool isMelee = false)
        {
            Amount = amount;
            HitPoint = hitPoint;
            Knockback = knockback;
            FromPlayer = fromPlayer;
            IsExplosive = isExplosive;
            IsMelee = isMelee;
        }
    }

    public interface IDamageable
    {
        bool IsAlive { get; }
        void TakeDamage(DamageInfo damage);
    }
}
