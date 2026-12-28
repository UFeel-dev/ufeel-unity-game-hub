using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Maze
{
    public sealed class MazeLevelMenu
    {
        private const int PlayAction = 1;
        private const int HubAction = 2;
        private const int ResetAction = 3;
        private const int SkipAction = 4;
        private const int MaxChips = 8;
        private const float FogCell = 0.42f;
        private const float CorridorCell = 0.5f;
        private const float StopCell = 0.82f;
        private const float MarkerCell = 0.96f;
        private const float LinkWidth = 0.1f;
        private const float BrowseSpeed = 10f;
        private const float WalkSpeed = 3f;
        private const float StopPause = 0.15f;
        private const float HoldPause = 0.3f;
        private const float ClearedSeconds = 1.4f;
        private const float ArrivedSeconds = 1.8f;
        private const float NoticeSeconds = 3f;
        private const float ResetSeconds = 3f;
        private const float ChipRow = 34f;
        private const float ChipSquare = 18f;
        private const float StopPixels = 0.3f;

        private static readonly Rgba Fog = new(UiPalette.Text, 0.04f);
        private static readonly Rgba Corridor = new(UiPalette.Text, 0.4f);
        private static readonly Rgba LitStop = new(UiPalette.Text, 0.5f);
        private static readonly Rgba DimStop = new(UiPalette.Text, 0.1f);
        private static readonly Rgba DimNumber = new(UiPalette.Text, 0.3f);

        private readonly IUiLayer layer;
        private readonly IUiDrawing drawing;
        private readonly IUiText title;
        private readonly IUiText detail;
        private readonly IUiText best;
        private readonly IUiText notice;
        private readonly IUiText newTag;
        private readonly IUiText[] chipNames = new IUiText[MaxChips];
        private readonly IKeyBar keys;
        private readonly MazeRoute route;
        private readonly HashSet<(int, int)> onRoute = new();
        private IReadOnlyList<MazeLevelInfo> levels;
        private int unlocked;
        private int unlimitedBest;
        private Vector2 size;
        private Vector2 mapOrigin;
        private float pitch;
        private int selected;
        private float marker;
        private int target;
        private int stopAt;
        private float restTime = HoldPause;
        private Direction heading = Direction.East;
        private int litUntil;
        private bool transition;
        private int clearedLevel;
        private float clearedSeconds;
        private float phaseTime;
        private bool arrived;
        private float noticeTime = NoticeSeconds;
        private float resetTime = ResetSeconds;
        private bool keysTransition = true;

        public MazeLevelMenu(IUiLayers layers, IReadOnlyList<MazeLevelInfo> levels, int unlocked, int unlimitedBest)
        {
            route = MazeRoute.Build(levels.Count - 1);
            foreach (MazeRouteCell cell in route.Cells)
                onRoute.Add((cell.X, cell.Y));

            layer = layers.Layer("MazeLevels", UiLayerOrder.Screen);
            layer.Solid(new UiRect(0f, 0f, 4096f, 4096f), UiPalette.Backdrop);
            drawing = layer.Drawing(default);
            title = layer.Text(default, UiType.Title, true, TextAlign.Left, UiPalette.Text);
            detail = layer.Text(default, UiType.Body, false, TextAlign.Left, UiPalette.TextDim);
            best = layer.Text(default, UiType.Body, false, TextAlign.Left, UiPalette.TextDim);
            for (int i = 0; i < MaxChips; i++)
                chipNames[i] = layer.Text(default, UiType.Small, false, TextAlign.Left, UiPalette.TextDim);

            newTag = layer.Text(default, UiType.Tiny, false, TextAlign.Left, UiPalette.TextFaint);
            newTag.Text = "new";
            notice = layer.Text(default, UiType.Body, false, TextAlign.Center, UiPalette.Text);
            keys = layer.KeyBar();
            this.levels = levels;
            SetProgress(levels, unlocked, unlimitedBest);
            selected = stopAt = Math.Min(unlocked, route.LevelCount + 1) - 1;
            marker = target = route.CellOf(selected);
            SetKeys(false);
        }

        public void SetProgress(IReadOnlyList<MazeLevelInfo> levelInfo, int unlockedLevels, int bestUnlimited)
        {
            levels = levelInfo;
            unlocked = Math.Max(1, unlockedLevels);
            unlimitedBest = bestUnlimited;
            litUntil = route.CellOf(Math.Min(unlocked - 1, route.LevelCount));
            if (selected > LastChoosable)
                Select(LastChoosable);
        }

        public void ShowCleared(int level, float seconds)
        {
            transition = true;
            arrived = false;
            clearedLevel = level;
            clearedSeconds = seconds;
            phaseTime = 0f;
            selected = stopAt = level;
            marker = target = route.CellOf(level);
            litUntil = route.CellOf(level);
            SetKeys(true);
        }

        public void Close() => layer.Close();

        public MazeMenuChoice? Tick(float deltaTime)
        {
            if (layer.Size != size)
                Layout();

            layer.Mouse.Tick();
            noticeTime += deltaTime;
            resetTime += deltaTime;
            Walk(deltaTime);
            MazeMenuChoice? choice = transition ? TickTransition(deltaTime) : TickBrowse();
            Refresh();
            Draw();
            return choice;
        }

        private int LastChoosable => Math.Min(unlocked, route.LevelCount + 1) - 1;

        private int NextStop => clearedLevel + 1;

        private MazeMenuChoice? TickTransition(float deltaTime)
        {
            phaseTime += deltaTime;
            if (!UiFocus.IsFree)
                return null;

            bool skip = MenuKeys.Confirm() || keys.Clicked(layer.Mouse) == SkipAction;
            if (phaseTime >= ClearedSeconds && target != route.CellOf(NextStop))
                target = route.CellOf(NextStop);

            if (!arrived && phaseTime >= ClearedSeconds && Math.Abs(marker - target) < 0.001f)
            {
                arrived = true;
                phaseTime = 0f;
                selected = stopAt = NextStop;
                HubServices.Sounds.Play(SoundCue.MenuMove);
            }

            if (skip)
            {
                marker = target = route.CellOf(NextStop);
                litUntil = Math.Max(litUntil, target);
                selected = stopAt = NextStop;
                arrived = true;
                phaseTime = ArrivedSeconds;
            }

            if (!arrived || phaseTime < ArrivedSeconds)
                return null;

            if (NextStop >= route.LevelCount)
            {
                transition = false;
                SetProgress(levels, unlocked, unlimitedBest);
                SetKeys(false);
                return null;
            }

            transition = false;
            SetKeys(false);
            return MazeMenuChoice.Play(NextStop);
        }

        private MazeMenuChoice? TickBrowse()
        {
            if (!UiFocus.IsFree)
                return null;

            IUiPointer mouse = layer.Mouse;
            int clicked = keys.Clicked(mouse);
            if (clicked == HubAction || MenuKeys.Back())
            {
                HubServices.Sounds.Play(SoundCue.MenuBack);
                return MazeMenuChoice.Hub;
            }

            if (clicked == ResetAction || MenuKeys.Reset())
                return ArmReset();

            int step = (MenuKeys.Right(false) ? 1 : 0) - (MenuKeys.Left(false) ? 1 : 0);
            if (step == 0 && selected == stopAt && marker == target && restTime >= HoldPause)
                step = (MenuKeys.Right(true) ? 1 : 0) - (MenuKeys.Left(true) ? 1 : 0);
            if (step != 0)
                Select(selected + step);

            int? pointed = StopAt(mouse.Screen);
            if (mouse.Pressed && pointed is int stop && stop <= LastChoosable)
            {
                if (stop != selected)
                {
                    Select(stop);
                    return null;
                }

                clicked = PlayAction;
            }

            if (clicked != PlayAction && !MenuKeys.Confirm())
                return null;

            HubServices.Sounds.Play(SoundCue.MenuConfirm);
            return MazeMenuChoice.Play(selected);
        }

        private MazeMenuChoice? ArmReset()
        {
            if (resetTime >= ResetSeconds)
            {
                resetTime = 0f;
                Notify("Press R again to erase all progress");
                return null;
            }

            resetTime = ResetSeconds;
            Notify("Progress erased");
            return MazeMenuChoice.Reset;
        }

        private void Notify(string message)
        {
            notice.Text = message;
            noticeTime = 0f;
        }

        private void Select(int stop)
        {
            int clamped = Math.Clamp(stop, 0, LastChoosable);
            if (clamped == selected)
                return;

            selected = clamped;
            HubServices.Sounds.Play(SoundCue.MenuMove);
        }

        private void Walk(float deltaTime)
        {
            if (marker == target)
            {
                restTime += deltaTime;
                if (!transition && stopAt != selected && restTime >= StopPause)
                {
                    stopAt += Math.Sign(selected - stopAt);
                    target = route.CellOf(stopAt);
                }
            }

            float speed = transition ? WalkSpeed : BrowseSpeed;
            float step = speed * deltaTime;
            if (Math.Abs(target - marker) <= step)
            {
                if (marker != target)
                    restTime = 0f;

                marker = target;
            }
            else
            {
                float before = marker;
                marker += MathF.Sign(target - marker) * step;
                int from = (int)MathF.Round(before);
                int to = Math.Clamp(from + Math.Sign(target - before), 0, route.Cells.Count - 1);
                if (to != from)
                    heading = MazeRoute.Heading(route.Cells[from], route.Cells[to]);
            }

            if (transition)
                litUntil = Math.Max(litUntil, (int)MathF.Ceiling(marker - 0.4f));
        }

        private void SetKeys(bool transitionKeys)
        {
            if (keysTransition == transitionKeys)
                return;

            keysTransition = transitionKeys;
            keys.SetHints(transitionKeys
                ? new[] { new KeyHint("Skip", SkipAction, HintKey.Confirm) }
                : new[]
                {
                    new KeyHint("Choose", 0, KeyHint.Left, KeyHint.Right),
                    new KeyHint("Play", PlayAction, HintKey.Confirm),
                    new KeyHint("Lobby", HubAction, HintKey.Back),
                    new KeyHint("Reset progress", ResetAction, HintKey.Reset),
                });
        }

        private void Layout()
        {
            size = layer.Size;
            pitch = MathF.Min(size.X * 0.56f / MazeRoute.Columns, size.Y * 0.62f / MazeRoute.Rows);
            float mapHeight = pitch * MazeRoute.Rows;
            mapOrigin = new Vector2(UiType.Margin + 24f, ((size.Y - mapHeight) / 2f) - 24f);
            drawing.Rect = new UiRect(Vector2.Zero, size);
            float panelLeft = mapOrigin.X + (pitch * MazeRoute.Columns) + (pitch * 0.7f);
            float panelWidth = size.X - panelLeft - UiType.Margin;
            float top = mapOrigin.Y + (pitch * 0.2f);
            title.Rect = new UiRect(panelLeft, top, panelWidth, 60f);
            detail.Rect = new UiRect(panelLeft, top + 62f, panelWidth, 36f);
            notice.Rect = new UiRect(0f, size.Y - 150f, size.X, 36f);
        }

        private static UiRect Square(Vector2 center, float side) => new(center.X - (side / 2f), center.Y - (side / 2f), side, side);

        private Vector2 CenterOf(MazeRouteCell cell) => CenterOf(cell.X, cell.Y);

        private Vector2 CenterOf(int x, int y) => mapOrigin + new Vector2((x + 0.5f) * pitch, (MazeRoute.Rows - y - 0.5f) * pitch);

        private int? StopAt(Vector2 point)
        {
            for (int stop = 0; stop <= route.LevelCount; stop++)
            {
                Vector2 center = CenterOf(route.Cells[route.CellOf(stop)]);
                if (MathF.Abs(point.X - center.X) <= pitch * StopCell / 2f && MathF.Abs(point.Y - center.Y) <= pitch * StopCell / 2f)
                    return stop;
            }

            return null;
        }

        private Rgba SegmentColor(int segment)
        {
            if (segment >= route.LevelCount || levels[segment].NewEmotion is not MazeEmotionChip chip)
                return UiPalette.TextFaint;

            return chip.Color;
        }

        private void Refresh()
        {
            float left = title.Rect.X;
            float width = title.Rect.Width;
            float y = detail.Rect.Y;
            bool cleared = transition && !arrived;
            int shown = cleared ? clearedLevel : selected;
            MazeLevelInfo info = levels[Math.Min(shown, levels.Count - 1)];
            bool unlimited = shown >= route.LevelCount;
            if (cleared)
                title.Text = string.Format(CultureInfo.InvariantCulture, "Level {0} cleared", clearedLevel + 1);
            else
                title.Text = unlimited ? "Unlimited" : string.Format(CultureInfo.InvariantCulture, "Level {0}", shown + 1);
            detail.Text = cleared ? MazeClock.Format(clearedSeconds) : string.Empty;
            detail.Visible = cleared;
            if (!cleared)
                y = title.Rect.End.Y + 18f;

            newTag.Visible = false;
            for (int i = 0; i < MaxChips; i++)
            {
                IUiText name = chipNames[i];
                bool visible = !cleared && i < info.Emotions.Count;
                name.Visible = visible;
                if (!visible)
                    continue;

                MazeEmotionChip chip = info.Emotions[i];
                name.Text = chip.Name;
                name.Bold = chip.IsNew;
                name.Color = chip.IsNew ? UiPalette.Text : UiPalette.TextDim;
                name.Rect = new UiRect(left + ChipSquare + 14f, y + (i * ChipRow), width, ChipRow);
                if (chip.IsNew && !unlimited)
                {
                    float nameWidth = name.Measure(chip.Name).X;
                    newTag.Rect = new UiRect(name.Rect.X + nameWidth + 12f, name.Rect.Y + 4f, 80f, ChipRow);
                    newTag.Visible = true;
                }
            }

            string record = string.Empty;
            if (!cleared && unlimited && unlimitedBest > 0)
                record = unlimitedBest == 1 ? "Best 1 maze" : string.Format(CultureInfo.InvariantCulture, "Best {0} mazes", unlimitedBest);
            else if (!cleared && !unlimited && info.BestSeconds is float seconds)
                record = "Best " + MazeClock.Format(seconds);

            best.Text = record;
            best.Visible = record.Length > 0;
            best.Rect = new UiRect(left, y + (info.Emotions.Count * ChipRow) + 22f, width, 36f);
            notice.Alpha = noticeTime < NoticeSeconds ? MathF.Min(1f, (NoticeSeconds - noticeTime) / 0.4f) : 0f;
        }

        private void Draw()
        {
            UiMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            for (int x = 0; x < MazeRoute.Columns; x++)
            {
                for (int y = 0; y < MazeRoute.Rows; y++)
                {
                    if (!onRoute.Contains((x, y)))
                        canvas.Rect(Square(CenterOf(x, y), pitch * FogCell), Fog);
                }
            }

            IReadOnlyList<MazeRouteCell> cells = route.Cells;
            for (int i = 1; i < cells.Count; i++)
            {
                if (i > litUntil)
                    continue;

                Vector2 from = CenterOf(cells[i - 1]);
                Vector2 to = CenterOf(cells[i]);
                Vector2 along = Vector2.Normalize(to - from);
                float fromHalf = pitch * (cells[i - 1].IsStop ? StopCell : CorridorCell) / 2f;
                float toHalf = pitch * (cells[i].IsStop ? StopCell : CorridorCell) / 2f;
                canvas.Line(from + (along * fromHalf), to - (along * toHalf), SegmentColor(cells[i].Segment), pitch * LinkWidth);
            }

            for (int i = 0; i < cells.Count; i++)
            {
                MazeRouteCell cell = cells[i];
                bool lit = i <= litUntil;
                Vector2 center = CenterOf(cell);
                if (!cell.IsStop)
                {
                    float side = pitch * (lit ? CorridorCell : FogCell);
                    canvas.Rect(Square(center, side), lit ? Corridor : Fog);
                    continue;
                }

                canvas.Rect(Square(center, pitch * StopCell), lit ? LitStop : DimStop);
                if (MathF.Abs(marker - i) < 0.35f)
                    continue;

                string label = cell.Stop >= route.LevelCount ? "?" : (cell.Stop + 1).ToString(CultureInfo.InvariantCulture);
                int font = (int)MathF.Round(pitch * StopPixels);
                Vector2 measured = canvas.MeasureText(label, font);
                canvas.Text(center + new Vector2(-measured.X / 2f, font * 0.36f), label, font, lit ? UiPalette.Text : DimNumber);
            }

            DrawChips(canvas);
            DrawMarker(canvas);
            canvas.End();
        }

        private void DrawChips(UiMeshCanvas canvas)
        {
            MazeLevelInfo info = levels[Math.Min(selected, levels.Count - 1)];
            for (int i = 0; i < info.Emotions.Count && i < MaxChips; i++)
            {
                IUiText name = chipNames[i];
                if (!name.Visible)
                    continue;

                UiRect row = name.Rect;
                canvas.Rect(new UiRect(row.X - ChipSquare - 14f, row.Y + ((row.Height - ChipSquare) / 2f), ChipSquare, ChipSquare), info.Emotions[i].Color);
            }
        }

        private void DrawMarker(UiMeshCanvas canvas)
        {
            IReadOnlyList<MazeRouteCell> cells = route.Cells;
            int from = Math.Clamp((int)MathF.Floor(marker), 0, cells.Count - 1);
            int to = Math.Min(from + 1, cells.Count - 1);
            float share = marker - from;
            Vector2 center = Vector2.Lerp(CenterOf(cells[from]), CenterOf(cells[to]), share);
            float side = pitch * MarkerCell;
            canvas.Rect(Square(center, side), UiPalette.Text, false, 3f);

            Vector2 forward = heading switch
            {
                Direction.East => new Vector2(1f, 0f),
                Direction.West => new Vector2(-1f, 0f),
                Direction.North => new Vector2(0f, -1f),
                _ => new Vector2(0f, 1f),
            };
            Vector2 lateral = new(-forward.Y, forward.X);
            float length = pitch * 0.24f;
            Span<Vector2> arrow = stackalloc Vector2[]
            {
                center + (forward * length),
                center - (forward * length * 0.7f) + (lateral * length * 0.75f),
                center - (forward * length * 0.25f),
                center - (forward * length * 0.7f) - (lateral * length * 0.75f),
            };
            canvas.Polygon(arrow, UiPalette.Text);
        }
    }
}
