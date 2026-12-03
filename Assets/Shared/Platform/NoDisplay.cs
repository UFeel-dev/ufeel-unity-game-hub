namespace GameHub.Platform
{
    public sealed class NoDisplay : IHubDisplay
    {
        public bool IsFullscreen => false;

        public void Apply(bool fullscreen, bool vsync)
        {
        }
    }
}
