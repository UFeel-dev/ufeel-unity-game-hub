using System;
using System.Collections.Generic;

namespace GameHub.Horror
{
    public sealed class ScareSelector
    {
        public const float Window = 12f;
        public const float PriorEffect = 0.3f;
        public const float LearningRate = 0.5f;
        public const float RepeatPenalty = 0.15f;
        public const float Exploration = 0.15f;

        private static readonly int KindCount = Enum.GetValues(typeof(ScareKind)).Length;

        private readonly Random random;
        private readonly ScareKind[] kinds;
        private readonly float[] effects = new float[KindCount];
        private readonly int[] uses = new int[KindCount];
        private readonly bool[] available = new bool[KindCount];

        private ScareKind? last;
        private float pendingStart;
        private float pendingPeak;
        private float pendingTime;

        public ScareSelector(Random random, IReadOnlyList<ScareKind> kinds)
        {
            if (kinds.Count == 0)
                throw new ArgumentException("needs at least one scare kind", nameof(kinds));

            this.random = random;
            this.kinds = new ScareKind[kinds.Count];
            for (int i = 0; i < kinds.Count; i++)
            {
                this.kinds[i] = kinds[i];
                available[(int)kinds[i]] = true;
            }
            for (int i = 0; i < KindCount; i++)
                effects[i] = PriorEffect;
        }

        public IReadOnlyList<ScareKind> Kinds => kinds;

        public ScareKind? Pending { get; private set; }

        public float Effect(ScareKind kind) => effects[(int)kind];

        public int Uses(ScareKind kind) => uses[(int)kind];

        public bool IsAvailable(ScareKind kind) => available[(int)kind];

        public void SetAvailable(ScareKind kind, bool isAvailable)
        {
            if (Array.IndexOf(kinds, kind) >= 0)
                available[(int)kind] = isAvailable;
        }

        public ScareKind? Choose()
        {
            List<ScareKind> open = new();
            List<ScareKind> untried = new();
            foreach (ScareKind kind in kinds)
            {
                if (!available[(int)kind])
                    continue;

                open.Add(kind);
                if (uses[(int)kind] == 0)
                    untried.Add(kind);
            }

            if (open.Count == 0)
                return null;

            if (untried.Count > 0)
                return untried[random.Next(untried.Count)];

            if (open.Count > 1 && random.NextDouble() < Exploration)
            {
                if (last is ScareKind previous)
                    open.Remove(previous);
                return open[random.Next(open.Count)];
            }

            ScareKind best = open[0];
            float bestScore = float.NegativeInfinity;
            foreach (ScareKind kind in open)
            {
                float score = effects[(int)kind] - (kind == last ? RepeatPenalty : 0f);
                if (score > bestScore)
                {
                    best = kind;
                    bestScore = score;
                }
            }

            return best;
        }

        public ScareResult? Fired(ScareKind kind, float arousal)
        {
            ScareResult? previous = Pending.HasValue ? Resolve() : null;
            Pending = kind;
            pendingStart = arousal;
            pendingPeak = arousal;
            pendingTime = 0f;
            uses[(int)kind]++;
            last = kind;
            return previous;
        }

        public ScareResult? Observe(float arousal, float deltaTime)
        {
            if (!Pending.HasValue)
                return null;

            pendingTime += deltaTime;
            pendingPeak = MathF.Max(pendingPeak, arousal);
            return pendingTime >= Window ? Resolve() : null;
        }

        private ScareResult Resolve()
        {
            ScareKind kind = Pending!.Value;
            float effect = HorrorMath.Clamp01(pendingPeak - pendingStart);
            effects[(int)kind] = HorrorMath.Lerp(effects[(int)kind], effect, LearningRate);
            Pending = null;
            return new ScareResult(kind, effect);
        }
    }
}
