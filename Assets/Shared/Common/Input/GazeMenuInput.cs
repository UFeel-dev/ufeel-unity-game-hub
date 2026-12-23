using System;
using GameHub.Platform;
using UFeel;

namespace GameHub.Common
{
    public sealed class GazeMenuInput
    {
        public const float GlanceOffset = 0.5f;
        public const float ReturnOffset = 0.15f;
        public const float GlanceSeconds = 1.2f;
        public const float CooldownSeconds = 0.5f;
        public const float SettleSeconds = 0.2f;
        public const float BaselineSeconds = 1.5f;
        public const float CloseSeconds = 1f;
        public const float BackSeconds = 3f;
        public const float PauseSeconds = 1.5f;

        private readonly DoubleBlink doubleBlink = new();
        private float? baseline;
        private float settleTime;
        private float glanceTime;
        private float cooldown;
        private float closedTime;
        private bool wentBack;

        /// <summary>The gaze relative to where the eyes rest, normalized to the screen with the origin top-left.</summary>
        public (float X, float Y)? Point { get; private set; }

        public int Direction { get; private set; }

        public float CloseProgress => wentBack ? 0f : Math.Min(closedTime / CloseSeconds, 1f);

        /// <summary>Starts over. Eyes already closed do nothing until they open again.</summary>
        public void Rest()
        {
            Point = null;
            closedTime = 0f;
            wentBack = true;
            doubleBlink.Reset();
            Restart();
        }

        public GazeAction Tick(float deltaTime, float backSeconds = BackSeconds)
        {
            EyeTrackingResult eyes = HubServices.UFeel.EyeTracking;
            if (!eyes.IsTracked)
            {
                Point = null;
                closedTime = 0f;
                doubleBlink.Reset();
                Restart();
                return GazeAction.None;
            }

            if (doubleBlink.Tick(Math.Max(eyes.LeftOpenness, eyes.RightOpenness), deltaTime) && !wentBack)
            {
                closedTime = 0f;
                wentBack = eyes.AreEyesClosed;
                Restart();
                return GazeAction.Open;
            }

            if (eyes.AreEyesClosed)
            {
                Restart();
                return TickClosed(deltaTime, backSeconds);
            }

            bool opens = !wentBack && closedTime >= CloseSeconds;
            closedTime = 0f;
            wentBack = false;
            if (opens)
                return GazeAction.Open;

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

        private GazeAction TickClosed(float deltaTime, float backSeconds)
        {
            closedTime += deltaTime;
            if (wentBack || closedTime < backSeconds)
                return GazeAction.None;

            wentBack = true;
            return GazeAction.Back;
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
