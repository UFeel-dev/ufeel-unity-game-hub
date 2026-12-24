using System;
using System.Collections.Generic;
using System.Globalization;
using GameHub.Common;

namespace GameHub.RhythmGame
{
    public sealed class RhythmFlow
    {
        private const float ResumeCountdown = 1.5f;

        private readonly SessionContext context;
        private readonly SongPreview preview;
        private readonly SongSelectFlow songSelect;
        private readonly OptionsFlow options;
        private readonly KeyBindingFlow keys;
        private readonly OffsetCalibrationFlow offsetCalibration;
        private readonly RhythmHudLayoutEditor hudLayout;
        private readonly FlatlineSequence flatline;
        private RhythmPause? pause;
        private RhythmResults? results;
        private GameSession? session;
        private float countdown;
        private int shownCountdown;
        private float flash;
        private bool focusLost;

        public RhythmFlow(IRhythmHost host, IReadOnlyList<SongInfo> songs)
        {
            context = new SessionContext(host);
            preview = new SongPreview(host.Preview);
            songSelect = new SongSelectFlow(songs, context, preview);
            options = new OptionsFlow(context);
            keys = new KeyBindingFlow(context);
            offsetCalibration = new OffsetCalibrationFlow(context);
            hudLayout = new RhythmHudLayoutEditor(context.Stage, context.Monitor);
            flatline = new FlatlineSequence(context);
            EnterSongSelect();
        }

        public RhythmState State { get; private set; }

        private bool IsRunning => State is RhythmState.Playing or RhythmState.Resuming;

        private bool ShowsLevel => State is RhythmState.Playing or RhythmState.Paused or RhythmState.Resuming or RhythmState.Flatline;

        public void LoseFocus()
        {
            if (IsRunning)
                Pause();
        }

        public void Tick(float deltaTime)
        {
            context.Monitor.Tick(deltaTime);
            preview.Tick(deltaTime);
            context.Tick(deltaTime, Tint(), ShowsLevel || State == RhythmState.HudLayout ? flash : 0f);

            if (!UiFocus.IsFree)
            {
                focusLost = true;
                LoseFocus();
                return;
            }

            if (focusLost)
            {
                focusLost = false;
                context.Host.ShowCursor(!IsRunning);
            }

            switch (State)
            {
                case RhythmState.SongSelect:
                    Route(songSelect.Tick(deltaTime));
                    break;
                case RhythmState.Options:
                    Route(options.Tick(deltaTime));
                    break;
                case RhythmState.Keys:
                    Route(keys.Tick(deltaTime));
                    break;
                case RhythmState.OffsetCalibration:
                    Route(offsetCalibration.Tick());
                    break;
                case RhythmState.HudLayout:
                    if (hudLayout.Tick(deltaTime))
                        Route(Navigation.Back);
                    break;
                default:
                    UpdateRun(deltaTime);
                    break;
            }
        }

        private Rgba Tint()
        {
            if (State == RhythmState.HudLayout)
                return RhythmColors.Level(RhythmHudLayoutEditor.DemoLevel);
            return session != null && ShowsLevel ? RhythmColors.Level(session.Level) : UiPalette.Accent;
        }

        private void Route(Navigation navigation)
        {
            switch (navigation)
            {
                case Navigation.Play when songSelect is { ChosenSong: { } song, ChosenSet: { } set }:
                    songSelect.Leave();
                    StartSession(song, set, songSelect.ChosenSettings);
                    break;
                case Navigation.Options:
                    LeaveCurrent();
                    options.Enter();
                    State = RhythmState.Options;
                    break;
                case Navigation.Keys:
                    LeaveCurrent();
                    keys.Enter();
                    State = RhythmState.Keys;
                    break;
                case Navigation.OffsetCalibration:
                    LeaveCurrent();
                    preview.Suspend();
                    offsetCalibration.Enter();
                    State = RhythmState.OffsetCalibration;
                    break;
                case Navigation.HudLayout:
                    LeaveCurrent();
                    flash = RhythmSettings.FlashPercent / 100f;
                    context.KeyBar.SetVisible(false);
                    hudLayout.Enter(context.Bindings.ActiveLabels());
                    State = RhythmState.HudLayout;
                    break;
                case Navigation.Back:
                    GoBack();
                    break;
            }
        }

        private void GoBack()
        {
            LeaveCurrent();
            if (State == RhythmState.OffsetCalibration)
                preview.Resume();

            if (State == RhythmState.Options)
            {
                EnterSongSelect();
                return;
            }

            options.Enter();
            State = RhythmState.Options;
        }

        private void LeaveCurrent()
        {
            switch (State)
            {
                case RhythmState.SongSelect:
                    songSelect.Leave();
                    break;
                case RhythmState.Options:
                    options.Leave();
                    break;
                case RhythmState.Keys:
                    keys.Leave();
                    break;
                case RhythmState.OffsetCalibration:
                    offsetCalibration.Leave();
                    break;
                case RhythmState.HudLayout:
                    hudLayout.Leave();
                    break;
            }
        }

