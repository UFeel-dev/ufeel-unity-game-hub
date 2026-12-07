using System;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class OrbThief : SurvivorEnemyBase
    {
        private SurvivorPart? sack;
        public float Speed { get; set; } = 140f;
        public float FleeSpeed { get; set; } = 115f;
        public float SearchRadius { get; set; } = 600f;
        public float GrabRadius { get; set; } = 26f;
        public int CarryLimit { get; set; } = 30;

        private SurvivorPart Sack => sack ??= Part("Sack");

        protected override bool ValidateArchetypeConfiguration()
        {
            return Visual?.Find("Sack") != null && Speed > 0f && FleeSpeed > 0f && SearchRadius > 0f && GrabRadius > 0f && CarryLimit > 0;
        }

        protected override Vector2 Steer(float deltaTime)
        {
            Sack.Scale = Vector2.One * Math.Min(2f, 0.6f + (BonusExperience * 0.05f));
            Vector2 awayFromPlayer = Position - Target.Position;
            if (BonusExperience < CarryLimit && World.Orbs.TryFindNearest(Position, SearchRadius, out Vector2 orb))
            {
                Vector2 toOrb = orb - Position;
                if (toOrb.LengthSquared() <= GrabRadius * GrabRadius)
                {
                    BonusExperience += World.Orbs.TakeNear(Position, GrabRadius);
                    return Vector2.Zero;
                }

                return toOrb.Normalized() * Speed;
            }

            if (BonusExperience > 0)
                return awayFromPlayer.LengthSquared() < 1f ? SurvivorMath.Right * FleeSpeed : awayFromPlayer.Normalized() * FleeSpeed;

            return awayFromPlayer.LengthSquared() < 1f ? Vector2.Zero : -awayFromPlayer.Normalized() * Speed * 0.6f;
        }
    }
}
