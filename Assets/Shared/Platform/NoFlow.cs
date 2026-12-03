namespace GameHub.Platform
{
    public sealed class NoFlow : IHubFlow
    {
        public string Scene => string.Empty;

        public bool IsInHub => true;

        public void ReturnToHub()
        {
        }

        public void Quit()
        {
        }
    }
}
