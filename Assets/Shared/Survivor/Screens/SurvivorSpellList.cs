using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using GameHub.Common;

namespace GameHub.Survivor
{
    internal sealed class SurvivorSpellList
    {
        public const float CaptionHeight = 30f;

        private const float MaxRowHeight = 40f;
        private const float MaxFont = 21f;
        private const float MinFont = 16f;
        private const float NameLeft = 44f;

        private readonly IUiLayer layer;
        private readonly IUiNode root;
        private readonly UiSkin skin;

        public SurvivorSpellList(ISurvivorUiBackend backend, IUiLayer layer, UiRect area, IReadOnlyList<SurvivorSpellLine> spells, int minRows = 0, IUiNode? parent = null)
        {
            this.layer = layer;
            skin = UiSkin.Current;
            root = layer.Group(area, parent: parent);
            float width = area.Width;
            float castsRight = width;
            float killsRight = width - 50f;
            float damageRight = width - 92f;
            float shareRight = damageRight - 54f;
            float barWidth = Math.Clamp(width * 0.16f, 92f, 200f);
            float barLeft = shareRight - 50f - barWidth;
            float levelCenter = barLeft - 34f;

            Caption(new UiRect(levelCenter - 30f, 0f, 60f, CaptionHeight), TextAlign.Center, SurvivorLocalization.Text("level", "niveau"));
            Caption(new UiRect(damageRight - 120f, 0f, 120f, CaptionHeight), TextAlign.Right, SurvivorLocalization.Text("damage", "dégâts"));
            Caption(new UiRect(killsRight - 60f, 0f, 60f, CaptionHeight), TextAlign.Right, SurvivorLocalization.Text("kills", "élim."));
            Caption(new UiRect(castsRight - 60f, 0f, 60f, CaptionHeight), TextAlign.Right, SurvivorLocalization.Text("casts", "lancers"));

            float rowsHeight = area.Height - CaptionHeight;
            float rowHeight = MathF.Min(MaxRowHeight, rowsHeight / Math.Max(1, Math.Max(minRows, spells.Count)));
            float font = Math.Clamp(rowHeight * 0.8f, MinFont, MaxFont);
            int rows = Math.Min(spells.Count, (int)(rowsHeight / rowHeight));
            int totalDamage = 0;
            int maxDamage = 1;
            foreach (SurvivorSpellLine spell in spells)
            {
                totalDamage += spell.Damage;
                maxDamage = Math.Max(maxDamage, spell.Damage);
            }

            if (spells.Count == 0)
                Text(new UiRect(0f, CaptionHeight, width, MaxRowHeight), MaxFont, false, TextAlign.Left, UiPalette.TextFaint, "-");

            ISurvivorDrawing drawing = backend.Drawing(layer, new UiRect(Vector2.Zero, area.Size), root);
            SurvivorMeshCanvas canvas = drawing.Canvas;
            canvas.Begin();
            for (int i = 0; i < rows; i++)
            {
                SurvivorSpellLine spell = spells[i];
                float top = CaptionHeight + (i * rowHeight);
                float center = top + (rowHeight / 2f);
                Text(new UiRect(NameLeft, top, levelCenter - 20f - NameLeft, rowHeight), font, true, TextAlign.Left, spell.IsEvolution ? SurvivorSigil.Gold : skin.Ink, spell.Name);
                Text(new UiRect(levelCenter - 20f, top, 40f, rowHeight), font, false, TextAlign.Center, skin.InkDim, spell.IsEvolution ? string.Empty : Number(spell.Level));
                Text(new UiRect(shareRight - 44f, top, 44f, rowHeight), UiType.Tiny, false, TextAlign.Right, skin.InkDim, $"{Number(SurvivorMath.RoundToInt(100f * spell.Damage / Math.Max(1, totalDamage)))}%");
                Text(new UiRect(damageRight - 70f, top, 70f, rowHeight), font, true, TextAlign.Right, skin.Ink, Number(spell.Damage));
                Text(new UiRect(killsRight - 50f, top, 50f, rowHeight), font, false, TextAlign.Right, skin.InkDim, Number(spell.Kills));
                Text(new UiRect(castsRight - 50f, top, 50f, rowHeight), font, false, TextAlign.Right, skin.InkDim, Number(spell.Casts));

                Vector2 hex = new(16f, center);
                float radius = MathF.Min(16f, (rowHeight / 2f) - 2f);
                SurvivorSigil.Hexagon(canvas, hex, radius, SurvivorSigil.Mix(skin.Fill, spell.Color, 0.14f));
                SurvivorSigil.HexagonOutline(canvas, hex, radius, spell.IsEvolution ? new Rgba(SurvivorSigil.Gold, 0.7f) : new Rgba(spell.Color, 0.45f), 1.2f);
                SurvivorGlyphs.Draw(canvas, spell.Id, hex, radius * 0.5f, spell.Color, 1.8f);
                canvas.Rect(new SurvivorRect(new Vector2(barLeft, center - 3f), new Vector2(barWidth, 6f)), new Rgba(UiPalette.TextFaint, 0.25f));
                float fill = barWidth * spell.Damage / maxDamage;
                if (fill > 0f)
                    canvas.Rect(new SurvivorRect(new Vector2(barLeft, center - 3f), new Vector2(fill, 6f)), spell.Color);
            }

            canvas.End();
        }

        private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

        private void Caption(UiRect rect, TextAlign align, string text) => Text(rect, UiType.Tiny, false, align, UiPalette.TextFaint, text);

        private void Text(UiRect rect, float size, bool bold, TextAlign align, Rgba color, string text)
        {
            IUiText label = layer.Text(rect, size, bold, align, color, root);
            label.Text = text;
        }
    }
}
