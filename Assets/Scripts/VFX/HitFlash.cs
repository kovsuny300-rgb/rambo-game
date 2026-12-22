using System.Collections;
using UnityEngine;

namespace RamboGame.VFX
{
    /// <summary>
    /// Classic arcade white hit-flash feedback when enemies, bosses, or destructibles take damage.
    /// </summary>
    public class HitFlash : MonoBehaviour
    {
        public float FlashDuration = 0.08f;
        public Color FlashColor = new Color(1f, 0.92f, 0.75f, 1f);

        private SpriteRenderer _sr;
        private Color _originalColor = Color.white;
        private Coroutine _routine;

        private void Awake()
        {
            _sr = GetComponentInChildren<SpriteRenderer>();
            if (_sr != null) _originalColor = _sr.color;
        }

        public void Flash()
        {
            if (_sr == null) _sr = GetComponentInChildren<SpriteRenderer>();
            if (_sr == null || !gameObject.activeInHierarchy) return;

            if (_routine != null) StopCoroutine(_routine);
            _routine = StartCoroutine(FlashRoutine());
        }

        private IEnumerator FlashRoutine()
        {
            _sr.color = FlashColor;
            yield return new WaitForSeconds(FlashDuration);
            if (_sr != null) _sr.color = _originalColor;
            _routine = null;
        }
    }
}
