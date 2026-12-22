using System;
using System.Numerics;

namespace GameHub.Common
{
    public sealed class Glide
    {
        public const float PointerSeconds = 0.06f;

        private readonly float rate;
        private Vector2 velocity;
        private bool started;

        public Glide(float seconds) => rate = 2f / seconds;

        public Vector2 Position { get; private set; }

        public void Stop(Vector2 position)
        {
            Position = position;
            velocity = Vector2.Zero;
            started = true;
        }

        public Vector2 Follow(Vector2 target, float deltaTime)
        {
            if (!started)
            {
                Stop(target);
                return Position;
            }

            float decay = MathF.Exp(-rate * deltaTime);
            Vector2 offset = Position - target;
            Vector2 drift = (velocity + (offset * rate)) * deltaTime;
            velocity = (velocity - (drift * rate)) * decay;
            Position = target + ((offset + drift) * decay);
            return Position;
        }

        public void Reset() => started = false;
    }
}
