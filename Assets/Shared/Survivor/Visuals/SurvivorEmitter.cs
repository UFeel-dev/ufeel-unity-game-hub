using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public enum SurvivorEmissionShape
    {
        Point,
        Disk,
        Ring,
    }

    public sealed class SurvivorEmitter
    {
        public int Amount { get; set; } = 8;

        public float Lifetime { get; set; } = 1f;

        public bool OneShot { get; set; }

        public bool Additive { get; set; } = true;

        public SurvivorEmissionShape EmissionShape { get; set; }

        public float EmissionRadius { get; set; } = 1f;

        public Vector2 Direction { get; set; } = new(1f, 0f);

        public float SpreadDegrees { get; set; } = 45f;

        public Vector2 Gravity { get; set; }

        public float VelocityMin { get; set; }

        public float VelocityMax { get; set; }

        public float DampingMin { get; set; }

        public float DampingMax { get; set; }

        public float RadialAccelMin { get; set; }

        public float RadialAccelMax { get; set; }

        public float TangentialAccelMin { get; set; }

        public float TangentialAccelMax { get; set; }

        public float ScaleMin { get; set; } = 1f;

        public float ScaleMax { get; set; } = 1f;

        public Rgba Color { get; set; } = Rgba.White;

        public IReadOnlyList<float> RampOffsets { get; set; } = Array.Empty<float>();

        public IReadOnlyList<Rgba> RampColors { get; set; } = Array.Empty<Rgba>();

        public Rgba ColorAt(float progress)
        {
            IReadOnlyList<float> offsets = RampOffsets;
            if (offsets.Count == 0)
                return Color;

            if (progress <= offsets[0])
                return Color * RampColors[0];

            for (int i = 1; i < offsets.Count; i++)
            {
                if (progress <= offsets[i])
                {
                    float weight = (progress - offsets[i - 1]) / Math.Max(1e-6f, offsets[i] - offsets[i - 1]);
                    return Color * RampColors[i - 1].Lerp(RampColors[i], weight);
                }
            }

            return Color * RampColors[offsets.Count - 1];
        }
    }
}
