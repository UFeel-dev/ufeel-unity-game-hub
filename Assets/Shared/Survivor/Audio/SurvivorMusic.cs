using System;

namespace GameHub.Survivor
{
    public sealed class SurvivorMusic
    {
        public static readonly (string Stem, float Volume)[] Layers =
        {
            ("Base", 0.45f),
            ("Pulse", 0.55f),
            ("Boss", 0.5f),
        };

        private const float FullIntensityEnemies = 120f;
        private const float FadePerSecond = 0.5f;
        private const float OpenCutoff = 20000f;
        private const float MuffledCutoff = 700f;
        private const float CutoffResponse = 6f;

        private readonly ISurvivorAudio output;
        private readonly float[] levels = new float[Layers.Length];
        private float cutoff = OpenCutoff;
        private bool layered;

        public SurvivorMusic(ISurvivorAudio output)
        {
            this.output = output;
        }

        public bool Layered
        {
            get
            {
                return layered;
            }

            set
            {
                if (value == layered)
                    return;

                layered = value;
                if (value)
                    output.PlayMusic(Song);
                else
                    output.StopMusic();
            }
        }

        public bool BossActive { get; set; }

        public string Song { get; private set; } = string.Empty;

        public static float Intensity(int enemies, bool lowHealth)
        {
            return lowHealth ? 1f : Math.Clamp(enemies / FullIntensityEnemies, 0f, 1f);
        }

        public void Play(string song)
        {
            if (song == Song && layered)
                return;

            for (int i = 0; i < Layers.Length; i++)
            {
                levels[i] = 0f;
                output.SetMusicLayer(i, SurvivorAudioLevels.SilentDecibels);
            }

            Song = song;
            layered = true;
            output.PlayMusic(song);
        }

        public void Tick(float unscaledDelta, float intensity, bool muffled)
        {
            float target = muffled ? MuffledCutoff : OpenCutoff;
            cutoff = SurvivorMath.Lerp(cutoff, target, 1f - MathF.Exp(-CutoffResponse * unscaledDelta));
            output.SetMusicCutoff(cutoff);
            if (!layered)
                return;

            for (int i = 0; i < Layers.Length; i++)
            {
                float level = i switch
                {
                    0 => 1f,
                    1 => intensity,
                    _ => BossActive ? 1f : 0f,
                };
                levels[i] = SurvivorMath.MoveToward(levels[i], level, FadePerSecond * unscaledDelta);
                output.SetMusicLayer(i, SurvivorAudioLevels.Decibels(levels[i] * Layers[i].Volume));
            }
        }
    }
}
