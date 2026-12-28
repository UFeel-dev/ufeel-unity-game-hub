using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.RhythmGame
{
    public sealed class RhythmKeys
    {
        public const int SlotCount = 2;

        private const float TitleTop = 80f;
        private const float ColumnWidth = 180f;
        private const float HeartSize = 72f;
        private const float HeartY = -170f;
        private const float SlotWidth = 150f;
        private const float SlotHeight = 64f;
        private const float SlotTop = -70f;
        private const float SlotGap = 20f;
        private const float BlinkSpeed = 6f;
        private const string Waiting = "Press a key";

        private static readonly Rgba Plate = new(UiPalette.Text, 0.07f);
        private static readonly Rgba SelectedPlate = new(UiPalette.Text, 0.14f);

        private readonly IUiLayer layer;
        private readonly IUiDrawing drawing;
        private readonly IUiText[] labels = new IUiText[LaneMask.LaneCount * SlotCount];
        private readonly string[] keys = new string[LaneMask.LaneCount * SlotCount];
        private readonly Vector2 center;
        private int selected;
        private bool listening;
        private float time;

        public RhythmKeys(IUiLayers layers)
        {
            layer = layers.Layer("RhythmKeys", UiLayerOrder.Screen);
            Vector2 size = layer.Size;
            center = size / 2f;
            drawing = layer.Drawing(new UiRect(Vector2.Zero, size));
            IUiText title = layer.Text(new UiRect(UiType.Margin, TitleTop, 600f, 64f), UiType.Title, true, TextAlign.Left, UiPalette.Text);
            title.Text = "Keys";
            for (int i = 0; i < labels.Length; i++)
            {
                labels[i] = layer.Text(Slot(i), UiType.Body, true, TextAlign.Center, UiPalette.TextDim);
                keys[i] = string.Empty;
            }
        }

        public IUiPointer Mouse => layer.Mouse;

        public static int Index(int lane, int slot) => (slot * LaneMask.LaneCount) + lane;

        public void SetLabel(int index, string label)
        {
            keys[index] = label;
            Refresh();
        }

        public void SetSelection(int index, bool isListening)
        {
            selected = index;
            listening = isListening;
            Refresh();
        }

        public int? PressedSlot()
        {
            if (!layer.Mouse.Pressed)
                return null;

            for (int i = 0; i < labels.Length; i++)
            {
                if (Slot(i).Contains(layer.Mouse.Screen))
                    return i;
            }

            return null;
        }

        public void Tick(float deltaTime)
        {
            time += deltaTime;
            layer.Mouse.Tick();
            float blink = listening ? 0.55f + (0.45f * MathF.Sin(time * BlinkSpeed)) : 1f;
            labels[selected].Alpha = blink;

            UiMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            for (int lane = 0; lane < LaneMask.LaneCount; lane++)
                RhythmShapes.HeartIcon(canvas, new Vector2(ColumnX(lane), center.Y + HeartY), HeartSize, new Rgba(RhythmColors.Lane(lane), 0.85f));

            for (int i = 0; i < labels.Length; i++)
            {
                UiRect slot = Slot(i);
                bool isSelected = i == selected;
                canvas.Rect(slot, isSelected ? SelectedPlate : Plate);
                if (isSelected)
                    canvas.Rect(slot, new Rgba(UiPalette.Text, blink), false, 2f);
            }

            canvas.End();
        }

        public void Close() => layer.Close();

        private float ColumnX(int lane) => center.X + ((lane - ((LaneMask.LaneCount - 1) / 2f)) * ColumnWidth);

        private UiRect Slot(int index)
        {
            int lane = index % LaneMask.LaneCount;
            int slot = index / LaneMask.LaneCount;
            float top = center.Y + SlotTop + (slot * (SlotHeight + SlotGap));
            return new UiRect(ColumnX(lane) - (SlotWidth / 2f), top, SlotWidth, SlotHeight);
        }

        private void Refresh()
        {
            for (int i = 0; i < labels.Length; i++)
            {
                bool waiting = listening && i == selected;
                string key = string.IsNullOrEmpty(keys[i]) ? "-" : keys[i];
                labels[i].Text = waiting ? Waiting : key;
                labels[i].FontSize = waiting ? UiType.Small : UiType.Body;
                labels[i].Color = i == selected ? UiPalette.Text : UiPalette.TextDim;
                labels[i].Alpha = 1f;
            }
        }
    }
}
