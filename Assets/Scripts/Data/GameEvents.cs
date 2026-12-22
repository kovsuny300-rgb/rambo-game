using System;
using UnityEngine;

namespace RamboGame.Data
{
    public static class GameEvents
    {
        public static event Action<int, int> OnPlayerHealthChanged;
        public static event Action<int> OnPlayerLivesChanged;
        public static event Action<bool> OnPlayerShieldChanged;
        public static event Action<string, int, bool> OnWeaponChanged;
        public static event Action<int> OnGrenadesChanged;
        public static event Action<int, int> OnScoreChanged;
        public static event Action<int, int> OnPowsRescuedChanged;
        public static event Action<string, int, int> OnBossSpawned;
        public static event Action<int, int> OnBossHealthChanged;
        public static event Action OnBossDefeated;
        public static event Action<int, int, int, float> OnStageCleared;
        public static event Action<int, bool> OnGameOver;
        public static event Action<bool> OnPauseToggled;
        public static event Action<float, float> OnCameraShake;
        public static event Action<SfxType> OnPlaySfx;
        public static event Action<MusicTrack> OnPlayMusic;
        public static event Action<Vector2> OnCheckpointReached;
        public static event Action<Vector2, float> OnExplosion;
        public static event Action<string> OnStatusBanner;

        public static void RaisePlayerHealthChanged(int current, int max) => OnPlayerHealthChanged?.Invoke(current, max);
        public static void RaisePlayerLivesChanged(int lives) => OnPlayerLivesChanged?.Invoke(lives);
        public static void RaisePlayerShieldChanged(bool active) => OnPlayerShieldChanged?.Invoke(active);
        public static void RaiseWeaponChanged(string weaponName, int ammo, bool infinite) => OnWeaponChanged?.Invoke(weaponName, ammo, infinite);
        public static void RaiseGrenadesChanged(int count) => OnGrenadesChanged?.Invoke(count);
        public static void RaiseScoreChanged(int score, int highScore) => OnScoreChanged?.Invoke(score, highScore);
        public static void RaisePowsRescuedChanged(int rescued, int total) => OnPowsRescuedChanged?.Invoke(rescued, total);
        public static void RaiseBossSpawned(string bossName, int currentHp, int maxHp) => OnBossSpawned?.Invoke(bossName, currentHp, maxHp);
        public static void RaiseBossHealthChanged(int currentHp, int maxHp) => OnBossHealthChanged?.Invoke(currentHp, maxHp);
        public static void RaiseBossDefeated() => OnBossDefeated?.Invoke();
        public static void RaiseStageCleared(int score, int enemiesKilled, int powsRescued, float clearTime) => OnStageCleared?.Invoke(score, enemiesKilled, powsRescued, clearTime);
        public static void RaiseGameOver(int finalScore, bool isVictory) => OnGameOver?.Invoke(finalScore, isVictory);
        public static void RaisePauseToggled(bool isPaused) => OnPauseToggled?.Invoke(isPaused);
        public static void RaiseCameraShake(float intensity, float duration) => OnCameraShake?.Invoke(intensity, duration);
        public static void RaisePlaySfx(SfxType sfx) => OnPlaySfx?.Invoke(sfx);
        public static void RaisePlayMusic(MusicTrack track) => OnPlayMusic?.Invoke(track);
        public static void RaiseCheckpointReached(Vector2 pos) => OnCheckpointReached?.Invoke(pos);
        public static void RaiseExplosion(Vector2 pos, float radius) => OnExplosion?.Invoke(pos, radius);
        public static void RaiseStatusBanner(string message) => OnStatusBanner?.Invoke(message);
    }
}
