using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class Bomber : SurvivorEnemyBase
    {
        private static readonly Rgba BlastColor = new(1f, 0.45f, 0.15f);
        private static readonly Rgba LitColor = new(1.8f, 0.7f, 0.5f);

        public float Speed { get; set; } = 125f;
        public float TriggerDistance { get; set; } = 70f;
        public float Fuse { get; set; } = 0.7f;
        public float BlastRadius { get; set; } = 90f;
        public int BlastDamage { get; set; } = 2;

        private bool lit;
        private float flicker;

        protected override bool ValidateArchetypeConfiguration()
        {
            return Speed > 0f && TriggerDistance > 0f && Fuse >= SurvivorTelegraphField.MinimumWarning && BlastRadius > 0f && BlastDamage > 0;
        }

        protected override Vector2 Steer(float deltaTime)
        {
            if (lit)
            {
                flicker += deltaTime * 20f;
                Modulate = MathF.Sin(flicker) > 0f ? LitColor : Rgba.White;
                return Vector2.Zero;
            }

            Vector2 toTarget = Target.Position - Position;
            if (!Statuses.BlocksAttacks && toTarget.LengthSquared() < TriggerDistance * TriggerDistance)
            {
                Light();
                return Vector2.Zero;
            }

            return toTarget.LengthSquared() < 1f ? Vector2.Zero : toTarget.Normalized() * Speed;
        }

        private void Light()
        {
            lit = true;
            Vector2 center = Position;
            World.Telegraphs.Circle(center, BlastRadius, Fuse, BlastColor, () => Explode(center));
        }

        private void Explode(Vector2 center)
        {
            if (!IsActive || !IsAlive || Manager == null)
                return;

            World.Sounds.PlayAt(SurvivorSound.Explosion, center);
            SurvivorAreaAttack.Strike(Manager, center, BlastRadius, ScaledDamage(BlastDamage), BlastColor, true);
            Despawn();
        }
    }
}
