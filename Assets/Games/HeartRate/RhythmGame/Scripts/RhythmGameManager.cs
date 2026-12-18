using System;
using System.Collections.Generic;
using System.Globalization;
using GameHub.Common;
using UnityEngine;

namespace GameHub.RhythmGame
{
    public sealed class RhythmGameManager : MonoBehaviour
    {
        private const float ResumeCountdown = 1.5f;

        [Header("Songs")]
        [SerializeField] private RhythmSongLibrary library;

        [Header("Audio")]
        [SerializeField] private AudioClip ecgBeepClip;

        private readonly Dictionary<RhythmSong, ChartSet> sets = new();

        private AudioClip flatlineClip;
        private AudioClip clickClip;
        private PreviewPlayer preview;
        private SessionContext context;
        private SongSelectController songSelect;
        private OptionsController options;
        private KeyBindingController keys;
        private OffsetCalibrationController offsetCalibration;
        private RhythmHudLayoutEditor hudLayout;
        private RhythmPause? pause;
        private RhythmResults? results;
        private FlatlineSequence flatline;
        private GameSession? session;
        private RhythmState state;
        private float countdown;
        private int shownCountdown;
        private float flash;
        private bool focusLost;

        private StageView Stage => context.Stage;

        private void Awake()
        {
            flatlineClip = ToneFactory.CreateFlatline();
            clickClip = ToneFactory.CreateClick();
            StageView stage = new(transform, UiKit.Shared);
            AudioSource music = CreateSource("Music", AudioChannel.Music);
            preview = new PreviewPlayer(CreateSource("Preview", AudioChannel.Music));
            UiSounds sounds = new(CreateSource("Effects", AudioChannel.Effects), ecgBeepClip, flatlineClip);
            context = new SessionContext(stage, music, new HeartRateMonitor(), sounds);
            songSelect = new SongSelectController(library != null ? library.Songs : Array.Empty<RhythmSong>(), context, preview, sets);
            options = new OptionsController(context);
            keys = new KeyBindingController(context);
            offsetCalibration = new OffsetCalibrationController(context, new[] { CreateSource("Click A", AudioChannel.Effects), CreateSource("Click B", AudioChannel.Effects) }, clickClip);
            hudLayout = new RhythmHudLayoutEditor(stage.Shared, context.Monitor);
            flatline = new FlatlineSequence(context);
            GamePause.UseCustomPause(OnFocusLost);
        }

        private void Start()
        {
            EnterSongSelect();
        }

