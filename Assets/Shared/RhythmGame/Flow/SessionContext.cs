using GameHub.Common;

namespace GameHub.RhythmGame
{
    public sealed class SessionContext
    {
        private readonly BackdropShade shade = new();

        public SessionContext(IRhythmHost host)
        {
            Host = host;
            Stage = new RhythmStage(host.Layers);
            SongSelect = new RhythmSongSelect(host.Layers);
            Conductor = new SongConductor(host.Music);
            Sounds = new RhythmSounds(host);
            Bindings = new LaneBindings(host.LaneKeys);
            ApplySettings();
        }

        public IRhythmHost Host { get; }

        public RhythmStage Stage { get; }

        public RhythmSongSelect SongSelect { get; }

        public IKeyBar KeyBar => Host.KeyBar;

        public SongConductor Conductor { get; }

        public HeartRateMonitor Monitor { get; } = new();

        public RhythmSounds Sounds { get; }

        public LaneBindings Bindings { get; }

        public RestingRate Resting { get; } = new();

        public int ClickedHint() => Host.KeyBar.Clicked(Host.Mouse);

        public void ApplySettings()
        {
            Stage.ApplySettings();
            shade.Skin = Stage.Skin;
            SongSelect.Skin = Stage.Skin;
        }

        public void ShowGameplay(bool visible)
        {
            Stage.ShowGameplay(visible);
            shade.IsPlaying = visible;
        }

        public void Tick(float deltaTime, Rgba tint, float flash)
        {
            shade.Tick(deltaTime, tint, Monitor.Pulse, flash);
            Host.PaintBackdrop(shade.Dim, shade.Vignette, shade.Flash);
            Stage.Tick(deltaTime);
        }
    }
}
