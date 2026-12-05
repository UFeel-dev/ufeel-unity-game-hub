namespace GameHub.Common
{
    public interface IUiButton : IUiNode
    {
        string Text { get; set; }

        bool Enabled { get; set; }

        bool Active { get; set; }

        Rgba Accent { get; set; }

        float PreferredWidth(float padding = 12f);

        bool IsHovered(IUiPointer mouse);

        bool Clicked(IUiPointer mouse);

        void Tick(float deltaTime, IUiPointer? mouse);
    }
}
