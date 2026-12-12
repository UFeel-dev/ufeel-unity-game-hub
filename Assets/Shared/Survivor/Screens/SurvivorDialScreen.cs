using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public sealed class SurvivorDialScreen : ISurvivorMenuScreen
    {
        private const int ConfirmAction = 1;
        private const int BackAction = 2;
        private const float InnerRadius = 372f;
        private const float OuterRadius = 512f;
        private const float SectorInner = 376f;
        private const float SectorOuter = 496f;
        private const float SectorHalfAngle = 0.32f;
        private const float LabelRadius = 286f;
        private const float SpokeStart = 390f;
        private const float SpokeEnd = 465f;
        private const float NodeRadius = 480f;
        private const float TurnSpeed = 14f;
        private const float LabelWidth = 300f;

        private readonly MenuRepeat repeat = new();
        private readonly IUiLayer layer;
        private readonly ISurvivorDrawing drawing;
        private readonly IKeyBar keyBar;
        private readonly UiSkin skin;
        private readonly IReadOnlyList<MenuEntry> entries;
        private readonly IUiText[] labels;
        private readonly IUiText[] details;
        private readonly IUiNode[] hits;
        private readonly Vector2 center;
        private readonly int backSelection;
        private readonly int coinEntry;
        private float shownAngle;
        private bool dirty = true;
        private bool pointerReady;

        public SurvivorDialScreen(ISurvivorUiBackend backend, string heading, string subtitle, IReadOnlyList<MenuEntry> entries, int backSelection, int selected, int coinEntry)
        {
            if (entries.Count == 0 || (uint)backSelection >= (uint)entries.Count)
                throw new ArgumentOutOfRangeException(nameof(backSelection));

            this.entries = entries;
            this.backSelection = backSelection;
            this.coinEntry = coinEntry;
            skin = UiSkin.Current;
            layer = backend.Layer("SurvivorDial", UiLayerOrder.Screen);
            center = layer.Size / 2f;
            drawing = backend.Drawing(layer, new UiRect(Vector2.Zero, layer.Size));

            labels = new IUiText[entries.Count];
            details = new IUiText[entries.Count];
            hits = new IUiNode[entries.Count];
            for (int i = 0; i < entries.Count; i++)
            {
                Vector2 spot = center + (Direction(i) * LabelRadius);
                labels[i] = layer.Text(new UiRect(spot.X - (LabelWidth / 2f), spot.Y - 30f, LabelWidth, 52f), 30f, true, TextAlign.Center, skin.InkDim);
                labels[i].Text = entries[i].Label;
                details[i] = layer.Text(new UiRect(spot.X - (LabelWidth / 2f), spot.Y + 16f, LabelWidth, 30f), UiType.Small, i == coinEntry, TextAlign.Center, i == coinEntry ? SurvivorSigil.Gold : UiPalette.TextFaint);
                details[i].Text = entries[i].Detail;
                hits[i] = layer.Group(new UiRect(spot.X - (LabelWidth / 2f), spot.Y - 40f, LabelWidth, 96f));
            }

            IUiText title = layer.Text(new UiRect(center.X - 320f, center.Y - 56f, 640f, 72f), 56f, true, TextAlign.Center, skin.Ink);
            title.Text = heading;
            IUiText best = layer.Text(new UiRect(center.X - 320f, center.Y + 18f, 640f, 32f), 22f, false, TextAlign.Center, skin.InkDim);
            best.Text = subtitle;

            Selected = Math.Clamp(selected, 0, entries.Count - 1);
            shownAngle = Angle(Selected);
            Highlight();

            keyBar = layer.KeyBar();
            keyBar.SetHints(new[]
            {
                new KeyHint(SurvivorLocalization.Text("Select", "Sélectionner"), 0, KeyHint.Up, KeyHint.Down),
                new KeyHint(SurvivorLocalization.Text("Choose", "Choisir"), ConfirmAction, HintKey.Confirm),
                new KeyHint(SurvivorLocalization.Text("Back", "Retour"), BackAction, HintKey.Back),
            });
        }

        public int Selected { get; private set; }

        public int? Tick(float deltaTime)
        {
            layer.Mouse.Tick();
            Turn(deltaTime);
            if (!UiFocus.IsFree)
                return null;

            int clicked = keyBar.Clicked(layer.Mouse);
            if (clicked == ConfirmAction)
                return Selected;

            if (clicked == BackAction)
                return backSelection;

            for (int i = 0; i < hits.Length; i++)
            {
                if (!layer.Mouse.IsOver(hits[i]))
                    continue;

                if (layer.Mouse.Moved && pointerReady && i != Selected)
                    Select(i);

                if (layer.Mouse.Pressed)
                    return Confirm(i);
            }

            pointerReady = true;
            int previous = MenuKeys.Up(true) || MenuKeys.Left(true) ? 1 : 0;
            int next = MenuKeys.Down(true) || MenuKeys.Right(true) ? 1 : 0;
            int step = repeat.Step(next - previous, deltaTime);
            if (step != 0)
                Select((Selected + entries.Count + step) % entries.Count);

            if (MenuKeys.Confirm())
                return Confirm(Selected);

            if (!MenuKeys.Back())
                return null;

            HubServices.Sounds.Play(SoundCue.MenuBack);
            return backSelection;
        }

        public void Close() => layer.Close();

        private static int Confirm(int index)
        {
            HubServices.Sounds.Play(SoundCue.MenuConfirm);
            return index;
        }

        private void Select(int index)
        {
            Selected = index;
            HubServices.Sounds.Play(SoundCue.MenuMove);
            Highlight();
        }

        private void Highlight()
        {
            for (int i = 0; i < labels.Length; i++)
            {
                bool selected = i == Selected;
                labels[i].FontSize = selected ? 40f : 30f;
                labels[i].Color = selected ? skin.Ink : new Rgba(skin.InkDim, 0.8f);
            }

            dirty = true;
        }

        private void Turn(float deltaTime)
        {
            float target = Angle(Selected);
            float delta = MathF.IEEERemainder(target - shownAngle, SurvivorMath.Tau);
            if (MathF.Abs(delta) > 0.001f)
            {
                shownAngle += delta * MathF.Min(1f, TurnSpeed * deltaTime);
                dirty = true;
            }
            else if (shownAngle != target)
            {
                shownAngle = target;
                dirty = true;
            }

            if (dirty)
                Draw();
        }

        private void Draw()
        {
            dirty = false;
            SurvivorMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            canvas.Circle(center, OuterRadius, new Rgba(skin.Fill, 0.62f), true, -1f, true);
            canvas.Circle(center, InnerRadius, new Rgba(skin.Fill, 0.9f), true, -1f, true);
            canvas.Arc(center, OuterRadius - 12f, 0f, SurvivorMath.Tau, 160, new Rgba(skin.Accent, 0.38f), 2f, true);
            canvas.Arc(center, InnerRadius, 0f, SurvivorMath.Tau, 128, new Rgba(skin.Accent, 0.16f), 2f, true);
            for (int i = 0; i < entries.Count; i++)
            {
                Vector2 direction = Direction(i);
                canvas.Line(center + (direction * SpokeStart), center + (direction * SpokeEnd), new Rgba(skin.Accent, 0.3f), 4f, true);
                canvas.Circle(center + (direction * NodeRadius), 6f, new Rgba(skin.Accent, 0.36f), true, -1f, true);
            }

            const int steps = 20;
            Span<Vector2> sector = stackalloc Vector2[steps * 2];
            Span<Vector2> inner = stackalloc Vector2[steps];
            Span<Vector2> outer = stackalloc Vector2[steps];
            for (int i = 0; i < steps; i++)
            {
                float angle = shownAngle - SectorHalfAngle + (2f * SectorHalfAngle * i / (steps - 1));
                Vector2 direction = new(MathF.Cos(angle), MathF.Sin(angle));
                inner[i] = center + (direction * SectorInner);
                outer[i] = center + (direction * SectorOuter);
                sector[i] = inner[i];
                sector[(steps * 2) - 1 - i] = outer[i];
            }

            canvas.Polygon(sector, SurvivorSigil.Mix(skin.Fill, skin.Accent, 0.28f, 0.95f));
            canvas.Polyline(inner, skin.Accent, 3f, true);
            canvas.Polyline(outer, skin.Accent, 3f, true);
            Vector2 facing = new(MathF.Cos(shownAngle), MathF.Sin(shownAngle));
            canvas.Line(center + (facing * 392f), center + (facing * 462f), skin.Accent, 4f, true);
            SurvivorSigil.Hexagon(canvas, center + (facing * NodeRadius), 11f, skin.Accent);
            if ((uint)coinEntry < (uint)entries.Count && entries[coinEntry].Detail.Length > 0)
            {
                IUiText detail = details[coinEntry];
                float width = detail.Measure(detail.Text).X;
                SurvivorSigil.Coin(canvas, new Vector2(detail.Rect.Center.X - (width / 2f) - 14f, detail.Rect.Center.Y), 7f);
            }

            canvas.End();
        }

        private Vector2 Direction(int index)
        {
            float angle = Angle(index);
            return new Vector2(MathF.Cos(angle), MathF.Sin(angle));
        }

        private float Angle(int index) => (-MathF.PI / 2f) + (index * SurvivorMath.Tau / entries.Count);
    }
}
