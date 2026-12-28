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
        public static readonly Vector3 EyeOffset = new(0f, 0.095f, -0.14f);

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

        public static IReadOnlyList<HushFigurePart> Parts { get; } = HushFigureShape.Build();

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
    }
}
