using GameHub.Common;
using UnityEngine;

namespace GameHub.Car
{
    [RequireComponent(typeof(Rigidbody))]
    public class VehicleController : MonoBehaviour
    {
        private const float OverturnedUp = 0.7f;
        private const float UprightLift = 1f;
        private const float SunkDepth = 0.5f;
        private const float TiltDamping = 8f;
        private const float LevelRate = 6f;

        private static readonly Vector3 RoofCenter = new(0f, 0.7f, 0f);
        private static readonly Vector3 RoofSize = new(1.3f, 0.9f, 3f);

        [Header("Movement")]
        [SerializeField] private float accelerationForce = 800f;
        [SerializeField] private float steeringTorque = 30f;
        [SerializeField] private float maxSpeed = 20f;

        [Header("References")]
        [SerializeField] private Transform centerOfMass;
        [SerializeField] private Terrain terrain;

        private Rigidbody body;
        private AudioSource engine;
        private CarDriving driving;
        private CarPathView pathView;
        private VehicleModel model;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            driving = new CarDriving(new UnityUiLayers(UiKit.Shared, transform), maxSpeed, steeringTorque);
            pathView = new CarPathView(transform, terrain);
            model = new VehicleModel(transform);
            engine = gameObject.AddComponent<AudioSource>();
            engine.clip = GameSounds.Clip(SoundCue.Engine);
            engine.loop = true;
            engine.playOnAwake = false;
            engine.spatialBlend = 0f;
            GameAudio.Route(engine, AudioChannel.Effects);

            Vector3 scale = transform.lossyScale;
            Vector3 inverse = new(1f / scale.x, 1f / scale.y, 1f / scale.z);
            BoxCollider roof = gameObject.AddComponent<BoxCollider>();
            roof.center = Vector3.Scale(RoofCenter, inverse);
            roof.size = Vector3.Scale(RoofSize, inverse);

            if (centerOfMass != null)
                body.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);
        }

        private void OnEnable()
        {
            driving.Start();
            pathView.SetVisible(true);
            engine.Play();
        }

        private void OnDisable()
        {
            driving.Stop();
            pathView.SetVisible(false);
            engine.Stop();
        }

        private void Update()
        {
            if (!UiFocus.IsFree)
            {
                driving.Pause();
                engine.Pause();
                return;
            }

            engine.UnPause();

            bool overturned = Vector3.Dot(transform.up, Vector3.up) < OverturnedUp;
            if (overturned && KeyBinds.Down(KeyAction.UprightCar))
                Upright();

            float throttle = LayoutInput.GetVerticalAxis();
            if (throttle == 0f)
                throttle = PadInput.RightTrigger - PadInput.LeftTrigger;

            driving.Tick(LayoutInput.GetHorizontalAxis(), throttle, Vector3.Dot(body.linearVelocity, transform.forward), overturned, Time.deltaTime);
            pathView.SetVisible(!overturned);
            pathView.Draw(driving.Path);
            model.Steer(driving.Wheels);
            (engine.volume, engine.pitch) = driving.EngineSound(body.linearVelocity.magnitude);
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
        }

        private float GroundHeight()
        {
            return terrain.SampleHeight(body.position) + terrain.GetPosition().y;
        }

        private Vector3 GroundNormal()
        {
            TerrainData data = terrain.terrainData;
            Vector3 local = body.position - terrain.GetPosition();
            return data.GetInterpolatedNormal(local.x / data.size.x, local.z / data.size.z);
        }

        private void OnDestroy()
        {
            pathView?.Release();
        }

        private void FixedUpdate()
        {
            if (body.position.y < GroundHeight() - SunkDepth)
            {
                Upright();
                return;
            }

            Vector3 velocity = body.linearVelocity;
            if (driving.IsBraking)
                body.AddForce(-CarDriving.BrakeStrength * new Vector3(velocity.x, 0f, velocity.z), ForceMode.Acceleration);
            else
                body.AddForce(accelerationForce * driving.Push(Vector3.Dot(velocity, transform.forward)) * Time.fixedDeltaTime * transform.forward);

            Vector3 up = body.rotation * Vector3.up;
            Vector3 spin = body.angularVelocity;
            Vector3 tilt = spin - (up * Vector3.Dot(spin, up));
            Vector3 level = Vector3.Cross(up, GroundNormal()) * LevelRate;
            body.angularVelocity = Vector3.Lerp(tilt, level, 1f - Mathf.Exp(-TiltDamping * Time.fixedDeltaTime)) + (up * driving.TurnRate);
        }
    }
}
