namespace GameHub.Common
{
    public readonly struct KeyBindResult
    {
        public KeyBindResult(string keyLabel, bool isReserved, KeyAction? swapped)
        {
            KeyLabel = keyLabel;
            IsReserved = isReserved;
            Swapped = swapped;
        }

        public string KeyLabel { get; }

        public bool IsReserved { get; }

        public KeyAction? Swapped { get; }
    }
}
