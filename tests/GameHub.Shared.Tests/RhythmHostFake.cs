using GameHub.Common;

namespace GameHub.Shared.Tests;

public sealed class FakeRhythmHost : IRhythmHost
{
    public FakeUiLayers Ui { get; } = new();

    public FakeKeyBar Bar { get; } = new();

    public FakeSongAudio Audio { get; } = new();

    public FakePreviewAudio PreviewAudio { get; } = new();

    public FakeMetronome Clicks { get; } = new();

    public FakeLaneKeys Lanes { get; } = new();

    public Dictionary<string, FakeSongSamples> Songs { get; } = new();

    public List<string> Sounds { get; } = new();

    public bool CursorShown { get; private set; }

    public (Rgba Shade, Rgba Vignette, Rgba Flash) Backdrop { get; private set; }

    public IUiLayers Layers => Ui;

    public IKeyBar KeyBar => Bar;

    public IPointer Mouse => Ui.Pointer;

    public ISongAudio Music => Audio;

    public IPreviewAudio Preview => PreviewAudio;

    public IMetronome Metronome => Clicks;

    public ILaneKeys LaneKeys => Lanes;

    public ISongSamples Samples(SongInfo song) => Songs[song.Id];

    public void Beep(float pitch, float volume) => Sounds.Add(pitch switch { > 1.5f => "move", > 1f => "confirm", _ => "back" });

    public void Flatline(float volume) => Sounds.Add("flatline");

    public void ShowCursor(bool visible) => CursorShown = visible;

    public void PaintBackdrop(Rgba shade, Rgba vignette, Rgba flash) => Backdrop = (shade, vignette, flash);
}

public sealed class FakeSongAudio : ISongAudio
{
    private double startTime;
    private double startPosition;
    private bool isPlaying;

    public double Now { get; set; } = 100d;

    public double Drift { get; set; }

    public double? Position => isPlaying && Now >= startTime ? startPosition + ((Now - startTime) * Pitch) + Drift : null;

    public SongInfo? Loaded { get; private set; }

    public (double Time, double Position) Start => (startTime, startPosition);

    public float Pitch { get; private set; }

    public float Volume { get; private set; }

    public bool IsSilent => !isPlaying;

    public void Load(SongInfo song) => Loaded = song;

    public void PlayAt(double time, double position)
    {
        (startTime, startPosition) = (time, position);
        isPlaying = true;
    }

    public void SetPitch(float pitch)
    {
        if (Position is double position)
            (startTime, startPosition) = (Now, position);
        Pitch = pitch;
    }

    public void SetVolume(float volume) => Volume = volume;

    public void Silence() => isPlaying = false;

    public void Tick()
    {
    }
}

public sealed class FakePreviewAudio : IPreviewAudio
{
    public SongInfo? Song { get; private set; }

    public bool IsLoading { get; set; }

    public bool IsPlaying => Song != null;

    public double Position { get; set; }

    public float Volume { get; private set; }

    public bool TryPlay(SongInfo song, float position)
    {
        if (IsLoading)
            return false;

        Song = song;
        Position = position;
        return true;
    }

    public void SetVolume(float volume) => Volume = volume;

    public void Silence() => Song = null;
}

public sealed class FakeMetronome : IMetronome
{
    public double Now { get; set; } = 50d;

    public double FirstClick { get; private set; }

    public double Interval { get; private set; }

    public bool IsPlaying { get; private set; }

    public void Play(double firstClick, double interval) => (FirstClick, Interval, IsPlaying) = (firstClick, interval, true);

    public void Silence() => IsPlaying = false;

    public void Tick()
    {
    }
}

public sealed class FakeLaneKeys : ILaneKeys
{
    public HashSet<int> Pressed { get; } = new();

    public HashSet<int> Kept { get; } = new();

    public HashSet<PadButton> Buttons { get; } = new();

    public int PressedKey { get; set; }

    public int DefaultKey(int lane, int slot) => 10 + (slot * LaneMask.LaneCount) + lane;

    public string Label(int key) => $"K{key}";

    public bool Down(int key) => Pressed.Contains(key);

    public bool Held(int key) => Pressed.Contains(key) || Kept.Contains(key);

    public bool Down(PadButton button) => Buttons.Contains(button);

    public bool Held(PadButton button) => Buttons.Contains(button);
}

public sealed class FakeSongSamples : ISongSamples
{
    private readonly float[] samples;

    public FakeSongSamples(double length)
    {
        samples = RhythmSongs.Clicks(120, length, SampleRate, _ => 1f);
    }

    public int SampleRate => 44100;

    public int Channels => 1;

    public int Frames => samples.Length;

    public bool IsLoaded { get; set; } = true;

    public string? Problem { get; set; }

    public string? ReadProblem { get; set; }

    public void Read(float[] buffer, int firstFrame, int frames)
    {
        Problem = ReadProblem;
        Array.Copy(samples, firstFrame, buffer, 0, frames);
    }
}
