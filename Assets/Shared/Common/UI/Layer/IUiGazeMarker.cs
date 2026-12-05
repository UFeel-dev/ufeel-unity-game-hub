namespace GameHub.Common
{
    public interface IUiGazeMarker
    {
        void Show((float X, float Y)? point, float progress, float deltaTime);
    }
}
