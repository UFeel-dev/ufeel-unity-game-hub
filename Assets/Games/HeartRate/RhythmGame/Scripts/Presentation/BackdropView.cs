using GameHub.Common;
using UnityEngine;
using UnityEngine.UI;

namespace GameHub.RhythmGame
{
    public sealed class BackdropView
    {
        private readonly Image dim;
        private readonly Image vignette;
        private readonly Image flash;

        public BackdropView(Transform parent, SpriteLibrary sprites)
        {
            dim = Layer("Dim", parent, sprites.Solid);
            vignette = Layer("Vignette", parent, sprites[UiIcon.Vignette]);
            flash = Layer("Flash", parent, sprites[UiIcon.Vignette]);
        }

        public void Paint(Rgba shade, Rgba edges, Rgba pulse)
        {
            dim.color = GammaBlend.Apply(shade.ToColor());
            vignette.color = GammaBlend.Apply(edges.ToColor());
            flash.color = GammaBlend.Apply(pulse.ToColor());
        }

        private static Image Layer(string name, Transform parent, Sprite sprite)
        {
            Image image = UiKit.NewImage(name, parent, sprite, Color.clear);
            UiLayout.Stretch(image.rectTransform);
            return image;
        }
    }
}
