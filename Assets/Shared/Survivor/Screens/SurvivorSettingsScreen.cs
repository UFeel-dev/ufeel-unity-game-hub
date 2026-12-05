using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorSettingsScreen : ISurvivorScreen
    {
        private readonly IUiLayer layer;
        private readonly SettingsPanel panel;

        public SurvivorSettingsScreen(IUiLayers layers)
        {
            layer = layers.Layer("SurvivorSettingsMenu", UiLayerOrder.Pause);
            panel = new SettingsPanel(layer.Hub);
            panel.Show();
        }

        public int? Tick(float deltaTime)
        {
            layer.Mouse.Tick();
            panel.Tick(deltaTime, layer.Mouse);
            return panel.IsVisible ? null : 0;
        }

        public void Close()
        {
            panel.Hide();
            layer.Close();
        }
    }
}
