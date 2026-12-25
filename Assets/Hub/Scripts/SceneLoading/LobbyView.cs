using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace GameHub.Hub
{
    public sealed class LobbyView : IDisposable
    {
        private const float DoorHeight = 2.1f;
        private const float Reach = 2f;
        private const float MinClipDistance = 0.05f;
        private const float ViewDistance = 300f;
        private const float Brightness = 1.7f;
        private const string TextureProperty = "_MainTex";
        private const string BrightnessProperty = "_Brightness";

        private static readonly Quaternion EntranceRotation = Quaternion.Euler(0f, 180f, 0f);
        private static readonly Vector3 Entrance = new(0f, HubLayout.DoorSill + (DoorHeight * Reach / 2f), HubLayout.EntryZ - 1.6f);

        private readonly Camera camera;
        private readonly Material material;
        private readonly RenderSettingsSnapshot hubSettings;
        private readonly RenderSettingsSnapshot roomSettings = RenderSettingsSnapshot.Capture();
        private RenderTexture? texture;
        private Camera? viewer;

        public LobbyView(MeshRenderer screen, Material portalScreen, int hubMask, RenderSettingsSnapshot hub)
        {
            Screen = screen;
            hubSettings = hub;
            material = new Material(portalScreen);
            material.SetFloat(BrightnessProperty, Brightness);
            screen.sharedMaterial = material;
            camera = new GameObject(nameof(LobbyView)).AddComponent<Camera>();
            camera.cullingMask = hubMask;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.depth = -100f;
            RenderPipelineManager.beginCameraRendering += OnBeginCamera;
            RenderPipelineManager.endCameraRendering += OnEndCamera;
        }

        public MeshRenderer Screen { get; }

        public void Dispose()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
            RenderPipelineManager.endCameraRendering -= OnEndCamera;
            if (camera != null)
                Object.Destroy(camera.gameObject);

            Object.Destroy(material);
            ReleaseTexture();
        }

        public void Follow()
        {
            if (viewer == null || !viewer.isActiveAndEnabled)
                viewer = Array.Find(Camera.allCameras, active => active != camera && active.targetTexture == null);

            camera.enabled = viewer != null;
            if (viewer == null)
                return;

            FitTexture();
            Transform door = Screen.transform;
            Vector3 eye = Vector3.Scale(door.InverseTransformPoint(viewer.transform.position), new Vector3(Reach, DoorHeight * Reach, Reach));
            camera.transform.SetPositionAndRotation(
                Entrance + (EntranceRotation * eye),
                EntranceRotation * Quaternion.Inverse(door.rotation) * viewer.transform.rotation);
            camera.fieldOfView = viewer.fieldOfView;
            camera.nearClipPlane = MinClipDistance;
            camera.farClipPlane = ViewDistance;
            camera.ResetProjectionMatrix();
            if (-eye.z < MinClipDistance)
                return;

            Matrix4x4 worldToCamera = camera.worldToCameraMatrix;
            Vector3 point = worldToCamera.MultiplyPoint(Entrance);
            Vector3 normal = worldToCamera.MultiplyVector(EntranceRotation * Vector3.forward).normalized;
            camera.projectionMatrix = camera.CalculateObliqueMatrix(new Vector4(normal.x, normal.y, normal.z, -Vector3.Dot(point, normal)));
        }

        private void OnBeginCamera(ScriptableRenderContext context, Camera renderingCamera)
        {
            if (renderingCamera == camera)
                hubSettings.Apply();
        }

        private void OnEndCamera(ScriptableRenderContext context, Camera renderingCamera)
        {
            if (renderingCamera == camera)
                roomSettings.Apply();
        }

        private void FitTexture()
        {
            int width = Mathf.Max(1, UnityEngine.Screen.width);
            int height = Mathf.Max(1, UnityEngine.Screen.height);
            if (texture != null && texture.width == width && texture.height == height)
                return;

            ReleaseTexture();
            texture = new RenderTexture(width, height, 24);
            camera.targetTexture = texture;
            material.SetTexture(TextureProperty, texture);
        }

        private void ReleaseTexture()
        {
            if (texture == null)
                return;

            if (camera != null)
                camera.targetTexture = null;

            texture.Release();
            Object.Destroy(texture);
            texture = null;
        }
    }
}
