using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class GroveWardenLook : SurvivorBossLook
    {
        private const int ThornCount = 18;
        private const float BodyRadius = 46f;

        private static readonly Rgba Bark = new(0.2f, 0.13f, 0.08f);
        private static readonly Rgba BarkLight = new(0.34f, 0.23f, 0.13f);
        private static readonly Rgba Moss = new(0.24f, 0.5f, 0.18f);
        private static readonly Rgba Blight = new(0.55f, 1f, 0.3f);
        private static readonly Rgba Rage = new(1f, 0.3f, 0.12f);
        private static readonly Rgba Hollow = new(0.04f, 0.03f, 0.02f);

        private static readonly Vector2[][] Cracks =
        {
            new Vector2[] { new(-6f, 18f), new(-14f, 26f), new(-12f, 36f), new(-20f, 42f) },
            new Vector2[] { new(10f, 16f), new(20f, 24f), new(26f, 22f), new(36f, 30f) },
            new Vector2[] { new(-22f, -4f), new(-32f, 0f), new(-38f, -8f) },
            new Vector2[] { new(24f, -2f), new(34f, 4f), new(40f, -2f) },
        };

        protected override void Paint()
        {
            Rgba energy = Blight.Lerp(Rage, Fury);
            float pulse = 0.5f + (0.5f * MathF.Sin(Time * (2.2f + Phase)));

            Ellipse(new Vector2(0f, 34f), new Vector2(72f, 24f), new Rgba(0f, 0f, 0f, 0.45f));
            Glow(Vector2.Zero, 110f + (12f * pulse) + (18f * Phase), energy.WithAlpha(0.6f));
            DrawThorns(energy);
            DrawAntlers(energy, pulse);

            Canvas.Polygon(Blob(Vector2.Zero, BodyRadius, 14, 0.1f, 1.7f), Bark);
            Canvas.Polygon(Blob(new Vector2(0f, -2f), BodyRadius - 8f, 14, 0.12f, 4.1f), BarkLight);
            Canvas.Circle(new Vector2(-26f, 20f), 9f, Moss);
            Canvas.Circle(new Vector2(28f, 16f), 7f, Moss);
            Canvas.Circle(new Vector2(-30f, -16f), 6f, Moss);

            Rgba crack = energy.WithAlpha(0.35f + (0.55f * pulse * (0.4f + (0.6f * Fury))));
            foreach (Vector2[] line in Cracks)
                Canvas.Polyline(line, crack, 3f, true);

            Canvas.Polygon(Blob(new Vector2(0f, -4f), 24f, 10, 0.08f, 2.3f), Hollow);
            Vector2 look = Gaze * 3f;
            Rgba eyes = new Rgba(1f, 0.95f, 0.4f).Lerp(Rage, Fury);
            Eye(new Vector2(-10f, -10f) + look, 7f, 3f, eyes);
            Eye(new Vector2(10f, -10f) + look, 7f, -3f, eyes);
            DrawMaw(energy, pulse, look);
        }

        private void DrawThorns(Rgba energy)
        {
            float spin = Time * 0.2f;
            for (int i = 0; i < ThornCount; i++)
            {
                Vector2 direction = SurvivorMath.FromAngle(spin + (SurvivorMath.Tau * i / ThornCount));
                Vector2 side = direction.Orthogonal() * 7f;
                float length = 18f + (9f * Phase) + (4f * MathF.Sin((Time * 3f) + i));
                Vector2 root = direction * (BodyRadius - 6f);
                Vector2 tip = direction * (BodyRadius + length);
                Canvas.Polygon(new[] { root + side, tip, root - side }, Bark);
                Canvas.Polygon(new[] { tip - (direction * 7f) + (side * 0.35f), tip, tip - (direction * 7f) - (side * 0.35f) }, energy);
            }
        }

        private void DrawAntlers(Rgba energy, float pulse)
        {
            float sway = MathF.Sin(Time * 1.3f) * 2f;
            for (int sign = -1; sign <= 1; sign += 2)
            {
                Vector2 Mirror(float x, float y) => new((x * sign) + (sway * sign * 0.3f), y);
                Vector2[] main = { Mirror(14f, -36f), Mirror(26f, -62f), Mirror(46f, -84f), Mirror(52f, -106f) };
                Canvas.Polyline(main, Bark, 9f, true);
                Canvas.Polyline(new[] { Mirror(26f, -62f), Mirror(10f, -86f), Mirror(14f, -100f) }, Bark, 6f, true);
                Canvas.Polyline(new[] { Mirror(42f, -80f), Mirror(64f, -88f), Mirror(76f, -100f) }, Bark, 5f, true);
                Canvas.Polyline(new[] { Mirror(34f, -70f), Mirror(52f, -62f) }, Bark, 4f, true);
                Rgba tip = energy.WithAlpha(0.5f + (0.5f * pulse));
                Canvas.Circle(Mirror(52f, -106f), 3.5f, tip);
                Canvas.Circle(Mirror(14f, -100f), 3f, tip);
                Canvas.Circle(Mirror(76f, -100f), 3f, tip);
            }
        }

        private void DrawMaw(Rgba energy, float pulse, Vector2 look)
        {
            Vector2 center = new Vector2(0f, 8f) + (look * 0.5f);
            float open = 5f + (3f * pulse) + (2f * Phase);
            Vector2[] maw =
            {
                center + new Vector2(-14f, -2f),
                center + new Vector2(-8f, 2f),
                center + new Vector2(-4f, -1f),
                center + new Vector2(0f, 3f),
                center + new Vector2(4f, -1f),
                center + new Vector2(8f, 2f),
                center + new Vector2(14f, -2f),
                center + new Vector2(6f, open + 4f),
                center + new Vector2(-6f, open + 4f),
            };
            Canvas.Polygon(maw, Hollow);
            Glow(center + new Vector2(0f, 4f), 14f, energy.WithAlpha(0.5f + (0.4f * pulse)));
        }
    }
}
