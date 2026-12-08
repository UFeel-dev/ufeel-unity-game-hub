using System;

namespace GameHub.Survivor
{
    public sealed class SurvivorCombo
    {
        public const float WindowSeconds = 2.5f;

        private const int MaximumBonusCount = 50;
        private const float CountPerExtraMultiplier = 25f;

        private static readonly int[] Milestones = { 10, 25, 50, 100, 200 };

        private float timeLeft;

        public int Count { get; private set; }

        public float TimeLeftRatio => timeLeft / WindowSeconds;

        public float ScoreMultiplier => 1f + (Math.Min(Count, MaximumBonusCount) / CountPerExtraMultiplier);

        public bool RegisterKill()
        {
            Count++;
            timeLeft = WindowSeconds;
            return Array.IndexOf(Milestones, Count) >= 0;
        }

        public void Tick(float deltaTime)
        {
            if (Count == 0)
                return;

            timeLeft -= deltaTime;
            if (timeLeft <= 0f)
                Reset();
        }

        public void Reset()
        {
            Count = 0;
            timeLeft = 0f;
        }
    }
}
