using UnityEngine;

namespace RamboGame.Level
{
    /// <summary>
    /// Seamless multi-layer horizontal parallax background for Angkor Wat skyline and Cambodian jungle.
    /// </summary>
    public class ParallaxBackground : MonoBehaviour
    {
        [Range(0f, 1f)]
        public float ParallaxFactorX = 0.25f;
        [Range(0f, 1f)]
        public float ParallaxFactorY = 0.08f;
        public bool InfiniteTileX = true;

        private Transform _camTransform;
        private Vector3 _lastCamPos;
        private float _tileWidth;

        private void Start()
        {
            UnityEngine.Camera cam = UnityEngine.Camera.main;
            if (cam != null)
            {
                _camTransform = cam.transform;
                _lastCamPos = _camTransform.position;
            }

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                _tileWidth = sr.bounds.size.x;
            }
        }

        private void LateUpdate()
        {
            if (_camTransform == null)
            {
                UnityEngine.Camera cam = UnityEngine.Camera.main;
                if (cam == null) return;
                _camTransform = cam.transform;
                _lastCamPos = _camTransform.position;
            }

            Vector3 delta = _camTransform.position - _lastCamPos;
            transform.position += new Vector3(delta.x * ParallaxFactorX, delta.y * ParallaxFactorY, 0f);
            _lastCamPos = _camTransform.position;

            if (InfiniteTileX && _tileWidth > 0.1f)
            {
                float diffX = _camTransform.position.x - transform.position.x;
                if (Mathf.Abs(diffX) >= _tileWidth)
                {
                    float offset = diffX > 0f ? _tileWidth : -_tileWidth;
                    transform.position = new Vector3(transform.position.x + offset, transform.position.y, transform.position.z);
                }
            }
        }
    }
}
