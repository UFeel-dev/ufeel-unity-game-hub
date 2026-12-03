namespace GameHub.Platform
{
    public interface IHubFlow
    {
        /// <summary>Gets the scene the player is in, kept by a game while it swaps its own sub-scenes.</summary>
        string Scene { get; }

        bool IsInHub { get; }

        void ReturnToHub();

        void Quit();
    }
}
