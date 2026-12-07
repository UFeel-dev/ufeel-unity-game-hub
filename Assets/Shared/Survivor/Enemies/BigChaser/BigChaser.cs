using System.Numerics;

namespace GameHub.Survivor
{
    public sealed class BigChaser : SurvivorEnemyBase
    {
        private const float MinionDistance = 50f;
        private const float MinionInterval = 10f;

        private float elapsedTime;

        public float Speed { get; set; } = 90f;

        public SurvivorEnemyDefinition? Enemy { get; set; }

        protected override bool ValidateArchetypeConfiguration()
        {
            return float.IsFinite(Speed) && Speed > 0f;
        }

        protected override Vector2 Steer(float deltaTime)
        {
            Vector2 direction = Target.Position - Position;

            elapsedTime += deltaTime;
            if (elapsedTime >= MinionInterval)
            {
                if (Enemy != null)
                    Manager?.SpawnDirector.TrySpawnMinion(Enemy, Position + (SurvivorMath.FromAngle(World.Random.Angle()) * MinionDistance));
                elapsedTime = 0f;
            }

            return direction.LengthSquared() < 1f ? Vector2.Zero : direction.Normalized() * Speed;
        }
    }
}
