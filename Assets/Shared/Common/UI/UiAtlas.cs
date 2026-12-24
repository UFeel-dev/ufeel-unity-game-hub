using System;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Common
{
    public sealed class UiAtlas
    {
        public const int Size = 1024;
        public const int PillBorder = 31;

        public static readonly UiAtlasArea Solid = new(426, 74, 4, 4);

        private const float ArrowRounding = 6f;
        private const float ArrowOutline = 9f;
        private const float RingThickness = 9f;
        private const int Supersample = 4;

        private static readonly UiAtlasArea SolidPaint = new(424, 72, 8, 8);

        private static readonly Dictionary<UiIcon, UiAtlasArea> Areas = new()
        {
            [UiIcon.Vignette] = new(0, 0, 256, 256),
            [UiIcon.Circle] = new(264, 0, 128, 128),
            [UiIcon.Ring] = new(264, 136, 128, 128),
            [UiIcon.Glow] = new(264, 272, 128, 128),
            [UiIcon.Pill] = new(400, 0, 64, 64),
            [UiIcon.Fade] = new(400, 72, 16, 64),
            [UiIcon.Heart] = new(400, 144, 64, 64),
            [UiIcon.Triangle] = new(400, 216, 32, 32),
            [UiIcon.Arrow] = new(0, 264, 128, 128),
            [UiIcon.ArrowOutline] = new(136, 264, 128, 128),
            [UiIcon.Chevron] = new(400, 264, 64, 64),
            [UiIcon.Play] = new(400, 336, 64, 64),
            [UiIcon.Reset] = new(0, 400, 64, 64),
            [UiIcon.Checked] = new(72, 400, 64, 64),
            [UiIcon.Unchecked] = new(144, 400, 64, 64),
            [UiIcon.Lock] = new(216, 400, 64, 64),
            [UiIcon.Hexagon] = new(288, 400, 64, 64),
            [UiIcon.Door] = new(360, 400, 64, 64),
            [UiIcon.Bulb] = new(0, 480, 96, 96),
            [UiIcon.BulbLit] = new(104, 480, 96, 96),
            [UiIcon.Radio] = new(208, 480, 96, 96),
            [UiIcon.Window] = new(312, 480, 96, 96),
            [UiIcon.Screen] = new(416, 480, 96, 96),
            [UiIcon.Microphone] = new(520, 480, 96, 96),
        };

        private static readonly Vector2[] ArrowShape =
        {
            new(64f, 114f), new(114f, 64f), new(83f, 64f), new(83f, 16f), new(45f, 16f), new(45f, 64f), new(14f, 64f),
        };

        private readonly byte[] opacity = new byte[Size * Size];

        public UiAtlas()
        {
            Soft(UiIcon.Vignette, (distance, radius, _) => SmoothStep(((distance / radius) - 0.55f) / 0.85f));
            Soft(UiIcon.Circle, (distance, radius, _) => radius - distance - 0.5f);
            Soft(UiIcon.Ring, (distance, radius, _) => Clamp(radius - distance - 0.5f) * Clamp(distance - (radius - 1f - RingThickness) + 0.5f));
            Soft(UiIcon.Glow, (distance, radius, _) => MathF.Exp(-3.5f * distance * distance / ((radius - 2f) * (radius - 2f))) * Clamp((radius - distance) / 4f));
            Soft(UiIcon.Pill, (distance, radius, _) => radius - distance - 0.5f);
            Soft(UiIcon.Fade, (_, _, height) => 1f - height);
            Fill(SolidPaint, (_, _) => 1f);
            Shape(UiIcon.Heart, UiShapes.InHeart);
            Shape(UiIcon.Triangle, UiShapes.InTriangle);
            Shape(UiIcon.Chevron, UiShapes.InChevron);
            Shape(UiIcon.Play, UiShapes.InPlay);
            Shape(UiIcon.Reset, UiShapes.InReset);
            Shape(UiIcon.Checked, UiShapes.InChecked);
            Shape(UiIcon.Unchecked, UiShapes.InUnchecked);
            Shape(UiIcon.Lock, UiShapes.InLock);
            Shape(UiIcon.Hexagon, UiShapes.InHexagon);
            Shape(UiIcon.Door, UiShapes.InDoor);
            Shape(UiIcon.Bulb, UiShapes.InBulb);
            Shape(UiIcon.BulbLit, UiShapes.InBulbLit);
            Shape(UiIcon.Radio, UiShapes.InRadio);
            Shape(UiIcon.Window, UiShapes.InWindow);
            Shape(UiIcon.Screen, UiShapes.InScreen);
            Shape(UiIcon.Microphone, UiShapes.InMicrophone);
            Fill(Areas[UiIcon.Arrow], (x, y) => 0.5f - ArrowDistance(x, y));
            Fill(Areas[UiIcon.ArrowOutline], (x, y) => Clamp(0.5f - ArrowDistance(x, y)) * Clamp(ArrowDistance(x, y) + ArrowOutline + 0.5f));
        }

        /// <summary>Gets the opacity of each pixel, row by row from the bottom left.</summary>
        public IReadOnlyList<byte> Opacity => opacity;

        public static UiAtlasArea? AreaOf(UiIcon icon) => Areas.TryGetValue(icon, out UiAtlasArea area) ? area : null;

        private static float ArrowDistance(int x, int y) => ShapeDistance.Polygon(new Vector2(x + 0.5f, y + 0.5f), ArrowShape) - ArrowRounding;

        private static float Clamp(float value) => Math.Clamp(value, 0f, 1f);

        private static float SmoothStep(float value)
        {
            float t = Clamp(value);
            return t * t * (3f - (2f * t));
        }

        private void Soft(UiIcon icon, Func<float, float, float, float> shade)
        {
            UiAtlasArea area = Areas[icon];
            Vector2 center = new(area.Width / 2f, area.Height / 2f);
            Fill(area, (x, y) => shade(Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center), MathF.Min(center.X, center.Y), (y + 0.5f) / area.Height));
        }

        private void Shape(UiIcon icon, Func<float, float, bool> inside)
        {
            UiAtlasArea area = Areas[icon];
            Fill(area, (x, y) =>
            {
                int covered = 0;
                for (int i = 0; i < Supersample * Supersample; i++)
                {
                    float u = (x + (((i % Supersample) + 0.5f) / Supersample)) / area.Width;
                    float v = (y + (((i / Supersample) + 0.5f) / Supersample)) / area.Height;
                    if (inside(u, v))
                        covered++;
                }

                return covered / (float)(Supersample * Supersample);
            });
        }

        private void Fill(UiAtlasArea area, Func<int, int, float> shade)
        {
            for (int y = 0; y < area.Height; y++)
            {
                for (int x = 0; x < area.Width; x++)
                    opacity[((area.Y + y) * Size) + area.X + x] = (byte)MathF.Round(Clamp(shade(x, y)) * 255f);
            }
        }
    }
}
