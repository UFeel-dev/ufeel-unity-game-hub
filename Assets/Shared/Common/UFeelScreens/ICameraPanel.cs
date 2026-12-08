namespace GameHub.Common
{
    public interface ICameraPanel
    {
        bool IsVisible { get; }

        void Toggle();

        void Tick();
    }
}
