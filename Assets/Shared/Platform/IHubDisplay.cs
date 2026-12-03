namespace GameHub.Platform
{
    public interface IHubDisplay
    {
        bool IsFullscreen { get; }

        void Apply(bool fullscreen, bool vsync);
    }
}
