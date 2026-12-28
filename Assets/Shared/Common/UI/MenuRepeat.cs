namespace GameHub.Common
{
    public sealed class MenuRepeat
    {
        private const float Delay = 0.4f;
        private const float Interval = 0.14f;

        private int held;
        private float timer;

        public int Step(int direction, float deltaTime)
        {
            if (direction == 0)
            {
                held = 0;
                return 0;
            }

            if (direction != held)
            {
                held = direction;
                timer = Delay;
                return direction;
            }

            timer -= deltaTime;
            if (timer > 0f)
                return 0;

            timer += Interval;
            return direction;
        }
    }
}
