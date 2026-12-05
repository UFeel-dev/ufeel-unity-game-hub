using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public abstract class SurvivorShape
    {
        public abstract SurvivorShape Clone();

        public abstract void Draw(ISurvivorCanvas canvas, SurvivorEntity owner);
    }

    public sealed class SurvivorPolygonShape : SurvivorShape
    {
        public SurvivorPolygonShape(Vector2[] points, Rgba color)
        {
            Points = points;
            Color = color;
        }

        public Vector2[] Points { get; }

        public Rgba Color { get; set; }

        public override SurvivorShape Clone() => new SurvivorPolygonShape(Points, Color);

        public override void Draw(ISurvivorCanvas canvas, SurvivorEntity owner) => canvas.Polygon(Points, Color);
    }

    public sealed class SurvivorLineShape : SurvivorShape
    {
        public SurvivorLineShape(Vector2[] points, Rgba color, float width, bool closed)
        {
            Points = points;
            Color = color;
            Width = width;
            Closed = closed;
        }

        public Vector2[] Points { get; }

        public Rgba Color { get; set; }

        public float Width { get; set; }

        public bool Closed { get; }

        public override SurvivorShape Clone() => new SurvivorLineShape(Points, Color, Width, Closed);

        public override void Draw(ISurvivorCanvas canvas, SurvivorEntity owner)
        {
            if (!Closed)
            {
                canvas.Polyline(Points, Color, Width);
                return;
            }

            Span<Vector2> closed = stackalloc Vector2[Points.Length + 1];
            Points.CopyTo(closed);
            closed[Points.Length] = Points[0];
            canvas.Polyline(closed, Color, Width);
        }
    }

    public sealed class SurvivorGlowShape : SurvivorShape
    {
        public const float TextureRadius = 64f;

        public SurvivorGlowShape(bool additive)
        {
            Additive = additive;
        }

        public bool Additive { get; }

        public override SurvivorShape Clone() => this;

        public override void Draw(ISurvivorCanvas canvas, SurvivorEntity owner) => canvas.Glow(Vector2.Zero, TextureRadius, Rgba.White, Additive);
    }

    public sealed class SurvivorRectShape : SurvivorShape
    {
        public SurvivorRectShape(Vector2 size, Rgba color)
        {
            Size = size;
            Color = color;
        }

        public Vector2 Size { get; }

        public Rgba Color { get; set; }

        public override SurvivorShape Clone() => new SurvivorRectShape(Size, Color);

        public override void Draw(ISurvivorCanvas canvas, SurvivorEntity owner) => canvas.Rect(new SurvivorRect(-Size / 2f, Size), Color);
    }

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

        public override void Draw(ISurvivorCanvas canvas, SurvivorEntity owner)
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
