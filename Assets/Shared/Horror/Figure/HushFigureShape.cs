using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Horror
{
    internal static class HushFigureShape
    {
        private const int Around = 48;
        private const float ClothThickness = 0.012f;
        private const float Front = -MathF.PI / 2f;
        private const float EyeAcross = 0.036f;
        private const float EyeHeight = 0.095f;

        private static readonly (float Fan, float Curl, float Length)[] Fingers =
        {
            (-0.3f, 0.2f, 0.27f),
            (-0.1f, 0.3f, 0.36f),
            (0.09f, 0.26f, 0.34f),
            (0.28f, 0.18f, 0.26f),
        };

        public static List<HushFigurePart> Build()
        {
            List<HushFigurePart> parts = new();
            AddCloth(parts, HushFigure.Hips, Skirt);
            AddCloth(parts, HushFigure.Spine, Robe);
            AddCloth(parts, HushFigure.Spine, Mantle);
            AddCloth(parts, HushFigure.Neck, Cowl);
            AddBelt(parts);
            AddHood(parts);
            AddFace(parts);
            AddArm(parts, HushFigure.ShoulderLeft, HushFigure.ElbowLeft, 1.15f, 0.7f);
            AddArm(parts, HushFigure.ShoulderRight, HushFigure.ElbowRight, 1f, 2.1f);
            return parts;
        }

        private static float Folds(float turn, float seed)
        {
            return (0.55f * MathF.Sin((turn * 9f) + seed)) + (0.3f * MathF.Sin((turn * 14f) + (seed * 2.3f))) + (0.15f * MathF.Sin((turn * 23f) + (seed * 3.1f)));
        }

        private static float Tatters(float turn, float seed)
        {
            float strips = MathF.Abs(MathF.Sin((turn * 5.5f) + seed));
            float threads = MathF.Abs(MathF.Sin((turn * 12f) + (seed * 1.7f)));
            return (0.65f * strips * strips) + (0.35f * threads);
        }

        private static Vector3 Skirt(float turn, float down, float inset)
        {
            float spread = HorrorMath.Lerp(0.24f, 0.4f, MathF.Pow(down, 1.4f)) - inset;
            float radius = spread + (0.035f * down * Folds(turn, 0.4f));
            float height = HorrorMath.Lerp(0.1f, -0.97f + (0.26f * Tatters(turn, 0.9f)), down);
            return new Vector3(radius * MathF.Cos(turn), height, 0.03f + (radius * 0.78f * MathF.Sin(turn)) + (0.05f * down * down));
        }

        private static Vector3 Robe(float turn, float down, float inset)
        {
            float chest = 0.11f + (0.18f * MathF.Sin(MathF.Min(1f, down * 2.2f) * MathF.PI / 2f));
            float radius = HorrorMath.Lerp(chest, 0.25f, down) - inset + (0.01f * down * Folds(turn, 1.7f));
            return new Vector3(radius * MathF.Cos(turn), HorrorMath.Lerp(0.66f, -0.04f, down), 0.02f + (radius * 0.72f * MathF.Sin(turn)));
        }

        private static Vector3 Mantle(float turn, float down, float inset)
        {
            float slope = MathF.Sin(MathF.Min(1f, down * 1.5f) * MathF.PI / 2f);
            float radius = HorrorMath.Lerp(0.12f, 0.43f, slope) - inset + (0.03f * down * Folds(turn, 2.9f));
            float front = MathF.Max(0f, -MathF.Sin(turn));
            float height = 0.7f - (0.07f * slope) - (0.42f * down * down) + (0.14f * down * Tatters(turn, 2.2f)) + (0.05f * front * down);
            return new Vector3(radius * MathF.Cos(turn), height, 0.02f + (radius * 0.62f * MathF.Sin(turn)));
        }

        private static Vector3 Cowl(float turn, float down, float inset)
        {
            float radius = HorrorMath.Lerp(0.165f, 0.26f, down * down) - inset + (0.02f * down * Folds(turn, 5.3f));
            float front = MathF.Max(0f, -MathF.Sin(turn));
            float height = HorrorMath.Lerp(0.19f, -0.03f, down) - (HorrorMath.Lerp(0.15f, 0.06f, down) * front * front);
            return new Vector3(radius * MathF.Cos(turn), height, 0.02f + (radius * 0.85f * MathF.Sin(turn)));
        }

        private static void AddBelt(List<HushFigurePart> parts)
        {
            const int Levels = 10;
            Vector3[][] rings = new Vector3[Levels + 1][];
            for (int level = 0; level <= Levels; level++)
            {
                float angle = (MathF.PI * 2f * level / Levels) - (MathF.PI / 2f);
                rings[level] = SolidMeshBuilder.Ring(Around * 3, turn =>
                {
                    float thickness = 0.02f + (0.004f * MathF.Sin((turn * 36f) + (angle * 2f)));
                    float radius = 0.262f + (thickness * MathF.Cos(angle));
                    return new Vector3(radius * MathF.Cos(turn), 0.03f + (thickness * MathF.Sin(angle)) + (0.03f * MathF.Sin(turn)), 0.025f + (radius * 0.75f * MathF.Sin(turn)));
                });
            }

            SolidMeshBuilder rope = new SolidMeshBuilder()
                .Loft(rings)
                .Ellipsoid(new Vector3(0.05f, 0f, -0.19f), new Vector3(0.06f, 0.055f, 0.05f), 12, 8)
                .Tube(8, (new Vector3(0.045f, 0f, -0.2f), 0.013f), (new Vector3(0.035f, -0.14f, -0.225f), 0.012f), (new Vector3(0.05f, -0.3f, -0.25f), 0.012f), (new Vector3(0.045f, -0.44f, -0.275f), 0.018f))
                .Tube(8, (new Vector3(0.06f, 0f, -0.2f), 0.013f), (new Vector3(0.085f, -0.12f, -0.22f), 0.012f), (new Vector3(0.08f, -0.29f, -0.24f), 0.018f));
            parts.Add(new HushFigurePart(HushFigure.Hips, rope.Build(), HushFigureMaterial.Claw));
        }

        private static void AddCloth(List<HushFigurePart> parts, int joint, Func<float, float, float, Vector3> surface)
        {
            const int Levels = 14;
            parts.Add(new HushFigurePart(joint, new SolidMeshBuilder().Loft(ClothRings(surface, Levels, 0f)).Build(), HushFigureMaterial.Cloak));
            parts.Add(new HushFigurePart(joint, new SolidMeshBuilder().Loft(ClothRings(surface, Levels, ClothThickness), inside: true).Build(), HushFigureMaterial.Lining));
        }

        private static Vector3[][] ClothRings(Func<float, float, float, Vector3> surface, int levels, float inset)
        {
            Vector3[][] rings = new Vector3[levels + 1][];
            for (int level = 0; level <= levels; level++)
            {
                float down = 1f - ((float)level / levels);
                rings[level] = SolidMeshBuilder.Ring(Around, turn => surface(turn, down, inset));
            }

            return rings;
        }

        private static void AddHood(List<HushFigurePart> parts)
        {
            Vector3[][] cloth = HoodRings(0f);
            Vector3[][] lining = HoodRings(ClothThickness * 1.6f);
            SolidMeshBuilder hood = new SolidMeshBuilder().Loft(cloth, closed: false);
            AddRim(hood, cloth, lining, 0, inside: true);
            AddRim(hood, cloth, lining, Around, inside: false);
            parts.Add(new HushFigurePart(HushFigure.Head, hood.Build(), HushFigureMaterial.Cloak));
            parts.Add(new HushFigurePart(HushFigure.Head, new SolidMeshBuilder().Loft(lining, closed: false, inside: true).Build(), HushFigureMaterial.Lining));
        }

        private static void AddRim(SolidMeshBuilder hood, Vector3[][] cloth, Vector3[][] lining, int column, bool inside)
        {
            Vector3[][] edge = new Vector3[cloth.Length][];
            for (int level = 0; level < cloth.Length; level++)
                edge[level] = new[] { cloth[level][column], lining[level][column] };
            hood.Loft(edge, closed: false, inside: inside);
        }

        private static Vector3[][] HoodRings(float inset)
        {
            const int Levels = 26;
            const float Bottom = -0.17f;
            const float Top = 0.29f;
            Vector3[][] rings = new Vector3[Levels + 1][];
            for (int level = 0; level <= Levels; level++)
            {
                float up = (float)level / Levels;
                float height = HorrorMath.Lerp(Bottom, Top, 1f - MathF.Pow(1f - up, 1.5f));
                float opening = 1.02f * MathF.Sqrt(MathF.Max(0f, 1f - MathF.Pow((height - 0.05f) / 0.185f, 2f)));
                float crown = MathF.Sqrt(MathF.Max(0f, 1f - MathF.Pow(MathF.Max(0f, height + 0.02f) / (Top + 0.021f), 2.6f)));
                float neck = HorrorMath.Clamp01((-0.02f - height) / 0.15f);
                float width = ((0.205f - (0.015f * neck)) * crown) - inset;
                float depth = ((0.215f - (0.03f * neck)) * crown) - inset;
                float lean = -0.075f * MathF.Pow(HorrorMath.Clamp01((height - 0.02f) / 0.27f), 1.6f);
                Vector3[] ring = new Vector3[Around + 1];
                for (int i = 0; i <= Around; i++)
                {
                    float turn = Front + opening + (((MathF.PI * 2f) - (opening * 2f)) * i / Around);
                    float rim = MathF.Exp(-MathF.Min(i, Around - i) * 0.9f) * MathF.Min(1f, opening);
                    float ripple = 1f + (0.05f * neck * Folds(turn, 4.2f)) + (0.1f * rim);
                    ring[i] = new Vector3(width * ripple * MathF.Cos(turn), height, 0.01f + lean + (depth * ripple * MathF.Sin(turn)));
                }

                rings[level] = ring;
            }

            return rings;
        }

        private static void AddFace(List<HushFigurePart> parts)
        {
            parts.Add(new HushFigurePart(HushFigure.Head, new SolidMeshBuilder().Loft(SkullRings(), capped: true).Build(), HushFigureMaterial.Skin));
            SolidMeshBuilder hollows = new();
            SolidMeshBuilder eyes = new();
            foreach (float side in new[] { -1f, 1f })
            {
                hollows.Ellipsoid(new Vector3(side * EyeAcross, EyeHeight, -0.088f), new Vector3(0.054f, 0.058f, 0.044f), 16, 10);
                eyes.Ellipsoid(new Vector3(side * EyeAcross, EyeHeight, -0.111f), new Vector3(0.015f, 0.013f, 0.01f), 10, 8);
            }

            hollows.Ellipsoid(new Vector3(-0.009f, 0.045f, -0.134f), new Vector3(0.011f, 0.026f, 0.012f), 8, 6)
                .Ellipsoid(new Vector3(0.009f, 0.045f, -0.134f), new Vector3(0.011f, 0.026f, 0.012f), 8, 6)
                .Ellipsoid(new Vector3(0f, -0.025f, -0.07f), new Vector3(0.085f, 0.1f, 0.085f), 14, 8);
            parts.Add(new HushFigurePart(HushFigure.Head, hollows.Build(), HushFigureMaterial.Void));
            parts.Add(new HushFigurePart(HushFigure.Head, eyes.Build(), HushFigureMaterial.Eyes));

            SolidMeshBuilder upper = new();
            SolidMeshBuilder lower = new();
            for (int tooth = 0; tooth < 9; tooth++)
            {
                float across = (tooth - 4) / 4f;
                float x = 0.036f * across;
                float z = -0.122f + (0.022f * across * across);
                float length = 0.018f + (0.008f * MathF.Abs(MathF.Sin(tooth * 2.4f)));
                upper.Tube(6, (new Vector3(x, 0.012f, z), 0.0042f), (new Vector3(x, 0.012f - length, z - 0.003f), 0.0008f));
                Vector3 root = new Vector3(x * 0.92f, -0.06f, z + 0.006f) - HushFigure.Joints[HushFigure.Jaw].Pivot;
                lower.Tube(6, (root, 0.004f), (root + new Vector3(0f, length * 0.9f, -0.002f), 0.0008f));
            }

            parts.Add(new HushFigurePart(HushFigure.Head, upper.Build(), HushFigureMaterial.Claw));
            parts.Add(new HushFigurePart(HushFigure.Jaw, lower.Build(), HushFigureMaterial.Claw));
            Vector3 mouth = new Vector3(0f, -0.055f, -0.055f) - HushFigure.Joints[HushFigure.Jaw].Pivot;
            parts.Add(new HushFigurePart(HushFigure.Jaw, new SolidMeshBuilder().Ellipsoid(mouth, new Vector3(0.082f, 0.02f, 0.1f), 14, 8).Build(), HushFigureMaterial.Void));
            parts.Add(new HushFigurePart(HushFigure.Jaw, new SolidMeshBuilder().Loft(JawRings(), capped: true).Build(), HushFigureMaterial.Skin));
        }

        private static Vector3[][] SkullRings()
        {
            (float Height, float Width, float Face, float Back)[] profile =
            {
                (0.01f, 0.05f, 0.118f, 0.02f),
                (0.02f, 0.056f, 0.128f, 0.05f),
                (0.04f, 0.064f, 0.13f, 0.07f),
                (0.06f, 0.078f, 0.129f, 0.085f),
                (0.075f, 0.083f, 0.126f, 0.095f),
                (0.095f, 0.08f, 0.122f, 0.1f),
                (0.12f, 0.08f, 0.134f, 0.105f),
                (0.135f, 0.083f, 0.136f, 0.108f),
                (0.16f, 0.085f, 0.126f, 0.108f),
                (0.19f, 0.076f, 0.105f, 0.1f),
                (0.215f, 0.056f, 0.074f, 0.076f),
                (0.23f, 0.026f, 0.03f, 0.036f),
            };
            const int Steps = 4;
            Vector3[][] rings = new Vector3[((profile.Length - 1) * Steps) + 1][];
            for (int i = 0; i < rings.Length; i++)
            {
                (float Height, float Width, float Face, float Back) low = profile[Math.Min(i / Steps, profile.Length - 2)];
                (float Height, float Width, float Face, float Back) high = profile[Math.Min(i / Steps, profile.Length - 2) + 1];
                float share = (i - (Math.Min(i / Steps, profile.Length - 2) * Steps)) / (float)Steps;
                float height = HorrorMath.Lerp(low.Height, high.Height, share);
                float width = HorrorMath.Lerp(low.Width, high.Width, share);
                float face = HorrorMath.Lerp(low.Face, high.Face, share);
                float back = HorrorMath.Lerp(low.Back, high.Back, share);
                rings[i] = SolidMeshBuilder.Ring(64, turn =>
                {
                    float forward = -MathF.Sin(turn);
                    float across = width * MathF.Cos(turn);
                    float depth = forward > 0f ? face * forward : back * forward;
                    if (forward > 0f)
                    {
                        float eye = Bump((MathF.Abs(across) - EyeAcross) / 0.027f, (height - EyeHeight) / 0.028f);
                        float cheek = Bump((MathF.Abs(across) - 0.056f) / 0.02f, (height - 0.035f) / 0.022f);
                        float brow = Bump((MathF.Abs(across) - 0.038f) / 0.03f, (height - 0.131f) / 0.012f);
                        float nose = Bump(across / 0.01f, (height - 0.066f) / 0.02f);
                        depth += (0.012f * nose) + (0.008f * brow) - (0.035f * eye) - (0.02f * cheek);
                    }

                    return new Vector3(across, height, -depth);
                });
            }

            return rings;
        }

        private static float Bump(float x, float y)
        {
            float distance = (x * x) + (y * y);
            return MathF.Exp(-distance * distance);
        }

        private static Vector3[][] JawRings()
        {
            Vector3 pivot = HushFigure.Joints[HushFigure.Jaw].Pivot;
            (float Height, float Width, float Face)[] profile = { (-0.105f, 0.02f, 0.1f), (-0.095f, 0.032f, 0.112f), (-0.075f, 0.043f, 0.118f), (-0.055f, 0.05f, 0.114f) };
            Vector3[][] rings = new Vector3[profile.Length][];
            for (int i = 0; i < profile.Length; i++)
            {
                (float height, float width, float face) = profile[i];
                rings[i] = SolidMeshBuilder.Ring(24, turn =>
                {
                    float forward = -MathF.Sin(turn);
                    return new Vector3(width * MathF.Cos(turn), height, forward > 0f ? -face * forward : -0.03f * forward) - pivot;
                });
            }

            return rings;
        }

        private static void AddArm(List<HushFigurePart> parts, int shoulder, int elbow, float reach, float seed)
        {
            AddCloth(parts, shoulder, (turn, down, inset) =>
            {
                float shoulderCap = 1f - MathF.Pow(1f - MathF.Min(1f, down * 5f), 2f);
                float radius = MathF.Max(0.004f, (HorrorMath.Lerp(0.115f, 0.088f, down) * MathF.Sqrt(shoulderCap)) - inset) + (0.008f * MathF.Min(1f, down * 5f) * Folds(turn + (down * 2f), seed));
                return new Vector3(radius * MathF.Cos(turn), HorrorMath.Lerp(0.09f, -0.6f, down), radius * MathF.Sin(turn));
            });
            AddCloth(parts, elbow, (turn, down, inset) =>
            {
                float radius = HorrorMath.Lerp(0.09f, 0.15f, down * down) - inset + (0.014f * down * Folds(turn, seed + 1f));
                float droop = MathF.Max(0f, MathF.Sin(turn)) * 0.1f * down * down;
                return new Vector3(radius * 0.85f * MathF.Cos(turn), HorrorMath.Lerp(0.05f, -0.46f + (0.13f * Tatters(turn, seed)), down) - droop, radius * MathF.Sin(turn));
            });

            SolidMeshBuilder hand = new SolidMeshBuilder()
                .Tube(8, (new Vector3(0f, -0.2f, 0f), 0.032f), (new Vector3(0f, -0.44f, 0f), 0.019f), (new Vector3(0f, -0.48f, 0f), 0.021f), (new Vector3(0f, -0.5f, 0f), 0.016f))
                .Ellipsoid(new Vector3(0f, -0.53f, 0f), new Vector3(0.066f, 0.1f, 0.032f), 14, 8);

            SolidMeshBuilder claws = new();
            for (int finger = 0; finger < Fingers.Length; finger++)
            {
                (float fan, float curl, float length) = Fingers[finger];
                AddFinger(hand, claws, new Vector3(-0.024f + (finger * 0.016f), -0.56f, 0f), fan, curl, length * reach);
            }

            AddFinger(hand, claws, new Vector3(-0.026f, -0.52f, -0.006f), -0.75f, 0.45f, 0.2f * reach);
            parts.Add(new HushFigurePart(elbow, hand.Build(), HushFigureMaterial.Skin));
            parts.Add(new HushFigurePart(elbow, claws.Build(), HushFigureMaterial.Claw));
        }

        private static void AddFinger(SolidMeshBuilder hand, SolidMeshBuilder claws, Vector3 start, float fan, float curl, float length)
        {
            Vector3 knuckle = Bone(start, fan, curl, length * 0.42f);
            Vector3 joint = Bone(knuckle, fan * 1.2f, curl + 0.35f, length * 0.33f);
            Vector3 tip = Bone(joint, fan * 1.3f, curl + 0.65f, length * 0.25f);
            hand.Tube(8, (start, 0.0105f), (Vector3.Lerp(start, knuckle, 0.5f), 0.0065f), (knuckle, 0.0095f), (Vector3.Lerp(knuckle, joint, 0.5f), 0.0055f), (joint, 0.008f), (tip, 0.0055f));
            Vector3 bend = Bone(tip, fan * 1.3f, curl + 0.85f, 0.03f);
            claws.Tube(8, (Vector3.Lerp(joint, tip, 0.9f), 0.005f), (tip, 0.0065f), (bend, 0.004f), (Bone(bend, fan * 1.3f, curl + 1.25f, 0.035f), 0.0006f));
        }

        private static Vector3 Bone(Vector3 start, float fan, float curl, float length)
        {
            return start + Vector3.Transform(new Vector3(0f, -length, 0f), HushFigure.Rotation(new Vector3(curl, 0f, fan)));
        }
    }
}
