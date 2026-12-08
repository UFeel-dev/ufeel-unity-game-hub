namespace GameHub.Common
{
    public interface ITabStrip
    {
        int Selected { get; }

        void Layout();

        void SelectTab(int index);

        /// <returns>True when a click changed the tab.</returns>
        bool HandleInput(IPointer mouse);

        void Tick(float deltaTime);
    }
}
