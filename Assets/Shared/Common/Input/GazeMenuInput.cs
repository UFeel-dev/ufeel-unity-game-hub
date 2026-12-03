using System;
using GameHub.Platform;
using UFeel;

namespace GameHub.Common
{
    public sealed class GazeMenuInput
    {
        public const float GlanceOffset = 0.35f;
        public const float ReturnOffset = 0.15f;
        public const float GlanceSeconds = 1.2f;
        public const float CooldownSeconds = 0.5f;
        public const float SettleSeconds = 0.2f;
        public const float BaselineSeconds = 1.5f;
        public const float CloseSeconds = 1f;

        private float? baseline;
        private float settleTime;
        private float glanceTime;
        private float cooldown;
        private float closedTime;
        private bool opened;

        public bool IsOn { get; private set; }

        /// <summary>The gaze relative to where the eyes rest, normalized to the screen with the origin top-left.</summary>
        public (float X, float Y)? Point { get; private set; }

        public int Direction { get; private set; }

        public float CloseProgress => Math.Min(closedTime / CloseSeconds, 1f);

        public void Toggle()
        {
            IsOn = !IsOn;
            Point = null;
            closedTime = 0f;
            opened = false;
            Restart();
        }

        public GazeAction Tick(float deltaTime)
        {
            if (!IsOn)
                return GazeAction.None;

            EyeTrackingResult eyes = HubServices.UFeel.EyeTracking;
            if (!eyes.IsTracked)
            {
                Point = null;
                closedTime = 0f;
                opened = false;
                Restart();
                return GazeAction.None;
            }

            if (eyes.AreEyesClosed)
            {
                Restart();
                return TickClosed(deltaTime);
            }

            closedTime = 0f;
            opened = false;
            if (settleTime < SettleSeconds)
            {
                settleTime += deltaTime;
                Point = (0.5f, 0.5f + (eyes.GazeY * 0.5f));
                return GazeAction.None;
            }

            float rest = baseline ?? eyes.GazeX;
            float offset = eyes.GazeX - rest;
            Point = (0.5f + (offset * 0.5f), 0.5f + (eyes.GazeY * 0.5f));
            if (cooldown > 0f)
            {
                cooldown -= deltaTime;
                return GazeAction.None;
            }

            if (Direction != 0)
                return TickGlance(eyes.GazeX, offset, deltaTime);

            if (Math.Abs(offset) >= GlanceOffset)
            {
                Direction = Math.Sign(offset);
                glanceTime = 0f;
                baseline = rest;
                return GazeAction.None;
            }

            baseline = rest + (offset * (1f - MathF.Exp(-deltaTime / BaselineSeconds)));
            return GazeAction.None;
        }

        private GazeAction TickGlance(float gazeX, float offset, float deltaTime)
        {
            glanceTime += deltaTime;
            if (offset * Direction <= ReturnOffset)
            {
                int side = Direction;
                Direction = 0;
                cooldown = CooldownSeconds;
                return side < 0 ? GazeAction.Previous : GazeAction.Next;
            }

            if (glanceTime > GlanceSeconds)
            {
                Direction = 0;
                baseline = gazeX;
            }

            return GazeAction.None;
        }

        private GazeAction TickClosed(float deltaTime)
        {
            closedTime += deltaTime;
            if (opened || closedTime < CloseSeconds)
                return GazeAction.None;

            opened = true;
            return GazeAction.Open;
        }

        private void Restart()
        {
            baseline = null;
            settleTime = 0f;
            glanceTime = 0f;
            cooldown = 0f;
            Direction = 0;
        }
    }
}
