using UnityEngine;
using RamboGame.Data;
using RamboGame.Player;
using RamboGame.Systems;

namespace RamboGame.Level
{
    /// <summary>
    /// Angkor sandstone temple lantern checkpoint that lights up golden when Rambo passes it.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class Checkpoint : MonoBehaviour
    {
        private bool _activated;
        private SpriteRenderer _sr;

        private void Awake()
        {
            BoxCollider2D col = GetComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1.2f, 2.6f);

            _sr = GetComponent<SpriteRenderer>();
            if (_sr == null) _sr = gameObject.AddComponent<SpriteRenderer>();
            _sr.sprite = KhmerArtGenerator.GetCheckpointSprite(false);
            _sr.sortingOrder = 5;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_activated) return;
            if (other.GetComponent<RamboController>() == null) return;

            _activated = true;
            _sr.sprite = KhmerArtGenerator.GetCheckpointSprite(true);
            GameEvents.RaiseCheckpointReached(transform.position);
        }
    }
}
