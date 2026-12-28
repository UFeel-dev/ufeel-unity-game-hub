using System;
using System.Collections.Generic;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.RhythmGame
{
    public sealed class SongSelectFlow
    {
        private const double IdleBudgetMs = 3.0;
        private const float AdjustRepeatDelay = 0.35f;
        private const float AdjustRepeatRate = 0.07f;
        private const double PreparingBudgetMs = 10.0;
        private const int PlayAction = 1;
        private const int OptionsAction = 2;
        private const int NextSongAction = 3;

        private static readonly KeyHint[] Hints =
        {
            new("Song", NextSongAction, HintKey.Tabs),
            new("Base / Scaling", 0, KeyHint.Up, KeyHint.Down),
            new("Adjust", 0, KeyHint.Left, KeyHint.Right),
            new("Play", PlayAction, HintKey.Confirm),
            new("Options", OptionsAction, HintKey.Of("O", PadBindings.Options)),
        };

        private readonly IReadOnlyList<SongInfo> songs;
        private readonly SessionContext context;
        private readonly SongPreview preview;
        private readonly Dictionary<SongInfo, ChartSet> sets = new();
        private readonly HashSet<SongInfo> failed = new();
        private readonly List<RhythmSongRow> items = new();

        private SongChartLoader? loader;
        private SongInfo? pending;
        private int selection;
        private bool scalingFocused;
        private float baseLevel = DifficultySettings.BaseDefault;
        private float scaling = DifficultySettings.ScalingDefault;
        private int difficultyKey = int.MinValue;
        private float adjustHold;
        private int densityKey = int.MinValue;

        public SongSelectFlow(IReadOnlyList<SongInfo> songs, SessionContext context, SongPreview preview)
        {
            this.songs = songs;
            this.context = context;
            this.preview = preview;
        }

        public SongInfo? ChosenSong { get; private set; }

        public ChartSet? ChosenSet => ChosenSong != null ? sets[ChosenSong] : null;

        public RunSettings ChosenSettings => new(baseLevel, scaling, context.Resting.Bpm);

        private RhythmSongSelect View => context.SongSelect;

        private SongInfo? Current => selection < songs.Count ? songs[selection] : null;

        private SongInfo? Target => pending ?? Current;

        public void Enter()
        {
            ChosenSong = null;
            pending = null;
            items.Clear();
            foreach (SongInfo song in songs)
                items.Add(EntryFor(song));

            View.SetSongs(items, selection);
            View.SetVisible(true);
            context.KeyBar.SetHints(Hints);
            context.Host.ShowCursor(true);
            difficultyKey = int.MinValue;
            densityKey = int.MinValue;
            OnSelectionChanged();
        }

        public void Leave()
        {
            SaveDifficulty();
            context.Resting.Save();
            View.SetVisible(false);
        }

        public Navigation Tick(float deltaTime)
        {
            context.Resting.Observe(deltaTime, context.Monitor);
            HeartRateMonitor monitor = context.Monitor;
            View.TickHeart(deltaTime, monitor.SmoothedBpm, monitor.HasReading, monitor.Pulse, context.Resting.Bpm);
            View.Tick();
            StepAnalysis();
            RefreshDifficulty();
            RefreshDensity();

            if (pending != null)
                return TickPending();

            Navigation clicked = HandleKeyBar();
            if (clicked != Navigation.None)
                return clicked;

            HandleSliderPointer();
            HandleFocusKeys();
            int songStep = MenuKeys.TabStep();
            if (songStep != 0 && View.Step(songStep))
                OnMoved();
            if (HubServices.Keys.Down(MenuKey.Options))
            {
                context.Sounds.Confirm();
                return Navigation.Options;
            }

            return HandleSongKeys(deltaTime);
        }

        private static RhythmSongRow EntryFor(SongInfo song)
        {
            return new RhythmSongRow(song.Title, song.Artist, (float)song.Length, SongRecords.Load(song.Id));
        }

        private static float SliderStep()
        {
            return MenuKeys.Fine() ? DifficultySettings.SliderFineStep : DifficultySettings.SliderStep;
        }

        private static float Snap(float value, float step)
        {
            return (float)Math.Round(value / step) * step;
        }

        private Navigation HandleSongKeys(float deltaTime)
        {
            if (View.PressedRow() is int row)
            {
                if (row == View.Selected)
                    return Confirm();

                if (View.Select(row))
                    OnMoved();
            }

            if (MenuKeys.Confirm())
                return Confirm();

            int direction = (MenuKeys.Right(true) ? 1 : 0) - (MenuKeys.Left(true) ? 1 : 0);
            if (direction == 0)
            {
                adjustHold = 0f;
                return Navigation.None;
            }

            bool first = MenuKeys.Left(false) || MenuKeys.Right(false);
            adjustHold += deltaTime;
            if (first || adjustHold >= AdjustRepeatDelay)
            {
                if (!first)
                    adjustHold -= AdjustRepeatRate;
                Adjust(direction);
            }

            return Navigation.None;
        }

        private Navigation HandleKeyBar()
        {
            switch (context.ClickedHint())
            {
                case PlayAction:
                    return Confirm();
                case OptionsAction:
                    context.Sounds.Confirm();
                    return Navigation.Options;
                case NextSongAction:
                    if (View.Step(1))
                        OnMoved();
                    return Navigation.None;
                default:
                    return Navigation.None;
            }
        }

        private void HandleSliderPointer()
        {
            float? baseDrag = View.Drag(false);
            if (baseDrag.HasValue)
            {
                scalingFocused = false;
                baseLevel = Snap(DifficultySettings.BaseMin + (baseDrag.Value * (DifficultySettings.BaseMax - DifficultySettings.BaseMin)), SliderStep());
            }

            float? scalingDrag = View.Drag(true);
            if (scalingDrag.HasValue)
            {
                scalingFocused = true;
                scaling = Snap(DifficultySettings.ScalingMin + (scalingDrag.Value * (DifficultySettings.ScalingMax - DifficultySettings.ScalingMin)), SliderStep());
            }
        }

        private void HandleFocusKeys()
        {
            bool up = MenuKeys.Up(false);
            bool down = MenuKeys.Down(false);
            if ((up && scalingFocused) || (down && !scalingFocused))
            {
                scalingFocused = down;
                context.Sounds.Move();
            }
        }

        private void OnMoved()
        {
            context.Sounds.Move();
            SaveDifficulty();
            selection = View.Selected;
            OnSelectionChanged();
        }

        private void Adjust(int direction)
        {
            float step = SliderStep() * direction;
            if (scalingFocused)
                scaling = Math.Clamp(Snap(scaling + step, DifficultySettings.SliderFineStep), DifficultySettings.ScalingMin, DifficultySettings.ScalingMax);
            else
                baseLevel = Math.Clamp(Snap(baseLevel + step, DifficultySettings.SliderFineStep), DifficultySettings.BaseMin, DifficultySettings.BaseMax);
            context.Sounds.Move();
        }

        private void RefreshDifficulty()
        {
            View.SetFocus(scalingFocused);
            HeartRateMonitor monitor = context.Monitor;
            float exertion = monitor.Exertion(context.Resting.Bpm);
            bool live = monitor.HasReading;
            int key = HashCode.Combine((int)MathF.Round(baseLevel * 10f), (int)MathF.Round(scaling * 10f), (int)MathF.Round(context.Resting.Bpm), (int)MathF.Round(exertion * 100f), live);
            if (key == difficultyKey)
                return;

            difficultyKey = key;
            View.SetDifficulty(baseLevel, scaling, context.Resting.Bpm, exertion, live);
        }

        private void RefreshDensity()
        {
            SongInfo? song = Current;
            ChartSet? set = song != null && sets.TryGetValue(song, out ChartSet? ready) ? ready : null;
            float progress = loader != null && loader.Song == song ? loader.Progress : 0f;
            int key = set != null ? HashCode.Combine(set, (int)MathF.Round(baseLevel * 10f), (int)MathF.Round(scaling * 10f)) : (int)MathF.Round(progress * 100f);
            if (key == densityKey)
                return;

            densityKey = key;
            View.SetDensity(set, baseLevel, scaling, progress);
        }

        private Navigation TickPending()
        {
            if (MenuKeys.Back())
            {
                context.Sounds.Back();
                pending = null;
                return Navigation.None;
            }

            if (pending != null && sets.ContainsKey(pending))
            {
                ChosenSong = pending;
                pending = null;
                return Navigation.Play;
            }

            if (pending != null && failed.Contains(pending))
                pending = null;
            return Navigation.None;
        }

        private Navigation Confirm()
        {
            SongInfo? song = Current;
            if (song is not { HasAudio: true } || failed.Contains(song))
            {
                context.Sounds.Back();
                return Navigation.None;
            }

            context.Sounds.Confirm();
            SaveDifficulty();
            if (sets.ContainsKey(song))
            {
                ChosenSong = song;
                return Navigation.Play;
            }

            pending = song;
            return Navigation.None;
        }

        private void SaveDifficulty()
        {
            SongInfo? song = Current;
            if (song != null)
                SongPreferences.Save(song.Id, baseLevel, scaling);
        }

        private void OnSelectionChanged()
        {
            SongInfo? song = Current;
            preview.Play(song);
            if (song == null)
            {
                View.ShowEmpty();
                return;
            }

            baseLevel = SongPreferences.Base(song.Id);
            scaling = SongPreferences.Scaling(song.Id);
            double bpm = sets.TryGetValue(song, out ChartSet? set) ? set.Analysis.Bpm : song.Bpm;
            View.ShowSong(song.Title, song.Artist, (float)song.Length, bpm, SongRecords.Load(song.Id));
            densityKey = int.MinValue;
        }

        private void StepAnalysis()
        {
            SongInfo? wanted = Target;
            if (wanted is not { HasAudio: true } || sets.ContainsKey(wanted) || failed.Contains(wanted))
                return;

            if (loader == null || loader.Song != wanted)
                loader = new SongChartLoader(wanted, context.Host.Samples(wanted));

            loader.Tick(pending != null ? PreparingBudgetMs : IdleBudgetMs);
            if (loader.Result != null)
            {
                sets[wanted] = loader.Result;
                loader = null;
                if (wanted == Current)
                    OnSelectionChanged();
            }
            else if (loader.Failed)
            {
                failed.Add(wanted);
                loader = null;
            }
        }
    }
}
