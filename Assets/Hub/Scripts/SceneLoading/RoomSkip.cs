using System;
using GameHub.Common;
using UnityEngine;

namespace GameHub.Hub
{
    public sealed class RoomSkip
    {
        private const float FloorGap = 0.02f;

        private readonly DoorSkip skip = new();
        private FirstPersonController? player;
        private DoorTrigger? door;
        private Action? bringDoor;
        private UnityUiLayer? layer;
        private IUiBox? cover;

        public bool IsActive => skip.IsActive;

        public void Start(FirstPersonController player, DoorTrigger door, Action bringDoor, Transform owner)
        {
            if (IsActive)
                return;

            this.player = player;
            this.door = door;
            this.bringDoor = bringDoor;
            layer ??= new UnityUiLayer(UiKit.Shared, owner, nameof(RoomSkip), UiLayerOrder.Overlay, false);
            cover ??= layer.Solid(default, UiPalette.Backdrop);
            skip.Start();
        }

        public void Cancel() => skip.Cancel();

        public void Tick(float deltaTime, RoomState room, SceneLoader loader)
        {
            if (layer == null || cover == null)
                return;

            DoorSkipStep step = skip.Tick(deltaTime, room);
            if (player == null || door == null || !SceneLoader.IsHubActive)
                step = DoorSkipStep.None;

            switch (step)
            {
                case DoorSkipStep.BringDoor:
                    bringDoor!();
                    break;
                case DoorSkipStep.Open:
                    door!.Open();
                    break;
                case DoorSkipStep.Place:
                    Place(player!, door!, loader);
                    break;
            }

            cover.Visible = skip.Cover > 0f;
            cover.Color = new Rgba(UiPalette.Backdrop, skip.Cover);
            cover.Rect = new UiRect(System.Numerics.Vector2.Zero, layer.Size);
        }

        private static void Place(FirstPersonController player, DoorTrigger door, SceneLoader loader)
        {
            player.LookAhead();
            player.Teleport(new Vector3(0f, player.transform.position.y - player.FootHeight + HubLayout.DoorSill + FloorGap, DoorWalk.Inside));
            loader.WalkIn(player, door, () => true);
        }
    }
}
