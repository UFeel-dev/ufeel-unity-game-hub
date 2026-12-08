using System;
using GameHub.Common;
using UFeel;
using UnityEngine;

namespace GameHub.Car
{
    [RequireComponent(typeof(Rigidbody))]
    public class VehicleController : MonoBehaviour
    {
        public const float BrakeLine = 0.5f;

        private const float SteeringScale = 0.3f;
        private const float ReverseSpeedShare = 0.5f;
        private const float BrakeStrength = 2f;
        private const float IdleVolume = 0.15f;
        private const float RevVolume = 0.25f;
        private const float IdlePitch = 0.8f;
        private const float RevPitch = 0.9f;
        private const float GazeDeadZone = 0.5f;
        private const float GazeFullAt = 0.85f;
        private const float CruiseShare = 0.6f;
        private const float ReverseDelay = 1.2f;
        private const float ClosedEyesStop = 0.5f;
        private const float SteeringFollow = 6f;
        private const float OverturnedUp = 0.7f;
        private const float UprightLift = 1f;
        private const float SunkDepth = 0.5f;

        [Header("Movement")]
        [SerializeField] private float accelerationForce = 800f;
        [SerializeField] private float steeringTorque = 30f;
        [SerializeField] private float maxSpeed = 20f;

        [Header("References")]
        [SerializeField] private Transform centerOfMass;
        [SerializeField] private Terrain terrain;

        private readonly GazeDwell shift = new();

        private Rigidbody body;
        private AudioSource engine;
        private CarHud hud;
        private VehicleModel model;
        private Gear gear;
        private bool directionMode;
        private float gazeThrottle;
        private float gazeSteering;
        private float throttleInput;
        private float steeringInput;
        private float lookDownTime;
        private Vector2? trackedGaze;
        private float closedTime;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            hud = new CarHud(UiKit.Shared, transform);
            model = new VehicleModel(transform);
            engine = gameObject.AddComponent<AudioSource>();
            engine.clip = GameSounds.Clip(SoundCue.Engine);
            engine.loop = true;
            engine.playOnAwake = false;
            engine.spatialBlend = 0f;
            GameAudio.Route(engine, AudioChannel.Effects);

