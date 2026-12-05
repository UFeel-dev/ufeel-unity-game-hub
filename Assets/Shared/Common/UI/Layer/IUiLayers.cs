namespace GameHub.Common
{
    public interface IUiLayers
    {
        IUiLayer Layer(string name, UiLayerOrder order, bool hideUnderMenus = true);
    }
}
