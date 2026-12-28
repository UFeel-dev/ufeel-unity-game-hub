using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;
using UFeel;

namespace GameHub.Fireflies
{
    public sealed class PondScene
    {
        private const float Shore = 0.66f;
        private const float LanternWidth = 92f;
        private const float LanternHeight = 116f;
        private const float HandSize = 330f;
        private const float BurstSeconds = 0.7f;
        private const int BurstDots = 10;
        private const float CountPane = 42f;
        private const int CountSize = 32;
        private const float Tau = MathF.PI * 2f;

        private static readonly Rgba SkyTop = new(0.012f, 0.024f, 0.055f);
        private static readonly Rgba SkyLow = new(0.045f, 0.11f, 0.15f);
        private static readonly Rgba Hills = new(0.02f, 0.05f, 0.065f);
        private static readonly Rgba Trees = new(0.012f, 0.03f, 0.04f);
        private static readonly Rgba WaterFar = new(0.05f, 0.125f, 0.16f);
        private static readonly Rgba WaterNear = new(0.01f, 0.028f, 0.045f);
        private static readonly Rgba Moon = new(0.86f, 0.89f, 0.86f);
        private static readonly Rgba Wood = new(0.05f, 0.045f, 0.045f);
        private static readonly Rgba MothBody = new(0.62f, 0.58f, 0.54f);
        private static readonly Rgba MothWing = new(0.42f, 0.39f, 0.38f);

        private readonly List<(PondEvent Event, float Age)> bursts = new();
        private readonly UiMeshBatch? backdrop;
        private readonly Vector2 size;
        private float time;

        public PondScene(Vector2 size)
        {
            this.size = size;
            backdrop = UiMeshBatch.Record(new UiRect(Vector2.Zero, size), DrawBackdrop);
        }

        public static Rgba Color(FireflyKind kind) => kind switch
        {
            FireflyKind.Amber => new Rgba(1f, 0.76f, 0.3f),
            FireflyKind.Teal => new Rgba(0.3f, 0.86f, 0.82f),
            _ => new Rgba(1f, 0.5f, 0.62f),
        };

        public static void Sign(IUiCanvas canvas, FireflyKind kind, Vector2 center, float radius, Rgba color)
        {
            switch (kind)
            {
                case FireflyKind.Amber:
                    canvas.Circle(center, radius, color, antialiased: true);
                    break;
                case FireflyKind.Teal:
                    ReadOnlySpan<Vector2> diamond = stackalloc Vector2[]
                    {
                        center + new Vector2(0f, -radius * 1.25f),
                        center + new Vector2(radius * 1.25f, 0f),
                        center + new Vector2(0f, radius * 1.25f),
                        center + new Vector2(-radius * 1.25f, 0f),
                    };
                    canvas.Polygon(diamond, color);
                    break;
                default:
                    ReadOnlySpan<Vector2> triangle = stackalloc Vector2[]
                    {
                        center + new Vector2(0f, -radius * 1.25f),
                        center + new Vector2(radius * 1.2f, radius * 0.85f),
                        center + new Vector2(-radius * 1.2f, radius * 0.85f),
                    };
                    canvas.Polygon(triangle, color);
                    break;
            }
        }

        public static void DrawFirefly(IUiCanvas canvas, FireflyKind kind, Vector2 center, float pulse)
        {
            Rgba color = Color(kind);
            canvas.Glow(center, 46f + (18f * pulse), color.WithAlpha(0.35f + (0.3f * pulse)));
            Sign(canvas, kind, center, 11f, color.Lightened(0.35f));
        }

        public static void DrawMoth(IUiCanvas canvas, Vector2 center, float flap, float scale = 1f)
        {
            float spread = (0.55f + (0.45f * MathF.Abs(flap))) * scale;
            DrawWing(canvas, center, -spread, scale);
            DrawWing(canvas, center, spread, scale);
            canvas.Line(center + new Vector2(0f, -14f * scale), center + new Vector2(0f, 18f * scale), MothBody, 8f * scale, true);
        }

        private static void DrawWing(IUiCanvas canvas, Vector2 center, float spread, float scale)
        {
            ReadOnlySpan<Vector2> upper = stackalloc Vector2[]
            {
                center + new Vector2(0f, -4f * scale),
                center + new Vector2(44f * spread, -30f * scale),
                center + new Vector2(38f * spread, 4f * scale),
            };
            ReadOnlySpan<Vector2> lower = stackalloc Vector2[]
            {
                center + new Vector2(0f, 2f * scale),
                center + new Vector2(32f * spread, 6f * scale),
                center + new Vector2(20f * spread, 28f * scale),
            };
            canvas.Polygon(upper, MothWing);
            canvas.Polygon(lower, MothWing.Darkened(0.2f));
        }

