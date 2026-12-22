using System.Collections.Generic;
using UnityEngine;
using RamboGame.Data;

namespace RamboGame.Audio
{
    /// <summary>
    /// Procedural 16-bit retro PCM sound & Cambodian-pentatonic-inspired arcade chiptune BGM generator.
    /// Zero external audio files required — works immediately on first Play!
    /// </summary>
    public static class KhmerAudioGenerator
    {
        private const int SampleRate = 22050;
        private static readonly Dictionary<SfxType, AudioClip> SfxCache = new Dictionary<SfxType, AudioClip>();
        private static readonly Dictionary<MusicTrack, AudioClip> MusicCache = new Dictionary<MusicTrack, AudioClip>();

        public static AudioClip GetSfx(SfxType type)
        {
            if (SfxCache.TryGetValue(type, out AudioClip clip) && clip != null) return clip;
            clip = BuildSfx(type);
            SfxCache[type] = clip;
            return clip;
        }

        public static AudioClip GetMusic(MusicTrack track)
        {
            if (track == MusicTrack.None) return null;
            if (MusicCache.TryGetValue(track, out AudioClip clip) && clip != null) return clip;
            clip = BuildMusic(track);
            MusicCache[track] = clip;
            return clip;
        }

        private static AudioClip BuildSfx(SfxType type)
        {
            switch (type)
            {
                case SfxType.RifleShot:
                    return CreateNoiseTone("sfx_rifle", 0.09f, 260f, 90f, 0.75f, 0.65f);
                case SfxType.HeavyMgShot:
                    return CreateNoiseTone("sfx_heavymg", 0.11f, 200f, 65f, 0.85f, 0.75f);
                case SfxType.ShotgunBlast:
                    return CreateNoiseTone("sfx_shotgun", 0.20f, 150f, 45f, 0.95f, 0.85f);
                case SfxType.RocketLaunch:
                    return CreateNoiseTone("sfx_rocket", 0.28f, 340f, 110f, 0.8f, 0.7f);
                case SfxType.FireBowShot:
                    return CreateNoiseTone("sfx_firebow", 0.16f, 680f, 220f, 0.35f, 0.55f);
                case SfxType.KnifeSlash:
                    return CreateNoiseTone("sfx_knife", 0.11f, 900f, 300f, 0.7f, 0.5f);
                case SfxType.GrenadeThrow:
                    return CreateNoiseTone("sfx_gthrow", 0.12f, 280f, 520f, 0.15f, 0.45f);
                case SfxType.GrenadeBounce:
                    return CreateNoiseTone("sfx_gbounce", 0.06f, 420f, 240f, 0.2f, 0.35f);
                case SfxType.Explosion:
                    return CreateNoiseTone("sfx_explosion", 0.42f, 110f, 28f, 0.95f, 0.95f);
                case SfxType.Jump:
                    return CreateNoiseTone("sfx_jump", 0.13f, 240f, 580f, 0.05f, 0.45f);
                case SfxType.Land:
                    return CreateNoiseTone("sfx_land", 0.06f, 120f, 60f, 0.45f, 0.3f);
                case SfxType.PlayerHurt:
                    return CreateNoiseTone("sfx_hurt", 0.20f, 340f, 110f, 0.35f, 0.65f);
                case SfxType.PlayerDeath:
                    return CreateNoiseTone("sfx_pdeath", 0.45f, 420f, 75f, 0.45f, 0.75f);
                case SfxType.EnemyHit:
                    return CreateNoiseTone("sfx_ehit", 0.07f, 460f, 190f, 0.35f, 0.45f);
                case SfxType.EnemyDeath:
                    return CreateNoiseTone("sfx_edeath", 0.22f, 220f, 65f, 0.65f, 0.65f);
                case SfxType.Pickup:
                    return CreateArpeggio("sfx_pickup", new[] { 523.25f, 659.25f, 783.99f }, 0.07f, 0.45f);
                case SfxType.PowRescued:
                    return CreateArpeggio("sfx_pow", new[] { 523.25f, 587.33f, 783.99f, 1046.5f }, 0.09f, 0.55f);
                case SfxType.Checkpoint:
                    return CreateArpeggio("sfx_checkpoint", new[] { 392f, 523.25f, 659.25f, 783.99f }, 0.11f, 0.5f);
                case SfxType.MineBeep:
                    return CreateArpeggio("sfx_mine", new[] { 980f, 1320f }, 0.08f, 0.45f);
                default:
                    return CreateNoiseTone("sfx_ui", 0.05f, 660f, 880f, 0.0f, 0.35f);
            }
        }

