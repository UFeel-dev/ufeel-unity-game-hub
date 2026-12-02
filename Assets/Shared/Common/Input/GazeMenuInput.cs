using System;
using GameHub.Platform;
using UFeel;

namespace GameHub.Common
{
    public sealed class GazeMenuInput
    {
        public const float SideZone = 0.5f;
        public const float OpenSeconds = 2f;
        public const float BlinkSeconds = 0.3f;
        public const float RestSeconds = 0.6f;

        private readonly GazeDwell step = new();

        private float openTime;
        private float lostTime;
        private float restTime;

        public bool IsOn { get; private set; }

        /// <summary>The gaze the menu follows, normalized to the screen with the origin top-left.</summary>
        public (float X, float Y)? Point { get; private set; }

        public int Direction => step.Direction;

        public float StepProgress => step.Progress;

        public float OpenProgress => openTime / OpenSeconds;

        public void Toggle()
        {
            IsOn = !IsOn;
            Point = null;
            step.Reset();
            openTime = 0f;
            lostTime = 0f;
            restTime = 0f;
        }

        public GazeAction Tick(float deltaTime)
        {
            if (!IsOn)
                return GazeAction.None;

            EyeTrackingResult eyes = HubServices.UFeel.EyeTracking;
            if (!eyes.IsTracked || eyes.AreEyesClosed)
            {
                Point = null;
                lostTime += deltaTime;
                if (lostTime >= BlinkSeconds)
                {
                    step.Reset();
                    openTime = 0f;
                }

                return GazeAction.None;
            }

            lostTime = 0f;
            Point = (0.5f + (eyes.GazeX * 0.5f), 0.5f + (eyes.GazeY * 0.5f));
            if (restTime > 0f)
            {
                restTime -= deltaTime;
                return GazeAction.None;
            }

            int side = Math.Abs(eyes.GazeX) >= SideZone ? Math.Sign(eyes.GazeX) : 0;
            int moved = step.Tick(side, deltaTime);
            if (side != 0)
            {
                openTime = 0f;
                return moved switch
                {
                    < 0 => GazeAction.Previous,
                    > 0 => GazeAction.Next,
                    _ => GazeAction.None,
                };
            }

            openTime += deltaTime;
            if (openTime < OpenSeconds)
                return GazeAction.None;

            openTime = 0f;
            restTime = RestSeconds;
            return GazeAction.Open;
        }
    }
}
