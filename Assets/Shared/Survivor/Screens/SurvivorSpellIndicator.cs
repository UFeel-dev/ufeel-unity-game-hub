using System;
using System.Numerics;
using GameHub.Common;
using GameHub.Platform;

namespace GameHub.Survivor
{
    internal sealed class SurvivorSpellIndicator
    {
        private const float FlashDuration = 0.35f;
        private const float NameLeft = 40f;
        private const float CooldownWidth = 26f;
        private const int MinimumNameFontSize = 13;
        private const float NameFontSize = 18f;

        private readonly IUiNode root;
        private readonly IUiDrawing drawing;
        private readonly IUiText cooldownLabel;
        private readonly IUiText nameLabel;
        private readonly IUiText? evolvedLabel;
        private readonly SurvivorSpellDefinition definition;
        private readonly Func<SurvivorSpellDefinition, string> name;
        private readonly UiSkin skin;
        private readonly Rgba nameColor;
        private readonly Vector2 size;

        private int level;
        private float flash;
        private bool ready = true;
        private int shownSeconds = -1;
        private int shownCharge = -1;
        private float charge = 1f;

        public SurvivorSpellIndicator(
            ISurvivorUiBackend backend,
            IUiLayer layer,
            IUiNode parent,
            SurvivorSpellDefinition definition,
            Func<SurvivorSpellDefinition, string> name,
            bool isEvolution,
            float width,
            float height)
        {
            this.definition = definition;
            this.name = name;
            IsEvolution = isEvolution;
            skin = UiSkin.Current;
            size = new Vector2(width, height);
            nameColor = isEvolution ? SurvivorSigil.Gold : UiPalette.Text;
            root = layer.Group(new UiRect(Vector2.Zero, size), false, parent);
            drawing = layer.Drawing(new UiRect(Vector2.Zero, size), root);
            nameLabel = layer.Text(new UiRect(NameLeft, 0f, width - NameLeft - 8f, height - 4f), NameFontSize, true, TextAlign.Left, nameColor, root);
            if (isEvolution)
                evolvedLabel = layer.Text(new UiRect(NameLeft, 0f, width - NameLeft - CooldownWidth - 14f, height - 4f), 15f, false, TextAlign.Right, new Rgba(SurvivorSigil.Gold, 0.55f), root);

            cooldownLabel = layer.Text(new UiRect(width - CooldownWidth - 10f, 0f, CooldownWidth, height - 4f), UiType.Tiny, false, TextAlign.Right, UiPalette.TextDim, root);
            SetLevel(definition.StartsUnlocked ? 1 : 0);
            SetCooldown(0f, 1f);
        }

        public bool IsUnlocked => level > 0;

        public bool IsEvolution { get; }

        public int UnlockOrder { get; set; }

        public UiRect Rect
        {
            set => root.Rect = value;
        }

        public void SetLevel(int newLevel)
        {
            level = newLevel;
            flash = 0f;
            root.Visible = IsUnlocked;
            RefreshName();
            Draw();
        }

        public void RefreshName()
        {
            shownSeconds = -1;
            string text = name(definition);
            float available = size.X - NameLeft - CooldownWidth - 12f;
            nameLabel.Text = text;
            float fontSize = NameFontSize;
            nameLabel.FontSize = fontSize;
            while (fontSize > MinimumNameFontSize && nameLabel.Measure(text).X > available)
                nameLabel.FontSize = --fontSize;

            if (evolvedLabel == null)
                return;

            evolvedLabel.Text = definition.DisplayNameFor(HubServices.UFeel.SpeechLanguage);
            evolvedLabel.Visible = nameLabel.Measure(text).X + evolvedLabel.Measure(evolvedLabel.Text).X + 24f <= available;
        }

        public void Flash() => flash = FlashDuration;

        public void TickFlash(float deltaTime)
        {
            if (flash <= 0f)
                return;

            flash = MathF.Max(0f, flash - deltaTime);
            Draw();
        }

        public void SetCooldown(float remaining, float duration)
        {
            if (!IsUnlocked)
                return;

            float cooldown = Math.Clamp(remaining, 0f, duration);
            bool wasReady = ready;
            ready = cooldown <= 0f;
            int seconds = (int)MathF.Ceiling(cooldown);
            if (seconds != shownSeconds)
            {
                shownSeconds = seconds;
                cooldownLabel.Text = ready ? string.Empty : $"{seconds}s";
                nameLabel.Color = ready ? nameColor : new Rgba(nameColor.Lerp(UiPalette.TextDim, 0.6f), 0.8f);
            }

            charge = duration <= 0f ? 1f : 1f - (cooldown / duration);
            int step = (int)MathF.Round(charge * 100f);
            if (step == shownCharge && ready == wasReady)
                return;

            shownCharge = step;
            Draw();
        }

        private void Draw()
        {
            if (!IsUnlocked)
                return;

            Rgba color = definition.IconColor;
            UiRect chip = new(Vector2.Zero, size);
            Rgba fill = SurvivorSigil.Mix(skin.Fill, color, ready ? 0.12f : 0.02f, 0.93f);
            if (flash > 0f)
                fill = fill.Lerp(new Rgba(UiPalette.Danger, 0.9f), flash / FlashDuration);

            Rgba edge = IsEvolution ? SurvivorSigil.Gold : color;
            UiMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            SurvivorSigil.Chamfer(canvas, chip, 9f, fill, new Rgba(edge, ready ? 0.6f : 0.25f), 1.5f);
            if (IsEvolution)
                SurvivorSigil.Chamfer(canvas, chip.Grow(-4f), 7f, default, new Rgba(SurvivorSigil.Gold, 0.22f), 1f);

            float barWidth = (size.X - 18f) * charge;
            if (barWidth > 0f)
                canvas.Rect(new SurvivorRect(9f, size.Y - 7f, barWidth, 3f), new Rgba(color, ready ? 0.9f : 0.55f));

            SurvivorGlyphs.Draw(canvas, definition.Id, new Vector2(22f, (size.Y / 2f) - 2f), 11f, new Rgba(color, ready ? 1f : 0.45f), 2.4f);
            if (!IsEvolution)
            {
                for (int i = 0; i < level; i++)
                    SurvivorSigil.Hexagon(canvas, new Vector2(18f + (i * 10f), 0f), 3.6f, new Rgba(UiPalette.Text, 0.92f));
            }

            canvas.End();
        }
    }
}
