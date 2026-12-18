using System;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Horror
{
    // Godot axes, facing -Z. Joint rotations are Euler angles applied Z, then X, then Y.
    public static class HushFigure
    {
        public const int Hips = 0;
        public const int Spine = 1;
        public const int Neck = 2;
        public const int Head = 3;
        public const int Jaw = 4;
        public const int ShoulderLeft = 5;
        public const int ElbowLeft = 6;
        public const int ShoulderRight = 7;
        public const int ElbowRight = 8;
        public const int HipLeft = 9;
        public const int KneeLeft = 10;
        public const int HipRight = 11;
        public const int KneeRight = 12;

        public static readonly Vector3 CrownOffset = new(0f, 0.27f, 0f);
        public static readonly Vector3 EyeOffset = new(0f, 0.14f, -0.14f);

        public static IReadOnlyList<HushJoint> Joints { get; } = new HushJoint[]
        {
            new("Hips", -1, new Vector3(0f, 1f, 0f)),
            new("Spine", Hips, new Vector3(0f, 0.05f, 0f)),
            new("Neck", Spine, new Vector3(0f, 0.62f, 0f)),
            new("Head", Neck, new Vector3(0f, 0.22f, 0f)),
            new("Jaw", Head, new Vector3(0f, 0.04f, -0.05f)),
            new("ShoulderLeft", Spine, new Vector3(-0.32f, 0.56f, 0f)),
            new("ElbowLeft", ShoulderLeft, new Vector3(0f, -0.55f, 0f)),
            new("ShoulderRight", Spine, new Vector3(0.32f, 0.56f, 0f)),
            new("ElbowRight", ShoulderRight, new Vector3(0f, -0.55f, 0f)),
            new("HipLeft", Hips, new Vector3(-0.11f, -0.02f, 0f)),
            new("KneeLeft", HipLeft, new Vector3(0f, -0.48f, 0f)),
            new("HipRight", Hips, new Vector3(0.11f, -0.02f, 0f)),
            new("KneeRight", HipRight, new Vector3(0f, -0.48f, 0f)),
        };

        private static readonly (float Fan, float Curl, float Length)[] Fingers =
        {
            (-0.28f, 0.2f, 0.3f),
            (-0.08f, 0.3f, 0.38f),
            (0.1f, 0.25f, 0.36f),
            (0.3f, 0.15f, 0.28f),
        };

        public static IReadOnlyList<HushFigurePart> Parts { get; } = BuildParts();

        public static int JointCount => Joints.Count;

        public static Matrix4x4 Rotation(Vector3 euler)
        {
            return Matrix4x4.CreateRotationZ(euler.Z) * Matrix4x4.CreateRotationX(euler.X) * Matrix4x4.CreateRotationY(euler.Y);
        }

        public static Vector3 Point(IReadOnlyList<Vector3> pose, int joint, Vector3 local)
        {
            Vector3 point = local;
            for (int current = joint; current >= 0; current = Joints[current].Parent)
                point = Vector3.Transform(point, Rotation(pose[current])) + Joints[current].Pivot;
            return point;
        }

        private static List<HushFigurePart> BuildParts()
        {
            List<HushFigurePart> parts = new()
            {
                Part(Head, HushShape.Sphere, 0f, 0.08f, 0.02f, 0.42f, 0.38f, 0.42f, HushFigureMaterial.Cloak),
                Part(Head, HushShape.Box, 0f, -0.06f, 0.04f, 0.4f, 0.22f, 0.36f, HushFigureMaterial.Cloak),
                Part(Head, HushShape.Sphere, 0f, 0.06f, -0.13f, 0.25f, 0.3f, 0.18f, HushFigureMaterial.Void),
                Part(Neck, HushShape.Capsule, 0f, 0.1f, 0f, 0.3f, 0.36f, 0.3f, HushFigureMaterial.Cloak),
                Part(Spine, HushShape.Capsule, 0f, 0.32f, 0.02f, 0.72f, 0.96f, 0.46f, HushFigureMaterial.Cloak),
                Part(Hips, HushShape.Cylinder, 0f, -0.47f, 0.02f, 0.66f, 0.94f, 0.5f, HushFigureMaterial.Cloak),
            };

            foreach (float side in new[] { -1f, 1f })
                parts.Add(Part(Head, HushShape.Sphere, side * 0.045f, EyeOffset.Y, -0.21f, 0.018f, 0.012f, 0.01f, HushFigureMaterial.Eyes));

            for (int strip = 0; strip < 11; strip++)
            {
                float angle = (strip + 0.5f) / 11f * MathF.PI * 2f;
                float length = 0.35f + (0.25f * MathF.Abs(MathF.Sin(strip * 2.7f)));
                float x = 0.33f * MathF.Sin(angle);
                float z = 0.02f + (0.25f * MathF.Cos(angle));
                parts.Add(new HushFigurePart(Hips, HushShape.Box, new Vector3(x, -0.97f + (length / 2f), z), new Vector3(0.1f, length, 0.02f), HushFigureMaterial.Cloak, new Vector3(-0.18f, angle, 0f)));
            }

            AddArm(parts, ShoulderLeft, ElbowLeft, 1.15f);
            AddArm(parts, ShoulderRight, ElbowRight, 1f);
            return parts;
        }

        private static void AddArm(List<HushFigurePart> parts, int shoulder, int elbow, float reach)
        {
            parts.Add(Part(shoulder, HushShape.Capsule, 0f, -0.26f, 0f, 0.2f, 0.66f, 0.2f, HushFigureMaterial.Cloak));
            parts.Add(Part(elbow, HushShape.Capsule, 0f, -0.22f, 0f, 0.2f, 0.5f, 0.2f, HushFigureMaterial.Cloak));
            parts.Add(Part(elbow, HushShape.Cylinder, 0f, -0.42f, 0f, 0.24f, 0.1f, 0.24f, HushFigureMaterial.Cloak));
            parts.Add(Part(elbow, HushShape.Sphere, 0f, -0.5f, 0f, 0.05f, 0.1f, 0.06f, HushFigureMaterial.Skin));
            for (int finger = 0; finger < Fingers.Length; finger++)
            {
                (float fan, float curl, float length) = Fingers[finger];
                Vector3 start = new(-0.022f + (finger * 0.015f), -0.54f, 0f);
                start = AddBone(parts, elbow, start, new Vector3(curl, 0f, fan), length * reach * 0.55f, 0.011f, HushFigureMaterial.Skin);
                start = AddBone(parts, elbow, start, new Vector3(curl + 0.45f, 0f, fan * 1.4f), length * reach * 0.45f, 0.009f, HushFigureMaterial.Skin);
                AddBone(parts, elbow, start, new Vector3(curl + 0.9f, 0f, fan * 1.6f), 0.045f, 0.008f, HushFigureMaterial.Claw);
            }
        }

        private static Vector3 AddBone(List<HushFigurePart> parts, int joint, Vector3 start, Vector3 rotation, float length, float thickness, HushFigureMaterial material)
        {
            Vector3 end = start + Vector3.Transform(new Vector3(0f, -length, 0f), Rotation(rotation));
            parts.Add(new HushFigurePart(joint, HushShape.Box, (start + end) / 2f, new Vector3(thickness, length, thickness), material, rotation));
            return end;
        }

        private static HushFigurePart Part(int joint, HushShape shape, float x, float y, float z, float width, float height, float depth, HushFigureMaterial material)
        {
            return new HushFigurePart(joint, shape, new Vector3(x, y, z), new Vector3(width, height, depth), material);
        }
    }
}
