using System;
using System.Collections.Generic;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Maze
{
    public sealed class MazeHud
    {
        private const int MaxMarkers = 8;
        private const int MaxChips = 8;
        private const float IntroSeconds = 3f;
        private const float FadeSeconds = 0.4f;
        private const float NoticeSeconds = 3f;
        private const float CardShade = 0.55f;
        private const float DoorWidth = 26f;
        private const float DoorHeight = 36f;
        private const float ArrowSize = 9f;
        private const float NameGap = 16f;
        private const float ChipSquare = 16f;
        private const float ChipGap = 28f;

        private readonly IUiLayer layer;
        private readonly IUiDrawing drawing;
        private readonly IUiText notice;
        private readonly IUiText cardTitle;
        private readonly IUiText cardDetail;
        private readonly IUiText[] chipNames = new IUiText[MaxChips];
        private readonly IUiText[] markerNames = new IUiText[MaxMarkers];
        private readonly List<MazeEmotionChip> chips = new();
        private IReadOnlyList<MazeDoorView> doors = Array.Empty<MazeDoorView>();
        private Vector2 size;
        private float noticeTime = NoticeSeconds;
        private float cardTime;
        private bool cardHolds;

        public MazeHud(IUiLayers layers)
        {
            layer = layers.Layer("MazeHud", UiLayerOrder.Hud);
            drawing = layer.Drawing(default);
            for (int i = 0; i < MaxMarkers; i++)
                markerNames[i] = layer.Text(default, UiType.Small, true, TextAlign.Left, UiPalette.Text);

            notice = layer.Text(default, UiType.Body, false, TextAlign.Center, UiPalette.Text);
            cardTitle = layer.Text(default, UiType.Display, true, TextAlign.Center, UiPalette.Text);
            cardDetail = layer.Text(default, UiType.Body, false, TextAlign.Center, UiPalette.TextDim);
            for (int i = 0; i < MaxChips; i++)
                chipNames[i] = layer.Text(default, UiType.Small, false, TextAlign.Left, UiPalette.TextDim);

            IKeyBar keys = layer.KeyBar();
            keys.SetHints(new[] { new KeyHint("Level select", 0, HintKey.Of(KeyAction.LevelSelect)) });
            cardTime = IntroSeconds + FadeSeconds;
        }

        public void ShowIntro(string title, IReadOnlyList<MazeEmotionChip> emotions, string detail)
        {
            chips.Clear();
            chips.AddRange(emotions);
            cardTitle.Text = title;
            cardDetail.Text = detail;
            cardTime = 0f;
            cardHolds = false;
            Layout();
        }

        public void ShowResult(string title, string detail)
        {
            chips.Clear();
            cardTitle.Text = title;
            cardDetail.Text = detail;
            cardTime = 0f;
            cardHolds = true;
            doors = Array.Empty<MazeDoorView>();
            noticeTime = NoticeSeconds;
            Layout();
        }

        public void Notify(string message)
        {
            notice.Text = message;
            noticeTime = 0f;
        }

        public void SetDoors(IReadOnlyList<MazeDoorView> views)
        {
            doors = views;
        }

        public void Close() => layer.Close();

        public void Tick(float deltaTime)
        {
            if (layer.Size != size)
                Layout();

            noticeTime += deltaTime;
            cardTime += deltaTime;
            notice.Alpha = noticeTime < NoticeSeconds ? MathF.Min(1f, (NoticeSeconds - noticeTime) / FadeSeconds) : 0f;
            float card = CardAlpha();
            cardTitle.Alpha = card;
            cardDetail.Alpha = card;
            for (int i = 0; i < MaxChips; i++)
                chipNames[i].Alpha = card;

            Draw(card);
        }

        private float CardAlpha()
        {
            float fadeIn = MathF.Min(1f, cardTime / FadeSeconds);
            if (cardHolds)
                return fadeIn;

            return MathF.Min(fadeIn, Math.Clamp((IntroSeconds + FadeSeconds - cardTime) / FadeSeconds, 0f, 1f));
        }

        private void Layout()
        {
            size = layer.Size;
            drawing.Rect = new UiRect(Vector2.Zero, size);
            notice.Rect = new UiRect(0f, 72f, size.X, 40f);
            cardTitle.Rect = new UiRect(0f, (size.Y / 2f) - 90f, size.X, 96f);
            cardDetail.Rect = new UiRect(0f, (size.Y / 2f) + 10f, size.X, 40f);
            cardDetail.Visible = chips.Count == 0;

            float total = 0f;
            float[] widths = new float[Math.Min(chips.Count, MaxChips)];
            for (int i = 0; i < MaxChips; i++)
            {
                IUiText name = chipNames[i];
                name.Visible = i < widths.Length;
                if (!name.Visible)
                    continue;

                name.Text = chips[i].Name;
                name.Bold = chips[i].IsNew;
                name.Color = chips[i].IsNew ? UiPalette.Text : UiPalette.TextDim;
                widths[i] = ChipSquare + 8f + name.Measure(chips[i].Name).X;
                total += widths[i] + (i > 0 ? ChipGap : 0f);
            }

            float x = (size.X - total) / 2f;
            for (int i = 0; i < widths.Length; i++)
            {
                chipNames[i].Rect = new UiRect(x + ChipSquare + 8f, (size.Y / 2f) + 14f, widths[i], 32f);
                x += widths[i] + ChipGap;
            }
        }

        private void Draw(float card)
        {
            UiMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            if (card > 0f)
            {
                canvas.Rect(new UiRect(Vector2.Zero, size), new Rgba(UiPalette.Backdrop, CardShade * card));
                for (int i = 0; i < chips.Count && i < MaxChips; i++)
                {
                    UiRect name = chipNames[i].Rect;
                    UiRect square = new(name.X - ChipSquare - 8f, name.Y + ((name.Height - ChipSquare) / 2f), ChipSquare, ChipSquare);
                    canvas.Rect(square, new Rgba(chips[i].Color, card));
                }
            }

            List<(int Index, MazeEdge Edge, Vector2 Position)> placed = MazeDoorMarkers.Place(doors, size);
            for (int i = 0; i < MaxMarkers; i++)
            {
                IUiText name = markerNames[i];
                name.Visible = i < placed.Count && card < 1f;
                if (!name.Visible)
                    continue;

                (int index, MazeEdge edge, Vector2 position) = placed[i];
                MazeDoorView door = doors[index];
                DrawMarker(canvas, edge, position, door);
                name.Text = door.Name;
                name.Alpha = 1f - card;
                float width = name.Measure(door.Name).X + 4f;
                name.Align = edge switch
                {
                    MazeEdge.Right => TextAlign.Right,
                    MazeEdge.Left => TextAlign.Left,
                    _ => TextAlign.Center,
                };
                name.Rect = edge switch
                {
                    MazeEdge.Right => new UiRect(position.X - (DoorWidth / 2f) - NameGap - width, position.Y - 16f, width, 32f),
                    MazeEdge.Left => new UiRect(position.X + (DoorWidth / 2f) + NameGap, position.Y - 16f, width, 32f),
                    _ => new UiRect(position.X - (width / 2f), position.Y - (DoorHeight / 2f) - 40f, width, 32f),
                };
            }

            canvas.End();
        }

        private static void DrawMarker(UiMeshCanvas canvas, MazeEdge edge, Vector2 center, MazeDoorView door)
        {
            UiRect frame = new(center.X - (DoorWidth / 2f), center.Y - (DoorHeight / 2f), DoorWidth, DoorHeight);
            float fill = DoorHeight * Math.Clamp(door.Progress, 0f, 1f);
            if (fill > 0f)
                canvas.Rect(new UiRect(frame.X, frame.End.Y - fill, DoorWidth, fill), door.Color);

            canvas.Rect(frame, door.Color, false, 2.5f);
            Vector2 outward = edge switch
            {
                MazeEdge.Left => new Vector2(-1f, 0f),
                MazeEdge.Right => new Vector2(1f, 0f),
                _ => new Vector2(0f, 1f),
            };
            Vector2 lateral = new(-outward.Y, outward.X);
            float reach = edge == MazeEdge.Bottom ? DoorHeight / 2f : DoorWidth / 2f;
            Vector2 tipBase = center + (outward * (reach + 5f));
            Span<Vector2> arrow = stackalloc Vector2[]
            {
                tipBase + (outward * ArrowSize),
                tipBase + (lateral * ArrowSize * 0.8f),
                tipBase - (lateral * ArrowSize * 0.8f),
            };
            canvas.Polygon(arrow, door.Color);
        }
    }
}
