using System;
using GameHub.Common;
using GameHub.Platform;
using UFeel;

namespace GameHub.Car
{
    public sealed class GazeDriving
    {
        public const float CruiseShare = 0.6f;
        public const float ReverseDelay = 1.2f;
        public const float LostSeconds = 0.5f;

        private const float SteeringFollow = 6f;

        private readonly DoubleBlink doubleBlink = new();
        private float lookDownTime;
        private float blindTime;

        public float Throttle { get; private set; }

        public float Steering { get; private set; }

        public (float X, float Y)? Gaze { get; private set; }

        public bool IsStopped { get; private set; }

        public float ReverseProgress => lookDownTime < ReverseDelay ? lookDownTime / ReverseDelay : 0f;

        public void Reset()
        {
            IsStopped = false;
            blindTime = 0f;
            ForgetBlinks();
            Release();
        }

        public void ForgetBlinks() => doubleBlink.Reset();

        public void Tick(float deltaTime)
        {
            EyeTrackingResult eyes = HubServices.UFeel.EyeTracking;
            if (!eyes.IsTracked)
                doubleBlink.Reset();
            else if (doubleBlink.Tick(Math.Max(eyes.LeftOpenness, eyes.RightOpenness), deltaTime))
                IsStopped = !IsStopped;

            if (!eyes.IsTracked || eyes.AreEyesClosed)
            {
                blindTime += deltaTime;
                if (blindTime >= (eyes.IsTracked ? GazeMenuInput.BackSeconds : LostSeconds))
                    Release();
                return;
            }

            blindTime = 0f;
            Gaze = (eyes.GazeX, eyes.GazeY);
            float steering = IsStopped ? 0f : CarHud.SteerZone(eyes.GazeX);
            Steering += (steering - Steering) * (1f - MathF.Exp(-SteeringFollow * deltaTime));
            lookDownTime = !IsStopped && eyes.GazeY > CarHud.BrakeLine ? lookDownTime + deltaTime : 0f;
            if (IsStopped)
                Throttle = 0f;
            else if (lookDownTime <= 0f)
                Throttle = CruiseShare;
            else
                Throttle = lookDownTime >= ReverseDelay ? -CruiseShare : 0f;
        }

        private void Release()
        {
            Gaze = null;
            Throttle = 0f;
            Steering = 0f;
            lookDownTime = 0f;
        }
    }
}
