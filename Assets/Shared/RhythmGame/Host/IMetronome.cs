namespace GameHub.RhythmGame
{
    public interface IMetronome
    {
        double Now { get; }

        /// <summary>Gets when the first click is heard, which can be later than asked.</summary>
        double FirstClick { get; }

        void Play(double firstClick, double interval);

        void Silence();

        void Tick();
    }
}
