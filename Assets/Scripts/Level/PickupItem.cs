using UnityEngine;
using RamboGame.Combat;
using RamboGame.Data;
using RamboGame.Player;
using RamboGame.Systems;

namespace RamboGame.Level
{
    /// <summary>
    /// Floating arcade pickup for weapons, ammo, grenades, medkits, extra lives (1-UP), and shields.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class PickupItem : MonoBehaviour
    {
        public PickupType Type = PickupType.Medkit;

        private SpriteRenderer _sr;
        private Vector3 _basePos;

        private void Awake()
        {
            BoxCollider2D col = GetComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.85f, 0.85f);

            _sr = GetComponent<SpriteRenderer>();
            if (_sr == null) _sr = gameObject.AddComponent<SpriteRenderer>();
            _sr.sortingOrder = 12;
        }

        private void Start()
        {
            _basePos = transform.position;
            _sr.sprite = KhmerArtGenerator.GetPickupSprite(Type);
        }

        private void Update()
        {
            float bob = Mathf.Sin(Time.time * 4.5f) * 0.14f;
            transform.position = _basePos + new Vector3(0f, bob, 0f);
        }

        public static PickupItem Spawn(Vector3 position, PickupType type)
        {
            GameObject go = new GameObject($"Pickup_{type}");
            go.transform.position = position;
            PickupItem item = go.AddComponent<PickupItem>();
            item.Type = type;
            item._basePos = position;
            if (item._sr != null)
            {
                item._sr.sprite = KhmerArtGenerator.GetPickupSprite(type);
            }
            return item;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            RamboController player = other.GetComponent<RamboController>();
            if (player == null) return;

            WeaponSystem weapons = player.GetComponent<WeaponSystem>();

            switch (Type)
            {
                case PickupType.HeavyMG:
                    weapons?.GiveWeaponPickup(WeaponType.HeavyMG);
                    break;
                case PickupType.SpreadShotgun:
                    weapons?.GiveWeaponPickup(WeaponType.SpreadShotgun);
                    break;
                case PickupType.RocketLauncher:
                    weapons?.GiveWeaponPickup(WeaponType.RocketLauncher);
                    break;
                case PickupType.KhmerFireBow:
                    weapons?.GiveWeaponPickup(WeaponType.KhmerFireBow);
                    break;
                case PickupType.AmmoRefill:
                    weapons?.AddAmmoToActiveOrSpecial();
                    break;
                case PickupType.GrenadePack:
                    weapons?.AddGrenades(3);
                    break;
                case PickupType.Medkit:
                    player.Health.Heal(40);
                    GameEvents.RaiseStatusBanner("+40 HP MEDKIT");
                    break;
                case PickupType.ExtraLife:
                    player.GrantExtraLife();
                    break;
                case PickupType.ShieldBuff:
                    player.Health.ActivateShield(10f);
                    GameEvents.RaiseStatusBanner("ANGKOR SHIELD ACTIVE (10s)");
                    break;
            }

            GameEvents.RaisePlaySfx(SfxType.Pickup);
            GameManager.EnsureInstance().AddScore(100);
            Destroy(gameObject);
        }
    }
}
