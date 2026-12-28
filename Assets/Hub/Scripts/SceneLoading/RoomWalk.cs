using System;
using GameHub.Common;
using UnityEngine;

namespace GameHub.Hub
{
    public sealed class RoomWalk
    {
        private const float Speed = 0.7f;
        private const float ClimbedHeight = 0.25f;

        private readonly DoorWalk walk = new();
        private FirstPersonController? player;
        private DoorTrigger? door;
        private Func<bool>? stairsReady;

        public bool IsWalking => walk.IsWalking;

        public void Start(FirstPersonController player, DoorTrigger door, Func<bool> stairsReady)
        {
            Stop();
            this.player = player;
            this.door = door;
            this.stairsReady = stairsReady;
            walk.Start();
        }

        public void Stop()
        {
            walk.Stop();
            if (player != null)
                player.Heading = null;
            player = null;
        }

        public void Tick(float deltaTime, RoomState room, bool entered, Vector3 roomOffset)
        {
            if (!IsWalking)
                return;

            if (player == null || !player.isActiveAndEnabled || door == null || LayoutInput.GetHorizontalAxis() != 0f || LayoutInput.GetVerticalAxis() != 0f)
            {
                Stop();
                return;
            }

            if (!UiFocus.IsFree || deltaTime <= 0f)
                return;

            Vector3 position = player.transform.position - roomOffset;
            DoorWalkView view = new()
            {
                Position = Flat(position),
                Climbed = player.FootHeight - roomOffset.y > ClimbedHeight,
                StairsReady = stairsReady!(),
                AtDoor = DoorTrigger.InRange == door,
                Room = room,
                Entered = entered,
                Arrival = RoomArrival.Target != null ? Flat(RoomArrival.Target.transform.position - roomOffset) : null,
            };
            System.Numerics.Vector2 way = walk.Tick(deltaTime, view, out bool openDoor);
            if (openDoor)
                door.TryOpen();

            if (walk.IsWalking)
                player.Heading = new Vector3(way.X, 0f, way.Y) * Speed;
            else
                Stop();
        }

        private static System.Numerics.Vector2 Flat(Vector3 position) => new(position.x, position.z);
    }
}