            if (centerOfMass != null)
                body.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);
        }

        private void OnEnable()
        {
            gear = Gear.Stop;
            gazeThrottle = 0f;
            gazeSteering = 0f;
            lookDownTime = 0f;
            closedTime = 0f;
            trackedGaze = null;
            shift.Reset();
            hud.SetMode(directionMode);
            hud.SetVisible(true);
            engine.Play();
        }

        private void OnDisable()
        {
            throttleInput = 0f;
            steeringInput = 0f;
            hud.SetVisible(false);
            engine.Stop();
        }

        private void Update()
        {
            if (!UiFocus.IsFree)
                return;

            if (KeyBinds.Down(KeyAction.EyeDrivingMode))
            {
                directionMode = !directionMode;
                gear = Gear.Stop;
                shift.Reset();
                hud.SetMode(directionMode);
            }

            bool overturned = Vector3.Dot(transform.up, Vector3.up) < OverturnedUp;
            hud.SetOverturned(overturned);
            if (overturned && KeyBinds.Down(KeyAction.UprightCar))
                Upright();

            if (directionMode)
                ReadDirections();
            else
                ReadScreenPosition(Time.deltaTime);

            float keySteering = LayoutInput.GetHorizontalAxis();
            steeringInput = (keySteering != 0f ? keySteering : gazeSteering) * SteeringScale;

            float keyThrottle = LayoutInput.GetVerticalAxis();
            if (keyThrottle == 0f)
                keyThrottle = PadInput.RightTrigger - PadInput.LeftTrigger;
            throttleInput = keyThrottle != 0f ? keyThrottle : gazeThrottle;

            if (directionMode)
                hud.Set(gear, shift.Direction, shift.Progress, Math.Sign(steeringInput), null, Time.deltaTime);
            else
                hud.Set((Gear)Math.Sign(throttleInput), Math.Sign(throttleInput), Mathf.Abs(throttleInput), Math.Sign(steeringInput), trackedGaze, Time.deltaTime);

            model.Steer(steeringInput / SteeringScale);
            float revs = Mathf.Clamp01(body.linearVelocity.magnitude / maxSpeed);
            engine.volume = IdleVolume + (RevVolume * revs);
            engine.pitch = IdlePitch + (RevPitch * revs);
        }

        private void Upright()
        {
            Vector3 heading = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
            if (heading.sqrMagnitude < 0.01f)
                heading = Vector3.ProjectOnPlane(transform.up, Vector3.up);

            Vector3 position = body.position;
            position.y = Mathf.Max(position.y, GroundHeight()) + UprightLift;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.position = position;
            body.rotation = Quaternion.LookRotation(heading.normalized, Vector3.up);
            body.WakeUp();
            hud.SetOverturned(false);
        }

        private float GroundHeight()
        {
            return terrain.SampleHeight(body.position) + terrain.GetPosition().y;
        }

        private static float Zone(float value)
        {
            return Mathf.Sign(value) * Mathf.Clamp01((Mathf.Abs(value) - GazeDeadZone) / (GazeFullAt - GazeDeadZone));
        }

        private void ReadDirections()
        {
            if (UFeelAPI.EyeTracking.IsBlinking)
            {
                gazeSteering = 0f;
                return;
            }

            gear = (Gear)Mathf.Clamp((int)gear + shift.Tick(GazeInput.VerticalDirection(), Time.deltaTime), (int)Gear.Reverse, (int)Gear.Drive);
            gazeThrottle = (int)gear;
            gazeSteering = GazeInput.HorizontalDirection();
        }

        private void ReadScreenPosition(float deltaTime)
        {
            EyeTrackingResult eyes = UFeelAPI.EyeTracking.Current;
            if (!eyes.IsTracked || eyes.AreEyesClosed)
            {
                closedTime += deltaTime;
                if (closedTime >= ClosedEyesStop)
                {
                    trackedGaze = null;
                    gazeThrottle = 0f;
                    gazeSteering = 0f;
                    lookDownTime = 0f;
                }

                return;
            }

            closedTime = 0f;
            Vector2 gaze = new(eyes.GazeX, eyes.GazeY);
            trackedGaze = gaze;
            gazeSteering = Mathf.Lerp(gazeSteering, Zone(gaze.x), 1f - Mathf.Exp(-SteeringFollow * deltaTime));
            lookDownTime = gaze.y > BrakeLine ? lookDownTime + deltaTime : 0f;
            if (lookDownTime <= 0f)
                gazeThrottle = CruiseShare;
            else
                gazeThrottle = lookDownTime >= ReverseDelay ? -CruiseShare : 0f;
        }

        private void FixedUpdate()
        {
            if (body.position.y < GroundHeight() - SunkDepth)
            {
                Upright();
                return;
            }

            Vector3 velocity = body.linearVelocity;
            float speed = Vector3.Dot(velocity, transform.forward);
            if (throttleInput == 0f)
                body.AddForce(-BrakeStrength * new Vector3(velocity.x, 0f, velocity.z), ForceMode.Acceleration);
            else if (throttleInput > 0f ? speed < maxSpeed * throttleInput : speed > maxSpeed * ReverseSpeedShare * throttleInput)
                body.AddForce(accelerationForce * Mathf.Sign(throttleInput) * Time.fixedDeltaTime * transform.forward);

            Vector3 up = body.rotation * Vector3.up;
            float turnRate = steeringInput * steeringTorque * Mathf.Deg2Rad;
            body.angularVelocity += up * (turnRate - Vector3.Dot(body.angularVelocity, up));
        }
    }
}
