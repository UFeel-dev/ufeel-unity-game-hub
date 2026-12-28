using GameHub.Common;

namespace GameHub.RhythmGame
{
    public interface IRhythmHost
    {
        IUiLayers Layers { get; }

        IKeyBar KeyBar { get; }

        IPointer Mouse { get; }

        ISongAudio Music { get; }

        IPreviewAudio Preview { get; }

        IMetronome Metronome { get; }

        ILaneKeys LaneKeys { get; }

        ISongSamples Samples(SongInfo song);

        void Beep(float pitch, float volume);

        void Flatline(float volume);

        void ShowCursor(bool visible);

        void PaintBackdrop(Rgba shade, Rgba vignette, Rgba flash);
    }
}
