using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorTimeWarp : SurvivorEntity
    {
        private const float RippleDuration = 0.6f;
        private const float RippleRadius = 1600f;
        private const float TintExtent = 4000f;
        private const float FadeDuration = 0.4f;
        private const float ClockRadius = 46f;
        private const int ClockTicks = 12;

        public Rgba Tint { get; set; } = new(0.45f, 0.55f, 1f, 0.14f);
        public Rgba ClockColor { get; set; } = new(0.75f, 0.82f, 1f, 0.9f);

        private SurvivorPlayerController caster = null!;
        private float duration;
        private float elapsed;

        public void Initialize(SurvivorPlayerController caster, float duration)
        {
            this.caster = caster;
            this.duration = duration;
        }

        public override void Tick(float deltaTime)
        {
            elapsed += deltaTime;
            if (elapsed >= duration)
            {
                Remove();
                return;
            }

            Position = caster.Position;
        }

        public override void Draw(IUiCanvas canvas)
        {
            float strength = Math.Clamp(Math.Min(elapsed, duration - elapsed) / FadeDuration, 0f, 1f);
            canvas.Rect(new SurvivorRect(-TintExtent, -TintExtent, TintExtent * 2f, TintExtent * 2f), new Rgba(Tint, Tint.A * strength));

            float rippleProgress = elapsed / RippleDuration;
            if (rippleProgress < 1f)
                canvas.Arc(Vector2.Zero, RippleRadius * rippleProgress, 0f, SurvivorMath.Tau, 96, new Rgba(ClockColor, 1f - rippleProgress), 10f, true);

            Rgba clock = new(ClockColor, ClockColor.A * strength);
            canvas.Arc(Vector2.Zero, ClockRadius, 0f, SurvivorMath.Tau, 48, clock, 3f, true);
            for (int tick = 0; tick < ClockTicks; tick++)
            {
                Vector2 direction = SurvivorMath.FromAngle(SurvivorMath.Tau * tick / ClockTicks);
                canvas.Line(direction * (ClockRadius - 7f), direction * ClockRadius, clock, 2f, true);
            }

            float handAngle = (SurvivorMath.Tau * elapsed / duration) - (SurvivorMath.Pi / 2f);
            canvas.Line(Vector2.Zero, SurvivorMath.FromAngle(handAngle) * (ClockRadius - 10f), clock, 3f, true);
        }
    }
}
