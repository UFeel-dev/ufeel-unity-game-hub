using System;
using System.Collections.Generic;
using System.Linq;
using GameHub.Common;
using GameHub.Platform;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using NumericsVector3 = System.Numerics.Vector3;

namespace GameHub.Horror
{
    public sealed class HorrorHost : MonoBehaviour, IHushStage
    {
        private const float FeetOffset = 0.5f;
        private const float LanternAngle = 70f;
        private const float NearClip = 0.05f;

        private static readonly Color LanternColor = new(1f, 0.85f, 0.65f);
        private static readonly Bounds NavigationBounds = new(Vector3.zero, new Vector3(40f, 10f, 40f));

        [SerializeField] private FirstPersonController player = null!;
        [SerializeField] private Volume grading = null!;
        [SerializeField] private Material surface = null!;
        [SerializeField] private Material glow = null!;

        private HushPlay play = null!;
        private HushHouse house = null!;
        private AtmosphereRig rig = null!;
        private HushSounds sounds = null!;
        private MonsterBody monster = null!;
        private FigureRig apparition = null!;
        private Camera view = null!;
        private Light? lantern;
        private NavMeshDataInstance navigation;
        private bool lanternWasOn;
        private bool cursorShown;
        private bool wasCapturing;

        public NumericsVector3 PlayerFeet => (player.transform.position - (Vector3.up * FeetOffset)).ToShared();

        public float PlayerYaw => HushSpace.SharedYaw(player.transform);

        public NumericsVector3 MonsterFeet => monster.transform.position.ToShared();

        public bool MonsterSeesPlayer() => monster.CanSee(view.transform.position, player.transform);

        public float ClearDistanceAhead(float maxDistance)
        {
            Vector3 from = view.transform.position;
            Vector3 direction = HushLevel.Forward(PlayerYaw).ToUnity();
            return Physics.Raycast(from, direction, out RaycastHit hit, maxDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) ? hit.distance : maxDistance;
        }

        public void MovePlayer(NumericsVector3 feet, float yaw)
        {
            player.Teleport(feet.ToUnity() + (Vector3.up * FeetOffset));
            player.transform.rotation = HushSpace.Yaw(yaw);
        }

        public void FreezePlayer(bool frozen)
        {
            player.enabled = !frozen;
            if (lantern == null)
                return;

            if (frozen)
                lanternWasOn = lantern.enabled;
            lantern.enabled = !frozen && lanternWasOn;
        }

        public void PlaceMonster(NumericsVector3 feet) => monster.Place(feet.ToUnity());

        public void DriveMonster(NumericsVector3 target, float speed, float deltaTime) => monster.Drive(target.ToUnity(), speed, deltaTime);

        public void ShowApparition(NumericsVector3 feet, bool visible)
        {
            apparition.Root.SetActive(visible);
            if (!visible)
                return;

            Vector3 position = feet.ToUnity();
            Vector3 toViewer = view.transform.position - position;
            apparition.Root.transform.SetPositionAndRotation(position, Quaternion.LookRotation(new Vector3(toViewer.x, 0f, toViewer.z)));
        }

        public void PoseMonster(IReadOnlyList<NumericsVector3> pose) => monster.Pose(pose);

        public void PoseApparition(IReadOnlyList<NumericsVector3> pose) => apparition.Pose(pose);

        public void MonsterBreath(float volume) => monster.Breathe(volume);

        public void RemoveProp(HushProp prop) => house.Remove(prop);

        public void Play(string cue, float volume = 1f) => sounds.Play(cue, volume);

        public void PlayAt(string cue, NumericsVector3 position, float volume = 1f) => sounds.PlayAt(cue, position.ToUnity(), volume);

        public void Growl(float volume) => monster.Growl(volume);

        public void Blackout(float seconds) => rig.Blackout(seconds);

        public void PowerOn()
        {
            rig.PowerOn();
            house.FuseBoxLight.color = HushPalette.PowerOn.ToColor();
        }

        private void Awake()
        {
            wasCapturing = HubServices.UFeel.IsCapturingCamera;
            HubServices.UFeel.IsCapturingCamera = true;

            HushLevel level = HushLevel.House;
            house = new HushHouse(transform, level, surface, glow);
            BuildNavigation();
            sounds = new HushSounds(transform);
            monster = MonsterBody.Create(transform, house, sounds, level.MonsterHome.ToUnity());
            apparition = house.Figure("Apparition", transform);
            apparition.Root.SetActive(false);

            view = player.GetComponentInChildren<Camera>(true);
            view.nearClipPlane = NearClip;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Color.black;
            view.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            lantern = player.GetComponentInChildren<Light>(true);
            if (lantern != null)
            {
                lantern.color = LanternColor;
                lantern.spotAngle = LanternAngle;
            }

            rig = new AtmosphereRig(transform, house.Lights, lantern, grading, sounds.Get(HushCue.Dread));
            MovePlayer(level.Spawn, level.SpawnYaw);

            play = new HushPlay(this, new UnityUiLayers(UiKit.Shared, transform), new LiveAffectSource(HubServices.UFeel), Environment.GetCommandLineArgs(), Debug.isDebugBuild);
        }

        private void OnDestroy()
        {
            HubServices.UFeel.IsCapturingCamera = wasCapturing;
            play.Close();
            navigation.Remove();
        }

        private void Update()
        {
            play.Update(Time.deltaTime);
            rig.Apply(play.Atmosphere, play.Dread, Time.deltaTime);
            if (play.IsOver && !cursorShown)
            {
                cursorShown = true;
                player.enabled = false;
                PointerInput.ShowCursor(true);
            }
        }

        private void FixedUpdate() => play.UpdatePhysics(Time.fixedDeltaTime);

        private void BuildNavigation()
        {
            List<NavMeshBuildSource> sources = new();
            NavMeshBuilder.CollectSources(house.Geometry, Physics.DefaultRaycastLayers, NavMeshCollectGeometry.PhysicsColliders, 0, new List<NavMeshBuildMarkup>(), sources);
            NavMeshBuildSettings settings = NavMesh.GetSettingsByID(0);
            settings.agentRadius = 0.5f;
            settings.agentHeight = 2f;
            settings.agentClimb = 0.25f;
            NavMeshData data = NavMeshBuilder.BuildNavMeshData(settings, sources, NavigationBounds, Vector3.zero, Quaternion.identity);
            navigation = NavMesh.AddNavMeshData(data);
        }
    }
}
