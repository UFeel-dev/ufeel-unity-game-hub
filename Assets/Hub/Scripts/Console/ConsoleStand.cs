using GameHub.Common;
using UnityEngine;

namespace GameHub.Hub
{
    public sealed class ConsoleStand : MonoBehaviour
    {
        [SerializeField] private Material bodyMaterial;

        private HubConsole? console;

        public string? Hint => console?.Hint;

        public void Setup(DoorMenu menu)
        {
            transform.AddSolid(ConsoleModel.Body(), bodyMaterial);

            Vector3 size = Flip(ConsoleModel.BodySize);
            BoxCollider body = gameObject.AddComponent<BoxCollider>();
            body.size = new Vector3(size.x, size.y, -size.z);
            body.center = new Vector3(0f, size.y / 2f, 0f);

            RectTransform screen = UiCanvas.CreateInWorld("Screen", transform, HubConsole.ScreenSize.ToUnity(), ConsoleModel.MetersPerUnit);
            screen.localPosition = Flip(ConsoleModel.ScreenCenter);
            screen.localRotation = Quaternion.Euler(ConsoleModel.Tilt * Mathf.Rad2Deg, 0f, 0f);
            console = new HubConsole(new UnityUiLayer(UiKit.Shared, screen), menu);
            RoomPortal.SetLayer(transform, RoomPortal.HubLayer);
        }

        public void Tick(Camera? viewer, bool clicked)
        {
            System.Numerics.Vector2? point = viewer != null ? Aim(viewer.transform) : null;
            console?.Tick(point, point != null && (KeyBinds.Down(KeyAction.Interact) || clicked));
        }

        private System.Numerics.Vector2? Aim(Transform viewer)
        {
            Vector3 origin = transform.InverseTransformPoint(viewer.position);
            Vector3 direction = transform.InverseTransformDirection(viewer.forward);
            return ConsoleModel.Aim(new System.Numerics.Vector3(origin.x, origin.y, -origin.z), new System.Numerics.Vector3(direction.x, direction.y, -direction.z));
        }

        private static Vector3 Flip(System.Numerics.Vector3 point) => new(point.X, point.Y, -point.Z);
    }
}
