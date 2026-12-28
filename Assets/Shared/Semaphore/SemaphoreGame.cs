using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;
using UFeel;

namespace GameHub.Semaphore
{
    public sealed class SemaphoreGame
    {
        public const string BestKey = "GameHub.Semaphore.Best";

        private const int MessageSize = 44;

        private readonly IUiLayers layers;
        private readonly Action<bool> showCursor;
        private readonly IUiLayer layer;
        private readonly IUiDrawing drawing;
        private readonly SignallerMouse mouse = new();
        private readonly Flags flags = new();
        private Vector2 size;
        private HarbourScene scene;
        private Harbour? harbour;
        private StepsMenu? menu;
        private string advice = string.Empty;
        private int seed;
        private bool closed;

        public SemaphoreGame(IUiLayers layers, Action<bool> showCursor, int seed)
        {
            this.layers = layers;
            this.showCursor = showCursor;
            this.seed = seed;
            UiSkin.Current = UiSkin.Semaphore;
            layer = layers.Layer("Semaphore", UiLayerOrder.Hud, false);
            size = layer.Size;
            drawing = layer.Drawing(new UiRect(Vector2.Zero, size));
            scene = new HarbourScene(size);
            ShowMenu(SemaphoreMenu.Title(layers, Best));
        }

        public static int Best => HubServices.Preferences.GetInt(BestKey, 0);

        public bool IsPlaying => harbour is { IsOver: false };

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

            scene.Tick(deltaTime, harbour?.Events ?? Array.Empty<HarbourEvent>());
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

        private static void Play(HarbourEvent happened)
        {
            HubServices.Sounds.Play(happened switch
            {
                HarbourEvent.LetterSent => SoundCue.MenuConfirm,
                HarbourEvent.ShipDocked => SoundCue.Success,
                _ => SoundCue.Hurt,
            });
        }

        private void Resize()
        {
            size = layer.Size;
            drawing.Rect = new UiRect(Vector2.Zero, size);
            scene = new HarbourScene(size);
        }

        private void TickMenu(float deltaTime)
        {
            switch (menu!.Tick(deltaTime))
            {
                case StepsMenuChoice.Play:
                    menu.Close();
                    menu = null;
                    harbour = new Harbour(seed++);
                    HandControl.Release(this);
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
            Arms? held = ReadArms();
            flags.Tick(deltaTime, held, HubServices.UFeel.BodyTracking.Body);
            harbour!.Tick(deltaTime, held);
            foreach (HarbourEvent happened in harbour.Events)
                Play(happened);

            if (!harbour.IsOver)
                return;

            int best = Best;
            if (harbour.Docked > best)
            {
                HubServices.Preferences.SetInt(BestKey, harbour.Docked);
                HubServices.Preferences.Save();
            }

            HubServices.Sounds.Play(SoundCue.Win);
            ShowMenu(SemaphoreMenu.Results(layers, harbour.Docked, best));
        }

        private Arms? ReadArms()
        {
            mouse.Tick(layer.Mouse, scene.Chest);
            if (HubServices.UFeel.BodyTracking.Body is { } body)
            {
                mouse.Rest();
                advice = Arms.Hidden(body) ? "Step back" : UFeelText.BodyPlacement(body.Feedback);
                return Arms.From(body);
            }

            advice = string.Empty;
            return mouse.IsUsed ? mouse.Arms : null;
        }

        private void ShowMenu(StepsMenu shown)
        {
            menu = shown;
            flags.Reset();
            advice = string.Empty;
            HandControl.Unreserve(this);
            HandControl.Require(this);
            showCursor(true);
        }

        private void Draw()
        {
            UiMeshCanvas canvas = drawing.Canvas;
            canvas.View = new UiRect(Vector2.Zero, size);
            canvas.Begin();
            scene.DrawHarbour(canvas, (IReadOnlyList<Ship>?)harbour?.Ships ?? Array.Empty<Ship>());
            if (menu == null && harbour != null)
            {
                scene.DrawSignaller(canvas, harbour, flags.Arms);
                scene.DrawHud(canvas, harbour);
                if (harbour.IsWaiting)
                    Message(canvas, "Step into view", UiPalette.Text);
                else if (advice.Length > 0)
                    Message(canvas, advice, UiPalette.Warning);
            }

            canvas.End();
        }

        private void Message(UiMeshCanvas canvas, string text, Rgba color)
        {
            float width = canvas.MeasureText(text, MessageSize).X;
            canvas.Text(new Vector2((size.X - width) / 2f, size.Y * 0.265f), text, MessageSize, color, 6, UiPalette.Backdrop);
        }
    }
}
