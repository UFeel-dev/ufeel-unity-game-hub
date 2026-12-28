using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Fireflies
{
    public static class FirefliesMenu
    {
        public static StepsMenu Title(IUiLayers layers, int best)
        {
            return new StepsMenu(layers, "Fireflies", best > 0 ? $"Best {best}" : string.Empty, "Play", ("Pinch to catch", DrawCatch), ("Open to let go", DrawLetGo), ("Wave moths away", DrawWave));
        }

        public static StepsMenu Results(IUiLayers layers, int score, int best)
        {
            string caught = score == 1 ? "1 firefly" : $"{score} fireflies";
            return new StepsMenu(layers, caught, score > best ? "New best" : $"Best {best}", "Play again");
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
