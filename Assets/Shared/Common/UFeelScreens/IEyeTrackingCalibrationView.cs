namespace GameHub.Common
{
    public interface IEyeTrackingCalibrationView : ICalibrationView
    {
        void Draw(float x, float y, float pulse, string instruction, string status);
    }
}
