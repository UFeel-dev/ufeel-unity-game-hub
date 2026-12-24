using System;
using GameHub.Platform;
using UFeel;

namespace GameHub.Common
{
    public static class HandControl
    {
        public const float MouseSeconds = 1f;
        public const float GamePauseSeconds = 1f;

        private const float MoveThreshold = 0.004f;
        private const float MaxStep = 0.1f;

        private static HandMenuInput input = new();
        private static object? game;
        private static object? reservedBy;
        private static long frame = -1;
        private static long listenFrame = -2;
        private static long watchFrame = -2;
        private static float time;
        private static float mouseUntil;
        private static (float X, float Y) anchor;
        private static bool moved;
        private static float fistTime;
        private static float openTime;
        private static bool fistPauses;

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

        public static bool CanPause => IsWatching && !IsListening;

        public static bool PauseHeld => CanPause && ((Current.IsAwake && input.Back) || fistPauses);

        private static bool IsWatching => IsOn && reservedBy == null && HubServices.Clock.Frame - watchFrame <= 1;

        public static int DragSteps => Point != null ? input.DragSteps : 0;

        public static void Listen() => listenFrame = HubServices.Clock.Frame;

        /// <summary>Reads only the pause gesture, for a room that shows no menu.</summary>
        public static void Watch() => watchFrame = HubServices.Clock.Frame;

        /// <summary>Turns the pause gesture off while a game uses the hands itself.</summary>
        public static void Reserve(object owner) => reservedBy = owner;

        public static void Unreserve(object owner)
        {
            if (reservedBy == owner)
                reservedBy = null;
        }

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
            reservedBy = null;
            frame = -1;
            listenFrame = -2;
            watchFrame = -2;
            time = 0f;
            mouseUntil = 0f;
            moved = false;
            fistTime = 0f;
            openTime = 0f;
            fistPauses = false;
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

            fistPauses = false;
            if (!IsListening && !IsWatching)
                return;

            input.Tick(deltaTime, HubServices.UFeel.HandTracking);
            TickGameFist(deltaTime, HubServices.UFeel.HandTracking);
            moved = false;
            if (input.Point is not { } point || (MathF.Abs(point.X - anchor.X) < MoveThreshold && MathF.Abs(point.Y - anchor.Y) < MoveThreshold))
                return;

            anchor = point;
            moved = true;
        }

        // * a game that shows the hands reads the fist of either one, without the palm that wakes the pointer
        private static void TickGameFist(float deltaTime, HandTrackingResult hands)
        {
            if (game == null || IsListening)
            {
                fistTime = 0f;
                return;
            }

            bool closed = false;
            foreach (Hand hand in hands.Hands)
                closed |= hand.Gesture == HandGesture.Fist && !hand.IsPinching;

            openTime = closed ? 0f : openTime + deltaTime;
            if (openTime >= HandMenuInput.GapSeconds)
                fistTime = 0f;
            if (!closed)
                return;

            bool waiting = fistTime < GamePauseSeconds;
            fistTime += deltaTime;
            fistPauses = waiting && fistTime >= GamePauseSeconds;
        }
    }
}
