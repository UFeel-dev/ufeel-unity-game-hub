using UnityEngine;
using UnityEngine.UI;

namespace GameHub.Common
{
    public static class UiCanvas
    {
        public const int HubOrder = 10;
        public const int GameOrder = 50;
        public const int FullScreenGameOrder = 100;
        public const int PauseOrder = 500;
        public const int SystemOrder = 1000;

        private static readonly Vector2 ReferenceResolution = new(1920f, 1080f);

        public static Vector2 Size => new(ReferenceResolution.y * Screen.width / Mathf.Max(1, Screen.height), ReferenceResolution.y);

        public static float PixelScale => Mathf.Max(1, Screen.height) / ReferenceResolution.y;

        public static RectTransform Create(string name, Transform? parent, int sortingOrder, bool hideUnderMenus = true)
        {
            GameObject root = new(name, typeof(RectTransform)) { layer = UiKit.UiLayer };
            root.transform.SetParent(parent, false);

            Canvas canvas = AddCanvas(root, RenderMode.ScreenSpaceOverlay);
            canvas.sortingOrder = sortingOrder;

            CanvasScaler scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 1f;

            if (hideUnderMenus && sortingOrder < PauseOrder)
                root.AddComponent<MenuCover>();

            return (RectTransform)root.transform;
        }

        public static RectTransform CreateInWorld(string name, Transform parent, Vector2 size, float metersPerUnit)
        {
            RectTransform rect = UiKit.NewRect(name, parent);
            AddCanvas(rect.gameObject, RenderMode.WorldSpace);
            rect.sizeDelta = size;
            rect.localScale = Vector3.one * metersPerUnit;
            return rect;
        }

        private static Canvas AddCanvas(GameObject root, RenderMode mode)
        {
            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = mode;
            canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
            return canvas;
        }
    }
}
