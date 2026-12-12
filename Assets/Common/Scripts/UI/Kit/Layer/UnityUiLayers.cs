using UnityEngine;

namespace GameHub.Common
{
    public sealed class UnityUiLayers : IUiLayers
    {
        private readonly UiKit kit;
        private readonly Transform owner;
        private readonly bool gammaBlend;

        public UnityUiLayers(UiKit kit, Transform owner, bool gammaBlend = false)
        {
            this.kit = kit;
            this.owner = owner;
            this.gammaBlend = gammaBlend;
        }

        public IUiLayer Layer(string name, UiLayerOrder order, bool hideUnderMenus = true) => new UnityUiLayer(kit, owner, name, order, hideUnderMenus, gammaBlend);
    }
}
