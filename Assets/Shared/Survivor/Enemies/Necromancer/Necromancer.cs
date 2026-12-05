using System.Linq;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class Necromancer : SurvivorEnemyBase
    {
        private const float DeathMemorySeconds = 20f;
        private const float SummonRadius = 28f;
        private const float FallbackSpread = 70f;

        private static readonly Rgba SummonColor = new(0.45f, 1f, 0.5f);

        public SurvivorEnemyDefinition? Skeleton { get; set; }
        public float Speed { get; set; } = 50f;
        public float PreferredMinimum { get; set; } = 280f;
        public float PreferredMaximum { get; set; } = 380f;
        public float RaiseInterval { get; set; } = 5f;
        public float RaiseRadius { get; set; } = 420f;
        public int RaiseCount { get; set; } = 3;
        public float Warning { get; set; } = 0.8f;

        private float cooldown;

        protected override bool ValidateArchetypeConfiguration()
        {
            return Skeleton != null && Speed > 0f && PreferredMaximum > PreferredMinimum && RaiseInterval > Warning &&
                   RaiseRadius > 0f && RaiseCount > 0 && Warning >= SurvivorTelegraphField.MinimumWarning;
        }

        protected override void OnSpawned()
        {
            cooldown = RaiseInterval * 0.5f;
        }

        protected override Vector2 Steer(float deltaTime)
        {
            cooldown -= deltaTime;
            if (cooldown <= 0f && !Statuses.BlocksAttacks && Manager != null)
            {
                cooldown = RaiseInterval;
                Raise(Manager);
            }

            return KeepRange(PreferredMinimum, PreferredMaximum, Speed);
        }

        private void Raise(SurvivorGameManager manager)
        {
            Vector2[] spots = manager.RecentDeathsNear(Position, RaiseRadius, DeathMemorySeconds).Take(RaiseCount).ToArray();
            if (spots.Length == 0)
            {
                spots = new Vector2[RaiseCount];
                for (int i = 0; i < RaiseCount; i++)
                    spots[i] = Position + (SurvivorMath.FromAngle(SurvivorMath.Tau * i / RaiseCount) * FallbackSpread);
            }

            World.Sounds.PlayAt(SurvivorSound.Summon, Position);
            foreach (Vector2 spot in spots)
            {
                Vector2 point = SurvivorArena.ClampInside(spot, SummonRadius);
                World.Telegraphs.Circle(point, SummonRadius, Warning, SummonColor, () =>
                {
                    if (IsActive && IsAlive)
                        manager.SpawnDirector.SpawnAtDeferred(Skeleton!, point, point);
                });
            }
        }
    }
}
