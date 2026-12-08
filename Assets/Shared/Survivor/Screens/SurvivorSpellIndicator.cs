using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    internal sealed class SurvivorSpellIndicator
    {
        private const float ChargeHeight = 4f;
        private const float PipSize = 5f;
        private const float FlashDuration = 0.35f;
        private const int MinimumNameFontSize = 11;

        private readonly IUiBox panel;
        private readonly IUiText cooldownLabel;
        private readonly IUiText nameLabel;
        private readonly IUiIcon icon;
        private readonly IUiBox charge;
        private readonly IUiIcon[] pips;
        private readonly SurvivorSpellDefinition definition;
        private readonly Func<SurvivorSpellDefinition, string> name;
        private readonly Rgba panelColor;
        private readonly float nameWidth;
        private readonly UiRect chargeRect;

        private int level;
        private float flash;
        private int shownSeconds = -1;
        private int shownChargeWidth = -1;

        public SurvivorSpellIndicator(
            IUiLayer layer,
            IUiNode parent,
            SurvivorSpellDefinition definition,
            Func<SurvivorSpellDefinition, string> name,
            bool isEvolution,
            float width,
            float height,
            Rgba panelColor,
            Rgba legendary)
        {
            this.definition = definition;
            this.name = name;
            this.panelColor = panelColor;
            IsEvolution = isEvolution;
            nameWidth = width - 24f;
            Vector2 size = new(width, height);
            panel = layer.Rounded(new UiRect(Vector2.Zero, size), panelColor, 10f, parent);
            if (isEvolution)
                layer.Solid(new UiRect(10f, 0f, width - 20f, 2f), legendary, panel);

            Rgba color = definition.IconColor;
            icon = layer.Icon(SurvivorHud.Place(size, Vector2.Zero, Vector2.Zero, new Vector2(8f, 9f), new Vector2(10f, 10f)), UiIcon.Circle, color, panel);
            nameLabel = layer.Text(SurvivorHud.Place(size, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(6f, 3f), new Vector2(nameWidth, 22f)), UiType.Tiny, true, TextAlign.Center, isEvolution ? legendary : UiPalette.Text, panel);
            layer.Solid(SurvivorHud.Place(size, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 29f), new Vector2(nameWidth + 4f, ChargeHeight)), UiPalette.Line, panel);
            chargeRect = SurvivorHud.Place(size, new Vector2(0.5f, 0f), Vector2.Zero, new Vector2(-(nameWidth + 4f) / 2f, 29f), new Vector2(nameWidth + 4f, ChargeHeight));
            charge = layer.Solid(chargeRect, color, panel);

            UiRect cooldownRect = isEvolution
                ? SurvivorHud.Place(size, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -3f), new Vector2(nameWidth + 8f, 20f))
                : SurvivorHud.Place(size, Vector2.One, Vector2.One, new Vector2(-8f, -3f), new Vector2(nameWidth * 0.55f, 20f));
            cooldownLabel = layer.Text(cooldownRect, UiType.Tiny, true, isEvolution ? TextAlign.Center : TextAlign.Right, UiPalette.Accent, panel);

            pips = new IUiIcon[isEvolution ? 0 : SurvivorSpellController.MaximumSpellLevel];
            for (int i = 0; i < pips.Length; i++)
                pips[i] = layer.Icon(SurvivorHud.Place(size, Vector2.Zero, Vector2.Zero, new Vector2(8f + (i * (PipSize + 2f)), 40f), new Vector2(PipSize, PipSize)), UiIcon.Circle, color, panel);

            SetLevel(definition.StartsUnlocked ? 1 : 0);
            SetCooldown(0f, 1f);
        }

        public bool IsUnlocked => level > 0;

        public bool IsEvolution { get; }

        public int UnlockOrder { get; set; }

        public UiRect Rect
        {
            set => panel.Rect = value;
        }

        public void SetLevel(int newLevel)
        {
            level = newLevel;
            flash = 0f;
            panel.Color = panelColor;
            panel.Visible = IsUnlocked;
            for (int i = 0; i < pips.Length; i++)
                pips[i].Color = i < level ? definition.IconColor : new Rgba(UiPalette.TextFaint, 0.5f);

            RefreshName();
        }

        public void RefreshName()
        {
            shownSeconds = -1;
            string text = name(definition);
            nameLabel.Text = text;
            float size = UiType.Tiny;
            nameLabel.FontSize = size;
            while (size > MinimumNameFontSize && nameLabel.Measure(text).X > nameWidth)
                nameLabel.FontSize = --size;

            nameLabel.Wrap = nameLabel.Measure(text).X > nameWidth;
        }

        public void Flash() => flash = FlashDuration;

        public void TickFlash(float deltaTime)
        {
            if (flash <= 0f)
                return;

            flash = MathF.Max(0f, flash - deltaTime);
            panel.Color = panelColor.Lerp(new Rgba(UiPalette.Danger, 0.9f), flash / FlashDuration);
        }

        public void SetCooldown(float remaining, float duration)
        {
            if (!IsUnlocked)
                return;

            float cooldown = Math.Clamp(remaining, 0f, duration);
            bool ready = cooldown <= 0f;
            int seconds = (int)MathF.Ceiling(cooldown);
            if (seconds != shownSeconds)
            {
                shownSeconds = seconds;
                cooldownLabel.Text = ready ? SurvivorLocalization.Text("READY", "PRÊT") : $"{seconds}s";
                cooldownLabel.Color = ready ? UiPalette.Accent : UiPalette.TextDim;
                icon.Color = ready ? definition.IconColor : UiPalette.TextFaint;
            }

            float chargeProgress = duration <= 0f ? 1f : 1f - (cooldown / duration);
            int chargeWidth = (int)MathF.Round((nameWidth + 4f) * chargeProgress);
            if (chargeWidth == shownChargeWidth)
                return;

            shownChargeWidth = chargeWidth;
            charge.Rect = new UiRect(chargeRect.X, chargeRect.Y, chargeWidth, ChargeHeight);
        }
    }
}
