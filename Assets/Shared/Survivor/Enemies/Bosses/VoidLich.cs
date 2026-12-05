using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public class VoidLich : SurvivorBossBase
    {
        private static readonly Rgba VoidColor = new(0.7f, 0.4f, 1f);

        public SurvivorEnemyDefinition? Clone { get; set; }
        public float Speed { get; set; } = 60f;
        public float PreferredMinimum { get; set; } = 260f;
        public float PreferredMaximum { get; set; } = 380f;
        public float AttackRange { get; set; } = 750f;
        public int ShotDamage { get; set; } = 1;
        public float TeleportWarning { get; set; } = 0.7f;
        public float TeleportDistance { get; set; } = 300f;
        public int BurstShots { get; set; } = 10;
        public float BurstSpeed { get; set; } = 220f;
        public int HomingCount { get; set; } = 3;
        public float HomingSpeed { get; set; } = 150f;
        public float HomingTurn { get; set; } = 1.6f;
        public float HomingLifetime { get; set; } = 5f;
        public int CloneCount { get; set; } = 2;
        public float RingWarning { get; set; } = 1.5f;
        public float RingStart { get; set; } = 560f;
        public float RingEnd { get; set; } = 200f;
        public float RingSeconds { get; set; } = 7f;

        private float attackTimer = 2f;
        private int attackCount;
        private bool busy;

        protected override bool ValidateArchetypeConfiguration()
        {
            return Clone != null && Speed > 0f && PreferredMaximum > PreferredMinimum && AttackRange > 0f && ShotDamage > 0 &&
                   TeleportDistance > 0f && BurstShots > 0 && BurstSpeed > 0f && HomingCount > 0 && HomingSpeed > 0f &&
                   HomingLifetime > 0f && CloneCount > 0 && RingStart > RingEnd && RingEnd > 0f && RingSeconds > 0f &&
                   TeleportWarning >= SurvivorTelegraphField.MinimumWarning && RingWarning >= SurvivorTelegraphField.MinimumWarning;
        }

        protected override Vector2 SteerBoss(float deltaTime)
        {
            Vector2 toTarget = Target.Position - Position;
            if (!busy && !IsInvulnerable && Manager != null)
            {
                attackTimer -= deltaTime;
                if (attackTimer <= 0f && toTarget.LengthSquared() < AttackRange * AttackRange)
                    StartAttack(Manager);
            }

            return busy ? Vector2.Zero : KeepRange(PreferredMinimum, PreferredMaximum, Speed);
        }

        private void StartAttack(SurvivorGameManager manager)
        {
            busy = true;
            attackCount++;
            if (Phase >= 2 && attackCount % 4 == 0)
                Ring();
            else if (Phase >= 1 && attackCount % 3 == 0)
                Clones(manager);
            else if (attackCount % 2 == 0)
                Homing();
            else
                Teleport();
        }

        private void Finish(float pause)
        {
            busy = false;
            attackTimer = pause * (Phase >= 2 ? 0.75f : 1f);
        }

        private void Teleport()
        {
            Vector2 destination = SurvivorArena.ClampInside(
                Target.Position + (SurvivorMath.FromAngle(World.Random.Angle()) * TeleportDistance),
                BodyRadius);
            World.Sounds.PlayAt(SurvivorSound.Blink, Position);
            World.Telegraphs.Circle(destination, 48f, TeleportWarning, VoidColor, () =>
            {
                if (!IsActive || !IsAlive)
                    return;

                Position = destination;
                World.Sounds.PlayAt(SurvivorSound.Blink, destination);
                float start = World.Random.Angle();
                for (int i = 0; i < BurstShots; i++)
                    Shoot(SurvivorMath.FromAngle(start + (SurvivorMath.Tau * i / BurstShots)) * BurstSpeed, 0f, 3f);

                Finish(2f);
            });
        }

        private void Homing()
        {
            World.Telegraphs.Circle(Position, 90f, 0.6f, VoidColor, () =>
            {
                if (!IsActive || !IsAlive)
                    return;

                int count = HomingCount + (Phase >= 1 ? 2 : 0);
                Vector2 toTarget = (Target.Position - Position).Normalized();
                World.Sounds.PlayAt(SurvivorSound.EnemyShot, Position);
                for (int i = 0; i < count; i++)
                {
                    float spread = (i - ((count - 1) / 2f)) * 0.5f;
                    Shoot(toTarget.Rotated(spread) * HomingSpeed, HomingTurn, HomingLifetime);
                }

                Finish(2.4f);
            });
        }

        private void Clones(SurvivorGameManager manager)
        {
            World.Sounds.PlayAt(SurvivorSound.Summon, Position);
            for (int i = 0; i < CloneCount; i++)
            {
                Vector2 point = SurvivorArena.ClampInside(Position + (SurvivorMath.FromAngle(SurvivorMath.Tau * i / CloneCount) * 120f), 40f);
                bool last = i == CloneCount - 1;
                World.Telegraphs.Circle(point, 32f, 0.8f, VoidColor, () =>
                {
                    if (!IsActive || !IsAlive)
                        return;

                    manager.SpawnDirector.SpawnAtDeferred(Clone!, point, point);
                    if (last)
                        Finish(2f);
                });
            }
        }

        private void Ring()
        {
            Vector2 center = Target.Position;
            int damage = ScaledDamage(ShotDamage);
            World.Telegraphs.Circle(center, RingStart, RingWarning, VoidColor, () =>
            {
                World.Hazards.Ring(center, RingStart, RingEnd, RingSeconds, 0.8f, damage, VoidColor);
                if (IsActive)
                    Finish(3f);
            });
        }

        private void Shoot(Vector2 velocity, float turnRate, float lifetime)
        {
            World.EnemyProjectiles.Spawn(Position, velocity, ScaledDamage(ShotDamage), 11f, VoidColor, lifetime, turnRate);
        }
    }
}
