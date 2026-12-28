using System;
using System.Collections.Generic;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.RhythmGame
{
    public sealed class GameSession
    {
        private const double LeadIn = 2.0;
        private const double GenerationMargin = 1.5;
        private const double EndPadding = 1.0;
        private const double ResumeDelay = 0.05;
        private const float MusicVolume = 0.85f;

        private readonly SessionContext context;
        private readonly LiveChart live;
        private readonly NoteJudge judge = new();
        private readonly ScoreKeeper score = new();
        private readonly LaneInput input;
        private readonly HeartRateStats stats = new();
        private readonly List<NoteData> generated = new(32);

        private (bool Gamepad, PadStyle Style) labelledFor;
        private double scrollTime;
        private bool showSpeed;

        public GameSession(SongInfo song, ChartSet set, RunSettings settings, SessionContext context)
        {
            Song = song;
            Settings = settings;
            Set = set;
            this.context = context;
            live = new LiveChart(set);
            input = new LaneInput(context.Host.LaneKeys, context.Bindings);
        }

        public SongInfo Song { get; }

        public ChartSet Set { get; }

        public RunSettings Settings { get; }

        public float Level { get; private set; }

        public void Begin()
        {
            ApplySettings();
            float exertion = context.Monitor.Exertion(Settings.RestingBpm);
            context.Conductor.Begin(Song, LeadIn, TempoSettings.Rate(exertion), MusicVolume);
            Level = Settings.Level(exertion);
            context.ApplySettings();
            context.ShowGameplay(true);
            context.Stage.Hud.ResetRun();
            context.Stage.Hud.ApplyLayout();
            ShowLaneLabels();
            context.Host.ShowCursor(false);
        }

        public SessionStatus Tick(float deltaTime)
        {
            SongConductor conductor = context.Conductor;
            conductor.Tick();
            double songTime = conductor.SongTime;
            if (SettingsHotkeys.Handle(context.Stage.Overlay))
                ApplySettings();
            if (labelledFor != Device())
                ShowLaneLabels();

            HeartRateMonitor monitor = context.Monitor;
            float exertion = monitor.Exertion(Settings.RestingBpm);
            Level = Settings.Level(exertion);
            if (songTime >= 0d)
                stats.Record(deltaTime, monitor.SmoothedBpm, monitor.HasReading, Level);

            float targetRate = TempoSettings.Rate(exertion);
            if (songTime >= 0d)
                conductor.SetRate(Approach(conductor.Rate, targetRate, deltaTime));
            float playRate = conductor.Rate;
            double lookAhead = scrollTime + GenerationMargin;
            float plannedRate = MathF.Max(playRate, Approach(playRate, targetRate, (float)lookAhead));

            generated.Clear();
            live.ScheduleUntil(songTime + (lookAhead * playRate), Level, plannedRate, generated);
            foreach (NoteData note in generated)
                judge.Add(note);

            input.Tick();
            judge.Tick(songTime, input, playRate);
            foreach (JudgementEvent judgementEvent in judge.FrameEvents)
                Apply(judgementEvent);

            Present(deltaTime, songTime, playRate);
            if (score.IsDead)
                return SessionStatus.Failed;

            bool chartDone = live.IsComplete && judge.Notes.Count == 0 && songTime > live.LastNoteEnd + EndPadding;
            return chartDone || songTime > Set.Analysis.Length + EndPadding ? SessionStatus.Completed : SessionStatus.Running;
        }

        public void Pause()
        {
            context.Conductor.Pause();
            context.Stage.Playfield.ShowKeyLabels(true);
        }

        public void Resume()
        {
            context.Conductor.Resume(ResumeDelay);
            context.Stage.Playfield.ShowKeyLabels(RhythmSettings.ShowKeys);
            context.Host.ShowCursor(false);
        }

        public void End()
        {
            context.Conductor.Stop();
            context.ShowGameplay(false);
            judge.Clear();
        }

        public RunResult BuildResult(bool failed)
        {
            float progress = (float)(context.Conductor.SongTime / Set.Analysis.Length);
            return new RunResult(Song.Id, Song.Title, score, stats, Settings, failed, progress);
        }

        private static (bool Gamepad, PadStyle Style) Device() => (HubServices.Keys.UsesGamepad, HubServices.Keys.PadStyle);

        private static float Approach(float rate, float target, float seconds)
        {
            float change = TempoSettings.ChangePerSecond * seconds;
            return rate + Math.Clamp(target - rate, -change, change);
        }

        private void ApplySettings()
        {
            scrollTime = RhythmSettings.ScrollTimeMs / 1000d;
            context.Conductor.OffsetSeconds = RhythmSettings.AudioOffsetMs / 1000d;
            showSpeed = TempoSettings.IsActive;
        }

        private void Apply(in JudgementEvent judgementEvent)
        {
            score.Apply(judgementEvent);
            context.Stage.Hud.ShowJudgement(judgementEvent);
            if (judgementEvent.Judgement == Judgement.Miss)
                stats.MarkMiss();
            else
                context.Stage.Playfield.Burst(judgementEvent.Lane, RhythmColors.Judgement(judgementEvent.Judgement));
        }

        private void Present(float deltaTime, double songTime, float playRate)
        {
            RhythmStage stage = context.Stage;
            HeartRateMonitor monitor = context.Monitor;
            stage.Playfield.Render(songTime, judge.Notes, scrollTime * playRate, Set.Analysis);
            stage.Playfield.SetHealth(score.Health);
            stage.Playfield.SetProgress((float)(songTime / Set.Analysis.Length));
            stage.Playfield.Tick(deltaTime, input, monitor.Pulse, RhythmColors.Level(Level));
            stage.Hud.Tick(deltaTime, score);
            stage.Hud.TickHeart(deltaTime, monitor.SmoothedBpm, monitor.HasReading, monitor.Pulse, Level, showSpeed ? playRate : 0f, false);
        }

        private void ShowLaneLabels()
        {
            labelledFor = Device();
            context.Stage.Playfield.SetKeyLabels(context.Bindings.ActiveLabels(), RhythmSettings.ShowKeys);
        }
    }
}