        public void Tick(float deltaTime, IReadOnlyList<PondEvent> events)
        {
            time += deltaTime;
            for (int i = bursts.Count - 1; i >= 0; i--)
            {
                bursts[i] = (bursts[i].Event, bursts[i].Age + deltaTime);
                if (bursts[i].Age > BurstSeconds)
                    bursts.RemoveAt(i);
            }

            foreach (PondEvent happened in events)
            {
                if (happened.Kind is PondEventKind.Home or PondEventKind.Refused or PondEventKind.MothChased)
                    bursts.Add((happened, 0f));
            }
        }

        public void DrawBackground(IUiCanvas canvas)
        {
            if (backdrop != null)
                canvas.Mesh(backdrop);

            float top = size.Y * Shore;
            for (int i = 0; i < 7; i++)
            {
                float depth = (i + 1f) / 8f;
                float y = top + ((size.Y - top) * depth * depth);
                float width = 60f + (160f * depth);
                float x = (size.X * 0.73f) + (MathF.Sin((time * 0.6f) + (i * 1.9f)) * 30f * (0.3f + depth));
                canvas.Line(new Vector2(x - (width / 2f), y), new Vector2(x + (width / 2f), y), Moon.WithAlpha(0.13f - (0.09f * depth)), 3f + (3f * depth), true);
            }
        }

        public void Draw(IUiCanvas canvas, Pond pond, IReadOnlyList<PlayerHand> hands)
        {
            foreach (Lantern lantern in pond.Lanterns)
                DrawLantern(canvas, pond, lantern, hands);

            foreach (PlayerHand hand in hands)
            {
                if (hand.Tracked is { } tracked)
                    DrawHand(canvas, hand, tracked);
            }

            foreach (Firefly firefly in pond.Fireflies)
                DrawFirefly(canvas, firefly.Kind, firefly.Position, 0.5f + (0.5f * MathF.Sin((time * 3f) + (firefly.Phase * 5f))));

            foreach (Moth moth in pond.Moths)
                DrawMoth(canvas, moth.Position, MathF.Sin(time * (moth.IsSettled ? 3f : 22f)));

            foreach (PlayerHand hand in hands)
                DrawPointer(canvas, pond, hand);

            foreach ((PondEvent happened, float age) in bursts)
                DrawBurst(canvas, happened, age / BurstSeconds);
        }

        private static void DrawHand(IUiCanvas canvas, PlayerHand hand, Hand tracked)
        {
            HandPoint wrist = tracked.Landmarks[HandLandmark.Wrist];
            HandPoint middle = tracked.Landmarks[HandLandmark.MiddleBase];
            float palm = MathF.Max(0.02f, Vector2.Distance(new Vector2(wrist.X, wrist.Y * 0.75f), new Vector2(middle.X, middle.Y * 0.75f)));
            float width = HandSize / 2.4f / palm;
            HandPoint thumb = tracked.Landmarks[HandLandmark.ThumbTip];
            HandPoint index = tracked.Landmarks[HandLandmark.IndexTip];
            float centerX = 1f - ((thumb.X + index.X) / 2f);
            float centerY = (thumb.Y + index.Y) / 2f;
            Vector2 viewSize = new(width, width * 0.75f);
            UiRect view = new(hand.Position - (new Vector2(centerX, centerY) * viewSize), viewSize);
            HandDrawing.Bones(canvas, tracked, view, Moon.WithAlpha(0.2f), 9f);
        }

        private static void DrawPointer(IUiCanvas canvas, Pond pond, PlayerHand hand)
        {
            Firefly? target = hand.IsPinching ? null : pond.Nearest(hand.Position);
            if (target != null)
                canvas.Circle(target.Position, 32f, UiPalette.Text.WithAlpha(0.85f), false, 2f, true);

            Firefly? carried = pond.Carried(hand.Id);
            Rgba color = carried == null ? UiPalette.Text : Color(carried.Kind);
            HandDrawing.Ring(canvas, hand.Position, hand.PinchStrength, hand.IsPinching && carried == null, color);
        }

        private static void DrawBurst(IUiCanvas canvas, PondEvent happened, float progress)
        {
            Rgba color = happened.Kind switch
            {
                PondEventKind.Home => Color(happened.Firefly!.Value).Lightened(0.3f),
                PondEventKind.Refused => UiPalette.Danger,
                _ => MothBody,
            };
            float radius = 40f + (110f * (1f - ((1f - progress) * (1f - progress))));
            for (int i = 0; i < BurstDots; i++)
            {
                float angle = i * Tau / BurstDots;
                Vector2 dot = happened.Position + (new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * radius);
                canvas.Circle(dot, 7f * (1f - progress), color.WithAlpha(1f - progress), antialiased: true);
            }
        }

