using System;

namespace GameHub.Survivor
{
    public sealed class SurvivorGazeGrid
    {
        public const float CenterHalfSize = 0.06f;
        public const float SectorAngle = MathF.PI / 4f;

        private const float CenterHysteresis = 0.02f;
        private const float SectorHysteresis = 8f * MathF.PI / 180f;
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
            (int column, int row) = Cell(x, y);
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

        private static float Difference(float first, float second)
        {
            float difference = first - second;
            while (difference > MathF.PI)
                difference -= 2f * MathF.PI;

            while (difference < -MathF.PI)
                difference += 2f * MathF.PI;

            return difference;
        }

        private (int Column, int Row) Cell(float x, float y)
        {
            bool stopped = Column == 0 && Row == 0;
            float center = CenterHalfSize + (stopped ? CenterHysteresis : -CenterHysteresis);
            if (MathF.Abs(x) < center && MathF.Abs(y) < center)
                return (0, 0);

            float angle = MathF.Atan2(y, x);
            if (!stopped && MathF.Abs(Difference(angle, MathF.Atan2(Row, Column))) <= (SectorAngle / 2f) + SectorHysteresis)
                return (Column, Row);

            float snapped = MathF.Round(angle / SectorAngle) * SectorAngle;
            return ((int)MathF.Round(MathF.Cos(snapped)), (int)MathF.Round(MathF.Sin(snapped)));
        }
    }
}
