namespace GameHub.Common
{
    public interface IEyeTrackingCalibrationView : ICalibrationView
    {
        /// <summary>Draws the target at a normalized position, y pointing down, its pulse going from 0 to 1.</summary>
        void Draw(float x, float y, float pulse, string instruction, string status);
    }
}
