using UnityEngine;

namespace RamboGame.Camera
{
    /// <summary>
    /// Enforces crisp 16-bit childhood retro pixel view (320x180 virtual pixel density at 16 PPU)
    /// with integer pixel camera snapping so pixel art never shimmers or blurs during scrolling.
    /// </summary>
    [RequireComponent(typeof(UnityEngine.Camera))]
    public class PixelPerfectViewport : MonoBehaviour
    {
        public int PixelsPerUnit = 16;
        public int ReferenceVerticalPixels = 180;
        public bool SnapCameraToPixelGrid = true;

        private UnityEngine.Camera _cam;

        private void Awake()
        {
            _cam = GetComponent<UnityEngine.Camera>();
            ApplyPixelSettings();
        }

        public void ApplyPixelSettings()
        {
            if (_cam == null) _cam = GetComponent<UnityEngine.Camera>();
            _cam.orthographic = true;
            _cam.allowMSAA = false;
            _cam.allowHDR = false;

            // Exact orthographic half-height for classic 16-bit pixel density (180 / (2 * 16) = 5.625)
            float ppu = Mathf.Max(1, PixelsPerUnit);
            _cam.orthographicSize = ReferenceVerticalPixels / (2f * ppu);
        }

        private void LateUpdate()
        {
            if (!SnapCameraToPixelGrid) return;

            float unitsPerPixel = 1f / Mathf.Max(1, PixelsPerUnit);
            Vector3 p = transform.position;
            p.x = Mathf.Round(p.x / unitsPerPixel) * unitsPerPixel;
            p.y = Mathf.Round(p.y / unitsPerPixel) * unitsPerPixel;
            transform.position = p;
        }
    }
}
