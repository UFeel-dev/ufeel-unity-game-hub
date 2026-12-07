namespace GameHub.Common
{
    public interface IUiIcon : IUiNode
    {
        UiIcon Icon { get; set; }

        Rgba Color { get; set; }
    }
}
