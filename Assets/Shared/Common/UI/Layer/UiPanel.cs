namespace GameHub.Common
{
    public static class UiPanel
    {
        public const float TickLength = 18f;

        private const float TickWidth = 2f;
        private static readonly Rgba Border = new(UiPalette.Text, 0.1f);
        private static readonly Rgba Tick = new(UiPalette.TextDim, 0.6f);

        public static IUiBox Panel(this IUiLayer layer, UiRect rect, float opacity = 0.94f, IUiNode? parent = null)
        {
            IUiBox fill = layer.Solid(rect, new Rgba(UiPalette.Backdrop, opacity), parent);
            layer.Frame(new UiRect(0f, 0f, rect.Width, rect.Height), Border, Tick, fill);
            return fill;
        }

        public static void Frame(this IUiLayer layer, UiRect rect, IUiNode? parent = null) => layer.Frame(rect, Border, Tick, parent);

        public static void Frame(this IUiLayer layer, UiRect rect, Rgba border, Rgba tick, IUiNode? parent = null)
        {
            float right = rect.X + rect.Width;
            float bottom = rect.Y + rect.Height;
            layer.Solid(new UiRect(rect.X, rect.Y, rect.Width, 1f), border, parent);
            layer.Solid(new UiRect(rect.X, bottom - 1f, rect.Width, 1f), border, parent);
            layer.Solid(new UiRect(rect.X, rect.Y, 1f, rect.Height), border, parent);
            layer.Solid(new UiRect(right - 1f, rect.Y, 1f, rect.Height), border, parent);
            if (tick.A <= 0f)
                return;

            float length = System.MathF.Min(TickLength, System.MathF.Min(rect.Width, rect.Height) / 3f);
            foreach ((float x, float y, float dx, float dy) in new[] { (rect.X, rect.Y, 1f, 1f), (right, rect.Y, -1f, 1f), (rect.X, bottom, 1f, -1f), (right, bottom, -1f, -1f) })
            {
                float left = dx > 0f ? x - 1f : x - length + 1f;
                float top = dy > 0f ? y - 1f : y - length + 1f;
                layer.Solid(new UiRect(left, dy > 0f ? y - 1f : y - TickWidth + 1f, length, TickWidth), tick, parent);
                layer.Solid(new UiRect(dx > 0f ? x - 1f : x - TickWidth + 1f, top, TickWidth, length), tick, parent);
            }
        }
    }
}
