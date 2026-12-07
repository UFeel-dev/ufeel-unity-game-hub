namespace GameHub.Platform
{
    public interface IHubFlow
    {
        string LoadedScene { get; }

        void LoadHub();

        void Quit();
    }
}
