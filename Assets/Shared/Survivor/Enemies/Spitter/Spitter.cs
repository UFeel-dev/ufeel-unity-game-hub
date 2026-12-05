using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class Spitter : SurvivorEnemyBase
    {
        private static readonly Rgba ShotColor = new(0.75f, 1f, 0.3f);

        private SurvivorPart? body;
        public float Speed { get; set; } = 75f;
        public float PreferredMinimum { get; set; } = 300f;
        public float PreferredMaximum { get; set; } = 420f;
        public float AttackInterval { get; set; } = 2.6f;
        public float Warning { get; set; } = 0.6f;
        public float ShotSpeed { get; set; } = 260f;
        public float ShotRadius { get; set; } = 9f;
        public float ShotRange { get; set; } = 520f;
        public int ShotDamage { get; set; } = 1;

        private float cooldown;
        private bool aiming;

        private SurvivorPart Body => body ??= Part("Body");

        protected override bool ValidateArchetypeConfiguration()
        {
            return Visual?.Find("Body") != null && Speed > 0f && PreferredMaximum > PreferredMinimum && AttackInterval > Warning &&
                   Warning >= SurvivorTelegraphField.MinimumWarning && ShotSpeed > 0f && ShotRadius > 0f && ShotRange > 0f && ShotDamage > 0;
        }

        protected override void OnSpawned()
        {
            cooldown = World.Random.Range(0.5f, AttackInterval);
        }

        protected override Vector2 Steer(float deltaTime)
        {
            Vector2 toTarget = Target.Position - Position;
            Body.Rotation = toTarget.Angle();
            if (aiming)
                return Vector2.Zero;

            cooldown -= deltaTime;
            if (cooldown <= 0f && !Statuses.BlocksAttacks && toTarget.LengthSquared() < ShotRange * ShotRange)
            {
                Aim(toTarget.Normalized());
                return Vector2.Zero;
            }

            return KeepRange(PreferredMinimum, PreferredMaximum, Speed);
        }

        private void Aim(Vector2 direction)
        {
            aiming = true;
            Vector2 from = Position;
            World.Telegraphs.Line(from, from + (direction * ShotRange), ShotRadius * 2f, Warning, ShotColor, () => Fire(from, direction));
        }

        private void Fire(Vector2 from, Vector2 direction)
        {
            if (!IsActive || !IsAlive)
                return;

            aiming = false;
            cooldown = AttackInterval;
            World.Sounds.PlayAt(SurvivorSound.EnemyShot, from);
            World.EnemyProjectiles.Spawn(from, direction * ShotSpeed, ScaledDamage(ShotDamage), ShotRadius, ShotColor, ShotRange / ShotSpeed);
        }
    }
}
