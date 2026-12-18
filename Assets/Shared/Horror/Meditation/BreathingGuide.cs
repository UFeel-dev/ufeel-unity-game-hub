using System;

namespace GameHub.Horror
{
    public sealed class BreathingGuide
    {
        public const float InhaleTime = 4f;
        public const float ExhaleTime = 6f;
        public const float CycleTime = InhaleTime + ExhaleTime;

        private float cycleTime;

        public bool IsInhaling => cycleTime < InhaleTime;

        public float Fill
        {
            get
            {
                float progress = IsInhaling ? cycleTime / InhaleTime : 1f - ((cycleTime - InhaleTime) / ExhaleTime);
                return 0.5f - (0.5f * MathF.Cos(progress * MathF.PI));
            }
        }

        public int Breaths { get; private set; }

        public void Tick(float deltaTime)
        {
            cycleTime += deltaTime;
            while (cycleTime >= CycleTime)
            {
                cycleTime -= CycleTime;
                Breaths++;
            }
        }

        public void Restart()
        {
            cycleTime = 0f;
            Breaths = 0;
        }
    }
}
