using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorDashMotion : SurvivorEntity
    {
        private const float AfterimageSpacing = 22f;

        private SurvivorSpellContext context = null!;
        private Vector2 velocity;
        private float timeLeft;
        private SurvivorZoneSpellEffect? trail;
        private float trailSpacing;
        private Rgba afterimageColor;
        private float distanceSinceTrail;
        private float distanceSinceAfterimage;

        public static bool TryStart(
            SurvivorSpellContext context,
            Vector2 displacement,
            float duration,
            Rgba afterimageColor,
            SurvivorZoneSpellEffect? trail = null,
            float trailSpacing = 0f)
        {
            if (!context.Caster.TryBeginMovementOverride())
                return false;

            SurvivorDashMotion motion = new()
            {
                context = context,
                velocity = displacement / duration,
                timeLeft = duration,
                afterimageColor = afterimageColor,
                trail = trail,
                trailSpacing = trailSpacing,
            };
            context.Spawn(motion, context.Caster.Position);
            return true;
        }

        public override void Tick(float deltaTime)
        {
            SurvivorPlayerController caster = context.Caster;
            Vector2 start = caster.Position;
            caster.MoveOverridden(velocity, deltaTime);
            float travelled = start.DistanceTo(caster.Position);
            LeaveAfterimages(travelled);
            LeaveTrail(travelled);

            timeLeft -= deltaTime;
            if (timeLeft <= 0f)
                Remove();
        }

        protected override void OnRemoved()
        {
            context.Caster.EndMovementOverride();
        }

        private void LeaveAfterimages(float travelled)
        {
            distanceSinceAfterimage += travelled;
            if (distanceSinceAfterimage < AfterimageSpacing)
                return;

            distanceSinceAfterimage = 0f;
            SurvivorAfterimage.Spawn(World, context.Caster.Position, afterimageColor);
        }

        private void LeaveTrail(float travelled)
        {
            if (trail == null)
                return;

            distanceSinceTrail += travelled;
            while (distanceSinceTrail >= trailSpacing)
            {
                distanceSinceTrail -= trailSpacing;
                trail.Spawn(context, context.Caster.Position);
            }
        }
    }
}
