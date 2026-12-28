using System;

namespace GameHub.RhythmGame
{
    public sealed class SongPreview
    {
        private const float Volume = 0.6f;
        private const float FadeOutSeconds = 0.25f;
        private const float FadeInSeconds = 0.6f;
        private const float WindowSeconds = 20f;
        private const float EndMargin = 0.5f;

        private readonly IPreviewAudio audio;

        private SongInfo? requested;
        private SongInfo? suspended;
        private SongInfo? playing;
        private double windowEnd;
        private float volume;

        public SongPreview(IPreviewAudio audio)
        {
            this.audio = audio;
        }

        public void Play(SongInfo? song) => requested = song;

        public void Stop() => requested = null;

        public void Suspend()
        {
            suspended = requested;
            requested = null;
        }

        public void Resume()
        {
            requested = suspended;
            suspended = null;
        }

        public void Tick(float deltaTime)
        {
            if (playing != null && (playing != requested || !audio.IsPlaying || audio.Position >= windowEnd))
            {
                volume = MathF.Max(0f, volume - (deltaTime * Volume / FadeOutSeconds));
                audio.SetVolume(volume);
                if (volume > 0f)
                    return;

                audio.Silence();
                playing = null;
            }

            if (playing == null && requested is { HasAudio: true } song)
                TryStart(song);

            if (playing != null)
            {
                volume = MathF.Min(Volume, volume + (deltaTime * Volume / FadeInSeconds));
                audio.SetVolume(volume);
            }
        }

        private void TryStart(SongInfo song)
        {
            float length = (float)song.Length;
            float start = Math.Clamp(song.PreviewStart, 0f, MathF.Max(0f, length - WindowSeconds));
            volume = 0f;
            audio.SetVolume(0f);
            if (!audio.TryPlay(song, start))
                return;

            windowEnd = MathF.Min(start + WindowSeconds, length - EndMargin);
            playing = song;
        }
    }
}
