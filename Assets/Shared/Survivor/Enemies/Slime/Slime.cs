using System;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class Slime : SurvivorEnemyBase
    {
        private SurvivorPart? body;
        public SurvivorEnemyDefinition? SplitInto { get; set; }
        public int SplitCount { get; set; } = 2;
        public float Speed { get; set; } = 60f;
        public float SplitDistance { get; set; } = 30f;

        private float wobble;

        private SurvivorPart Body => body ??= Part("Body");

        protected override bool ValidateArchetypeConfiguration()
        {
            return Visual?.Find("Body") != null && Speed > 0f && SplitCount >= 0 && SplitDistance >= 0f;
        }

        protected override void OnSpawned()
        {
            wobble = World.Random.Angle();
        }

        protected override Vector2 Steer(float deltaTime)
        {
            wobble += deltaTime * 6f;
            float squash = MathF.Sin(wobble) * 0.1f;
            Body.Scale = new Vector2(1f + squash, 1f - squash);
            Vector2 toTarget = Target.Position - Position;
            return toTarget.LengthSquared() < 1f ? Vector2.Zero : toTarget.Normalized() * Speed * (0.7f + (0.3f * Math.Abs(MathF.Sin(wobble * 0.5f))));
        }

        protected override void OnDeath()
        {
            if (SplitInto == null || Manager == null)
                return;

            float start = World.Random.Angle();
            for (int i = 0; i < SplitCount; i++)
            {
                Vector2 direction = SurvivorMath.FromAngle(start + (SurvivorMath.Tau * i / SplitCount));
                Manager.SpawnDirector.SpawnAtDeferred(SplitInto, Position + (direction * 4f), Position + (direction * SplitDistance * 3f));
            }
        }
    }
}
