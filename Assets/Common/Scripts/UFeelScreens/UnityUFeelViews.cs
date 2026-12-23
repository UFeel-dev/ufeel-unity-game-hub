using UnityEngine;

namespace GameHub.Common
{
    public sealed class UnityUFeelViews : IUFeelViews
    {
        private const float ToastOffset = 40f;

        private readonly UiKit kit;
        private readonly RectTransform canvas;

        public UnityUFeelViews(UiKit kit, RectTransform canvas)
        {
            this.kit = kit;
            this.canvas = canvas;
        }

        public ICameraPanel CameraPanel() => new CameraPanel(kit, canvas);

        public IToast Toast() => new Toast(kit, canvas, new Vector2(0.5f, 1f), ToastOffset);

        public IEyeTrackingCalibrationView EyeTrackingCalibration() => new EyeTrackingCalibrationView(kit, canvas);

        public IEmotionCalibrationView EmotionCalibration() => new EmotionCalibrationView(kit, canvas);

        public IUiLayer HandLayer() => new UnityUiLayer(kit, canvas.parent, "HandControl", UiLayerOrder.Hands, false);

        public IUiLayer EyeLayer() => new UnityUiLayer(kit, canvas.parent, "EyeControl", UiLayerOrder.Hands, false);
    }
}
