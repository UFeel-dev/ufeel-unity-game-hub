using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Semaphore
{
    public sealed class HarbourScene
    {
        private const float Horizon = 0.42f;
        private const float TileWidth = 84f;
        private const float TileHeight = 96f;
        private const float TileGap = 10f;
        private const float TilesTop = 40f;
        private const float WordStaysSeconds = 1.2f;
        private const float BeamSeconds = 2.2f;
        private const float LateShare = 0.25f;
        private const int LetterSize = 62;
        private const int ScoreSize = 72;
        private const int ScoreLabelSize = 32;
        private const float Tau = MathF.PI * 2f;

        private static readonly Rgba SkyTop = new(0.13f, 0.25f, 0.36f);
        private static readonly Rgba SkyLow = new(0.93f, 0.74f, 0.58f);
        private static readonly Rgba SeaFar = new(0.62f, 0.62f, 0.6f);
        private static readonly Rgba SeaNear = new(0.06f, 0.18f, 0.26f);
        private static readonly Rgba Coast = new(0.44f, 0.5f, 0.55f);
        private static readonly Rgba Rock = new(0.15f, 0.19f, 0.23f);
        private static readonly Rgba RockLight = new(0.25f, 0.3f, 0.34f);
        private static readonly Rgba Foam = new(0.93f, 0.95f, 0.95f);
        private static readonly Rgba Plank = new(0.33f, 0.25f, 0.19f);
        private static readonly Rgba Tower = new(0.92f, 0.9f, 0.86f);
        private static readonly Rgba TowerBand = new(0.7f, 0.2f, 0.18f);
        private static readonly Rgba Lamp = new(1f, 0.88f, 0.55f);
        private static readonly Rgba Hull = new(0.12f, 0.2f, 0.27f);
        private static readonly Rgba HullLow = new(0.55f, 0.2f, 0.16f);
        private static readonly Rgba Buoy = new(0.96f, 0.48f, 0.2f);

        private readonly UiMeshBatch? backdrop;
        private readonly Vector2 size;
        private readonly Vector2 rocks;
        private readonly Vector2 lamp;
        private float time;
        private float beam;

        public HarbourScene(Vector2 size)
        {
            this.size = size;
            Chest = new Vector2(size.X / 2f, size.Y - 440f);
            rocks = new Vector2(size.X * 0.13f, size.Y * 0.68f);
            lamp = new Vector2(size.X * 0.87f, size.Y * 0.235f);
            backdrop = UiMeshBatch.Record(new UiRect(Vector2.Zero, size), DrawBackdrop);
        }

        public Vector2 Chest { get; }

        public static void LetterTile(IUiCanvas canvas, Vector2 center, char letter, bool sent, float hold, bool current)
        {
            Rgba accent = UiSkin.Current.Accent;
            UiRect tile = new(center.X - (TileWidth / 2f), center.Y - (TileHeight / 2f), TileWidth, TileHeight);
            canvas.Rect(tile, sent ? accent : UiPalette.Backdrop.WithAlpha(current ? 0.82f : 0.6f));
            if (!sent && hold > 0f)
                canvas.Rect(new UiRect(tile.X, tile.End.Y - (TileHeight * hold), TileWidth, TileHeight * hold), accent.WithAlpha(0.55f));
            if (current && !sent)
                canvas.Rect(tile, UiPalette.Text, false, 4f);

            string text = letter.ToString();
            float width = canvas.MeasureText(text, LetterSize).X;
            Rgba waiting = current ? UiPalette.Text : UiPalette.TextDim;
            canvas.Text(new Vector2(center.X - (width / 2f), center.Y + (LetterSize * 0.36f)), text, LetterSize, sent ? UiPalette.Backdrop : waiting);
        }

        public static void TimeBar(IUiCanvas canvas, UiRect bar, float left)
        {
            canvas.Rect(bar, UiPalette.Backdrop.WithAlpha(0.6f));
            canvas.Rect(new UiRect(bar.X, bar.Y, bar.Width * left, bar.Height), left < LateShare ? UiPalette.Danger : UiPalette.Text);
        }

        public static void Rocks(IUiCanvas canvas, Vector2 center, float scale)
        {
            canvas.PushTransform(center, 0f, new Vector2(scale, scale));
            ReadOnlySpan<Vector2> back = stackalloc Vector2[] { new(-190f, 20f), new(-150f, -70f), new(-96f, -150f), new(-50f, -96f), new(6f, -120f), new(60f, -30f), new(80f, 20f) };
            ReadOnlySpan<Vector2> front = stackalloc Vector2[] { new(-60f, 30f), new(-14f, -52f), new(34f, -30f), new(82f, -84f), new(130f, -12f), new(150f, 30f) };
            canvas.Polygon(back, Rock);
            canvas.Polygon(front, RockLight);
            canvas.Line(new Vector2(-200f, 24f), new Vector2(160f, 32f), Foam.WithAlpha(0.6f), 7f, true);
            canvas.PopTransform();
        }

        public static void DrawShip(IUiCanvas canvas, Vector2 waterline, float scale, float heading, float tilt = 0f, float smoke = 0f)
        {
            canvas.PushTransform(waterline, tilt, new Vector2(scale, scale));
            for (int i = 0; i < 4; i++)
            {
                float drift = (i + (smoke % 1f)) / 4f;
                Vector2 puff = new(heading * (-34f - (110f * drift)), -150f - (56f * drift));
                canvas.Circle(puff, 10f + (20f * drift), Foam.WithAlpha(0.4f * (1f - drift)), antialiased: true);
            }

            canvas.Line(new Vector2(heading * 66f, -40f), new Vector2(heading * 66f, -168f), Hull, 5f, true);
            ReadOnlySpan<Vector2> pennant = stackalloc Vector2[] { new(heading * 66f, -168f), new(heading * 14f, -154f), new(heading * 66f, -140f) };
            canvas.Polygon(pennant, UiSkin.Semaphore.Accent);
            canvas.Rect(new UiRect((heading * -34f) - 14f, -140f, 28f, 60f), HullLow);
            canvas.Rect(new UiRect((heading * -26f) - 50f, -96f, 100f, 60f), Tower);
            for (int i = 0; i < 3; i++)
                canvas.Circle(new Vector2((heading * -26f) - 30f + (30f * i), -70f), 9f, Hull, antialiased: true);

            ReadOnlySpan<Vector2> hull = stackalloc Vector2[] { new(heading * -122f, -44f), new(heading * 142f, -58f), new(heading * 112f, 2f), new(heading * -104f, 2f) };
            ReadOnlySpan<Vector2> keel = stackalloc Vector2[] { new(heading * -110f, -16f), new(heading * 121f, -16f), new(heading * 112f, 2f), new(heading * -104f, 2f) };
            canvas.Polygon(hull, Hull);
            canvas.Polygon(keel, HullLow);
            canvas.Line(new Vector2(-126f, 5f), new Vector2(132f, 5f), Foam.WithAlpha(0.65f), 7f, true);
            canvas.PopTransform();
        }

        public void Tick(float deltaTime, IReadOnlyList<HarbourEvent> events)
        {
            time += deltaTime;
            beam = MathF.Max(0f, beam - (deltaTime / BeamSeconds));
            foreach (HarbourEvent happened in events)
            {
                if (happened == HarbourEvent.ShipDocked)
                    beam = 1f;
            }
        }

        public void DrawHarbour(IUiCanvas canvas, IReadOnlyList<Ship> ships)
        {
            if (backdrop != null)
                canvas.Mesh(backdrop);

            DrawLight(canvas);
            DrawWaves(canvas);
            foreach (Ship ship in ships)
                DrawShip(canvas, ship);

            Rocks(canvas, rocks, 1.25f);
            DrawFog(canvas);
            DrawPier(canvas);
        }

        public void DrawSignaller(IUiCanvas canvas, Harbour harbour, Arms arms)
        {
            SignalDrawing.Sailor(canvas, Chest, arms);
            if (harbour.ShowsHint && !harbour.IsWaiting && harbour.Target is { } target)
                SignalDrawing.Target(canvas, Chest, target, harbour.Held, 0.9f);
        }

        public void DrawHud(IUiCanvas canvas, Harbour harbour)
        {
            foreach (Ship ship in harbour.Ships)
            {
                if (ship == harbour.Active || (harbour.Active == null && ship.StateAge < WordStaysSeconds))
                    DrawWord(canvas, ship, ship == harbour.Active ? harbour.Hold : 0f);
            }

            for (int i = 0; i < Harbour.MaxLosses; i++)
                DrawBuoy(canvas, new Vector2(74f + (i * 72f), 84f), i < Harbour.MaxLosses - harbour.Losses);

            string label = harbour.Docked == 1 ? "ship" : "ships";
            string count = harbour.Docked.ToString(CultureInfo.InvariantCulture);
            float labelLeft = size.X - 48f - canvas.MeasureText("ships", ScoreLabelSize).X;
            float countWidth = canvas.MeasureText(count, ScoreSize).X;
            canvas.Text(new Vector2(labelLeft, 108f), label, ScoreLabelSize, UiPalette.Text, 3, UiPalette.Backdrop);
            canvas.Text(new Vector2(labelLeft - 14f - countWidth, 108f), count, ScoreSize, UiPalette.Text, 6, UiPalette.Backdrop);
        }

        private static float Smooth(float value) => value * value * (3f - (2f * value));

        private static void DrawBuoy(IUiCanvas canvas, Vector2 center, bool isLeft)
        {
            if (!isLeft)
            {
                canvas.Circle(center, 20f, UiPalette.Backdrop.WithAlpha(0.45f), false, 13f, true);
                return;
            }

            canvas.Circle(center, 20f, UiPalette.Backdrop, false, 17f, true);
            canvas.Circle(center, 20f, Foam, false, 13f, true);
            for (int i = 0; i < 4; i++)
            {
                float start = (i * Tau / 4f) + 0.4f;
                canvas.Arc(center, 20f, start, start + 0.77f, 8, Buoy, 13f, true);
            }
        }

        private void DrawWord(IUiCanvas canvas, Ship ship, float hold)
        {
            float width = (ship.Word.Length * (TileWidth + TileGap)) - TileGap;
            float left = (size.X - width) / 2f;
            for (int i = 0; i < ship.Word.Length; i++)
            {
                Vector2 center = new(left + (i * (TileWidth + TileGap)) + (TileWidth / 2f), TilesTop + (TileHeight / 2f));
                bool current = i == ship.Sent && ship.State == ShipState.Sailing;
                LetterTile(canvas, center, ship.Word[i], i < ship.Sent, current ? hold : 0f, current);
            }

            TimeBar(canvas, new UiRect(left, TilesTop + TileHeight + 14f, width, 10f), ship.TimeLeft / ship.Patience);
        }

        private void DrawShip(IUiCanvas canvas, Ship ship)
        {
            float approach = ship.Approach;
            Vector2 start = new(size.X * 0.4f, (size.Y * Horizon) + 6f);
            Vector2 end = rocks + new Vector2(210f, 34f);
            Vector2 position = Vector2.Lerp(start, end, approach);
            float scale = 0.16f + (1.04f * approach);
            float bob = MathF.Sin(time * 1.7f) * scale;
            float leaving = Math.Clamp(ship.StateAge / Harbour.LeavingSeconds, 0f, 1f);
            switch (ship.State)
            {
                case ShipState.Docking:
                    Vector2 dock = new(size.X * 0.76f, size.Y * 0.6f);
                    float along = Smooth(leaving);
                    canvas.PushModulate(new Rgba(1f, 1f, 1f, Math.Clamp((1f - leaving) * 4f, 0f, 1f)));
                    DrawShip(canvas, Vector2.Lerp(position, dock, along), scale + ((0.6f - scale) * along), 1f, bob * 0.02f, time);
                    canvas.PopModulate();
                    break;
                case ShipState.Sinking:
                    float sunk = Math.Clamp(ship.StateAge / 1.8f, 0f, 1f);
                    canvas.PushModulate(new Rgba(1f, 1f, 1f, 1f - (sunk * sunk)));
                    DrawShip(canvas, position + new Vector2(0f, 70f * sunk * scale), scale, -1f, -0.5f * Smooth(sunk), time);
                    canvas.PopModulate();
                    break;
                default:
                    DrawShip(canvas, position + new Vector2(0f, bob * 3f), scale, -1f, bob * 0.02f, time);
                    break;
            }
        }

        private void DrawLight(IUiCanvas canvas)
        {
            canvas.Glow(lamp, 120f + (120f * beam), Lamp.WithAlpha(0.45f + (0.4f * beam)), false);
            if (beam <= 0f)
                return;

            float angle = MathF.PI + 0.35f - (0.7f * (1f - beam));
            Vector2 direction = new(MathF.Cos(angle), MathF.Sin(angle));
            Vector2 side = new Vector2(-direction.Y, direction.X) * 130f;
            Vector2 far = lamp + (direction * 1300f);
            Rgba near = Lamp.WithAlpha(0.5f * MathF.Min(1f, beam * 3f));
            Rgba gone = Lamp.WithAlpha(0f);
            ReadOnlySpan<Vector2> cone = stackalloc Vector2[] { lamp, far - side, far + side };
            ReadOnlySpan<Rgba> shades = stackalloc Rgba[] { near, gone, gone };
            canvas.Polygon(cone, shades);
        }

        private void DrawWaves(IUiCanvas canvas)
        {
            float top = size.Y * Horizon;
            for (int i = 0; i < 34; i++)
            {
                float depth = ((i * 0.382f) + 0.05f) % 1f;
                float y = top + 14f + ((size.Y - top) * depth * depth);
                float x = (((i * 0.618f) + (MathF.Sin((time * 0.35f) + i) * 0.012f)) % 1f) * size.X;
                float width = 26f + (120f * depth);
                canvas.Line(new Vector2(x - (width / 2f), y), new Vector2(x + (width / 2f), y), Foam.WithAlpha(0.1f + (0.1f * MathF.Sin((time * 0.8f) + (i * 2.1f)))), 2f + (3f * depth), true);
            }
        }

        private void DrawFog(IUiCanvas canvas)
        {
            float y = size.Y * Horizon;
            for (int i = 0; i < 5; i++)
            {
                float x = ((((i * 0.27f) + (time * 0.006f)) % 1.3f) - 0.15f) * size.X;
                canvas.Glow(new Vector2(x, y + (18f * i)), 260f, Foam.WithAlpha(0.13f), false);
            }
        }

        private void DrawPier(IUiCanvas canvas)
        {
            float top = Chest.Y + SignalDrawing.Feet - 16f;
            float center = size.X / 2f;
            ReadOnlySpan<Vector2> deck = stackalloc Vector2[] { new(center - 300f, top), new(center + 300f, top), new(center + 440f, size.Y), new(center - 440f, size.Y) };
            canvas.Polygon(deck, Plank);
            canvas.Line(new Vector2(center - 300f, top), new Vector2(center + 300f, top), Plank.Lightened(0.25f), 5f, true);
            for (int i = 1; i <= 3; i++)
            {
                float along = i / 4f;
                float reach = 300f + (140f * along);
                float y = top + ((size.Y - top) * along);
                canvas.Line(new Vector2(center - reach, y), new Vector2(center + reach, y), Plank.Darkened(0.35f), 4f, true);
            }
        }

        private void DrawBackdrop(IUiCanvas canvas)
        {
            float horizon = size.Y * Horizon;
            Gradient(canvas, 0f, horizon, SkyTop, SkyLow);
            Gradient(canvas, horizon, size.Y, SeaFar, SeaNear);
            canvas.Glow(new Vector2(size.X * 0.4f, horizon), 420f, SkyLow.Lightened(0.4f).WithAlpha(0.6f), false);
            Gradient(canvas, horizon, horizon + 60f, SeaFar, SeaFar.WithAlpha(0f));
            DrawCoast(canvas, horizon);
            DrawLighthouse(canvas);
        }

        private void DrawCoast(IUiCanvas canvas, float horizon)
        {
            const int steps = 30;
            Vector2[] outline = new Vector2[steps + 2];
            float left = size.X * 0.6f;
            for (int i = 0; i <= steps; i++)
            {
                float along = i / (float)steps;
                float height = 80f * MathF.Sqrt(along) * (0.8f + (0.2f * MathF.Sin(along * 9f)));
                outline[i] = new Vector2(left + (along * (size.X - left)), horizon - height);
            }

            outline[steps + 1] = new Vector2(size.X, horizon + 1f);
            canvas.Polygon(outline, Coast);
        }

        private void DrawLighthouse(IUiCanvas canvas)
        {
            float x = lamp.X;
            float foot = size.Y * 0.57f;
            float neck = lamp.Y + 34f;
            ReadOnlySpan<Vector2> breakwater = stackalloc Vector2[]
            {
                new(x - 210f, foot + 34f), new(x - 150f, foot - 4f), new(x - 80f, foot - 22f), new(size.X, foot - 26f), new(size.X, foot + 96f), new(x - 60f, foot + 70f),
            };
            canvas.Polygon(breakwater, Rock);
            canvas.Line(new Vector2(x - 214f, foot + 36f), new Vector2(x - 60f, foot + 72f), Foam.WithAlpha(0.6f), 6f, true);
            canvas.Line(new Vector2(x - 60f, foot + 72f), new Vector2(size.X, foot + 98f), Foam.WithAlpha(0.6f), 6f, true);

            Span<Vector2> band = stackalloc Vector2[4];
            const int bands = 5;
            for (int i = 0; i < bands; i++)
            {
                float above = i / (float)bands;
                float below = (i + 1f) / bands;
                float upper = 27f + (20f * above);
                float lower = 27f + (20f * below);
                band[0] = new Vector2(x - upper, neck + ((foot - neck) * above));
                band[1] = new Vector2(x + upper, band[0].Y);
                band[2] = new Vector2(x + lower, neck + ((foot - neck) * below));
                band[3] = new Vector2(x - lower, band[2].Y);
                canvas.Polygon(band, i % 2 == 0 ? Tower : TowerBand);
            }

            canvas.Rect(new UiRect(x - 38f, neck - 10f, 76f, 10f), Hull);
            canvas.Rect(new UiRect(x - 20f, lamp.Y - 26f, 40f, 52f), Lamp);
            canvas.Rect(new UiRect(x - 20f, lamp.Y - 26f, 40f, 52f), Hull, false, 4f);
            ReadOnlySpan<Vector2> roof = stackalloc Vector2[] { new(x - 32f, lamp.Y - 26f), new(x, lamp.Y - 60f), new(x + 32f, lamp.Y - 26f) };
            canvas.Polygon(roof, TowerBand);
        }

        private void Gradient(IUiCanvas canvas, float top, float bottom, Rgba above, Rgba below)
        {
            // ! one large quad blends differently in Unity (linear colors) and Godot
            const int bands = 8;
            Span<Vector2> corners = stackalloc Vector2[4];
            Span<Rgba> shades = stackalloc Rgba[4];
            for (int i = 0; i < bands; i++)
            {
                float upper = top + ((bottom - top) * i / bands);
                float lower = top + ((bottom - top) * (i + 1) / bands);
                corners[0] = new Vector2(0f, upper);
                corners[1] = new Vector2(size.X, upper);
                corners[2] = new Vector2(size.X, lower);
                corners[3] = new Vector2(0f, lower);
                shades[0] = shades[1] = above.Lerp(below, (float)i / bands);
                shades[2] = shades[3] = above.Lerp(below, (i + 1f) / bands);
                canvas.Polygon(corners, shades);
            }
        }
    }
}
