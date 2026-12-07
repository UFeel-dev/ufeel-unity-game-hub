using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class ChargingBruteEnemy : SurvivorEnemyBase
    {
        private enum AttackState
        {
            Approach,
            Telegraph,
            Charge,
            Recover,
        }

        public float ApproachSpeed { get; set; } = 68f;
        public float ChargeTriggerDistance { get; set; } = 250f;
        public float TelegraphDuration { get; set; } = 0.8f;
        public float ChargeSpeed { get; set; } = 430f;
        public float ChargeDuration { get; set; } = 0.45f;
        public float RecoveryDuration { get; set; } = 1.15f;

        private AttackState state;
        private Vector2 chargeDirection = SurvivorMath.Right;
        private float stateTime;

        protected override bool ValidateArchetypeConfiguration()
        {
            return float.IsFinite(ApproachSpeed) && ApproachSpeed > 0f &&
                   float.IsFinite(ChargeTriggerDistance) && ChargeTriggerDistance > 0f &&
                   float.IsFinite(TelegraphDuration) && TelegraphDuration > 0f &&
                   float.IsFinite(ChargeSpeed) && ChargeSpeed > ApproachSpeed &&
                   float.IsFinite(ChargeDuration) && ChargeDuration > 0f &&
                   float.IsFinite(RecoveryDuration) && RecoveryDuration > 0f;
        }

        protected override Vector2 Steer(float deltaTime)
        {
            Vector2 toTarget = Target.Position - Position;
            switch (state)
            {
                case AttackState.Approach:
                    if (toTarget.LengthSquared() > ChargeTriggerDistance * ChargeTriggerDistance)
                        return toTarget.Normalized() * ApproachSpeed;

                    chargeDirection = toTarget.LengthSquared() > 0f ? toTarget.Normalized() : SurvivorMath.Right;
                    state = AttackState.Telegraph;
                    stateTime = TelegraphDuration;
                    Modulate = new Rgba(1f, 0.8f, 0.32f);
                    return Vector2.Zero;

                case AttackState.Telegraph:
                    stateTime -= deltaTime;
                    if (stateTime <= 0f)
                    {
                        state = AttackState.Charge;
                        stateTime = ChargeDuration;
                        Modulate = new Rgba(1f, 0.36f, 0.18f);
                    }

                    return Vector2.Zero;

                case AttackState.Charge:
                    stateTime -= deltaTime;
                    if (stateTime > 0f)
                        return chargeDirection * ChargeSpeed;

                    state = AttackState.Recover;
                    stateTime = RecoveryDuration;
                    Modulate = new Rgba(0.82f, 0.47f, 0.24f);
                    return Vector2.Zero;

                default:
                    stateTime -= deltaTime;
                    if (stateTime <= 0f)
                        state = AttackState.Approach;

                    return Vector2.Zero;
            }
        }
    }
}
