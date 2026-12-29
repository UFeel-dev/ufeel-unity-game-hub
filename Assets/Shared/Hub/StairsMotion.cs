using System;
using System.Collections.Generic;

namespace GameHub.Hub
{
    public sealed class StairsMotion
    {
        private const float StepSeconds = 0.35f;
        private const float StepStagger = 0.05f;
        private const float SinkMargin = 0.05f;
        private const float CarryTolerance = 0.1f;
        private const float AlmostRaised = 0.999f;

        private readonly IReadOnlyList<(float Raised, float Height)> steps;
        private readonly float totalSeconds;
        private float progress;
        private float target;

        public StairsMotion(IReadOnlyList<(float Raised, float Height)> steps)
        {
            this.steps = steps;
            totalSeconds = StepSeconds + (StepStagger * Math.Max(0, steps.Count - 1));
        }

        public bool IsHidden => progress <= 0f;

        public bool IsRaised => progress >= 1f && target >= 1f;

        public static float Lift(in StairsBox rider, IReadOnlyList<StairsBox> steps, IReadOnlyList<float> previousTops)
        {
            float foot = rider.Min.Y;
            float lift = 0f;
            for (int i = 0; i < steps.Count; i++)
            {
                if (steps[i].IsUnder(rider) && foot >= previousTops[i] - CarryTolerance)
                    lift = MathF.Max(lift, steps[i].Max.Y - foot);
            }

            return lift;
        }

        public void Rise() => target = 1f;

        public void Place()
        {
            target = 1f;
            progress = AlmostRaised;
        }

        public void Sink() => target = 0f;

        public bool Tick(float deltaTime)
        {
            if (progress == target)
                return false;

            float step = deltaTime / totalSeconds;
            progress = target > progress ? MathF.Min(target, progress + step) : MathF.Max(target, progress - step);
            return true;
        }

        public bool IsShown(int step) => Weight(step) > 0f;

        public float HeightOf(int step)
        {
            (float raised, float height) = steps[step];
            return raised - ((height + SinkMargin) * (1f - Weight(step)));
        }

        private float Weight(int step)
        {
            float t = Math.Clamp(((progress * totalSeconds) - (step * StepStagger)) / StepSeconds, 0f, 1f);
            return t * t * (3f - (2f * t));
        }
    }
}
