namespace GameHub.Common
{
    public sealed class UnityUiGazeMarker : IUiGazeMarker
    {
        private readonly GazeMarker marker;

        public UnityUiGazeMarker(GazeMarker marker)
        {
            this.marker = marker;
        }

        public void Show((float X, float Y)? point, float progress, float deltaTime) => marker.Set(point, progress, deltaTime);
    }
}
