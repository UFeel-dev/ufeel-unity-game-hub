using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Car
{
    public sealed class CarPath
    {
        public const float Start = 2.6f;
        public const float HalfWidth = 0.8f;

        private const float EdgeWidth = 0.1f;
        private const float DashLength = 1.6f;
        private const float DashGap = 0.8f;
        private const float Step = 0.3f;
        private const float ChevronSpacing = 2.6f;
        private const float ChevronHalfWidth = 0.5f;
        private const float ChevronDepth = 1f;
        private const float ChevronWidth = 0.2f;
        private const float StopLineWidth = 0.24f;
        private const float ForwardLength = 14f;
        private const float ReverseLength = 9f;
        private const float MinStopLength = 1.2f;
        private const float MaxCurvature = 0.22f;
        private const float MinTurnSpeed = 5f;
        private const float FadeIn = 0.6f;
        private const float FadeOutShare = 0.25f;
        private const float Follow = 8f;

        private readonly List<CarPathStroke> strokes = new();
        private float length = MinStopLength;
        private float travel;

        public IReadOnlyList<CarPathStroke> Strokes => strokes;

        public Rgba Color { get; private set; } = UiPalette.Warning;

        public float Length => length;

        public float Curvature { get; private set; }

        public static Rgba StateColor(Gear gear) => gear switch
        {
            Gear.Drive => UiPalette.Accent,
            Gear.Reverse => UiPalette.Danger,
            _ => UiPalette.Warning,
        };

        public static Vector2 Point(float distance, float offset, float curvature)
        {
            float heading = curvature * distance;
            Vector2 center = MathF.Abs(curvature) < 0.0001f
                ? new Vector2(curvature * distance * distance / 2f, distance)
                : new Vector2((1f - MathF.Cos(heading)) / curvature, MathF.Sin(heading) / curvature);
            return center + (new Vector2(MathF.Cos(heading), -MathF.Sin(heading)) * offset);
        }

        public void Update(Gear gear, Gear next, float nextProgress, float speed, float turnRate, float brakeStrength, float deltaTime)
        {
            travel += speed * deltaTime;
            float target = gear switch
            {
                Gear.Drive => ForwardLength,
                Gear.Reverse => ReverseLength,
                _ => MathF.Max(MinStopLength, MathF.Abs(speed) / MathF.Max(0.01f, brakeStrength)),
            };
            float follow = 1f - MathF.Exp(-Follow * deltaTime);
            length += (target - length) * follow;
            float bend = Math.Clamp(turnRate / MathF.Max(MathF.Abs(speed), MinTurnSpeed), -MaxCurvature, MaxCurvature);
            Curvature += (bend - Curvature) * follow;
            float blend = next == gear ? 0f : Math.Clamp(nextProgress, 0f, 1f);
            Color = StateColor(gear).Lerp(StateColor(next), blend);
            Build(gear);
        }

        private static float Wrap(float value, float period) => value - (MathF.Floor(value / period) * period);

        private void Build(Gear gear)
        {
            strokes.Clear();
            float end = Start + length;
            const float period = DashLength + DashGap;
            for (float dash = Start - Wrap(Start + travel, period); dash < end; dash += period)
            {
                float from = MathF.Max(dash, Start);
                float to = MathF.Min(dash + DashLength, end);
                if (to > from)
                {
                    Edge(from, to, -HalfWidth, gear);
                    Edge(from, to, HalfWidth, gear);
                }
            }

            if (gear == Gear.Stop)
            {
                const float edge = HalfWidth + (EdgeWidth / 2f);
                strokes.Add(new CarPathStroke(Point(end, -edge, Curvature), Point(end, edge, Curvature), StopLineWidth, 1f));
                return;
            }

            float direction = gear == Gear.Drive ? 1f : -1f;
            for (float chevron = Start - Wrap(Start + travel, ChevronSpacing); chevron < end; chevron += ChevronSpacing)
            {
                if (chevron - (ChevronDepth / 2f) < Start || chevron + (ChevronDepth / 2f) > end)
                    continue;

                float alpha = Alpha(chevron, gear);
                Vector2 tip = Point(chevron + (direction * ChevronDepth / 2f), 0f, Curvature);
                strokes.Add(new CarPathStroke(Point(chevron - (direction * ChevronDepth / 2f), -ChevronHalfWidth, Curvature), tip, ChevronWidth, alpha));
                strokes.Add(new CarPathStroke(tip, Point(chevron - (direction * ChevronDepth / 2f), ChevronHalfWidth, Curvature), ChevronWidth, alpha));
            }
        }

        private void Edge(float from, float to, float offset, Gear gear)
        {
            for (float a = from; a < to - 0.001f; a += Step)
            {
                float b = MathF.Min(a + Step, to);
                strokes.Add(new CarPathStroke(Point(a, offset, Curvature), Point(b, offset, Curvature), EdgeWidth, Alpha((a + b) / 2f, gear)));
            }
        }

        private float Alpha(float distance, Gear gear)
        {
            float alpha = Math.Clamp((distance - Start) / FadeIn, 0f, 1f);
            if (gear == Gear.Stop)
                return alpha;

            float fade = length * FadeOutShare;
            return alpha * Math.Clamp((Start + length - distance) / fade, 0f, 1f);
        }
    }
}
