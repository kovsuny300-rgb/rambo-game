using UnityEngine;
using RamboGame.Systems;

namespace RamboGame.VFX
{
    /// <summary>
    /// Crisp pixel-art arcade explosion, muzzle flash, bullet spark, and Kampit knife slash effects.
    /// </summary>
    public class ExplosionVfx : MonoBehaviour
    {
        private SpriteRenderer _sr;
        private float _duration = 0.32f;
        private float _elapsed;
        private Vector3 _startScale;
        private Vector3 _endScale;
        private Color _startColor;
        private Color _endColor;

        private void Update()
        {
            _elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_elapsed / Mathf.Max(0.01f, _duration));
            transform.localScale = Vector3.Lerp(_startScale, _endScale, t);
            if (_sr != null)
            {
                _sr.color = Color.Lerp(_startColor, _endColor, t);
            }
            if (_elapsed >= _duration)
            {
                Destroy(gameObject);
            }
        }

        public static void Spawn(Vector3 position, float scale = 1.0f)
        {
            CreateBurst(
                "PixelExplosion",
                position,
                KhmerArtGenerator.GetExplosionSprite(),
                Vector3.one * (0.45f * scale),
                Vector3.one * (1.75f * scale),
                new Color(1f, 0.92f, 0.45f, 1f),
                new Color(0.9f, 0.2f, 0.05f, 0f),
                0.34f,
                20);
        }

        public static void SpawnSpark(Vector3 position)
        {
            CreateBurst(
                "HitSpark",
                position,
                KhmerArtGenerator.GetSparkSprite(),
                Vector3.one * 0.6f,
                Vector3.one * 1.15f,
                new Color(1f, 0.96f, 0.65f, 1f),
                new Color(1f, 0.45f, 0.1f, 0f),
                0.12f,
                19);
        }

        public static void SpawnMuzzleFlash(Vector3 position, Vector2 dir)
        {
            GameObject go = CreateBurst(
                "MuzzleFlash",
                position,
                KhmerArtGenerator.GetSparkSprite(),
                Vector3.one * 0.9f,
                Vector3.one * 0.35f,
                new Color(1f, 0.95f, 0.55f, 1f),
                new Color(1f, 0.5f, 0.1f, 0f),
                0.06f,
                18);
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            go.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        public static void SpawnKnifeSlash(Vector3 position, int facing)
        {
            GameObject go = CreateBurst(
                "KampitSlash",
                position,
                KhmerArtGenerator.GetKnifeSlashSprite(),
                new Vector3(facing * 0.8f, 0.8f, 1f),
                new Vector3(facing * 1.45f, 1.35f, 1f),
                new Color(1f, 0.98f, 0.85f, 1f),
                new Color(0.95f, 0.78f, 0.25f, 0f),
                0.15f,
                19);
            go.transform.localScale = new Vector3(facing, 1f, 1f);
        }

        private static GameObject CreateBurst(
            string name,
            Vector3 pos,
            Sprite sprite,
            Vector3 startScale,
            Vector3 endScale,
            Color startColor,
            Color endColor,
            float duration,
            int sortingOrder)
        {
            GameObject go = new GameObject(name);
            go.transform.position = pos;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = sortingOrder;
            sr.color = startColor;

            ExplosionVfx vfx = go.AddComponent<ExplosionVfx>();
            vfx._sr = sr;
            vfx._startScale = startScale;
            vfx._endScale = endScale;
            vfx._startColor = startColor;
            vfx._endColor = endColor;
            vfx._duration = duration;
            go.transform.localScale = startScale;
            return go;
        }
    }
}