        private void Update()
        {
            float deltaTime = Time.unscaledDeltaTime;
            context.Monitor.Tick(deltaTime);
            context.Mouse.Tick();
            preview.Tick(deltaTime);
            Stage.Tick(deltaTime, Tint(), context.Monitor.Pulse, FlashIntensity());

            if (!UiFocus.IsFree)
            {
                LoseFocus();
                return;
            }

            if (focusLost)
            {
                focusLost = false;
                PointerInput.ShowCursor(state is not (RhythmState.Playing or RhythmState.Resuming));
            }

            switch (state)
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

        private void OnDestroy()
        {
            GamePause.ReleaseCustomPause(OnFocusLost);
            Destroy(flatlineClip);
            Destroy(clickClip);
        }

        private void OnFocusLost()
        {
            if (state is RhythmState.Playing or RhythmState.Resuming)
                Pause();
        }

        private void LoseFocus()
        {
            focusLost = true;
            if (state is RhythmState.Playing or RhythmState.Resuming)
                Pause();
        }

        private Color Tint()
        {
            if (state == RhythmState.HudLayout)
                return RhythmColors.Level(RhythmHudLayoutEditor.DemoLevel).ToColor();
            if (session != null && state is RhythmState.Playing or RhythmState.Paused or RhythmState.Resuming or RhythmState.Flatline)
                return RhythmColors.Level(session.Level).ToColor();
            return Theme.Accent;
        }

        private float FlashIntensity()
        {
            bool flashing = state is RhythmState.Playing or RhythmState.Paused or RhythmState.Resuming or RhythmState.Flatline or RhythmState.HudLayout;
            return flashing ? flash : 0f;
        }

        private AudioSource CreateSource(string sourceName, AudioChannel channel)
        {
            GameObject holder = new(sourceName);
            holder.transform.SetParent(transform, false);
            AudioSource source = holder.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0f;
            GameAudio.Route(source, channel);
            return source;
        }

        private void Route(Navigation navigation)
        {
            switch (navigation)
            {
                case Navigation.Play when songSelect.ChosenSong != null:
                    songSelect.Leave();
                    StartSession(songSelect.ChosenSong, sets[songSelect.ChosenSong], songSelect.ChosenSettings);
                    break;
                case Navigation.Options:
                    LeaveCurrent();
                    options.Enter();
                    state = RhythmState.Options;
                    break;
                case Navigation.Keys:
                    LeaveCurrent();
                    keys.Enter();
                    state = RhythmState.Keys;
                    break;
                case Navigation.OffsetCalibration:
                    LeaveCurrent();
                    preview.Suspend();
                    offsetCalibration.Enter();
                    state = RhythmState.OffsetCalibration;
                    break;
                case Navigation.HudLayout:
                    LeaveCurrent();
                    flash = RhythmSettings.FlashPercent / 100f;
                    Stage.KeyBar.SetVisible(false);
                    hudLayout.Enter(KeyBindings.LaneLabels());
                    state = RhythmState.HudLayout;
                    break;
                case Navigation.Back:
                    GoBack();
                    break;
            }
        }

        private void GoBack()
        {
            LeaveCurrent();
            if (state == RhythmState.OffsetCalibration)
                preview.Resume();

            if (state == RhythmState.Options)
            {
                EnterSongSelect();
                return;
            }

            options.Enter();
            state = RhythmState.Options;
        }

        private void LeaveCurrent()
        {
            switch (state)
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
            Stage.HideScreens();
            Stage.ApplySettings();
            Stage.Overlay.SetHeadline(string.Empty, Rgba.Transparent);
            Stage.ShowGameplay(false);
            songSelect.Enter();
            state = RhythmState.SongSelect;
        }

        private void StartSession(RhythmSong song, ChartSet set, RunSettings settings)
        {
            session?.End();
            preview.Stop();
            CloseRunScreens();
            Stage.HideScreens();
            Stage.Overlay.SetHeadline(string.Empty, Rgba.Transparent);
            Stage.KeyBar.SetVisible(false);
            flash = RhythmSettings.FlashPercent / 100f;
            session = new GameSession(song, set, settings, context);
            session.Begin();
            state = RhythmState.Playing;
        }

        private void UpdateRun(float deltaTime)
        {
            switch (state)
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
                    state = RhythmState.Flatline;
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
            Stage.Overlay.SetHeadline(string.Empty, Rgba.Transparent);
            pause?.Close();
            pause = new RhythmPause(Stage.Layers);
            PointerInput.ShowCursor(true);
            context.Sounds.Back();
            state = RhythmState.Paused;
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
            PointerInput.ShowCursor(false);
            countdown = ResumeCountdown;
            shownCountdown = -1;
            state = RhythmState.Resuming;
        }

        private void UpdateResuming(float deltaTime)
        {
            if (MenuKeys.Pause())
            {
                Pause();
                return;
            }

            countdown -= deltaTime;
            int remaining = Mathf.CeilToInt(countdown);
            if (remaining != shownCountdown)
            {
                shownCountdown = remaining;
                Stage.Overlay.SetHeadline(remaining > 0 ? remaining.ToString(CultureInfo.InvariantCulture) : string.Empty, UiPalette.Text);
            }

            if (countdown > 0f || session == null)
                return;

            session.Resume();
            state = RhythmState.Playing;
        }

        private void Finish(bool failed)
        {
            if (session == null)
                return;

            RunResult result = session.BuildResult(failed);
            session.End();
            if (failed)
                flatline.End();

            bool isNewBest = SongRecords.TrySaveBest(result);
            if (failed && flatline.Screen != null)
                flatline.Screen.ShowSummary(result);
            else
                results = new RhythmResults(Stage.Layers, result, isNewBest, Stage.Shared.Skin);

            PointerInput.ShowCursor(true);
            state = RhythmState.Results;
        }

        private void UpdateResults()
        {
            RhythmChoice choice = results?.Tick() ?? flatline.Screen?.Choice() ?? RhythmChoice.Continue;
            switch (choice)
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
