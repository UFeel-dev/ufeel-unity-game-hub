using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.RhythmGame
{
    public sealed class RhythmPause
    {
        public const int ResumeRow = 0;
        public const int RetryRow = 1;
        public const int SongListRow = 2;

        private const float Width = 520f;
        private const float RowHeight = 64f;
        private const float Gap = 48f;

        private static readonly MenuEntry[] Entries =
        {
            new("Resume"),
            new("Retry"),
            new("Song list"),
        };

        private static readonly KeyHint[] Hints =
        {
            new("Select", 0, KeyHint.Up, KeyHint.Down),
            new("Confirm", 0, HintKey.Confirm),
            new("Resume", 0, HintKey.Back),
        };

        private readonly IUiLayer layer;
        private readonly IUiMenuList list;

        public RhythmPause(IUiLayers layers)
        {
            layer = layers.Layer("RhythmPause", UiLayerOrder.Screen);
            Vector2 size = layer.Size;
            layer.Scrim(0.72f).Show(true);
            float height = Entries.Length * RowHeight;
            float top = (size.Y - height) / 2f;
            const float left = UiType.Margin;
            float width = MathF.Min(Width, (size.X / 2f) - (RhythmPlayfield.Width / 2f) - left - Gap);
            IUiText title = layer.Text(new UiRect(left, top - 96f, width, 64f), UiType.Title, true, TextAlign.Left, UiPalette.Text);
            title.Text = "Paused";
            list = layer.MenuList(new UiRect(left, top, width, height), Entries.Length, RowHeight, UiType.Heading);
            list.SetItems(Entries, ResumeRow);
            layer.KeyBar().SetHints(Hints);
        }

        public int Selected => list.Selected;

        public MenuAction Tick(float deltaTime)
        {
            layer.Mouse.Tick();
            list.Tick(deltaTime);
            return list.HandleInput(deltaTime, layer.Mouse);
        }

        public void Close() => layer.Close();
    }
}
