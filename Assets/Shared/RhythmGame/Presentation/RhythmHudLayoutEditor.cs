using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.RhythmGame
{
    public sealed class RhythmHudLayoutEditor
    {
        public const float DemoLevel = 6f;

        private const float LabelGap = 44f;
        private const float Step = 10f;
        private const float FineStep = 2f;
        private const float RepeatDelay = 0.25f;
        private const float MoveSpeed = 320f;
        private const float FineSpeed = 60f;
        private const float Padding = 10f;
        private const double NoteSpacing = 0.25;
        private const double Buffer = 3.0;
        private const int BackAction = 1;
        private const int NextAction = 2;
        private const int ResetAction = 3;

        private static readonly KeyHint[] Hints =
        {
            new("Move", 0, KeyHint.Up, KeyHint.Down),
            new("Next", NextAction, HintKey.NextTab),
            new("Reset", ResetAction, HintKey.Reset),
            new("Done", BackAction, HintKey.Back),
        };

        private static readonly int[] DemoLanes = { 0, 1, 2, 3, 2, 1, 0, 2, 1, 3 };
        private static readonly Judgement[] DemoJudgements = { Judgement.Perfect, Judgement.Perfect, Judgement.Great, Judgement.Perfect, Judgement.Good, Judgement.Perfect, Judgement.Great };
        private static readonly double[] DemoOffsets = { 0.008, -0.012, 0.045, -0.004, -0.09, 0.02, -0.05 };

        private readonly RhythmStage stage;
        private readonly HeartRateMonitor monitor;
        private readonly IdleInput idle = new();
        private readonly List<PlayableNote> notes = new(32);
        private IUiLayer? layer;
        private IUiDrawing? frames;
        private IKeyBar? keyBar;
        private readonly IUiText[] labels = new IUiText[HudLayout.ElementCount];
        private ScoreKeeper keeper = new();
        private HudElement selected;
        private bool dragging;
        private float holdTime;
        private double time;
        private double nextNote;
        private int demoIndex;

        public RhythmHudLayoutEditor(RhythmStage stage, HeartRateMonitor monitor)
        {
            this.stage = stage;
            this.monitor = monitor;
        }

        public void Enter(IReadOnlyList<string> keyLabels)
        {
            time = 0d;
            nextNote = 1d;
            demoIndex = 0;
            notes.Clear();
            keeper = new ScoreKeeper();
            stage.ApplySettings();
            stage.ShowGameplay(true);
            stage.Hud.ResetRun();
            stage.Hud.ApplyLayout();
            stage.Playfield.SetKeyLabels(keyLabels, RhythmSettings.ShowKeys);
            layer = stage.Layers.Layer("RhythmHudLayout", UiLayerOrder.Screen);
            frames = layer.Drawing(new UiRect(Vector2.Zero, layer.Size));
            for (int i = 0; i < labels.Length; i++)
            {
                labels[i] = layer.Text(default, UiType.Small, true, TextAlign.Right, UiPalette.TextDim);
                labels[i].Text = HudLayout.Label((HudElement)i);
            }

            keyBar = layer.KeyBar();
            keyBar.SetHints(Hints);
        }

        public void Leave()
        {
            layer?.Close();
            layer = null;
            stage.ShowGameplay(false);
            HubServices.Preferences.Save();
        }

        public bool Tick(float deltaTime)
        {
            RunDemo(deltaTime);
            if (layer == null || keyBar == null)
                return true;

            IUiPointer mouse = layer.Mouse;
            mouse.Tick();
            switch (keyBar.Clicked(mouse))
            {
                case BackAction:
                    HubServices.Sounds.Play(SoundCue.MenuBack);
                    return true;
                case NextAction:
                    Next();
                    break;
                case ResetAction:
                    ResetLayout();
                    break;
            }

            if (MenuKeys.Back())
            {
                HubServices.Sounds.Play(SoundCue.MenuBack);
                return true;
            }

            if (HubServices.Keys.Down(MenuKey.Tab))
                Next();
            else if (MenuKeys.Reset())
                ResetLayout();

            HandleKeys(deltaTime);
            HandlePointer(mouse);
            DrawFrames();
            return false;
        }

        private void DrawFrames()
        {
            if (frames == null || layer == null)
                return;

            UiMeshCanvas canvas = frames.Canvas;
            canvas.Begin();
            for (int i = 0; i < HudLayout.ElementCount; i++)
            {
                bool active = (HudElement)i == selected;
                UiRect rect = stage.Hud.ElementRect((HudElement)i).Grow(Padding);
                Rgba color = active ? UiPalette.Accent : new Rgba(UiPalette.Text, 0.25f);
                canvas.Rect(rect, color, false, active ? 2f : 1f);
                float labelRight = (layer.Size.X / 2f) - (RhythmPlayfield.Width / 2f) - LabelGap;
                labels[i].Rect = new UiRect(labelRight - 300f, rect.Y + (rect.Height / 2f) - 14f, 300f, 28f);
                labels[i].Color = active ? UiPalette.Accent : UiPalette.TextDim;
            }

            canvas.End();
        }

        private void HandleKeys(float deltaTime)
        {
            int direction = (MenuKeys.Up(true) ? 1 : 0) - (MenuKeys.Down(true) ? 1 : 0);
            if (direction == 0)
            {
                holdTime = 0f;
                return;
            }

            bool fine = MenuKeys.Fine();
            if (MenuKeys.Up(false) || MenuKeys.Down(false))
            {
                holdTime = 0f;
                Move(HudLayout.Y(selected) + (direction * (fine ? FineStep : Step)));
                return;
            }

            holdTime += deltaTime;
            if (holdTime >= RepeatDelay)
                Move(HudLayout.Y(selected) + (direction * (fine ? FineSpeed : MoveSpeed) * deltaTime));
        }

        private void HandlePointer(IUiPointer mouse)
        {
            if (mouse.Pressed)
            {
                for (int i = 0; i < HudLayout.ElementCount; i++)
                {
                    if (stage.Hud.ElementRect((HudElement)i).Grow(Padding).Contains(mouse.Screen))
                    {
                        selected = (HudElement)i;
                        dragging = true;
                    }
                }
            }

            if (!mouse.Held)
                dragging = false;

            if (dragging && layer != null)
                Move(layer.Size.Y - mouse.Screen.Y);
        }

        private void Move(float y)
        {
            HudLayout.SetY(selected, y);
            stage.Hud.SetElementY(selected, HudLayout.Y(selected));
        }

        private void Next()
        {
            selected = (HudElement)(((int)selected + 1) % HudLayout.ElementCount);
            HubServices.Sounds.Play(SoundCue.MenuMove);
        }

        private void ResetLayout()
        {
            HudLayout.Reset();
            stage.Hud.ApplyLayout();
            HubServices.Sounds.Play(SoundCue.MenuConfirm);
        }

        private void RunDemo(float deltaTime)
        {
            time += deltaTime;
            double scrollTime = RhythmSettings.ScrollTimeMs / 1000d;
            while (nextNote < time + scrollTime + Buffer)
            {
                notes.Add(new PlayableNote(new NoteData(DemoLanes[demoIndex % DemoLanes.Length], nextNote, nextNote, DemoLevel)));
                demoIndex++;
                nextNote += NoteSpacing;
            }

            while (notes.Count > 0 && notes[0].Time <= time)
            {
                int index = demoIndex + notes.Count;
                Judgement judgement = DemoJudgements[index % DemoJudgements.Length];
                JudgementEvent judgementEvent = new(notes[0].Lane, judgement, DemoOffsets[index % DemoOffsets.Length], false, false, DemoLevel);
                keeper.Apply(judgementEvent);
                stage.Hud.ShowJudgement(judgementEvent);
                stage.Playfield.Burst(notes[0].Lane, RhythmColors.Judgement(judgement));
                notes.RemoveAt(0);
            }

            float pulse = monitor.Pulse;
            stage.Playfield.Render(time, notes, scrollTime, null);
            stage.Playfield.SetHealth(keeper.Health);
            stage.Playfield.Tick(deltaTime, idle, pulse, RhythmColors.Level(DemoLevel));
            stage.Hud.Tick(deltaTime, keeper);
            stage.Hud.TickHeart(deltaTime, monitor.SmoothedBpm, monitor.HasReading, pulse, DemoLevel, 0f, false);
        }

        private sealed class IdleInput : ILaneInput
        {
            public bool IsHeld(int lane) => false;

            public bool WasPressed(int lane) => false;

            public bool WasReleased(int lane) => false;
        }
    }
}
