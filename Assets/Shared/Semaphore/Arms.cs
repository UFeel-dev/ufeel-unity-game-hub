using UFeel;

namespace GameHub.Semaphore
{
    public readonly struct Arms
    {
        public Arms(float left, float right)
        {
            Left = left;
            Right = right;
        }

        public float Left { get; }

        public float Right { get; }

        public static Arms From(Body body) => new(Angle(body.LeftArm), Angle(body.RightArm));

        public static bool Hidden(Body body) => !IsVisible(body.LeftArm) || !IsVisible(body.RightArm);

        private static float Angle(BodyArm arm) => IsVisible(arm) ? arm.Angle : 0f;

        private static bool IsVisible(BodyArm arm) => arm.Visibility >= 0.5f;
    }
}
