using System;
using System.Collections.Generic;
using System.Linq;
using GameHub.Common;
using GameHub.Platform;
using UFeel;

namespace GameHub.Survivor
{
    public sealed class SurvivorUpgradeScreen : ISurvivorUpgradeScreen
    {
        private const float MaximumPanelWidth = 1320f;
        private const float MaximumPanelHeight = 740f;
        private const float RepeatDelay = 0.35f;
        private const float RepeatInterval = 0.12f;
        private const float PipSize = 14f;
        private const float PipGap = 8f;
        private const float PipRowHeight = 28f;
        private static readonly Rgba UnselectedCard = new(0.045f, 0.055f, 0.065f);
        private static readonly Rgba SelectedCard = new(0.035f, 0.15f, 0.095f);
        private static readonly Rgba ButtonColor = new(0.1f, 0.15f, 0.13f);
        private static readonly Rgba EmptyPip = new(1f, 1f, 1f, 0.16f);

        private readonly IUiLayer layer;
        private readonly IUiBox statsOverlay;
        private readonly SurvivorStatsView statsView;
        private readonly IUiBox statsButton;
        private readonly IUiBox[] cards;
        private readonly IUiBox[] selectionAccents;
        private readonly IUiText[] phraseLabels;
        private readonly List<IUiIcon> newPips = new();
        private readonly IReadOnlyList<SurvivorUpgradeCard> choices;
        private readonly SurvivorSounds sounds;
        private float time;
        private int selectedIndex = -1;
        private int repeatDirection;
        private float repeatTimer;
        private bool debugKeySelection;

        public SurvivorUpgradeScreen(
            IUiLayers layers,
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
            layer = layers.Layer("SurvivorUpgradeMenu", UiLayerOrder.Screen);
            System.Numerics.Vector2 viewport = layer.Size;
            float panelWidth = MathF.Max(1f, MathF.Min(MaximumPanelWidth, viewport.X * 0.96f));
            float panelHeight = MathF.Max(1f, MathF.Min(MaximumPanelHeight, viewport.Y * 0.94f));
            float cardGap = MathF.Min(panelWidth * 0.025f, 32f);
            float panelPadding = MathF.Min(36f, panelWidth * 0.04f);
            float cardWidth = MathF.Max(1f, (panelWidth - (2f * panelPadding) - ((choices.Count - 1) * cardGap)) / choices.Count);
            float titleTop = MathF.Min(20f, panelHeight * 0.05f);
            float titleHeight = MathF.Min(48f, panelHeight * 0.2f);
            float instructionTop = titleTop + titleHeight + 12f;
            float instructionHeight = MathF.Min(32f, panelHeight * 0.14f);
            float cardTop = instructionTop + instructionHeight + 12f;
            float cardBottomPadding = MathF.Min(52f, panelHeight * 0.3f);
            float statsButtonHeight = MathF.Min(40f, cardBottomPadding * 0.7f);
            float statsButtonBottom = MathF.Min(12f, cardBottomPadding * 0.1f);
            float cardHeight = MathF.Max(1f, panelHeight - cardTop - cardBottomPadding);

            IUiBox panel = layer.Rounded(UiRect.Centered(viewport, new System.Numerics.Vector2(panelWidth, panelHeight)), UiPalette.Backdrop, 20f);

            IUiText title = layer.Text(new UiRect(24f, titleTop, MathF.Max(1f, panelWidth - 48f), titleHeight), UiType.Title, true, TextAlign.Center, UiPalette.Text, panel);
            title.Text = SurvivorLocalization.Text($"LEVEL {level}", $"NIV {level}");

            IUiText instruction = layer.Text(new UiRect(24f, instructionTop, MathF.Max(1f, panelWidth - 48f), instructionHeight), UiType.Small, false, TextAlign.Center, UiPalette.TextDim, panel);
            instruction.Text = SurvivorLocalization.Text($"SAY A NAME, THEN {choosePrompt}", $"DITES UN NOM, PUIS {choosePrompt}") + (shufflePrompt == null ? string.Empty : $" - {shufflePrompt}");

            float statsButtonWidth = MathF.Max(1f, MathF.Min(280f, panelWidth - 32f));
            statsButton = layer.Rounded(new UiRect((panelWidth - statsButtonWidth) / 2f, panelHeight - statsButtonBottom - statsButtonHeight, statsButtonWidth, statsButtonHeight), ButtonColor, 10f, panel);
            IUiText statsButtonLabel = layer.Text(new UiRect(8f, 8f, statsButtonWidth - 16f, statsButtonHeight - 16f), UiType.Tiny, true, TextAlign.Center, UiPalette.Accent, statsButton);
            statsButtonLabel.Text = "STATS";

            cards = new IUiBox[choices.Count];
            selectionAccents = new IUiBox[choices.Count];
            phraseLabels = new IUiText[choices.Count];
            float cardRowWidth = (choices.Count * cardWidth) + ((choices.Count - 1) * cardGap);
            float nameTop = MathF.Min(46f, cardHeight * 0.16f);
            float nameHeight = MathF.Min(72f, cardHeight * 0.22f);
            float pipTop = nameTop + nameHeight + 4f;
            float descriptionTop = pipTop + PipRowHeight + 8f;
            float phraseHeight = MathF.Min(56f, cardHeight * 0.24f);
            float phraseTop = MathF.Max(0f, cardHeight - phraseHeight - 8f);
            float descriptionHeight = MathF.Max(1f, phraseTop - descriptionTop - 8f);
            SpeechLanguage language = HubServices.UFeel.SpeechLanguage;
            for (int i = 0; i < choices.Count; i++)
            {
                SurvivorUpgradeDefinition definition = choices[i].Definition;
                float x = (i * (cardWidth + cardGap)) - (cardRowWidth / 2f) + (cardWidth / 2f);
                IUiBox card = layer.Rounded(new UiRect((panelWidth / 2f) + x - (cardWidth / 2f), cardTop, cardWidth, cardHeight), UnselectedCard, 14f, panel);
                cards[i] = card;

                selectionAccents[i] = layer.Solid(new UiRect(12f, 0f, MathF.Max(1f, cardWidth - 24f), 5f), UiPalette.Accent, card);
                selectionAccents[i].Visible = false;

                IUiText rarity = layer.Text(
                    new UiRect(14f, MathF.Min(12f, cardHeight * 0.04f), MathF.Max(1f, cardWidth - 28f), MathF.Min(24f, cardHeight * 0.12f)),
                    UiType.Tiny,
                    true,
                    TextAlign.Center,
                    SurvivorLocalization.RarityColor(definition.Rarity),
                    card);
                rarity.Text = SurvivorLocalization.RarityName(definition.Rarity);

                IUiText name = layer.Text(new UiRect(14f, nameTop, MathF.Max(1f, cardWidth - 28f), nameHeight), UiType.Heading, true, TextAlign.Center, UiPalette.Text, card);
                name.Wrap = true;
                name.Text = definition.DisplayNameFor(language);

                IUiText description = layer.Text(new UiRect(17f, descriptionTop, MathF.Max(1f, cardWidth - 34f), descriptionHeight), UiType.Small, false, TextAlign.Center, UiPalette.TextDim, card);
                description.Wrap = true;
                description.Text = definition.DescriptionFor(language);

                if (choices[i].SpellLevel > 0)
                    AddLevelPips(card, cardWidth, pipTop, choices[i].SpellLevel);

                phraseLabels[i] = layer.Text(new UiRect(14f, phraseTop, MathF.Max(1f, cardWidth - 28f), phraseHeight), UiType.Body, true, TextAlign.Center, UiPalette.Accent, card);
                phraseLabels[i].Wrap = true;
                string phrase = choices[i].Phrases[0];
                bool saysName = string.Equals(phrase, name.Text, StringComparison.OrdinalIgnoreCase);
                phraseLabels[i].Text = saysName ? string.Empty : SurvivorLocalization.Text("SAY", "DITES") + $" \"{phrase.ToUpperInvariant()}\"";
            }

            statsOverlay = layer.Rounded(new UiRect(16f, 16f, panelWidth - 32f, panelHeight - 32f - cardBottomPadding), UiPalette.Backdrop, 14f, panel);
            statsView = new SurvivorStatsView(layer, new UiRect(16f, 16f, panelWidth - 64f, panelHeight - 64f - cardBottomPadding), stats, statsOverlay);
            statsOverlay.Visible = false;
            RefreshCardSelection();
        }

