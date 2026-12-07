using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class Blinker : SurvivorEnemyBase
    {
        private static readonly Rgba SlashColor = new(0.35f, 0.95f, 1f);
        private static readonly Rgba FadedColor = new(1f, 1f, 1f, 0.35f);

        private SurvivorPart? body;
        public float Speed { get; set; } = 80f;
        public float BlinkInterval { get; set; } = 4f;
        public float BlinkRange { get; set; } = 450f;
        public float Warning { get; set; } = 0.8f;
        public float LandOffset { get; set; } = 40f;
        public float SlashRadius { get; set; } = 60f;
        public int SlashDamage { get; set; } = 1;

        private float cooldown;
        private bool blinking;

        private SurvivorPart Body => body ??= Part("Body");

        protected override bool ValidateArchetypeConfiguration()
        {
            return Visual?.Find("Body") != null && Speed > 0f && BlinkInterval > Warning && BlinkRange > 0f &&
                   Warning >= SurvivorTelegraphField.MinimumWarning && LandOffset >= 0f && SlashRadius > 0f && SlashDamage > 0;
        }

        protected override void OnSpawned()
        {
            cooldown = World.Random.Range(1.0f, BlinkInterval);
        }

        protected override Vector2 Steer(float deltaTime)
        {
            Body.Rotation += deltaTime * (blinking ? 12f : 2f);
            if (blinking)
                return Vector2.Zero;

            Vector2 toTarget = Target.Position - Position;
            cooldown -= deltaTime;
            if (cooldown <= 0f && !Statuses.BlocksAttacks && toTarget.LengthSquared() < BlinkRange * BlinkRange)
            {
                Blink();
                return Vector2.Zero;
            }

            return toTarget.LengthSquared() < 1f ? Vector2.Zero : toTarget.Normalized() * Speed;
        }

        private void Blink()
        {
            blinking = true;
            Modulate = FadedColor;
            Vector2 landing = SurvivorArena.ClampInside(Target.Position + (SurvivorMath.FromAngle(World.Random.Angle()) * LandOffset), BodyRadius);
            World.Sounds.PlayAt(SurvivorSound.Blink, Position);
            World.Telegraphs.Circle(landing, SlashRadius, Warning, SlashColor, () => Slash(landing));
        }

        private void Slash(Vector2 landing)
        {
            if (!IsActive || !IsAlive || Manager == null)
                return;

            blinking = false;
            cooldown = BlinkInterval;
            Modulate = Rgba.White;
            Position = landing;
            World.Sounds.PlayAt(SurvivorSound.Blink, landing);
            SurvivorAreaAttack.Strike(Manager, landing, SlashRadius, ScaledDamage(SlashDamage), SlashColor, false);
        }
    }
}