        private void DrawLantern(IUiCanvas canvas, Pond pond, Lantern lantern, IReadOnlyList<PlayerHand> hands)
        {
            Rgba color = Color(lantern.Kind);
            Vector2 center = lantern.Position;
            float light = lantern.Light;
            bool wanted = false;
            foreach (PlayerHand hand in hands)
                wanted |= pond.Carried(hand.Id)?.Kind == lantern.Kind && !lantern.IsDark;

            canvas.Line(center + new Vector2(0f, LanternHeight / 2f), new Vector2(center.X, size.Y), Wood, 12f, true);
            canvas.Glow(center, 230f, color.WithAlpha(0.42f * light));
            if (wanted)
                canvas.Circle(center, Pond.LanternRadius * 0.7f, color, false, 3f, true);

            UiRect body = new(center.X - (LanternWidth / 2f), center.Y - (LanternHeight / 2f), LanternWidth, LanternHeight);
            canvas.Rect(body.Grow(6f), Wood);
            canvas.Rect(body, new Rgba(0.09f, 0.09f, 0.1f).Lerp(color.Darkened(0.25f), light * 0.85f));
            canvas.Rect(new UiRect(body.X - 14f, body.Y - 16f, LanternWidth + 28f, 14f), Wood);
            float sill = body.End.Y - CountPane;
            Rgba frame = Wood.WithAlpha(0.55f);
            canvas.Line(new Vector2(center.X, body.Y), new Vector2(center.X, sill), frame, 3f);
            canvas.Line(new Vector2(body.X, sill), new Vector2(body.End.X, sill), frame, 3f);
            Rgba sign = lantern.IsDark ? UiPalette.TextFaint : UiPalette.Backdrop;
            Sign(canvas, lantern.Kind, center + new Vector2(0f, -16f), 17f, sign);

            string count = lantern.Fireflies.ToString(System.Globalization.CultureInfo.InvariantCulture);
            float width = canvas.MeasureText(count, CountSize).X;
            canvas.Text(new Vector2(center.X - (width / 2f), body.End.Y - 10f), count, CountSize, sign);
        }

        private void DrawBackdrop(IUiCanvas canvas)
        {
            float shore = size.Y * Shore;
            Quad(canvas, 0f, shore, SkyTop, SkyLow);
            Quad(canvas, shore, size.Y, WaterFar, WaterNear);

            Random random = new(4);
            for (int i = 0; i < 90; i++)
            {
                Vector2 star = new((float)random.NextDouble() * size.X, (float)random.NextDouble() * shore * 0.7f);
                canvas.Circle(star, 0.8f + (1.2f * (float)random.NextDouble()), Moon.WithAlpha(0.15f + (0.4f * (float)random.NextDouble())), antialiased: true);
            }

            canvas.Circle(new Vector2(size.X * 0.73f, size.Y * 0.17f), 46f, Moon, antialiased: true);
            Ridge(canvas, shore, 120f, 3, 0.9f, Hills);
            TreeLine(canvas, random, shore);
            Reeds(canvas, random, 0f, 260f);
            Reeds(canvas, random, size.X - 260f, 260f);
        }

        private void Quad(IUiCanvas canvas, float top, float bottom, Rgba above, Rgba below)
        {
            ReadOnlySpan<Vector2> corners = stackalloc Vector2[] { new(0f, top), new(size.X, top), new(size.X, bottom), new(0f, bottom) };
            ReadOnlySpan<Rgba> shades = stackalloc Rgba[] { above, above, below, below };
            canvas.Polygon(corners, shades);
        }

        private void Ridge(IUiCanvas canvas, float shore, float height, int waves, float phase, Rgba color)
        {
            const int steps = 48;
            Vector2[] outline = new Vector2[steps + 3];
            for (int i = 0; i <= steps; i++)
            {
                float along = i / (float)steps;
                float wave = 0.55f + (0.3f * MathF.Sin((along * waves * Tau) + phase)) + (0.15f * MathF.Sin((along * waves * 2.3f * Tau) + phase));
                outline[i] = new Vector2(along * size.X, shore - (height * wave));
            }

            outline[steps + 1] = new Vector2(size.X, shore);
            outline[steps + 2] = new Vector2(0f, shore);
            canvas.Polygon(outline, color);
        }

        private void TreeLine(IUiCanvas canvas, Random random, float shore)
        {
            Span<Vector2> tree = stackalloc Vector2[3];
            for (float x = -20f; x < size.X + 20f; x += 24f + (18f * (float)random.NextDouble()))
            {
                float edge = MathF.Abs((x / size.X * 2f) - 1f);
                float height = 24f + (110f * edge * edge) + (34f * (float)random.NextDouble());
                tree[0] = new Vector2(x, shore - height);
                tree[1] = new Vector2(x + 26f, shore + 2f);
                tree[2] = new Vector2(x - 26f, shore + 2f);
                canvas.Polygon(tree, Trees);
            }
        }

        private void Reeds(IUiCanvas canvas, Random random, float left, float width)
        {
            for (int i = 0; i < 26; i++)
            {
                float x = left + ((float)random.NextDouble() * width);
                float height = 90f + (170f * (float)random.NextDouble());
                float lean = ((float)random.NextDouble() - 0.5f) * 50f;
                Vector2 tip = new(x + lean, size.Y - height);
                canvas.Line(new Vector2(x, size.Y), tip, Trees, 5f, true);
                if (i % 3 == 0)
                    canvas.Line(tip, tip + new Vector2(lean * 0.12f, 34f), Wood.Lightened(0.06f), 13f, true);
            }
        }
    }
}
