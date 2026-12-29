using System.Collections.Generic;
using GameHub.Common;
using UnityEngine;

namespace GameHub.Hub
{
    public class CarouselRotator : MonoBehaviour
    {
        [Header("Layout")]
        [SerializeField] private Transform doorHoldersParent;
        [SerializeField] private float radius = 20.29f;

        [Header("Rotation")]
        [SerializeField] private float rotationSpeed = 0.5f;
        [SerializeField] private bool isRotatingContinuously = true;
        [SerializeField] private float rotationSmoothSpeed = 3f;

        private Transform[] doorHolders;
        private CarouselMotion motion;

        public bool IsRotatingToTarget => motion.IsRotatingToDoor;

        private void Start()
        {
            List<Transform> holders = new();
            foreach (Transform child in doorHoldersParent)
            {
                if (child.CompareTag(Tags.DoorHolder))
                    holders.Add(child);
            }

            doorHolders = holders.ToArray();
            motion = new CarouselMotion(doorHolders.Length, rotationSpeed, rotationSmoothSpeed, isRotatingContinuously);
            PositionDoors();
        }

        private void Update()
        {
            if (motion.Tick(Time.deltaTime))
                PositionDoors();
        }

        public void RotateToDoor(int doorIndex) => motion.RotateTo(doorIndex);

        public void PlaceDoor(int doorIndex)
        {
            motion.Place(doorIndex);
            PositionDoors();
        }

        private void PositionDoors()
        {
            for (int i = 0; i < doorHolders.Length; i++)
            {
                float degrees = motion.AngleOf(i);
                float angle = Mathf.Deg2Rad * degrees;
                Vector3 position = doorHolders[i].localPosition;
                doorHolders[i].localPosition = new Vector3(Mathf.Sin(angle) * radius, position.y, Mathf.Cos(angle) * radius);
                doorHolders[i].localRotation = Quaternion.Euler(0f, degrees, 0f);
            }
        }
    }
}
