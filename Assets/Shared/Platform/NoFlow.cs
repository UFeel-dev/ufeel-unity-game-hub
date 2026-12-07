namespace GameHub.Platform
{
    public sealed class NoFlow : IHubFlow
    {
        public string LoadedScene => string.Empty;

        public void LoadHub()
        {
        }

        public void Quit()
        {
        }
    }
}
