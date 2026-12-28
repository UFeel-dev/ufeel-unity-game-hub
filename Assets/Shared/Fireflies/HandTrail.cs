using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Fireflies
{
    public sealed class HandTrail
    {
        public const float WaveDistance = 280f;
        public const float WaveSpeed = 1400f;

        private const float Seconds = 0.45f;

        private readonly List<(float Age, Vector2 Position)> points = new();

        public float AwayTime { get; set; }

        public float OpenTime { get; set; }

        public bool IsSeen { get; set; }

        public void Age(float deltaTime)
        {
            for (int i = 0; i < points.Count; i++)
                points[i] = (points[i].Age + deltaTime, points[i].Position);
            points.RemoveAll(point => point.Age > Seconds);
        }

        public void Follow(Vector2 position) => points.Add((0f, position));

        public Vector2? Wave()
        {
            Vector2 position = points[^1].Position;
            foreach ((float age, Vector2 start) in points)
            {
                float distance = Vector2.Distance(start, position);
                if (distance >= WaveDistance && distance >= WaveSpeed * age)
                    return start;
            }

            return null;
        }
    }
}
