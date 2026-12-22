using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Semaphore
{
    public static class SemaphoreMenu
    {
        private const float SailorScale = 0.3f;

        public static StepsMenu Title(IUiLayers layers, int best)
        {
            return new StepsMenu(layers, "Semaphore", best > 0 ? $"Best {best}" : string.Empty, "Play", ("Copy the flags", DrawCopy), ("Hold each letter", DrawHold), ("Finish before the rocks", DrawRocks));
        }

        public static StepsMenu Results(IUiLayers layers, int docked, int best)
        {
            string saved = docked == 1 ? "1 ship saved" : $"{docked} ships saved";
            return new StepsMenu(layers, saved, docked > best ? "New best" : $"Best {best}", "Play again");
        }

        private static void DrawCopy(UiMeshCanvas canvas, Vector2 center, float phase)
        {
            float raise = Math.Clamp((phase - 0.15f) / 0.35f, 0f, 1f);
            Signal target = Signal.Of('R');
            Arms arms = new(90f * raise, 90f * raise);
            Vector2 chest = center + new Vector2(0f, -26f);
            SignalDrawing.Target(canvas, chest, target, target.Held(arms), 1f, SailorScale);
            SignalDrawing.Sailor(canvas, chest, arms, SailorScale);
        }

        private static void DrawHold(UiMeshCanvas canvas, Vector2 center, float phase)
        {
            float hold = Math.Clamp((phase - 0.2f) / 0.5f, 0f, 1f);
            HarbourScene.LetterTile(canvas, center, 'R', hold >= 1f, hold, true);
        }

        private static void DrawRocks(UiMeshCanvas canvas, Vector2 center, float phase)
        {
            HarbourScene.Rocks(canvas, center + new Vector2(-70f, 46f), 0.34f);
            HarbourScene.DrawShip(canvas, center + new Vector2(84f - (70f * phase), 44f), 0.42f, -1f);
            HarbourScene.TimeBar(canvas, new UiRect(center.X - 80f, center.Y - 60f, 160f, 8f), 1f - phase);
        }
    }
}
