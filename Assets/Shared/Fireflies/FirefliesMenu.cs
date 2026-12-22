using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Fireflies
{
    public enum FirefliesChoice
    {
        None,
        Play,
        Lobby,
    }

    public sealed class FirefliesMenu
    {
        private const float Width = 760f;
        private const float RowHeight = 60f;
        private const float StepWidth = 240f;
        private const float StepDrawing = 170f;
        private const float StepLabel = 40f;
        private const float StepSeconds = 2.4f;

        private static readonly string[] Steps = { "Pinch to catch", "Open to let go", "Wave moths away" };

        private readonly IUiLayer layer;
        private readonly IUiMenuList list;
        private readonly IUiDrawing? steps;
        private float time;

        private FirefliesMenu(IUiLayers layers, string heading, string detail, string play, bool showSteps)
        {
            layer = layers.Layer("FirefliesMenu", UiLayerOrder.Screen);
            layer.Scrim(0.55f).Show(true);
            Vector2 size = layer.Size;
            float stepsHeight = showSteps ? StepDrawing + StepLabel + 48f : 0f;
            float height = 150f + stepsHeight + (2f * RowHeight);
            float left = (size.X - Width) / 2f;
            float top = (size.Y - height) / 2f;

            IUiText title = layer.Text(new UiRect(left, top, Width, 84f), UiType.Display, true, TextAlign.Center, UiSkin.Current.Ink);
            title.Text = heading;
            IUiText caption = layer.Text(new UiRect(left, top + 88f, Width, 40f), UiType.Body, false, TextAlign.Center, UiSkin.Current.InkDim);
            caption.Text = detail;

            if (showSteps)
            {
                float stepsLeft = (size.X - (StepWidth * Steps.Length)) / 2f;
                steps = layer.Drawing(new UiRect(stepsLeft, top + 150f, StepWidth * Steps.Length, StepDrawing));
                for (int i = 0; i < Steps.Length; i++)
                {
                    IUiText label = layer.Text(new UiRect(stepsLeft + (i * StepWidth), top + 150f + StepDrawing, StepWidth, StepLabel), UiType.Small, false, TextAlign.Center, UiSkin.Current.Ink);
                    label.Text = Steps[i];
                }
            }

            list = layer.MenuList(new UiRect((size.X - 360f) / 2f, top + 150f + stepsHeight, 360f, 2f * RowHeight), 2, RowHeight, UiType.Heading);
            list.AllowBack = false;
            list.SetItems(new List<MenuEntry> { new(play), new("Lobby") }, 0);
        }

        public static FirefliesMenu Title(IUiLayers layers, int best)
        {
            return new FirefliesMenu(layers, "Fireflies", best > 0 ? $"Best {best}" : string.Empty, "Play", true);
        }

        public static FirefliesMenu Results(IUiLayers layers, int score, int best)
        {
            string caught = score == 1 ? "1 firefly" : $"{score} fireflies";
            return new FirefliesMenu(layers, caught, score > best ? "New best" : $"Best {best}", "Play again", false);
        }

        public FirefliesChoice Tick(float deltaTime)
        {
            time += deltaTime;
            layer.Mouse.Tick();
            list.Tick(deltaTime);
            if (steps != null)
                DrawSteps(steps.Canvas);

            if (!UiFocus.IsFree || list.HandleInput(deltaTime, layer.Mouse) != MenuAction.Confirmed)
                return FirefliesChoice.None;

            return list.Selected == 0 ? FirefliesChoice.Play : FirefliesChoice.Lobby;
        }

        public void Close() => layer.Close();

        private void DrawSteps(UiMeshCanvas canvas)
        {
            float phase = (time % StepSeconds) / StepSeconds;
            canvas.View = new UiRect(0f, 0f, StepWidth * Steps.Length, StepDrawing);
            canvas.Begin();
            DrawCatch(canvas, new Vector2(StepWidth * 0.5f, StepDrawing * 0.5f), phase);
            DrawLetGo(canvas, new Vector2(StepWidth * 1.5f, StepDrawing * 0.5f), phase);
            DrawWave(canvas, new Vector2(StepWidth * 2.5f, StepDrawing * 0.5f), phase);
            canvas.End();
        }

        private static void DrawCatch(UiMeshCanvas canvas, Vector2 center, float phase)
        {
            float pinch = Math.Clamp((phase - 0.2f) / 0.3f, 0f, 1f);
            PondScene.DrawFirefly(canvas, FireflyKind.Amber, center, 0.5f + (0.5f * pinch));
            HandDrawing.Ring(canvas, center, pinch, false, UiPalette.Text);
        }

        private static void DrawLetGo(UiMeshCanvas canvas, Vector2 center, float phase)
        {
            float travel = Math.Clamp(phase / 0.5f, 0f, 1f);
            float open = Math.Clamp((phase - 0.55f) / 0.2f, 0f, 1f);
            Vector2 lantern = center + new Vector2(50f, 0f);
            Vector2 hand = Vector2.Lerp(center + new Vector2(-70f, -20f), lantern, travel);
            Rgba color = PondScene.Color(FireflyKind.Teal);
            canvas.Glow(lantern, 90f, color.WithAlpha(0.25f + (0.3f * open)));
            canvas.Rect(new UiRect(lantern.X - 30f, lantern.Y - 38f, 60f, 76f), color.Darkened(0.45f - (0.25f * open)));
            PondScene.Sign(canvas, FireflyKind.Teal, lantern, 14f, UiPalette.Backdrop);
            if (open < 1f)
                PondScene.DrawFirefly(canvas, FireflyKind.Teal, hand, 0.5f);
            HandDrawing.Ring(canvas, hand, 1f - open, false, UiPalette.Text);
        }

        private static void DrawWave(UiMeshCanvas canvas, Vector2 center, float phase)
        {
            float sweep = Math.Clamp((phase - 0.3f) / 0.2f, 0f, 1f);
            Vector2 hand = center + new Vector2(-70f + (120f * sweep), 20f);
            float push = Math.Clamp((phase - 0.38f) / 0.3f, 0f, 1f);
            canvas.PushModulate(new Rgba(1f, 1f, 1f, 1f - push));
            PondScene.DrawMoth(canvas, center + new Vector2(10f + (80f * push), -10f - (30f * push)), MathF.Sin(phase * 60f));
            canvas.PopModulate();
            if (sweep > 0f)
                canvas.Line(center + new Vector2(-70f, 20f), hand, UiPalette.Text.WithAlpha(0.4f), 4f, true);
            HandDrawing.Ring(canvas, hand, 0f, false, UiPalette.Text);
        }
    }
}
