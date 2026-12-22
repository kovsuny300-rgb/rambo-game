using UnityEngine;
using RamboGame.Data;
using RamboGame.Player;

namespace RamboGame.Camera
{
    /// <summary>
    /// 2D side-scrolling camera controller with forward look-ahead, vertical deadzone,
    /// stage bounds clamping, arena/boss lock transitions, and explosion screen shake.
    /// </summary>
    public class CameraController2D : MonoBehaviour
    {
        public Transform Target;
        public float LookAheadDistance = 2.6f;
        public float LookAheadSpeed = 4.5f;
        public float FollowSmoothX = 7.5f;
        public float FollowSmoothY = 4.5f;
        public float VerticalDeadzone = 1.4f;
        public float VerticalOffset = 1.2f;

        [Header("Stage Bounds")]
        public Vector2 MinBounds = new Vector2(-2f, -1f);
        public Vector2 MaxBounds = new Vector2(128f, 10f);
        public bool PreventBacktracking = false;

        private RamboController _player;
        private float _currentLookAhead;
        private float _currentMinX;
        private bool _arenaLocked;
        private Vector2 _arenaLockCenter;
        private float _shakeTimer;
        private float _shakeDuration;
        private float _shakeIntensity;
        private Vector3 _basePosition;

        private void Awake()
        {
            _currentMinX = MinBounds.x;
            _basePosition = transform.position;
        }

        private void OnEnable()
        {
            GameEvents.OnCameraShake += TriggerShake;
        }

        private void OnDisable()
        {
            GameEvents.OnCameraShake -= TriggerShake;
        }

        private void Start()
        {
            if (Target == null)
            {
                _player = FindFirstObjectByType<RamboController>();
                if (_player != null) Target = _player.transform;
            }
            else
            {
                _player = Target.GetComponent<RamboController>();
            }

            if (Target != null)
            {
                _basePosition = new Vector3(
                    Mathf.Clamp(Target.position.x + LookAheadDistance, MinBounds.x, MaxBounds.x),
                    Mathf.Clamp(Target.position.y + VerticalOffset, MinBounds.y, MaxBounds.y),
                    transform.position.z);
                transform.position = _basePosition;
            }
        }

        private void LateUpdate()
        {
            if (Target == null)
            {
                _player = FindFirstObjectByType<RamboController>();
                if (_player != null) Target = _player.transform;
                else return;
            }

            float dt = Time.deltaTime;
            if (_arenaLocked)
            {
                _basePosition.x = Mathf.Lerp(_basePosition.x, _arenaLockCenter.x, dt * 5f);
                _basePosition.y = Mathf.Lerp(_basePosition.y, _arenaLockCenter.y, dt * 5f);
            }
            else
            {
                int facing = _player != null ? _player.FacingDirection : 1;
                float desiredLookAhead = facing * LookAheadDistance;
                _currentLookAhead = Mathf.Lerp(_currentLookAhead, desiredLookAhead, dt * LookAheadSpeed);

                float targetX = Target.position.x + _currentLookAhead;
                float clampedMinX = PreventBacktracking ? Mathf.Max(MinBounds.x, _currentMinX) : MinBounds.x;
                targetX = Mathf.Clamp(targetX, clampedMinX, MaxBounds.x);
                _basePosition.x = Mathf.Lerp(_basePosition.x, targetX, dt * FollowSmoothX);

                if (PreventBacktracking && _basePosition.x > _currentMinX)
                {
                    _currentMinX = _basePosition.x;
                }

                float desiredY = Target.position.y + VerticalOffset;
                if (Mathf.Abs(desiredY - _basePosition.y) > VerticalDeadzone)
                {
                    float targetY = Mathf.Clamp(desiredY, MinBounds.y, MaxBounds.y);
                    _basePosition.y = Mathf.Lerp(_basePosition.y, targetY, dt * FollowSmoothY);
                }
            }

            Vector3 finalPos = _basePosition;
            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.unscaledDeltaTime;
                float t = _shakeDuration > 0f ? Mathf.Clamp01(_shakeTimer / _shakeDuration) : 0f;
                float mag = _shakeIntensity * t;
                finalPos.x += Random.Range(-mag, mag);
                finalPos.y += Random.Range(-mag, mag);
            }

            transform.position = finalPos;
        }

        public void LockToArena(Vector2 center)
        {
            _arenaLocked = true;
            _arenaLockCenter = new Vector2(
                Mathf.Clamp(center.x, MinBounds.x, MaxBounds.x),
                Mathf.Clamp(center.y, MinBounds.y, MaxBounds.y));
        }

        public void UnlockArena()
        {
            _arenaLocked = false;
        }

        public void TriggerShake(float intensity, float duration)
        {
            if (intensity >= _shakeIntensity || _shakeTimer <= 0f)
            {
                _shakeIntensity = intensity;
                _shakeDuration = Mathf.Max(0.05f, duration);
                _shakeTimer = _shakeDuration;
            }
        }
    }
}
