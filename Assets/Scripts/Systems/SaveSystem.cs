using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using RamboGame.Data;

namespace RamboGame.Systems
{
    [Serializable]
    public class HighScoreEntry
    {
        public string PlayerName;
        public int Score;
        public string Difficulty;
        public string Date;
    }

    [Serializable]
    public class SaveData
    {
        public List<HighScoreEntry> HighScores = new List<HighScoreEntry>();
        public int HighestUnlockedStage = 1;
        public int SelectedDifficulty = (int)DifficultyLevel.Commando;
        public float MasterVolume = 0.85f;
        public float MusicVolume = 0.55f;
        public float SfxVolume = 0.85f;
    }

    public static class SaveSystem
    {
        private const string SaveFileName = "rambo_angkor_save.json";
        private static SaveData _cached;

        private static string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

        public static SaveData Load()
        {
            if (_cached != null) return _cached;

            try
            {
                if (File.Exists(SavePath))
                {
                    string json = File.ReadAllText(SavePath);
                    _cached = JsonUtility.FromJson<SaveData>(json);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Failed to load save data: {ex.Message}");
            }

            if (_cached == null)
            {
                _cached = new SaveData();
            }

            if (_cached.HighScores == null)
            {
                _cached.HighScores = new List<HighScoreEntry>();
            }

            return _cached;
        }

        public static void Save(SaveData data)
        {
            _cached = data;
            try
            {
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(SavePath, json);
                PlayerPrefs.SetFloat("Rambo_MasterVol", data.MasterVolume);
                PlayerPrefs.SetFloat("Rambo_MusicVol", data.MusicVolume);
                PlayerPrefs.SetFloat("Rambo_SfxVol", data.SfxVolume);
                PlayerPrefs.Save();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[SaveSystem] Failed to save data: {ex.Message}");
            }
        }

        public static int GetTopScore()
        {
            SaveData data = Load();
            return data.HighScores.Count > 0 ? data.HighScores[0].Score : 0;
        }

        public static void RecordScore(int score, DifficultyLevel difficulty, string playerName = "KHMER COMMANDO")
        {
            if (score <= 0) return;

            SaveData data = Load();
            data.HighScores.Add(new HighScoreEntry
            {
                PlayerName = playerName,
                Score = score,
                Difficulty = difficulty.ToString(),
                Date = DateTime.Now.ToString("yyyy-MM-dd")
            });

            data.HighScores.Sort((a, b) => b.Score.CompareTo(a.Score));
            if (data.HighScores.Count > 10)
            {
                data.HighScores.RemoveRange(10, data.HighScores.Count - 10);
            }

            Save(data);
        }

        public static void UnlockStage(int stageIndex)
        {
            SaveData data = Load();
            if (stageIndex > data.HighestUnlockedStage)
            {
                data.HighestUnlockedStage = stageIndex;
                Save(data);
            }
        }
    }
}
