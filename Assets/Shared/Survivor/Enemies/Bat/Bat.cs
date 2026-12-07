using System;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class Bat : SurvivorEnemyBase
    {
        private SurvivorPart? body;
        public float Speed { get; set; } = 165f;
        public float Weave { get; set; } = 0.6f;
        public float WeaveFrequency { get; set; } = 5f;

        private float phase;

        private SurvivorPart Body => body ??= Part("Body");

        protected override bool ValidateArchetypeConfiguration()
        {
            return Visual?.Find("Body") != null && Speed > 0f && Weave >= 0f && WeaveFrequency > 0f;
        }

        protected override void OnSpawned()
        {
            phase = World.Random.Angle();
        }

        protected override Vector2 Steer(float deltaTime)
        {
            phase += deltaTime * WeaveFrequency;
            Body.Scale = new Vector2(1f, 0.55f + (0.45f * Math.Abs(MathF.Sin(phase * 2.5f))));
            Vector2 toTarget = Target.Position - Position;
            if (toTarget.LengthSquared() < 1f)
                return Vector2.Zero;

            Vector2 direction = toTarget.Normalized();
            Body.Rotation = direction.Angle() + (SurvivorMath.Pi / 2f);
            return (direction + (direction.Orthogonal() * MathF.Sin(phase) * Weave)).Normalized() * Speed;
        }
    }
}
