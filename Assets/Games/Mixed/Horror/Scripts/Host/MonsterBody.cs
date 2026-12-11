using System.Collections.Generic;
using GameHub.Common;
using UnityEngine;
using UnityEngine.AI;

namespace GameHub.Horror
{
    public sealed class MonsterBody : MonoBehaviour
    {
        private const int IgnoreRaycastLayer = 2;
        private const float StrideLength = 1.1f;
        private const float EyeHeight = 1.8f;
        private const float ViewCosine = 0.3f;
        private const float StepVolume = 0.8f;
        private const float BodyRadius = 0.35f;
        private const float BodyHeight = 2.1f;
        private const float AgentRadius = 0.4f;
        private const float VoiceHeight = 1.8f;
        private const float VoiceNear = 3f;
        private const float VoiceFar = 30f;

        private NavMeshAgent agent = null!;
        private AudioSource voice = null!;
        private AudioSource breath = null!;
        private CapsuleCollider body = null!;
        private FigureRig figure = null!;
        private AudioClip? step;
        private AudioClip? growl;
        private float stride;

        public Vector3 Eyes => transform.position + (Vector3.up * EyeHeight);

        public static MonsterBody Create(Transform parent, HushHouse house, HushSounds sounds, Vector3 home)
        {
            GameObject root = new("Monster") { layer = IgnoreRaycastLayer };
            root.transform.SetParent(parent, false);
            root.transform.position = home;
            CapsuleCollider body = root.AddComponent<CapsuleCollider>();
            body.radius = BodyRadius;
            body.height = BodyHeight;
            body.center = new Vector3(0f, BodyHeight / 2f, 0f);

            body.enabled = false;

            MonsterBody monster = root.AddComponent<MonsterBody>();
            monster.body = body;
            monster.figure = house.Figure("Figure", root.transform);
            monster.figure.Root.SetActive(false);
            monster.agent = root.AddComponent<NavMeshAgent>();
            monster.agent.radius = AgentRadius;
            monster.agent.height = BodyHeight;
            monster.agent.stoppingDistance = 0.4f;
            monster.agent.acceleration = 40f;
            monster.agent.angularSpeed = 360f;
            monster.agent.autoBraking = false;

            GameObject voiceNode = new("Voice");
            voiceNode.transform.SetParent(root.transform, false);
            voiceNode.transform.localPosition = new Vector3(0f, VoiceHeight, 0f);
            monster.voice = HushSounds.Spatial(voiceNode, VoiceNear, VoiceFar);
            monster.breath = HushSounds.Spatial(voiceNode, 1f, VoiceFar / 2f);
            monster.breath.clip = sounds.Get(HushCue.Breath);
            monster.breath.loop = true;
            monster.breath.volume = 0f;
            monster.step = sounds.Get(HushCue.Step);
            monster.growl = sounds.Get(HushCue.Growl);
            return monster;
        }

        public void Growl(float volume = 1f)
        {
            if (growl != null)
                voice.PlayOneShot(growl, volume);
        }

        public void Pose(IReadOnlyList<System.Numerics.Vector3> pose) => figure.Pose(pose);

        public void Breathe(float volume)
        {
            breath.volume = volume;
            if (volume > 0f && !breath.isPlaying && breath.clip != null)
                breath.Play();
        }

        public void Place(Vector3 position)
        {
            figure.Root.SetActive(true);
            body.enabled = true;
            agent.Warp(position);
            agent.ResetPath();
        }

        public bool CanSee(Vector3 point, Transform ignored)
        {
            Vector3 toPoint = point - Eyes;
            Vector3 facing = transform.forward;
            if (Vector2.Dot(new Vector2(toPoint.x, toPoint.z).normalized, new Vector2(facing.x, facing.z).normalized) < ViewCosine)
                return false;

            return !Physics.Linecast(Eyes, point, out RaycastHit hit, ~(1 << IgnoreRaycastLayer), QueryTriggerInteraction.Ignore) || hit.transform.IsChildOf(ignored);
        }

        public void Drive(Vector3 target, float speed, float deltaTime)
        {
            agent.speed = speed;
            agent.isStopped = speed <= 0f;
            if (agent.isStopped)
                return;

            agent.SetDestination(target);
            stride += agent.velocity.magnitude * deltaTime;
            if (stride >= StrideLength)
            {
                stride = 0f;
                if (step != null)
                    voice.PlayOneShot(step, StepVolume);
            }
        }
    }
}
