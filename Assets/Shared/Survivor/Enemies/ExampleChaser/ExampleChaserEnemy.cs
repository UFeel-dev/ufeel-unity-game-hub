using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class ExampleChaserEnemy : SurvivorEnemyBase
    {
        public float Speed { get; set; } = 90f;

        protected override bool ValidateArchetypeConfiguration()
        {
            return float.IsFinite(Speed) && Speed > 0f;
        }

        protected override Vector2 Steer(float deltaTime)
        {
            Vector2 direction = Target.Position - Position;
            return direction.LengthSquared() < 1f ? Vector2.Zero : direction.Normalized() * Speed;
        }
    }
}
