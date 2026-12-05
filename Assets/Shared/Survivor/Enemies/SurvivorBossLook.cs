using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public abstract class SurvivorBossLook
    {
        private const float GazeSpeed = 6f;
        private const int GlowLayers = 18;
        private const float GlowLayerAlpha = 0.055f;

        private ISurvivorCanvas canvas = null!;

        public float Rotation { get; set; }

        protected SurvivorEnemyBase Owner { get; private set; } = null!;

        protected ISurvivorCanvas Canvas => canvas;

        protected float Time { get; private set; }

        protected int Phase => (Owner as SurvivorBossBase)?.Phase ?? 0;

        protected float Fury => Math.Clamp(Phase / 2f, 0f, 1f);

        protected Vector2 Gaze { get; private set; } = SurvivorMath.Down;

        internal void Attach(SurvivorEnemyBase owner)
        {
            Owner = owner;
            Time = owner.World.Random.Value() * 10f;
        }

        internal void Pose(SurvivorEnemyBase owner)
        {
            Owner = owner;
        }

        internal void Tick(float deltaTime)
        {
            Time += deltaTime;
            SurvivorPlayerController? player = Owner.World.Player;
            if (player != null && player.IsActive)
            {
                Vector2 local = ToLocal(player.Position);
                if (local.LengthSquared() > 1f)
                    Gaze = Gaze.Lerp(local.Normalized(), Math.Min(1f, GazeSpeed * deltaTime));
            }

            Animate(deltaTime);
        }

        internal void Draw(ISurvivorCanvas target)
        {
            canvas = target;
            canvas.PushTransform(Vector2.Zero, Rotation, Vector2.One);
            Paint();
            canvas.PopTransform();
        }

        protected Vector2 ToLocal(Vector2 point) => (point - Owner.Position).Rotated(-Owner.Rotation - Rotation);

        protected abstract void Paint();

        protected virtual void Animate(float deltaTime)
        {
        }

        protected void Glow(Vector2 center, float radius, Rgba color)
        {
            Rgba layer = color.WithAlpha(color.A * GlowLayerAlpha);
            for (int i = GlowLayers; i >= 1; i--)
                canvas.Circle(center, radius * i / GlowLayers, layer);
        }

        protected void Ellipse(Vector2 center, Vector2 radii, Rgba color)
        {
            canvas.PushTransform(center, 0f, radii);
            canvas.Circle(Vector2.Zero, 1f, color);
            canvas.PopTransform();
        }

        protected void Eye(Vector2 center, float width, float slant, Rgba color)
        {
            Glow(center, width * 2.6f, color.WithAlpha(0.9f));
            Vector2[] almond =
            {
                center + new Vector2(-width, -slant),
                center + new Vector2(0f, -width * 0.5f),
                center + new Vector2(width, slant),
                center + new Vector2(0f, width * 0.35f),
            };
            canvas.Polygon(almond, color);
            canvas.Circle(center, width * 0.28f, new Rgba(1f, 1f, 1f, color.A * 0.9f));
        }

        protected static Vector2[] Blob(Vector2 center, float radius, int points, float roughness, float seed)
        {
            Vector2[] result = new Vector2[points];
            for (int i = 0; i < points; i++)
            {
                float angle = SurvivorMath.Tau * i / points;
                float wobble = 1f + (roughness * MathF.Sin((i * 2.7f) + seed) * MathF.Cos((i * 1.3f) + (seed * 0.5f)));
                result[i] = center + (SurvivorMath.FromAngle(angle) * radius * wobble);
            }

            return result;
        }
    }
}
