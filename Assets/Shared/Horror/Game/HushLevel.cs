using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Horror
{
    // Godot axes: Y up and yaw 0 facing -Z. Unity flips Z.
    public sealed class HushLevel
    {
        public const float FuseBoxGlowHeight = 0.5f;

        private static readonly Rgba LampColor = new(1f, 0.72f, 0.45f);

        private HushLevel(
            IReadOnlyList<HushBox> boxes,
            IReadOnlyList<HushLight> lights,
            IReadOnlyList<HushProp> props,
            IReadOnlyList<Vector3> roamPoints,
            Vector3 spawn,
            float spawnYaw,
            Vector3 candle,
            Vector3 monsterHome)
        {
            Boxes = boxes;
            Lights = lights;
            Props = props;
            RoamPoints = roamPoints;
            Spawn = spawn;
            SpawnYaw = spawnYaw;
            Candle = candle;
            MonsterHome = monsterHome;
        }

        public static HushLevel House { get; } = BuildHouse();

        public static IReadOnlyList<HushBox> WardrobeParts { get; } = BuildWardrobe();

        public IReadOnlyList<HushBox> Boxes { get; }

        public IReadOnlyList<HushLight> Lights { get; }

        public IReadOnlyList<HushProp> Props { get; }

        public IReadOnlyList<Vector3> RoamPoints { get; }

        public Vector3 Spawn { get; }

        public float SpawnYaw { get; }

        public Vector3 Candle { get; }

        public Vector3 MonsterHome { get; }

        public static Vector3 Rotate(Vector3 offset, float yaw)
        {
            float cos = MathF.Cos(yaw);
            float sin = MathF.Sin(yaw);
            return new Vector3((offset.X * cos) + (offset.Z * sin), offset.Y, (offset.Z * cos) - (offset.X * sin));
        }

        public static Vector3 Forward(float yaw) => Rotate(-Vector3.UnitZ, yaw);

        private static HushBox Box(string name, float x, float y, float z, float width, float height, float depth, HushSurface surface)
        {
            return new HushBox(name, new Vector3(x, y, z), new Vector3(width, height, depth), surface);
        }

        private static HushLevel BuildHouse()
        {
            HushBox[] boxes =
            {
                Box("Floor", 0f, -0.1f, -2f, 16f, 0.2f, 12f, HushSurface.Floor),
                Box("Ceiling", 0f, 3.1f, -2f, 16f, 0.2f, 12f, HushSurface.Wall),
                Box("WallNorth", 0f, 1.5f, -8f, 16f, 3f, 0.2f, HushSurface.Wall),
                Box("WallSouth", 0f, 1.5f, 4f, 16f, 3f, 0.2f, HushSurface.Wall),
                Box("WallWest", -8f, 1.5f, -2f, 0.2f, 3f, 12f, HushSurface.Wall),
                Box("WallEast", 8f, 1.5f, -2f, 0.2f, 3f, 12f, HushSurface.Wall),
                Box("HallWallWest", -6.35f, 1.5f, -4f, 3.3f, 3f, 0.2f, HushSurface.Wall),
                Box("HallWallMiddle", 0f, 1.5f, -4f, 6.6f, 3f, 0.2f, HushSurface.Wall),
                Box("HallWallEast", 6.35f, 1.5f, -4f, 3.3f, 3f, 0.2f, HushSurface.Wall),
                Box("HallLintelWest", -4f, 2.6f, -4f, 1.4f, 0.8f, 0.2f, HushSurface.Wall),
                Box("HallLintelEast", 4f, 2.6f, -4f, 1.4f, 0.8f, 0.2f, HushSurface.Wall),
                Box("DividerNorth", 0f, 1.5f, -2.35f, 0.2f, 3f, 3.3f, HushSurface.Wall),
                Box("DividerSouth", 0f, 1.5f, 2.35f, 0.2f, 3f, 3.3f, HushSurface.Wall),
                Box("DividerLintel", 0f, 2.6f, 0f, 0.2f, 0.8f, 1.4f, HushSurface.Wall),
                Box("Table", -5f, 0.4f, -2f, 1.2f, 0.8f, 0.7f, HushSurface.Wood),
                Box("Cabinet", -2f, 0.4f, 3.6f, 1f, 0.8f, 0.5f, HushSurface.Wood),
                Box("Crate", 6.5f, 0.35f, 3f, 0.7f, 0.7f, 0.7f, HushSurface.Wood),
                Box("HallTable", -7.4f, 0.4f, -6f, 0.6f, 0.8f, 0.6f, HushSurface.Wood),
                Box("FuseBox", 6.5f, 1.4f, -7.8f, 0.6f, 0.8f, 0.2f, HushSurface.Metal),
                Box("ExitDoor", 7.87f, 1.1f, -6f, 0.06f, 2.2f, 1.2f, HushSurface.Door),
                Box("ExitHandle", 7.82f, 1.05f, -5.55f, 0.06f, 0.04f, 0.16f, HushSurface.Metal),
            };

            HushLight[] lights =
            {
                new("CandleLight", new Vector3(-5f, 1.1f, -2f), LampColor, 1.6f, 5f),
                new("LampWest", new Vector3(-4f, 2.8f, 0.5f), LampColor, 1.2f, 7f),
                new("LampEast", new Vector3(4f, 2.8f, 0f), LampColor, 1.2f, 7f),
                new("HallWest", new Vector3(-5f, 2.8f, -6f), LampColor, 0.9f, 6f),
                new("HallEast", new Vector3(4f, 2.8f, -6f), LampColor, 0.9f, 6f),
            };

            const float quarter = MathF.PI / 2f;
            HushProp[] props =
            {
                new("FuseKitchen", HushInteraction.Fuse, new Vector3(-2f, 0.91f, 3.5f)),
                new("FuseStore", HushInteraction.Fuse, new Vector3(6.5f, 0.76f, 3f)),
                new("FuseHall", HushInteraction.Fuse, new Vector3(-7.4f, 0.86f, -6f), quarter),
                new("WardrobeWest", HushInteraction.Wardrobe, new Vector3(-7.5f, 0f, 1.5f), quarter),
                new("WardrobeEast", HushInteraction.Wardrobe, new Vector3(7.5f, 0f, 1.5f), -quarter),
                new("WardrobeHall", HushInteraction.Wardrobe, new Vector3(-2f, 0f, -7.5f)),
                new("FuseBoxSwitch", HushInteraction.FuseBox, new Vector3(6.5f, 1.4f, -7.6f)),
                new("ExitSwitch", HushInteraction.Exit, new Vector3(7.6f, 1.2f, -6f)),
            };

            Vector3[] roamPoints =
            {
                new(-5f, 0f, -6f),
                new(0f, 0f, -6f),
                new(6f, 0f, -6f),
                new(5f, 0f, 2f),
                new(2f, 0f, -2f),
                new(-3f, 0f, 2f),
            };

            return new HushLevel(boxes, lights, props, roamPoints, new Vector3(-5f, 0f, 1.5f), 0f, new Vector3(-5f, 0.9f, -2f), new Vector3(6f, 0f, -6f));
        }

        private static List<HushBox> BuildWardrobe()
        {
            List<HushBox> parts = new()
            {
                Box("Back", 0f, 1.15f, -0.37f, 1.2f, 2.3f, 0.06f, HushSurface.Wardrobe),
                Box("Left", -0.57f, 1.15f, 0f, 0.06f, 2.3f, 0.8f, HushSurface.Wardrobe),
                Box("Right", 0.57f, 1.15f, 0f, 0.06f, 2.3f, 0.8f, HushSurface.Wardrobe),
                Box("Top", 0f, 2.27f, 0f, 1.2f, 0.06f, 0.8f, HushSurface.Wardrobe),
                Box("Bottom", 0f, 0.03f, 0f, 1.2f, 0.06f, 0.8f, HushSurface.Wardrobe),
                Box("Lower", 0f, 0.525f, 0.37f, 1.08f, 1.05f, 0.06f, HushSurface.Wardrobe),
                Box("Upper", 0f, 1.95f, 0.37f, 1.08f, 0.7f, 0.06f, HushSurface.Wardrobe),
            };

            for (int slat = 0; slat < 4; slat++)
                parts.Add(Box($"Slat{slat + 1}", 0f, 1.095f + (slat * 0.14f), 0.37f, 1.08f, 0.09f, 0.06f, HushSurface.Wardrobe));

            return parts;
        }
    }
}
