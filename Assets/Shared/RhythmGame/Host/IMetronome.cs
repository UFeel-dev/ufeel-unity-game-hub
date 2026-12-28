namespace GameHub.RhythmGame
{
    public interface IMetronome
    {
        double Now { get; }

        double FirstClick { get; }

        void Play(double firstClick, double interval);

        void Silence();

        void Tick();
    }
}
