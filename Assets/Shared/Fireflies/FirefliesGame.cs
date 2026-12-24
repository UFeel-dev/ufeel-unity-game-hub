using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;
using UFeel;

namespace GameHub.Fireflies
{
    public sealed class FirefliesGame
    {
        public const string BestKey = "GameHub.Fireflies.Best";

        private const int ScoreSize = 72;
        private const int TimeSize = 32;
        private const int MessageSize = 44;
        private const float ArrowSize = 46f;
        private const float HudHeight = 160f;
        private const float LastSeconds = 10f;

        private readonly IUiLayers layers;
        private readonly Action<bool> showCursor;
        private readonly IUiLayer layer;
        private readonly IUiDrawing drawing;
        private readonly FirefliesMouse mouse = new();
        private readonly PlayerHands tracked = new();
        private readonly List<PlayerHand> hands = new();
        private Vector2 size;
        private PondScene scene;
        private Pond? pond;
        private StepsMenu? menu;
        private int seed;
        private bool closed;

        public FirefliesGame(IUiLayers layers, Action<bool> showCursor, int seed)
        {
            this.layers = layers;
            this.showCursor = showCursor;
            this.seed = seed;
            UiSkin.Current = UiSkin.Fireflies;
            HandControl.Require(this);
            layer = layers.Layer("Fireflies", UiLayerOrder.Hud, false);
            size = layer.Size;
            drawing = layer.Drawing(new UiRect(Vector2.Zero, size));
            scene = new PondScene(size);
            ShowMenu(FirefliesMenu.Title(layers, Best));
        }

        public static int Best => HubServices.Preferences.GetInt(BestKey, 0);

        public bool IsPlaying => pond is { IsOver: false };

        public void Tick(float deltaTime, float unscaledDeltaTime)
        {
            layer.Mouse.Tick();
            if (layer.Size != size)
                Resize();

            if (menu != null)
                TickMenu(unscaledDeltaTime);
            else if (deltaTime > 0f)
                TickRound(deltaTime);

            if (closed)
                return;

            scene.Tick(deltaTime, pond?.Events ?? Array.Empty<PondEvent>());
            Draw();
        }

        public void Close()
        {
            closed = true;
            HandControl.Release(this);
            HandControl.Unreserve(this);
            UiSkin.Current = UiSkin.Default;
            menu?.Close();
            layer.Close();
        }

        private static void Play(PondEventKind kind)
        {
            SoundCue? cue = kind switch
            {
                PondEventKind.Caught => SoundCue.MenuMove,
                PondEventKind.Home => SoundCue.Success,
                PondEventKind.Refused => SoundCue.Fail,
                PondEventKind.MothChased => SoundCue.Hit,
                PondEventKind.LanternDark => SoundCue.Hurt,
                _ => null,
            };
            if (cue is { } sound)
                HubServices.Sounds.Play(sound);
        }

        private void Resize()
        {
            size = layer.Size;
            drawing.Rect = new UiRect(Vector2.Zero, size);
            scene = new PondScene(size);
            pond?.Resize(size);
        }

        private void TickMenu(float deltaTime)
        {
            switch (menu!.Tick(deltaTime))
            {
                case StepsMenuChoice.Play:
                    menu.Close();
                    menu = null;
                    pond = new Pond(size, seed++);
                    HandControl.Reserve(this);
                    showCursor(false);
                    HubServices.Sounds.Play(SoundCue.Start);
                    break;
                case StepsMenuChoice.Lobby:
                    GameFlow.ReturnToHub();
                    break;
            }
        }

        private void TickRound(float deltaTime)
        {
            ReadHands(deltaTime);
            pond!.Tick(deltaTime, hands);
            foreach (PondEvent happened in pond.Events)
                Play(happened.Kind);

            if (!pond.IsOver)
                return;

            int best = Best;
            if (pond.Score > best)
            {
                HubServices.Preferences.SetInt(BestKey, pond.Score);
                HubServices.Preferences.Save();
            }

            HubServices.Sounds.Play(SoundCue.Win);
            ShowMenu(FirefliesMenu.Results(layers, pond.Score, best));
        }

        private void ReadHands(float deltaTime)
        {
            hands.Clear();
            hands.AddRange(tracked.Read(HubServices.UFeel.HandTracking, size, deltaTime));

            mouse.Tick(layer.Mouse);
            if (hands.Count > 0)
                mouse.Rest();
            else if (mouse.IsUsed)
                hands.Add(mouse.Hand);
        }

        private void ShowMenu(StepsMenu shown)
        {
            menu = shown;
            hands.Clear();
            HandControl.Unreserve(this);
            showCursor(true);
        }

        private void Draw()
        {
            UiMeshCanvas canvas = drawing.Canvas;
            UiRect view = new(Vector2.Zero, size);
            canvas.View = view;
            canvas.Begin();
            scene.DrawBackground(canvas);
            if (pond != null)
                scene.Draw(canvas, pond, hands);
            if (menu == null && pond != null)
                DrawHud(canvas, pond, view);
            canvas.End();
        }

        private void DrawHud(IUiCanvas canvas, Pond round, UiRect view)
        {
            Centered(canvas, round.Score.ToString(CultureInfo.InvariantCulture), 104f, ScoreSize, UiPalette.Text);
            int seconds = (int)MathF.Ceiling(round.TimeLeft);
            Centered(canvas, FormattableString.Invariant($"{seconds / 60}:{seconds % 60:00}"), 152f, TimeSize, round.TimeLeft <= LastSeconds ? UiPalette.Danger : UiPalette.TextDim);
            if (round.IsWaiting)
                Centered(canvas, "Show your hands", size.Y * 0.45f, MessageSize, UiPalette.Text);

            UiRect arrows = new(view.X, HudHeight, view.Width, view.Height - HudHeight);
            foreach (PlayerHand hand in hands)
            {
                if (hand.Tracked is { } seen)
                    HandDrawing.EdgeArrows(canvas, seen.Feedback, arrows, ArrowSize, UiPalette.Warning);
            }
        }

        private void Centered(IUiCanvas canvas, string text, float baseline, int fontSize, Rgba color)
        {
            canvas.Text(new Vector2((size.X - canvas.MeasureText(text, fontSize).X) / 2f, baseline), text, fontSize, color, 6, UiPalette.Backdrop);
        }
    }
}
