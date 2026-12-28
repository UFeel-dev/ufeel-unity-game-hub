using System;
using System.Collections.Generic;

namespace GameHub.EscapeRoom
{
    public sealed class EscapeRun
    {
        private readonly List<float> splits = new();
        private float started;
        private float last;

        public IReadOnlyList<float> Splits => splits;

        public float Total => last - started;

        public void Start(float now)
        {
            splits.Clear();
            started = now;
            last = now;
        }

        public void Complete(float now)
        {
            splits.Add(Math.Max(0f, now - last));
            last = now;
        }

        public int Slowest()
        {
            int slowest = -1;
            for (int i = 0; i < splits.Count; i++)
            {
                if (slowest < 0 || splits[i] > splits[slowest])
                    slowest = i;
            }

            return slowest;
        }

        public static string Clock(float seconds)
        {
            int whole = (int)MathF.Floor(Math.Max(0f, seconds));
            return FormattableString.Invariant($"{whole / 60}:{whole % 60:00}");
        }
    }
}
