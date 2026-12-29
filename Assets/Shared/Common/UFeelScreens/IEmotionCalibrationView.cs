namespace GameHub.Common
{
    public interface IEmotionCalibrationView : ICalibrationView
    {
        void Draw(string emotion, string instruction, string status, float progress);
    }
}
