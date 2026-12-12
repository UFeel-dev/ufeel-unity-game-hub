using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameHub.Common
{
    public sealed class SpriteLibrary
    {
        public const float PillBorder = 31f;

        private const int AtlasSize = 1024;
        private const float PixelsPerUnit = 100f;
        private const int PillSize = 64;
        private const float ArrowRounding = 6f;
        private const float OutlineThickness = 9f;

        private static readonly RectInt VignetteArea = new(0, 0, 256, 256);
        private static readonly RectInt CircleArea = new(264, 0, 128, 128);
        private static readonly RectInt RingArea = new(264, 136, 128, 128);
        private static readonly RectInt GlowArea = new(264, 272, 128, 128);
        private static readonly RectInt PillArea = new(400, 0, PillSize, PillSize);
        private static readonly RectInt FadeArea = new(400, 72, 16, 64);
        private static readonly RectInt SolidArea = new(424, 72, 8, 8);
        private static readonly RectInt HeartArea = new(400, 144, 64, 64);
        private static readonly RectInt TriangleArea = new(400, 216, 32, 32);
        private static readonly RectInt ArrowArea = new(0, 264, 128, 128);
        private static readonly RectInt ArrowOutlineArea = new(136, 264, 128, 128);
        private static readonly RectInt ChevronArea = new(400, 264, 64, 64);
        private static readonly RectInt PlayArea = new(400, 336, 64, 64);
        private static readonly RectInt ResetArea = new(0, 400, 64, 64);
        private static readonly RectInt CheckedArea = new(72, 400, 64, 64);
        private static readonly RectInt UncheckedArea = new(144, 400, 64, 64);
        private static readonly RectInt LockArea = new(216, 400, 64, 64);
        private static readonly RectInt HexagonArea = new(288, 400, 64, 64);
        private static readonly RectInt DoorArea = new(360, 400, 64, 64);
        private static readonly RectInt BulbArea = new(0, 480, 96, 96);
        private static readonly RectInt BulbLitArea = new(104, 480, 96, 96);
        private static readonly RectInt RadioArea = new(208, 480, 96, 96);
        private static readonly RectInt WindowArea = new(312, 480, 96, 96);
        private static readonly RectInt ScreenArea = new(416, 480, 96, 96);
        private static readonly RectInt MicrophoneArea = new(520, 480, 96, 96);

        private static readonly Vector2[] ArrowShape =
        {
            new(64f, 114f), new(114f, 64f), new(83f, 64f), new(83f, 16f), new(45f, 16f), new(45f, 64f), new(14f, 64f),
        };

        private const int Supersample = 4;

        private readonly Texture2D atlas;
        private readonly List<Sprite> sprites = new();

        public SpriteLibrary()
        {
            Color32[] pixels = new Color32[AtlasSize * AtlasSize];
            Paint(pixels, VignetteArea, VignetteAlpha);
            Paint(pixels, CircleArea, CircleAlpha);
            Paint(pixels, RingArea, RingAlpha);
            Paint(pixels, GlowArea, GlowAlpha);
            Paint(pixels, PillArea, CircleAlpha);
            Paint(pixels, FadeArea, FadeAlpha);
            Paint(pixels, SolidArea, (_, _, _) => 1f);
            PaintShape(pixels, HeartArea, InHeart);
            PaintShape(pixels, TriangleArea, InTriangle);
            PaintShape(pixels, ChevronArea, InChevron);
            PaintShape(pixels, PlayArea, InPlay);
            PaintShape(pixels, ResetArea, InReset);
            PaintShape(pixels, CheckedArea, InChecked);
            PaintShape(pixels, UncheckedArea, InUnchecked);
            PaintShape(pixels, LockArea, InLock);
            PaintShape(pixels, HexagonArea, InHexagon);
            PaintShape(pixels, DoorArea, InDoor);
            PaintShape(pixels, BulbArea, UiShapes.InBulb);
            PaintShape(pixels, BulbLitArea, UiShapes.InBulbLit);
            PaintShape(pixels, RadioArea, UiShapes.InRadio);
            PaintShape(pixels, WindowArea, UiShapes.InWindow);
            PaintShape(pixels, ScreenArea, UiShapes.InScreen);
            PaintShape(pixels, MicrophoneArea, UiShapes.InMicrophone);
            PaintArrow(pixels, ArrowArea, 0f);
            PaintArrow(pixels, ArrowOutlineArea, OutlineThickness);

            atlas = new Texture2D(AtlasSize, AtlasSize, TextureFormat.RGBA32, false)
            {
                name = "UiAtlas",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
            };
            atlas.SetPixels32(pixels);
            atlas.Apply(false, true);

            Vignette = Create(VignetteArea, Vector4.zero);
            Circle = Create(CircleArea, Vector4.zero);
            Ring = Create(RingArea, Vector4.zero);
            Glow = Create(GlowArea, Vector4.zero);
            Pill = Create(PillArea, new Vector4(PillBorder, PillBorder, PillBorder, PillBorder));
            Fade = Create(FadeArea, Vector4.zero);
            Solid = Create(new RectInt(SolidArea.x + 2, SolidArea.y + 2, SolidArea.width - 4, SolidArea.height - 4), Vector4.zero);
            Heart = Create(HeartArea, Vector4.zero);
            Triangle = Create(TriangleArea, Vector4.zero);
            Arrow = Create(ArrowArea, Vector4.zero);
            ArrowOutline = Create(ArrowOutlineArea, Vector4.zero);
            Chevron = Create(ChevronArea, Vector4.zero);
            Play = Create(PlayArea, Vector4.zero);
            Reset = Create(ResetArea, Vector4.zero);
            Checked = Create(CheckedArea, Vector4.zero);
            Unchecked = Create(UncheckedArea, Vector4.zero);
            Lock = Create(LockArea, Vector4.zero);
            Hexagon = Create(HexagonArea, Vector4.zero);
            Door = Create(DoorArea, Vector4.zero);
            Bulb = Create(BulbArea, Vector4.zero);
            BulbLit = Create(BulbLitArea, Vector4.zero);
            Radio = Create(RadioArea, Vector4.zero);
            Window = Create(WindowArea, Vector4.zero);
            Screen = Create(ScreenArea, Vector4.zero);
            Microphone = Create(MicrophoneArea, Vector4.zero);
        }

        public Sprite Vignette { get; }

        public Sprite Circle { get; }

        public Sprite Ring { get; }

        public Sprite Glow { get; }

        public Sprite Pill { get; }

        public Sprite Fade { get; }

        public Sprite Solid { get; }

        public Sprite Heart { get; }

        public Sprite Triangle { get; }

        public Sprite Arrow { get; }

        public Sprite ArrowOutline { get; }

        public Sprite Chevron { get; }

        public Sprite Play { get; }

        public Sprite Reset { get; }

        public Sprite Checked { get; }

        public Sprite Unchecked { get; }

        public Sprite Lock { get; }

        public Sprite Hexagon { get; }

        public Sprite Door { get; }

        public Sprite Bulb { get; }

        public Sprite BulbLit { get; }

        public Sprite Radio { get; }

        public Sprite Window { get; }

        public Sprite Screen { get; }

        public Sprite Microphone { get; }

        public Sprite? Icon(UiIcon icon) => icon switch
        {
            UiIcon.Circle => Circle,
            UiIcon.Ring => Ring,
            UiIcon.Heart => Heart,
            UiIcon.Triangle => Triangle,
            UiIcon.Arrow => Arrow,
            UiIcon.Chevron => Chevron,
            UiIcon.Play => Play,
            UiIcon.Reset => Reset,
            UiIcon.Checked => Checked,
            UiIcon.Unchecked => Unchecked,
            UiIcon.Lock => Lock,
            UiIcon.Hexagon => Hexagon,
            UiIcon.Door => Door,
            UiIcon.Bulb => Bulb,
            UiIcon.BulbLit => BulbLit,
            UiIcon.Radio => Radio,
            UiIcon.Window => Window,
            UiIcon.Screen => Screen,
            UiIcon.Microphone => Microphone,
            UiIcon.Vignette => Vignette,
            UiIcon.Glow => Glow,
            UiIcon.Pill => Pill,
            UiIcon.Fade => Fade,
            UiIcon.ArrowOutline => ArrowOutline,
            _ => null,
        };

        public void Release()
        {
            foreach (Sprite sprite in sprites)
                UnityEngine.Object.Destroy(sprite);
            sprites.Clear();
            UnityEngine.Object.Destroy(atlas);
        }

        private static void Paint(Color32[] pixels, RectInt area, Func<float, float, float, float> alpha)
        {
            float radius = Mathf.Min(area.width, area.height) / 2f;
            for (int y = 0; y < area.height; y++)
            {
                for (int x = 0; x < area.width; x++)
                {
                    float dx = x + 0.5f - (area.width / 2f);
                    float dy = y + 0.5f - (area.height / 2f);
                    float value = Mathf.Clamp01(alpha(Mathf.Sqrt((dx * dx) + (dy * dy)), radius, (y + 0.5f) / area.height));
                    pixels[((area.y + y) * AtlasSize) + area.x + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(value * 255f));
                }
            }
        }

        private static void PaintShape(Color32[] pixels, RectInt area, Func<float, float, bool> inside)
        {
            for (int y = 0; y < area.height; y++)
            {
                for (int x = 0; x < area.width; x++)
                {
                    int covered = 0;
                    for (int sy = 0; sy < Supersample; sy++)
                    {
                        for (int sx = 0; sx < Supersample; sx++)
                        {
                            float u = (x + ((sx + 0.5f) / Supersample)) / area.width;
                            float v = (y + ((sy + 0.5f) / Supersample)) / area.height;
                            if (inside(u, v))
                                covered++;
                        }
                    }

                    byte alpha = (byte)(covered * 255 / (Supersample * Supersample));
                    pixels[((area.y + y) * AtlasSize) + area.x + x] = new Color32(255, 255, 255, alpha);
                }
            }
        }

        private static void PaintArrow(Color32[] pixels, RectInt area, float outline)
        {
            for (int y = 0; y < area.height; y++)
            {
                for (int x = 0; x < area.width; x++)
                {
                    float distance = PolygonDistance(new Vector2(x + 0.5f, y + 0.5f), ArrowShape) - ArrowRounding;
                    float value = Mathf.Clamp01(0.5f - distance);
                    if (outline > 0f)
                        value *= Mathf.Clamp01(distance + outline + 0.5f);
                    pixels[((area.y + y) * AtlasSize) + area.x + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(value * 255f));
                }
            }
        }

        private static float PolygonDistance(Vector2 point, Vector2[] vertices)
        {
            float distance = (point - vertices[0]).sqrMagnitude;
            bool inside = false;
            int previous = vertices.Length - 1;
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector2 edge = vertices[previous] - vertices[i];
                Vector2 offset = point - vertices[i];
                Vector2 closest = offset - (edge * Mathf.Clamp01(Vector2.Dot(offset, edge) / Vector2.Dot(edge, edge)));
                distance = Mathf.Min(distance, closest.sqrMagnitude);
                bool above = point.y >= vertices[i].y;
                bool below = point.y < vertices[previous].y;
                bool left = edge.x * offset.y > edge.y * offset.x;
                if (above == below && below == left)
                    inside = !inside;
                previous = i;
            }
            return (inside ? -1f : 1f) * Mathf.Sqrt(distance);
        }

        private static bool InHeart(float u, float v)
        {
            float x = (u - 0.5f) * 2.6f;
            float y = ((v - 0.5f) * 2.6f) + 0.15f;
            float a = (x * x) + (y * y) - 1f;
            return (a * a * a) - (x * x * y * y * y) <= 0f;
        }

        private static bool InTriangle(float u, float v)
        {
            float half = 0.4f * (1f - ((v - 0.15f) / 0.7f));
            return v >= 0.15f && v <= 0.85f && Mathf.Abs(u - 0.5f) <= half;
        }

        private static bool InChevron(float u, float v)
        {
            Vector2 point = new(u, v);
            return Mathf.Min(SegmentDistance(point, new Vector2(0.38f, 0.8f), new Vector2(0.62f, 0.5f)), SegmentDistance(point, new Vector2(0.62f, 0.5f), new Vector2(0.38f, 0.2f))) <= 0.055f;
        }

        private static bool InPlay(float u, float v)
        {
            return u >= 0.3f && Mathf.Abs(v - 0.5f) <= 0.3f * (0.8f - u) / 0.5f;
        }

        private static bool InHexagon(float u, float v)
        {
            const float radius = 0.44f;
            float dx = Mathf.Abs(u - 0.5f);
            float dy = Mathf.Abs(v - 0.5f);
            return dx <= radius * 0.866f && dy <= radius - (dx * 0.577f);
        }

        private static bool InDoor(float u, float v)
        {
            const float left = 0.2f;
            const float right = 0.8f;
            const float bottom = 0.06f;
            const float top = 0.94f;
            const float stroke = 0.08f;
            const float swing = 0.56f;
            bool inFrame = u >= left && u <= right && v >= bottom && v <= top;
            bool frame = inFrame && (u >= right - stroke || v <= bottom + stroke || v >= top - stroke);
            float t = (u - left) / (swing - left);
            bool panel = t >= 0f && t <= 1f && v >= Mathf.Lerp(bottom, 0.01f, t) && v <= Mathf.Lerp(top, 0.99f, t);
            float kx = u - 0.48f;
            float ky = v - 0.48f;
            bool knob = (kx * kx) + (ky * ky) <= 0.0016f;
            return (frame && u > swing + 0.04f) || (panel && !knob);
        }

        private static bool InReset(float u, float v)
        {
            float x = u - 0.5f;
            float y = v - 0.5f;
            float angle = Mathf.Atan2(y, x) * Mathf.Rad2Deg;
            bool onArc = Mathf.Abs(Mathf.Sqrt((x * x) + (y * y)) - 0.3f) <= 0.05f && (angle < 0f || angle > 70f);
            bool onHead = y >= -0.04f && Mathf.Abs(x - 0.3f) <= 0.14f * (0.2f - y) / 0.24f;
            return onArc || onHead;
        }

        private static bool InUnchecked(float u, float v)
        {
            float edge = Mathf.Max(Mathf.Abs(u - 0.5f), Mathf.Abs(v - 0.5f));
            return edge <= 0.34f && edge >= 0.27f;
        }

        private static bool InChecked(float u, float v)
        {
            Vector2 point = new(u, v);
            float tick = Mathf.Min(SegmentDistance(point, new Vector2(0.33f, 0.52f), new Vector2(0.45f, 0.38f)), SegmentDistance(point, new Vector2(0.45f, 0.38f), new Vector2(0.65f, 0.61f)));
            return InUnchecked(u, v) || tick <= 0.055f;
        }

        private static bool InLock(float u, float v)
        {
            float x = u - 0.5f;
            bool body = Mathf.Abs(x) <= 0.3f && v >= 0.1f && v <= 0.56f;
            bool keyhole = ((x * x) + ((v - 0.38f) * (v - 0.38f)) <= 0.0045f) || (Mathf.Abs(x) <= 0.03f && v >= 0.2f && v <= 0.38f);
            float ring = Mathf.Sqrt((x * x) + ((v - 0.62f) * (v - 0.62f)));
            bool shackle = (v >= 0.62f && Mathf.Abs(ring - 0.18f) <= 0.05f) || (v >= 0.5f && v < 0.62f && Mathf.Abs(Mathf.Abs(x) - 0.18f) <= 0.05f);
            return (body && !keyhole) || shackle;
        }

        private static float SegmentDistance(Vector2 point, Vector2 from, Vector2 to)
        {
            Vector2 edge = to - from;
            float t = Mathf.Clamp01(Vector2.Dot(point - from, edge) / Vector2.Dot(edge, edge));
            return Vector2.Distance(point, from + (edge * t));
        }

        private static float CircleAlpha(float distance, float radius, float height)
        {
            return radius - 1f - distance + 0.5f;
        }

        private static float RingAlpha(float distance, float radius, float height)
        {
            const float thickness = 9f;
            float outer = radius - 1f;
            return Mathf.Clamp01(outer - distance + 0.5f) * Mathf.Clamp01(distance - (outer - thickness) + 0.5f);
        }

        private static float GlowAlpha(float distance, float radius, float height)
        {
            float normalized = distance / (radius - 2f);
            return Mathf.Exp(-normalized * normalized * 3.5f) * Mathf.Clamp01((radius - distance) / 4f);
        }

        private static float VignetteAlpha(float distance, float radius, float height)
        {
            return Mathf.SmoothStep(0f, 1f, ((distance / radius) - 0.55f) / 0.85f);
        }

        private static float FadeAlpha(float distance, float radius, float height)
        {
            return 1f - height;
        }

        private Sprite Create(RectInt area, Vector4 border)
        {
            Rect rect = new(area.x, area.y, area.width, area.height);
            Sprite sprite = Sprite.Create(atlas, rect, new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect, border);
            sprite.name = atlas.name;
            sprites.Add(sprite);
            return sprite;
        }
    }
}
