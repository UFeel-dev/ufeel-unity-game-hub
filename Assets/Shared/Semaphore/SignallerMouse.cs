using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Semaphore
{
    public sealed class SignallerMouse
    {
        private const float CenterBand = 30f;

        private bool movesLeft;

        public bool IsUsed { get; private set; }

        public Arms Arms { get; private set; }

        public void Rest() => IsUsed = false;

        public void Tick(IUiPointer mouse, Vector2 chest)
        {
            if (!mouse.Moved && !mouse.Pressed)
                return;

            IsUsed = true;
            Vector2 reach = mouse.Screen - chest;
            if (MathF.Abs(reach.X) > CenterBand)
                movesLeft = reach.X < 0f;

            float side = movesLeft ? -1f : 1f;
            reach.X -= side * SignalDrawing.ShoulderReach;
            float angle = MathF.Atan2(reach.X * side, reach.Y) * 180f / MathF.PI;
            if (angle < -90f)
                angle += 360f;

            Arms = movesLeft ? new Arms(angle, Arms.Right) : new Arms(Arms.Left, angle);
        }
    }
}
