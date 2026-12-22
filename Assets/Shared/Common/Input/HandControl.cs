using System;
using GameHub.Platform;
using UFeel;

namespace GameHub.Common
{
    public static class HandControl
    {
        public const float MouseSeconds = 1f;

        private const float MoveThreshold = 0.004f;
        private const float MaxStep = 0.1f;

        private static HandMenuInput input = new();
        private static object? game;
        private static long frame = -1;
        private static long listenFrame = -2;
        private static float time;
        private static float mouseUntil;
        private static (float X, float Y) anchor;
        private static bool moved;

        public static bool IsOn => game != null || GameSettings.HandControl;

        public static bool IsListening => IsOn && HubServices.Clock.Frame - listenFrame <= 1;

        public static bool IsAwake => IsListening && Current.IsAwake;

        public static HandMenuInput Current
        {
            get
            {
                Update();
                return input;
            }
        }

        public static (float X, float Y)? Point => IsAwake && HubServices.Clock.UnscaledTime >= mouseUntil ? input.Point : null;

        public static bool Moved => Point != null && moved;

        public static bool Pressed => Point != null && input.Pressed;

        public static bool Held => Point != null && input.Held;

        public static bool Back => IsAwake && input.Back;

        public static int DragSteps => Point != null ? input.DragSteps : 0;

        public static void Listen() => listenFrame = HubServices.Clock.Frame;

        public static void YieldToMouse() => mouseUntil = HubServices.Clock.UnscaledTime + MouseSeconds;

        public static void Require(object owner) => game = owner;

        public static void Release(object owner)
        {
            if (game == owner)
                game = null;
        }

        public static void Reset()
        {
            input = new HandMenuInput();
            game = null;
            frame = -1;
            listenFrame = -2;
            time = 0f;
            mouseUntil = 0f;
            moved = false;
        }

        private static void Update()
        {
            IGameClock clock = HubServices.Clock;
            if (frame == clock.Frame)
                return;

            frame = clock.Frame;
            float deltaTime = Math.Clamp(clock.UnscaledTime - time, 0f, MaxStep);
            time = clock.UnscaledTime;
            if (!IsOn)
            {
                input.Sleep();
                return;
            }

            if (!IsListening)
                return;

            input.Tick(deltaTime, HubServices.UFeel.HandTracking);
            moved = false;
            if (input.Point is not { } point || (MathF.Abs(point.X - anchor.X) < MoveThreshold && MathF.Abs(point.Y - anchor.Y) < MoveThreshold))
                return;

            anchor = point;
            moved = true;
        }
    }
}
