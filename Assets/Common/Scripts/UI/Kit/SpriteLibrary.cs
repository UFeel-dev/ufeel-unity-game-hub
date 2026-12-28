using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GameHub.Common
{
    public sealed class SpriteLibrary
    {
        private const float PixelsPerUnit = 100f;

        private readonly Texture2D atlas;
        private readonly Dictionary<UiIcon, Sprite> icons = new();

        public SpriteLibrary()
        {
            atlas = new Texture2D(UiAtlas.Size, UiAtlas.Size, TextureFormat.RGBA32, false)
            {
                name = "UiAtlas",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
            };
            atlas.SetPixels32(new UiAtlas().Opacity.Select(opacity => new Color32(255, 255, 255, opacity)).ToArray());
            atlas.Apply(false, true);
            Solid = Create(UiAtlas.Solid, 0f);
        }

        public Sprite Solid { get; }

        public Sprite this[UiIcon icon]
        {
            get
            {
                if (UiAtlas.AreaOf(icon) is not UiAtlasArea area)
                    return Solid;

                if (!icons.TryGetValue(icon, out Sprite sprite))
                    icons[icon] = sprite = Create(area, icon == UiIcon.Pill ? UiAtlas.PillBorder : 0f);
                return sprite;
            }
        }

        public void Release()
        {
            foreach (Sprite sprite in icons.Values)
                Object.Destroy(sprite);
            icons.Clear();
            Object.Destroy(Solid);
            Object.Destroy(atlas);
        }

        private Sprite Create(UiAtlasArea area, float border)
        {
            Rect rect = new(area.X, area.Y, area.Width, area.Height);
            Sprite sprite = Sprite.Create(atlas, rect, new Vector2(0.5f, 0.5f), PixelsPerUnit, 0, SpriteMeshType.FullRect, new Vector4(border, border, border, border));
            sprite.name = atlas.name;
            return sprite;
        }
    }
}
