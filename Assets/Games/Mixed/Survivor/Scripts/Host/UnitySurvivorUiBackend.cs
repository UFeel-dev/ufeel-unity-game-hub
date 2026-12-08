using System;
using System.Collections.Generic;
using System.Globalization;
using GameHub.Common;
using UnityEngine;

namespace GameHub.Survivor
{
    public sealed class UnitySurvivorUiBackend : ISurvivorUiBackend
    {
        private readonly UiKit kit;
        private readonly Transform owner;

        public UnitySurvivorUiBackend(UiKit kit, Transform owner)
        {
            this.kit = kit;
            this.owner = owner;
        }

        public IUiLayer Layer(string name, UiLayerOrder order, bool hideUnderMenus = true) => new UnityUiLayer(kit, owner, name, order, hideUnderMenus);

        public ISurvivorDrawing Drawing(IUiLayer layer, UiRect rect, IUiNode? parent = null)
        {
            RectTransform transform = UiKit.NewRect("Drawing", UnityUiLayer.Parent(((UnityUiLayer)layer).Canvas, parent));
            return new UnitySurvivorDrawing(transform, rect, kit);
        }

        public IEnumerable<string> EngineLines()
        {
            CultureInfo c = CultureInfo.InvariantCulture;
            float frame = Mathf.Max(0.0001f, Time.unscaledDeltaTime);
            yield return string.Format(c, "FPS {0:0}", 1f / frame);
            yield return string.Format(c, "Frame {0:0.00} ms", frame * 1000f);
            yield return string.Format(c, "Memory {0:0} MB", GC.GetTotalMemory(false) / (1024f * 1024f));
        }

        public void ShowCursor(bool visible) => PointerInput.ShowCursor(visible);
    }
}
