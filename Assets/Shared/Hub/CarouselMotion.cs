using System;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Hub
{
    public sealed class CarouselMotion
    {
        private const float FullTurnSeconds = 20f;
        private const float FastMultiplier = 5f;

        private readonly int doorCount;
        private readonly float idleSpeed;
        private readonly float selectSpeed;
        private float angle;
        private float target;
        private bool idle;
        private bool fast;

        /// <param name="idleSpeed">The turns in 20 seconds while no door is chosen.</param>
        public CarouselMotion(int doorCount, float idleSpeed, float selectSpeed, bool idle)
        {
            this.doorCount = doorCount;
            this.idleSpeed = idleSpeed;
            this.selectSpeed = selectSpeed;
            this.idle = idle;
        }

        public bool IsRotatingToDoor { get; private set; }

        /// <summary>Gets the degrees of the door from the front, clockwise from above.</summary>
        public float AngleOf(int door) => (door * 360f / doorCount) + angle;

        public void RotateTo(int door)
        {
            target = -door * 360f / doorCount;
            IsRotatingToDoor = true;
            idle = false;
        }

        public bool Tick(float deltaTime)
        {
            if (HubServices.Keys.Down(KeyAction.FastCarousel))
                fast = !fast;

            if (IsRotatingToDoor)
            {
                float way = MathF.IEEERemainder(target - angle, 360f);
                float step = selectSpeed * (fast ? FastMultiplier : 1f) * deltaTime;
                IsRotatingToDoor = MathF.Abs(way) > step;
                angle = IsRotatingToDoor ? angle + (step * MathF.Sign(way)) : target;
                return true;
            }

            angle += idle ? idleSpeed * deltaTime * 360f / FullTurnSeconds : 0f;
            return idle;
        }
    }
}
