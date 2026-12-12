using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;
using UFeel;

namespace GameHub.Survivor
{
    public sealed class SurvivorUpgradeScreen : ISurvivorUpgradeScreen
    {
        private const int StatsAction = 1;
        private const float RepeatDelay = 0.35f;
        private const float RepeatInterval = 0.12f;
        private const float Radius = 96f;
        private const float SelectedRadius = 108f;
        private const float Spacing = 400f;
        private const float ArcTop = 340f;
        private const float ArcDrop = 70f;
        private const float TextWidth = 360f;
        private const float SweepSeconds = 0.3f;

        private readonly IUiLayer layer;
        private readonly ISurvivorDrawing drawing;
        private readonly IUiBox statsOverlay;
        private readonly SurvivorStatsView statsView;
        private readonly IKeyBar keyBar;
        private readonly UiSkin skin;
        private readonly IReadOnlyList<SurvivorUpgradeCard> choices;
        private readonly SurvivorSounds sounds;
        private readonly Vector2[] spots;
        private readonly string[] glyphs;
        private readonly Rgba[] glyphColors;
        private readonly Rgba[] rarityColors;
        private readonly bool[] hasPips;
        private readonly float[] pipRows;
        private readonly IUiText[] names;
        private readonly IUiText[] phrases;
        private readonly IUiText[] descriptions;
        private readonly IUiNode[] hits;
        private int selectedIndex = -1;
        private int repeatDirection;
        private float repeatTimer;
        private float sweep = 1f;
        private bool keySelection;
        private bool dirty = true;
        private bool pointerReady;

