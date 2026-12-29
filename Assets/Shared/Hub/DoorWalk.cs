using System;
using System.Numerics;

namespace GameHub.Hub
{
    public enum RoomState
    {
        Closed,
        Loading,
        Open,
    }

    public readonly struct DoorWalkView
    {
        public Vector2 Position { get; init; }

        public bool Climbed { get; init; }

        public bool StairsReady { get; init; }

        public bool AtDoor { get; init; }

        public RoomState Room { get; init; }

        public bool Entered { get; init; }

        public Vector2? Arrival { get; init; }
    }

    public sealed class DoorWalk
    {
        public const float StairsFoot = 10.2f;
        public const float DoorFront = 19.7f;
        public const float Inside = 23f;

        public const float ConsoleDepth = 2.2f;

        private const float ConsoleReach = 1.3f;
        private const float ConsoleLane = 1.6f;
        private const float StairsHalfWidth = 0.8f;
        private const float Lane = 1.6f;
        private const float Reach = 0.25f;
        private const float StuckSeconds = 2.5f;
        private const float StuckDistance = 0.3f;

        private Vector2 anchor;
        private float stillTime;
        private bool climbing;
        private bool asked;

        public bool IsWalking { get; private set; }

        public void Start()
        {
            IsWalking = true;
            climbing = false;
            asked = false;
            stillTime = 0f;
        }

        public void Stop() => IsWalking = false;

        public Vector2 Tick(float deltaTime, in DoorWalkView view, out bool openDoor)
        {
            openDoor = false;
            if (!IsWalking)
                return Vector2.Zero;

            Vector2? target = Target(view, ref openDoor);
            if (target is not { } point || !IsWalking)
            {
                stillTime = 0f;
                return Vector2.Zero;
            }

            Vector2 way = point - view.Position;
            if (way.Length() < Reach)
            {
                stillTime = 0f;
                if (view.Entered)
                    Stop();
                return Vector2.Zero;
            }

            if (IsStuck(deltaTime, view.Position))
            {
                Stop();
                return Vector2.Zero;
            }

            return Vector2.Normalize(way);
        }

        private Vector2? Target(in DoorWalkView view, ref bool openDoor)
        {
            if (view.Entered)
                return view.Arrival ?? new Vector2(0f, Inside);
            if (view.Room == RoomState.Open)
                return climbing || view.Climbed ? new Vector2(0f, Inside) : Approach(view);
            if (view.Room == RoomState.Loading)
                return null;

            if (asked)
            {
                Stop();
                return null;
            }

            if (!climbing && !view.Climbed)
                return Approach(view);

            if (!view.StairsReady)
                return null;

            climbing = true;
            if (view.AtDoor && view.Position.Y >= DoorFront - Reach)
            {
                asked = true;
                openDoor = true;
                return null;
            }

            return new Vector2(0f, DoorFront);
        }

        private Vector2? Approach(in DoorWalkView view)
        {
            Vector2 foot = new(0f, StairsFoot);
            Vector2 position = view.Position;
            if (position.Y > StairsFoot + Reach && MathF.Abs(position.X) >= StairsHalfWidth)
            {
                float side = position.X < 0f ? -Lane : Lane;
                return MathF.Abs(position.X) < Lane - Reach ? new Vector2(side, position.Y) : new Vector2(position.X, StairsFoot);
            }

            if (Vector2.Distance(position, foot) >= Reach)
                return IsBehindConsole(position, foot) ? new Vector2(position.X < 0f ? -ConsoleLane : ConsoleLane, ConsoleDepth) : foot;

            climbing = view.StairsReady;
            return climbing ? new Vector2(0f, DoorFront) : null;
        }

        private static bool IsBehindConsole(Vector2 position, Vector2 foot)
        {
            Vector2 console = new(0f, ConsoleDepth);
            Vector2 way = foot - position;
            float along = Vector2.Dot(console - position, way) / way.LengthSquared();
            return along > 0f && Vector2.Distance(position + (way * along), console) < ConsoleReach;
        }

        private bool IsStuck(float deltaTime, Vector2 position)
        {
            if (stillTime <= 0f || Vector2.Distance(position, anchor) > StuckDistance)
            {
                anchor = position;
                stillTime = 0f;
            }

            stillTime += deltaTime;
            return stillTime > StuckSeconds;
        }
    }
}
