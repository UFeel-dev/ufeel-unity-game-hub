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

        /// <summary>Gets the action that had the key, now bound to the key the action had.</summary>
        public KeyAction? Swapped { get; }
    }
}
