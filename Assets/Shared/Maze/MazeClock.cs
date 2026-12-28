using System;
using System.Globalization;

namespace GameHub.Maze
{
    public static class MazeClock
    {
        public static string Format(float seconds)
        {
            int total = (int)MathF.Max(0f, MathF.Round(seconds));
            return string.Format(CultureInfo.InvariantCulture, "{0}:{1:00}", total / 60, total % 60);
        }
    }
}