        private static AudioClip CreateNoiseTone(string name, float duration, float startFreq, float endFreq, float noiseMix, float gain)
        {
            int samples = Mathf.Max(1, Mathf.RoundToInt(SampleRate * duration));
            float[] data = new float[samples];
            float phase = 0f;
            System.Random rng = new System.Random(name.GetHashCode());

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float env = (1f - t) * (1f - t);
                float freq = Mathf.Lerp(startFreq, endFreq, t);
                phase += (2f * Mathf.PI * freq) / SampleRate;
                float sq = Mathf.Sin(phase) >= 0f ? 1f : -1f;
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                data[i] = Mathf.Clamp((sq * (1f - noiseMix) + noise * noiseMix) * env * gain, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateArpeggio(string name, float[] notes, float noteDur, float gain)
        {
            int perNote = Mathf.Max(1, Mathf.RoundToInt(SampleRate * noteDur));
            int total = perNote * notes.Length;
            float[] data = new float[total];

            for (int n = 0; n < notes.Length; n++)
            {
                float phase = 0f;
                for (int i = 0; i < perNote; i++)
                {
                    float t = (float)i / perNote;
                    float env = 1f - t * 0.7f;
                    phase += (2f * Mathf.PI * notes[n]) / SampleRate;
                    float sq = Mathf.Sin(phase) >= 0f ? 1f : -1f;
                    data[n * perNote + i] = sq * env * gain;
                }
            }

            AudioClip clip = AudioClip.Create(name, total, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip BuildMusic(MusicTrack track)
        {
            // Pentatonic Khmer-inspired heroic 16-bit action loops (D minor / pentatonic: D, F, G, A, C)
            float[] melody;
            float stepDur;

            switch (track)
            {
                case MusicTrack.BossBattle:
                    melody = new[] { 293.66f, 349.23f, 440f, 349.23f, 523.25f, 440f, 392f, 349.23f, 293.66f, 293.66f, 440f, 587.33f, 523.25f, 440f, 392f, 329.63f };
                    stepDur = 0.14f;
                    break;
                case MusicTrack.TempleOutpost:
                    melody = new[] { 293.66f, 392f, 440f, 523.25f, 440f, 392f, 349.23f, 293.66f, 349.23f, 440f, 587.33f, 523.25f, 440f, 392f, 349.23f, 329.63f };
                    stepDur = 0.17f;
                    break;
                case MusicTrack.StageClear:
                    melody = new[] { 392f, 440f, 523.25f, 587.33f, 659.25f, 783.99f, 587.33f, 783.99f };
                    stepDur = 0.20f;
                    break;
                case MusicTrack.GameOver:
                    melody = new[] { 392f, 349.23f, 329.63f, 293.66f, 261.63f, 220f };
                    stepDur = 0.26f;
                    break;
                default: // Title & AngkorJungle
                    melody = new[] { 293.66f, 349.23f, 392f, 440f, 587.33f, 440f, 392f, 349.23f, 293.66f, 440f, 523.25f, 440f, 392f, 349.23f, 329.63f, 293.66f };
                    stepDur = 0.18f;
                    break;
            }

            int stepSamples = Mathf.RoundToInt(SampleRate * stepDur);
            int total = stepSamples * melody.Length;
            float[] data = new float[total];
            float leadPhase = 0f;
            float bassPhase = 0f;

            for (int step = 0; step < melody.Length; step++)
            {
                float leadFreq = melody[step];
                float bassFreq = (step % 4 < 2) ? 146.83f : 110.00f;

                for (int i = 0; i < stepSamples; i++)
                {
                    float t = (float)i / stepSamples;
                    float env = Mathf.Min(1f, t * 14f) * (1f - t * 0.45f);
                    leadPhase += (2f * Mathf.PI * leadFreq) / SampleRate;
                    bassPhase += (2f * Mathf.PI * bassFreq) / SampleRate;

                    float lead = (Mathf.Sin(leadPhase) >= 0f ? 0.14f : -0.14f) * env;
                    float bass = Mathf.Sin(bassPhase) * 0.16f;
                    data[step * stepSamples + i] = Mathf.Clamp(lead + bass, -0.85f, 0.85f);
                }
            }

            AudioClip clip = AudioClip.Create($"bgm_{track}", total, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
