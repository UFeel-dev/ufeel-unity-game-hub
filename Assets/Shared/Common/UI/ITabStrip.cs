namespace GameHub.Common
{
    public interface ITabStrip
    {
        int Selected { get; }

        void Layout();

        void SelectTab(int index);

        bool HandleInput(IPointer mouse);

        void Tick(float deltaTime);
    }
}
