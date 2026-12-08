using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public class GroveWarden : SurvivorBossBase
    {
        private static readonly Rgba SlamColor = new(0.55f, 0.95f, 0.35f);
        private static readonly Rgba ChargeColor = new(1f, 0.6f, 0.25f);

        public SurvivorEnemyDefinition? Minion { get; set; }
        public float Speed { get; set; } = 70f;
        public float AttackRange { get; set; } = 650f;
        public float SlamRadius { get; set; } = 110f;
        public float SlamWarning { get; set; } = 1f;
        public int SlamDamage { get; set; } = 2;
        public int SummonCount { get; set; } = 4;
        public float SummonDistance { get; set; } = 90f;
        public float ChargeLength { get; set; } = 520f;
        public float ChargeWidth { get; set; } = 80f;
        public float ChargeWarning { get; set; } = 0.9f;
        public float ChargeSpeed { get; set; } = 1100f;
        public int ChargeDamage { get; set; } = 2;

        private float attackTimer = 2f;
        private int attackCount;
        private bool busy;
        private Vector2 chargeVelocity;
        private float chargeTime;

        protected override bool ValidateArchetypeConfiguration()
        {
            return Minion != null && Speed > 0f && AttackRange > 0f && SlamRadius > 0f && SlamDamage > 0 && SummonCount > 0 && ChargeLength > 0f &&
                   ChargeWidth > 0f && ChargeSpeed > 0f && ChargeDamage > 0 &&
                   SlamWarning >= SurvivorTelegraphField.MinimumWarning && ChargeWarning >= SurvivorTelegraphField.MinimumWarning;
        }

        protected override Vector2 SteerBoss(float deltaTime)
        {
            if (chargeTime > 0f)
            {
                chargeTime -= deltaTime;
                return chargeVelocity;
            }

            Vector2 toTarget = Target.Position - Position;
            if (busy || IsInvulnerable)
                return Vector2.Zero;

            attackTimer -= deltaTime;
            if (attackTimer <= 0f && Manager != null && toTarget.LengthSquared() < AttackRange * AttackRange)
            {
                StartAttack(Manager);
                return Vector2.Zero;
            }

            return toTarget.LengthSquared() < 1f ? Vector2.Zero : toTarget.Normalized() * Speed;
        }

        private void StartAttack(SurvivorGameManager manager)
        {
            busy = true;
            attackCount++;
            if (Phase >= 2 && attackCount % 2 == 0)
                Charge(manager);
            else if (Phase >= 1 && attackCount % 3 == 0)
                Summon(manager);
            else
                Slam(manager);
        }

        private void Finish(float pause)
        {
            busy = false;
            attackTimer = pause * (Phase >= 2 ? 0.75f : 1f);
        }

        private void Slam(SurvivorGameManager manager)
        {
            Vector2 target = Target.Position;
            int damage = ScaledDamage(SlamDamage);
            World.Telegraphs.Circle(target, SlamRadius, SlamWarning, SlamColor, () =>
            {
                World.Sounds.PlayAt(SurvivorSound.ImpactQuake, target);
                SurvivorAreaAttack.Strike(manager, target, SlamRadius, damage, SlamColor, false);
                if (IsActive)
                    Finish(2.6f);
            });
        }

        private void Summon(SurvivorGameManager manager)
        {
            World.Sounds.PlayAt(SurvivorSound.Summon, Position);
            for (int i = 0; i < SummonCount; i++)
            {
                Vector2 point = SurvivorArena.ClampInside(Position + (SurvivorMath.FromAngle(SurvivorMath.Tau * i / SummonCount) * SummonDistance), 40f);
                bool last = i == SummonCount - 1;
                World.Telegraphs.Circle(point, 30f, 0.8f, SlamColor, () =>
                {
                    if (!IsActive || !IsAlive)
                        return;

                    manager.SpawnDirector.SpawnAtDeferred(Minion!, point, point);
                    if (last)
                        Finish(2f);
                });
            }
        }

        private void Charge(SurvivorGameManager manager)
        {
            Vector2 from = Position;
            Vector2 direction = (Target.Position - from).Normalized();
            Vector2 to = SurvivorArena.ClampInside(from + (direction * ChargeLength), BodyRadius);
            int damage = ScaledDamage(ChargeDamage);
            World.Telegraphs.Line(from, to, ChargeWidth, ChargeWarning, ChargeColor, () =>
            {
                if (!IsActive || !IsAlive)
                    return;

                World.Sounds.Play(SurvivorSound.CastDash);
                SurvivorAreaAttack.Line(manager, from, to, ChargeWidth, damage, ChargeColor);
                chargeVelocity = (to - Position).Normalized() * ChargeSpeed;
                chargeTime = (to - Position).Length() / ChargeSpeed;
                Finish(2.2f);
            });
        }
    }
}
