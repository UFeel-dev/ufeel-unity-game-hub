namespace GameHub.Semaphore
{
    public enum ShipState
    {
        Sailing,
        Docking,
        Sinking,
    }

    public sealed class Ship
    {
        public Ship(string word, float patience)
        {
            Word = word;
            Patience = patience;
            TimeLeft = patience;
        }

        public string Word { get; }

        public float Patience { get; }

        public int Sent { get; set; }

        public float TimeLeft { get; set; }

        public ShipState State { get; set; }

        public float StateAge { get; set; }

        public float Approach => 1f - (TimeLeft / Patience);

        public bool IsSignalled => Sent == Word.Length;
    }
}