        public SurvivorUpgradeScreen(
            ISurvivorUiBackend backend,
            SurvivorSounds sounds,
            IReadOnlyList<SurvivorUpgradeCard> choices,
            int level,
            string choosePrompt,
            SurvivorStatsSnapshot stats,
            string? shufflePrompt = null)
        {
            if (choices.Count == 0)
                throw new ArgumentException("At least one upgrade choice is required.", nameof(choices));

            this.choices = choices;
            this.sounds = sounds;
            skin = UiSkin.Current;
            layer = backend.Layer("SurvivorUpgradeMenu", UiLayerOrder.Screen);
            Vector2 viewport = layer.Size;
            SpeechLanguage language = HubServices.UFeel.SpeechLanguage;
            layer.Scrim(0.74f).Show(true);
            drawing = backend.Drawing(layer, new UiRect(Vector2.Zero, viewport));

            float middle = viewport.X / 2f;
            IUiText title = layer.Text(new UiRect(middle - 400f, 96f, 800f, 72f), 60f, true, TextAlign.Center, skin.Ink);
            title.Text = SurvivorLocalization.Text($"Level {level}", $"Niveau {level}");
            IUiText instruction = layer.Text(new UiRect(middle - 400f, 168f, 800f, 32f), 24f, false, TextAlign.Center, skin.InkDim);
            instruction.Text = SurvivorLocalization.Text($"Say a name, then {choosePrompt}", $"Dites un nom, puis {choosePrompt}");

            int count = choices.Count;
            float spacing = MathF.Min(Spacing, (viewport.X - 240f) / count);
            spots = new Vector2[count];
            glyphs = new string[count];
            glyphColors = new Rgba[count];
            rarityColors = new Rgba[count];
            hasPips = new bool[count];
            pipRows = new float[count];
            names = new IUiText[count];
            phrases = new IUiText[count];
            descriptions = new IUiText[count];
            hits = new IUiNode[count];
            for (int i = 0; i < count; i++)
            {
                SurvivorUpgradeCard card = choices[i];
                SurvivorUpgradeDefinition definition = card.Definition;
                float offset = i - ((count - 1) / 2f);
                Vector2 spot = new(middle + (offset * spacing), ArcTop + (ArcDrop * offset * offset));
                spots[i] = spot;
                string? spellId = definition.Effect?.SpellId;
                glyphs[i] = spellId ?? definition.Id;
                glyphColors[i] = spellId != null ? SurvivorGlyphs.Color(spellId) : skin.Ink;
                rarityColors[i] = SurvivorLocalization.RarityColor(definition.Rarity);
                hasPips[i] = card.SpellLevel > 0 || definition.Effect is SurvivorUnlockSpellUpgradeEffect;

                IUiText rarity = layer.Text(new UiRect(spot.X - 90f, spot.Y + 30f, 180f, 26f), 19f, true, TextAlign.Center, rarityColors[i]);
                rarity.Text = SurvivorLocalization.RarityName(definition.Rarity);

                float y = spot.Y + SelectedRadius + 24f;
                names[i] = layer.Text(new UiRect(spot.X - (TextWidth / 2f), y, TextWidth, 52f), 34f, true, TextAlign.Center, skin.InkDim);
                names[i].Text = definition.DisplayNameFor(language);
                y += 52f;

                string phrase = card.Phrases[0];
                phrases[i] = layer.Text(new UiRect(spot.X - (TextWidth / 2f), y, TextWidth, 30f), 22f, false, TextAlign.Center, skin.InkDim);
                if (!string.Equals(phrase, names[i].Text, StringComparison.OrdinalIgnoreCase))
                {
                    phrases[i].Text = $"\"{phrase}\"";
                    y += 32f;
                }

                if (hasPips[i])
                {
                    pipRows[i] = y + 16f;
                    y += 38f;
                }

                string description = definition.DescriptionFor(language);
                bool figures = description.Length > 0 && (description[0] == '+' || description[0] == '-');
                descriptions[i] = layer.Text(new UiRect(spot.X - (TextWidth / 2f), y + 6f, TextWidth, 120f), figures ? 25f : 22f, figures, TextAlign.Top, skin.InkDim);
                descriptions[i].Wrap = true;
                descriptions[i].Text = description;

                float top = spot.Y - SelectedRadius;
                hits[i] = layer.Group(new UiRect(spot.X - (spacing / 2f), top, spacing, y + 120f - top));
            }

            keyBar = layer.KeyBar();
            List<KeyHint> hints = new();
            if (shufflePrompt != null)
                hints.Add(new KeyHint(shufflePrompt, 0, "R"));

            hints.Add(new KeyHint(SurvivorLocalization.Text("Keys", "Touches"), 0, "Tab"));
            hints.Add(new KeyHint(SurvivorLocalization.Text("Stats", "Stats"), StatsAction));
            keyBar.SetHints(hints);

            UiRect statsFrame = UiRect.Centered(viewport, new Vector2(MathF.Min(1320f, viewport.X - 80f), MathF.Min(stats.Spells.Count > 16 ? 900f : 720f, viewport.Y - 120f)));
            statsOverlay = layer.Solid(statsFrame, new Rgba(skin.Fill, 0.97f));
            statsView = new SurvivorStatsView(backend, layer, new UiRect(24f, 24f, statsFrame.Width - 48f, statsFrame.Height - 48f), stats, statsOverlay);
            statsOverlay.Visible = false;
            Refresh();
        }

        public int? Tick(float deltaTime)
        {
            IUiPointer mouse = layer.Mouse;
            mouse.Tick();
            if (sweep < 1f)
            {
                sweep = MathF.Min(1f, sweep + (deltaTime / SweepSeconds));
                dirty = true;
            }

            if (dirty)
                Draw();

            if (!UiFocus.IsFree)
                return null;

            if (keyBar.Clicked(mouse) == StatsAction)
            {
                statsOverlay.Visible = !statsOverlay.Visible;
                HubServices.Sounds.Play(statsOverlay.Visible ? SoundCue.MenuConfirm : SoundCue.MenuBack);
                return null;
            }

            if (statsOverlay.Visible)
            {
                statsView.Tick(deltaTime, mouse);
                if (MenuKeys.Back())
                {
                    statsOverlay.Visible = false;
                    HubServices.Sounds.Play(SoundCue.MenuBack);
                }

                return null;
            }

            if (HubServices.Keys.Down(MenuKey.Tab))
                keySelection = !keySelection;

            if (keySelection)
                UpdateKeyboardSelection(deltaTime);
            else
                UpdatePointerSelection(mouse);

            return keySelection && MenuKeys.Confirm() ? ConfirmSelection() : null;
        }

