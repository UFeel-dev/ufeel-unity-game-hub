namespace GameHub.Common
{
    public interface IUFeelViews
    {
        ICameraPanel CameraPanel();

        IToast Toast();

        IEyeTrackingCalibrationView EyeTrackingCalibration();

        IEmotionCalibrationView EmotionCalibration();

        IUiLayer HandLayer();

        IUiLayer EyeLayer();
    }
}
