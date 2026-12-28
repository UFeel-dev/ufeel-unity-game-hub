using System;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Car
{
    public sealed class CarDriving
    {
        public const float BrakeStrength = 2f;

        private const float SteeringScale = 0.3f;
        private const float ReverseSpeedShare = 0.5f;
        private const float IdleVolume = 0.15f;
        private const float RevVolume = 0.25f;
        private const float IdlePitch = 0.8f;
        private const float RevPitch = 0.9f;

        private readonly GazeDwell shift = new();
        private readonly GazeDriving gaze = new();
        private readonly CarHud hud;
        private readonly float maxSpeed;
        private readonly float steeringRate;
        private bool directionMode;
        private Gear gear;
        private float steering;
        private float throttle;

        public CarDriving(IUiLayers layers, float maxSpeed, float steeringDegrees)
        {
            hud = new CarHud(layers);
            this.maxSpeed = maxSpeed;
            steeringRate = steeringDegrees * SteeringScale * MathF.PI / 180f;
        }

        public CarPath Path { get; } = new();

        public float Wheels => steering;

        public float TurnRate => steering * steeringRate;

        public bool IsBraking => throttle == 0f;

        public void Start()
        {
            ResetEyes();
            hud.SetMode(directionMode);
            hud.SetVisible(true);
        }

        public void Stop()
        {
            throttle = 0f;
            steering = 0f;
            hud.SetVisible(false);
        }

        public void Pause()
        {
            throttle = 0f;
            steering = 0f;
            gaze.ForgetBlinks();
        }

        public void Tick(float keySteering, float keyThrottle, float speed, bool overturned, float deltaTime)
        {
            if (HubServices.Keys.Down(KeyAction.EyeDrivingMode))
            {
                directionMode = !directionMode;
                ResetEyes();
                hud.SetMode(directionMode);
            }

            (float eyeSteering, float eyeThrottle) = directionMode ? ReadDirections(deltaTime) : ReadGaze(deltaTime);
            steering = keySteering != 0f ? keySteering : eyeSteering;
            throttle = keyThrottle != 0f ? keyThrottle : eyeThrottle;

            Gear next = (Gear)Math.Sign(throttle);
            Gear state = next;
            float progress = 0f;
            if (keyThrottle == 0f && directionMode)
            {
                next = Shifted(shift.Direction);
                progress = shift.Progress;
            }
            else if (keyThrottle == 0f && gaze.ReverseProgress > 0f)
            {
                next = Gear.Reverse;
                progress = gaze.ReverseProgress;
            }

            Path.Update(state, next, progress, speed, TurnRate, BrakeStrength, deltaTime);
            hud.Tick(steering, gaze.Gaze, gaze.IsStopped, overturned, HubServices.Keys.Label(KeyAction.UprightCar), deltaTime);
        }

        public int Push(float speed)
        {
            if (throttle > 0f)
                return speed < maxSpeed * throttle ? 1 : 0;

            return speed > maxSpeed * ReverseSpeedShare * throttle ? -1 : 0;
        }

        public (float Volume, float Pitch) EngineSound(float speed)
        {
            float revs = Math.Clamp(speed / maxSpeed, 0f, 1f);
            return (IdleVolume + (RevVolume * revs), IdlePitch + (RevPitch * revs));
        }

        private void ResetEyes()
        {
            gear = Gear.Stop;
            gaze.Reset();
            shift.Reset();
        }

        private Gear Shifted(int direction) => (Gear)Math.Clamp((int)gear + direction, (int)Gear.Reverse, (int)Gear.Drive);

        private (float Steering, float Throttle) ReadGaze(float deltaTime)
        {
            gaze.Tick(deltaTime);
            return (gaze.Steering, gaze.Throttle);
        }

        private (float Steering, float Throttle) ReadDirections(float deltaTime)
        {
            if (HubServices.UFeel.EyeTracking.AreEyesClosed)
                return (0f, (int)gear);

            gear = Shifted(shift.Tick(GazeInput.VerticalDirection(), deltaTime));
            return (GazeInput.HorizontalDirection(), (int)gear);
        }
    }
}
