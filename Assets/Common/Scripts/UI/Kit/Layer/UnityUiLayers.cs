using UnityEngine;

namespace GameHub.Common
{
    public sealed class UnityUiLayers : IUiLayers
    {
        private readonly UiKit kit;
        private readonly Transform owner;

        public UnityUiLayers(UiKit kit, Transform owner)
        {
            this.kit = kit;
            this.owner = owner;
        }

        public IUiLayer Layer(string name, UiLayerOrder order, bool hideUnderMenus = true) => new UnityUiLayer(kit, owner, name, order, hideUnderMenus);
    }
}
