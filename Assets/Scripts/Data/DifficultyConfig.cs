using UnityEngine;

namespace RamboGame.Data
{
    [CreateAssetMenu(fileName = "DifficultyConfig", menuName = "Rambo Angkor/Difficulty Config")]
    public class DifficultyConfig : ScriptableObject
    {
        public DifficultyLevel Level = DifficultyLevel.Commando;
        public string DisplayName = "Commando";
        public int PlayerMaxHp = 100;
        public int StartingLives = 3;
        public int StartingGrenades = 5;
        public float EnemyHpMultiplier = 1.0f;
        public float EnemyFireRateMultiplier = 1.0f;
        public float EnemyBulletSpeedMultiplier = 1.0f;
        public float ScoreMultiplier = 1.0f;

        public static DifficultyConfig CreateRuntimeDefault(DifficultyLevel level)
        {
            DifficultyConfig cfg = CreateInstance<DifficultyConfig>();
            cfg.Level = level;

            switch (level)
            {
                case DifficultyLevel.Recruit:
                    cfg.DisplayName = "RECRUIT";
                    cfg.PlayerMaxHp = 140;
                    cfg.StartingLives = 5;
                    cfg.StartingGrenades = 8;
                    cfg.EnemyHpMultiplier = 0.75f;
                    cfg.EnemyFireRateMultiplier = 0.75f;
                    cfg.EnemyBulletSpeedMultiplier = 0.8f;
                    cfg.ScoreMultiplier = 0.8f;
                    break;

                case DifficultyLevel.Commando:
                    cfg.DisplayName = "COMMANDO";
                    cfg.PlayerMaxHp = 100;
                    cfg.StartingLives = 3;
                    cfg.StartingGrenades = 5;
                    cfg.EnemyHpMultiplier = 1.0f;
                    cfg.EnemyFireRateMultiplier = 1.0f;
                    cfg.EnemyBulletSpeedMultiplier = 1.0f;
                    cfg.ScoreMultiplier = 1.0f;
                    break;

                case DifficultyLevel.RamboHardcore:
                    cfg.DisplayName = "RAMBO (HARDCORE)";
                    cfg.PlayerMaxHp = 50;
                    cfg.StartingLives = 2;
                    cfg.StartingGrenades = 3;
                    cfg.EnemyHpMultiplier = 1.35f;
                    cfg.EnemyFireRateMultiplier = 1.35f;
                    cfg.EnemyBulletSpeedMultiplier = 1.25f;
                    cfg.ScoreMultiplier = 1.5f;
                    break;
            }

            return cfg;
        }
    }
}
