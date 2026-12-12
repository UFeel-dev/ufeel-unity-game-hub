using System.Numerics;
using GameHub.Common;

namespace GameHub.RhythmGame
{
    public sealed class RhythmBackdrop
    {
        private const float Cell = 60f;

        private readonly IUiDrawing drawing;
        private readonly Vector2 size;
        private RhythmSkin? drawn;

        public RhythmBackdrop(IUiLayers layers)
        {
            IUiLayer layer = layers.Layer("RhythmGrid", UiLayerOrder.Target, false);
            size = layer.Size;
            drawing = layer.Drawing(new UiRect(Vector2.Zero, size));
        }

        public void SetSkin(RhythmSkin skin)
        {
            if (drawn == skin)
                return;

            drawn = skin;
            UiMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            if (skin == RhythmSkin.Monitor)
            {
                for (float x = (size.X / 2f) % Cell; x < size.X; x += Cell)
                    canvas.Line(new Vector2(x, 0f), new Vector2(x, size.Y), RhythmColors.Grid, 1f);

                for (float y = size.Y % Cell; y < size.Y; y += Cell)
                    canvas.Line(new Vector2(0f, y), new Vector2(size.X, y), RhythmColors.Grid, 1f);
            }

            canvas.End();
        }
    }
}
