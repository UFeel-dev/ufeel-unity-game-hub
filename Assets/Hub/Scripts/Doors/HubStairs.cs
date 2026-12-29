using System.Collections.Generic;
using GameHub.Common;
using UnityEngine;

namespace GameHub.Hub
{
    public sealed class HubStairs
    {
        private readonly List<Transform> steps = new();
        private readonly List<Collider> walkways = new();
        private readonly StairsMotion motion;
        private readonly StairsBox[] boxes;
        private readonly float[] previousTops;

        public HubStairs(Transform root)
        {
            List<(float Raised, float Height)> sizes = new();
            foreach (Transform child in root)
            {
                if (child.TryGetComponent(out MeshRenderer _))
                {
                    steps.Add(child);
                    sizes.Add((child.localPosition.y, child.localScale.y));
                }
                else if (child.TryGetComponent(out Collider walkway))
                {
                    walkways.Add(walkway);
                }
            }

            motion = new StairsMotion(sizes);
            boxes = new StairsBox[steps.Count];
            previousTops = new float[steps.Count];
            Apply();
            SetWalkable(false);
        }

        public bool IsHidden => motion.IsHidden;

        public bool IsRaised => motion.IsRaised;

        public void Tick(float deltaTime, CharacterController? rider)
        {
            if (!motion.Tick(deltaTime))
                return;

            for (int i = 0; i < steps.Count; i++)
                previousTops[i] = boxes[i].Max.Y;

            Apply();
            if (rider != null && rider.enabled)
                Carry(rider);

            if (motion.IsRaised)
                SetWalkable(true);
        }

        public void Rise() => motion.Rise();

        public void Place()
        {
            motion.Place();
            SetWalkable(true);
        }

        public void Sink()
        {
            motion.Sink();
            SetWalkable(false);
        }

        private void Apply()
        {
            for (int i = 0; i < steps.Count; i++)
            {
                Transform step = steps[i];
                Vector3 position = step.localPosition;
                step.localPosition = new Vector3(position.x, motion.HeightOf(i), position.z);
                step.gameObject.SetActive(motion.IsShown(i));
                boxes[i] = new StairsBox(ToShared(step.position), ToShared(step.lossyScale));
            }
        }

        private void Carry(CharacterController rider)
        {
            Bounds body = rider.bounds;
            float lift = StairsMotion.Lift(new StairsBox(ToShared(body.center), ToShared(body.size)), boxes, previousTops);
            if (lift <= 0f)
                return;

            rider.enabled = false;
            rider.transform.position += Vector3.up * lift;
            rider.enabled = true;
        }

        private void SetWalkable(bool walkable)
        {
            foreach (Collider walkway in walkways)
                walkway.enabled = walkable;
        }

        private static System.Numerics.Vector3 ToShared(Vector3 vector) => new(vector.x, vector.y, vector.z);
    }
}
