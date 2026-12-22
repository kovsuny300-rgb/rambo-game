using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using RamboGame.Data;
using RamboGame.Audio;

namespace RamboGame.Systems
{
    /// <summary>
    /// Central persistent manager controlling game state, difficulty, score, POW counts,
    /// checkpoints, hit-stop, and stage transitions for Rambo: Angkor Forest.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public const string MainMenuScene = "MainMenu";
        public const string Stage1Scene = "Stage01_AngkorForest";
        public const string Stage2Scene = "Stage02_TempleOutpost";

        [Header("Configuration")]
        public DifficultyConfig ActiveDifficulty;
        public int CurrentStageNumber = 1;

        public GamePlayState State { get; private set; } = GamePlayState.Playing;
        public int Score { get; private set; }
        public int HighScore { get; private set; }
        public int EnemiesDefeated { get; private set; }
        public int PowsRescued { get; private set; }
        public int TotalPowsInStage { get; private set; }
        public float StageElapsedTime { get; private set; }
        public Vector2 ActiveCheckpoint { get; private set; }
        public bool HasCheckpoint { get; private set; }

        private Coroutine _hitStopRoutine;

        public static GameManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            GameManager existing = FindFirstObjectByType<GameManager>();
            if (existing != null)
            {
                Instance = existing;
                return Instance;
            }

            GameObject go = new GameObject("GameManager");
            Instance = go.AddComponent<GameManager>();
            return Instance;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            SaveData save = SaveSystem.Load();
            HighScore = SaveSystem.GetTopScore();
            SetDifficulty((DifficultyLevel)save.SelectedDifficulty);
            AudioManager.EnsureInstance();
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += HandleSceneLoaded;
            GameEvents.OnCheckpointReached += HandleCheckpointReached;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            GameEvents.OnCheckpointReached -= HandleCheckpointReached;
        }

        private void Update()
        {
            if (State == GamePlayState.Playing)
            {
                StageElapsedTime += Time.deltaTime;
            }
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Time.timeScale = 1f;
            HasCheckpoint = false;
            EnemiesDefeated = 0;
            PowsRescued = 0;
            StageElapsedTime = 0f;

            if (scene.name == MainMenuScene)
            {
                State = GamePlayState.MainMenu;
                GameEvents.RaisePlayMusic(MusicTrack.Title);
                return;
            }

            State = GamePlayState.Playing;
            CurrentStageNumber = scene.name == Stage2Scene ? 2 : 1;
            GameEvents.RaisePlayMusic(CurrentStageNumber == 2 ? MusicTrack.TempleOutpost : MusicTrack.AngkorJungle);
            GameEvents.RaiseScoreChanged(Score, HighScore);
            GameEvents.RaisePowsRescuedChanged(PowsRescued, TotalPowsInStage);
        }

        public void SetDifficulty(DifficultyLevel level)
        {
            ActiveDifficulty = DifficultyConfig.CreateRuntimeDefault(level);
            SaveData save = SaveSystem.Load();
            save.SelectedDifficulty = (int)level;
            SaveSystem.Save(save);
        }

        public void RegisterStagePowCount(int totalPows)
        {
            TotalPowsInStage = Mathf.Max(0, totalPows);
            GameEvents.RaisePowsRescuedChanged(PowsRescued, TotalPowsInStage);
        }

        public void RegisterInitialSpawn(Vector2 spawnPos)
        {
            if (!HasCheckpoint)
            {
                ActiveCheckpoint = spawnPos;
            }
        }

        private void HandleCheckpointReached(Vector2 pos)
        {
            ActiveCheckpoint = pos;
            HasCheckpoint = true;
            GameEvents.RaisePlaySfx(SfxType.Checkpoint);
            GameEvents.RaiseStatusBanner("CHECKPOINT REACHED — ANGKOR LANTERN LIT");
        }

        public void AddScore(int basePoints)
        {
            float mult = ActiveDifficulty != null ? ActiveDifficulty.ScoreMultiplier : 1f;
            Score += Mathf.RoundToInt(basePoints * mult);
            if (Score > HighScore)
            {
                HighScore = Score;
            }
            GameEvents.RaiseScoreChanged(Score, HighScore);
        }

        public void RegisterEnemyDefeated(int scorePoints)
        {
            EnemiesDefeated++;
            AddScore(scorePoints);
        }

        public void RegisterPowRescued(int bonusPoints = 500)
        {
            PowsRescued++;
            AddScore(bonusPoints);
            GameEvents.RaisePowsRescuedChanged(PowsRescued, TotalPowsInStage);
            GameEvents.RaisePlaySfx(SfxType.PowRescued);
            GameEvents.RaiseStatusBanner($"POW RESCUED! +{bonusPoints}");
        }

        public void TogglePause()
        {
            if (State != GamePlayState.Playing && State != GamePlayState.Paused) return;

            bool pause = State == GamePlayState.Playing;
            State = pause ? GamePlayState.Paused : GamePlayState.Playing;
            Time.timeScale = pause ? 0f : 1f;
            GameEvents.RaisePauseToggled(pause);
        }

        public void TriggerStageClear()
        {
            if (State == GamePlayState.StageClear || State == GamePlayState.Victory) return;

            int timeBonus = Mathf.Max(0, Mathf.RoundToInt((240f - StageElapsedTime) * 10f));
            int powBonus = PowsRescued * 300;
            AddScore(timeBonus + powBonus);
            SaveSystem.RecordScore(Score, ActiveDifficulty.Level);

            if (CurrentStageNumber < 2)
            {
                SaveSystem.UnlockStage(CurrentStageNumber + 1);
                State = GamePlayState.StageClear;
                GameEvents.RaisePlayMusic(MusicTrack.StageClear);
                GameEvents.RaiseStageCleared(Score, EnemiesDefeated, PowsRescued, StageElapsedTime);
            }
            else
            {
                State = GamePlayState.Victory;
                GameEvents.RaisePlayMusic(MusicTrack.StageClear);
                GameEvents.RaiseGameOver(Score, true);
            }
        }

        public void TriggerGameOver()
        {
            if (State == GamePlayState.GameOver) return;

            State = GamePlayState.GameOver;
            SaveSystem.RecordScore(Score, ActiveDifficulty.Level);
            GameEvents.RaisePlayMusic(MusicTrack.GameOver);
            GameEvents.RaiseGameOver(Score, false);
        }

        public void StartNewGame(int stageNumber = 1)
        {
            Score = 0;
            CurrentStageNumber = stageNumber;
            Time.timeScale = 1f;
            LoadStage(stageNumber);
        }

        public void LoadStage(int stageNumber)
        {
            Time.timeScale = 1f;
            string sceneName = stageNumber == 2 ? Stage2Scene : Stage1Scene;
            SceneManager.LoadScene(sceneName);
        }

        public void LoadNextStage()
        {
            LoadStage(CurrentStageNumber + 1);
        }

        public void RestartCurrentStage()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(MainMenuScene);
        }

        public void TriggerHitStop(float duration = 0.04f)
        {
            if (State != GamePlayState.Playing) return;
            if (_hitStopRoutine != null) StopCoroutine(_hitStopRoutine);
            _hitStopRoutine = StartCoroutine(HitStopCoroutine(duration));
        }

        private IEnumerator HitStopCoroutine(float duration)
        {
            Time.timeScale = 0.05f;
            yield return new WaitForSecondsRealtime(duration);
            if (State == GamePlayState.Playing)
            {
                Time.timeScale = 1f;
            }
            _hitStopRoutine = null;
        }
    }
}
