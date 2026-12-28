using UnityEngine;
using NumericsVector3 = System.Numerics.Vector3;

namespace GameHub.Horror
{
    public static class HushSpace
    {
        public static Vector3 ToUnity(this NumericsVector3 point) => new(point.X, point.Y, -point.Z);

        public static NumericsVector3 ToShared(this Vector3 point) => new(point.x, point.y, -point.z);

        public static Vector3 Size(NumericsVector3 size) => new(size.X, size.Y, size.Z);

        public static Quaternion Yaw(float yaw) => Quaternion.Euler(0f, -yaw * Mathf.Rad2Deg, 0f);

        public static Quaternion Euler(NumericsVector3 euler) => Quaternion.Euler(-euler.X * Mathf.Rad2Deg, -euler.Y * Mathf.Rad2Deg, euler.Z * Mathf.Rad2Deg);

        public static float SharedYaw(Transform transform) => -Mathf.DeltaAngle(0f, transform.eulerAngles.y) * Mathf.Deg2Rad;
    }
}
