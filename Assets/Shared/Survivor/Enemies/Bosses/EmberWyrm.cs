using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public class EmberWyrm : SurvivorBossBase
    {
        private static readonly Rgba FireColor = new(1f, 0.5f, 0.15f);
        private static readonly Rgba LavaColor = new(1f, 0.3f, 0.05f);

        public float Speed { get; set; } = 90f;
        public float PreferredMinimum { get; set; } = 300f;
        public float PreferredMaximum { get; set; } = 420f;
        public float AttackRange { get; set; } = 700f;
        public int ShotDamage { get; set; } = 1;
        public float SpiralWarning { get; set; } = 0.7f;
        public int SpiralShots { get; set; } = 24;
        public float SpiralSeconds { get; set; } = 1.5f;
        public float SpiralSpeed { get; set; } = 230f;
        public int PoolCount { get; set; } = 4;
        public float PoolRadius { get; set; } = 70f;
        public float PoolWarning { get; set; } = 1f;
        public float PoolSeconds { get; set; } = 4f;
        public float PoolSpread { get; set; } = 170f;
        public float BreathWarning { get; set; } = 0.8f;
        public float BreathArc { get; set; } = 1.6f;
        public float BreathSeconds { get; set; } = 1.2f;
        public int BreathShots { get; set; } = 30;
        public float BreathSpeed { get; set; } = 380f;
        public float BreathRange { get; set; } = 600f;

        private float attackTimer = 2f;
        private int attackCount;
        private bool busy;
        private float spiralRemaining;
        private float breathRemaining;
        private float emitTimer;
        private float angle;
        private float sweepStart;

        protected override bool ValidateArchetypeConfiguration()
        {
            return Look != null && Speed > 0f && PreferredMaximum > PreferredMinimum && AttackRange > 0f && ShotDamage > 0 &&
                   SpiralShots > 0 && SpiralSeconds > 0f && SpiralSpeed > 0f && PoolCount > 0 && PoolRadius > 0f && PoolSeconds > 0f &&
                   BreathShots > 0 && BreathSeconds > 0f && BreathSpeed > 0f && BreathRange > 0f &&
                   SpiralWarning >= SurvivorTelegraphField.MinimumWarning && PoolWarning >= SurvivorTelegraphField.MinimumWarning &&
                   BreathWarning >= SurvivorTelegraphField.MinimumWarning;
        }

        protected override Vector2 SteerBoss(float deltaTime)
        {
            Vector2 toTarget = Target.Position - Position;
            Look!.Rotation = SurvivorMath.RotateToward(Look.Rotation, toTarget.Angle(), deltaTime * 2.5f);
            if (spiralRemaining > 0f)
            {
                EmitSpiral(deltaTime);
                return Vector2.Zero;
            }

            if (breathRemaining > 0f)
            {
                EmitBreath(deltaTime);
                return Vector2.Zero;
            }

            if (!busy && !IsInvulnerable && Manager != null)
            {
                attackTimer -= deltaTime;
                if (attackTimer <= 0f && toTarget.LengthSquared() < AttackRange * AttackRange)
                    StartAttack();
            }

            return busy ? Vector2.Zero : KeepRange(PreferredMinimum, PreferredMaximum, Speed);
        }

        private void StartAttack()
        {
            busy = true;
            attackCount++;
            int cycle = Phase >= 1 ? 3 : 2;
            switch (attackCount % cycle)
            {
                case 1:
                    Pools();
                    break;
                case 2:
                    Breath();
                    break;
                default:
                    Spiral();
                    break;
            }
        }

        private void Finish(float pause)
        {
            busy = false;
            attackTimer = pause * (Phase >= 2 ? 0.7f : 1f);
        }

        private void Spiral()
        {
            World.Telegraphs.Circle(Position, 150f, SpiralWarning, FireColor, () =>
            {
                if (!IsActive || !IsAlive)
                    return;

                spiralRemaining = SpiralSeconds;
                emitTimer = 0f;
                angle = World.Random.Angle();
            });
        }

        private void EmitSpiral(float deltaTime)
        {
            spiralRemaining -= deltaTime;
            emitTimer -= deltaTime;
            float interval = SpiralSeconds / SpiralShots;
            while (emitTimer <= 0f)
            {
                emitTimer += interval;
                Shoot(angle, SpiralSpeed, SpiralSeconds * 2.5f);
                if (Phase >= 2)
                    Shoot(angle + SurvivorMath.Pi, SpiralSpeed, SpiralSeconds * 2.5f);

                angle += SurvivorMath.Tau / SpiralShots * 1.5f;
            }

            if (spiralRemaining <= 0f)
                Finish(2.4f);
        }

        private void Pools()
        {
            Vector2 center = Target.Position;
            int damage = ScaledDamage(ShotDamage);
            for (int i = 0; i < PoolCount; i++)
            {
                Vector2 spot = i == 0 ? center : center + (SurvivorMath.FromAngle(World.Random.Angle()) * World.Random.Range(PoolRadius, PoolSpread));
                bool last = i == PoolCount - 1;
                World.Telegraphs.Circle(spot, PoolRadius, PoolWarning, LavaColor, () =>
                {
                    World.Sounds.PlayAt(SurvivorSound.ImpactFire, spot);
                    World.Hazards.Pool(spot, PoolRadius, PoolSeconds, 0.6f, damage, LavaColor);
                    if (last && IsActive)
                        Finish(2.2f);
                });
            }
        }

        private void Breath()
        {
            Vector2 toTarget = (Target.Position - Position).Normalized();
            sweepStart = toTarget.Angle() - (BreathArc / 2f);
            Vector2 from = Position;
            World.Telegraphs.Line(from, from + (SurvivorMath.FromAngle(sweepStart) * BreathRange), 40f, BreathWarning, FireColor, () =>
            {
                if (!IsActive || !IsAlive)
                    return;

                World.Sounds.PlayAt(SurvivorSound.CastFire, Position);
                breathRemaining = BreathSeconds;
                emitTimer = 0f;
            });
        }

        private void EmitBreath(float deltaTime)
        {
            breathRemaining -= deltaTime;
            emitTimer -= deltaTime;
            float interval = BreathSeconds / BreathShots;
            while (emitTimer <= 0f)
            {
                emitTimer += interval;
                float progress = 1f - Math.Clamp(breathRemaining / BreathSeconds, 0f, 1f);
                Shoot(sweepStart + (BreathArc * progress), BreathSpeed, BreathRange / BreathSpeed);
            }

            if (breathRemaining <= 0f)
                Finish(2.6f);
        }

        private void Shoot(float direction, float projectileSpeed, float lifetime)
        {
            Vector2 heading = SurvivorMath.FromAngle(direction);
            World.EnemyProjectiles.Spawn(Position + (heading * 30f), heading * projectileSpeed, ScaledDamage(ShotDamage), 10f, FireColor, lifetime);
        }
    }
}
