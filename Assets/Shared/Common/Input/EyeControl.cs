using System;
using GameHub.Platform;

namespace GameHub.Common
{
    public static class EyeControl
    {
        private const float MaxStep = 0.1f;

        private static GazeMenuInput input = new();
        private static object? reservedBy;
        private static GazeAction action;
        private static long frame = -1;
        private static long listenFrame = -2;
        private static long watchFrame = -2;
        private static float time;

        public static bool IsOn => GameSettings.EyeControl;

        public static bool IsListening => IsOn && HubServices.Clock.Frame - listenFrame <= 1;

        public static bool Back => IsListening && Read() == GazeAction.Back;

        public static bool CanPause => IsWatching && !IsListening;

        public static bool PauseHeld => CanPause && Read() == GazeAction.Back;

        private static bool IsWatching => IsOn && reservedBy == null && HubServices.Clock.Frame - watchFrame <= 1;

        public static GazeMenuInput Current
        {
            get
            {
                Update();
                return input;
            }
        }

        public static void Listen() => listenFrame = HubServices.Clock.Frame;

        /// <summary>Reads only the pause gesture, for a room that shows no menu.</summary>
        public static void Watch() => watchFrame = HubServices.Clock.Frame;

        /// <summary>Turns the pause gesture off while a game gives closed eyes another meaning.</summary>
        public static void Reserve(object owner) => reservedBy = owner;

        public static void Unreserve(object owner)
        {
            if (reservedBy == owner)
                reservedBy = null;
        }

        /// <summary>Returns the action of this frame to its first caller only.</summary>
        public static GazeAction Take()
        {
            if (!IsListening)
                return GazeAction.None;

            GazeAction taken = Read();
            if (taken != GazeAction.Back)
                action = GazeAction.None;
            return taken;
        }

        public static void Reset()
        {
            input = new GazeMenuInput();
            reservedBy = null;
            action = GazeAction.None;
            frame = -1;
            listenFrame = -2;
            watchFrame = -2;
            time = 0f;
        }

        private static GazeAction Read()
        {
            Update();
            return action;
        }

        private static void Update()
        {
            IGameClock clock = HubServices.Clock;
            if (frame == clock.Frame || (!IsListening && !IsWatching))
                return;

            if (clock.Frame - frame > 2)
                input.Rest();

            frame = clock.Frame;
            float deltaTime = Math.Clamp(clock.UnscaledTime - time, 0f, MaxStep);
            time = clock.UnscaledTime;
            bool wasReady = input.CloseProgress >= 1f;
            action = input.Tick(deltaTime, IsListening ? GazeMenuInput.BackSeconds : GazeMenuInput.PauseSeconds);
            if (IsListening && !wasReady && input.CloseProgress >= 1f)
                HubServices.Sounds.Play(SoundCue.MenuMove);
        }
    }
}