        public int? ConfirmSelection()
        {
            if (selectedIndex < 0 || statsOverlay.Visible)
                return null;

            sounds.Play(SurvivorSound.UpgradePick);
            return selectedIndex;
        }

        public void Close() => layer.Close();

        public int? HandleVoice(IReadOnlyList<string> commandIds, string chooseId)
        {
            if (statsOverlay.Visible)
                return null;

            int best = -1;
            foreach (string commandId in commandIds)
            {
                int index = FindChoice(commandId);
                if (index >= 0)
                    best = index;
            }

            if (best >= 0 && best != selectedIndex)
            {
                Select(best);
                HubServices.Sounds.Play(SoundCue.MenuMove);
            }

            return commandIds.Contains(chooseId) ? ConfirmSelection() : null;
        }

        private int FindChoice(string commandId)
        {
            for (int i = 0; i < choices.Count; i++)
            {
                if (choices[i].VoiceId == commandId)
                    return i;
            }

            return -1;
        }

        private void Select(int index)
        {
            if (index == selectedIndex)
                return;

            selectedIndex = index;
            sweep = 0f;
            Refresh();
        }

        private void UpdatePointerSelection(IUiPointer mouse)
        {
            bool ready = pointerReady;
            pointerReady = true;
            if (!mouse.Moved || !ready)
                return;

            for (int i = 0; i < hits.Length; i++)
            {
                if (mouse.IsOver(hits[i]))
                {
                    Select(i);
                    return;
                }
            }
        }

        private void UpdateKeyboardSelection(float deltaTime)
        {
            int direction = (MenuKeys.Right(true) ? 1 : 0) - (MenuKeys.Left(true) ? 1 : 0);
            if (direction == 0)
            {
                repeatDirection = 0;
                return;
            }

            if (direction != repeatDirection)
            {
                repeatDirection = direction;
                repeatTimer = RepeatDelay;
                MoveSelection(direction);
                return;
            }

            repeatTimer -= deltaTime;
            if (repeatTimer <= 0f)
            {
                repeatTimer = RepeatInterval;
                MoveSelection(direction);
            }
        }

        private void MoveSelection(int direction)
        {
            int start = direction > 0 ? -1 : 0;
            int current = selectedIndex < 0 ? start : selectedIndex;
            Select((current + direction + choices.Count) % choices.Count);
        }

        private void Refresh()
        {
            for (int i = 0; i < names.Length; i++)
            {
                bool selected = i == selectedIndex;
                names[i].FontSize = selected ? 42f : 34f;
                names[i].Color = selected ? skin.Ink : new Rgba(skin.Ink, 0.86f);
                descriptions[i].Color = selected ? skin.Ink : new Rgba(skin.Ink, 0.8f);
                phrases[i].Color = selected ? skin.Accent : skin.InkDim;
            }

            dirty = true;
        }

        private void Draw()
        {
            dirty = false;
            SurvivorMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            for (int i = 0; i < spots.Length; i++)
            {
                bool selected = i == selectedIndex;
                Vector2 spot = spots[i];
                SurvivorSigil.Medallion(canvas, spot, selected ? SelectedRadius : Radius, rarityColors[i], skin.Fill, selected);
                SurvivorGlyphs.Draw(canvas, glyphs[i], spot - new Vector2(0f, 14f), 32f, glyphColors[i], 5f);
                if (hasPips[i])
                {
                    const int total = SurvivorSpellController.MaximumSpellLevel;
                    SurvivorSigil.Pips(canvas, new Vector2(spot.X - (SurvivorSigil.PipsWidth(total) / 2f), pipRows[i]), choices[i].SpellLevel, total, true);
                }

                if (!selected)
                    continue;

                IUiText name = names[i];
                float width = name.Measure(name.Text).X;
                float left = spot.X - (width / 2f);
                float underline = name.Rect.Y + name.Rect.Height + 2f;
                float eased = 1f - ((1f - sweep) * (1f - sweep));
                canvas.Line(new Vector2(left, underline), new Vector2(left + (width * eased), underline), skin.Accent, 3f, true);
            }

            canvas.End();
        }
    }
}
