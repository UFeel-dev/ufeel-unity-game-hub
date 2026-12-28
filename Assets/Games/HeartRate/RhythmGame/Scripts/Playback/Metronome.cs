using UnityEngine;

namespace GameHub.RhythmGame
{
    public sealed class Metronome : IMetronome
    {
        private const double ScheduleAhead = 0.3;

        private readonly AudioSource[] sources;
        private readonly DspClock clock = new();
        private bool isPlaying;
        private double nextClick;
        private double interval;
        private int nextSource;

        public Metronome(AudioClip click, params AudioSource[] sources)
        {
            this.sources = sources;
            foreach (AudioSource source in sources)
                source.clip = click;
        }

        public double Now => clock.Now;

        public double FirstClick { get; private set; }

        public void Play(double firstClick, double interval)
        {
            this.interval = interval;
            FirstClick = firstClick;
            nextClick = firstClick;
            isPlaying = true;
        }

        public void Silence()
        {
            isPlaying = false;
            foreach (AudioSource source in sources)
                source.Stop();
        }

        public void Tick()
        {
            while (isPlaying && nextClick < AudioSettings.dspTime + ScheduleAhead)
            {
                sources[nextSource].PlayScheduled(nextClick);
                nextSource = (nextSource + 1) % sources.Length;
                nextClick += interval;
            }
        }
    }
}
