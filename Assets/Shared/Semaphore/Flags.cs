using System;
using System.Numerics;
using GameHub.Common;
using UFeel;

namespace GameHub.Semaphore
{
    public sealed class Flags
    {
        public const float HiddenSeconds = 0.3f;

        private const float GlideSeconds = 0.1f;

        private readonly Glide glide = new(GlideSeconds);
        private Vector2 target;
        private float leftHidden;
        private float rightHidden;

        public Arms Arms { get; private set; }

        public void Tick(float deltaTime, Arms? held, Body? body)
        {
            target.X = Aim(target.X, held?.Left, body?.LeftArm, ref leftHidden, deltaTime);
            target.Y = Aim(target.Y, held?.Right, body?.RightArm, ref rightHidden, deltaTime);
            Vector2 turn = target - glide.Position;
            Vector2 angles = glide.Follow(glide.Position + new Vector2(ShortWay(turn.X), ShortWay(turn.Y)), deltaTime);
            Arms = new Arms(angles.X, angles.Y);
        }

        public void Reset()
        {
            target = Vector2.Zero;
            glide.Stop(Vector2.Zero);
            Arms = default;
        }

        private static float ShortWay(float turn) => MathF.IEEERemainder(turn, 360f);

        private static float Aim(float current, float? held, BodyArm? arm, ref float hidden, float deltaTime)
        {
            bool isSeen = held != null && (arm is not { } seen || Arms.IsVisible(seen));
            hidden = isSeen ? 0f : hidden + deltaTime;
            if (isSeen)
                return held!.Value;
            return hidden < HiddenSeconds ? current : 0f;
        }
    }
}
