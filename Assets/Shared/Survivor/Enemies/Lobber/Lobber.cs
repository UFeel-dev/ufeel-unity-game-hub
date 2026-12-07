using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class Lobber : SurvivorEnemyBase
    {
        private static readonly Rgba ShellColor = new(1f, 0.7f, 0.25f);

        private SurvivorPart? barrel;
        public float Speed { get; set; } = 55f;
        public float PreferredMinimum { get; set; } = 340f;
        public float PreferredMaximum { get; set; } = 440f;
        public float LobInterval { get; set; } = 3f;
        public float LobRange { get; set; } = 620f;
        public float Warning { get; set; } = 1f;
        public float BlastRadius { get; set; } = 70f;
        public int BlastDamage { get; set; } = 1;

        private float cooldown;

        private SurvivorPart Barrel => barrel ??= Part("Barrel");

        protected override bool ValidateArchetypeConfiguration()
        {
            return Visual?.Find("Barrel") != null && Speed > 0f && PreferredMaximum > PreferredMinimum && LobInterval > 0f && LobRange > 0f &&
                   Warning >= SurvivorTelegraphField.MinimumWarning && BlastRadius > 0f && BlastDamage > 0;
        }

        protected override void OnSpawned()
        {
            cooldown = World.Random.Range(1.0f, LobInterval);
        }

        protected override Vector2 Steer(float deltaTime)
        {
            Vector2 toTarget = Target.Position - Position;
            Barrel.Rotation = toTarget.Angle();
            cooldown -= deltaTime;
            if (cooldown <= 0f && !Statuses.BlocksAttacks && Manager != null && toTarget.LengthSquared() < LobRange * LobRange)
            {
                cooldown = LobInterval;
                Lob(Manager, Target.Position);
            }

            return KeepRange(PreferredMinimum, PreferredMaximum, Speed);
        }

        private void Lob(SurvivorGameManager manager, Vector2 target)
        {
            int damage = ScaledDamage(BlastDamage);
            float radius = BlastRadius;
            World.Sounds.PlayAt(SurvivorSound.Lob, Position);
            World.Telegraphs.Circle(target, radius, Warning, ShellColor, () =>
            {
                World.Sounds.PlayAt(SurvivorSound.ImpactQuake, target);
                SurvivorAreaAttack.Strike(manager, target, radius, damage, ShellColor, false);
            });
        }
    }
}
