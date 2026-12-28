using System;
using GameHub.Common;

namespace GameHub.RhythmGame
{
    public sealed class FlatlineSequence
    {
        private const float Duration = 2.8f;
        private const float WindDown = 1.2f;
        private const float MinPitch = 0.35f;
        private const float FlashAlpha = 0.45f;
        private const float FlashSeconds = 0.9f;

        private readonly SessionContext context;
        private float elapsed;
        private float startVolume;
        private float startPitch;
        private float level;

        public FlatlineSequence(SessionContext context)
        {
            this.context = context;
        }

        public RhythmFail? Screen { get; private set; }

        public void Begin(float currentLevel)
        {
            elapsed = 0f;
            level = currentLevel;
            startVolume = context.Conductor.Volume;
            startPitch = context.Conductor.Rate;
            context.Sounds.Flatline();
            context.Stage.Overlay.Flash(new Rgba(UiPalette.Danger, FlashAlpha), FlashSeconds);
            Screen = new RhythmFail(context.Stage.Layers, context.Stage.Skin);
        }

        public bool Tick(float deltaTime)
        {
            elapsed += deltaTime;
            float windDown = MathF.Min(1f, elapsed / WindDown);
            context.Host.Music.SetPitch(startPitch + ((MinPitch - startPitch) * windDown));
            context.Host.Music.SetVolume(startVolume * (1f - windDown));
            HeartRateMonitor monitor = context.Monitor;
            context.Stage.Hud.TickHeart(deltaTime, monitor.SmoothedBpm, monitor.HasReading, 0f, level, 0f, true);
            Screen?.Tick(deltaTime);
            return elapsed >= Duration;
        }

        public void Close()
        {
            Screen?.Close();
            Screen = null;
        }
    }
}
