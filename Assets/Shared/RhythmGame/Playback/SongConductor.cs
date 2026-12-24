using System;

namespace GameHub.RhythmGame
{
    public sealed class SongConductor
    {
        private const double ResyncThreshold = 0.1;

        private readonly ISongAudio audio;

        private double anchorTime;
        private double anchorSong;
        private double smoothed;
        private double? lastHeard;

        public SongConductor(ISongAudio audio)
        {
            this.audio = audio;
        }

        public double OffsetSeconds { get; set; }

        public double SongTime => smoothed - (OffsetSeconds * Rate);

        public bool IsPaused { get; private set; }

        public float Rate { get; private set; } = 1f;

        public float Volume { get; private set; }

        public void Begin(SongInfo song, double leadIn, float rate, float volume)
        {
            audio.Silence();
            audio.Load(song);
            Volume = volume;
            audio.SetVolume(volume);
            IsPaused = false;
            Rate = rate;
            audio.SetPitch(rate);
            smoothed = -leadIn * rate;
            Schedule(0d);
        }

        public void Tick()
        {
            if (IsPaused)
                return;

            audio.Tick();
            smoothed = Math.Max(smoothed, Position());
            Resync();
        }

        public void SetRate(float rate)
        {
            if (IsPaused || smoothed < 0d || rate == Rate)
                return;

            anchorSong = Position();
            anchorTime = audio.Now;
            Rate = rate;
            audio.SetPitch(rate);
        }

        public void Pause()
        {
            IsPaused = true;
            audio.Silence();
        }

        public void Resume(double delay)
        {
            if (!IsPaused)
                return;

            IsPaused = false;
            Schedule(delay);
        }

        public void Stop()
        {
            audio.Silence();
            IsPaused = false;
            Rate = 1f;
            audio.SetPitch(1f);
        }

        private double Position() => anchorSong + ((audio.Now - anchorTime) * Rate);

        private void Resync()
        {
            double? heard = audio.Position;
            if (heard is not double position || smoothed <= 0d || heard == lastHeard)
                return;

            lastHeard = heard;
            if (Math.Abs(position - Position()) <= ResyncThreshold)
                return;

            anchorSong = position;
            anchorTime = audio.Now;
        }

        private void Schedule(double delay)
        {
            lastHeard = null;
            anchorSong = Math.Max(0d, smoothed);
            anchorTime = audio.Now + delay - (Math.Min(0d, smoothed) / Rate);
            audio.PlayAt(anchorTime, anchorSong);
        }
    }
}
