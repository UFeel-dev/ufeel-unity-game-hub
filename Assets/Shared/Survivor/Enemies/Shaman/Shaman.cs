using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class Shaman : SurvivorEnemyBase
    {
        private const float LinkSeconds = 0.45f;
        private const float HaloRadius = 24f;

        private static readonly Rgba LinkColor = new(1f, 0.45f, 0.85f, 0.85f);

        public float Speed { get; set; } = 60f;
        public float PreferredMinimum { get; set; } = 220f;
        public float PreferredMaximum { get; set; } = 320f;
        public float HealInterval { get; set; } = 3f;
        public float HealRadius { get; set; } = 220f;
        public float HealShare { get; set; } = 0.25f;

        private readonly List<SurvivorEnemyBase> nearby = new();
        private readonly List<Vector2> links = new();
        private float cooldown;
        private float linkTime;
        private float pulse;

        protected override bool ValidateArchetypeConfiguration()
        {
            return Speed > 0f && PreferredMaximum > PreferredMinimum && HealInterval > 0f && HealRadius > 0f && HealShare > 0f;
        }

        protected override void OnSpawned()
        {
            cooldown = HealInterval;
        }

        protected override Vector2 Steer(float deltaTime)
        {
            pulse += deltaTime;
            linkTime = Math.Max(0f, linkTime - deltaTime);
            cooldown -= deltaTime;
            if (cooldown <= 0f && !Statuses.BlocksAttacks)
            {
                cooldown = HealInterval;
                HealAllies();
            }

            return KeepRange(PreferredMinimum, PreferredMaximum, Speed);
        }

        public override void Draw(ISurvivorCanvas canvas)
        {
            base.Draw(canvas);
            float glow = 0.35f + (0.25f * MathF.Sin(pulse * 4f));
            canvas.Arc(Vector2.Zero, HaloRadius, 0f, SurvivorMath.Tau, 32, new Rgba(LinkColor, glow), 2f, true);
            if (linkTime <= 0f)
                return;

            Rgba color = new(LinkColor, LinkColor.A * (linkTime / LinkSeconds));
            foreach (Vector2 link in links)
                canvas.Line(Vector2.Zero, link - Position, color, 3f, true);
        }

        private void HealAllies()
        {
            World.Enemies.EnemiesWithin(Position, HealRadius, nearby);
            links.Clear();
            foreach (SurvivorEnemyBase ally in nearby)
            {
                if (ally == this || !ally.IsHurt || ally is SurvivorBossBase)
                    continue;

                ally.Heal(Math.Max(1, SurvivorMath.RoundToInt(ally.MaxHealth * HealShare)));
                links.Add(ally.Position);
            }

            if (links.Count == 0)
                return;

            linkTime = LinkSeconds;
            World.Sounds.PlayAt(SurvivorSound.EnemyHeal, Position);
        }
    }
}