        private void CloseRunScreens()
        {
            pause?.Close();
            pause = null;
            results?.Close();
            results = null;
            flatline.Close();
        }

        private void EnterSongSelect()
        {
            session?.End();
            session = null;
            CloseRunScreens();
            context.SongSelect.SetVisible(false);
            context.ApplySettings();
            context.Stage.Overlay.SetHeadline(string.Empty, Rgba.Transparent);
            context.ShowGameplay(false);
            songSelect.Enter();
            State = RhythmState.SongSelect;
        }

        private void StartSession(SongInfo song, ChartSet set, RunSettings settings)
        {
            session?.End();
            preview.Stop();
            CloseRunScreens();
            context.SongSelect.SetVisible(false);
            context.Stage.Overlay.SetHeadline(string.Empty, Rgba.Transparent);
            context.KeyBar.SetVisible(false);
            flash = RhythmSettings.FlashPercent / 100f;
            session = new GameSession(song, set, settings, context);
            session.Begin();
            State = RhythmState.Playing;
        }

        private void UpdateRun(float deltaTime)
        {
            switch (State)
            {
                case RhythmState.Playing:
                    UpdatePlaying(deltaTime);
                    break;
                case RhythmState.Paused:
                    UpdatePaused(deltaTime);
                    break;
                case RhythmState.Resuming:
                    UpdateResuming(deltaTime);
                    break;
                case RhythmState.Flatline:
                    if (flatline.Tick(deltaTime))
                        Finish(true);
                    break;
                case RhythmState.Results:
                    UpdateResults();
                    break;
            }
        }

        private void UpdatePlaying(float deltaTime)
        {
            if (session == null)
                return;
            if (MenuKeys.Pause())
            {
                Pause();
                return;
            }

            switch (session.Tick(deltaTime))
            {
                case SessionStatus.Failed:
                    flatline.Begin(session.Level);
                    State = RhythmState.Flatline;
                    break;
                case SessionStatus.Completed:
                    Finish(false);
                    break;
            }
        }

        private void Pause()
        {
            if (session == null)
                return;

            session.Pause();
            context.Stage.Overlay.SetHeadline(string.Empty, Rgba.Transparent);
            pause?.Close();
            pause = new RhythmPause(context.Stage.Layers);
            context.Host.ShowCursor(true);
            context.Sounds.Back();
            State = RhythmState.Paused;
        }

        private void UpdatePaused(float deltaTime)
        {
            if (pause == null)
                return;

            switch (pause.Tick(deltaTime))
            {
                case MenuAction.Back:
                    BeginResume();
                    break;
                case MenuAction.Confirmed when pause.Selected == RhythmPause.RetryRow:
                    Retry();
                    break;
                case MenuAction.Confirmed when pause.Selected == RhythmPause.SongListRow:
                    context.Sounds.Back();
                    EnterSongSelect();
                    break;
                case MenuAction.Confirmed:
                    BeginResume();
                    break;
            }
        }

        private void BeginResume()
        {
            context.Sounds.Confirm();
            pause?.Close();
            pause = null;
            context.Host.ShowCursor(false);
            countdown = ResumeCountdown;
            shownCountdown = -1;
            State = RhythmState.Resuming;
        }

        private void UpdateResuming(float deltaTime)
        {
            if (MenuKeys.Pause())
            {
                Pause();
                return;
            }

            countdown -= deltaTime;
            int remaining = (int)MathF.Ceiling(countdown);
            if (remaining != shownCountdown)
            {
                shownCountdown = remaining;
                context.Stage.Overlay.SetHeadline(remaining > 0 ? remaining.ToString(CultureInfo.InvariantCulture) : string.Empty, UiPalette.Text);
            }

            if (countdown > 0f || session == null)
                return;

            session.Resume();
            State = RhythmState.Playing;
        }

        private void Finish(bool failed)
        {
            if (session == null)
                return;

            RunResult result = session.BuildResult(failed);
            session.End();
            bool isNewBest = SongRecords.TrySaveBest(result);
            if (failed && flatline.Screen != null)
                flatline.Screen.ShowSummary(result);
            else
                results = new RhythmResults(context.Stage.Layers, result, isNewBest, context.Stage.Skin);

            context.Host.ShowCursor(true);
            State = RhythmState.Results;
        }

        private void UpdateResults()
        {
            switch (results?.Tick() ?? flatline.Screen?.Choice() ?? RhythmChoice.Continue)
            {
                case RhythmChoice.Retry:
                    Retry();
                    break;
                case RhythmChoice.Continue:
                    context.Sounds.Confirm();
                    EnterSongSelect();
                    break;
                case RhythmChoice.SongList:
                    context.Sounds.Back();
                    EnterSongSelect();
                    break;
            }
        }

        private void Retry()
        {
            if (session == null)
                return;

            context.Sounds.Confirm();
            StartSession(session.Song, session.Set, session.Settings);
        }
    }
}
