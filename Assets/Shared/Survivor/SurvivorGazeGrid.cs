using System;

namespace GameHub.Survivor
{
    public sealed class SurvivorGazeGrid
    {
        public const float CenterHalfSize = 0.3f;

        private const float Hysteresis = 0.08f;
        private const float HoldSeconds = 0.1f;

        private int pendingColumn;
        private int pendingRow;
        private float pendingTime;

        public int Column { get; private set; }

        public int Row { get; private set; }

        public (float X, float Y) Direction
        {
            get
            {
                if (Column == 0 && Row == 0)
                    return (0f, 0f);

                float length = MathF.Sqrt((Column * Column) + (Row * Row));
                return (Column / length, Row / length);
            }
        }

        public void Tick(float x, float y, float deltaTime)
        {
            int column = Cell(x, Column);
            int row = Cell(y, Row);
            if (column == Column && row == Row)
            {
                pendingTime = 0f;
                return;
            }

            if (column != pendingColumn || row != pendingRow)
            {
                pendingColumn = column;
                pendingRow = row;
                pendingTime = 0f;
            }

            pendingTime += deltaTime;
            if (pendingTime < HoldSeconds)
                return;

            Column = column;
            Row = row;
            pendingTime = 0f;
        }

        public void Reset()
        {
            Column = 0;
            Row = 0;
            pendingColumn = 0;
            pendingRow = 0;
            pendingTime = 0f;
        }

        private static int Cell(float value, int current)
        {
            if (value > CenterHalfSize + (current == 1 ? -Hysteresis : Hysteresis))
                return 1;

            return value < -CenterHalfSize - (current == -1 ? -Hysteresis : Hysteresis) ? -1 : 0;
        }
    }
}
