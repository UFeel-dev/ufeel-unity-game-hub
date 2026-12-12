using GameHub.Common;
using System.Numerics;

namespace GameHub.Survivor
{
    public static class SurvivorArenaSanctuary
    {
        public const float Radius = 520f;

        public static void Draw(IUiCanvas canvas, SurvivorArenaTheme theme)
        {
            canvas.Circle(Vector2.Zero, Radius, theme.SanctuaryFill);
            canvas.Arc(Vector2.Zero, 370f, 0f, SurvivorMath.Tau, 96, theme.SanctuaryRune, 3f, true);
            canvas.Arc(Vector2.Zero, 500f, 0f, SurvivorMath.Tau, 128, theme.SanctuaryRune, 2f, true);
            for (int i = 0; i < 8; i++)
            {
                Vector2 direction = SurvivorMath.FromAngle(i * SurvivorMath.Tau / 8f);
                canvas.Line(direction * 390f, direction * 465f, theme.SanctuaryRune, 4f, true);
                canvas.Circle(direction * 480f, 7f, theme.SanctuaryRune);
            }
        }
    }
}
