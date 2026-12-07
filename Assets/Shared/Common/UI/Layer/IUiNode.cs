namespace GameHub.Common
{
    public interface IUiNode
    {
        UiRect Rect { get; set; }

        bool Visible { get; set; }

        float Alpha { get; set; }

        float Scale { get; set; }

        void Remove();
    }
}
