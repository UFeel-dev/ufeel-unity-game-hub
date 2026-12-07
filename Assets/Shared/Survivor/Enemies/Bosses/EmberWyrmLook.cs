using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class EmberWyrmLook : SurvivorBossLook
    {
        private const int SegmentCount = 9;
        private const float SegmentSpacing = 17f;
        private const float NeckOffset = 22f;

        private static readonly Rgba Scales = new(0.42f, 0.08f, 0.05f);
        private static readonly Rgba ScalesDark = new(0.22f, 0.04f, 0.03f);
        private static readonly Rgba Membrane = new(0.3f, 0.05f, 0.04f, 0.95f);
        private static readonly Rgba Ember = new(1f, 0.5f, 0.12f);
        private static readonly Rgba WhiteHot = new(1f, 0.92f, 0.6f);
        private static readonly Rgba Horn = new(0.12f, 0.08f, 0.07f);

        private readonly Vector2[] segments = new Vector2[SegmentCount];
        private bool seeded;

        protected override void Animate(float deltaTime)
        {
            Vector2 forward = SurvivorMath.FromAngle(Owner.Rotation + Rotation);
            Vector2 previous = Owner.Position - (forward * NeckOffset);
            if (!seeded)
            {
                for (int i = 0; i < SegmentCount; i++)
                    segments[i] = previous - (forward * SegmentSpacing * (i + 1));

                seeded = true;
            }

            for (int i = 0; i < SegmentCount; i++)
            {
                Vector2 offset = segments[i] - previous;
                if (offset.LengthSquared() > SegmentSpacing * SegmentSpacing)
                    segments[i] = previous + (offset.Normalized() * SegmentSpacing);

                previous = segments[i];
            }
        }

        protected override void Paint()
        {
            float flicker = 0.5f + (0.3f * MathF.Sin(Time * 11f)) + (0.2f * MathF.Sin(Time * 17.3f));
            Rgba heat = Ember.Lerp(WhiteHot, Fury * 0.7f);

            Glow(Vector2.Zero, 115f + (16f * Phase), heat.WithAlpha(0.5f + (0.15f * flicker)));
            DrawTail(heat, flicker);
            float flap = 0.82f + (0.18f * MathF.Sin(Time * (5f + Phase)));
            DrawWing(-1f, flap, heat);
            DrawWing(1f, flap, heat);

            Ellipse(Vector2.Zero, new Vector2(40f, 27f), Scales);
            Ellipse(new Vector2(-2f, 0f), new Vector2(30f, 9f), heat.WithAlpha(0.55f + (0.35f * flicker)));
            for (int i = 0; i < 4; i++)
            {
                float x = 22f - (i * 13f);
                Vector2[] plate = { new(x + 7f, 0f), new(x - 3f, -8f), new(x - 9f, 0f), new(x - 3f, 8f) };
                Canvas.Polygon(plate, ScalesDark);
            }

            DrawHead(heat, flicker);
        }

        private void DrawTail(Rgba heat, float flicker)
        {
            for (int i = SegmentCount - 1; i >= 0; i--)
            {
                Vector2 position = ToLocal(segments[i]);
                Vector2 toward = (i == 0 ? new Vector2(-NeckOffset, 0f) : ToLocal(segments[i - 1])) - position;
                Vector2 along = toward.LengthSquared() > 0.01f ? toward.Normalized() : SurvivorMath.Right;
                float radius = SurvivorMath.Lerp(24f, 7f, (float)i / (SegmentCount - 1));
                Canvas.Circle(position, radius, i % 2 == 0 ? Scales : ScalesDark);
                Vector2 side = along.Orthogonal() * radius * 0.45f;
                Vector2[] spine = { position + (along * radius * 0.9f), position + side, position - (along * radius * 0.6f), position - side };
                Canvas.Polygon(spine, heat.WithAlpha(0.35f + (0.4f * flicker * (1f - ((float)i / SegmentCount)))));
            }

            Vector2 tip = ToLocal(segments[SegmentCount - 1]);
            Vector2 back = tip - ToLocal(segments[SegmentCount - 2]);
            Vector2 direction = back.LengthSquared() > 0.01f ? back.Normalized() : SurvivorMath.Left;
            Vector2 wide = direction.Orthogonal() * 12f;
            Canvas.Polygon(new[] { tip + wide, tip + (direction * 26f), tip - wide }, Horn);
        }

        private void DrawWing(float sign, float flap, Rgba heat)
        {
            Vector2 Point(float x, float y) => new(x, y * sign * (y > 20f ? flap : 1f));
            Vector2 shoulder = Point(10f, 16f);
            Vector2 elbow = Point(-2f, 66f);
            Vector2 tip = Point(-30f, 92f);
            Vector2 finger1 = Point(-46f, 70f);
            Vector2 finger2 = Point(-50f, 46f);
            Vector2 root = Point(-22f, 16f);
            Vector2[] membrane = { shoulder, elbow, tip, Point(-34f, 72f), finger1, Point(-42f, 52f), finger2, Point(-36f, 30f), root };
            Canvas.Polygon(membrane, Membrane);
            Canvas.Polyline(new[] { shoulder, elbow, tip }, Horn, 5f, true);
            Canvas.Line(elbow, finger1, Horn, 3f, true);
            Canvas.Line(elbow, finger2, Horn, 3f, true);
            Canvas.Polyline(new[] { tip, Point(-34f, 72f), finger1, Point(-42f, 52f), finger2 }, heat.WithAlpha(0.6f), 2f, true);
            Canvas.Polygon(new[] { elbow + Point(0f, -2f), elbow + new Vector2(10f, 0f), elbow + Point(2f, 12f) }, Horn);
        }

        private void DrawHead(Rgba heat, float flicker)
        {
            Vector2[] head = { new(26f, -15f), new(52f, -13f), new(74f, -5f), new(78f, 0f), new(74f, 5f), new(52f, 13f), new(26f, 15f) };
            Canvas.Polygon(head, Scales);
            Canvas.Polygon(new[] { new Vector2(44f, -9f), new Vector2(76f, -2f), new Vector2(76f, 2f), new Vector2(44f, 9f) }, ScalesDark);

            for (int sign = -1; sign <= 1; sign += 2)
            {
                Canvas.Polygon(new[] { new Vector2(46f, 10f * sign), new Vector2(38f, 14f * sign), new Vector2(10f, 40f * sign) }, Horn);
                Canvas.Polygon(new[] { new Vector2(36f, 13f * sign), new Vector2(30f, 15f * sign), new Vector2(14f, 26f * sign) }, Horn);
                Eye(new Vector2(58f, 8f * sign), 5f, -2.5f * sign, WhiteHot.Lerp(Ember, 0.3f));
            }

            Vector2 mouth = new(80f, 0f);
            Glow(mouth, 20f + (8f * flicker) + (6f * Phase), heat.WithAlpha(0.8f));
            if (Phase == 0)
                return;

            for (int i = 0; i < 3 + (Phase * 2); i++)
            {
                float t = SurvivorMath.PosMod((Time * 1.8f) + (i * 0.37f), 1f);
                Vector2 spark = mouth + new Vector2(t * 46f, MathF.Sin((i * 2.1f) + (Time * 6f)) * 10f * t);
                Canvas.Circle(spark, 4f * (1f - t), heat.WithAlpha(1f - t));
            }
        }
    }
}
