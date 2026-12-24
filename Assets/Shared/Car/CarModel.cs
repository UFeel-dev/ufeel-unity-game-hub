using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Car
{
    // Godot axes, facing -Z, centered on a hull of 1.5 x 0.5 x 3 whose bottom touches the ground.
    public static class CarModel
    {
        public const float MaxSteerAngle = 25f;

        private const float HalfWidth = 0.75f;
        private const float HalfLength = 1.5f;
        private const float Ground = -0.25f;
        private const float Sill = -0.08f;
        private const float WheelRadius = 0.28f;
        private const float WheelHalfWidth = 0.1f;
        private const float ArchRadius = 0.335f;
        private const float Axle = 0.93f;
        private const float WheelHeight = Ground + WheelRadius;
        private const float Lining = 0.975f;
        private const float CabinBottom = 0.36f;
        private const float CabinTop = 0.72f;

        public static readonly Vector3 HullSize = new(HalfWidth * 2f, 0.5f, HalfLength * 2f);

        public static IReadOnlyList<CarModelPart> Body { get; } = BuildBody();

        public static IReadOnlyList<CarModelPart> Wheel { get; } = BuildWheel();

        // The front pair comes first.
        public static IReadOnlyList<Vector3> Wheels { get; } = new Vector3[]
        {
            new(-0.64f, WheelHeight, -Axle),
            new(0.64f, WheelHeight, -Axle),
            new(-0.64f, WheelHeight, Axle),
            new(0.64f, WheelHeight, Axle),
        };

        public static Rgba Color(CarMaterial material)
        {
            return material switch
            {
                CarMaterial.Paint => new Rgba(0.1f, 0.34f, 0.7f),
                CarMaterial.Glass => new Rgba(0.08f, 0.11f, 0.15f),
                CarMaterial.Rubber => new Rgba(0.06f, 0.06f, 0.07f),
                CarMaterial.Trim => new Rgba(0.18f, 0.19f, 0.21f),
                CarMaterial.Rim => new Rgba(0.6f, 0.62f, 0.65f),
                CarMaterial.Headlight => new Rgba(1f, 0.93f, 0.75f),
                _ => new Rgba(0.9f, 0.08f, 0.06f),
            };
        }

        public static float Smoothness(CarMaterial material)
        {
            return material switch
            {
                CarMaterial.Paint => 0.7f,
                CarMaterial.Glass => 0.9f,
                CarMaterial.Rubber => 0.1f,
                CarMaterial.Trim => 0.3f,
                CarMaterial.Rim => 0.6f,
                _ => 0.5f,
            };
        }

        public static bool Glows(CarMaterial material) => material is CarMaterial.Headlight or CarMaterial.Taillight;

        private static List<CarModelPart> BuildBody()
        {
            SolidMeshBuilder paint = new SolidMeshBuilder().Loft(ShellRings());
            paint.Loft(CabinRings(0.004f, CabinTop - 0.045f, CabinTop, CabinTop + 0.025f));
            foreach (float side in new[] { -1f, 1f })
            {
                Pillar(paint, side, -0.62f, -0.12f);
                Pillar(paint, side, 0.36f, 0.33f);
                Pillar(paint, side, 1.15f, 0.78f);
                paint.Ellipsoid(new Vector3(side * 0.77f, 0.45f, -0.4f), new Vector3(0.14f, 0.1f, 0.09f), 14, 8);
            }

            SolidMeshBuilder glass = new SolidMeshBuilder().Loft(CabinRings(0f, CabinBottom - 0.04f, CabinBottom, 0.5f, 0.62f, CabinTop));

            SolidMeshBuilder trim = new();
            RoundedBox(trim, new Vector3(0f, 0.07f, 0f), new Vector3(1.04f, 0.32f, 2.4f), 0.1f);
            RoundedBox(trim, new Vector3(0f, -0.045f, -1.4f), new Vector3(1.38f, 0.1f, 0.3f), 0.13f);
            RoundedBox(trim, new Vector3(0f, -0.03f, 1.4f), new Vector3(1.38f, 0.13f, 0.3f), 0.13f);
            RoundedBox(trim, new Vector3(0f, -0.075f, 0f), new Vector3(1.5f, 0.05f, 1.16f), 0.03f);

            SolidMeshBuilder grille = new SolidMeshBuilder().Loft(Array.ConvertAll(ShellRings(), ring => Array.ConvertAll(ring, point => point * Lining)), inside: true);
            RoundedBox(grille, new Vector3(0f, 0.085f, -1.47f), new Vector3(0.7f, 0.11f, 0.08f), 0.035f);

            SolidMeshBuilder front = new();
            SolidMeshBuilder back = new();
            SolidMeshBuilder plates = new();
            foreach (float side in new[] { -1f, 1f })
            {
                front.Ellipsoid(new Vector3(side * 0.53f, 0.17f, -1.415f), new Vector3(0.27f, 0.12f, 0.17f), 18, 10);
                back.Ellipsoid(new Vector3(side * 0.55f, 0.22f, 1.43f), new Vector3(0.26f, 0.12f, 0.16f), 18, 10);
            }

            RoundedBox(plates, new Vector3(0f, 0.12f, 1.485f), new Vector3(0.36f, 0.09f, 0.05f), 0.02f);
            return new List<CarModelPart>
            {
                new(paint.Build(), CarMaterial.Paint),
                new(glass.Build(), CarMaterial.Glass),
                new(trim.Build(), CarMaterial.Trim),
                new(grille.Build(), CarMaterial.Rubber),
                new(front.Build(), CarMaterial.Headlight),
                new(back.Build(), CarMaterial.Taillight),
                new(plates.Build(), CarMaterial.Rim),
            };
        }

        private static float Lerp(float from, float to, float share) => from + ((to - from) * share);

        private static float Smooth(float from, float to, float value)
        {
            float share = Math.Clamp((value - from) / (to - from), 0f, 1f);
            return share * share * (3f - (2f * share));
        }

        private static float Deck(float z)
        {
            float nose = 0.2f * (1f - Smooth(-HalfLength, -0.85f, z));
            float tail = 0.07f * Smooth(1.1f, HalfLength, z);
            return 0.4f - nose - tail;
        }

        private static float Underside(float z)
        {
            float along = MathF.Abs(z) - Axle;
            float arch = MathF.Abs(along) < ArchRadius ? WheelHeight + MathF.Sqrt((ArchRadius * ArchRadius) - (along * along)) : Sill;
            return MathF.Max(Sill, arch);
        }

        private static Vector3[][] ShellRings()
        {
            (float Up, float Inset)[] sides = { (0f, 0.03f), (0.06f, 0.015f), (0.3f, 0f), (0.55f, 0f), (0.66f, 0.012f), (0.72f, 0.022f), (0.88f, 0.045f), (0.96f, 0.065f), (1f, 0.1f) };
            (float Across, float Along)[] deck = { (0.82f, 0.985f), (0.6f, 0.97f), (0.3f, 0.955f), (0f, 0.94f) };
            Vector3[] outline = Outline(HalfWidth, HalfLength, 0.32f, 240);
            Vector3[][] rings = new Vector3[sides.Length + deck.Length][];
            for (int i = 0; i < sides.Length; i++)
            {
                (float up, float inset) = sides[i];
                rings[i] = Array.ConvertAll(outline, point =>
                {
                    float x = point.X * Waist(point.Z) * (1f - (inset / HalfWidth));
                    float z = point.Z * (1f - (inset / HalfLength));
                    return new Vector3(x, Lerp(Underside(point.Z), Deck(point.Z), up), z);
                });
            }

            Vector3[] edge = rings[sides.Length - 1];
            for (int i = 0; i < deck.Length; i++)
            {
                (float across, float along) = deck[i];
                rings[sides.Length + i] = Array.ConvertAll(edge, point => new Vector3(point.X * across, Deck(point.Z) + (0.02f * (1f - (across * across))), point.Z * along));
            }

            return rings;
        }

        private static float Waist(float z)
        {
            float end = MathF.Abs(z) / HalfLength;
            return 1f - (0.07f * end * end * end * end);
        }

        private static Vector3[][] CabinRings(float outset, params float[] heights)
        {
            List<Vector3[]> rings = new();
            foreach (float height in heights)
                rings.Add(CabinRing(height, outset, 1f));
            if (outset > 0f)
            {
                foreach (float share in new[] { 0.94f, 0.7f, 0.35f, 0f })
                    rings.Add(CabinRing(CabinTop + 0.025f + (0.022f * (1f - (share * share))), outset, share));
            }

            return rings.ToArray();
        }

        private static Vector3[] CabinRing(float height, float outset, float scale)
        {
            float up = Math.Clamp((height - CabinBottom) / (CabinTop - CabinBottom), 0f, 1f);
            (float front, float back) = (Lerp(-0.62f, -0.12f, up), Lerp(1.15f, 0.78f, up));
            float half = ((back - front) / 2f) + outset;
            float width = CabinHalfWidth(up) + outset;
            Vector3 center = new(0f, height, (front + back) / 2f);
            return Array.ConvertAll(Outline(width, half, 0.12f, 120), point => center + (point * scale));
        }

        private static float CabinHalfWidth(float up) => Lerp(0.65f, 0.52f, up) + (0.025f * MathF.Sin(up * MathF.PI));

        private static void Pillar(SolidMeshBuilder paint, float side, float bottom, float top)
        {
            const int Steps = 6;
            (Vector3 At, float Radius)[] path = new (Vector3 At, float Radius)[Steps + 1];
            float corner = MathF.Sign(top - bottom) * (MathF.Abs(top - bottom) > 0.1f ? 0.035f : 0f);
            for (int i = 0; i <= Steps; i++)
            {
                float up = (float)i / Steps;
                float inward = corner == 0f ? 0.012f : 0.035f;
                path[i] = (new Vector3(side * (CabinHalfWidth(up) - inward), Lerp(CabinBottom, CabinTop, up), Lerp(bottom, top, up) + corner), 0.026f);
            }

            paint.Tube(10, path);
        }

        private static List<CarModelPart> BuildWheel()
        {
            SolidMeshBuilder tire = new SolidMeshBuilder()
                .Loft(WheelRings(48, (-0.7f, 0.17f), (-0.95f, 0.19f), (-1f, 0.225f), (-0.93f, 0.262f), (-0.7f, WheelRadius), (0.7f, WheelRadius), (0.93f, 0.262f), (1f, 0.225f), (0.95f, 0.19f), (0.7f, 0.17f)))
                .Loft(WheelRings(32, (-0.45f, 0.18f), (0.45f, 0.18f)), capped: true);

            SolidMeshBuilder rim = new();
            foreach (float side in new[] { -1f, 1f })
            {
                rim.Loft(WheelRings(48, ((side * 0.8f) - 0.1f, 0.158f), ((side * 0.8f) - 0.12f, 0.178f), ((side * 0.8f) + 0.12f, 0.178f), ((side * 0.8f) + 0.1f, 0.158f), ((side * 0.8f) - 0.1f, 0.158f)))
                    .Loft(WheelRings(20, ((side * 0.7f) - 0.18f, 0.03f), ((side * 0.7f) - 0.12f, 0.042f), ((side * 0.7f) + 0.12f, 0.042f), ((side * 0.7f) + 0.18f, 0.03f)), capped: true);
                for (int spoke = 0; spoke < 5; spoke++)
                {
                    float turn = MathF.PI * 2f * spoke / 5f;
                    Vector3 direction = new(0f, MathF.Cos(turn), MathF.Sin(turn));
                    Vector3 hub = new(side * 0.7f * WheelHalfWidth, 0f, 0f);
                    rim.Tube(8, (hub + (direction * 0.03f), 0.021f), (hub + (direction * 0.165f), 0.014f));
                }
            }

            return new List<CarModelPart> { new(tire.Build(), CarMaterial.Rubber), new(rim.Build(), CarMaterial.Rim) };
        }

        private static Vector3[][] WheelRings(int segments, params (float Side, float Radius)[] profile)
        {
            return Array.ConvertAll(profile, ring => SolidMeshBuilder.Ring(segments, turn => new Vector3(ring.Side * WheelHalfWidth, -ring.Radius * MathF.Cos(turn), ring.Radius * MathF.Sin(turn))));
        }

        private static void RoundedBox(SolidMeshBuilder builder, Vector3 center, Vector3 size, float corner)
        {
            const float Edge = 0.015f;
            (float Height, float Inset)[] profile = { (-size.Y / 2f, Edge), ((-size.Y / 2f) + Edge, 0f), ((size.Y / 2f) - Edge, 0f), (size.Y / 2f, Edge) };
            builder.Loft(Array.ConvertAll(profile, ring => Array.ConvertAll(Outline((size.X / 2f) - ring.Inset, (size.Z / 2f) - ring.Inset, corner, 64), point => center + point + new Vector3(0f, ring.Height, 0f))), capped: true);
        }

        // Points are evenly spaced from the middle of the +X side towards +Z.
        private static Vector3[] Outline(float halfWidth, float halfLength, float corner, int count)
        {
            float radius = MathF.Min(corner, MathF.Min(halfWidth, halfLength) * 0.98f);
            float side = halfLength - radius;
            float end = halfWidth - radius;
            float arc = radius * MathF.PI / 2f;
            float quarter = side + arc + end;
            Vector3[] outline = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                float at = 4f * quarter * i / count;
                int sector = (int)(at / quarter);
                at -= sector * quarter;
                if (sector % 2 == 1)
                    at = quarter - at;

                Vector3 point;
                if (at < side)
                {
                    point = new Vector3(halfWidth, 0f, at);
                }
                else if (at < side + arc)
                {
                    float angle = (at - side) / radius;
                    point = new Vector3(end + (radius * MathF.Cos(angle)), 0f, side + (radius * MathF.Sin(angle)));
                }
                else
                {
                    point = new Vector3(quarter - at, 0f, halfLength);
                }

                outline[i] = new Vector3(sector is 1 or 2 ? -point.X : point.X, 0f, sector >= 2 ? -point.Z : point.Z);
            }

            return outline;
        }
    }
}
