using System;
using System.Collections.Generic;
using System.Numerics;

namespace GameHub.Common
{
    public enum StepsMenuChoice
    {
        None,
        Play,
        Lobby,
    }

    public sealed class StepsMenu
    {
        public const float StepWidth = 240f;
        public const float StepHeight = 170f;

        private const float Width = 760f;
        private const float RowHeight = 60f;
        private const float StepLabel = 40f;
        private const float StepSeconds = 2.4f;

        private readonly IUiLayer layer;
        private readonly IUiMenuList list;
        private readonly (string Label, Action<UiMeshCanvas, Vector2, float> Draw)[] steps;
        private readonly IUiDrawing? drawing;
        private float time;

        public StepsMenu(IUiLayers layers, string heading, string detail, string play, params (string Label, Action<UiMeshCanvas, Vector2, float> Draw)[] steps)
        {
            this.steps = steps;
            layer = layers.Layer(nameof(StepsMenu), UiLayerOrder.Screen);
            layer.Scrim(0.55f).Show(true);
            Vector2 size = layer.Size;
            float stepsHeight = steps.Length > 0 ? StepHeight + StepLabel + 48f : 0f;
            float height = 150f + stepsHeight + (2f * RowHeight);
            float left = (size.X - Width) / 2f;
            float top = (size.Y - height) / 2f;

            IUiText title = layer.Text(new UiRect(left, top, Width, 84f), UiType.Display, true, TextAlign.Center, UiSkin.Current.Ink);
            title.Text = heading;
            IUiText caption = layer.Text(new UiRect(left, top + 88f, Width, 40f), UiType.Body, false, TextAlign.Center, UiSkin.Current.InkDim);
            caption.Text = detail;

            if (steps.Length > 0)
            {
                float stepsLeft = (size.X - (StepWidth * steps.Length)) / 2f;
                drawing = layer.Drawing(new UiRect(stepsLeft, top + 150f, StepWidth * steps.Length, StepHeight));
                for (int i = 0; i < steps.Length; i++)
                {
                    IUiText label = layer.Text(new UiRect(stepsLeft + (i * StepWidth), top + 150f + StepHeight, StepWidth, StepLabel), UiType.Small, false, TextAlign.Center, UiSkin.Current.Ink);
                    label.Text = steps[i].Label;
                }
            }

            list = layer.MenuList(new UiRect((size.X - 360f) / 2f, top + 150f + stepsHeight, 360f, 2f * RowHeight), 2, RowHeight, UiType.Heading);
            list.AllowBack = false;
            list.SetItems(new List<MenuEntry> { new(play), new("Lobby") }, 0);
        }

        public StepsMenuChoice Tick(float deltaTime)
        {
            time += deltaTime;
            layer.Mouse.Tick();
            list.Tick(deltaTime);
            if (drawing != null)
                DrawSteps(drawing.Canvas);

            if (!UiFocus.IsFree || list.HandleInput(deltaTime, layer.Mouse) != MenuAction.Confirmed)
                return StepsMenuChoice.None;

            return list.Selected == 0 ? StepsMenuChoice.Play : StepsMenuChoice.Lobby;
        }

        public void Close() => layer.Close();

        private void DrawSteps(UiMeshCanvas canvas)
        {
            float phase = (time % StepSeconds) / StepSeconds;
            canvas.View = new UiRect(0f, 0f, StepWidth * steps.Length, StepHeight);
            canvas.Begin();
            for (int i = 0; i < steps.Length; i++)
                steps[i].Draw(canvas, new Vector2(StepWidth * (i + 0.5f), StepHeight * 0.5f), phase);
            canvas.End();
        }
    }
}
