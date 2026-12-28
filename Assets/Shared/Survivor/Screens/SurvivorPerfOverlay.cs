using System;
using System.Collections.Generic;
using System.Globalization;
using GameHub.Common;

namespace GameHub.Survivor
{
    public sealed class SurvivorPerfOverlay : ISurvivorOverlay
    {
        private const float RefreshInterval = 0.25f;

        private readonly SurvivorGameManager game;
        private readonly Func<IEnumerable<string>> engineLines;
        private readonly IUiLayer layer;
        private readonly IUiNode root;
        private readonly IUiText text;
        private float refreshTimer;

        public SurvivorPerfOverlay(IUiLayers layers, SurvivorGameManager game, Func<IEnumerable<string>> engineLines)
        {
            this.game = game;
            this.engineLines = engineLines;
            layer = layers.Layer("SurvivorPerf", UiLayerOrder.Overlay, hideUnderMenus: false);
            root = layer.Group(new UiRect(0f, 0f, 1f, 1f));
            text = layer.Text(new UiRect(0f, 0f, 300f, 280f), UiType.Tiny, false, TextAlign.Left, UiPalette.Text, root);
            text.Outline = 6;
            root.Visible = false;
        }

        public bool Visible
        {
            get
            {
                return root.Visible;
            }

            set
            {
                root.Visible = value;
                refreshTimer = 0f;
            }
        }

        public void Tick(float unscaledDelta)
        {
            if (!root.Visible)
                return;

            refreshTimer -= unscaledDelta;
            if (refreshTimer > 0f)
                return;

            refreshTimer = RefreshInterval;
            System.Numerics.Vector2 size = layer.Size;
            text.Rect = new UiRect(size.X - UiType.Margin - 300f, (size.Y / 2f) - 140f, 300f, 280f);
            text.Text = string.Join("\n", Lines());
        }

        private IEnumerable<string> Lines()
        {
            foreach (string line in engineLines())
                yield return line;

            CultureInfo c = CultureInfo.InvariantCulture;
            yield return string.Format(c, "Enemies {0}", game.World.Enemies.Count);
            yield return string.Format(c, "Orbs {0}", SurvivorPerfCounters.Orbs);
            yield return string.Format(c, "Texts {0} - FX {1}", SurvivorPerfCounters.FloatingTexts, SurvivorPerfCounters.Effects);
            yield return string.Format(c, "Queued deaths {0}", SurvivorPerfCounters.QueuedDeaths);
            yield return string.Format(c, "Grid rebuild {0:0.000} ms", SurvivorPerfCounters.GridRebuildMilliseconds);
        }
    }
}
