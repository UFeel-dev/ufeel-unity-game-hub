using System.Numerics;
using GameHub.Platform;
using UFeel;

namespace GameHub.Common
{
    public sealed class HandControlView
    {
        private const float ViewWidth = 200f;
        private const float ViewHeight = 150f;
        private const float Margin = 36f;
        private const float LabelHeight = 34f;
        private const float BoneWidth = 3f;
        private const float ArrowSize = 22f;
        private const int LabelSize = 21;

        private readonly IUiLayer layer;
        private readonly IUiDrawing drawing;

        public HandControlView(IUiLayer layer)
        {
            this.layer = layer;
            drawing = layer.Drawing(new UiRect(Vector2.Zero, layer.Size));
            drawing.Visible = false;
        }

        public static string Instruction(IUFeel ufeel, HandMenuInput input)
        {
            if (!ufeel.IsAvailable || ufeel.FrameStatus == UFeelStatus.CameraUnavailable)
                return "No camera";
            if (input.Hand is not { } hand)
                return input.IsAwake ? "Show your hand" : "Show an open hand";
            if ((hand.Feedback & HandFeedback.TooClose) != 0)
                return "Move back";
            if ((hand.Feedback & HandFeedback.TooFar) != 0)
                return "Come closer";
            return input.IsAwake || input.WakeProgress > 0f ? string.Empty : "Open your hand";
        }

        public void Tick()
        {
            bool visible = HandControl.IsListening;
            drawing.Visible = visible;
            if (!visible)
                return;

            Vector2 size = layer.Size;
            drawing.Rect = new UiRect(Vector2.Zero, size);
            HandMenuInput input = HandControl.Current;
            UiMeshCanvas canvas = drawing.Canvas;
            canvas.View = new UiRect(Vector2.Zero, size);
            canvas.Begin();
            DrawCamera(canvas, input, size);
            DrawPointer(canvas, input, size);
            canvas.End();
        }

        public void Close() => layer.Close();

        private static void DrawPointer(UiMeshCanvas canvas, HandMenuInput input, Vector2 size)
        {
            if (input.Hand is not { } hand || input.Point is not { } point)
                return;

            Vector2 center = new(point.X * size.X, point.Y * size.Y);
            if (!input.IsAwake)
            {
                HandDrawing.Progress(canvas, center, input.WakeProgress, UiPalette.Accent);
                return;
            }

            if (HandControl.Point == null)
                return;

            HandDrawing.Progress(canvas, center, input.BackProgress, UiPalette.Text);
            HandDrawing.Ring(canvas, center, hand.PinchStrength, input.Held, input.Held ? UiPalette.Accent : UiPalette.Text);
        }

        private static void DrawCamera(UiMeshCanvas canvas, HandMenuInput input, Vector2 size)
        {
            string instruction = Instruction(HubServices.UFeel, input);
            float height = ViewHeight + (instruction.Length > 0 ? LabelHeight : 0f);
            UiRect panel = new(size.X - Margin - ViewWidth, size.Y - Margin - height, ViewWidth, height);
            UiRect view = new(panel.X, panel.Y, ViewWidth, ViewHeight);
            canvas.Rect(panel, UiPalette.Backdrop.WithAlpha(0.82f));
            canvas.Rect(panel, UiPalette.Line, false, 1f);
            if (instruction.Length > 0)
            {
                float width = canvas.MeasureText(instruction, LabelSize).X;
                canvas.Text(new Vector2(panel.Center.X - (width / 2f), panel.End.Y - 12f), instruction, LabelSize, UiPalette.Warning);
            }

            foreach (Hand hand in HubServices.UFeel.HandTracking.Hands)
            {
                bool leads = input.Hand?.Id == hand.Id;
                HandDrawing.Bones(canvas, hand, view, leads ? UiPalette.Text : UiPalette.TextFaint, BoneWidth);
                if (leads)
                    HandDrawing.EdgeArrows(canvas, hand.Feedback, view, ArrowSize, UiPalette.Warning);
            }
        }
    }
}
