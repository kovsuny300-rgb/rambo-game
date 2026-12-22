using UnityEngine;
using RamboGame.Systems;

namespace RamboGame.VFX
{
    /// <summary>
    /// Ejected brass pixel shell casing spinning out of Rambo's rifle.
    /// </summary>
    public class ShellCasing : MonoBehaviour
    {
        private Vector2 _vel;
        private float _rotSpeed;
        private float _life = 0.55f;

        private void Update()
        {
            float dt = Time.deltaTime;
            _vel.y -= 18f * dt;
            transform.position += (Vector3)(_vel * dt);
            transform.Rotate(0f, 0f, _rotSpeed * dt);
            _life -= dt;
            if (_life <= 0f) Destroy(gameObject);
        }

        public static void Spawn(Vector3 position, int ejectDir)
        {
            GameObject go = new GameObject("ShellCasing");
            go.transform.position = position;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = KhmerArtGenerator.GetShellSprite();
            sr.sortingOrder = 14;

            ShellCasing sc = go.AddComponent<ShellCasing>();
            sc._vel = new Vector2(ejectDir * Random.Range(1.8f, 3.6f), Random.Range(2.8f, 4.8f));
            sc._rotSpeed = Random.Range(-540f, 540f);
        }
    }
}
