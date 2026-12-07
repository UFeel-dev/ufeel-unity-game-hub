namespace GameHub.Common
{
    public readonly struct TableEvent
    {
        public TableEvent(TableAction action, int row, int column = -1, int button = -1, bool fromPointer = false)
        {
            Action = action;
            Row = row;
            Column = column;
            Button = button;
            FromPointer = fromPointer;
        }

        public TableAction Action { get; }

        public int Row { get; }

        public int Column { get; }

        public int Button { get; }

        public bool FromPointer { get; }
    }
}
