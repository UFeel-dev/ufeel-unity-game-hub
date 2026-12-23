namespace GameHub.Common
{
    public sealed class EyeControlView
    {
        private readonly IUiLayer layer;
        private readonly IUiGazeMarker marker;

        public EyeControlView(IUiLayer layer)
        {
            this.layer = layer;
            marker = layer.GazeMarker();
        }

        public void Tick(float deltaTime)
        {
            if (EyeControl.IsListening)
                marker.Show(EyeControl.Current.Point, EyeControl.Current.CloseProgress, deltaTime);
            else
                marker.Show(null, 0f, deltaTime);
        }

        public void Close() => layer.Close();
    }
}
