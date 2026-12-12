using GameHub.Common;
using System;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class SurvivorEmitterShape : SurvivorShape
    {
        private float emitTimer;
        private bool fired;

        public SurvivorEmitterShape(SurvivorEmitter settings)
        {
            Settings = settings;
        }

        public SurvivorEmitter Settings { get; }

        public bool Emitting { get; set; } = true;

        public override SurvivorShape Clone() => new SurvivorEmitterShape(Settings) { Emitting = Emitting };

        public override void Draw(IUiCanvas canvas, SurvivorEntity owner)
        {
        }

        public void Restart()
        {
            fired = false;
            emitTimer = 0f;
            Emitting = true;
        }

        public void Tick(float deltaTime, SurvivorWorld world, Matrix3x2 transform, bool emit)
        {
            if (!Emitting || !emit)
                return;

            SurvivorEmitter settings = Settings;
            if (settings.OneShot)
            {
                if (fired)
                    return;

                fired = true;
                for (int i = 0; i < settings.Amount; i++)
                    world.Particles.Emit(settings, transform, world.EffectsRandom);

                return;
            }

            float interval = settings.Lifetime / settings.Amount;
            emitTimer += deltaTime;
            int count = Math.Min(settings.Amount, (int)(emitTimer / interval));
            emitTimer -= count * interval;
            for (int i = 0; i < count; i++)
                world.Particles.Emit(settings, transform, world.EffectsRandom);
        }
    }
}
