namespace GameHub.Common
{
    public sealed class HandListScroll
    {
        public const float StepSeconds = 0.35f;

        private float timer = StepSeconds;

        public int Tick(float deltaTime, bool above, bool below)
        {
            if (!HandControl.IsAwake || above == below)
            {
                timer = StepSeconds;
                return 0;
            }

            timer -= deltaTime;
            if (timer > 0f)
                return 0;

            timer = StepSeconds;
            return above ? -1 : 1;
        }
    }
}
