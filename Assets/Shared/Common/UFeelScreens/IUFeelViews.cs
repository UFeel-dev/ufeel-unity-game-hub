namespace GameHub.Common
{
    /// <summary>Creates the engine-drawn UFeel views, each one on top of the previous ones.</summary>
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