        public int? Tick(float deltaTime)
        {
            IUiPointer mouse = layer.Mouse;
            mouse.Tick();
            time += deltaTime;
            foreach (IUiIcon pip in newPips)
                pip.Color = new Rgba(pip.Color, 0.55f + (0.45f * MathF.Sin(time * 6f)));

            if (!UiFocus.IsFree)
                return null;

            if (mouse.Pressed && mouse.IsOver(statsButton))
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
                debugKeySelection = !debugKeySelection;

            if (debugKeySelection)
                UpdateKeyboardSelection(deltaTime);
            else
                UpdatePointerSelection(mouse);

            RefreshCardSelection();
            return debugKeySelection && MenuKeys.Confirm() ? ConfirmSelection() : null;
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
                selectedIndex = best;
                HubServices.Sounds.Play(SoundCue.MenuMove);
                RefreshCardSelection();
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

        private void AddLevelPips(IUiNode card, float cardWidth, float top, int level)
        {
            const int count = SurvivorSpellController.MaximumSpellLevel;
            const float rowWidth = (count * PipSize) + ((count - 1) * PipGap);
            for (int i = 0; i < count; i++)
            {
                Rgba color = i < level ? UiPalette.Accent : EmptyPip;
                if (i == level)
                    color = UiPalette.Warning;

                IUiIcon pip = layer.Icon(new UiRect((cardWidth / 2f) - (rowWidth / 2f) + (i * (PipSize + PipGap)), top + ((PipRowHeight - PipSize) / 2f), PipSize, PipSize), UiIcon.Circle, color, card);
                if (i == level)
                    newPips.Add(pip);
            }
        }

        private void UpdatePointerSelection(IUiPointer mouse)
        {
            if (!mouse.Moved)
                return;

            for (int i = 0; i < cards.Length; i++)
            {
                if (mouse.IsOver(cards[i]))
                {
                    selectedIndex = i;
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
            selectedIndex = (current + direction + choices.Count) % choices.Count;
        }

        private void RefreshCardSelection()
        {
            for (int i = 0; i < cards.Length; i++)
            {
                bool selected = i == selectedIndex;
                cards[i].Color = selected ? SelectedCard : UnselectedCard;
                selectionAccents[i].Visible = selected;
                phraseLabels[i].Color = selected ? UiPalette.Accent : UiPalette.TextDim;
            }
        }
    }
}
