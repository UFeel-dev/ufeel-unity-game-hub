using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Survivor
{
    public sealed class SurvivorResultsScreen : ISurvivorScreen
    {
        private const int ConfirmAction = 1;
        private const float Width = 1600f;
        private const float MinHeight = 780f;
        private const float MaxHeight = 920f;
        private const float RowFont = 21f;
        private const float Inset = 50f;
        private const float SummaryWidth = 560f;
        private const float SpellsLeft = 650f;
        private const float SpellsWidth = 570f;
        private const float EnemiesLeft = 1280f;
        private const float EnemiesWidth = 270f;
        private const float RowsTop = 116f;
        private const float MaxRowHeight = 40f;
        private const float ButtonWidth = 230f;
        private const float ButtonHeight = 58f;
        private const float ButtonGap = 24f;

        private readonly IUiLayer layer;
        private readonly ISurvivorDrawing drawing;
        private readonly IKeyBar keyBar;
        private readonly UiSkin skin;
        private readonly SurvivorRunResult result;
        private readonly UiRect frame;
        private readonly IUiText[] labels;
        private readonly IUiNode[] buttons;
        private readonly UiRect[] buttonRects;
        private readonly SurvivorFigures figures;
        private readonly IUiText? best;
        private readonly IUiText essence;
        private readonly float rowHeight;
        private readonly float rowFont;
        private readonly float height;
        private int selected;
        private bool pointerReady;

        public SurvivorResultsScreen(ISurvivorUiBackend backend, SurvivorRunResult result)
        {
            this.result = result;
            skin = UiSkin.Current;
            layer = backend.Layer("SurvivorResults", UiLayerOrder.Screen);
            Vector2 viewport = layer.Size;
            layer.Scrim(0.6f).Show(true);
            int rowCount = Math.Max(result.Spells.Count, Math.Min(result.Enemies.Count, 16));
            height = Math.Clamp(RowsTop + Inset + (rowCount * 28f), MinHeight, MaxHeight);
            frame = UiRect.Centered(viewport, new Vector2(Width, height));
            drawing = backend.Drawing(layer, new UiRect(Vector2.Zero, viewport));
            float x = frame.X + Inset;
            float y = frame.Y;

            (string heading, Rgba tint) = result.Outcome switch
            {
                SurvivorRunOutcome.Victory => (SurvivorLocalization.Text("Victory", "Victoire"), skin.Accent),
                SurvivorRunOutcome.Defeat => (SurvivorLocalization.Text("Defeat", "Défaite"), UiPalette.Danger),
                _ => (SurvivorLocalization.Text("Run over", "Fin de partie"), UiPalette.Warning),
            };
            Text(new UiRect(x, y + 50f, SummaryWidth, 56f), 44f, true, TextAlign.Center, tint, heading);
            Text(new UiRect(x, y + 106f, SummaryWidth, 30f), 22f, false, TextAlign.Center, skin.InkDim, result.Stage);
            Text(new UiRect(x, y + 176f, SummaryWidth, 130f), 112f, true, TextAlign.Center, skin.Ink, Number(result.Score));
            if (result.IsNewBest)
                best = Text(new UiRect(x, y + 306f, SummaryWidth, 32f), 24f, true, TextAlign.Center, SurvivorSigil.Gold, SurvivorLocalization.Text("New best", "Nouveau record"));

            figures = new SurvivorFigures(
                layer,
                new[]
                {
                    (SurvivorLocalization.Time(result.Seconds), string.Empty),
                    (Number(result.Kills), SurvivorLocalization.Text("kills", "éliminations")),
                    (Number(result.Level), SurvivorLocalization.Text("levels", "niveaux")),
                },
                30f,
                skin.Ink,
                skin.InkDim);
            figures.Place(x + ((SummaryWidth - figures.Width) / 2f), y + 368f);
            essence = Text(new UiRect(x, y + 456f, SummaryWidth, 40f), 30f, true, TextAlign.Center, SurvivorSigil.Gold, $"+{Number(result.Essence)} essence");

            string[] names = { SurvivorLocalization.Text("Retry", "Recommencer"), "Menu" };
            labels = new IUiText[names.Length];
            buttons = new IUiNode[names.Length];
            buttonRects = new UiRect[names.Length];
            float left = x + ((SummaryWidth - ((names.Length * ButtonWidth) + ((names.Length - 1) * ButtonGap))) / 2f);
            for (int i = 0; i < names.Length; i++)
            {
                buttonRects[i] = new UiRect(left + (i * (ButtonWidth + ButtonGap)), y + height - Inset - ButtonHeight, ButtonWidth, ButtonHeight);
                labels[i] = Text(buttonRects[i], 30f, true, TextAlign.Center, skin.InkDim, names[i]);
                buttons[i] = layer.Group(buttonRects[i]);
            }

            float rowsHeight = height - RowsTop - Inset;
            rowHeight = MathF.Min(MaxRowHeight, rowsHeight / Math.Max(1, rowCount));
            rowFont = Math.Clamp(rowHeight * 0.8f, 16f, RowFont);
            Text(new UiRect(frame.X + SpellsLeft, y + 50f, SpellsWidth, 36f), 26f, true, TextAlign.Left, skin.Ink, SurvivorLocalization.Text("Spells", "Sorts"));
            const float listTop = RowsTop - SurvivorSpellList.CaptionHeight;
            _ = new SurvivorSpellList(backend, layer, new UiRect(frame.X + SpellsLeft, y + listTop, SpellsWidth, height - listTop - Inset), result.Spells, rowCount);
            AddEnemies(frame.X + EnemiesLeft, y, (int)(rowsHeight / rowHeight));

            keyBar = layer.KeyBar();
            keyBar.SetHints(new[]
            {
                new KeyHint(SurvivorLocalization.Text("Select", "Sélectionner"), 0, KeyHint.Left, KeyHint.Right),
                new KeyHint(SurvivorLocalization.Text("Confirm", "Valider"), ConfirmAction, HintKey.Confirm),
            });
            Select(SurvivorResultsChoice.Retry, false);
        }

        public int? Tick(float deltaTime)
        {
            IUiPointer mouse = layer.Mouse;
            mouse.Tick();
            bool ready = pointerReady;
            pointerReady = true;
            if (!UiFocus.IsFree)
                return null;

            for (int i = 0; i < buttons.Length; i++)
            {
                if (!mouse.IsOver(buttons[i]))
                    continue;

                if (mouse.Moved && ready && selected != i)
                    Select(i, true);

                if (mouse.Pressed)
                    return Choose(i);
            }

            if (MenuKeys.Left(false))
                Select((selected + buttons.Length - 1) % buttons.Length, true);
            else if (MenuKeys.Right(false))
                Select((selected + 1) % buttons.Length, true);

            if (keyBar.Clicked(mouse) == ConfirmAction || MenuKeys.Confirm())
                return Choose(selected);

            return MenuKeys.Back() ? Choose(SurvivorResultsChoice.Menu) : null;
        }

        public void Close() => layer.Close();

        private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

        private static int Choose(int index)
        {
            HubServices.Sounds.Play(SoundCue.MenuConfirm);
            return index;
        }

        private IUiText Text(UiRect rect, float size, bool bold, TextAlign align, Rgba color, string text)
        {
            IUiText label = layer.Text(rect, size, bold, align, color);
            label.Text = text;
            return label;
        }

        private void AddEnemies(float x, float y, int rows)
        {
            Text(new UiRect(x, y + 50f, EnemiesWidth, 36f), 26f, true, TextAlign.Left, skin.Ink, SurvivorLocalization.Text("Enemies", "Ennemis"));
            Text(new UiRect(x, y + 80f, EnemiesWidth, 26f), UiType.Tiny, false, TextAlign.Right, UiPalette.TextFaint, SurvivorLocalization.Text("kills", "élim."));
            IReadOnlyList<SurvivorEnemyTally> enemies = result.Enemies;
            for (int i = 0; i < Math.Min(rows, enemies.Count); i++)
            {
                SurvivorEnemyTally enemy = enemies[i];
                bool boss = enemy.Tier == SurvivorEnemyTier.Boss;
                float top = y + RowsTop + (i * rowHeight);
                Text(new UiRect(x, top, EnemiesWidth - 70f, rowHeight), rowFont, boss, TextAlign.Left, boss ? UiPalette.Danger : skin.InkDim, enemy.Name);
                Text(new UiRect(x + EnemiesWidth - 70f, top, 70f, rowHeight), rowFont, true, TextAlign.Right, skin.Ink, Number(enemy.Kills));
            }

            if (enemies.Count == 0)
                Text(new UiRect(x, y + RowsTop, EnemiesWidth, MaxRowHeight), RowFont, false, TextAlign.Left, UiPalette.TextFaint, "-");
        }

        private void Select(int index, bool sound)
        {
            if (sound && index != selected)
                HubServices.Sounds.Play(SoundCue.MenuMove);

            selected = index;
            for (int i = 0; i < labels.Length; i++)
                labels[i].Color = i == selected ? skin.Ink : skin.InkDim;

            Draw();
        }

        private void Draw()
        {
            SurvivorMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            SurvivorSigil.Panel(canvas, frame, skin);
            float middle = frame.X + Inset + (SummaryWidth / 2f);
            float rule = frame.Y + 152f;
            Rgba faintLine = new(skin.Accent, 0.3f);
            canvas.Line(new Vector2(frame.X + Inset + 40f, rule), new Vector2(middle - 14f, rule), faintLine, 1f, true);
            canvas.Line(new Vector2(middle + 14f, rule), new Vector2(frame.X + Inset + SummaryWidth - 40f, rule), faintLine, 1f, true);
            SurvivorSigil.Hexagon(canvas, new Vector2(middle, rule), 6f, skin.Accent);
            if (best != null)
                SurvivorSigil.Coin(canvas, new Vector2(middle - (best.Measure(best.Text).X / 2f) - 16f, best.Rect.Center.Y), 7f);

            SurvivorSigil.Coin(canvas, new Vector2(middle - (essence.Measure(essence.Text).X / 2f) - 18f, essence.Rect.Center.Y), 9f);

            Rgba column = new(skin.Accent, 0.16f);
            foreach (float left in new[] { SpellsLeft - 40f, EnemiesLeft - 30f })
                canvas.Line(new Vector2(frame.X + left, frame.Y + 50f), new Vector2(frame.X + left, frame.Y + height - 50f), column, 1f, true);

            for (int i = 0; i < buttonRects.Length; i++)
            {
                if (i == selected)
                    SurvivorSigil.Band(canvas, buttonRects[i], skin);
                else
                    SurvivorSigil.Chamfer(canvas, buttonRects[i], 12f, default, new Rgba(skin.Accent, 0.35f), 1.5f);
            }

            canvas.End();
        }
    }
}
