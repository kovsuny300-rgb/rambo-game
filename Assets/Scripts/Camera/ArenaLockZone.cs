using UnityEngine;
using RamboGame.Data;
using RamboGame.Enemies;
using RamboGame.Player;

namespace RamboGame.Camera
{
    /// <summary>
    /// Locks the side-scrolling camera into a combat/boss arena until all tracked enemies are defeated.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class ArenaLockZone : MonoBehaviour
    {
        public Vector2 ArenaCenterOffset = new Vector2(5f, 1.5f);
        public string ArenaBanner = "AMBUSH! CLEAR THE AREA";
        public EnemyBase[] RequiredEnemies;
        public BossController Boss;
        public bool SwitchToBossMusic = false;

        private bool _triggered;
        private bool _cleared;
        private CameraController2D _cam;

        private void Awake()
        {
            BoxCollider2D col = GetComponent<BoxCollider2D>();
            col.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_triggered) return;
            if (other.GetComponent<RamboController>() == null) return;

            _triggered = true;
            _cam = FindFirstObjectByType<CameraController2D>();
            if (_cam != null)
            {
                _cam.LockToArena((Vector2)transform.position + ArenaCenterOffset);
            }

            if (!string.IsNullOrEmpty(ArenaBanner))
            {
                GameEvents.RaiseStatusBanner(ArenaBanner);
            }

            if (SwitchToBossMusic)
            {
                GameEvents.RaisePlayMusic(MusicTrack.BossBattle);
            }

            if (Boss != null)
            {
                Boss.ActivateBoss();
            }
        }

        private void Update()
        {
            if (!_triggered || _cleared) return;

            bool anyAlive = false;
            if (RequiredEnemies != null)
            {
                for (int i = 0; i < RequiredEnemies.Length; i++)
                {
                    if (RequiredEnemies[i] != null && RequiredEnemies[i].IsAlive)
                    {
                        anyAlive = true;
                        break;
                    }
                }
            }

            if (Boss != null && Boss.IsAlive)
            {
                anyAlive = true;
            }

            if (!anyAlive)
            {
                _cleared = true;
                if (_cam != null)
                {
                    _cam.UnlockArena();
                }

                if (Boss == null)
                {
                    GameEvents.RaiseStatusBanner("AREA CLEAR — MOVE FORWARD!");
                }
            }
        }
    }
}
