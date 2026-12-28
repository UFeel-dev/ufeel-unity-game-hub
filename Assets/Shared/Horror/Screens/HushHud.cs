using System;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Horror
{
    public sealed class HushHud
    {
        private const float FlashFade = 1.2f;
        private const float FlashPeak = 0.85f;
        private const float FusesTop = 44f;
        private const float FuseWidth = 50f;
        private const float FuseHeight = 16f;
        private const float CapWidth = 9f;
        private const float FuseGap = 22f;
        private const float ObjectiveTop = 72f;
        private const float PromptBottom = 150f;
        private const float LineHeight = 40f;
        private const float CapPadding = 14f;
        private const float CapHeight = 36f;
        private const float PartGap = 12f;
        private const float HintGap = 36f;

        private static readonly Rgba Metal = new(0.62f, 0.58f, 0.52f);

        private readonly UiSkin skin = UiSkin.Hush;
        private readonly IUiLayer layer;
        private readonly IUiBox flash;
        private readonly IUiNode fuses;
        private readonly IUiBox[] fuseBodies = new IUiBox[HorrorSession.FuseCount];
        private readonly IUiBox[] fuseCaps = new IUiBox[HorrorSession.FuseCount * 2];
        private readonly IUiText objective;
        private readonly IUiText hint;
        private readonly IUiBox keyEdge;
        private readonly IUiBox keyFill;
        private readonly IUiText keyLabel;
        private readonly IUiText verb;
        private Vector2 laidOut;
        private HushPrompt? shownPrompt;
        private string shownKey = string.Empty;
        private int shownFuses = -1;
        private float flashLevel;

        public HushHud(IUiLayers layers)
        {
            layer = layers.Layer("HushHud", UiLayerOrder.Hud);
            flash = layer.Solid(default, new Rgba(UiPalette.Danger, 0f));
            const float rowWidth = (HorrorSession.FuseCount * FuseWidth) + ((HorrorSession.FuseCount - 1) * FuseGap);
            fuses = layer.Group(new UiRect(0f, 0f, rowWidth, FuseHeight + 4f));
            for (int i = 0; i < HorrorSession.FuseCount; i++)
            {
                float x = i * (FuseWidth + FuseGap);
                fuseBodies[i] = layer.Rounded(new UiRect(x + CapWidth - 2f, 2f, FuseWidth - (2f * CapWidth) + 4f, FuseHeight), skin.Accent, FuseHeight / 2f, fuses);
                fuseCaps[2 * i] = layer.Rounded(new UiRect(x, 0f, CapWidth, FuseHeight + 4f), Metal, 2f, fuses);
                fuseCaps[(2 * i) + 1] = layer.Rounded(new UiRect(x + FuseWidth - CapWidth, 0f, CapWidth, FuseHeight + 4f), Metal, 2f, fuses);
            }

            objective = layer.Text(default, 24f, false, TextAlign.Center, skin.InkDim);
            hint = layer.Text(default, 24f, false, TextAlign.Left, skin.InkDim);
            keyEdge = layer.Rounded(default, new Rgba(skin.Accent, 0.55f), 7f);
            keyFill = layer.Rounded(default, new Rgba(skin.Fill, 0.92f), 6f);
            keyLabel = layer.Text(default, 20f, true, TextAlign.Center, skin.Ink);
            verb = layer.Text(default, 26f, false, TextAlign.Left, skin.Ink);
            Clear();
        }

        public void Flash() => flashLevel = FlashPeak;

        public void Update(HushGame game, string key, float deltaTime)
        {
            Show(game.Session.Stage, game.Session.Fuses, game.Objective(), game.CurrentPrompt(), key, deltaTime);
        }

        public void Show(HorrorStage stage, int found, string objectiveText, HushPrompt prompt, string key, float deltaTime)
        {
            Layout();
            bool fuseStage = stage is HorrorStage.Explore or HorrorStage.Hunt;
            fuses.Visible = fuseStage;
            if (fuseStage && found != shownFuses)
                ShowFuses(found);

            objective.Text = fuseStage && found < HorrorSession.FuseCount ? string.Empty : objectiveText;
            ShowPrompt(prompt, key);

            flashLevel = HorrorMath.Approach(flashLevel, 0f, FlashFade, deltaTime);
            flash.Color = new Rgba(UiPalette.Danger, flashLevel);
            flash.Visible = flashLevel > 0.01f;
        }

        public void Clear()
        {
            fuses.Visible = false;
            objective.Text = string.Empty;
            ShowPrompt(HushPrompt.None, string.Empty);
            flash.Visible = false;
        }

        public void Close() => layer.Close();

        private void ShowFuses(int found)
        {
            shownFuses = found;
            for (int i = 0; i < HorrorSession.FuseCount; i++)
            {
                bool has = i < found;
                fuseBodies[i].Color = has ? skin.Accent : new Rgba(skin.InkDim, 0.32f);
                fuseCaps[2 * i].Color = has ? Metal : new Rgba(Metal, 0.38f);
                fuseCaps[(2 * i) + 1].Color = has ? Metal : new Rgba(Metal, 0.38f);
            }
        }

        private void ShowPrompt(HushPrompt prompt, string key)
        {
            if (prompt == shownPrompt && key == shownKey)
                return;

            shownPrompt = prompt;
            shownKey = key;
            bool keyed = prompt.Keyed && key.Length > 0;
            hint.Text = prompt.Hint;
            verb.Text = prompt.Verb;
            keyLabel.Text = keyed ? key : string.Empty;
            keyEdge.Visible = keyed;
            keyFill.Visible = keyed;
            keyLabel.Visible = keyed;

            float hintWidth = prompt.Hint.Length > 0 ? hint.Measure(prompt.Hint).X : 0f;
            float capWidth = keyed ? MathF.Max(CapHeight, keyLabel.Measure(key).X + (2f * CapPadding)) : 0f;
            float verbWidth = prompt.Verb.Length > 0 ? verb.Measure(prompt.Verb).X : 0f;
            float hintSpace = hintWidth > 0f ? hintWidth + HintGap : 0f;
            float capSpace = keyed ? capWidth + PartGap : 0f;
            Vector2 size = layer.Size;
            float x = (size.X - (hintSpace + capSpace + verbWidth)) / 2f;
            float y = size.Y - PromptBottom;
            hint.Rect = new UiRect(x, y, hintWidth + 4f, LineHeight);
            x += hintSpace;
            UiRect cap = new(x, y + ((LineHeight - CapHeight) / 2f), capWidth, CapHeight);
            keyEdge.Rect = cap;
            keyFill.Rect = new UiRect(cap.X + 1.5f, cap.Y + 1.5f, cap.Width - 3f, cap.Height - 3f);
            keyLabel.Rect = cap;
            verb.Rect = new UiRect(x + capSpace, y, verbWidth + 4f, LineHeight);
        }

        private void Layout()
        {
            Vector2 size = layer.Size;
            if (size == laidOut)
                return;

            laidOut = size;
            flash.Rect = new UiRect(Vector2.Zero, size);
            UiRect row = fuses.Rect;
            fuses.Rect = new UiRect((size.X - row.Width) / 2f, FusesTop, row.Width, row.Height);
            objective.Rect = new UiRect(0f, ObjectiveTop, size.X, LineHeight);
            shownPrompt = null;
        }
    }
}
