using System;
using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class ShieldBearer : SurvivorEnemyBase
    {
        private SurvivorPart? body;
        public float Speed { get; set; } = 70f;
        public float TurnRate { get; set; } = 2.2f;
        public float ShieldArc { get; set; } = 2.1f;
        public float BlockedShare { get; set; } = 0.2f;

        private float facing;

        private SurvivorPart Body => body ??= Part("Body");

        protected override bool ValidateArchetypeConfiguration()
        {
            return Visual?.Find("Body") != null && Speed > 0f && TurnRate > 0f && ShieldArc > 0f && BlockedShare is >= 0f and <= 1f;
        }

        protected override void OnSpawned()
        {
            facing = (Target.Position - Position).Angle();
            Body.Rotation = facing;
        }

        protected override Vector2 Steer(float deltaTime)
        {
            Vector2 toTarget = Target.Position - Position;
            facing = SurvivorMath.RotateToward(facing, toTarget.Angle(), TurnRate * deltaTime);
            Body.Rotation = facing;
            return toTarget.LengthSquared() < 1f ? Vector2.Zero : SurvivorMath.FromAngle(facing) * Speed;
        }

        protected override int ModifyIncomingDamage(int damage, Vector2? origin)
        {
            if (origin is not Vector2 from || from.DistanceSquaredTo(Position) < 1f)
                return damage;

            float offset = Math.Abs(SurvivorMath.AngleDifference(facing, (from - Position).Angle()));
            if (offset > ShieldArc / 2f)
                return damage;

            World.Sounds.PlayAt(SurvivorSound.ShieldBlock, Position);
            return SurvivorMath.RoundToInt(damage * BlockedShare);
        }
    }
}
