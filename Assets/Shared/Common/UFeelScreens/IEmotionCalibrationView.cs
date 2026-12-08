namespace GameHub.Common
{
    public interface IEmotionCalibrationView : ICalibrationView
    {
        /// <summary>Draws the camera frame with the texts and the progress, from 0 to 1.</summary>
        void Draw(string emotion, string instruction, string status, float progress);
    }
}
