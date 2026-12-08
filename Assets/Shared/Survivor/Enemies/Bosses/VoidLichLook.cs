using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class VoidLichLook : SurvivorBossLook
    {
        private const int Tatters = 9;
        private const int Runes = 8;

        private static readonly Rgba Robe = new(0.12f, 0.06f, 0.2f);
        private static readonly Rgba RobeEdge = new(0.28f, 0.12f, 0.42f);
        private static readonly Rgba Void = new(0.55f, 0.25f, 1f);
        private static readonly Rgba Wrath = new(1f, 0.2f, 0.55f);
        private static readonly Rgba Bone = new(0.86f, 0.84f, 0.76f);
        private static readonly Rgba SoulLight = new(0.6f, 1f, 1f);

        public bool Ghost { get; set; }

        protected override void Paint()
        {
            float alpha = Ghost ? 0.6f : 1f;
            float bob = MathF.Sin(Time * 2f) * 5f;
            Rgba power = Void.Lerp(Wrath, Fury).WithAlpha(alpha);
            Vector2 lift = new(0f, bob);

            Ellipse(new Vector2(0f, 50f), new Vector2(44f - (bob * 0.8f), 12f), new Rgba(0f, 0f, 0f, 0.4f * alpha));
            Glow(lift, 105f + (16f * Phase), power.WithAlpha(0.55f * alpha));
            DrawRuneRing(76f, Time * 0.6f, power.WithAlpha(0.7f * alpha));
            if (Phase >= 1)
                DrawRuneRing(94f, -Time * 0.9f, Wrath.WithAlpha(0.55f * alpha));

            DrawRobe(lift, alpha, bob);
            DrawHands(lift, alpha, power);
            DrawFace(lift, alpha);
            DrawCrown(lift, alpha, power);
            if (!Ghost)
                DrawSouls(lift);
        }

        private void DrawRuneRing(float radius, float spin, Rgba color)
        {
            Canvas.Arc(Vector2.Zero, radius, 0f, SurvivorMath.Tau, 64, color.WithAlpha(color.A * 0.6f), 2f, true);
            for (int i = 0; i < Runes; i++)
            {
                float angle = spin + (SurvivorMath.Tau * i / Runes);
                Vector2 center = SurvivorMath.FromAngle(angle) * radius;
                Vector2 along = SurvivorMath.FromAngle(angle + (SurvivorMath.Pi * 0.5f)) * 6f;
                Vector2 outward = SurvivorMath.FromAngle(angle) * 6f;
                switch (i % 3)
                {
                    case 0:
                        Canvas.Polyline(new[] { center - along, center + outward, center + along, center - along }, color, 2f, true);
                        break;
                    case 1:
                        Canvas.Line(center - along, center + along, color, 2f, true);
                        Canvas.Line(center - outward, center + outward, color, 2f, true);
                        break;
                    default:
                        Canvas.Arc(center, 5f, 0f, SurvivorMath.Tau, 12, color, 2f, true);
                        Canvas.Circle(center, 1.8f, color);
                        break;
                }
            }
        }

        private void DrawRobe(Vector2 lift, float alpha, float bob)
        {
            Vector2[] robe = new Vector2[5 + Tatters];
            robe[0] = lift + new Vector2(0f, -58f);
            robe[1] = lift + new Vector2(18f, -40f);
            robe[2] = lift + new Vector2(32f, -18f);
            robe[3] = lift + new Vector2(38f, 10f);
            for (int i = 0; i < Tatters; i++)
            {
                float t = (float)i / (Tatters - 1);
                float x = SurvivorMath.Lerp(44f, -44f, t);
                float depth = i % 2 == 0 ? 48f : 34f;
                float sway = MathF.Sin((Time * 3f) + (i * 0.9f)) * 4f;
                robe[4 + i] = lift + new Vector2(x + sway, depth + (bob * 0.3f * (i % 2)));
            }

            robe[4 + Tatters] = lift + new Vector2(-38f, 10f);
            Vector2[] full = new Vector2[robe.Length + 2];
            robe.CopyTo(full, 0);
            full[^2] = lift + new Vector2(-32f, -18f);
            full[^1] = lift + new Vector2(-18f, -40f);
            Canvas.Polygon(full, Robe.WithAlpha(alpha));
            Vector2[] outline = new Vector2[full.Length + 1];
            full.CopyTo(outline, 0);
            outline[^1] = full[0];
            Canvas.Polyline(outline, RobeEdge.WithAlpha(alpha), 2f, true);
            Canvas.Line(lift + new Vector2(0f, -10f), lift + new Vector2(0f, 40f), RobeEdge.WithAlpha(0.7f * alpha), 2f, true);
        }

        private void DrawFace(Vector2 lift, float alpha)
        {
            Ellipse(lift + new Vector2(0f, -26f), new Vector2(17f, 20f), new Rgba(0.01f, 0f, 0.03f, alpha));
            Vector2 look = Gaze * 2f;
            Vector2[] skull =
            {
                lift + look + new Vector2(-10f, -34f),
                lift + look + new Vector2(10f, -34f),
                lift + look + new Vector2(12f, -24f),
                lift + look + new Vector2(6f, -14f),
                lift + look + new Vector2(-6f, -14f),
                lift + look + new Vector2(-12f, -24f),
            };
            Canvas.Polygon(skull, Bone.WithAlpha(alpha));
            Rgba eyes = SoulLight.Lerp(Wrath, Fury).WithAlpha(alpha);
            Eye(lift + look + new Vector2(-5f, -26f), 4.5f, 2f, eyes);
            Eye(lift + look + new Vector2(5f, -26f), 4.5f, -2f, eyes);
            for (int i = -2; i <= 2; i++)
                Canvas.Line(lift + look + new Vector2(i * 2.4f, -17f), lift + look + new Vector2(i * 2.4f, -14f), new Rgba(0.05f, 0.02f, 0.08f, alpha), 1.2f);
        }

        private void DrawCrown(Vector2 lift, float alpha, Rgba power)
        {
            Vector2 center = lift + new Vector2(0f, -60f);
            for (int i = -2; i <= 2; i++)
            {
                float height = 20f - (Math.Abs(i) * 5.5f);
                Vector2 root = center + new Vector2(i * 7f, 4f);
                Canvas.Polygon(new[] { root + new Vector2(-4f, 0f), root + new Vector2(i * 2f, -height), root + new Vector2(4f, 0f) }, new Rgba(0.7f, 0.6f, 0.3f, alpha));
            }

            Canvas.Circle(center + new Vector2(0f, -1f), 3f, power);
        }

        private void DrawHands(Vector2 lift, float alpha, Rgba power)
        {
            float reach = MathF.Sin(Time * 1.5f) * 3f;
            for (int sign = -1; sign <= 1; sign += 2)
            {
                Vector2 palm = lift + new Vector2(sign * (46f + reach), 4f);
                for (int f = -1; f <= 1; f++)
                    Canvas.Line(palm, palm + new Vector2(sign * 9f, (f * 6f) - 4f), Bone.WithAlpha(alpha), 2f, true);

                Canvas.Line(palm, lift + new Vector2(sign * 30f, -14f), Bone.WithAlpha(alpha), 3f, true);
            }

            Vector2 orb = lift + new Vector2(58f + reach, -6f);
            float pulse = 0.5f + (0.5f * MathF.Sin(Time * 4f));
            Glow(orb, 20f + (6f * pulse), power);
            Canvas.Circle(orb, 6f + pulse, power.Lightened(0.4f));
        }

        private void DrawSouls(Vector2 lift)
        {
            int count = 3 + (2 * Phase);
            for (int i = 0; i < count; i++)
            {
                float angle = (Time * 1.4f) + (SurvivorMath.Tau * i / count);
                Vector2 position = lift + (SurvivorMath.FromAngle(angle) * 62f);
                for (int trail = 4; trail >= 0; trail--)
                {
                    Vector2 behind = lift + (SurvivorMath.FromAngle(angle - (trail * 0.08f)) * 62f);
                    Canvas.Circle(behind, 4f - (trail * 0.6f), SoulLight.WithAlpha(0.6f - (trail * 0.11f)));
                }

                Canvas.Circle(position, 2f, Rgba.White);
            }
        }
    }
}
