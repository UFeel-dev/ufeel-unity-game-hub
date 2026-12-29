using System;
using GameHub.Common;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameHub.Hub
{
    public class RoomPortal : MonoBehaviour
    {
        private const string HubLayerName = "Hub";
        private const string TextureProperty = "_MainTex";
        private const float MinClipDistance = 0.05f;
        private const float SettleDistance = 1.2f;
        private const float CrossMargin = 0.03f;
        private const float ScreenDepth = 0.5f;
        private const float ScreenInset = 0.998f;
        private const int ScreenCorners = 8;

        [SerializeField] private Camera viewer;
        [SerializeField] private Transform hubRoot;
        [SerializeField] private MeshRenderer screen;

        private Camera? portalCamera;
        private RenderTexture? texture;
        private MeshRenderer? roomScreen;
        private Material? roomMaterial;
        private Light? mirrorLight;
        private Mesh? screenMesh;
        private RenderSettingsSnapshot? hubSettings;
        private RenderSettingsSnapshot? roomSettings;
        private Vector3 offset;
        private int hubMask;
        private int viewerMask;
        private bool settled;
        private bool hooked;

        public static int HubLayer => LayerMask.NameToLayer(HubLayerName);

        public event Action<bool>? Crossed;

        public event Action<bool>? Settled;

        public bool InRoom { get; private set; }

        public Vector3 RoomOffset => InRoom ? offset : Vector3.zero;

        public GameObject HubRoot => hubRoot.gameObject;

        public Material ScreenMaterial => screen.sharedMaterial;

        public int HubMask => hubMask;

        private FirstPersonController Player => viewer.GetComponentInParent<FirstPersonController>();

        private void Awake()
        {
            hubMask = 1 << HubLayer;
            SetLayer(hubRoot, HubLayer);
            foreach (Light hubLight in hubRoot.GetComponentsInChildren<Light>(true))
                hubLight.cullingMask = hubMask;

            viewerMask = viewer.cullingMask;
            viewer.cullingMask = hubMask;
            screenMesh = ScreenMesh();
            screen.GetComponent<MeshFilter>().sharedMesh = screenMesh;
            screen.enabled = false;
        }

        private void OnDestroy()
        {
            Close();
            if (screenMesh != null)
                Destroy(screenMesh);
        }

        private void LateUpdate()
        {
            if (portalCamera == null)
                return;

            Vector3 door = InRoom ? transform.position + offset : transform.position;
            float side = Vector3.Dot(viewer.transform.position - door, -transform.forward);
            if (InRoom ? side > CrossMargin : side < -CrossMargin)
            {
                Cross();
            }
            else if (!settled && Mathf.Abs(side) > SettleDistance)
            {
                settled = true;
                Settled?.Invoke(InRoom);
                if (portalCamera == null)
                    return;
            }

            UpdateView();
        }

        public void Open(Vector3 roomEntry, GameObject[] roomObjects, RenderSettingsSnapshot hub, RenderSettingsSnapshot room)
        {
            Vector3 normal = -transform.forward;
            offset = roomEntry - HubLayout.HubEntry - (normal * Vector3.Dot(transform.position - HubLayout.HubEntry, normal));
            hubSettings = hub;
            roomSettings = room;
            foreach (GameObject roomObject in roomObjects)
            {
                foreach (Light roomLight in roomObject.GetComponentsInChildren<Light>(true))
                    roomLight.cullingMask &= ~hubMask;
            }

            InRoom = false;
            settled = true;
            Build();
        }

        public void Wake()
        {
            settled = true;
            Build();
        }

        public void Sleep()
        {
            Release();
        }

        public void Close()
        {
            Release();
            InRoom = false;
            if (viewer != null)
                viewer.cullingMask = hubMask;

            hubSettings = null;
            roomSettings = null;
        }

        public static void SetLayer(Transform root, int layer)
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                child.gameObject.layer = layer;
        }

        private static Mesh ScreenMesh()
        {
            float half = ScreenInset / 2f;
            Vector3[] corners =
            {
                new(-half, -half, 0f), new(half, -half, 0f), new(half, half, 0f), new(-half, half, 0f),
                new(-half, -half, ScreenDepth), new(half, -half, ScreenDepth), new(half, half, ScreenDepth), new(-half, half, ScreenDepth),
            };
            int[] faces = { 0, 2, 1, 0, 3, 2, 4, 5, 6, 4, 6, 7, 0, 1, 5, 0, 5, 4, 3, 7, 6, 3, 6, 2, 0, 4, 7, 0, 7, 3, 1, 2, 6, 1, 6, 5 };
            Mesh mesh = new() { name = "PortalScreen", vertices = corners, triangles = faces };
            mesh.RecalculateBounds();
            return mesh;
        }

        private void Build()
        {
            Release();
            GameObject cameraObject = new(nameof(RoomPortal));
            cameraObject.transform.SetParent(transform, false);
            portalCamera = cameraObject.AddComponent<Camera>();
            portalCamera.CopyFrom(viewer);
            portalCamera.depth = viewer.depth - 1f;

            GameObject room = new("RoomScreen");
            room.AddComponent<MeshFilter>().sharedMesh = screenMesh;
            roomScreen = room.AddComponent<MeshRenderer>();
            roomMaterial = new Material(screen.sharedMaterial);
            roomScreen.sharedMaterial = roomMaterial;
            roomScreen.shadowCastingMode = ShadowCastingMode.Off;
            room.transform.SetPositionAndRotation(transform.position + offset, transform.rotation * Quaternion.Euler(0f, 180f, 0f));
            room.transform.localScale = transform.lossyScale;

            Light? source = Player.Flashlight;
            if (source != null)
            {
                mirrorLight = Instantiate(source);
                mirrorLight.name = "PortalFlashlight";
            }

            CreateTexture();
            RenderPipelineManager.beginCameraRendering += OnBeginCamera;
            RenderPipelineManager.endCameraRendering += OnEndCamera;
            hooked = true;
            ShowSide();
        }

        private void Release()
        {
            if (hooked)
            {
                RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
                RenderPipelineManager.endCameraRendering -= OnEndCamera;
                hooked = false;
            }

            if (portalCamera != null)
                Destroy(portalCamera.gameObject);

            if (roomScreen != null)
                Destroy(roomScreen.gameObject);

            if (roomMaterial != null)
                Destroy(roomMaterial);

            if (mirrorLight != null)
                Destroy(mirrorLight.gameObject);

            portalCamera = null;
            roomScreen = null;
            roomMaterial = null;
            mirrorLight = null;
            if (screen != null)
                screen.enabled = false;

            ReleaseTexture();
        }

        private void Cross()
        {
            FirstPersonController player = Player;
            player.Teleport(player.transform.position + (InRoom ? -offset : offset));
            InRoom = !InRoom;
            settled = false;
            viewer.cullingMask = InRoom ? viewerMask & ~hubMask : hubMask;
            (InRoom ? roomSettings : hubSettings)?.Apply();
            ShowSide();
            Crossed?.Invoke(InRoom);
        }

        private void ShowSide()
        {
            screen.enabled = !InRoom;
            if (roomScreen != null)
                roomScreen.enabled = InRoom;

            if (portalCamera != null)
                portalCamera.cullingMask = InRoom ? hubMask : viewerMask & ~hubMask;

            Light? source = Player.Flashlight;
            if (mirrorLight != null && source != null)
                mirrorLight.cullingMask = source.cullingMask & (InRoom ? hubMask : ~hubMask);
        }

        private void UpdateView()
        {
            if (texture == null || texture.width != Screen.width || texture.height != Screen.height)
                CreateTexture();

            Vector3 shift = InRoom ? -offset : offset;
            Light? source = Player.Flashlight;
            if (mirrorLight != null && source != null)
            {
                mirrorLight.enabled = source.isActiveAndEnabled;
                mirrorLight.intensity = source.intensity;
                mirrorLight.transform.SetPositionAndRotation(source.transform.position + shift, source.transform.rotation);
            }

            Transform view = viewer.transform;
            portalCamera!.transform.SetPositionAndRotation(view.position + shift, view.rotation);
            Rect area = VisibleArea();
            portalCamera.enabled = area.width > 0f && area.height > 0f;
            if (!portalCamera.enabled)
                return;

            portalCamera.rect = area;
            portalCamera.fieldOfView = viewer.fieldOfView;
            portalCamera.projectionMatrix = viewer.projectionMatrix;

            Vector3 planePoint = InRoom ? transform.position : transform.position + offset;
            Vector3 cameraPosition = portalCamera.transform.position;
            Vector3 normal = transform.forward * Mathf.Sign(Vector3.Dot(transform.forward, planePoint - cameraPosition));
            if (Mathf.Abs(Vector3.Dot(normal, planePoint - cameraPosition)) < MinClipDistance)
            {
                portalCamera.projectionMatrix = Crop(area) * viewer.projectionMatrix;
                return;
            }

            Matrix4x4 worldToCamera = portalCamera.worldToCameraMatrix;
            Vector3 cameraPoint = worldToCamera.MultiplyPoint(planePoint);
            Vector3 cameraNormal = worldToCamera.MultiplyVector(normal).normalized;
            Vector4 plane = new(cameraNormal.x, cameraNormal.y, cameraNormal.z, -Vector3.Dot(cameraPoint, cameraNormal));
            portalCamera.projectionMatrix = Crop(area) * viewer.CalculateObliqueMatrix(plane);
        }

        private static Matrix4x4 Crop(Rect area)
        {
            Vector3 scale = new(1f / area.width, 1f / area.height, 1f);
            Vector3 shift = new((1f - (2f * area.center.x)) * scale.x, (1f - (2f * area.center.y)) * scale.y, 0f);
            return Matrix4x4.TRS(shift, Quaternion.identity, scale);
        }

        private Rect VisibleArea()
        {
            Rect full = new(0f, 0f, 1f, 1f);
            Transform shown = InRoom && roomScreen != null ? roomScreen.transform : transform;
            Vector2 min = Vector2.one;
            Vector2 max = Vector2.zero;
            int behind = 0;
            for (int i = 0; i < ScreenCorners; i++)
            {
                Vector3 corner = new((i & 1) - 0.5f, ((i >> 1) & 1) - 0.5f, (i >> 2) * ScreenDepth);
                Vector3 point = viewer.WorldToViewportPoint(shown.TransformPoint(corner));
                if (point.z <= viewer.nearClipPlane)
                    behind++;

                min = Vector2.Min(min, point);
                max = Vector2.Max(max, point);
            }

            if (behind > 0)
                return behind == ScreenCorners ? Rect.zero : full;

            Vector2 size = new(texture!.width, texture.height);
            min = Vector2.Max(Vector2.zero, Vector2Int.FloorToInt(min * size) / size);
            max = Vector2.Min(Vector2.one, Vector2Int.CeilToInt(max * size) / size);
            return Rect.MinMaxRect(min.x, min.y, Mathf.Max(min.x, max.x), Mathf.Max(min.y, max.y));
        }

        private void OnBeginCamera(ScriptableRenderContext context, Camera renderingCamera)
        {
            if (renderingCamera == portalCamera)
                (InRoom ? hubSettings : roomSettings)?.Apply();
        }

        private void OnEndCamera(ScriptableRenderContext context, Camera renderingCamera)
        {
            if (renderingCamera == portalCamera)
                (InRoom ? roomSettings : hubSettings)?.Apply();
        }

        private void CreateTexture()
        {
            if (portalCamera == null)
                return;

            ReleaseTexture();
            texture = new RenderTexture(Screen.width, Screen.height, 24);
            portalCamera.targetTexture = texture;
            screen.material.SetTexture(TextureProperty, texture);
            if (roomMaterial != null)
                roomMaterial.SetTexture(TextureProperty, texture);
        }

        private void ReleaseTexture()
        {
            if (texture == null)
                return;

            if (portalCamera != null)
                portalCamera.targetTexture = null;

            texture.Release();
            Destroy(texture);
            texture = null;
        }
    }
}
