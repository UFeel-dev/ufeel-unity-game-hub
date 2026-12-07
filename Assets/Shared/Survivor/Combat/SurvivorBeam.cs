using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorBeam : SurvivorEntity
    {
        private const float Lifetime = 0.22f;
        private const float BeamWidth = 4f;
        private const float GlowWidth = 12f;
        private const float GlowAlpha = 0.3f;
        private const float JagSpacing = 24f;
        private const float JagAmplitude = 10f;

        private readonly List<Vector2> points = new();
        private Rgba color;
        private float timeLeft = Lifetime;

        public static void Spawn(SurvivorSpellContext context, IReadOnlyList<Vector2> globalPoints, Rgba color, bool jagged)
        {
            SurvivorBeam beam = new() { color = color };
            SurvivorRandom random = context.World.Random;
            Vector2 origin = globalPoints[0];
            for (int i = 0; i < globalPoints.Count; i++)
            {
                if (jagged && i > 0)
                    beam.AddJaggedSegment(globalPoints[i - 1] - origin, globalPoints[i] - origin, random);

                beam.points.Add(globalPoints[i] - origin);
            }

            context.Spawn(beam, origin);
        }

        public override void Tick(float deltaTime)
        {
            timeLeft -= deltaTime;
            Modulate = new Rgba(1f, 1f, 1f, Math.Clamp(timeLeft / Lifetime, 0f, 1f));
            if (timeLeft <= 0f)
                Remove();
        }

        public override void Draw(ISurvivorCanvas canvas)
        {
            Vector2[] line = points.ToArray();
            canvas.Polyline(line, new Rgba(color, GlowAlpha), GlowWidth, true);
            canvas.Polyline(line, color, BeamWidth, true);
        }

        private void AddJaggedSegment(Vector2 from, Vector2 to, SurvivorRandom random)
        {
            Vector2 segment = to - from;
            int steps = Math.Max(1, SurvivorMath.FloorToInt(segment.Length() / JagSpacing));
            Vector2 normal = segment.Orthogonal().Normalized();
            for (int step = 1; step < steps; step++)
                points.Add(from + (segment * step / steps) + (normal * random.Range(-JagAmplitude, JagAmplitude)));
        }
    }
}
